# Nautical Route Planner - Backend

This is a minimal ASP.NET Core Web API that exposes a single endpoint to calculate distance and bearing between two inputs.

Inputs may be either:
- a coordinate string like `"52.5200,13.4050"` (lat,lon in decimal degrees), or
- a POI / place name (free text) which will be geocoded using OpenStreetMap Nominatim.

Endpoint:
- `POST /api/route/distancebearing` with JSON `{ "inputA": "...", "inputB": "..." }`.

Example request body:

```
{
  "inputA": "52.5200,13.4050",
  "inputB": "Berlin Hauptbahnhof"
}
```

Run:

Make sure you have .NET 7 SDK installed. From the `backend` folder:

```powershell
dotnet run
```

The API binds to `http://localhost:5000` by default.
