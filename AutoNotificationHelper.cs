using System.Security.Cryptography;
using Encoding = System.Text.Encoding;
using System.Text.Json;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.Media;
using Android.Util;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using AndroidX.Core.Content.PM;
using AndroidX.Core.Graphics.Drawable;
using CompatPerson = AndroidX.Core.App.Person;
using CompatRemoteInput = AndroidX.Core.App.RemoteInput;

namespace MessengerAutoBridge;

public static class AutoNotificationHelper
{
    public const string ChannelId = "messenger_aa_bridge_v3";
    private const string ShortcutPrefix = "conv_";
    private const string SourceTagPrefix = "messenger_";
    private const string ConversationTagPrefix = "conversation_";
    private const string HistoryPreferencesName = "bridge_conversation_history";
    private const string HistoryPreferencePrefix = "messages_";
    private const string MigrationPreferencesName = "bridge_notification_migrations";
    private const string ConversationMigrationKey = "single_conversation_notifications_v1";
    private const string NotificationActionCounterKey = "notification_action_counter";
    internal const string NotificationTagExtra = "notification_tag";
    internal const string DismissedAction = "com.custom.messengerautobridge.ACTION_DISMISSED";
    internal const int ConversationNotificationId = 1;
    private const int MaximumHistoryMessages = 25;
    private const int MaximumStoredMessageLength = 2_000;
    private const string LogTag = "MessengerAutoBridge";
    private static readonly object ActionCounterLock = new();

    public static void Initialize(Context context)
    {
        CreateNotificationChannel(context);
        var migrationPreferences = context.GetSharedPreferences(MigrationPreferencesName, FileCreationMode.Private);
        if (migrationPreferences?.GetBoolean(ConversationMigrationKey, false) != true)
        {
            GetManager(context)?.CancelAll();
            migrationPreferences?.Edit()?.PutBoolean(ConversationMigrationKey, true)?.Apply();
        }
    }

    private static NotificationManager? GetManager(Context context) =>
        context.GetSystemService(Context.NotificationService) as NotificationManager;

    private static void CreateNotificationChannel(Context context)
    {
        var manager = GetManager(context);
        if (manager is null || manager.GetNotificationChannel(ChannelId) is not null)
        {
            return;
        }

        using var attributesBuilder = new AudioAttributes.Builder();
        attributesBuilder.SetUsage(AudioUsageKind.Notification);
        attributesBuilder.SetContentType(AudioContentType.Sonification);
        using var channel = new NotificationChannel(ChannelId, "Wiadomości z Messengera", NotificationImportance.High)
        {
            Description = "Powiadomienia wiadomości dla Android Auto",
            LockscreenVisibility = NotificationVisibility.Public
        };
        channel.EnableLights(true);
        channel.EnableVibration(true);
        channel.SetShowBadge(true);
        channel.SetSound(RingtoneManager.GetDefaultUri(RingtoneType.Notification), attributesBuilder.Build());
        manager.CreateNotificationChannel(channel);
    }

    public static bool HasPostNotificationPermission(Context context) =>
        !OperatingSystem.IsAndroidVersionAtLeast(33)
        || ContextCompat.CheckSelfPermission(context, Android.Manifest.Permission.PostNotifications) == Permission.Granted;

    public static bool CanPostNotifications(Context context) =>
        HasPostNotificationPermission(context) && GetManager(context)?.AreNotificationsEnabled() == true;

    public static bool IsChannelEnabled(Context context) =>
        GetManager(context)?.GetNotificationChannel(ChannelId) is { Importance: not NotificationImportance.None };

    public static bool IsChannelHigh(Context context) =>
        GetManager(context)?.GetNotificationChannel(ChannelId) is { Importance: >= NotificationImportance.High };

    public static bool HasListenerAccess(Context context)
    {
        using var component = new ComponentName(context, Java.Lang.Class.FromType(typeof(MessengerNotificationListener)));
        return GetManager(context)?.IsNotificationListenerAccessGranted(component) == true;
    }

    public static void CancelAllBridgeNotifications(Context context) => GetManager(context)?.CancelAll();

