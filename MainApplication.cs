using Android.App;
using Android.Runtime;

namespace MessengerAutoBridge;

[Application]
public sealed class MainApplication : Application
{
    public MainApplication(IntPtr handle, JniHandleOwnership ownership)
        : base(handle, ownership)
    {
    }

    public override void OnCreate()
    {
        base.OnCreate();
        AutoConnectionState.Start(this);
        AutoNotificationHelper.Initialize(this);
    }
}
