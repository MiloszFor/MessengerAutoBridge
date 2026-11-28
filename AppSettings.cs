using Android.Content;

namespace MessengerAutoBridge;

public sealed class AppSettings
{
    private const string PreferencesName = "bridge_prefs";
    private const string BridgeEnabledKey = "bridge_enabled";
    private const string OnlyWhenAndroidAutoActiveKey = "only_when_android_auto_active";
    private const string ShowSenderNameKey = "show_sender_name";
    private const string ShowSenderAvatarKey = "show_sender_avatar";
    private const string ShowMessageContentKey = "show_message_content";

    private readonly ISharedPreferences preferences;

    public AppSettings(Context context)
    {
        ArgumentNullException.ThrowIfNull(context);
        preferences = context.GetSharedPreferences(PreferencesName, FileCreationMode.Private)
            ?? throw new InvalidOperationException("Nie można otworzyć ustawień aplikacji.");
    }

    public bool BridgeEnabled
    {
        get => preferences.GetBoolean(BridgeEnabledKey, true);
        set => preferences.Edit()?.PutBoolean(BridgeEnabledKey, value)?.Apply();
    }

    public bool OnlyWhenAndroidAutoActive
    {
        get => preferences.GetBoolean(OnlyWhenAndroidAutoActiveKey, true);
        set => preferences.Edit()?.PutBoolean(OnlyWhenAndroidAutoActiveKey, value)?.Apply();
    }

    public bool ShowSenderName
    {
        get => preferences.GetBoolean(ShowSenderNameKey, true);
        set => preferences.Edit()?.PutBoolean(ShowSenderNameKey, value)?.Apply();
    }

    public bool ShowSenderAvatar
    {
        get => preferences.GetBoolean(ShowSenderAvatarKey, true);
        set => preferences.Edit()?.PutBoolean(ShowSenderAvatarKey, value)?.Apply();
    }

    public bool ShowMessageContent
    {
        get => preferences.GetBoolean(ShowMessageContentKey, true);
        set => preferences.Edit()?.PutBoolean(ShowMessageContentKey, value)?.Apply();
    }

}
