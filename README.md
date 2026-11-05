# Hotel Reservation Management System

A web-based **hotel reservation management system** developed with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core**, and **Microsoft SQL Server**. The project provides a management interface for hotels, rooms, customers, and reservations.

## Features

- **Hotel management:** Create, list, view, edit, and delete hotel records.
- **Room management:** Maintain room numbers, capacities, prices, and associated hotels.
- **Customer management:** Manage customer records through MVC forms.
- **Reservation management:** Create, view, update, and delete reservations with check-in and check-out dates.
- **Hotel-based room selection:** Dynamically load rooms associated with the selected hotel when creating a reservation.
- **Relational data:** Manage relationships between hotels, rooms, customers, and reservations using EF Core.
- **Responsive interface:** ASP.NET Core Razor views, Bootstrap, and JavaScript.

## Tech Stack

| Area | Technologies |
|---|---|
| Backend | C#, .NET 8, ASP.NET Core MVC |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Frontend | Razor Views, HTML, CSS, Bootstrap, JavaScript |
| Development | Visual Studio, EF Core Migrations |

## Data Model

The application includes four core entities:

- **Hotel:** Hotel name, city, address, description, and optional image.
- **Room:** Room number, capacity, price, optional image, and hotel relationship.
- **Customer:** Customer information.
- **Reservation:** Customer and room relationships, check-in date, and check-out date.

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server or SQL Server Express
- Visual Studio (recommended) or another .NET-compatible editor

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/Cgdscn/OtelRezervasyonSistemi.git
   cd OtelRezervasyonSistemi/OtelRezervasyonSistemi
   ```

2. Configure the **`DefaultConnection`** connection string in `appsettings.json`, local user secrets, or an environment variable for your SQL Server instance.

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Apply the database migrations:

   ```bash
   dotnet ef database update
   ```

   If necessary, install the EF Core CLI tool first: `dotnet tool install --global dotnet-ef`.

5. Start the application:

   ```bash
   dotnet run
   ```

6. Visit the local URL printed in the terminal.

## Project Structure

```text
OtelRezervasyonSistemi/
├── Controllers/       # Hotels, Rooms, Customers, Reservations
├── Data/              # Entity Framework Core DbContext
├── Models/            # Domain entities
├── ViewModels/        # Reservation and room view models
├── Views/             # Razor views grouped by feature
├── Migrations/        # EF Core database migrations
├── wwwroot/           # CSS, JavaScript, and static files
└── Program.cs         # Application configuration
```

## Notes

This project focuses on the **management and CRUD workflow** for reservations. Online payment integration, real-time availability guarantees, and a production-grade booking engine are not documented as implemented features.

## Author

[GitHub — Cgdscn](https://github.com/Cgdscn)
