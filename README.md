# KhataBook – Digital Udhaar Management System

KhataBook is an ASP.NET Core MVC web application designed to help shopkeepers manage customer records and track daily credit and payment transactions digitally.

## Features

- **Admin Authentication:** Admin setup and login functionality.
- **Dashboard:** Overview of customers, total amount given, total amount received, and outstanding balance.
- **Customer Management:** Add, view, edit, and delete customer records.
- **Customer Ledger:** View individual customer transaction history.
- **Transaction Management:** Record money given to and received from customers.
- **Automatic Balance Calculation:** Track outstanding customer balances.
- **Dark Theme UI:** Clean and user-friendly interface.

## Technologies Used

- ASP.NET Core MVC (.NET 10)
- C#
- Entity Framework Core
- Microsoft SQL Server
- Bootstrap 5
- HTML, CSS and JavaScript

## Project Structure

```text
KhataBook/
│
├── Controllers/
├── Data/
├── Models/
├── Services/
│   ├── Implementations/
│   └── Interfaces/
├── ViewModels/
├── Views/
├── wwwroot/
├── Program.cs
├── appsettings.json
└── KhataBook.csproj
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- Microsoft SQL Server
- Visual Studio 2022 or later

### Installation

1. Clone the repository:

```bash
git clone https://github.com/muhammadsaadat294-design/KhataBook.git
```

2. Open the project in Visual Studio.

3. Configure your SQL Server connection string in `appsettings.json`, matching the configuration used in `Program.cs`.

4. Make sure your SQL Server database is created and accessible.

5. Restore NuGet packages:

```bash
dotnet restore
```

6. Run the application:

```bash
dotnet run
```
## Purpose

The purpose of KhataBook is to provide a simple digital alternative to manual udhaar registers, making customer balances and transaction records easier to manage.

## Developer

**Muhammad Saadat**

GitHub: [muhammadsaadat294-design](https://github.com/muhammadsaadat294-design)

Project Repository: [KhataBook](https://github.com/muhammadsaadat294-design/KhataBook)
