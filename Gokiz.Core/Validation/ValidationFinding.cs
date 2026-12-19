namespace Gokiz.Core.Validation;

/// <summary>
/// A single result reported by a validation rule.
/// WaypointIndex is null when the finding concerns the whole plan.
/// </summary>
public record ValidationFinding(string Code, Severity Severity, string Message, int? WaypointIndex = null);
