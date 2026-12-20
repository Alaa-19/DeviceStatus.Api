# DeviceStatus.Api

A small ASP.NET Core minimal API that lists company PCs and their status, so
IT support can see at a glance which machines are online, offline or in repair.

This is a learning project. The computers are stored in a SQLite database,
which is created and filled with five invented sample PCs the first time the
API starts.

## Endpoints

| Method | URL | What it returns |
|---|---|---|
| GET | `/hello` | A short text to check that the API is running |
| GET | `/computers` | All computers |
| GET | `/computers/{name}` | The computer with that name, or **404 Not Found** if there is none |
| GET | `/computers?status={status}` | Computers with that status, or **400 Bad Request** if the status does not exist |

- Names and statuses are not case-sensitive: `/computers/pc01` and
  `?status=offline` work.
- Valid statuses: `Unknown`, `Offline`, `Online`, `InRepair`, `Removed`.
- Statuses are returned as text in the JSON, for example `"status": "Offline"`.

### Example

`GET /computers?status=Offline` returns:

```json
[
  {
    "id": 2,
    "name": "PC02",
    "status": "Offline",
    "macAddress": "00:1B:2B:3C:4D:5E",
    "manufacturer": "Dell",
    "model": "Dell Pro",
    "lastSeen": "2026-10-20T00:00:00"
  }
]
```

The real response contains every offline PC; this example shows one.

## How to run

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download).
2. Clone the repository and open a terminal in its folder.
3. Start the API:

   ```
   dotnet run
   ```

4. Open the address shown in the terminal after `Now listening on:`, adding a
   path from the table above, for example `http://localhost:<port>/computers`.

Press `Ctrl+C` in the terminal to stop it.

No database setup is needed. On startup, the API applies any missing
Entity Framework Core migrations, which creates `devicestatus.db` in the
project folder, and adds the sample PCs if the table is empty. To start again
from the sample data, stop the API and delete `devicestatus.db`.

## Built with

- C# and ASP.NET Core minimal APIs on .NET 10
- SQLite with Entity Framework Core 10 (migrations in the `Migrations` folder)

## Next steps

Planned for later stages:

- Add automated tests
- Build a React dashboard that shows the statuses
- Add login, so only authorised users can see the data
- Deploy the API online
