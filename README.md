# Festival Operations — COMP1551 Task 3

C# 3-tier MVC application (.NET 8) backed by SQL Server, providing both a **Console App** (`FestivalOps`) and a **Windows Forms App** (`FestivalOps.WindowsForm`) in one Visual Studio solution (`project/FestivalOps.slnx`).

## Run it

1. Install SQL Server LocalDB / Express (or Developer) and SQL Server Management Studio (SSMS).
2. In SSMS, connect, then open and execute `Database/databasescheme.sql`, then `Database/sampledata.sql` (F5 or Execute).
   This deletes and rebuilds the `festival_ops` database, so run both again whenever you want a clean start.
3. Open `project/FestivalOps.slnx` in Visual Studio 2022 or later (**File -> Open -> Project/Solution**). The first build downloads the `Microsoft.Data.SqlClient` package automatically.
4. In `FestivalOps/Repositories/DatabaseConfig.cs`, make `Server=` match the "Server name" in SSMS's login box (currently `(localdb)\MSSQLLocalDB`; or set the `FESTIVAL_DB` environment variable). Both the Console and Windows Forms apps share this setting and sign in with Windows authentication.
5. In Visual Studio Solution Explorer, right-click the UI you want to run and choose **Set as Startup Project**:
   - `FestivalOps` — runs the required menu-driven Console App.
   - `FestivalOps.WindowsForm` — runs the Windows Forms desktop UI (`FormPerson` + `FormCostReport`).
6. Press **F5**.

## Quick check

After step 2, in Command Prompt (not PowerShell) inside `project/FestivalOps`, run `dotnet run < tests\smoke-input.txt`.
It replays a full console session: adds a performer, a crew member and a vendor with deliberate mistakes,
then edits, deletes, searches, prints the cost report and exports a CSV. It should end with "Goodbye.".

## Where things are

| Project / Folder | Layer | Contents |
| --- | --- | --- |
| `FestivalOps/Models` | Model (MVC) | `Person` (abstract) and `Performer`, `Crew`, `Vendor`: encapsulation, inheritance, polymorphism |
| `FestivalOps/Views` | View (MVC), presentation layer | `ConsoleView`: all console input and output |
| `FestivalOps/Controllers` | Controller (MVC) | `PersonController`: console menu loop, calls the business layer |
| `FestivalOps.WindowsForm` | View (WinForms), presentation layer | `FormPerson` (CRUD, role filter, search, CSV export) and `FormCostReport` (cost summary dialog) |
| `FestivalOps/Services` | Business layer | `PersonService`: business rules, cost report, CSV export |
| `FestivalOps/Repositories` | Data access layer | `PersonRepository` (all SQL statements) and `DatabaseConfig` (shared connection string) |
| `FestivalOps/Database` | — | `databasescheme.sql` and `sampledata.sql` |

## Assumptions

- Exactly 2 genres per performer and 3 categories per vendor (the brief's example rule). Change
  `GenresRequired` / `CategoriesRequired` in `PersonService.cs` if your lecturer says otherwise.
- The vendor's "Name" field is stored as the stall's `BusinessName`.
- Edit cannot change a record's role; delete it and add it again instead.
