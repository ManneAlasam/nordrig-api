# NordRig API

Ett REST-API för en webbutik med datorkomponenter, byggt som inlämningsuppgift i kursen Backend-utveckling 2.

**Teknik:** ASP.NET Core Minimal API, C#, .NET 10, Entity Framework Core och SQL Server LocalDB.

## Kom igång

1. Öppna lösningen `NordRig.slnx` i Visual Studio.
2. Skapa databasen. Öppna **Package Manager Console**, välj projektet NordRig och kör:
```
   Update-Database
```
   Databasen `NordRig` skapas på `(localdb)\MSSQLLocalDB`. Anslutningssträngen finns i `appsettings.json`.
3. Fyll databasen med demodata. Öppna `Data/SeedData.sql` och kör hela skriptet mot databasen `NordRig` (SQL Server Object Explorer, högerklicka på databasen och välj New Query). Skriptet lägger in 39 produkter i 9 kategorier med riktiga produkter och priser från Inet.se.
4. Starta appen med profilen **http** (`http://localhost:5243`).
5. Testa API:et i Scalar: <http://localhost:5243/scalar>

## Endpoints

### Produkter
| Metod | Route | Beskrivning |
|---|---|---|
| GET | `/api/products?page=1&pageSize=10` | Alla produkter, med paginering |
| GET | `/api/products?slug=...` | Produkter som matchar en slug (0 eller 1) |
| GET | `/api/products/{id}` | En produkt |
| POST | `/api/products` | Skapa en produkt (slug skapas av backend) |
| PATCH | `/api/products/{id}` | Ändra en produkt med JSON Patch |
| DELETE | `/api/products/{id}` | Ta bort en produkt |

### Kategorier
| Metod | Route | Beskrivning |
|---|---|---|
| GET | `/api/categories` | Alla kategorier med sina produkter |
| GET | `/api/categories?slug=...` | Kategorier som matchar en slug (0 eller 1) |
| GET | `/api/categories/{id}` | En kategori |
| POST | `/api/categories` | Skapa en kategori |
| PATCH | `/api/categories/{id}` | Ändra en kategori med JSON Patch |
| DELETE | `/api/categories/{id}` | Ta bort en kategori |
| POST | `/api/categories/{categoryId}/products/{productId}` | Lägg en produkt i en kategori |
| DELETE | `/api/categories/{categoryId}/products/{productId}` | Ta bort en produkt från en kategori |

### Varukorg
| Metod | Route | Beskrivning |
|---|---|---|
| POST | `/api/carts` | Skapa en tom varukorg |
| GET | `/api/carts/{id}` | Hämta en varukorg med rader och totalsumma |
| POST | `/api/carts/{id}/items` | Lägg till en produkt (finns den ökas antalet), antal 1–99 |
| PUT | `/api/carts/{id}/items/{productId}` | Sätt ett nytt antal på en rad, 1–99 |
| DELETE | `/api/carts/{id}/items/{productId}` | Ta bort en rad |
| DELETE | `/api/carts/{id}` | Ta bort hela varukorgen |

## Projektstruktur

- `Models` – entiteterna som blir tabeller
- `Dtos` – det som skickas in och ut (entiteter exponeras aldrig)
- `Services` – logik och databasfrågor
- `Endpoints` – alla routes
- `Data` – `ApplicationDbContext` och `SeedData.sql`
- `Migrations` – databasmigreringar från EF Core