namespace Gokiz.Core.Validation;

/// <summary>
/// Validation stages: Integrity (stage 1) checks the data, Mission (stage 2) checks the mission rules.
/// </summary>
public enum ValidationStage
{
    Integrity,
    Mission
}
