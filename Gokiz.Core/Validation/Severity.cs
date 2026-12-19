namespace Gokiz.Core.Validation;

/// <summary>
/// Severity of a validation finding, ordered from best to worst.
/// The overall report status is the highest value among its findings.
/// </summary>
public enum Severity
{
    Valid,
    Warning,
    Critical,
    Invalid
}
