# LMSystem — Library Management System (ASP.NET Core MVC)

A hybrid project matching two tutorial sessions:

- **Books + Borrow/Return** — Entity Framework Core (`Books13`, `BorrowRecords13` tables,
  created by EF migrations).
- **Students, Librarians, Login, Dashboard** — raw ADO.NET (`SqlConnection`/`SqlCommand`)
  against `Students`, `Librarians`, and `logintab` tables (created manually with a SQL
  script, not migrations) — matching the second session exactly.

## What's included

- **Models**: `Book`, `BorrowRecord` (EF entities); `StudentModel`, `LibrarianModel`,
  `LoginModel`, `DashboardModel` (plain POCOs for the raw ADO.NET controllers)
- **Controllers**:
  - `BooksController` — full CRUD + links into Borrow/Return (EF Core)
  - `BorrowController` — Create/Return flow (EF Core)
  - `StudentController`, `LibrarianController` — CRUD via raw `SqlCommand` (no EF)
  - `LoginController` — `Index` (GET) + `Verify` (POST) checking username/password
    against an **in-memory list** (not a database query — matches the tutorial)
  - `DashboardController` — counts Students/Books13/Librarians/active BorrowRecords13
    via raw ADO.NET
- `LibraryContext` (EF Core `DbContext`) now manages **only** `Books13` and
  `BorrowRecords13`

## Prerequisites

- Visual Studio 2022 (or VS Code) with the **.NET 8 SDK**
- **SQL Server LocalDB** (installed automatically with Visual Studio's "ASP.NET and web development" workload)

## Setup steps

1. **Open the project** — double-click `LMSystem.csproj`, or `code .` in VS Code.

2. **Restore packages** (automatic in Visual Studio; otherwise `dotnet restore`).

3. **Check connection strings** in `appsettings.json` — both point at the same LocalDB
   database (`LMS`):
   ```json
   "LibraryContext": "Server=(localdb)\\MSSQLLocalDB;Database=LMS;...",
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LMS;..."
   ```
   `LibraryContext` is used by EF (Books/Borrow). `DefaultConnection` is used by the raw
   ADO.NET controllers (Students/Librarians). They're the same database, just accessed
   two different ways for two different tables.

4. **Create the EF-managed tables** (Books13, BorrowRecords13):
   ```
   dotnet tool install --global dotnet-ef   # first time only
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

5. **Create the raw-SQL tables** (Students, Librarians, logintab):
   Open `sql/setup_students_librarians_login.sql` in SSMS (connect to
   `(localdb)\MSSQLLocalDB`) and run the whole script against the `LMS` database. This
   creates the tables and seeds the same sample data from the PDF (5 students, 5
   librarians, 3 logintab rows).

6. **Run the app**
   ```
   dotnet run
   ```
   or press F5. Default route opens **Books** (`/Books/Index`).

## Logging in

The login check is intentionally simple, matching the tutorial:

- `LoginController.Verify` compares the submitted username/password against a
  **hardcoded in-memory list** in `PutValue()` — it does **not** query the `logintab`
  table, even though that table exists and is seeded.
- Only two accounts work: `admin` / `12345` and `mycodingproject` / `myc546`.
  (`my` / `myc` was inserted into `logintab` in the SQL script but isn't in the
  in-memory list, so it won't log in — that's a quirk carried over from the source
  material, not a bug on your end.)
- "Logout" just links back to the Login page — there's no session to clear, since this
  session's login doesn't set one.

## Try it out

1. Go to **Login**, sign in with `admin` / `12345` → lands on the **Dashboard** with
   live counts.
2. **Books** → Add/Edit/Delete/Borrow/Return still work exactly as before (EF Core).
3. **Students** / **Librarians** → Add, edit, delete rows directly against the SQL
   tables you created in step 5.

## Notes / things to flag to your instructor if asked

- Passwords are plain text in both the in-memory list and `logintab` — fine for this
  assignment, not for anything real.
- `StudentController.Delete` and `LibrarianController.Delete` are plain `GET` links
  (not POST), which isn't REST-safe (a search-engine crawler or forwarded link could
  trigger a delete) — this matches the PDF exactly, but worth knowing if you extend it.
- `DashboardController` uses a hardcoded connection string (also matching the PDF)
  instead of reading `DefaultConnection` from configuration — same caveat.
