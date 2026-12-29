# Okane

Okane combines a .NET 10 API, PostgreSQL and a Svelte frontend. Run commands from the repository root.

## Local development

Install [devenv](https://devenv.sh/getting-started/) and run:

```sh
devenv up
```

Open [the frontend](https://localhost:5173) and [API documentation](https://localhost:5001/swagger/index.html). Accept the local HTTPS certificates if prompted. If the API certificate is missing, run `devenv shell -- dotnet dev-certs https` and restart.

On a new database, leave the services running and apply migrations in a second terminal:

```sh
devenv shell
cd backend/MoneyBackend
dotnet tool restore
export ASPNETCORE_ENVIRONMENT=Development
export ConnectionStrings__MoneySql='Host=127.0.0.1;Database=money;Username=dev;Password=dev'
dotnet ef database update --project ../MoneyBackend.Persistence --startup-project .
```

The API generates a new development signing key on each start. Set `JwtSettings__SecretKey` in your local environment to keep sessions across restarts. Keep secrets out of Git.

## Checks and images

Inside `devenv shell`:

```sh
dotnet build backend/MoneyBackend.sln -c Release
(cd frontend && pnpm install --frozen-lockfile && pnpm test && pnpm build)
podman build -t okane-backend backend
podman build --build-arg VITE_API=https://localhost:5001 -t okane-frontend frontend
```

For the import checks, pass a connection string for an empty disposable PostgreSQL database to `dotnet run --project backend/tests/Import -- "$TEST_DATABASE"`. The checks create tables and write data.

GitHub Actions tests and builds each app separately when its files change. Set VITE_API to the deployed API origin when building the frontend for production.
