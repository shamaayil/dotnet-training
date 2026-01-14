using ConsoleApp.Domain;

namespace ConsoleApp.Services;
public class InventoryService : InventoryServiceImplementation
{
    private readonly List<Product> _products = new();

    public Task AddProduct(Product product)
    {
        _products.Add(product);
        return Task.CompletedTask;
    }

    public Task<List<Product>> ListProducts() 
     => Task.FromResult(_products.ToList());

    public Task<Product> SearchProductByName(string name)
    {
        var product = _products.FirstOrDefault(p =>
            p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        return Task.FromResult(product);
    }

    public async Task<Product> UpdateProductPrice(string name, decimal price)
    {
        var existing = await SearchProductByName(name);
        var updated = existing.UpdatePrice(price);

        _products.Remove(existing);
        _products.Add(updated);

        return updated;
    }

    public async Task<Product> UpdateProductQuantity(string name, int quantity)
    {
        var existing = await SearchProductByName(name);
        var updated = existing.UpdateQuantity(quantity);

        _products.Remove(existing);
        _products.Add(updated);

        return updated;
    }

    public async Task DeleteProduct(string name)
    {
        var product = await SearchProductByName(name);
        _products.Remove(product);
    }

    public Task<decimal> GetTotalInventoryValue()
        => Task.FromResult(
            _products.Sum(p => p.Price * p.Quantity)
        );

    public Task<Product> GetHighestPricedProduct()
        => Task.FromResult(
            _products.OrderByDescending(p => p.Price).FirstOrDefault()
        );
}