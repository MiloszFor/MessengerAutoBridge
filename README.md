# MessengerAutoBridge: Fix Facebook Messenger Notifications on Android Auto

**English documentation · [Polska wersja](README.pl.md)**

MessengerAutoBridge restores missing Facebook Messenger notifications on Android Auto. It is a free, open-source Android 10+ notification bridge that works without root and without modifying the official Messenger app. The project author confirms it has been tested on real Android Auto hardware.

### Download

Download **MessengerAutoBridge.apk** from the [latest release](https://github.com/MiloszFor/MessengerAutoBridge/releases/latest). The APK is a Release build for Android and does not require .NET on your phone.

### Installation and setup, step by step

1. Download the APK to your phone and open it. If Android blocks installation, tap **Settings** in the prompt and allow the app you used to open the file (for example, Chrome or Files) to **Install unknown apps**. Return to the installer and finish installing.
2. Open **MessengerAutoBridge** from your app list.
3. Tap **Notification permissions**. Grant the app's notification permission. On Android 13 or later, accept the **Allow MessengerAutoBridge to send you notifications?** prompt.
4. Return to the app and tap **Notification permissions** again. Android opens **Notification access** settings. Select **MessengerAutoBridge**, enable access, and confirm the system prompt. This permission is required to read Messenger notifications.
5. In Android Settings, open **Apps → MessengerAutoBridge → Notifications**. Enable app notifications and the **Wiadomości z Messengera** (Messenger messages) channel. If an importance level is available, set it to **High**. Menu names and locations can differ slightly across Android versions and Motorola phones; search Settings for “Notification access” or “MessengerAutoBridge”. Do not mute or block the channel.
6. Check the app's diagnostics: **Notification access: ACTIVE**, **POST_NOTIFICATIONS: GRANTED** (Android 12 and earlier show **NOT REQUIRED**), and channel **HIGH IMPORTANCE**.
7. Enable **Enable MessengerAutoBridge**. By default, **Only work when Android Auto is active** is on. Leave it on to forward real messages only while connected to the car, or turn it off to forward them outside the car too.
8. On your phone, open **Android Auto → Settings → Notifications** and enable **Show message notifications**. Also enable **Show first line of messages** to preview message text. Depending on the Android version, Android Auto settings may be under **Settings → Connected devices → Connection preferences → Android Auto**, or you can find them by searching Settings.
9. If Android Auto filters notifications from unfamiliar apps, enable **Allow notifications from unknown sources** in Android Auto developer settings. To reveal developer settings, open Android Auto settings, find **Version**, and tap it several times until developer mode is enabled; then open **Developer settings** from the **⋮** menu. The option's name and availability vary by Android Auto version.
10. Connect your phone to Android Auto. In MessengerAutoBridge, check that diagnostics show **CarConnection: 2 - Android Auto active**. Tap **Send test notification** and check the car display. The test button also sends a sample when Android Auto is not active.

### App settings

- **Enable MessengerAutoBridge** — stops forwarding; turning it off removes the app's current notifications.
- **Only work when Android Auto is active** — limits real Messenger notifications to an active Android Auto connection. It does not block the test button.
- **Show sender name** — hides the sender's name when disabled.
- **Show sender avatar** — hides the avatar when disabled.
- **Show message content** — replaces message text with a generic message when disabled.

These settings are on the app screen on your phone. Android Auto displays app notifications in the car's system interface; it does not provide a MessengerAutoBridge settings screen.

### Troubleshooting

- If notification access shows **MISSING**, tap **Notification permissions**, enable access, and return to the app.
- If the channel is disabled or its importance is reduced, open **Settings → Apps → MessengerAutoBridge → Notifications → Wiadomości z Messengera** and allow notifications; set importance to High if available.
- If the test appears on your phone but not in the car, check Android Auto message notification settings, the unknown sources option, and the CarConnection status. Android Auto, the phone, and the car head unit may also limit how message banners are presented.
- Read and reply actions from the car depend on actions supplied by the original Messenger notification. The app forwards the available Messenger action; some notification versions may not provide one.

The author confirms testing on real Android Auto hardware; testing also included Android Auto Desktop Head Unit. This does not guarantee behavior on every phone, Android Auto version, or car head unit. Test and configure the app while the car is parked.

### FAQ: Facebook Messenger notifications on Android Auto

**Why are Facebook Messenger notifications not showing on Android Auto?**

Android Auto may not recognize Messenger notifications as messages. MessengerAutoBridge listens for the phone notification and republishes it in a messaging format Android Auto can handle.

**How do I fix missing Messenger notifications on Android Auto?**

Install the APK from the [latest release](https://github.com/MiloszFor/MessengerAutoBridge/releases/latest), grant notification access, enable message notifications in Android Auto, and try the in-app test notification.

**Does MessengerAutoBridge require root or a modified Messenger app?**

No. It works without root and does not modify the official Messenger APK.

**Can Android Auto read messages aloud or reply to them?**

Android Auto handles read-aloud behavior according to its settings. Reply and mark-as-read actions depend on the actions supplied by the original Messenger notification.

**Has the app been tested on real Android Auto hardware?**

The project author confirms testing with real Android Auto hardware. Behavior may vary by phone, Android Auto version, and car head unit.
### Technical requirements

- .NET 10 for Android (`net10.0-android`, C# 14)
- Android 10 (API 29) or later
- Facebook Messenger installed on the phone
- Application ID: `com.custom.messengerautobridge`

This project is distributed under the MIT License. See [LICENSE](LICENSE).

### Author

**Miłosz Forystek** · [Website](https://miloszforystek.pl) · [LinkedIn](https://www.linkedin.com/in/mi%C5%82osz-forystek-0b20862b1/)
