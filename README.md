# CodeArena

CodeArena is a Windows desktop application for managing programming contests, participants, submissions, announcements, and leaderboards. It is built with C# and Windows Forms on .NET 8 and stores contest data in an Oracle database.

## Features

- **Participant accounts:** registration, sign-in, profile information, and a participant dashboard.
- **Contest management:** create and manage contests, associate problems with contests, and handle participant registrations.
- **Contest workspace:** browse contest problems and enter solutions with a selected programming language.
- **Submission review:** administrators assign verdicts and scores to submitted entries.
- **Leaderboards:** view contest rankings and filter by university or search text.
- **Announcements:** create, edit, and view contest announcements.
- **Administration:** manage participants and review contest and submission statistics.

## Technology

| Component | Technology |
| --- | --- |
| Language | C# |
| Application framework | .NET 8 Windows Forms |
| Database | Oracle Database |
| Database provider | Oracle.ManagedDataAccess.Core 23.26.301 |
| Target platform | Windows x64 |

## Getting started

### Requirements

- Windows x64.
- A .NET SDK supporting `net8.0-windows`, or Visual Studio with the **.NET desktop development** workload and .NET 8 targeting support.
- Access to an Oracle database containing the application's schema and data.

The supplied project does not include database creation or seed scripts. An empty Oracle database alone is insufficient: the tables and columns referenced in `Data/OracleDataService.cs` must already exist. Database credentials and local database exports are intentionally excluded from this repository.

### Configure the database

Set `CODEARENA_ORACLE_CONNECTION_STRING` before launching the application. For example, in PowerShell:

```powershell
$env:CODEARENA_ORACLE_CONNECTION_STRING = 'User Id=your_user;Password=your_password;Data Source=localhost:1521/XEPDB1;'
```

Replace the example values with your own Oracle user, password, host, port, and service name. This command configures the current PowerShell session. Launch CodeArena from that session, or configure the variable in your local development environment. The application does not automatically read `.env` files.

### Build and run

```powershell
git clone https://github.com/Navx19/CodeArena.git
cd CodeArena
dotnet restore CodeArena.csproj
dotnet build CodeArena.csproj --configuration Release
dotnet run --project CodeArena.csproj
```

You can also open `CodeArena.sln` in Visual Studio. Ensure the database environment variable is available to the Visual Studio process before starting the application.

## Project structure

```text
CodeArena/
|-- Data/               # Database configuration, service interface, and Oracle queries
|-- Models/             # Contests, participants, problems, submissions, and rankings
|-- UI/
|   |-- Common/         # Shared theme and reusable UI components
|   |-- Controls/       # Dashboards and contest-management screens
|   `-- Forms/          # Sign-in and main application windows
|-- Program.cs          # Application entry point
|-- CodeArena.csproj
`-- CodeArena.sln
```

## Current implementation

CodeArena is an educational contest-management project. Submission verdicts and scores are set through the administrator review screen; the project does not include an automatic compiler, sandbox, or judging service.

The current submission insert persists submission metadata, verdict, and score. Entered solution text is returned in the in-memory submission object but is not persisted by that insert. Authentication follows the existing database password-comparison design and would need further work before production deployment.

## Author

Naiyer Nur Fairoz — [Navx19](https://github.com/Navx19)
