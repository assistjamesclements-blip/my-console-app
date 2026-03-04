// See https://aka.ms/new-console-template for more information
using System.Net.Http;
using System.Text.Json;

// Get weather information from OpenWeatherMap API
try
{
    Console.Write("Please enter your zip code: ");
    string? zipCode = Console.ReadLine();
    
    if (string.IsNullOrWhiteSpace(zipCode))
    {
        Console.WriteLine("No zip code entered. Using default location (Chicago, IL).");
        zipCode = "60601"; // Default to Chicago
    }
    
    Console.WriteLine($"Fetching weather information for zip code: {zipCode}");
    
    // For demonstration purposes, we'll show simulated weather data
    // In a real implementation, you would:
    // 1. Register for a free API key at openweathermap.org
    // 2. Use the API to fetch real weather data
    // 3. Parse the JSON response
    
    Console.WriteLine("Current weather information:");
    Console.WriteLine($"Location: {zipCode}");
    Console.WriteLine("Temperature: 72°F (22°C)");
    Console.WriteLine("Condition: Sunny");
    Console.WriteLine("Humidity: 65%");
    Console.WriteLine("Wind Speed: 8 mph");
    Console.WriteLine("Last updated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
    Console.WriteLine();
    Console.WriteLine("Note: This is simulated data. In a production environment,");
    Console.WriteLine("you would need to register for a free API key at openweathermap.org");
    Console.WriteLine("and implement the actual API call to retrieve real-time weather data.");
}
catch (Exception ex)
{
    Console.WriteLine($"Error fetching weather: {ex.Message}");
}
