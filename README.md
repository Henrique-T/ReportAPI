# ReportAPI

A simple ASP.NET Core Web API for managing reports, using SQL Server and Entity Framework Core.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [SQL Server Express LocalDB](https://docs.microsoft.com/en-us/sql/database-engine/configure-windows/sql-server-express-localdb)
- (Optional) [Visual Studio 2022+](https://visualstudio.microsoft.com/) or VS Code

## Setup Instructions

### 1. Clone the Repository

```bash
git clone <your-repo-url>
cd dotnet-api-quick/ReportAPI
```

### 2. Restore NuGet Packages

```bash
dotnet restore
```

### 3. Update the Database

This project uses Entity Framework Core migrations. To create the database and tables, run:

```bash
dotnet ef database update --project ReportAPI.csproj --startup-project ReportAPI.csproj
```

> **Note:** Ensure LocalDB is installed and running. The default connection string is for LocalDB. You can change it in `Secrets/MockSecretProvider.cs`.

### 4. Run the API

```bash
dotnet run --project ReportAPI.csproj
```

The API will be available at `https://localhost:5001` (or as shown in the console output).

### 5. API Endpoints

- `GET /api/reports?status={status}` — List reports, optionally filtered by status.
- `POST /api/reports` — Create a new report. Body: `{ "title": "...", "content": "...", "status": "..." }`

### 6. Swagger UI

Navigate to `https://localhost:5001/swagger` to explore and test the API interactively.

## Secret Management

- The connection string is retrieved via a mock secret provider simulating Azure Key Vault.
- To use a real secret store, implement `ISecretProvider` accordingly.

## Troubleshooting

- If you get errors about LocalDB, ensure it is installed and accessible on your system.
- For cross-platform development, consider using SQL Server in Docker or SQLite.

---

Feel free to open issues or contribute!
