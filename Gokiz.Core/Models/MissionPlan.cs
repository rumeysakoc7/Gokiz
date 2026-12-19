namespace Gokiz.Core.Models;

/// <summary>
/// A named mission plan. The first waypoint in the list is the takeoff point.
/// </summary>
public record MissionPlan(string Name, IReadOnlyList<Waypoint> Waypoints);
