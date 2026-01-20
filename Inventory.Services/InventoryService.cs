using Inventory.Domain;

namespace Inventory.Services;

public class InventoryService : IInventoryService
{
    private readonly List<Product> _products = new();

    public Task<IEnumerable<Product>> GetAllAsync()
        => Task.FromResult(_products.AsEnumerable());

    public Task<Product?> GetByIdAsync(Guid id)
        => Task.FromResult(_products.FirstOrDefault(p => p.Id == id));

    public Task<Product> AddAsync(Product product)
    {
        if (_products.Any(p =>
            p.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase)))
            throw new ArgumentException("Duplicate product name");

        _products.Add(product);
        return Task.FromResult(product);
    }

    public async Task<Product?> UpdatePriceAsync(Guid id, decimal price)
    {
        var product = await GetByIdAsync(id);
        if (product == null) return null;

        var updated = product.UpdatePrice(price);
        _products.Remove(product);
        _products.Add(updated);
        return updated;
    }

    public async Task<Product?> UpdateQuantityAsync(Guid id, int quantity)
    {
        var product = await GetByIdAsync(id);
        if (product == null) return null;

        var updated = product.UpdateQuantity(quantity);
        _products.Remove(product);
        _products.Add(updated);
        return updated;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var product = await GetByIdAsync(id);
        if (product == null) return false;

        _products.Remove(product);
        return true;
    }
}
