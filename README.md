# Bioskop API: test opterećenja (NBomber)

Projekat iz predmeta Napredne .NET tehnologije (FON, ISIT).
Tema 1: Test opterećenja, kako se aplikacija ponaša kad je koristi mnogo ljudi.
Domen: prodaja bioskopskih karata.

## Struktura

| Projekat | Uloga |
|---|---|
| `Domain` | Entiteti: Film, Sala, Sediste (StandardnoSediste, VipSediste), Projekcija, Karta. Bez paketa. |
| `Application` | CQRS (MediatR), validacija (FluentValidation), interfejsi repozitorijuma i servisa |
| `Infrastructure` | EF Core i SQL Server, repozitorijumi, Unit of Work, Identity, seed podataka |
| `CinemaAPI` (folder `BioskopAPI`) | Kontroleri, JWT autentifikacija, globalna obrada grešaka |
| `LoadTests` | NBomber scenariji i automatsko merenje |

Zavisnosti idu ka centru (Onion): `CinemaAPI → Application, Infrastructure`, `Infrastructure → Application → Domain`.

## Preduslovi

- .NET 10 SDK, Visual Studio 2026
- SQL Server LocalDB: `(localdb)\mssqllocaldb` (connection string je u `appsettings.json`)

## Pokretanje

1. Ključ za potpis JWT tokena čuva se u User Secrets i ne ide u git:
   ```
   dotnet user-secrets set "Jwt:Key" "<nasumican-kljuc-od-bar-32-karaktera>" --project Cinema/BioskopAPI
   ```
   Isto može i iz Visual Studio-a: desni klik na `CinemaAPI` → Manage User Secrets.
2. Baza i početni podaci (Package Manager Console):
   ```
   Update-Database -Project Infrastructure -StartupProject CinemaAPI
   ```
   Seed: 12 filmova, 8 sala sa po 180 sedišta (redovi 11 i 12 su VIP), 560 projekcija u narednih 14 dana, admin i 100 test kupaca.
3. API pokrenuti sa profilom `http` (`http://localhost:5249`). Ručni testovi su u `.http` fajlu u API projektu. Posle prijave token se nalepi u `@adminToken` ili `@kupacToken`.

Test nalozi:

| Email | Lozinka | Uloga |
|---|---|---|
| `admin@bioskop.rs` | `Admin123!` | Admin |
| `kupac001@test.rs` … `kupac100@test.rs` | `Test123!` | Kupac |

## Endpointi

| Metoda | Putanja | Pristup |
|---|---|---|
| GET | `/api/projekcije/{id}/slobodna-mesta` | javno |
| POST | `/api/karte` | prijavljen korisnik |
| GET | `/api/karte/moje` | prijavljen korisnik |
| POST | `/api/auth/prijava`, `/api/auth/registracija` | javno |
| GET | `/api/filmovi`, `/api/sale`, `/api/projekcije` | javno |
| POST, PUT, DELETE | `/api/filmovi`, POST `/api/projekcije` | samo Admin |

## Merenje

Terminal 1 (API u Release režimu, bez detaljnog logovanja):
```
cd Cinema/BioskopAPI
dotnet run -c Release --launch-profile loadtest
```
Terminal 2:
```
cd Cinema/LoadTests
dotnet run -c Release -- B proba   # brza provera: 5 korisnika, 10 s
dotnet run -c Release -- B         # ceo eksperiment, oko 13 minuta
```

- Scenario `slobodna_mesta`: GET slobodnih mesta za nasumičnu od 50 budućih projekcija.
- Scenario `kupovina`: „premijera“, svi korisnici kupuju nasumična sedišta iste projekcije (180 mesta).
- Uslovi: 5, 100 i 1000 istovremenih korisnika (zatvoreni model, `KeepConstant`), 30 s po merenju, 3 ponavljanja, tabela Karte prazna pre svakog merenja, zagrevanje pre prvog merenja.
- Rezultati: `Cinema/LoadTests/results/<verzija>/rezime.csv` i NBomber izveštaji (md i csv; HTML se ne čuva u gitu).

## Verzije A i B

| | A (tag `verzija-a`) | B (tag `verzija-b`) |
|---|---|---|
| Kupovina | provera pa upis, bez jedinstvenog indeksa | + jedinstveni indeks `(ProjekcijaId, SedisteId)`, SQL greška 2601/2627 → 409 |
| Slobodna mesta | 3 upita, praćeni entiteti | 1 upit direktno u DTO, `AsNoTracking` |

Najvažniji rezultati (medijana 3 ponavljanja, 1000 korisnika):

| | A | B |
|---|---|---|
| Slobodna mesta: RPS / p95 | 4.166 / 317 ms | 9.611 / 142 ms |
| Kupovina: duplo prodatih sedišta | 12–21 | 0 |
| Kupovina: prodato karata (180 mesta) | 195–201 | 180 |

Ponovno merenje verzije A (migraciju vraćati dok je kod na verziji B):
```
Update-Database -Migration BioskopModel -Project Infrastructure -StartupProject CinemaAPI
git checkout verzija-a
(merenje: dotnet run -c Release -- A)
git checkout main
Update-Database -Project Infrastructure -StartupProject CinemaAPI
```

## Napomene

- NBomber je besplatan za ličnu upotrebu; ovo je studentski projekat.
- Ograničenje merenja: generator opterećenja, API i baza rade na istom računaru, a LocalDB koristi najviše 4 jezgra.
