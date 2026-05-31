# Installation Guide

## Requirements

- Visual Studio 2019 or newer
- .NET 9 SDK
- SQL Server LocalDB

## Setup

1. Open the project in Visual Studio.
2. Build the solution once.
3. Run the application.

## Database Notes

The project is configured for LocalDB using the `DefaultConnection` connection string in `appsettings.json`.

## Troubleshooting

- If the database does not exist, run the application once and let the startup seeding create it.
- If you cannot sign in, verify the seeded credentials.
- If LocalDB is unavailable, install the SQL Server Express LocalDB component.
