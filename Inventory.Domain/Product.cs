namespace Inventory.Domain;

public sealed class Product
{
    public Guid Id { get; private set; }
    public string Name { get; }
    public decimal Price { get; }
    public int Quantity { get; }

    private Product() { }
    public Product(Guid id, string name, decimal price, int quantity)
    {
        Id = id;
        Name = name;
        Price = price;
        Quantity = quantity;
    }

    public Product UpdatePrice(decimal price)
        => new Product(Id, Name, price, Quantity);

    public Product UpdateQuantity(int quantity)
        => new Product(Id, Name, Price, quantity);
}
