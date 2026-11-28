using ClinicReception.Core;

namespace ClinicReception.Tests;

public class ReportBuilderTests
{
    [Fact]
    public void BuildReturnsTitleAndRows()
    {
        ReportBuilder builder = new();
        string[] rows = ["Перший рядок", "Другий рядок"];

        string result = builder.Build(rows);

        Assert.Contains("ЗВІТ", result);
        Assert.Contains("Перший рядок", result);
        Assert.Contains("Другий рядок", result);
    }

    [Fact]
    public void BuildWithEmptyListReturnsOnlyTitle()
    {
        ReportBuilder builder = new();

        string result = builder.Build([]);

        Assert.Contains("ЗВІТ", result);
    }

    [Fact]
    public void BuildWithNullThrowsArgumentNullException()
    {
        ReportBuilder builder = new();

        Assert.Throws<ArgumentNullException>(() => builder.Build(null!));
    }
}
