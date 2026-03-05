# Getting Started with Searoute.NET

## Quick Start

### 1. Build the Solution

```bash
cd .NET
dotnet build
```

### 2. Run Tests

```bash
dotnet test
```

Expected output:
```
Passed!  - Failed: 0, Passed: 18, Skipped: 0, Total: 18
```

### 3. Run Examples

```bash
dotnet run --project Searoute.Examples
```

## Basic Usage

### Simple Route Calculation

```csharp
using Searoute.Core;
using Searoute.Core.Models;

// Define coordinates
var origin = new Coordinate(0.35, 50.06);        // English Channel
var destination = new Coordinate(117.42, 39.37); // Near Beijing

// Calculate route
var route = await SearouteClient.CalculateRouteAsync(origin, destination);

// Display results
Console.WriteLine($"Distance: {route.Properties.Length:F1} km");
Console.WriteLine($"Duration: {route.Properties.DurationHours:F1} hours");
Console.WriteLine($"Waypoints: {route.Coordinates.Count}");
```

### Using Different Units

```csharp
var options = new RouteOptions
{
    Units = DistanceUnit.Nautical,
    SpeedKnots = 20
};

var route = await SearouteClient.CalculateRouteAsync(origin, destination, options);
Console.WriteLine($"Distance: {route.Properties.Length:F1} nautical miles");
```

### Avoiding Passages

```csharp
var options = new RouteOptions
{
    Restrictions = new[] 
    { 
        Passage.Suez,      // Avoid Suez Canal
        Passage.Panama,    // Avoid Panama Canal
        Passage.Northwest  // Avoid Northwest Passage (default)
    }
};

var route = await SearouteClient.CalculateRouteAsync(origin, destination, options);
```

### Including Ports

```csharp
var options = new RouteOptions
{
    IncludePorts = true,
    PortParameters = new PortParameters
    {
        OnlyTerminals = true,
        CountryOfLoading = "FR",      // France
        CountryOfDischarge = "CN"     // China
    }
};

var route = await SearouteClient.CalculateRouteAsync(origin, destination, options);

if (route.Properties.PortOrigin != null)
{
    Console.WriteLine($"From: {route.Properties.PortOrigin.Name}");
    Console.WriteLine($"Port Code: {route.Properties.PortOrigin.Port}");
}

if (route.Properties.PortDestination != null)
{
    Console.WriteLine($"To: {route.Properties.PortDestination.Name}");
    Console.WriteLine($"Port Code: {route.Properties.PortDestination.Port}");
}
```

### Tracking Passages

```csharp
var options = new RouteOptions
{
    ReturnPassages = true,
    Restrictions = Array.Empty<string>() // Allow all passages
};

var route = await SearouteClient.CalculateRouteAsync(origin, destination, options);

if (route.Properties.TraversedPassages != null)
{
    Console.WriteLine("Passages traversed:");
    foreach (var passage in route.Properties.TraversedPassages)
    {
        Console.WriteLine($"  - {passage}");
    }
}
```

## Available Distance Units

```csharp
DistanceUnit.Kilometers      // km (default)
DistanceUnit.Meters          // m
DistanceUnit.Miles           // mi
DistanceUnit.Nautical        // naut
DistanceUnit.NauticalMiles   // nm
DistanceUnit.Feet            // ft
DistanceUnit.Yards           // yd
DistanceUnit.Inches          // in
DistanceUnit.Centimeters     // cm
DistanceUnit.Degrees         // deg
DistanceUnit.Radians         // rad
```

## Available Passages

```csharp
Passage.Babalmandab    // Bab-el-Mandeb Strait
Passage.Bosporus       // Bosporus Strait
Passage.Gibraltar      // Strait of Gibraltar
Passage.Suez           // Suez Canal
Passage.Panama         // Panama Canal
Passage.Ormuz          // Strait of Hormuz
Passage.Northwest      // Northwest Passage
Passage.Malacca        // Strait of Malacca
Passage.Sunda          // Sunda Strait
Passage.Chili          // Around Cape Horn
Passage.SouthAfrica    // Around Cape of Good Hope
Passage.Bering         // Bering Strait
```

## Synchronous API

If you don't need async, use the synchronous version:

```csharp
var route = SearouteClient.CalculateRoute(origin, destination);
```

## Tuple Coordinates

You can also use tuples for convenience:

```csharp
var route = await SearouteClient.CalculateRouteAsync(
    (0.35, 50.06),      // origin (lon, lat)
    (117.42, 39.37),    // destination (lon, lat)
    options
);
```

## Complete Example

