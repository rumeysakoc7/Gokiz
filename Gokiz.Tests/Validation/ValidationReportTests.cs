using Gokiz.Core.Validation;

namespace Gokiz.Tests.Validation;

[TestFixture]
public class ValidationReportTests
{
    [Test]
    public void OverallStatus_NoFindings_ReturnsValid()
    {
        // Arrange
        var report = new ValidationReport([]);

        // Act
        var status = report.OverallStatus;

        // Assert
        Assert.That(status, Is.EqualTo(Severity.Valid));
    }

    [Test]
    public void OverallStatus_SingleWarning_ReturnsWarning()
    {
        // Arrange
        var report = new ValidationReport([CreateFinding(Severity.Warning)]);

        // Act
        var status = report.OverallStatus;

        // Assert
        Assert.That(status, Is.EqualTo(Severity.Warning));
    }

    [Test]
    public void OverallStatus_CriticalBetweenWarnings_ReturnsCritical()
    {
        // Arrange
        var report = new ValidationReport(
        [
            CreateFinding(Severity.Warning),
            CreateFinding(Severity.Critical),
            CreateFinding(Severity.Warning)
        ]);

        // Act
        var status = report.OverallStatus;

        // Assert
        Assert.That(status, Is.EqualTo(Severity.Critical));
    }

    [Test]
    public void OverallStatus_CriticalAndInvalid_ReturnsInvalid()
    {
        // Arrange
        var report = new ValidationReport(
        [
            CreateFinding(Severity.Critical),
            CreateFinding(Severity.Invalid)
        ]);

        // Act
        var status = report.OverallStatus;

        // Assert
        Assert.That(status, Is.EqualTo(Severity.Invalid));
    }

    [Test]
    public void Findings_SourceListClearedAfterCreation_RemainsUnchanged()
    {
        // Arrange
        var finding = CreateFinding(Severity.Critical);
        var source = new List<ValidationFinding> { finding };
        var report = new ValidationReport(source);

        // Act
        source.Clear();

        // Assert
        Assert.That(report.Findings, Is.EqualTo(new[] { finding }));
    }

    [Test]
    public void Findings_AddThroughIListCast_ThrowsNotSupportedException()
    {
        // Arrange
        var report = new ValidationReport([CreateFinding(Severity.Warning)]);
        var findings = (IList<ValidationFinding>)report.Findings;

        // Act
        TestDelegate act = () => findings.Add(CreateFinding(Severity.Critical));

        // Assert
        Assert.That(act, Throws.TypeOf<NotSupportedException>());
    }

    private static ValidationFinding CreateFinding(Severity severity) =>
        new("TEST-001", severity, "Test finding");
}
