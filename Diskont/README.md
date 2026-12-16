# Diskont — Softversko inženjerstvo, Vežbe 9 (rešenje)

Novi projekat **BusinessLayer.Tests** (xUnit + Moq) sa unit testovima poslovne logike
i jednim integracionim testom.

| Fajl | Sadržaj |
|---|---|
| `BusinessLayer.Tests/ProductServiceTests.cs` | GetAvailable, Add (ispravan / prazno ime), Update nepostojećeg, `[Theory]` za cenu |
| `BusinessLayer.Tests/UserServiceTests.cs` | Add (postojeći e-mail / novi korisnik), SetStatus |
| `BusinessLayer.Tests/CategoryServiceTests.cs` | Add sa postojećim nazivom (samostalni zadatak 1) |
| `BusinessLayer.Tests/ProductIntegrationTests.cs` | integracioni test: pravi `ProductRepository` i baza DiskontDB |

## Pokretanje

- Visual Studio: **Test › Test Explorer › Run All Tests** (Ctrl+R, A).
- Terminal: `dotnet test`
- Samo unit testovi (bez baze): `dotnet test --filter "Category!=Integration"`

Integracioni test zahteva bazu DiskontDB (skripte iz foldera `Database`).
