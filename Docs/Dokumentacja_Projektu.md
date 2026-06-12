# Dokumentacja Projektu — Gabinet Stomatologiczny

## 1. Opis projektu

Aplikacja webowa do zarządzania gabinetem stomatologicznym. Umożliwia rejestrację pacjentów, lekarzy, usług oraz umawianie wizyt. Posiada panel administratora z wykresami statystyk, widżetem pogodowym i automatycznym przeliczaniem cen usług na EUR/USD.

Aplikacja działa jako system MVC (widoki Razor) z dodatkowym REST API dostępnym przez Swagger.

## 2. Stos technologiczny

| Warstwa | Technologia |
|---|---|
| Framework | ASP.NET Core (.NET 10) |
| Wzorzec | MVC + REST API |
| Baza danych | SQL Server (LocalDB) |
| ORM | Entity Framework Core 10.0.2 |
| Frontend | Razor Views, Bootstrap 5, Chart.js |
| Dokumentacja API | Swashbuckle (Swagger) 9.0.6 |
| Ikony | Bootstrap Icons 1.11.3 |
| Czcionki | Google Fonts (Plus Jakarta Sans) |

## 3. Użyte biblioteki NuGet

| Pakiet | Wersja | Przeznaczenie |
|---|---|---|
| `Microsoft.EntityFrameworkCore.SqlServer` | 10.0.2 | Provider bazy danych SQL Server |
| `Microsoft.EntityFrameworkCore.Tools` | 10.0.2 | Migracje i narzędzia EF Core |
| `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.2 | Obsługa tokenów JWT Bearer dla REST API |
| `Swashbuckle.AspNetCore` | 9.0.6 | Generowanie dokumentacji Swagger/OpenAPI |
| `Microsoft.Extensions.Caching.Memory` | wbudowany | Cache w pamięci dla kursów walut i pogody |

## 4. Zewnętrzne API

### NBP — Kursy walut (api.nbp.pl)

- **Endpoint:** `https://api.nbp.pl/api/exchangerates/rates/a/{waluta}/?format=json`
- **Użycie:** Pobieranie aktualnych kursów EUR i USD z tabeli A NBP
- **Cache:** Wyniki cachowane na 1 godzinę w `MemoryCache`
- **Fallback:** Przy braku połączenia stosowane są wartości domyślne (EUR = 4.30, USD = 4.00)
- **Wyświetlanie:** Ceny usług przeliczane i widoczne na stronie cennika

### Open-Meteo — Pogoda (api.open-meteo.com)

- **Endpoint:** `https://api.open-meteo.com/v1/forecast?latitude=52.2297&longitude=21.0122&current_weather=true`
- **Użycie:** Aktualna pogoda w Warszawie (temperatura, wiatr, kod pogody)
- **Cache:** 15 minut
- **Wyświetlanie:** Widżet na dashboardzie z ikoną dopasowaną do kodu pogody WMO

Oba API są publiczne, darmowe i nie wymagają klucza autoryzacyjnego.

## 5. Struktura bazy danych

Aplikacja korzysta z 5 tabel:

| Tabela | Opis |
|---|---|
| `Pacjenci` | Imię/nazwisko, telefon |
| `Lekarze` | Imię/nazwisko, specjalizacja |
| `Uslugi` | Nazwa zabiegu, cena w PLN |
| `Wizyty` | Data, opis leczenia, klucze obce do pacjenta/lekarza/usługi |
| `AppUsers` | Login, hash hasła, rola, opcjonalne powiązanie z pacjentem/lekarzem |

Kod C# używa polskich nazw klas (`Pacjent`, `Lekarz`, `Usluga`, `Wizyta`), co pozwala na bezpośrednie mapowanie do tabel bez potrzeby stosowania atrybutów `[Table]` i `[Column]`.

## 6. REST API

Aplikacja udostępnia REST API na endpointach:

| Zasób | Ścieżka | Metody |
|---|---|---|
| Autoryzacja | `/api/auth` | POST login, POST register |
| Pacjenci | `/api/pacjenci` | GET, GET/{id}, POST, PUT/{id}, DELETE/{id} |
| Lekarze | `/api/lekarze` | GET, GET/{id}, POST, PUT/{id}, DELETE/{id} |
| Usługi | `/api/uslugi` | GET, GET/{id}, POST, PUT/{id}, DELETE/{id} |
| Wizyty | `/api/wizyty` | GET, GET/{id}, POST, PUT/{id}, DELETE/{id} |

Dokumentacja interaktywna dostępna pod `/swagger` w trybie Development.

## 7. Bezpieczeństwo — obecny stan

| Mechanizm | Status |
|---|---|
| Hashowanie haseł | PBKDF2-SHA256 (100 000 iteracji, 16B salt, 32B hash) |
| Porównywanie hashy | `CryptographicOperations.FixedTimeEquals` (odporność na timing attack) |
| CSRF | Tokeny `[ValidateAntiForgeryToken]` w formularzach MVC |
| Walidacja danych | Atrybuty `[Required]`, `[MaxLength]`, `[Range]` na DTOs i modelach |
| Autoryzacja MVC | Włączona — wymaga zalogowania (Cookie Authentication), panel logowania `/Account/Login` |
| Autoryzacja API | Włączona — autoryzacja za pomocą tokenów JWT (Bearer Token w nagłówku) |
| HTTPS | Wymuszane w produkcji (`UseHttpsRedirection`, `UseHsts`) |

## 8. Znane podatności i ograniczenia

| Priorytet | Problem | Opis |
|---|---|---|
| Średni | Brak rate-limitingu | API nie ogranicza liczby żądań — narażone na brute-force logowania i DDoS |
| Średni | Seed admina w configu | Domyślne hasło `admin/admin` w `appsettings.json` — w produkcji powinno być zmienione lub usunięte |
| Niski | Brak logowania zdarzeń | Brak audytu operacji (kto usunął pacjenta, kto zmienił dane) |
| Niski | Brak paginacji | Listy pacjentów/wizyt zwracają wszystkie rekordy naraz |

## 9. Podatności naprawione w bieżącej wersji

| Co było | Co zostało zrobione |
|---|---|
| Brak autoryzacji REST API | Wprowadzono weryfikację tokenów JWT Bearer w kontrolerach API |
| Brak panelu logowania MVC | Dodano widok logowania z autoryzacją ciasteczkową (Cookie Auth) i defaultowym adminem |
| Duplikacja tagów HTML w _Layout.cshtml | Naprawiono zagnieżdżanie — usunięto zdublowane `</ul>` i `</div>` |
| Użycie słabego schematu hashowania (potencjalne) | Potwierdzono PBKDF2 z 100k iteracjami i FixedTimeEquals |
| Brak integracji zewnętrznych API | Dodano dwa publiczne API (NBP, Open-Meteo) z obsługą cache i fallback |
| Nieczytelne komentarze i boilerplate | Usunięto zbędne komentarze, pozostawiono naturalny kod |

## 10. Uruchomienie projektu

```
1. Wymagania: Visual Studio 2022, SQL Server LocalDB
2. Sklonuj repozytorium
3. Otwórz GabinetStomatologiczny.csproj w Visual Studio
4. Uruchom (F5) — migracje wykonają się automatycznie przy starcie
5. Panel Logowania: Logowanie domyślnym kontem admin: admin / admin
6. Autoryzacja API: Zdobądź token za pomocą POST /api/auth/login i użyj jako Bearer w Swagger (https://localhost:<port>/swagger)
```