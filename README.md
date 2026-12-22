# Movie Rental Management System

A console-based C# project developed as an object-oriented programming exercise.

This repository has two versions of the same system:

- The console application described below.
- A [REST API](api/README.md) with a database, validation and tests, built with FastAPI.

## Features

- Register a customer and residential address.
- Register an attendant.
- Register a movie with genre, director, release year, and duration.
- Create a rental using the registered customer, attendant, and movie.
- Display the current in-memory records.

## Tech stack

- C#
- .NET
- Object-oriented programming

## Run locally

Install the .NET SDK compatible with the target framework configured in the project, then run:

```bash
dotnet run
```

## Project concepts

The code demonstrates classes, properties, constructors, object relationships, inheritance, and a menu-driven console flow.

## Current limitations

- Data is kept in memory and is lost when the application closes.
- Input validation and persistence are not yet implemented.
- This is an educational project, not a production rental system.

## Privacy

The application asks the person running it to enter customer information. Do not use real personal information in demonstrations or screenshots. Use fictional test data.

## Author

Renan Saito
