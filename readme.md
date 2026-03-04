# Entry Logger MVC App (.NET + MongoDB)

## Overview

This is a simple **ASP.NET Core MVC web application** that logs user visits.

Every time a user opens the **Home page**, the application stores:

* Date
* Time
* User IP Address

These details are saved in **MongoDB**.

When the user opens the **Privacy page**, the **latest stored entry** is displayed.

---

## Technologies Used

* ASP.NET Core MVC
* C#
* MongoDB
* Razor Views

---

## Project Structure

```
EntryLoggerApp
│
├── Controllers
│   └── HomeController.cs
│
├── Models
│   └── EntryLog.cs
│
├── Services
│   └── MongoDbService.cs
│
├── Views
│   └── Home
│       ├── Index.cshtml
│       └── Privacy.cshtml
│
├── appsettings.json
├── Program.cs
└── EntryLoggerApp.csproj
```

---

## How It Works

### Home Page

1. User visits the Home page.
2. The controller creates a new log entry.
3. The entry contains:

   * Current date
   * Current time
   * User IP address
4. The data is saved in MongoDB.

### Privacy Page

1. Controller retrieves the latest log entry.
2. The data is sent to the view.
3. The page displays the stored information.

---

## Requirements

Install the following before running the project:

* .NET SDK
* MongoDB Community Server

Check installation:

```
dotnet --version
```

---

## How to Run the Project

### Step 1 — Run the application

```
dotnet run
```

### Step 2 — Open in browser

```
https://localhost:5001
```

---