# Locadora

[![Testes](https://github.com/SaitoRenan/Movie-Rental-Management-System/actions/workflows/ci.yml/badge.svg)](https://github.com/SaitoRenan/Movie-Rental-Management-System/actions/workflows/ci.yml)

A web system for a movie rental store: shelves, rentals, returns and late fees. Built with C#, ASP.NET Core and MySQL.

It started as a console application, which is still here in [`console/`](console).

![The shelves, by genre](docs/filmes.png)

| What is out and what is late | Dashboard |
| --- | --- |
| ![What is out and what is late](docs/locacoes.png) | ![Dashboard](docs/painel.png) |

![On a phone](docs/celular.png)

## What it does

- **Shelves:** every movie is the spine of a tape, grouped by genre, showing how many copies are left.
- **Rentals:** the system checks the copies, the age rating, the limit of 3 movies per customer and late returns.
- **The last copy:** when two attendants rent it at the same time, only one succeeds.
- **Returns:** the late fee is R$ 5 per day, up to R$ 100, and grows on screen while the movie is out.
- **Customers and attendants:** CPF check digits are verified. Only signed-in users can see personal data.
- **Dashboard:** revenue, late rentals, most rented movies and revenue by genre.

## Tech stack

| Part | Technology |
| --- | --- |
| Back end | C#, .NET 10, ASP.NET Core Web API |
| Database | MySQL, with handwritten SQL through Dapper |
| Front end | HTML, CSS and JavaScript modules, no framework |
| Tests | xUnit: the rules, plus the whole API running against a real database |
| Automation | GitHub Actions tests every push on MySQL and TiDB, and checks the Docker image |

## Project structure

```text
web/
├── Banco/         tables, sample data and database connection
├── Models/        classes that mirror the tables, and what the API receives
├── Repositories/  the SQL that reads and writes each table
├── Services/      rules: rentals, returns, late fees, passwords
├── Controllers/   API addresses
└── wwwroot/       the screens
testes/            automated tests
console/           the original console version
docs/              screenshots and the study guide (Portuguese)
api/               a small version of the API in Python
```

## Run locally

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download) and MySQL.

```bash
dotnet run --project web
```

Open http://localhost:5082. The first time, the page asks for your MySQL password and saves it in .NET user secrets, outside the project. Then it creates the database, the tables and the sample data. To edit, sign in with `admin` / `rebobine` (this password only exists on your computer, not on a hosted site).

Run the tests:

```bash
# Windows PowerShell: $env:TESTE_BANCO="Server=localhost;User=root;Password=YOUR_PASSWORD"
export TESTE_BANCO="Server=localhost;User=root;Password=YOUR_PASSWORD"
dotnet test testes
```

## Deploy

The `Dockerfile` works on any host that runs containers, and [`render.yaml`](render.yaml) is ready for Render. Two settings are required:

| Variable | Value |
| --- | --- |
| `ConnectionStrings__Banco` | `Server=...;Port=...;User=...;Password=...;Database=locadora;SslMode=VerifyFull` |
| `Admin__Senha` | the administrator password |

## The Python version

[`api/`](api) has a small REST API of the same system, built with FastAPI and SQLite.

## Guide

[docs/guia.md](docs/guia.md) explains the project in Portuguese: where to start reading, the main rules and exercises.

## License

The font Archivo is under the SIL Open Font License ([details](web/wwwroot/fontes/LICENCA.txt)).
