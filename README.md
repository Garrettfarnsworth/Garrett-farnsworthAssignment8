# Online Bookstore

An online bookstore built with ASP.NET Core MVC: browse a seeded catalog of
books, add them to a session-backed shopping cart, and visit a Razor Pages
donate page. Data access goes through a repository interface
(`iBookRespository` → `EFBookRespository`) over Entity Framework Core with
SQLite, and the database is seeded on first run (`SeedData.cs`).

Built for a university web development course (spring 2021, group project).
Upgraded July 2026 from .NET Core 3.1 / EF 5 to **.NET 10 (LTS) / EF Core
10** with a minimal-hosting `Program.cs`; two latent bugs found during the
upgrade were fixed (the cart-summary view called a nonexistent
`ComputeTotalValue`, and the session cart deserialized the base `Cart` type
so cart contents never persisted).

## Stack

- ASP.NET Core MVC + Razor Pages on .NET 10 (C#)
- Entity Framework Core 10 with SQLite (`OnlineBooksDb.sqlite`, committed —
  it is the seeded app data)
- Bootstrap front end

## Running locally

Requires the .NET 10 SDK.

```bash
dotnet run
```

## Notes

The project is internally named `OnlineBookStore` (csproj/sln) — kept for
history; the folder name is the canonical app name.
