# ProofPocket — Warranty Management System

ProofPocket is an ASP.NET Core 8 MVC application for tracking purchases and warranties. It includes user registration/login, role- and claim-protected admin tools, product CRUD, category management, AJAX updates, SignalR notifications and chat, Dapper dashboard queries, caching, sessions, repositories, partial views and a View Component.

## Run locally
**Requirements:** .NET 8 SDK and SQL Server LocalDB (Visual Studio) or a reachable SQL Server instance.

1. Open `appsettings.json` and confirm `ConnectionStrings:DefaultConnection`.
2. Change the seeded admin password before sharing/deploying the app. Do not commit production credentials.
3. From the `D4` directory:
   ```bash
   dotnet restore
   dotnet ef database update
   dotnet run
   ```
   `DbSeeder` also applies pending migrations on startup and creates roles, the initial admin and starter categories.
4. Open the HTTPS URL printed by `dotnet run`.

### Seeded admin (development only)
- Email: `admin@proofpocket.com`
- Password: `Admin@123`

Change `SeedAdmin` values in `appsettings.json` before the first run. This is a development convenience, not a production credential strategy.

## Main features
- User: register, login, logout, forgot/reset/change password, add/edit/delete own products, warranty status and expiry dashboard.
- Admin: overview, registered user management, add/edit/delete categories.
- AJAX: product and admin actions update without full page reload.
- SignalR: live user/admin notifications and authenticated community chat.
- Identity: password rules, lockout, role authorization and an admin permission claim.
- Data: EF Core SQL Server + Dapper parameterized queries.
- Caching: in-memory dashboard stats and an `IDistributedCache` example service.
- Session: user profile values and session configuration.
- UI: responsive maroon/cream theme with CSS variables for quick recoloring.

## Lecture mapping
See [`docs/LECTURE-COVERAGE.md`](docs/LECTURE-COVERAGE.md) for the topic-by-topic map, code locations and short explanations of Identity, DI, Dapper, AJAX, migrations, sessions, View Components, SignalR, caching, and role/claim/policy authorization.

## Database migrations
When adding a field:
1. Add the property to the entity model.
2. Add validation and a corresponding view-model field if the user edits it.
3. Update create/edit forms and display views.
4. Update repository mapping if values are mapped manually.
5. Run `dotnet ef migrations add DescriptiveMigrationName`.
6. Run `dotnet ef database update`.

## Important deployment notes
- Configure a real email sender for password reset; development currently displays a reset link on the confirmation page.
- Use HTTPS in production and move secrets/connection strings to environment variables or a secret store.
- The default `IDistributedCache` implementation is distributed-memory cache, not Redis. Configure a shared Redis provider if running multiple instances.
- Build/runtime verification requires a .NET 8 SDK and SQL Server connection. This environment did not have a usable `dotnet` CLI, so the source has been inspected and corrected but cannot be compiled or run here.
