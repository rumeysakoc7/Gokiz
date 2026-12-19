namespace Gokiz.Core.Validation;

/// <summary>
/// Contract implemented by every validation rule.
/// </summary>
public interface IValidationRule
{
    /// <summary>Unique rule code, for example DATA-003.</summary>
    string Code { get; }

    /// <summary>Stage in which the rule runs.</summary>
    ValidationStage Stage { get; }

    /// <summary>Checks the mission and returns the findings, if any.</summary>
    IEnumerable<ValidationFinding> Validate(MissionContext context);
}
