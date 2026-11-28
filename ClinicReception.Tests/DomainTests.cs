using ClinicReception.Core;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

public class DomainTests
{
    [Fact]
    public void AppointmentStartsWithNewStatus()
    {
        Appointment appointment = new();

        Assert.Equal(VisitStatus.New, appointment.Status);
    }

    [Fact]
    public void AppointmentCalculatesTotal()
    {
        Appointment appointment = new();

        appointment.AddItem(new VisitItem
        {
            ServiceName = "Консультація",
            Price = 150m,
            DurationMinutes = 30,
        });

        appointment.AddItem(new VisitItem
        {
            ServiceName = "Діагностика",
            Price = 250m,
            DurationMinutes = 20,
        });

        Assert.Equal(400m, appointment.Total());
        Assert.Equal(2, appointment.Items.Count);
    }

    [Fact]
    public void AppointmentWithNoItemsHasZeroTotal()
    {
        Appointment appointment = new();

        Assert.Equal(0m, appointment.Total());
    }

    [Fact]
    public void VisitItemAmountReturnsPrice()
    {
        VisitItem item = new()
        {
            ServiceName = "Консультація",
            Price = 300m,
            DurationMinutes = 30,
        };

        Assert.Equal(300m, item.Amount);
        Assert.Equal("Консультація", item.ServiceName);
        Assert.Equal(30, item.DurationMinutes);
    }

    [Theory]
    [InlineData("", 100, 30)]
    [InlineData(
        "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA" +
        "AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA",
        100,
        30)]
    [InlineData("Консультація", -1, 30)]
    [InlineData("Консультація", 100001, 30)]
    [InlineData("Консультація", 100, 0)]
    [InlineData("Консультація", 100, 481)]
    public void AppointmentRejectsInvalidVisitItems(
        string serviceName,
        decimal price,
        int durationMinutes)
    {
        Appointment appointment = new();

        VisitItem item = new()
        {
            ServiceName = serviceName,
            Price = price,
            DurationMinutes = durationMinutes,
        };

        Assert.ThrowsAny<ArgumentException>(() => appointment.AddItem(item));
    }

    [Fact]
    public void DoctorStoresItsProperties()
    {
        Doctor doctor = new()
        {
            Id = 1,
            Name = "Іван Петренко",
            Specialization = "Терапевт",
            Phone = "123456789",
        };

        Assert.Equal(1, doctor.Id);
        Assert.Equal("Іван Петренко", doctor.Name);
        Assert.Equal("Терапевт", doctor.Specialization);
        Assert.Equal("123456789", doctor.Phone);
    }

    [Fact]
    public void PatientStoresItsProperties()
    {
        Patient patient = new()
        {
            Id = 1,
            Name = "Олена Коваль",
            Age = 25,
            Phone = "987654321",
        };

        Assert.Equal(1, patient.Id);
        Assert.Equal("Олена Коваль", patient.Name);
        Assert.Equal(25, patient.Age);
        Assert.Equal("987654321", patient.Phone);
    }

    [Fact]
    public void VersionInfoReturnsCurrentVersion()
    {
        string version = VersionInfo.Current();

        Assert.StartsWith("0.8.0", version);
    }
}
