namespace Gokiz.Core.Models;

/// <summary>
/// A named no-fly zone. Boundary holds the corner points of its polygon.
/// </summary>
public record NoFlyZone(string Name, IReadOnlyList<GeoPoint> Boundary);
