# DeviceHub Lite

**No external DB needed.** ASP.NET Core 8 MVC + Identity + Roles, EF Core **SQLite** (single file `app.db`), Devices CRUD with search/filter/pagination, IMEI validation, and polished UI.

## Quick Start
```bash
# Restore & run
dotnet restore
dotnet run
```
The app creates `app.db` on first run and seeds Admin user (`admin@example.com` / `Admin#12345`), brands (Apple, Samsung, Google), providers (AT&T, T-Mobile, Boost Mobile, Cricket), and a couple of devices.

### Login
Use the seeded admin user above to create/edit/delete. Anonymous users can browse.

### Notes
- Uses `EnsureCreated()` for zero-migration setup. For production, switch to migrations.
- Styling via Bootswatch Cosmo + Bootstrap Icons.
- IMEI validation happens on client & server (Luhn and 15 digits).