    public static void ClearPublishedConversationData(Context context)
    {
        CancelAllBridgeNotifications(context);
        context.GetSharedPreferences(HistoryPreferencesName, FileCreationMode.Private)?.Edit()?.Clear()?.Apply();
        if (context.GetSystemService(Context.ShortcutService) is not ShortcutManager manager)
        {
            return;
        }

        if (OperatingSystem.IsAndroidVersionAtLeast(30))
        {
            var ids = manager.GetShortcuts((int)(ShortcutManagerMatchFlags.Dynamic | ShortcutManagerMatchFlags.Cached))?
                .Select(shortcut => shortcut.Id)
                .OfType<string>()
                .Where(id => id.StartsWith(ShortcutPrefix, StringComparison.Ordinal))
                .Distinct(StringComparer.Ordinal)
                .ToArray() ?? [];
            if (ids.Length > 0)
            {
                manager.RemoveLongLivedShortcuts(ids);
                manager.RemoveDynamicShortcuts(ids);
            }
        }
        else
        {
            var ids = manager.DynamicShortcuts?
                .Select(shortcut => shortcut.Id)
                .OfType<string>()
                .Where(id => id.StartsWith(ShortcutPrefix, StringComparison.Ordinal))
                .ToArray() ?? [];
            if (ids.Length > 0)
            {
                manager.RemoveDynamicShortcuts(ids);
            }
        }
    }

    internal static string? GetSourceTag(string? sourceKey) =>
        sourceKey is null ? null : SourceTagPrefix + StableKey(sourceKey);

    public static void CancelSourceNotifications(Context context, string sourceKey)
    {
        var manager = GetManager(context);
        var tag = GetSourceTag(sourceKey);
        foreach (var notification in manager?.GetActiveNotifications() ?? [])
        {
            if (string.Equals(notification.Tag, tag, StringComparison.Ordinal))
            {
                manager?.Cancel(tag, notification.Id);
            }
        }
    }

    internal static void CancelConversationNotification(Context context, string tag) =>
        GetManager(context)?.Cancel(tag, ConversationNotificationId);

    internal static void ClearConversationHistory(Context context, string notificationTag)
    {
        if (!notificationTag.StartsWith(ConversationTagPrefix, StringComparison.Ordinal))
        {
            return;
        }

        var conversationKey = notificationTag[ConversationTagPrefix.Length..];
        context.GetSharedPreferences(HistoryPreferencesName, FileCreationMode.Private)?
            .Edit()?.Remove(HistoryPreferencePrefix + conversationKey)?.Apply();
    }

