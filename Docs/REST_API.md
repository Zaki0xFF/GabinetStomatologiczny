# Projekt REST API - Gabinet Stomatologiczny

## Tryb demo (aktualny stan)

- JWT jest tymczasowo wyłączony.
- Wszystkie endpointy API są publiczne (brak wymogu tokena Bearer).
- Endpoint `POST /api/auth/login` sprawdza login i hasło, ale nie zwraca tokena.
- Dane konta administratora seedowane przy starcie: `admin` / `admin`.

## 1. Glowne zasoby API

- `auth` - logowanie i rejestracja kont
- `pacjenci` - dane pacjentow
- `lekarze` - dane lekarzy
- `uslugi` - katalog uslug i ceny
- `wizyty` - rezerwacje i opis leczenia

Relacje:
- jedna `wizyta` nalezy do jednego `pacjent`, jednego `lekarz` i jednej `usluga`

## 2. Lista endpointow REST API

| Metoda | Endpoint | Role | Opis |
|---|---|---|---|
| POST | /api/auth/login | Publiczne | Logowanie login/haslo (bez tokena) |
| POST | /api/auth/register | Publiczne | Tworzenie konta uzytkownika |
| GET | /api/pacjenci | Publiczne | Lista pacjentow |
| GET | /api/pacjenci/{id} | Publiczne | Szczegoly pacjenta |
| POST | /api/pacjenci | Publiczne | Dodanie pacjenta |
| PUT | /api/pacjenci/{id} | Publiczne | Edycja pacjenta |
| DELETE | /api/pacjenci/{id} | Publiczne | Usuniecie pacjenta |
| GET | /api/lekarze | Publiczne | Lista lekarzy |
| GET | /api/lekarze/{id} | Publiczne | Szczegoly lekarza |
| POST | /api/lekarze | Publiczne | Dodanie lekarza |
| PUT | /api/lekarze/{id} | Publiczne | Edycja lekarza |
| DELETE | /api/lekarze/{id} | Publiczne | Usuniecie lekarza |
| GET | /api/uslugi | Publiczne | Lista uslug |
| GET | /api/uslugi/{id} | Publiczne | Szczegoly uslugi |
| POST | /api/uslugi | Publiczne | Dodanie uslugi |
| PUT | /api/uslugi/{id} | Publiczne | Edycja uslugi |
| DELETE | /api/uslugi/{id} | Publiczne | Usuniecie uslugi |
| GET | /api/wizyty | Publiczne | Lista wizyt |
| GET | /api/wizyty/{id} | Publiczne | Szczegoly wizyty |
| POST | /api/wizyty | Publiczne | Dodanie wizyty |
| PUT | /api/wizyty/{id} | Publiczne | Edycja wizyty |
| DELETE | /api/wizyty/{id} | Publiczne | Usuniecie wizyty |

## 3. Tabela rol i uprawnien (RBAC)

Legenda: `TAK` - pelny dostep, `WARUNKOWO` - z ograniczeniem do swoich danych, `NIE` - brak dostepu.

| Operacja | Admin | Recepcja | Lekarz | Pacjent |
|---|---|---|---|---|
| Auth: login | TAK | TAK | TAK | TAK |
| Auth: register | TAK | NIE | NIE | NIE |
| Pacjenci: GET lista | TAK | TAK | NIE | NIE |
| Pacjenci: GET szczegoly | TAK | TAK | NIE | WARUNKOWO |
| Pacjenci: POST | TAK | TAK | NIE | NIE |
| Pacjenci: PUT | TAK | TAK | NIE | NIE |
| Pacjenci: DELETE | TAK | NIE | NIE | NIE |
| Lekarze: GET lista | TAK | TAK | TAK | NIE |
| Lekarze: GET szczegoly | TAK | TAK | WARUNKOWO | NIE |
| Lekarze: POST/PUT/DELETE | TAK | NIE | NIE | NIE |
| Uslugi: GET | TAK | TAK | TAK | TAK |
| Uslugi: POST/PUT/DELETE | TAK | NIE | NIE | NIE |
| Wizyty: GET lista | TAK | TAK | WARUNKOWO | WARUNKOWO |
| Wizyty: GET szczegoly | TAK | TAK | WARUNKOWO | WARUNKOWO |
| Wizyty: POST | TAK | TAK | NIE | NIE |
| Wizyty: PUT | TAK | TAK | WARUNKOWO | NIE |
| Wizyty: DELETE | TAK | NIE | NIE | NIE |

## 4. Krotki opis request/response

Przyklad logowania:

Request:
```json
POST /api/auth/login
{
  "username": "admin",
  "password": "admin"
}
```

Response 200:
```json
{
  "username": "admin",
  "role": "Admin"
}
```

Przyklad utworzenia pacjenta:

Request:
```json
POST /api/pacjenci
{
  "imieNazwisko": "Jan Kowalski",
  "telefon": "500600700"
}
```

Response 201:
```json
{
  "id": 1,
  "imieNazwisko": "Jan Kowalski",
  "telefon": "500600700"
}
```

Przyklad utworzenia wizyty:

Request:
```json
POST /api/wizyty
{
  "data": "2026-04-12T10:00:00",
  "opisLeczenia": "Kontrola",
  "pacjentId": 1,
  "lekarzId": 1,
  "uslugaId": 1
}
```

Response 201:
```json
{
  "id": 1,
  "data": "2026-04-12T10:00:00",
  "opisLeczenia": "Kontrola",
  "pacjentId": 1,
  "lekarzId": 1,
  "uslugaId": 1
}
```

Najczestsze statusy:
- `200 OK` - odczyt danych
- `201 Created` - utworzenie zasobu
- `204 No Content` - aktualizacja/usuniecie
- `400 Bad Request` - bledne dane
- `404 Not Found` - brak zasobu

## 5. Demo na zajeciach (Swagger)

1. Uruchom aplikacje (`dotnet run`).
2. Otworz `https://localhost:<port>/swagger`.
3. Wykonaj `POST /api/auth/login` dla konta admin (`admin` / `admin`).
4. Testuj endpointy CRUD bez kroku `Authorize` (JWT jest wylaczone w trybie demo).
