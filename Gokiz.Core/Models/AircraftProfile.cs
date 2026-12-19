namespace Gokiz.Core.Models;

/// <summary>
/// Performance limits of an aircraft.
/// ReserveRatio is a fraction between 0 and 1 (for example, 0.2 means a 20% reserve).
/// </summary>
public record AircraftProfile(
    string Name,
    double MinAltitudeMeters,
    double MaxAltitudeMeters,
    double MaxRangeKm,
    double ReserveRatio,
    double MinLegDistanceMeters,
    double MaxTurnAngleDegrees);
