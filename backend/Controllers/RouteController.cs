using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NauticalRouteApi.Models;

namespace NauticalRouteApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RouteController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public RouteController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost("distancebearing")]
        public async Task<IActionResult> DistanceBearing([FromBody] InputRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.InputA) || string.IsNullOrWhiteSpace(req.InputB))
            {
                return BadRequest(new { error = "Both InputA and InputB must be provided (either 'lat,lon' or a POI name)." });
            }

            var a = await ResolveToCoordinate(req.InputA.Trim());
            var b = await ResolveToCoordinate(req.InputB.Trim());

            if (a == null || b == null)
            {
                return BadRequest(new { error = "Could not resolve one or both inputs to coordinates." });
            }

            double distanceKm = HaversineDistanceKm(a.Lat, a.Lon, b.Lat, b.Lon);
            double bearingDeg = InitialBearingDeg(a.Lat, a.Lon, b.Lat, b.Lon);

            return Ok(new
            {
                distanceKm = Math.Round(distanceKm, 6),
                bearingDeg = Math.Round(bearingDeg, 4),
                pointA = a,
                pointB = b
            });
        }

        private async Task<Coordinate?> ResolveToCoordinate(string input)
        {
            // If input looks like "lat,lon" parse as coordinates
            var parts = input.Split(',');
            if (parts.Length == 2 &&
                double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var lat) &&
                double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var lon))
            {
                return new Coordinate { Lat = lat, Lon = lon };
            }

            // Otherwise try geocoding via Nominatim (OpenStreetMap)
            try
            {
                var client = _httpClientFactory.CreateClient();
                client.DefaultRequestHeaders.UserAgent.ParseAdd("nautical-route-planner/1.0 (example)");
                var q = System.Uri.EscapeDataString(input);
                var url = $"https://nominatim.openstreetmap.org/search?q={q}&format=json&limit=1";
                var res = await client.GetAsync(url);
                res.EnsureSuccessStatusCode();
                var txt = await res.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(txt);
                var root = doc.RootElement;
                if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                {
                    var first = root[0];
                    if (first.TryGetProperty("lat", out var latEl) && first.TryGetProperty("lon", out var lonEl))
                    {
                        if (double.TryParse(latEl.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var plat) &&
                            double.TryParse(lonEl.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var plon))
                        {
                            return new Coordinate { Lat = plat, Lon = plon };
                        }
                    }
                }
            }
            catch
            {
                // ignore and return null
            }

            return null;
        }

        private static double HaversineDistanceKm(double lat1, double lon1, double lat2, double lon2)
        {
            const double R = 6371.0; // Earth's radius in km
            double dLat = ToRad(lat2 - lat1);
            double dLon = ToRad(lon2 - lon1);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                       Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                       Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            return R * c;
        }

        private static double InitialBearingDeg(double lat1, double lon1, double lat2, double lon2)
        {
            double dLon = ToRad(lon2 - lon1);
            double phi1 = ToRad(lat1);
            double phi2 = ToRad(lat2);
            double y = Math.Sin(dLon) * Math.Cos(phi2);
            double x = Math.Cos(phi1) * Math.Sin(phi2) - Math.Sin(phi1) * Math.Cos(phi2) * Math.Cos(dLon);
            double brng = Math.Atan2(y, x);
            return (ToDeg(brng) + 360) % 360;
        }

        private static double ToRad(double deg) => deg * Math.PI / 180.0;
        private static double ToDeg(double rad) => rad * 180.0 / Math.PI;
    }
}
