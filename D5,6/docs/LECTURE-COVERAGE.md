# Lecture-log coverage — ProofPocket

This guide maps the topics in the supplied lecture log to the implementation.

## 1. ASP.NET Core Identity
- `Program.cs`: `AddIdentity<ApplicationUser, IdentityRole>()`, EF stores, token providers, password rules and lockout settings.
- `Models/ApplicationUser.cs`: custom user fields and role names.
- `Controllers/AccountController.cs` + `Views/Account/*`: registration, login, logout, forgot/reset/change password, lockout and access denied.
- `Data/DbSeeder.cs`: creates `Admin` and `User` roles and a first administrator.
- Identity's `UserManager` creates/manages users and roles; `SignInManager` handles sign-in/sign-out.
- Identity's default tables include `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, claims, logins and tokens.
- This project uses MVC account views rather than scaffolded Razor Pages. To scaffold the built-in Identity Razor UI in Visual Studio: right-click the project > Add > New Scaffolded Item > Identity > choose the pages and the `ApplicationDbContext` > Add. The generated pages can then be edited under `Areas/Identity/Pages/Account`. Do not scaffold duplicate pages over the existing MVC Account routes without deciding which UI should own those routes.

## 2. Dependency Injection, interfaces and repositories
- `Repositories/IRepository.cs`, `IProductRepository.cs`, `ICategoryRepository.cs`, `IDashboardRepository.cs`: contracts.
- `Repository.cs`, `ProductRepository.cs`, `CategoryRepository.cs`, `DashboardRepository.cs`: implementations.
- `Program.cs`: `AddScoped` registrations. Controllers request interfaces through constructor injection.
- Benefits: loose coupling, easier testing/replacement, centralized lifetime management and separation of controller/business/data responsibilities.
- `Views/Dashboard/Index.cshtml` and `Views/Dashboard/Edit.cshtml` use partials; `_ProductFields.cshtml` is the reusable form partial.

## 3. Dapper and SQL
- `Repositories/DashboardRepository.cs` uses parameterized Dapper SQL (`QuerySingleAsync`) for dashboard aggregates and caches the result.
- `Repositories/DapperExamplesRepository.cs` demonstrates `Query`, `QueryAsync`, `QueryFirstOrDefaultAsync`, and `ExecuteAsync`. Parameters are passed as objects (e.g. `new { UserId = userId }`) to avoid SQL injection.
- EF Core is used for Identity and normal CRUD; Dapper is used for compact read queries.

## 4. AJAX, jQuery and partial updates
- Dashboard product add/edit/delete and Admin category/user actions use `fetch`, `FormData`, `X-Requested-With: XMLHttpRequest`, anti-forgery tokens and JSON responses.
- The product list row is inserted/removed in the DOM without a full page reload.
- jQuery + jQuery Validation + unobtrusive validation are loaded by `Views/Shared/_ValidationScriptsPartial.cshtml`.
- `Views/Shared/_ProductFields.cshtml` is a Razor partial. Razor partials can also be returned from a controller using `PartialView(...)` when an HTML fragment is preferred.
- Client-side code is loaded after DOM creation via the Scripts section and layout's `RenderSectionAsync`.

## 5. Database changes / migrations
- Add a property to the model (and matching validation/view-model field), then run:
  - Package Manager Console: `Add-Migration AddYourField`
  - `Update-Database`
  - Or CLI: `dotnet ef migrations add AddYourField` then `dotnet ef database update`.
- Update the relevant form, display view, repository mapping and validation as well. A model property alone does not create a complete feature.

## 6. Sessions
- `Program.cs`: `AddDistributedMemoryCache`, `AddSession`, cookie settings, then `UseSession` before endpoints.
- `AccountController` writes session values after successful login/register and clears them on logout. `DashboardController/SessionInfo?name=...` demonstrates query-string binding, `SetString`, `GetString` and `Session.Keys`; `RemoveSessionValue` demonstrates `Session.Remove`.
- `UserProfileViewComponent` writes profile name/email/role into session. Session is separate from Identity authentication cookies.

## 7. View Components
- `ViewComponents/UserProfileViewComponent.cs` loads the signed-in user with `UserManager` and returns `Views/Shared/Components/UserProfile/Default.cshtml`.
- Layouts invoke it with `@await Component.InvokeAsync("UserProfile")`. View components are reusable server-rendered UI units with their own logic; they are not partials.

## 8. SignalR real-time communication
- `Hubs/NotificationHub.cs` and `Services/NotificationService.cs`: authenticated user/admin groups and server-to-client notifications.
- `Hubs/ChatHub.cs`: `SendMessage` broadcasts a message to connected authenticated users.
- `Program.cs`: maps `/notificationHub` and `/chatHub`.
- User and admin layouts connect with SignalR JavaScript. The browser's SignalR client negotiates transport; WebSockets are preferred when available, with Server-Sent Events or Long Polling as fallbacks. A server can also force a transport in client configuration, but this app leaves negotiation enabled.

## 9. Caching
- `DashboardRepository` uses `IMemoryCache` with five-minute absolute expiry for user/admin dashboard aggregates. Controllers invalidate relevant keys after writes.
- `Services/CacheService.cs` demonstrates both `IMemoryCache` and `IDistributedCache`. `AddDistributedMemoryCache` is the development default; for multiple app instances, replace it with a shared provider such as Redis and configure the Redis package/connection.
- Cache hit: requested key exists and is returned without running the factory/query. Cache miss: factory/query runs and result is stored for the configured lifetime.
- Redis is not enabled by default; the distributed cache sample currently uses the in-process distributed-memory provider.

## 10. Authentication, roles, claims and policies
- Role-based authorization: `[Authorize(Roles = AppRoles.User)]` on `DashboardController`.
- Policy-based authorization: `ManageCatalog` policy in `Program.cs` requires both Admin role and `Permission=ManageCatalog` claim; `AdminController` uses this policy.
- Role membership is many-to-many through Identity's `AspNetUserRoles` join table. Claims store additional permissions/attributes without creating a new role for every permission.
- The seeder ensures the initial admin has the required permission claim.

## 11. Theme
- All brand colors are CSS custom properties at the top of `wwwroot/css/style.css`. Change `--brand-*`, `--accent`, `--canvas`, and `--surface` to retheme the site consistently.
