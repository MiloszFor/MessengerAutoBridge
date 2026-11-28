# MessengerAutoBridge

**Języki / Languages:** [Polski](#polski) · [English](#english)

## Polski

MessengerAutoBridge to aplikacja na Androida, która nasłuchuje powiadomień z Facebook Messengera i publikuje je ponownie jako powiadomienia w stylu rozmowy (`MessagingStyle`). Dzięki temu Android Auto może obsłużyć je jako wiadomości, z opcją odczytania i odpowiedzi z poziomu samochodu. Aplikacja nie wysyła wiadomości na serwer ani nie przechowuje ich w zewnętrznej usłudze.

### Pobieranie

Pobierz plik **MessengerAutoBridge.apk** z [najnowszego wydania](https://github.com/MiloszFor/MessengerAutoBridge/releases/latest). APK jest kompilacją Release dla Androida i nie wymaga .NET na telefonie.

### Instalacja i konfiguracja krok po kroku

1. Pobierz APK na telefon i otwórz go. Jeśli Android zablokuje instalację, wybierz **Ustawienia** w komunikacie i zezwól aplikacji, z której otwierasz plik (np. Chrome lub Pliki), na **Instalowanie nieznanych aplikacji**. Wróć do instalatora i dokończ instalację.
2. Otwórz **MessengerAutoBridge** z listy aplikacji.
3. Naciśnij **Uprawnienia powiadomień**. Włącz systemową zgodę na powiadomienia aplikacji. Na Androidzie 13 lub nowszym zaakceptuj okno **Zezwolić aplikacji MessengerAutoBridge na wysyłanie powiadomień?**.
4. Wróć do aplikacji i ponownie naciśnij **Uprawnienia powiadomień**. Otworzą się ustawienia **Dostęp do powiadomień**. Wybierz **MessengerAutoBridge**, włącz dostęp i potwierdź systemowy komunikat. To uprawnienie jest konieczne, aby odczytywać powiadomienia Messengera.
5. W ustawieniach Androida otwórz **Ustawienia → Aplikacje → MessengerAutoBridge → Powiadomienia**. Włącz powiadomienia aplikacji oraz kanał **Wiadomości z Messengera**. Jeśli system pokazuje poziom ważności, ustaw **Wysoka**. Na telefonach Motorola nazwy lub położenie pozycji mogą nieznacznie różnić się między wersjami Androida; wyszukaj w Ustawieniach frazę „Dostęp do powiadomień” albo „MessengerAutoBridge”. Nie wyciszaj ani nie blokuj kanału.
6. W aplikacji sprawdź panel diagnostyczny: **Dostęp do powiadomień: AKTYWNY**, **POST_NOTIFICATIONS: PRZYZNANE** (na Androidzie 12 i starszym będzie **NIEWYMAGANE**) oraz kanał **WYSOKA WAŻNOŚĆ**.
7. Włącz przełącznik **Włącz aplikację MessengerAutoBridge**. Domyślnie **Działaj tylko gdy aktywny jest Android Auto** jest włączone. Pozostaw je włączone, jeśli prawdziwe wiadomości mają być przekazywane wyłącznie podczas połączenia z autem; wyłącz je, jeśli mają być przekazywane również poza autem.
8. W telefonie otwórz **Android Auto → Ustawienia → Powiadomienia** i włącz **Pokazuj powiadomienia o wiadomościach**. Włącz też **Pokazuj pierwszy wiersz wiadomości**, jeśli chcesz widzieć podgląd treści. W zależności od wersji Androida ustawienia Android Auto mogą być dostępne przez **Ustawienia → Połączone urządzenia → Preferencje połączeń → Android Auto** albo przez wyszukiwarkę w Ustawieniach.
9. Jeśli Android Auto filtruje powiadomienia aplikacji spoza znanych źródeł, włącz **Zezwalaj na powiadomienia z nieznanych źródeł** w ustawieniach deweloperskich Android Auto. Aby je odkryć, otwórz ustawienia Android Auto, znajdź **Wersja** i naciśnij ją kilka razy, aż pojawi się potwierdzenie włączenia trybu deweloperskiego; następnie z menu **⋮** otwórz **Ustawienia deweloperskie**. Nazwy i dostępność tej opcji zależą od wersji Android Auto.
10. Połącz telefon z Android Auto. W aplikacji MessengerAutoBridge sprawdź, czy diagnostyka pokazuje **CarConnection: 2 - Android Auto aktywne**. Naciśnij **Wyślij testowe powiadomienie** i sprawdź ekran samochodu. Przycisk testowy wysyła próbkę także wtedy, gdy Android Auto nie jest aktywne.

### Ustawienia aplikacji

- **Włącz aplikację MessengerAutoBridge** — zatrzymuje przekazywanie wiadomości; po wyłączeniu aplikacja usuwa swoje bieżące powiadomienia.
- **Działaj tylko gdy aktywny jest Android Auto** — ogranicza prawdziwe powiadomienia z Messengera do aktywnego połączenia z Android Auto. Nie blokuje przycisku testowego.
- **Wyświetlaj kto wysłał (nazwa)** — ukrywa nazwę nadawcy, gdy jest wyłączone.
- **Wyświetlaj awatar nadawcy** — ukrywa awatar, gdy jest wyłączone.
- **Wyświetlaj treść wiadomości** — zastępuje treść ogólnym tekstem, gdy jest wyłączone.

Ustawienia znajdziesz na ekranie aplikacji w telefonie. Android Auto pokazuje powiadomienia aplikacji jako elementy systemowego interfejsu samochodowego, a nie ekran konfiguracji MessengerAutoBridge.

### Rozwiązywanie problemów

- Jeśli diagnostyka wskazuje **BRAK** przy dostępie do powiadomień, otwórz przycisk **Uprawnienia powiadomień**, włącz dostęp i wróć do aplikacji.
- Jeśli kanał jest wyłączony lub ma obniżoną ważność, otwórz **Ustawienia → Aplikacje → MessengerAutoBridge → Powiadomienia → Wiadomości z Messengera** i zezwól na powiadomienia; ustaw wysoką ważność, jeśli jest dostępna.
- Jeśli test jest widoczny na telefonie, ale nie w samochodzie, sprawdź ustawienia powiadomień o wiadomościach Android Auto, opcję nieznanych źródeł oraz status CarConnection. Android Auto, telefon i jednostka samochodowa mogą dodatkowo ograniczać sposób wyświetlania banerów.
- Odczyt i odpowiedź z samochodu zależą od akcji dołączonych do źródłowego powiadomienia Messengera. Aplikacja przekazuje dostępną akcję Messengera; nie każda wersja powiadomienia musi ją udostępniać.

Test działania został wykonany z Android Auto Desktop Head Unit. Nie jest to gwarancja działania na każdym telefonie, wydaniu Android Auto ani jednostce samochodowej. Używaj testowego powiadomienia i konfiguruj aplikację przed jazdą, gdy samochód jest zaparkowany.

### Wymagania techniczne

- .NET 10 for Android (`net10.0-android`, C# 14)
- Android 10 (API 29) lub nowszy
- Facebook Messenger zainstalowany na telefonie
- Identyfikator aplikacji: `com.custom.messengerautobridge`

Projekt jest udostępniony na licencji MIT — szczegóły w pliku [LICENSE](LICENSE).

### Autor

**Miłosz Forystek** · [Strona internetowa](https://miloszforystek.pl) · [LinkedIn](https://www.linkedin.com/in/mi%C5%82osz-forystek-0b20862b1/)

## English

MessengerAutoBridge is an Android app that listens for Facebook Messenger notifications and republishes them as conversation-style (`MessagingStyle`) notifications. This lets Android Auto handle them as messages, with read and reply actions from the car. The app does not send messages to a server or store them in an external service.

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

Operation was tested with Android Auto Desktop Head Unit. This does not guarantee behavior on every phone, Android Auto version, or car head unit. Test and configure the app while the car is parked.

### Technical requirements

- .NET 10 for Android (`net10.0-android`, C# 14)
- Android 10 (API 29) or later
- Facebook Messenger installed on the phone
- Application ID: `com.custom.messengerautobridge`

This project is distributed under the MIT License. See [LICENSE](LICENSE).

### Author

**Miłosz Forystek** · [Website](https://miloszforystek.pl) · [LinkedIn](https://www.linkedin.com/in/mi%C5%82osz-forystek-0b20862b1/)
