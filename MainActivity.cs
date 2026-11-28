using Android;
using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using Android.Provider;
using Android.Views;
using Android.Widget;
using AndroidX.Car.App.Connection;
using AndroidX.Core.App;
using AndroidX.Core.Content;
using Google.Android.Material.MaterialSwitch;

namespace MessengerAutoBridge;

[Activity(Label = "MessengerAutoBridge", MainLauncher = true, Exported = true)]
public sealed class MainActivity : Activity
{
    private const int PostNotificationsRequestCode = 2001;
    private TextView? connectionStatus;
    private TextView? listenerStatus;
    private TextView? postPermissionStatus;
    private TextView? channelStatus;
    private View? connectionIndicator;
    private MaterialSwitch? bridgeEnabledSwitch;
    private MaterialSwitch? onlyWhenAutoSwitch;
    private MaterialSwitch? showSenderNameSwitch;
    private MaterialSwitch? showSenderAvatarSwitch;
    private MaterialSwitch? showMessageContentSwitch;
    private AppSettings? settings;
    private bool refreshPermissionDialogOnResume;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        SetContentView(Resource.Layout.activity_main);

        settings = new AppSettings(this);
        connectionStatus = FindViewById<TextView>(Resource.Id.connection_status);
        listenerStatus = FindViewById<TextView>(Resource.Id.listener_status);
        postPermissionStatus = FindViewById<TextView>(Resource.Id.post_permission_status);
        channelStatus = FindViewById<TextView>(Resource.Id.channel_status);
        connectionIndicator = FindViewById<View>(Resource.Id.connection_indicator);
        bridgeEnabledSwitch = FindViewById<MaterialSwitch>(Resource.Id.switch_bridge_enabled);
        onlyWhenAutoSwitch = FindViewById<MaterialSwitch>(Resource.Id.switch_only_when_auto);
        showSenderNameSwitch = FindViewById<MaterialSwitch>(Resource.Id.switch_show_sender_name);
        showSenderAvatarSwitch = FindViewById<MaterialSwitch>(Resource.Id.switch_show_sender_avatar);
        showMessageContentSwitch = FindViewById<MaterialSwitch>(Resource.Id.switch_show_message_content);

        BindSwitch(bridgeEnabledSwitch, settings.BridgeEnabled, value =>
        {
            settings.BridgeEnabled = value;
            if (!value)
            {
                AutoNotificationHelper.CancelAllBridgeNotifications(this);
            }
        });
        BindSwitch(onlyWhenAutoSwitch, settings.OnlyWhenAndroidAutoActive, value => settings.OnlyWhenAndroidAutoActive = value);
        BindPrivacySwitch(showSenderNameSwitch, settings.ShowSenderName, value => settings.ShowSenderName = value);
        BindPrivacySwitch(showSenderAvatarSwitch, settings.ShowSenderAvatar, value => settings.ShowSenderAvatar = value);
        BindPrivacySwitch(showMessageContentSwitch, settings.ShowMessageContent, value => settings.ShowMessageContent = value);

