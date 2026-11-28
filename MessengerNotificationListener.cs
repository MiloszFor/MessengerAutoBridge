using System.Security.Cryptography;
using System.Text;
using Android.Graphics;
using Android.Graphics.Drawables;
using Android.OS;
using Android.Service.Notification;
using Android.Util;

namespace MessengerAutoBridge;

[Service(Name = "crc646a1f2092ad82017d.MessengerNotificationListener", Exported = true,
    Permission = "android.permission.BIND_NOTIFICATION_LISTENER_SERVICE")]
[IntentFilter(["android.service.notification.NotificationListenerService"])]
public sealed class MessengerNotificationListener : NotificationListenerService
{
    internal const string MessengerPackage = "com.facebook.orca";
    private const string ActiveChatBubblesChannel = "messenger_orca_900_chathead_active";
    private const string LogTag = "MessengerAutoBridge";
    private const int AvatarSize = 128;
    private const long WakeTimeoutMs = 5_000;
    private static MessengerNotificationListener? connectedListener;
    private readonly Dictionary<string, (long When, string ContentHash)> lastMirrored = new(StringComparer.Ordinal);

    public override void OnListenerConnected()
    {
        base.OnListenerConnected();
        connectedListener = this;
    }

    public override void OnListenerDisconnected()
    {
        ClearConnectedListener();
        base.OnListenerDisconnected();
    }

    public override void OnDestroy()
    {
        ClearConnectedListener();
        base.OnDestroy();
    }

    private void ClearConnectedListener()
    {
        if (ReferenceEquals(connectedListener, this))
        {
            connectedListener = null;
        }
        lastMirrored.Clear();
    }

    internal static Notification? FindCurrentSource(string sourceKey, long sourcePostTime)
    {
        try
        {
            return connectedListener?.GetActiveNotifications([sourceKey])?
                .FirstOrDefault(item => item.PackageName == MessengerPackage && item.Key == sourceKey
                    && item.PostTime == sourcePostTime)?.Notification;
        }
        catch (Java.Lang.SecurityException)
        {
            return null;
        }
    }

    public override void OnNotificationPosted(StatusBarNotification? sbn)
    {
        if (sbn?.PackageName != MessengerPackage || sbn.Key is not { Length: > 0 } sourceKey
            || sbn.Notification is not { } notification
            || (notification.Flags & NotificationFlags.GroupSummary) != 0)
        {
            return;
        }

        var settings = new AppSettings(this);
        if (!settings.BridgeEnabled
            || (settings.OnlyWhenAndroidAutoActive && !AutoConnectionState.IsAndroidAutoConnected)
            || !AutoNotificationHelper.CanPostNotifications(this))
        {
            return;
        }

        var extras = notification.Extras;
        var sender = extras?.GetCharSequence(Notification.ExtraTitle)?.ToString();
        if (IsActiveChatBubblesNotification(notification, sender))
        {
            return;
        }

        var message = extras?.GetCharSequence(Notification.ExtraText)?.ToString();
        if (string.IsNullOrWhiteSpace(sender) && string.IsNullOrWhiteSpace(message))
        {
            return;
        }

        var contentHash = Convert.ToHexString(SHA256.HashData(
            Encoding.UTF8.GetBytes(string.Concat(sender, "\u0000", message))));
        var fingerprint = (notification.When, contentHash);
        if (lastMirrored.TryGetValue(sourceKey, out var previous) && previous == fingerprint)
        {
            return;
        }

        using var power = GetSystemService(PowerService) as PowerManager;
        using var wakeLock = power?.NewWakeLock(WakeLockFlags.Partial, "MessengerAutoBridge:Forward");
        try
        {
            wakeLock?.SetReferenceCounted(false);
            wakeLock?.Acquire(WakeTimeoutMs);
            using var avatar = settings.ShowSenderAvatar ? LoadAvatar(notification) : null;
            if (AutoNotificationHelper.SendBridgeNotification(this, sender, message, avatar, sourceKey, sbn.PostTime))
            {
                lastMirrored[sourceKey] = fingerprint;
            }
        }
        catch (Java.Lang.RuntimeException)
        {
            Log.Warn(LogTag, "Android odrzucił publikację przekazywanego powiadomienia.");
        }
        finally
        {
            if (wakeLock?.IsHeld == true)
            {
                wakeLock.Release();
            }
        }
    }

    private static bool IsActiveChatBubblesNotification(Notification notification, string? title)
    {
        var channelId = notification.ChannelId;
        return string.Equals(channelId, ActiveChatBubblesChannel, StringComparison.Ordinal)
            || channelId?.StartsWith(ActiveChatBubblesChannel + "@", StringComparison.Ordinal) == true
            || (notification.Category == Notification.CategoryService
                && string.Equals(title?.Trim(), "Dymki czatu są aktywne", StringComparison.OrdinalIgnoreCase));
    }

    public override void OnNotificationRemoved(StatusBarNotification? sbn)
    {
        if (sbn?.PackageName == MessengerPackage && sbn.Key is { Length: > 0 } sourceKey)
        {
            lastMirrored.Remove(sourceKey);
        }
    }

    private Bitmap? LoadAvatar(Notification notification)
    {
        Bitmap? output = null;
        try
        {
            using var icon = notification.GetLargeIcon();
            using var drawable = icon?.LoadDrawable(this);
            if (drawable is null)
            {
                return null;
            }

            var width = drawable.IntrinsicWidth > 0 ? drawable.IntrinsicWidth : AvatarSize;
            var height = drawable.IntrinsicHeight > 0 ? drawable.IntrinsicHeight : AvatarSize;
            var scale = Math.Min(1f, (float)AvatarSize / Math.Max(width, height));
            width = Math.Max(1, (int)(width * scale));
            height = Math.Max(1, (int)(height * scale));
            var config = Bitmap.Config.Argb8888!;
            if (drawable is BitmapDrawable bitmapDrawable
                && bitmapDrawable.Bitmap is { } source && source.Width == width && source.Height == height)
            {
                return source.Copy(config, false);
            }

            output = Bitmap.CreateBitmap(width, height, config);
            using var canvas = new Canvas(output);
            drawable.SetBounds(0, 0, canvas.Width, canvas.Height);
            drawable.Draw(canvas);
            return output;
        }
        catch (Exception)
        {
            output?.Dispose();
            Log.Warn(LogTag, "Nie udało się wczytać awatara powiadomienia.");
            return null;
        }
    }
}