    public static bool SendBridgeNotification(
        Context context, string? rawSender, string? rawText, Bitmap? rawAvatar,
        string? sourceKey = null, long sourcePostTime = 0)
    {
        var manager = GetManager(context);
        if (manager is null || !CanPostNotifications(context))
        {
            return false;
        }

        CreateNotificationChannel(context);
        if (!IsChannelEnabled(context))
        {
            return false;
        }

        var settings = new AppSettings(context);
        var allHidden = !settings.ShowSenderName && !settings.ShowSenderAvatar && !settings.ShowMessageContent;
        var displayName = settings.ShowSenderName && !string.IsNullOrWhiteSpace(rawSender) ? rawSender : "Messenger";
        var displayText = settings.ShowMessageContent && !string.IsNullOrWhiteSpace(rawText)
            ? rawText
            : allHidden ? "Nowe powiadomienie Messenger" : "Nowa wiadomość";
        var displayAvatar = settings.ShowSenderAvatar ? rawAvatar : null;
        var senderIdentity = string.IsNullOrWhiteSpace(rawSender) ? displayName : rawSender.Trim();
        var conversationKey = StableKey(senderIdentity);
        var notificationTag = GetConversationNotificationTag(conversationKey);
        var shortcutId = ShortcutPrefix + conversationKey;

        var selfBuilder = new CompatPerson.Builder();
        selfBuilder.SetName("Ja");
        selfBuilder.SetKey("self_user_key");
        var self = selfBuilder.Build() ?? throw new InvalidOperationException("Brak właściciela rozmowy.");

        var senderBuilder = new CompatPerson.Builder();
        senderBuilder.SetName(displayName);
        senderBuilder.SetKey("sender_" + conversationKey);
        senderBuilder.SetImportant(true);
        var avatar = displayAvatar is null ? null : IconCompat.CreateWithBitmap(displayAvatar);
        if (avatar is not null)
        {
            senderBuilder.SetIcon(avatar);
        }
        var sender = senderBuilder.Build() ?? throw new InvalidOperationException("Brak nadawcy rozmowy.");
        var linkedShortcutId = PublishShortcut(context, shortcutId, displayName, sender, avatar);

        var timestampMs = sourcePostTime > 0 ? sourcePostTime : Java.Lang.JavaSystem.CurrentTimeMillis();
        var messageHistory = AppendConversationMessage(context, conversationKey, displayText, timestampMs,
            settings.ShowMessageContent);
        var messagingStyle = new NotificationCompat.MessagingStyle(self);
        messagingStyle.SetConversationTitle(displayName);
        messagingStyle.SetGroupConversation(false);
        foreach (var message in messageHistory)
        {
            messagingStyle.AddMessage(message.Text, message.Timestamp, sender);
        }

        var actionId = NextNotificationId(context);
        var markReadPendingIntent = CreateActionIntent(context, actionId, notificationTag, sourceKey, sourcePostTime, reply: false);
        var replyPendingIntent = CreateActionIntent(context, actionId, notificationTag, sourceKey, sourcePostTime, reply: true);
        var remoteInputBuilder = new CompatRemoteInput.Builder(AutoActionReceiver.ReplyInputKey);
        remoteInputBuilder.SetLabel("Odpowiedz");
        var remoteInput = remoteInputBuilder.Build() ?? throw new InvalidOperationException("Brak pola odpowiedzi.");

        var markRead = new NotificationCompat.Action.Builder(
            Android.Resource.Drawable.IcMenuView, "Oznacz jako przeczytane", markReadPendingIntent);
        markRead.SetSemanticAction(NotificationCompat.Action.SemanticActionMarkAsRead);
        markRead.SetShowsUserInterface(false);
        var reply = new NotificationCompat.Action.Builder(
            Android.Resource.Drawable.IcMenuSend, "Odpowiedz", replyPendingIntent);
        reply.AddRemoteInput(remoteInput);
        reply.SetSemanticAction(NotificationCompat.Action.SemanticActionReply);
        reply.SetShowsUserInterface(false);
        reply.SetAllowGeneratedReplies(true);

        var builder = new NotificationCompat.Builder(context, ChannelId);
        builder.SetStyle(messagingStyle);
        builder.SetCategory(NotificationCompat.CategoryMessage);
        builder.SetPriority(NotificationCompat.PriorityHigh);
        builder.SetDefaults(NotificationCompat.DefaultAll);
        builder.SetVisibility(NotificationCompat.VisibilityPublic);
        builder.SetSmallIcon(Android.Resource.Drawable.SymActionChat);
        builder.SetContentTitle(displayName);
        builder.SetContentText(displayText);
        builder.SetWhen(timestampMs);
        builder.SetShowWhen(true);
        builder.SetAutoCancel(true);
        builder.SetDeleteIntent(CreateDismissIntent(context, notificationTag));
        if (linkedShortcutId is not null)
        {
            builder.SetShortcutId(linkedShortcutId);
        }
        builder.AddInvisibleAction(markRead.Build());
        builder.AddInvisibleAction(reply.Build());

        var carExtender = new NotificationCompat.CarExtender();
        if (displayAvatar is not null)
        {
            builder.SetLargeIcon(displayAvatar);
            carExtender.SetLargeIcon(displayAvatar);
        }
        builder.Extend(carExtender);

        var notification = builder.Build();
        if (notification is null)
        {
            return false;
        }

        manager.Notify(notificationTag, ConversationNotificationId, notification);
        return true;
    }

    private sealed record StoredMessage(string Text, long Timestamp);

    private static IReadOnlyList<StoredMessage> AppendConversationMessage(
        Context context, string conversationKey, string text, long timestamp, bool retainPreviousContent)
    {
        lock (HistoryLocks.GetOrAdd(conversationKey, static _ => new object()))
        {
            var preferences = context.GetSharedPreferences(HistoryPreferencesName, FileCreationMode.Private);
            var preferenceKey = HistoryPreferencePrefix + conversationKey;
            List<StoredMessage> messages = [];
            if (retainPreviousContent)
            {
                try
                {
                    var json = preferences?.GetString(preferenceKey, null);
                    if (!string.IsNullOrWhiteSpace(json))
                    {
                        messages = JsonSerializer.Deserialize<List<StoredMessage>>(json) ?? [];
                    }
                }
                catch (JsonException)
                {
                    messages = [];
                }
            }
            else
            {
                preferences?.Edit()?.Remove(preferenceKey)?.Apply();
            }

            messages.Add(new StoredMessage(
                text.Length > MaximumStoredMessageLength ? text[..MaximumStoredMessageLength] : text,
                timestamp));
            if (messages.Count > MaximumHistoryMessages)
            {
                messages.RemoveRange(0, messages.Count - MaximumHistoryMessages);
            }

            if (retainPreviousContent)
            {
                preferences?.Edit()?.PutString(preferenceKey, JsonSerializer.Serialize(messages))?.Apply();
            }

            return messages;
        }
    }

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, object> HistoryLocks = new(StringComparer.Ordinal);

