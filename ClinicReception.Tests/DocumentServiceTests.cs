using System;
using ClinicReception.Core.Domain;
using ClinicReception.Core.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace ClinicReception.Tests;

public class DocumentServiceTests
{
    [Fact]
    public void TotalOf_TwoLines_SumsPricesFromPolicy()
    {
        // Arrange
        var repository = new FakeDocumentRepository();
        var pricing = new StubPricingPolicy(25m);
        var service = new DocumentService(
            repository,
            pricing,
            NullLogger<DocumentService>.Instance);

        var document = new Document(1, 1, DateOnly.FromDateTime(DateTime.Today));
        document.AddLine(new OrderLine("SERVICE-1", 1, 100m));
        document.AddLine(new OrderLine("SERVICE-2", 1, 200m));

        // Act
        decimal total = service.TotalOf(document);

        // Assert
        Assert.Equal(50m, total);
    }

    [Fact]
    public void Place_Document_StoresItInRepository()
    {
        // Arrange
        var repository = new FakeDocumentRepository();
        var pricing = new StubPricingPolicy(25m);
        var service = new DocumentService(
            repository,
            pricing,
            NullLogger<DocumentService>.Instance);

        var document = new Document(2, 1, DateOnly.FromDateTime(DateTime.Today));
        document.AddLine(new OrderLine("SERVICE-3", 1, 100m));

        // Act
        service.Place(document);

        // Assert
        Assert.Same(document, repository.GetById(2));
    }

    [Fact]
    public void TotalOf_NullDocument_ThrowsArgumentNullException()
    {
        // Arrange
        var service = new DocumentService(
            new FakeDocumentRepository(),
            new StubPricingPolicy(25m),
            NullLogger<DocumentService>.Instance);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(
            () => service.TotalOf(null!));

        // Assert
        Assert.Equal("document", exception.ParamName);
    }
    [Fact]
    public void Place_NullDocument_ThrowsArgumentNullException()
    {
        var service = new DocumentService(
            new FakeDocumentRepository(),
            new StubPricingPolicy(25m),
            NullLogger<DocumentService>.Instance);

        var exception = Assert.Throws<ArgumentNullException>(
            () => service.Place(null!));

        Assert.Equal("document", exception.ParamName);
    }

}
