using Newtonsoft.Json;
using System.Globalization;

namespace JamakkolWeb.Services
{
    public class GeoCodeResult
    {
        public string lat { get; set; } = "";
        public string lon { get; set; } = "";
        public string display_name { get; set; } = "";
    }

    public class GeoCodeService
    {
        private readonly HttpClient _http;

        public GeoCodeService(HttpClient http) => _http = http;

        public async Task<(double lat, double lon)?> GeocodeAsync(string locationName)
        {
            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get,
                    $"https://geocode.maps.co/search?q={Uri.EscapeDataString(locationName)}");
                request.Headers.TryAddWithoutValidation("User-Agent", "JamakkolWebApp/1.0");

                var response = await _http.SendAsync(request);
                var body = await response.Content.ReadAsStringAsync();
                var results = JsonConvert.DeserializeObject<List<GeoCodeResult>>(body);
                if (results?.Count > 0 &&
                    double.TryParse(results[0].lat, NumberStyles.Float, CultureInfo.InvariantCulture, out double lat) &&
                    double.TryParse(results[0].lon, NumberStyles.Float, CultureInfo.InvariantCulture, out double lon))
                    return (lat, lon);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Geocode error: " + ex.Message);
            }
            return null;
        }
    }
}
