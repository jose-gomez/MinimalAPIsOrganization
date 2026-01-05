// Modules/WeatherModule.cs
using Carter;

public class WeatherModule : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        // 1. Grouping your routes for better organization
        var group = app.MapGroup("/weather")
                       .WithTags("Weather Forecasts");

        // 2. Mapping the endpoints to local methods
        group.MapGet("/", GetForecast);
        group.MapGet("/{city}", GetForecastByCity);
    }

    // 3. Simple handler logic (no external repository needed for this demo)
    private IResult GetForecast()
    {
        var summaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Hot" };
        var forecast = Enumerable.Range(1, 5).Select(index =>
            new {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = summaries[Random.Shared.Next(summaries.Length)]
            });

        return Results.Ok(forecast);
    }

    private IResult GetForecastByCity(string city)
    {
        return Results.Ok(new
        {
            City = city,
            TemperatureC = 22,
            Condition = "Sunny"
        });
    }
}