# Foodboxd API

> Para rodar API + frontend juntos, veja o [README na pasta raiz](../README.md).

API estilo Letterboxd para registro de comidas, restaurantes, reviews em diário, tags pessoais e listas.

## Stack

- .NET 10
- PostgreSQL 16
- Clean Architecture (Domain, Application, Infrastructure, Api)
- ASP.NET Core Identity + JWT
- MediatR + FluentValidation
- EF Core

## Estrutura

```
src/
  Foodboxd.Domain/         # Entidades e enums
  Foodboxd.Application/    # Casos de uso (CQRS)
  Foodboxd.Infrastructure/ # EF Core, Identity, serviços
  Foodboxd.Api/            # Controllers REST /api/v1
tests/
  Foodboxd.Integration.Tests/
```

## Executar localmente

1. Subir o PostgreSQL:

```bash
docker compose up -d
```

2. Aplicar migrations e rodar a API:

```bash
dotnet ef database update --project src/Foodboxd.Infrastructure --startup-project src/Foodboxd.Api
dotnet run --project src/Foodboxd.Api
```

3. Swagger: `https://localhost:7117/swagger` (porta pode variar conforme `launchSettings.json`)

## Testes

```bash
dotnet test
```

## Endpoints principais

| Área | Prefixo |
|------|---------|
| Auth | `/api/v1/auth` |
| Perfil | `/api/v1/me`, `/api/v1/users/{username}` |
| Restaurantes | `/api/v1/restaurants` |
| Menu items | `/api/v1/menu-items`, `/api/v1/restaurants/{id}/menu-items` |
| Reviews | `/api/v1/reviews` |
| Tags | `/api/v1/me/tags` |
| Listas | `/api/v1/me/lists`, `/api/v1/lists/{id}` |
| Categorias | `/api/v1/food-categories` |

## Configuração

Connection string e JWT em `src/Foodboxd.Api/appsettings.json`.
