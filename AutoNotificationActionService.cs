using Android.App;
using Android.Content;
using Android.OS;

namespace MessengerAutoBridge;

[Service(Exported = false)]
public sealed class AutoNotificationActionService : Service
{
    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        try
        {
            AutoActionReceiver.HandleAction(this, intent);
        }
        finally
        {
            StopSelf(startId);
        }

        return StartCommandResult.NotSticky;
    }
}
