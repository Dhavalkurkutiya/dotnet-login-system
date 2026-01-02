# AuthApp

A .NET authentication application built with C# and Entity Framework Core.

## Overview

AuthApp is a secure authentication system that provides user management and authentication services.

## Project Structure

```
AuthApp/
├── Program.cs              # Application entry point
├── AuthApp.csproj         # Project configuration
├── Data/                  # Database layer
│   ├── DatabaseInitializer.cs
│   └── DbContext.cs
├── Models/                # Data models
│   └── User.cs
├── Services/              # Business logic
│   └── AuthService.cs
└── Readme.md             # This file
```

## Features

- User registration and login
- Secure password handling
- Database persistence
- Service-based architecture

## Prerequisites

- .NET 10.0 or higher
- SQL Server or compatible database
- Visual Studio or Visual Studio Code

## Getting Started

### Installation

1. Clone the repository

```bash
git clone <repository-url>
cd AuthApp
```

2. Restore NuGet packages

```bash
dotnet restore
```

3. Configure the database connection in `appsettings.json`

4. Run migrations

```bash
dotnet ef database update
```

### Running the Application

```bash
dotnet run
```

The application will start and be available at the configured endpoint.

## Architecture

- **Models**: User data models
- **Data**: Database context and initialization logic
- **Services**: Authentication and business logic

## Configuration

Configure your database connection and authentication settings in the application configuration file.

## Building

```bash
dotnet build
```

## License

This project is licensed under the MIT License.

## Contact

For questions or issues, please open an issue on the repository.
