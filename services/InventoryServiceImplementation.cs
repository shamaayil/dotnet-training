using ConsoleApp.Domain;

namespace ConsoleApp.Services;

public interface InventoryServiceImplementation
{
    Task AddProduct(Product product);
    Task<List<Product>> ListProducts();
    Task<Product> SearchProductByName(string name);
    Task<Product> UpdateProductPrice(string name, decimal price);
    Task<Product> UpdateProductQuantity(string name, int quantity);
    Task DeleteProduct(string name);
    Task<decimal> GetTotalInventoryValue();
    Task<Product> GetHighestPricedProduct();
}