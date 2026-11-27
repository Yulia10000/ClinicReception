using System;
using System.Collections.Generic;
using ClinicReception.Core.Abstractions;
using ClinicReception.Core.Domain;

namespace ClinicReception.Tests;

public sealed class FakeDocumentRepository : IDocumentRepository
{
    private readonly Dictionary<int, Document> _documents = new();

    public void Add(Document document)
    {
        _documents.Add(document.Id, document);
    }

    public Document GetById(int id)
    {
        if (_documents.TryGetValue(id, out Document? document))
        {
            return document;
        }

        throw new KeyNotFoundException($"Документ {id} не знайдено.");
    }

    public IReadOnlyList<Document> GetAll()
    {
        return new List<Document>(_documents.Values);
    }
}

public sealed class StubPricingPolicy : IPricingPolicy
{
    private readonly decimal _price;

    public StubPricingPolicy(decimal price)
    {
        _price = price;
    }

    public decimal PriceOf(OrderLine line)
    {
        return _price;
    }
}
