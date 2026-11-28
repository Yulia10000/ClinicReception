using System.Text;

namespace ClinicReception.Core;

public sealed class ReportBuilder
{
    public string Title { get; init; } = "Звіт";

    public string Build(IReadOnlyList<string> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);

        StringBuilder text = new();
        text.AppendLine(Title.ToUpperInvariant());

        foreach (string row in rows)
        {
            text.AppendLine(row);
        }

        return text.ToString();
    }

    public string Describe(int count)
    {
        string note;
        return "Позицій: " + count;
    }
}
