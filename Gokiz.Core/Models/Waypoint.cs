namespace Gokiz.Core.Models;

/// <summary>
/// A single point of a mission plan, with its order and altitude in meters.
/// </summary>
public record Waypoint(string Id, int Sequence, GeoPoint Position, double AltitudeMeters);