    private static string GetConversationNotificationTag(string conversationKey) =>
        ConversationTagPrefix + conversationKey;

    private static string? PublishShortcut(
        Context context, string shortcutId, string displayName, CompatPerson sender, IconCompat? avatar)
    {
        try
        {
            using var intent = new Intent(context, typeof(MainActivity));
            intent.SetAction(Intent.ActionView);
            var shortcutBuilder = new ShortcutInfoCompat.Builder(context, shortcutId);
            shortcutBuilder.SetShortLabel(displayName);
            shortcutBuilder.SetLongLived(true);
            shortcutBuilder.SetPerson(sender);
            shortcutBuilder.SetIntent(intent);
            if (avatar is not null)
            {
                shortcutBuilder.SetIcon(avatar);
            }

            var shortcut = shortcutBuilder.Build();
            if (shortcut is not null && ShortcutManagerCompat.PushDynamicShortcut(context, shortcut))
            {
                return shortcutId;
            }

            var manager = context.GetSystemService(Context.ShortcutService) as ShortcutManager;
            if (manager?.DynamicShortcuts?.Any(shortcut => shortcut.Id == shortcutId) == true)
            {
                return shortcutId;
            }

            Log.Warn(LogTag, "Android nie przyjął skrótu konwersacji.");
        }
        catch (Java.Lang.RuntimeException)
        {
            Log.Warn(LogTag, "Android nie pozwolił zapisać skrótu konwersacji.");
        }
        return null;
    }

    private static PendingIntent CreateActionIntent(
        Context context, int id, string notificationTag, string? sourceKey, long sourcePostTime, bool reply)
    {
        using var intent = new Intent(context, typeof(AutoNotificationActionService));
        intent.SetAction(reply ? AutoActionReceiver.ReplyAction : AutoActionReceiver.MarkReadAction);
        intent.SetData(Android.Net.Uri.Parse($"bridge://{(reply ? "reply" : "mark_read")}/{id}"));
        intent.PutExtra(AutoActionReceiver.NotificationIdExtra, id);
        intent.PutExtra(NotificationTagExtra, notificationTag);
        intent.PutExtra(AutoActionReceiver.SourceKeyExtra, sourceKey);
        intent.PutExtra(AutoActionReceiver.SourcePostTimeExtra, sourcePostTime);

        var flags = PendingIntentFlags.UpdateCurrent;
        if (!reply)
        {
            flags |= PendingIntentFlags.Immutable;
        }
        else if (OperatingSystem.IsAndroidVersionAtLeast(31))
        {
            flags |= PendingIntentFlags.Mutable;
        }

        return PendingIntent.GetService(context, id, intent, flags)
            ?? throw new InvalidOperationException("Nie udało się przygotować akcji powiadomienia.");
    }

    private static PendingIntent CreateDismissIntent(Context context, string notificationTag)
    {
        using var intent = new Intent(context, typeof(AutoActionReceiver));
        intent.SetAction(DismissedAction);
        intent.SetData(Android.Net.Uri.Parse("bridge://dismiss/" + notificationTag[ConversationTagPrefix.Length..]));
        intent.PutExtra(NotificationTagExtra, notificationTag);
        return PendingIntent.GetBroadcast(context, ConversationNotificationId, intent,
                   PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable)
               ?? throw new InvalidOperationException("Nie udało się przygotować akcji usunięcia rozmowy.");
    }

    private static int NextNotificationId(Context context)
    {
        lock (ActionCounterLock)
        {
            var preferences = context.GetSharedPreferences(MigrationPreferencesName, FileCreationMode.Private);
            var previous = preferences?.GetInt(NotificationActionCounterKey, 1000) ?? 1000;
            var next = previous >= int.MaxValue - 1 ? 1001 : previous + 1;
            preferences?.Edit()?.PutInt(NotificationActionCounterKey, next)?.Apply();
            return next;
        }
    }

    private static string StableKey(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));
}
