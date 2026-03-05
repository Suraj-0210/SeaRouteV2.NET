using Searoute.Core;
using Searoute.Core.Models;

Console.WriteLine("=== Searoute.NET Example ===\n");

// Example 1: Basic route calculation
Console.WriteLine("Example 1: Basic Route");
Console.WriteLine("----------------------");

// Coordinate constructor: (longitude, latitude) 
var origin = new Coordinate(121.608353, 38.946594);      // Dalian, China
var destination = new Coordinate(1.310158, 51.954171);   // Felixstowe, UK

var route = await SearouteClient.CalculateRouteAsync(origin, destination);

Console.WriteLine($"Origin: {origin}");
Console.WriteLine($"Destination: {destination}");
Console.WriteLine($"Distance: {route.Properties.Length:F1} {route.Properties.Units}");
Console.WriteLine($"Duration: {route.Properties.DurationHours:F1} hours");
Console.WriteLine($"Waypoints: {route.Coordinates.Count}");
Console.WriteLine();

// Example 2: Route with different units
Console.WriteLine("Example 2: Route in Nautical Miles");
Console.WriteLine("-----------------------------------");

var options = new RouteOptions
{
    Units = DistanceUnit.Nautical
};

var routeNautical = await SearouteClient.CalculateRouteAsync(origin, destination, options);
Console.WriteLine($"Distance: {routeNautical.Properties.Length:F1} {routeNautical.Properties.Units}");
Console.WriteLine();

// Example 3: Route with passage restrictions
Console.WriteLine("Example 3: Route Avoiding Suez Canal");
Console.WriteLine("-------------------------------------");

var restrictedOptions = new RouteOptions
{
    Restrictions = new[] { Passage.Northwest, Passage.Suez }
};

var restrictedRoute = await SearouteClient.CalculateRouteAsync(origin, destination, restrictedOptions);
Console.WriteLine($"Distance: {restrictedRoute.Properties.Length:F1} {restrictedRoute.Properties.Units}");
Console.WriteLine($"Duration: {restrictedRoute.Properties.DurationHours:F1} hours");
Console.WriteLine();

// Example 4: Route with ports
Console.WriteLine("Example 4: Route with Port Selection");
Console.WriteLine("-------------------------------------");

var portOptions = new RouteOptions
{
    IncludePorts = true,
    PortParameters = new PortParameters
    {
        OnlyTerminals = true,
        CountryOfLoading = "FR",
        CountryOfDischarge = "CN"
    }
};

var portRoute = await SearouteClient.CalculateRouteAsync(origin, destination, portOptions);
Console.WriteLine($"Distance: {portRoute.Properties.Length:F1} {portRoute.Properties.Units}");

if (portRoute.Properties.PortOrigin != null)
{
    Console.WriteLine($"Port of Loading: {portRoute.Properties.PortOrigin.Name} ({portRoute.Properties.PortOrigin.Port})");
}

if (portRoute.Properties.PortDestination != null)
{
    Console.WriteLine($"Port of Discharge: {portRoute.Properties.PortDestination.Name} ({portRoute.Properties.PortDestination.Port})");
}
Console.WriteLine();

// Example 5: Route with traversed passages
Console.WriteLine("Example 5: Route with Traversed Passages");
Console.WriteLine("-----------------------------------------");

var passageOptions = new RouteOptions
{
    ReturnPassages = true,
    Restrictions = Array.Empty<string>() // No restrictions
};

var passageRoute = await SearouteClient.CalculateRouteAsync(origin, destination, passageOptions);
Console.WriteLine($"Distance: {passageRoute.Properties.Length:F1} {passageRoute.Properties.Units}");

if (passageRoute.Properties.TraversedPassages != null && passageRoute.Properties.TraversedPassages.Count > 0)
{
    Console.WriteLine($"Traversed Passages: {string.Join(", ", passageRoute.Properties.TraversedPassages)}");
}
else
{
    Console.WriteLine("No major passages traversed");
}
Console.WriteLine();

Console.WriteLine("=== Examples Complete ===");
