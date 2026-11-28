# MessengerAutoBridge

**Języki / Languages:** [Polski](#polski) · [English](#english)

## Polski

MessengerAutoBridge to aplikacja na Androida, która przechwytuje powiadomienia wiadomości z Facebook Messengera i publikuje je ponownie w formacie `MessagingStyle`, używanym przez Android Auto do obsługi powiadomień o wiadomościach. Aplikacja udostępnia także powiadomienie testowe, odpowiedź z poziomu powiadomienia oraz ustawienia prywatności.

### Pobieranie

Pobierz najnowszy APK z sekcji [Releases](https://github.com/MiloszFor/MessengerAutoBridge/releases/latest). Wybierz plik `MessengerAutoBridge.apk`.

### Instalacja i konfiguracja

1. Zainstaluj pobrany APK. Android może poprosić o zezwolenie na instalowanie aplikacji z tej przeglądarki.
2. Otwórz MessengerAutoBridge i przyznaj uprawnienie do wysyłania powiadomień.
3. W ustawieniach Androida włącz dostęp do powiadomień dla MessengerAutoBridge. Bez tego aplikacja nie odczyta powiadomień Messengera.
4. Pozostaw włączony kanał powiadomień MessengerAutoBridge i ustaw jego ważność na wysoką.
5. W Android Auto włącz obsługę powiadomień z nieznanych źródeł, jeśli ta opcja jest dostępna w Twojej wersji aplikacji.
6. Połącz telefon z Android Auto i użyj przycisku **Wyślij testowe powiadomienie**.

Aplikacja wymaga Androida 10 lub nowszego. Dostęp do powiadomień oraz publikowanie powiadomień są kontrolowane przez system Android i muszą być włączone ręcznie. Zachowanie Android Auto może zależeć od telefonu, wersji Androida i oprogramowania jednostki samochodowej. Test powiadomienia potwierdzono w Android Auto Desktop Head Unit; nie oznacza to testu na każdym telefonie ani samochodzie.

### Ustawienia prywatności

Na ekranie aplikacji można włączyć lub wyłączyć przekazywanie powiadomień, ograniczyć je do aktywnego Android Auto oraz ukryć nazwę nadawcy, awatar lub treść wiadomości.

### Informacje techniczne

- .NET 10 for Android (`net10.0-android`, C# 14)
- Minimalna wersja Androida: Android 10 (API 29)
- Identyfikator aplikacji: `com.custom.messengerautobridge`
- Powiadomienia źródłowe: Facebook Messenger (`com.facebook.orca`)

## English

MessengerAutoBridge is an Android app that listens for Facebook Messenger notifications and republishes message notifications using `MessagingStyle`, the format Android Auto uses for messaging notifications. The app also provides a test notification, notification-based reply actions, and privacy settings.

### Download

Get the latest APK from [Releases](https://github.com/MiloszFor/MessengerAutoBridge/releases/latest). Download `MessengerAutoBridge.apk`.

### Installation and setup

1. Install the downloaded APK. Android may ask you to allow app installs from your browser.
2. Open MessengerAutoBridge and grant notification permission.
3. In Android Settings, enable notification access for MessengerAutoBridge. The app cannot read Messenger notifications without it.
4. Keep the MessengerAutoBridge notification channel enabled and set its importance to high.
5. In Android Auto, enable notifications from unknown sources if that option is available in your version.
6. Connect your phone to Android Auto and tap **Send test notification**.

Android 10 or later is required. Notification access and the ability to post notifications are controlled by Android and must be enabled by the user. Android Auto behavior may vary by phone, Android version, and car head unit software. The test notification has been verified with Android Auto Desktop Head Unit; this does not mean it has been tested on every phone or car.

### Privacy settings

The app screen lets you enable or disable forwarding, restrict forwarding to an active Android Auto connection, and hide the sender name, avatar, or message content.

### Technical details

- .NET 10 for Android (`net10.0-android`, C# 14)
- Minimum Android version: Android 10 (API 29)
- Application ID: `com.custom.messengerautobridge`
- Source notifications: Facebook Messenger (`com.facebook.orca`)