        FindViewById<Button>(Resource.Id.button_notification_permissions)!.Click += (_, _) => ShowPermissionDialog();
        FindViewById<Button>(Resource.Id.button_test_notification)!.Click += (_, _) => SendTestNotification();
        AutoConnectionState.ConnectionChanged += OnConnectionChanged;
        UpdateConnectionStatus(AutoConnectionState.ConnectionType);
        UpdateNotificationStatus();
    }

    protected override void OnResume()
    {
        base.OnResume();
        UpdateConnectionStatus(AutoConnectionState.ConnectionType);
        UpdateNotificationStatus();

        if (refreshPermissionDialogOnResume)
        {
            refreshPermissionDialogOnResume = false;
            ShowPermissionDialog();
        }
    }

    protected override void OnDestroy()
    {
        AutoConnectionState.ConnectionChanged -= OnConnectionChanged;
        base.OnDestroy();
    }

    private static void BindSwitch(MaterialSwitch? materialSwitch, bool initialValue, Action<bool> save)
    {
        if (materialSwitch is null)
        {
            return;
        }

        materialSwitch.Checked = initialValue;
        materialSwitch.CheckedChange += (_, args) => save(args.IsChecked);
    }

    private void BindPrivacySwitch(MaterialSwitch? materialSwitch, bool initialValue, Action<bool> save)
    {
        BindSwitch(materialSwitch, initialValue, value =>
        {
            save(value);
            if (!value)
            {
                AutoNotificationHelper.ClearPublishedConversationData(this);
            }
        });
    }

    private void RequestNotificationAccess()
    {
        if (OperatingSystem.IsAndroidVersionAtLeast(33)
            && ContextCompat.CheckSelfPermission(this, Manifest.Permission.PostNotifications) != Permission.Granted)
        {
            RequestPermissions([Manifest.Permission.PostNotifications], PostNotificationsRequestCode);
            return;
        }

        if (NotificationManagerCompat.From(this)?.AreNotificationsEnabled() != true)
        {
            refreshPermissionDialogOnResume = true;
            var appNotificationSettings = new Intent(Settings.ActionAppNotificationSettings);
            appNotificationSettings.PutExtra(Settings.ExtraAppPackage, PackageName);
            StartActivity(appNotificationSettings);
            return;
        }

        if (!AutoNotificationHelper.HasListenerAccess(this))
        {
            refreshPermissionDialogOnResume = true;
            StartActivity(new Intent(Settings.ActionNotificationListenerSettings));
        }
        else if (!AutoNotificationHelper.IsChannelHigh(this))
        {
            OpenChannelSettings();
        }
    }

    public override void OnRequestPermissionsResult(int requestCode, string[] permissions, Permission[] grantResults)
    {
        base.OnRequestPermissionsResult(requestCode, permissions, grantResults);
        if (requestCode == PostNotificationsRequestCode)
        {
            UpdateNotificationStatus();
            if (grantResults.Length == 0 || grantResults[0] != Permission.Granted)
            {
                Toast.MakeText(
                    this,
                    "Zezwól na powiadomienia, aby MessengerAutoBridge mógł je wyświetlać.",
                    ToastLength.Long)?.Show();
                return;
            }

            RequestNotificationAccess();
        }
    }

    private void OpenChannelSettings()
    {
        refreshPermissionDialogOnResume = true;
        var intent = new Intent(Settings.ActionChannelNotificationSettings);
        intent.PutExtra(Settings.ExtraAppPackage, PackageName);
        intent.PutExtra(Settings.ExtraChannelId, AutoNotificationHelper.ChannelId);
        StartActivity(intent);
    }

    private void ShowPermissionDialog()
    {
        var postNotificationsGranted = !OperatingSystem.IsAndroidVersionAtLeast(33)
            || ContextCompat.CheckSelfPermission(this, Manifest.Permission.PostNotifications) == Permission.Granted;
        var appNotificationsEnabled = NotificationManagerCompat.From(this)?.AreNotificationsEnabled() == true;
        var listenerAccessGranted = AutoNotificationHelper.HasListenerAccess(this);
        var channelHigh = AutoNotificationHelper.IsChannelHigh(this);
        var allPermissionsGranted = postNotificationsGranted && appNotificationsEnabled && listenerAccessGranted && channelHigh;

        var postStatus = OperatingSystem.IsAndroidVersionAtLeast(33)
            ? !postNotificationsGranted ? "Nie przyznano" : appNotificationsEnabled ? "Przyznano" : "Powiadomienia aplikacji są wyłączone"
            : appNotificationsEnabled ? "Włączone" : "Powiadomienia aplikacji są wyłączone";
        var listenerStatus = listenerAccessGranted ? "Przyznano" : "Nie przyznano";
        var message = $"Publikowanie powiadomień: {postStatus}\nDostęp do powiadomień Messengera: {listenerStatus}\nKanał powiadomień: {GetChannelStatus()}";

        var dialogBuilder = new AlertDialog.Builder(this);
        dialogBuilder.SetTitle("Uprawnienia powiadomień");
        dialogBuilder.SetMessage(message);
        dialogBuilder.SetNegativeButton("Zamknij", (_, _) => { });
        dialogBuilder.SetPositiveButton(allPermissionsGranted ? "Gotowe" : "Kontynuuj", (_, _) =>
        {
            if (!allPermissionsGranted)
            {
                RequestNotificationAccess();
            }
        });
        dialogBuilder.Show();
    }

    private void SendTestNotification()
    {
        if (!AutoNotificationHelper.CanPostNotifications(this))
        {
            ShowPermissionDialog();
            return;
        }

        if (!AutoNotificationHelper.IsChannelEnabled(this))
        {
            OpenChannelSettings();
            return;
        }

        using var mockAvatar = CreateTestAvatar();
        if (!AutoNotificationHelper.SendBridgeNotification(
            this,
            "Jan Kowalski",
            "Cześć! To jest testowa wiadomość z Messengera.",
            mockAvatar))
        {
            Toast.MakeText(this, "Nie udało się wysłać powiadomienia testowego.", ToastLength.Short)?.Show();
        }
    }

    private static Bitmap CreateTestAvatar()
    {
        const int size = 128;
        var bitmap = Bitmap.CreateBitmap(size, size, Bitmap.Config.Argb8888!);
        using var canvas = new Canvas(bitmap);
        using var backgroundPaint = new Paint(PaintFlags.AntiAlias)
        {
            Color = Color.Rgb(76, 110, 245)
        };
        canvas.DrawCircle(size / 2f, size / 2f, size / 2f, backgroundPaint);

        using var paint = new Paint(PaintFlags.AntiAlias)
        {
            Color = Color.White,
            TextAlign = Paint.Align.Center,
            TextSize = 42f,
        };
        paint.SetTypeface(Typeface.Create("sans-serif-medium", TypefaceStyle.Bold));

        var baseline = (size - (paint.Ascent() + paint.Descent())) / 2f;
        canvas.DrawText("JK", size / 2f, baseline, paint);
        return bitmap;
    }

    private void OnConnectionChanged(int connectionType)
    {
        RunOnUiThread(() => UpdateConnectionStatus(connectionType));
    }

    private void UpdateConnectionStatus(int connectionType)
    {
        var connected = connectionType == CarConnection.ConnectionTypeProjection;
        connectionIndicator?.SetBackgroundResource(connected
            ? Resource.Drawable.connection_connected
            : Resource.Drawable.connection_disconnected);

        if (connectionStatus is not null)
        {
            var description = connectionType switch
            {
                CarConnection.ConnectionTypeNotConnected => "Rozłączono",
                CarConnection.ConnectionTypeNative => "Android Automotive OS",
                CarConnection.ConnectionTypeProjection => "Android Auto aktywne",
                _ => "Nieznany stan"
            };
            connectionStatus.Text = $"CarConnection: {connectionType} - {description}";
        }
    }

    private void UpdateNotificationStatus()
    {
        if (listenerStatus is not null)
        {
            listenerStatus.Text = "Dostęp do powiadomień: "
                + (AutoNotificationHelper.HasListenerAccess(this) ? "AKTYWNY" : "BRAK");
        }
        if (postPermissionStatus is not null)
        {
            var permission = !OperatingSystem.IsAndroidVersionAtLeast(33) ? "NIEWYMAGANE"
                : AutoNotificationHelper.HasPostNotificationPermission(this) ? "PRZYZNANE" : "BRAK";
            postPermissionStatus.Text = $"POST_NOTIFICATIONS: {permission}";
        }
        if (channelStatus is not null)
        {
            channelStatus.Text = $"Kanał powiadomień: {GetChannelStatus()}";
        }
    }

    private string GetChannelStatus() =>
        !AutoNotificationHelper.CanPostNotifications(this) || !AutoNotificationHelper.IsChannelEnabled(this)
            ? "WYŁĄCZONY"
            : AutoNotificationHelper.IsChannelHigh(this) ? "WYSOKA WAŻNOŚĆ" : "OBNIŻONA WAŻNOŚĆ";
}
