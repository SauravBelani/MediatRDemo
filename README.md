# MediatR Demo

This project is a minimal ASP.NET Core Web API that demonstrates the **MediatR** request/handler pattern using a simple `User` feature.

## What This Project Shows

- How controllers stay thin by sending requests through `IMediator`
- How commands and queries are separated (CQRS-style)
- How handlers encapsulate business logic
- How dependencies are wired through DI in `Program.cs`

## Tech Stack

- .NET 10 (`net10.0`)
- ASP.NET Core Web API
- MediatR (`14.1.0`)
- Swagger / OpenAPI (Swashbuckle)

## Project Structure

```text
MediatRDemo/
  Controllers/
    UserController.cs
  Features/
    Users/
      Commands/
        CreateUser/
          CreateUserCommand.cs
          CreateUserHandler.cs
      Queries/
        GetUser/
          GetUserQuery.cs
          GetUserHandler.cs
      Models/
        User.cs
      Repository/
        UserRepository.cs
  Program.cs
```

## Request Flow (End-to-End)

1. HTTP request hits `UserController`.
2. Controller calls `_mediator.Send(...)`.
3. MediatR routes request to the matching handler.
4. Handler uses `UserRepository` to read/write data.
5. Result is returned to controller and then to the client.

## API Endpoints

Base route: `api/users`

- `POST /api/users?name=Alice`
  - Creates a user
  - Returns created user id (integer)
- `GET /api/users/{id}`
  - Fetches a user by id
  - Returns user object

## Run Locally

From the project folder:

```bash
dotnet restore
dotnet run --project .\MediatRDemo\MediatRDemo.csproj
```

Then open Swagger UI (URL shown in terminal, typically localhost) to test endpoints.

## Notes

- Data is stored in-memory via `UserRepository` (`List<User>`), so it resets when the app restarts.
- This is a demo-focused setup with Swagger enabled unconditionally in `Program.cs`.
