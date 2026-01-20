using Inventory.Domain;

namespace Inventory.Services;

public interface IInventoryService
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(Guid id);
    Task<Product> AddAsync(Product product);
    Task<Product?> UpdatePriceAsync(Guid id, decimal price);
    Task<Product?> UpdateQuantityAsync(Guid id, int quantity);
    Task<bool> DeleteAsync(Guid id);
}
