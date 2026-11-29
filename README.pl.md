# MessengerAutoBridge – przywróć powiadomienia Facebook Messengera w Android Auto

**Polska dokumentacja · [English version](README.md)**

MessengerAutoBridge przywraca brakujące powiadomienia Facebook Messengera w Android Auto. To darmowa, otwartoźródłowa aplikacja Android 10+, która przekazuje powiadomienia wiadomości bez roota i bez modyfikowania oficjalnej aplikacji Messenger. Autor potwierdza działanie na prawdziwym sprzęcie Android Auto.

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

Autor potwierdza działanie aplikacji na prawdziwym sprzęcie Android Auto; testy obejmowały też Android Auto Desktop Head Unit. Nie gwarantuje to działania na każdym telefonie, wydaniu Android Auto ani jednostce samochodowej. Używaj testowego powiadomienia i konfiguruj aplikację przed jazdą, gdy samochód jest zaparkowany.

### FAQ: powiadomienia Messengera w Android Auto

**Dlaczego Messenger nie pokazuje powiadomień w Android Auto?**

Android Auto może nie rozpoznawać powiadomień Messengera jako wiadomości. MessengerAutoBridge przechwytuje powiadomienie telefonu i publikuje je ponownie w formacie wiadomości obsługiwanym przez Android Auto.

**Jak przywrócić powiadomienia z Facebook Messengera w Android Auto?**

Zainstaluj APK z [najnowszego wydania](https://github.com/MiloszFor/MessengerAutoBridge/releases/latest), przyznaj dostęp do powiadomień, włącz powiadomienia Android Auto i sprawdź wysłaną z aplikacji wiadomość testową.

**Czy aplikacja wymaga roota lub przerobionego Messengera?**

Nie. Aplikacja nie wymaga roota ani modyfikacji APK Messengera.

**Czy można odsłuchać wiadomość lub odpowiedzieć z samochodu?**

Odczyt na głos obsługuje Android Auto zgodnie z jego ustawieniami. Odpowiadanie i oznaczanie jako przeczytane zależą od akcji dostępnych w oryginalnym powiadomieniu Messengera.

**Czy aplikacja była testowana w prawdziwym samochodzie?**

Autor potwierdza test na rzeczywistym sprzęcie Android Auto. Zachowanie może różnić się zależnie od telefonu, wersji Android Auto i jednostki samochodowej.
### Wymagania techniczne

- .NET 10 for Android (`net10.0-android`, C# 14)
- Android 10 (API 29) lub nowszy
- Facebook Messenger zainstalowany na telefonie
- Identyfikator aplikacji: `com.custom.messengerautobridge`

Projekt jest udostępniony na licencji MIT — szczegóły w pliku [LICENSE](LICENSE).

### Autor

**Miłosz Forystek** · [Strona internetowa](https://miloszforystek.pl) · [LinkedIn](https://www.linkedin.com/in/mi%C5%82osz-forystek-0b20862b1/)
