using System.Globalization;
using ClinicReception.Core;
using ClinicReception.Core.Domain;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine($"ClinicReception v{VersionInfo.Current()}");
Appointment appointment = new()
{
    Id = 1,
    PatientId = 10,
    DoctorId = 5,
    CreatedAt = DateTimeOffset.Now,
};

appointment.AddItem(new VisitItem
{
    ServiceName = "Консультація лікаря",
    Price = 500m,
    DurationMinutes = 30,
});

appointment.AddItem(new VisitItem
{
    ServiceName = "Діагностика",
    Price = 300m,
    DurationMinutes = 20,
});

string total = appointment.Total()
    .ToString("F2", CultureInfo.InvariantCulture);

Console.WriteLine($"Запис #{appointment.Id}");
Console.WriteLine($"Пацієнт: #{appointment.PatientId}");
Console.WriteLine($"Лікар: #{appointment.DoctorId}");
Console.WriteLine($"Стан: {appointment.Status}");
Console.WriteLine($"Послуг: {appointment.Items.Count}");
Console.WriteLine($"Сума: {total}");
