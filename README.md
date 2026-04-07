# Pomodoro

This is a simple pomodoro SPA. changes expected.

## Development Container

This project includes a Dev Container setup in .devcontainer/.

The container includes:

- Node.js 22 for the Svelte frontend
- .NET 8 SDK for the ASP.NET Core backend

1. Install the VS Code extension Dev Containers.
2. Open the project in VS Code.
3. Run: Dev Containers: Reopen in Container.
4. After the container starts, run frontend:

```bash
npm run dev -- --host
```

5. In a second terminal, run backend:

```bash
cd api
dotnet watch run --urls http://0.0.0.0:5000
```

Endpoints:

- Frontend: http://localhost:5173
- Backend health: http://localhost:5000/health
- Backend sample API: http://localhost:5000/api/time