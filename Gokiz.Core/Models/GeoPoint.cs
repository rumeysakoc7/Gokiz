namespace Gokiz.Core.Models;

/// <summary>
/// A geographic position in decimal degrees.
/// Coordinate ranges are not checked here; rule DATA-003 will report invalid values.
/// </summary>
public record GeoPoint(double Latitude, double Longitude);
