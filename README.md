# 🏨 Guest Management CRUD - ASP.NET Core MVC

![Version](https://img.shields.io/badge/Version-1.0.0-blue)
![Status](https://img.shields.io/badge/Status-Portfolio%20Project-green)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-purple)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Database-red)

> ⚠️ **Disclaimer:** This is a personal learning and portfolio project. It demonstrates a complete Create, Read, Update, and Delete (CRUD) application built using **ADO.NET** (without Entity Framework) to show exactly how a web application talks to a database.

---

## 🔗 Links

- **Source code:** [github.com/Ashish22Gupta/AspDotNetCoreMvcCRUD](https://github.com/Ashish22Gupta/AspDotNetCoreMvcCRUD)

---

## 🚀 Features

This project is a complete Hotel Management Guest registration system. It includes:

- **Create:** A registration form that validates input (Required fields, Email format, Future Date prevention, and Duplicate Email checks) and saves data to SQL Server.
- **Read:** A dashboard that lists all registered guests in a clean Bootstrap table.
- **Update:** An edit page that pre-fills the guest's current data using a hidden `Id` field, updates the database, and prevents email duplication for other guests.
- **Delete:** A confirmation page that safely removes a guest using a POST request to prevent accidental deletions.
- **Architecture:** Clean separation of concerns using the MVC pattern and the Repository pattern. All SQL queries are parameterized to prevent SQL Injection.

---

## 🛠️ Tech Stack

| Technology             | Purpose                                                              |
| ---------------------- | -------------------------------------------------------------------- |
| **C# / .NET 8/10**     | Backend logic and language                                           |
| **ASP.NET Core MVC**   | Web framework (Controllers, Views, Models)                           |
| **ADO.NET**            | Direct database communication using `SqlConnection` and `SqlCommand` |
| **SQL Server Express** | Database engine                                                      |
| **Bootstrap 5**        | Frontend styling and responsive design                               |

---

## ⚙️ Getting Started & Setup Guide

If you are cloning this repository to run it on your own machine, follow these steps carefully.

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (Version 8.0 or 10.0)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [SQL Server Management Studio (SSMS)](https://learn.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)
- Visual Studio Code (with C# Dev Kit extension) or Visual Studio

### Step 1: Set up the Database

1. Open **SSMS** and connect to your SQL Server instance (e.g., `DESKTOP-XXXX\SQLEXPRESS`).
2. Open a **New Query** window.
3. Copy and paste the following SQL script to create the database and table:

```sql
-- 1) Create a new, empty database named HotelDB
CREATE DATABASE HotelDB;
GO -- tells SSMS "send everything above to the server now"

-- 2) Switch into HotelDB so the next commands run inside it
-- (without this, the table would be created in the "master" database)
USE HotelDB;
GO

-- 3) Create the Guests table. One row = one registered guest.
CREATE TABLE Guests (
    -- INT = whole number.
    -- IDENTITY(1,1) = SQL Server fills it: starts at 1, adds 1 for each new row.
    -- PRIMARY KEY = every row has a unique id, and lookups by Id are fast.
    Id INT IDENTITY(1,1) PRIMARY KEY,

    -- NVARCHAR = text that supports every language (Hindi, Marathi, etc.).
    -- (100) = at most 100 characters. NOT NULL = cannot be empty.
    Name NVARCHAR(100) NOT NULL,

    -- UNIQUE = the database itself refuses two guests with the same email.
    Email NVARCHAR(150) NOT NULL UNIQUE,

    -- DATE = only the date (2000-05-14), no time. Perfect for a birthday.
    DOB DATE NOT NULL,

    -- DATETIME2 = date + time. DEFAULT SYSDATETIME() = if we send no value,
    -- SQL Server stores the current date and time automatically.
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);

-- 4) Execute the query (F5) to create the table.
```

### Step 2: Clone the Repository

Open your terminal (PowerShell or Bash) and run:

```bash
git clone https://github.com/Ashish22Gupta/AspDotNetCoreMvcCRUD.git
cd AspDotNetCoreMvcCRUD
```

### Step 3: Update the Connection String

Open the `appsettings.json` file and update the `DefaultConnection` with your own SQL Server details:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Step 4: Install Dependencies & Run

Run the following commands in your terminal:

```bash
# Restore the SQL Client NuGet package
dotnet restore

# Run the application
dotnet run
```

Open your browser and navigate to the URL shown in the terminal (e.g., `http://localhost:5000/Guest/Index`).

---

## 📂 Project Structure

```text
AspDotNetCoreMvcCRUD/
├── Controllers/
│   └── GuestController.cs      # Handles HTTP requests and application logic
├── Data/
│   └── GuestRepository.cs      # Contains all ADO.NET SQL queries
├── Models/
│   └── Guest.cs                # Defines the Guest properties and Validation attributes
├── Views/
│   └── Guest/
│       ├── Register.cshtml     # Create form
│       ├── Index.cshtml        # Read/List table
│       ├── Edit.cshtml         # Update form
│       └── Delete.cshtml       # Delete confirmation page
├── appsettings.json            # Database connection string
└── Program.cs                  # Application entry point and Dependency Injection setup
```

> **Naming rule in MVC:** `/Guest/Register` → looks for `GuestController` → method `Register` → view `Views/Guest/Register.cshtml`. The folder name is the controller name without "Controller", and the file name is the action name.

For a deeper explanation of how the files work together, see [How It Works (Under the Hood)](#-how-it-works-under-the-hood) below.

---

## 📖 How It Works (Under the Hood)

This section explains how the pieces fit together, so the project works as a learning reference and not only as a demo.

**Contents**

1. [The Big Picture](#1-the-big-picture)
2. [The Request Flow](#2-the-request-flow)
3. [File-by-File Reference](#3-file-by-file-reference)
4. [The Role of `Program.cs`](#4-the-role-of-programcs)
5. [Dependency Injection Lifetimes](#5-dependency-injection-lifetimes)
6. [How `Guest.cs` Is Used](#6-how-guestcs-is-used)
7. [The Controller, Repository and Database Contract](#7-the-controller-repository-and-database-contract)
8. [ADO.NET Cheat Sheet](#8-adonet-cheat-sheet)
9. [The Three `Execute` Methods](#9-the-three-execute-methods)
10. [Post-Redirect-Get Pattern](#10-post-redirect-get-pattern)
11. [Validation: Client and Server](#11-validation-client-and-server)
12. [The Golden Rules](#12-the-golden-rules)
13. [Full CRUD Map](#13-full-crud-map)

---

### 1. The Big Picture

A guest fills a form → your C# code validates it → sends SQL to SQL Server → the browser is redirected to a list page.

```text
┌──────────────┐   1. POST /Guest/Register   ┌──────────────────────┐
│   Browser    │ ─────────────────────────▶  │   GuestController    │
│  (form)      │                             │  (the "waiter")      │
└──────────────┘                             └──────────┬───────────┘
       ▲                                                │
       │ 5. redirect + success                          │ 2. validate
       │                                                │    call _repo.Add()
       │                                                ▼
       │                                     ┌──────────────────────┐
       │                                     │  GuestRepository     │
       │                                     │  (the "storekeeper") │
       │                                     └──────────┬───────────┘
       │                                                │ 3. INSERT INTO ...
       │                                                ▼
       │                                     ┌──────────────────────┐
       │                                     │    SQL Server        │
       │                                     │   (HotelDB)          │
       │                                     └──────────────────────┘
```

Three layers, three responsibilities:

| Layer      | Class             | Knows about                    | Does NOT know about |
| ---------- | ----------------- | ------------------------------ | ------------------- |
| Controller | `GuestController` | HTTP, ModelState, Views        | SQL, connections    |
| Repository | `GuestRepository` | SQL, `SqlConnection`, parameters | HTTP, Views       |
| Model      | `Guest`           | Fields, validation rules       | Anything else       |

This separation is called **Separation of Concerns**, and it is the reason MVC exists.

---

### 2. The Request Flow

#### `GET /Guest/Register`: show the empty form

```text
Browser             ASP.NET             GuestController
   │
   │  GET /Guest/Register
   ├────────────────▶  routing sees "Guest" + "Register"
   │                   finds GuestController.Register()
   │                        │
   │                        │ [HttpGet] matches
   │                        ▼
   │                   return View()
   │                        │
   │                        │ searches Views/Guest/Register.cshtml
   │                        ▼
   │  ◀─── HTML page ───────┘
```

#### `POST /Guest/Register`: the form was submitted

```text
Browser (form POST)
   │
   ├─ ASP.NET sees [HttpPost]
   ├─ [ValidateAntiForgeryToken] check (runs first, before the action)
   ├─ Model binding: reads form fields → fills `Guest guest` automatically
   ├─ Attributes from Guest.cs run ([Required], [EmailAddress]...) → results go into ModelState
   ▼
GuestController.Register(Guest guest)
   │
   ├─ Extra rule: DOB not in future → ModelState.AddModelError
   ├─ Extra rule: Email not duplicate → _repo.EmailExists(...)
   │
   ├─ if (!ModelState.IsValid) → return View(guest)  ← red errors, user's typed data kept
   │
   ▼ ModelState valid
_repo.Add(guest)
   │
   ├─ new SqlConnection(_connectionString)
   ├─ new SqlCommand("INSERT INTO Guests...")
   ├─ add @Name, @Email, @DOB parameters
   ├─ conn.Open()
   └─ cmd.ExecuteNonQuery()
   │
   ▼
TempData["Success"] = "..."
return RedirectToAction(nameof(Index))    ← Post-Redirect-Get
   │
   ▼
Browser makes a NEW GET /Guest/Index  → shows the list
```

---

### 3. File-by-File Reference

#### `Models/Guest.cs`: the shape and the rules

```csharp
public class Guest
{
    public int Id { get; set; }                              // 1. data shape

    [Required(ErrorMessage = "Enter the Name!")]             // 2. validation
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Date of Birth")]                        // 3. UI hints
    public DateTime DOB { get; set; }
}
```

Three jobs in one class:

| Attribute / property           | Used by                  | Purpose                |
| ------------------------------ | ------------------------ | ---------------------- |
| `public int Id {get;set;}` etc. | Repository              | Read/write columns     |
| `[Required]`, `[EmailAddress]` | Controller + ModelState  | Validation             |
| `[Display]`, `[DataType]`      | Views (`asp-for`)        | Label text, input type |

> **Date format tip:** the HTML date box (`<input type="date">`) only accepts `yyyy-MM-dd`. With `ApplyFormatInEditMode = true`, the format string must be `{0:yyyy-MM-dd}`, otherwise the date box stays empty on the Edit page.

#### `Data/GuestRepository.cs`: the only class that knows SQL

The pattern is always identical:

```text
1. new SqlConnection(_connectionString)       // the phone line
2. new SqlCommand(sql, conn)                  // the question
3. cmd.Parameters.Add("@X", ...).Value = ...  // safe fill-in-the-blanks
4. conn.Open()                                // actually connect
5. cmd.ExecuteXxx()                           // run it
6. using var → auto-dispose                   // clean up
```

Every method follows it:

- `EmailExists` → `ExecuteScalar` (COUNT > 0)
- `EmailExistsForOtherGuest` → `ExecuteScalar` (COUNT > 0, ignoring the guest being edited)
- `Add` → `ExecuteNonQuery` (INSERT)
- `GetAll` → `ExecuteReader` (SELECT many)
- `GetById` → `ExecuteReader` (SELECT one, or `null`)
- `Update` → `ExecuteNonQuery` (UPDATE)
- `Delete` → `ExecuteNonQuery` (DELETE)

#### `Controllers/GuestController.cs`: the waiter

- Receives the request
- Checks `ModelState`
- Adds extra business rules that attributes can't express (no future DOB, no duplicate email)
- Calls `_repo.Xxx(...)`
- Returns a `View` or a `RedirectToAction`

**Never writes SQL. Never opens a connection.**

#### `appsettings.json`: connection string

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

- `Trusted_Connection=True` → log in with your Windows account
- `TrustServerCertificate=True` → accept the local self-signed certificate
- `\\` (double backslash in JSON) → because backslash is an escape character

#### Views (`Register`, `Index`, `Edit`, `Delete`)

- `@model ...` declares what type the page works with
- `asp-for` creates `<input name="..." id="..." value="...">` so model binding matches names
- `asp-validation-for` shows errors from `ModelState`
- `asp-action` + `asp-route-id` builds URLs to other actions
- `TempData["Success"]` is a one-shot flash message

---

### 4. The Role of `Program.cs`

`Program.cs` runs **once** at startup, then the app runs on what it set up. It is the wiring room of the app.

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();                                // ①
builder.Services.AddScoped<HotelManagementSystem.Data.GuestRepository>();  // ②

var app = builder.Build();
// ... UseRouting, MapControllerRoute ...
app.Run();
```

**Line ① `AddControllersWithViews()`: enable MVC**

Without it: app starts, but every URL returns 404. No routing, no model binding, no validation, no views, no tag helpers.

With it, all of this works:

- Routing: `/Guest/Register` → `GuestController.Register()`
- Model binding: form fields → `Guest guest`
- Validation attributes run automatically
- `[ValidateAntiForgeryToken]` check
- `TempData` survives a redirect
- `asp-for`, `asp-action`, `asp-validation-for`

**Line ② `AddScoped<GuestRepository>()`: register the repository**

Without it: crash on the first request:

```text
InvalidOperationException: Unable to resolve service for type
'GuestRepository' while attempting to activate 'GuestController'.
```

Why? Your controller constructor needs a repository:

```csharp
public GuestController(GuestRepository repo) { _repo = repo; }
```

You never wrote `new GuestRepository(...)`. So who creates it? ASP.NET, using the registry you populated in `Program.cs`.

#### The DI chain: where `IConfiguration` comes from

You also never wrote `new GuestRepository(config)`. The same DI system supplies it:

```text
Request arrives
  │
  ├─ ASP.NET: "I need to create a GuestController"
  ├─ Controller's constructor needs GuestRepository
  ├─ Service registry (Program.cs line ②): "Yes, create one Scoped"
  ├─ Creates GuestRepository, but its constructor needs IConfiguration
  ├─ ASP.NET already has IConfiguration (loaded from appsettings.json at startup)
  ├─ Passes it in
  ▼
GuestRepository's constructor: _connectionString = config.GetConnectionString("DefaultConnection")
```

So the chain is:

```text
appsettings.json  →  IConfiguration  →  GuestRepository._connectionString  →  SqlConnection
                (host loads)        (DI injects)                     (repository uses)
```

---

### 5. Dependency Injection Lifetimes

| Lifetime         | One instance per…           | Use for                     |
| ---------------- | --------------------------- | --------------------------- |
| `AddScoped`      | one HTTP request            | database classes (our case) |
| `AddSingleton`   | entire application lifetime | caches, app-wide config     |
| `AddTransient`   | every time it's asked for   | tiny stateless helpers      |

**Why Scoped for repositories?** Each HTTP request gets a fresh repository (no shared state between requests). Scoped is the standard lifetime for anything that touches the database.

---

### 6. How `Guest.cs` Is Used

`Guest` appears in three places, for three purposes.

#### A. As a data box: in `GuestRepository`

Coming **out of** the database (`GetAll`, `GetById`):

```csharp
return new Guest {
    Id    = reader.GetInt32(reader.GetOrdinal("Id")),
    Name  = reader.GetString(reader.GetOrdinal("Name")),
    Email = reader.GetString(reader.GetOrdinal("Email")),
    DOB   = reader.GetDateTime(reader.GetOrdinal("DOB"))
};
```

Going **into** the database (`Add`, `Update`):

```csharp
cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = guest.Name;
cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = guest.Email;
cmd.Parameters.Add("@DOB", SqlDbType.Date).Value = guest.DOB;
```

#### B. As a validation object: in the controller

```csharp
public IActionResult Register(Guest guest) {
    // Model binding filled `guest` from the form fields.
    // Attributes in Guest.cs already populated ModelState.
    if (!ModelState.IsValid) return View(guest);
    ...
}
```

#### C. As a UI description: in views

```html
<input asp-for="Name" />           <!-- reads property name = "Name" -->
<label asp-for="DOB" />            <!-- reads [Display(Name="Date of Birth")] -->
```

**Type ↔ SQL type contract:**

| C# property       | SQL column         | `SqlDbType`                 |
| ----------------- | ------------------ | --------------------------- |
| `int Id`          | `Id INT IDENTITY`  | `SqlDbType.Int`             |
| `string Name`     | `Name NVARCHAR(100)` | `SqlDbType.NVarChar, 100` |
| `string Email`    | `Email NVARCHAR(150)` | `SqlDbType.NVarChar, 150` |
| `DateTime DOB`    | `DOB DATE`         | `SqlDbType.Date`            |

Change `Guest.DOB` to `string` and the repository won't compile (`reader.GetDateTime(...)` no longer fits), so the contract is real.

---

### 7. The Controller, Repository and Database Contract

```text
┌────────────────────────────────┐
│  View (Razor)                  │  ← what user sees
│  @model Guest                  │
└────────────────┬───────────────┘
                 │ form POST
                 ▼
┌────────────────────────────────┐
│  Controller                    │  ← HTTP layer
│  reads ModelState, calls _repo │  ← knows no SQL
└────────────────┬───────────────┘
                 │ method calls
                 ▼
┌────────────────────────────────┐
│  Repository                    │  ← data layer
│  SQL, SqlConnection, params    │  ← knows no HTTP
└────────────────┬───────────────┘
                 │ SqlCommand
                 ▼
┌────────────────────────────────┐
│  SQL Server (HotelDB)          │  ← the real truth
└────────────────────────────────┘
```

`Guest` is the language all four layers speak. The controller passes `Guest` to the repository, the repository returns `Guest` to the controller, the view is typed `@model Guest`, and the DB columns match `Guest`'s properties. **One shape, four layers.**

---

### 8. ADO.NET Cheat Sheet

```csharp
// The 5-line pattern: EVERY repository method looks like this
using var conn = new SqlConnection(_connectionString);                // 1. phone line
using var cmd  = new SqlCommand(sql, conn);                           // 2. question
cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;  // 3. fill blanks
conn.Open();                                                          // 4. connect
var result = cmd.ExecuteXxx();                                        // 5. run
```

| Concept          | Meaning                                                    |
| ---------------- | ---------------------------------------------------------- |
| `SqlConnection`  | A single connection to SQL Server                          |
| `SqlCommand`     | A SQL statement to run on a connection                     |
| `SqlDataReader`  | Forward-only cursor for reading SELECT results             |
| `SqlDbType`      | The SQL data type (`Int`, `NVarChar`, `Date`, ...)         |
| Parameters       | Named placeholders `@X`, which are safe                    |
| `using var`      | Auto-dispose at end of method (even on error)              |
| `conn.Open()`    | The actual network round-trip. Delay it as late as possible |

**Always use parameters. NEVER string concatenation:**

```csharp
// ❌ NEVER: SQL injection vulnerability
"... WHERE Email = '" + email + "'"

// ✅ ALWAYS
"... WHERE Email = @Email"
cmd.Parameters.Add("@Email", ...).Value = email;
```

---

### 9. The Three `Execute` Methods

| Method               | Returns                              | Use for                                              |
| -------------------- | ------------------------------------ | ---------------------------------------------------- |
| `ExecuteScalar()`    | First column of first row (`object`) | `SELECT COUNT(1)`, `SELECT SUM(...)`, `INSERT ... OUTPUT` |
| `ExecuteNonQuery()`  | Number of rows affected (`int`)      | `INSERT`, `UPDATE`, `DELETE`                         |
| `ExecuteReader()`    | `SqlDataReader` (stream of rows)     | `SELECT` returning rows                              |

Example usages in our app:

```csharp
// EmailExists: scalar
return (int)cmd.ExecuteScalar() > 0;

// Add: non-query
cmd.ExecuteNonQuery();   // returns rows affected; ignored

// Update: non-query, check result
return cmd.ExecuteNonQuery() > 0;

// GetAll: reader
using var reader = cmd.ExecuteReader();
while (reader.Read()) { guests.Add(...); }
```

`reader.Read()` moves to the next row and returns `true` if one exists. `reader.GetOrdinal("ColumnName")` gives you the column index (calling it once before the loop is slightly faster, but it is fine here).

---

### 10. Post-Redirect-Get Pattern

After a successful POST, redirect to a GET page instead of returning a View directly.

```csharp
_repo.Add(guest);
TempData["Success"] = "Guest Registered";
return RedirectToAction(nameof(Index));   // ← browser makes a GET /Index
```

**Why?** If you `return View()` directly, the browser's last request is a POST. Press F5 and it re-POSTs, which creates duplicate rows.

By redirecting:

- The browser now shows a GET response
- F5 re-runs the GET, which is safe
- The POST is gone for good

`TempData` survives exactly one redirect and is then deleted. That's how the success message is shown once and disappears.

| Storage    | Lifetime                                  |
| ---------- | ----------------------------------------- |
| `ViewData` | current request only                      |
| `ViewBag`  | current request only                      |
| `TempData` | current + one next request (survives a redirect) |
| `Session`  | until expiry                              |

---

### 11. Validation: Client and Server

Two layers, both required.

**Client-side (fast, for user experience)**

`_ValidationScriptsPartial` adds jQuery unobtrusive validation. Attributes in `Guest.cs` are translated into JavaScript rules, so you see red text instantly as you type.

**Server-side (the real check)**

Before `Register(Guest guest)` runs, ASP.NET:

1. Model binding fills `guest` from the form fields
2. Runs all validation attributes and populates `ModelState`
3. Your method starts

Then you add your custom business rules:

```csharp
if (guest.DOB > DateTime.Today) ModelState.AddModelError(...);       // attribute can't express "not future"
if (_repo.EmailExists(guest.Email)) ModelState.AddModelError(...);   // needs the database
```

Finally:

```csharp
if (!ModelState.IsValid) return View(guest);   // re-show with errors
```

> ⚠️ **Never trust client-side validation alone.** A user can disable JavaScript or POST directly. Server-side checks are the real gate.

**The `&&` shortcut:**

```csharp
if (ModelState.IsValid && _repo.EmailExists(guest.Email))
```

If `IsValid` is false, `EmailExists` is not called, which saves a database round-trip. (`&&` short-circuits, so order matters: put the cheapest check first. A single `&` would evaluate both sides.)

---

### 12. The Golden Rules

1. The `SELECT` list defines the result columns. Include every column you call `GetOrdinal()` on.
2. Every repository method is the same 5 lines: connection → command → parameters → open → execute.
3. Always use `@parameters`, never string concatenation.
4. `using var` on connections, commands, and readers. Always.
5. The controller never writes SQL. The repository never reads HTTP.
6. `Program.cs` is the wiring room. Register controllers (`AddControllersWithViews`) and services (`AddScoped`).
7. After a successful POST, always `RedirectToAction`. Never `return View()` on success.
8. The model is a triple-purpose class: data shape + validation rules + UI hints.
9. Model binding maps form field `name` → property name. Keep them in sync via `asp-for`.
10. `ModelState.IsValid` is your server-side gate. Client-side validation is convenience only.
11. File name = action name. `Edit` action → `Edit.cshtml` in the matching `Views/<Controller>/` folder.
12. Non-nullable `DateTime` can't be "empty". If a field is optional, make it `DateTime?` / `int?`.
13. `TempData` = one redirect. `ViewData` = this request.
14. `AddScoped` for anything touching the database.
15. If the app starts but 404s → `AddControllersWithViews` is missing. If it crashes on the first request → a service isn't registered.

---

### 13. Full CRUD Map

| User intent              | HTTP | URL                | Controller action         | Repository call                       | View                |
| ------------------------ | ---- | ------------------ | ------------------------- | ------------------------------------- | ------------------- |
| Open the register form   | GET  | `/Guest/Register`  | `Register()`              | n/a                                   | `Register.cshtml`   |
| Submit the form          | POST | `/Guest/Register`  | `Register(Guest guest)`   | `EmailExists`, `Add`                  | redirect → `Index`  |
| See all guests           | GET  | `/Guest/Index`     | `Index()`                 | `GetAll`                              | `Index.cshtml`      |
| Open edit for guest #5   | GET  | `/Guest/Edit/5`    | `Edit(int id)`            | `GetById`                             | `Edit.cshtml`       |
| Submit the update        | POST | `/Guest/Edit`      | `Edit(Guest guest)`       | `EmailExistsForOtherGuest`, `Update`  | redirect → `Index`  |
| Confirm delete for #5    | GET  | `/Guest/Delete/5`  | `Delete(int id)`          | `GetById`                             | `Delete.cshtml`     |
| Execute delete           | POST | `/Guest/Delete`    | `DeleteConfirmed(int id)` | `Delete`                              | redirect → `Index`  |

**Route rule:** `{controller=Home}/{action=Index}/{id?}` in `Program.cs`. The `id` part is optional.
