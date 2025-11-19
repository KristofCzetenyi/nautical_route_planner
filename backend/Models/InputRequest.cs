namespace NauticalRouteApi.Models
{
    public class InputRequest
    {
        // Accept raw strings: either "lat,lon" or a POI name
        public string? InputA { get; set; }
        public string? InputB { get; set; }
    }
}
