using System.Collections.Concurrent;
using DotnetApi.Dtos;
using DotnetApi.Models;

namespace DotnetApi.Services;

public interface IProductService
{
    IReadOnlyList<Product> GetAll(string? search = null);
    Product? GetById(int id);
    Product Create(CreateProductRequest request);
    Product? Update(int id, UpdateProductRequest request);
    bool Delete(int id);
}

public sealed class InMemoryProductService : IProductService
{
    private readonly ConcurrentDictionary<int, Product> _store = new();
    private int _nextId;

    public InMemoryProductService()
    {
        Seed(new CreateProductRequest { Name = "Wireless Mechanical Keyboard", Category = "Peripherals", Price = 129.99m, Stock = 25 });
        Seed(new CreateProductRequest { Name = "USB-C Docking Station", Category = "Accessories", Price = 189.50m, Stock = 14 });
        Seed(new CreateProductRequest { Name = "27-inch 4K Monitor", Category = "Displays", Price = 449.00m, Stock = 8 });
    }

    public IReadOnlyList<Product> GetAll(string? search = null)
    {
        IEnumerable<Product> query = _store.Values.OrderBy(p => p.Id);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p =>
                p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                p.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        return query.ToList();
    }

    public Product? GetById(int id) => _store.TryGetValue(id, out var product) ? product : null;

    public Product Create(CreateProductRequest request) => Seed(request);

    public Product? Update(int id, UpdateProductRequest request)
    {
        if (!_store.TryGetValue(id, out var existing))
            return null;

        var updated = new Product
        {
            Id = id,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Price = request.Price,
            Stock = request.Stock,
            CreatedAtUtc = existing.CreatedAtUtc
        };

        _store[id] = updated;
        return updated;
    }

    public bool Delete(int id) => _store.TryRemove(id, out _);

    private Product Seed(CreateProductRequest request)
    {
        var id = Interlocked.Increment(ref _nextId);
        var product = new Product
        {
            Id = id,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            Price = request.Price,
            Stock = request.Stock,
            CreatedAtUtc = DateTime.UtcNow
        };
        _store[id] = product;
        return product;
    }
}
