using Gokiz.Core.Models;

namespace Gokiz.Core.Validation;

/// <summary>
/// Bundles everything the validation rules need.
/// </summary>
public record MissionContext(MissionPlan Plan, AircraftProfile Profile, IReadOnlyList<NoFlyZone> NoFlyZones);
