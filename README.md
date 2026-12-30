# Saucy Integrated Reservation System 🍽️

A restaurant management web application built with ASP.NET Core MVC and PostgreSQL. Saucy brings table reservations, food ordering, payment tracking, and restaurant administration into one system.

## Features

### Customers
- Register and sign in
- Browse the menu and customize sauce selections
- Add items to a shopping cart
- Reserve tables and check reservation status
- Place dine-in or takeout orders
- Track orders and view order history
- Submit payment details and request refunds

### Administrators
- View reports and analytics
- Manage reservations and dining tables
- Manage menu items and availability
- Monitor orders, payments, and refund requests
- Manage customer, admin, and staff accounts

### Staff
- View incoming orders
- Update order progress
- Review order history

## Technology Stack

- **Backend:** ASP.NET Core MVC, C#, .NET 8
- **Database:** PostgreSQL with Entity Framework Core and Npgsql
- **Frontend:** Razor views, HTML, CSS, and JavaScript
- **Deployment:** Docker on Render
- **Database Hosting:** [Neon](https://neon.com) PostgreSQL, or the built-in demo database

## Requirements

For local development:

- .NET 8 SDK
- PostgreSQL (optional, because the app runs in demo mode without it)
- Git
- VS Code or Visual Studio

## Local Setup

### 1. Clone the repository

git clone https://github.com/raileytimple-dev/Saucy-Integrated-Reservation-System.git
cd Saucy-Integrated-Reservation-System/Saucy

### 2. Set up PostgreSQL (optional)

Create an empty database named `saucy_db`. The app creates its tables and sample data on first start.

Configure `ConnectionStrings:DefaultConnection` using .NET user secrets:

dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=saucy_db;Username=YOUR_USER;Password=YOUR_PASSWORD"

Replace the username and password with your local PostgreSQL credentials.

### 3. Start the application

dotnet restore
dotnet build
dotnet run

Open the address printed in the terminal. The default local HTTP address is:

http://localhost:5086

## Online Deployment

The application requires a server that supports ASP.NET Core or Docker, plus a PostgreSQL database.

For Render, use:

| Setting | Value |
|---|---|
| Runtime | Docker |
| Root Directory | Saucy |
| Dockerfile Path | ./Dockerfile |
| Docker Build Context | . |

Configure these environment variables:

| Key | Value |
|---|---|
| ASPNETCORE_ENVIRONMENT | Production |
| ASPNETCORE_URLS | http://0.0.0.0:10000 |
| ConnectionStrings__DefaultConnection | Your PostgreSQL connection string |
| Seed__AdminPassword | Optional: a private password for the first admin account |
| Seed__StaffPassword | Optional: a private password for the first staff account |

Example database connection format:

postgresql://YOUR_USER:YOUR_PASSWORD@YOUR_HOST/YOUR_DATABASE?sslmode=require

This is the address Neon shows under **Connect**. A `Host=...;Database=...;Username=...;Password=...` string also works.

The seed passwords only apply when the database is empty, so set them before the first start.

### Demo mode

If no PostgreSQL connection is configured, or the server cannot be reached when the app starts, Saucy
runs on a temporary built-in SQLite database with the sample menu, tables, and accounts. A banner
says so on every page. Everything entered in demo mode is lost when the server restarts, which on
Render's free plan includes going to sleep after 15 minutes without visitors.

Set `Database__DemoFallback` to `false` to turn this off for a real restaurant.

To see which database is in use, open `/healthz`. It shows `postgresql`, `demo`, or `unavailable`, and
the reason if PostgreSQL could not be used (`not-configured`, `invalid-connection-string`,
`access-denied`, `database-not-found`, or `unreachable`).

GitHub Pages cannot run this application because it requires an ASP.NET backend.

## Project Structure

Saucy/
├── Controllers/       Request handling
├── Data/              Database context, initialization, and seeding
├── Models/            Application data models
├── Services/          Cart, order, and reservation logic
├── ViewModels/        Form and page models
├── Views/             Razor pages and layouts
├── wwwroot/           Styles, scripts, and images
├── Dockerfile         Container build instructions
└── Program.cs         Application startup

## Security and Deployment Notes

- Keep database credentials out of GitHub.
- Use hosting environment variables for production secrets.
- Replace or disable seeded demonstration accounts before public use. Their passwords are public in this repository.
- Use HTTPS for the deployed website.
- Test registration, reservations, checkout, and staff workflows before accepting real orders.
- Payment entry and tracking do not by themselves confirm integration with a payment gateway.
- Free hosting and database trial plans have usage and availability limits.

## Author

[raileytimple-dev](https://github.com/raileytimple-dev)