```csharp
using Searoute.Core;
using Searoute.Core.Models;

class Program
{
    static async Task Main(string[] args)
    {
        // London to Shanghai
        var london = new Coordinate(-0.1278, 51.5074);
        var shanghai = new Coordinate(121.4737, 31.2304);

        // Configure route options
        var options = new RouteOptions
        {
            Units = DistanceUnit.Nautical,
            SpeedKnots = 24,
            Restrictions = new[] { Passage.Northwest },
            IncludePorts = true,
            PortParameters = new PortParameters
            {
                OnlyTerminals = true,
                CountryOfLoading = "GB",
                CountryOfDischarge = "CN"
            },
            ReturnPassages = true
        };

        // Calculate route
        var route = await SearouteClient.CalculateRouteAsync(
            london, 
            shanghai, 
            options
        );

        // Display results
        Console.WriteLine("=== Maritime Route ===");
        Console.WriteLine($"Distance: {route.Properties.Length:F1} {route.Properties.Units}");
        Console.WriteLine($"Duration: {route.Properties.DurationHours:F1} hours");
        Console.WriteLine($"Waypoints: {route.Coordinates.Count}");

        if (route.Properties.PortOrigin != null)
        {
            Console.WriteLine($"\nPort of Loading:");
            Console.WriteLine($"  {route.Properties.PortOrigin.Name}");
            Console.WriteLine($"  {route.Properties.PortOrigin.Port}");
            Console.WriteLine($"  {route.Properties.PortOrigin.Country}");
        }

        if (route.Properties.PortDestination != null)
        {
            Console.WriteLine($"\nPort of Discharge:");
            Console.WriteLine($"  {route.Properties.PortDestination.Name}");
            Console.WriteLine($"  {route.Properties.PortDestination.Port}");
            Console.WriteLine($"  {route.Properties.PortDestination.Country}");
        }

        if (route.Properties.TraversedPassages?.Count > 0)
        {
            Console.WriteLine($"\nPassages:");
            foreach (var passage in route.Properties.TraversedPassages)
            {
                Console.WriteLine($"  - {passage}");
            }
        }
    }
}
```

## Error Handling

```csharp
try
{
    var route = await SearouteClient.CalculateRouteAsync(origin, destination);
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($"Invalid coordinates: {ex.Message}");
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Route calculation failed: {ex.Message}");
}
```

## Performance Tips

1. **First Call**: The first route calculation loads the maritime network (~2-5 seconds)
2. **Subsequent Calls**: Very fast (~10-100ms depending on distance)
3. **Caching**: Networks are cached in memory for the application lifetime
4. **Async**: Use async methods for better responsiveness in UI applications

## Integration with ASP.NET Core

```csharp
// In Program.cs or Startup.cs
builder.Services.AddSingleton<SearouteService>();

// In your controller
public class RouteController : ControllerBase
{
    [HttpPost("calculate")]
    public async Task<IActionResult> CalculateRoute(
        [FromBody] RouteRequest request)
    {
        var origin = new Coordinate(request.OriginLon, request.OriginLat);
        var destination = new Coordinate(request.DestLon, request.DestLat);
        
        var route = await SearouteClient.CalculateRouteAsync(
            origin, 
            destination
        );
        
        return Ok(route);
    }
}
```

## Testing

```csharp
using Xunit;
using Searoute.Core;
using Searoute.Core.Models;

public class RouteTests
{
    [Fact]
    public async Task CalculateRoute_ValidCoordinates_ReturnsRoute()
    {
        // Arrange
        var origin = new Coordinate(0, 50);
        var destination = new Coordinate(117, 39);

        // Act
        var route = await SearouteClient.CalculateRouteAsync(
            origin, 
            destination
        );

        // Assert
        Assert.NotNull(route);
        Assert.True(route.Properties.Length > 0);
        Assert.True(route.Coordinates.Count > 0);
    }
}
```

## Troubleshooting

### Issue: First call is slow
**Solution**: This is normal. The maritime network is loaded on first use. Subsequent calls are fast.

### Issue: No route found
**Solution**: Check if your coordinates are on land. The library finds the nearest sea point automatically.

### Issue: Route seems wrong
**Solution**: Check your passage restrictions. Some passages may be blocked by default (e.g., Northwest Passage).

## Next Steps

- Explore the `Searoute.Examples` project for more examples
- Read `IMPLEMENTATION_NOTES.md` for technical details
- Check `BUILD_SUMMARY.md` for feature list
- Run tests with `dotnet test` to see all test scenarios

## Support

For issues or questions:
1. Check the examples in `Searoute.Examples/Program.cs`
2. Review the test cases in `Searoute.Tests/`
3. Read the XML documentation comments in the code

---

Happy routing! 🚢⚓🌊
