Nautical Route Planner - Initial Complete Commit

Summary
-------
This commit captures the initial, runnable prototype of the Nautical Route Planner application.

What it contains
- Backend (`backend/`)
  - ASP.NET Core Web API exposing POST `/api/route/distancebearing`.
  - Accepts two inputs (`inputA`, `inputB`) as either `"lat,lon"` decimal coordinates or free-text POI/place names.
  - Uses OpenStreetMap Nominatim for free-text geocoding (single best match).
  - Calculates great-circle distance (Haversine) in kilometers and initial bearing in degrees.
  - Project targets .NET 10 (`net10.0`).

- Frontend (`frontend/`)
  - Lightweight Angular app skeleton with a single form to enter two inputs.
  - Calls the backend API and displays:
    - Distance: shown first in nautical miles (NM) with one decimal, then in kilometers with one decimal.
    - Bearing: integer degrees (rounded, no decimals).
    - Resolved coordinates for both points.
  - Includes an Angular build config and `npm` scripts. Static production output is produced under `frontend/dist/nautical-route-frontend/`.

- Developer conveniences
  - `NauticalRoutePlanner.sln` includes backend and a frontend-build MSBuild project so `dotnet build` can invoke the frontend build.
  - `tools/Launcher` console app to start the backend and frontend together and forward their output (use `dotnet run --project tools/Launcher/Launcher.csproj`).
  - Root `.gitignore` covering .NET, Visual Studio, Node/Angular artifacts, and common IDE/OS files.

Run instructions (local development)
---------------------------------
Prerequisites:
- .NET 10 SDK (or later)
- Node.js and npm

Start backend (in separate terminal):
```powershell
cd "C:\Users\wekke\OneDrive\Dokumentumok\03_Maritime\01_Projects\nautical_route_planner\backend"
dotnet run
```

Start frontend (in separate terminal):
```powershell
cd "C:\Users\wekke\OneDrive\Dokumentumok\03_Maritime\01_Projects\nautical_route_planner\frontend"
npm install
npx -p @angular/cli ng serve --open --port 4200
```

Or run both together with the launcher:
```powershell
cd "C:\Users\wekke\OneDrive\Dokumentumok\03_Maritime\01_Projects\nautical_route_planner"
dotnet run --project tools/Launcher/Launcher.csproj
```

Notes & caveats
- The public Nominatim service has usage policies and rate limits — use a proper geocoding service or caching for heavier use.
- CORS is permissive for local development; restrict it before deploying.
- Frontend skeleton is intentionally minimal and can be converted into a full Angular CLI project. The MSBuild frontend target uses `ContinueOnError=true` to avoid hard fails on machines without Node installed; consider tightening this for CI.

What's next (suggestions)
- Add map visualization (Leaflet/OpenLayers) and render resolved points and simple route lines.
- Add better POI disambiguation and geocoding caching.
- Add OpenAPI/Swagger docs for the backend.
