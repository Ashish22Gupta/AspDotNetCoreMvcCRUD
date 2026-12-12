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
