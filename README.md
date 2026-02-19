# RoleBasedAuthorizationDemo

An ASP.NET Core Web API demonstrating role-based authorization using JWT bearer tokens and resource-based authorization handlers.

Authorization is implemented using ASP.NET Core **policy-based auth** with **resource-based authorization handlers**, and `dotnet user-jwts` as a mock identity provider simulating OAuth2/OIDC token issuance.

## Access Rules

Entities have an `isShared` flag and are owned by a creator. Access is determined by claims in the JWT token (`sub`, `department`, `company`, `role`).

| Scenario | Read | Update | Delete |
|---|---|---|---|
| Owner | yes | yes | yes |
| Same dept + same org + isShared=true | yes | yes | yes |
| Same dept + same org + isShared=false | no | no | no |
| Different dept, same org | no | no | no |
| Different company | no | no | no |
| Admin, same org | yes | yes | yes |
| Admin, different org | no | no | no |

## Dependencies

- .NET 10
- SQL Server
- Entity Framework Core
- `Microsoft.AspNetCore.Authentication.JwtBearer`

## Getting Started

### 1. Configure connection string

Update `appsettings.json` with your SQL Server credentials:

```json
"ConnectionStrings": {
  "Default": "Server=<host>;Database=<dbname>;User Id=<user>;Password=<password>;Encrypt=False;"
}
```

### 2. Apply migrations

```bash
dotnet ef database update
```

### 3. Create test tokens

```bash
dotnet user-jwts create --name <name> --claim department=<value> --claim company=<value> --claim role=<user|admin>
```

### 4. Run

```bash
dotnet run
```

## Production Note

In production, replace `dotnet user-jwts` with a real identity provider. Update the JWT bearer configuration to point to your provider's OIDC endpoint, for example Azure Entra ID:

```csharp
options.Authority = "https://login.microsoftonline.com/{tenantId}/v2.0";
options.Audience  = "{your-app-client-id}";
```
