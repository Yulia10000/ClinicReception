namespace ClinicReception.Core.Domain;

public sealed class Appointment
{
    private const int MaxServiceNameLength = 100;
    private const decimal MaxPrice = 100000m;
    private const int MinDurationMinutes = 1;
    private const int MaxDurationMinutes = 480;

    private readonly List<VisitItem> _items = new();

    public int Id { get; init; }

    public int PatientId { get; init; }

    public int DoctorId { get; init; }

    public VisitStatus Status { get; set; } = VisitStatus.New;

    public DateTimeOffset CreatedAt { get; init; }

    public IReadOnlyList<VisitItem> Items => _items;

    public void AddItem(VisitItem item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (string.IsNullOrWhiteSpace(item.ServiceName) ||
            item.ServiceName.Length > MaxServiceNameLength)
        {
            throw new ArgumentException("Некоректна назва послуги.", nameof(item));
        }

        if (item.Price < 0m || item.Price > MaxPrice)
        {
            throw new ArgumentOutOfRangeException(nameof(item), "Некоректна ціна послуги.");
        }

        if (item.DurationMinutes < MinDurationMinutes ||
            item.DurationMinutes > MaxDurationMinutes)
        {
            throw new ArgumentOutOfRangeException(nameof(item), "Некоректна тривалість послуги.");
        }

        _items.Add(item);
    }

    public decimal Total()
    {
        decimal sum = 0m;

        foreach (VisitItem item in _items)
        {
            sum += item.Amount;
        }

        return sum;
    }
}
