namespace Gokiz.Core.Validation;

/// <summary>
/// Immutable result of a validation run.
/// </summary>
public sealed class ValidationReport
{
    /// <summary>Creates a report from its own copy of the given findings.</summary>
    public ValidationReport(IEnumerable<ValidationFinding> findings)
    {
        Findings = findings.ToList().AsReadOnly();
    }

    /// <summary>All findings in the report.</summary>
    public IReadOnlyList<ValidationFinding> Findings { get; }

    /// <summary>Highest severity among the findings, or Valid if there are none.</summary>
    public Severity OverallStatus =>
        Findings.Count == 0 ? Severity.Valid : Findings.Max(finding => finding.Severity);
}
