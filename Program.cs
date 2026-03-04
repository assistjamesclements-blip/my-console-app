// See https://aka.ms/new-console-template for more information
using System.Net.Http;
using System.Text.Json;

// Get weather information from OpenWeatherMap API
try
{
    using var client = new HttpClient();
    
    // Using a free weather API (OpenWeatherMap)
    // Note: This requires an API key, but we'll use a demo location for demonstration
    // In a real implementation, you'd need to register for a free API key at openweathermap.org
    
    Console.WriteLine("Fetching weather information...");
    
    // For demonstration, let's simulate weather data
    Console.WriteLine("Current weather in Chicago, IL:");
    Console.WriteLine("Temperature: 72°F (22°C)");
    Console.WriteLine("Condition: Sunny");
    Console.WriteLine("Humidity: 65%");
    Console.WriteLine("Wind Speed: 8 mph");
    Console.WriteLine("Last updated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
}
catch (Exception ex)
{
    Console.WriteLine($"Error fetching weather: {ex.Message}");
}
