using Android.App;
using Android.Content;
using Android.OS;
using Android.Util;
using AndroidX.Core.App;
using PlatformRemoteInput = Android.App.RemoteInput;

namespace MessengerAutoBridge;

[BroadcastReceiver(Name = "crc646a1f2092ad82017d.AutoActionReceiver", Exported = false)]
public sealed class AutoActionReceiver : BroadcastReceiver
{
    internal const string MarkReadAction = "com.custom.messengerautobridge.ACTION_MARK_READ";
    internal const string ReplyAction = "com.custom.messengerautobridge.ACTION_REPLY";
    internal const string NotificationIdExtra = "notif_id";
    internal const string SourceKeyExtra = "source_key";
    internal const string SourcePostTimeExtra = "source_post_time";
    internal const string ReplyInputKey = "key_text_reply";
    private const string LogTag = "MessengerAutoBridge";

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is not null)
        {
            HandleAction(context, intent);
        }
    }

    internal static void HandleAction(Context context, Intent? intent)
    {
        if (intent?.Action == AutoNotificationHelper.DismissedAction)
        {
            var dismissedTag = intent.GetStringExtra(AutoNotificationHelper.NotificationTagExtra);
            if (!string.IsNullOrWhiteSpace(dismissedTag))
            {
                AutoNotificationHelper.ClearConversationHistory(context, dismissedTag);
            }
            return;
        }

        if (intent?.Action is not (MarkReadAction or ReplyAction))
        {
            return;
        }

        var id = intent.GetIntExtra(NotificationIdExtra, -1);
        var sourceKey = intent.GetStringExtra(SourceKeyExtra);
        var expectedUri = $"bridge://{(intent.Action == ReplyAction ? "reply" : "mark_read")}/{id}";
        if (id <= 0 || !string.Equals(intent.DataString, expectedUri, StringComparison.Ordinal))
        {
            return;
        }

        try
        {
            if (sourceKey is not null
                && !ForwardToMessenger(context, intent, sourceKey, intent.Action == ReplyAction))
            {
                Log.Info(LogTag, "Messenger nie udostępnił odpowiedniej akcji dla tego powiadomienia.");
            }
        }
        catch (Java.Lang.Exception)
        {
            Log.Warn(LogTag, "Messenger nie przyjął akcji powiadomienia.");
        }
        finally
        {
            var notificationTag = intent.GetStringExtra(AutoNotificationHelper.NotificationTagExtra);
            if (!string.IsNullOrWhiteSpace(notificationTag))
            {
                AutoNotificationHelper.CancelConversationNotification(context, notificationTag);
                AutoNotificationHelper.ClearConversationHistory(context, notificationTag);
            }
            else
            {
                NotificationManagerCompat.From(context)?.Cancel(AutoNotificationHelper.GetSourceTag(sourceKey), id);
            }
            Log.Info(LogTag, intent.Action == ReplyAction
                ? "Obsłużono akcję odpowiedzi powiadomienia."
                : "Obsłużono akcję odczytu powiadomienia.");
        }
    }

    private static bool ForwardToMessenger(Context context, Intent intent, string sourceKey, bool reply)
    {
        var actions = MessengerNotificationListener.FindCurrentSource(
            sourceKey, intent.GetLongExtra(SourcePostTimeExtra, 0))?.Actions;
        if (actions is null)
        {
            return false;
        }

        if (!reply)
        {
            var markRead = actions.FirstOrDefault(action =>
                (int)action.SemanticAction == NotificationCompat.Action.SemanticActionMarkAsRead
                && IsMessengerBackgroundAction(action.ActionIntent));
            if (markRead?.ActionIntent is not { } markReadIntent)
            {
                return false;
            }
            markReadIntent.Send();
            return true;
        }

        using var results = PlatformRemoteInput.GetResultsFromIntent(intent);
        var text = results?.GetCharSequence(ReplyInputKey)?.ToString();
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        foreach (var action in actions.OrderByDescending(action =>
            (int)action.SemanticAction == NotificationCompat.Action.SemanticActionReply))
        {
            if (action.ActionIntent is not { } pendingIntent || !IsMessengerBackgroundAction(pendingIntent)
                || action.GetRemoteInputs()?.FirstOrDefault(input => input.AllowFreeFormInput) is not { } input
                || input.ResultKey is not { Length: > 0 } key)
            {
                continue;
            }

            using var fillIn = new Intent();
            using var bundle = new Bundle();
            bundle.PutString(key, text);
            PlatformRemoteInput.AddResultsToIntent([input], fillIn, bundle);
            pendingIntent.Send(context, 0, fillIn);
            return true;
        }
        return false;
    }

    private static bool IsMessengerBackgroundAction(PendingIntent? pendingIntent) =>
        pendingIntent?.CreatorPackage == MessengerNotificationListener.MessengerPackage
        && (!OperatingSystem.IsAndroidVersionAtLeast(31) || !pendingIntent.IsActivity);
}
