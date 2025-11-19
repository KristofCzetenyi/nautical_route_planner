# Nautical Route Planner

Minimal prototype for calculating distance and bearing between two points (coordinate pairs or place names).

Repository layout
- `backend/` — ASP.NET Core Web API (minimal) that exposes `/api/route/distancebearing`.
- `frontend/` — lightweight Angular skeleton with a simple form that calls the backend.

Quick start

Prerequisites
- .NET 7 SDK (for the backend)
- Node.js + npm (for the frontend)

Start the backend

```powershell
cd "c:\Users\wekke\OneDrive\Dokumentumok\03_Maritime\01_Projects\nautical_route_planner\backend"
dotnet run
```

The backend binds to `http://localhost:5000` by default.

Start the frontend

```powershell
cd "c:\Users\wekke\OneDrive\Dokumentumok\03_Maritime\01_Projects\nautical_route_planner\frontend"
npm install
npx -p @angular/cli ng serve --open --port 4200
```

Open `http://localhost:4200` in your browser and use the form. The frontend will POST to `http://localhost:5000/api/route/distancebearing`.

API usage example (PowerShell/curl)

```powershell
curl -Method POST -Uri http://localhost:5000/api/route/distancebearing -Body (@{inputA='52.5200,13.4050'; inputB='48.8566,2.3522'} | ConvertTo-Json) -ContentType 'application/json'
```

Notes
- The backend will accept inputs as `"lat,lon"` (decimal degrees) or as a free-text POI/place name. Free-text inputs are geocoded using the OpenStreetMap Nominatim API (public service) — for production use, obtain proper geocoding credentials or run a local geocoder and add caching to avoid rate limits.
- Distance is returned in kilometers using the Haversine formula. If you prefer nautical miles, convert by multiplying km * 0.539956803.
- CORS is permissive in this prototype to make local development easy. Lock it down before deploying.

Next steps you might want
- Add a map visualization (Leaflet or OpenLayers) in the frontend to display points and routes.
- Support routing along waterways/roads with a routing engine (OSRM, GraphHopper, or third-party APIs).

Files added by the prototype
- `NauticalRoutePlanner.sln` — Visual Studio solution that contains the backend project.
