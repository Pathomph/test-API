using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Json;
using System.Text.Json;
using WebAPI_Test.Models;

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FreeApiController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public FreeApiController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet("GetWeatherBangkok")]
        [Authorize] // Optional JWT
        public async Task<IActionResult> GetWeatherBangkok()
        {
            // พิกัดกรุงเทพ
            var latitude = 13.7563;
            var longitude = 100.5018;

            // Open-Meteo API
            var url = $"https://api.open-meteo.com/v1/forecast?latitude={latitude}&longitude={longitude}&current_weather=true";
            var method = "GET";

            var client = _httpClientFactory.CreateClient();

            try
            {
                // เรียก API
                var responseString = await client.GetStringAsync(url);
                var json = JsonSerializer.Deserialize<JsonElement>(responseString);

                // ดึงเฉพาะข้อมูล current_weather
                var currentWeather = json.GetProperty("current_weather");
                var weatherData = new
                {
                    temperature = currentWeather.GetProperty("temperature").GetDecimal(),
                    windspeed = currentWeather.GetProperty("windspeed").GetDecimal(),
                    winddirection = currentWeather.GetProperty("winddirection").GetDecimal(),
                    weathercode = currentWeather.GetProperty("weathercode").GetInt32(),
                    time = currentWeather.GetProperty("time").GetString()
                };

                var result = new ExternalApiResponse
                {
                    Url = url,
                    Method = method,
                    Response = weatherData
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Failed to fetch weather data", error = ex.Message });
            }
        }
    }
}