// // #nullable disable

// class Person
// {
//     public string name;

//     public void Greet()
//     {
//         Console.WriteLine("Hello, " + name);
//     }   
// }

// interface IBook
// {
//     string getDetails();
// }

// struct Book : IBook
// {
//     public string title;
//     public int pages;
//     public readonly bool available;

//     public Book(string title, int pages)
//     {
//         this.title = title;
//         this.pages = pages;
//     }

//     public string getDetails()
//     {
//         return $"Title: {title}, Pages: {pages}";
//     }
// }

// public enum Day
// {
//     MONDAY,
//     TUESDAY,
//     WEDNESDAY
// }

// public record DTO(string key, int id);


// class HelloWorld
// {

//     static void Greet(string name)
//     {
//         Console.WriteLine("Hello, " + name);
//     }
//     static void Main()
//     {
//         // Console.Write("Enter your name: ");
//         // string name = Convert.ToString(Console.ReadLine());
//         // // Greet(name);

//         // Person person = new Person();
//         // person.name = name;
//         // person.Greet();

//         Book book = new Book("GG", 10);
//         Console.WriteLine(book.getDetails());

//         Day today = Day.MONDAY;

//         DTO dto = new("key", 1);

//         string? name = "";

//         var length = name!.Length;

//     }
// }

using ConsoleApp.Domain;
using ConsoleApp.Services;

InventoryServiceImplementation inventory = new InventoryService();

while (true)
{
    Console.WriteLine("""
    1. Add Product
    2. List Products
    3. Search Product
    4. Update Price
    5. Update Quantity
    6. Delete Product
    7. Total Inventory Value
    8. Highest Priced Product
    9. Exit
    """);

    Console.Write("Choose: ");
    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                Console.WriteLine("Name");
                var name = Console.ReadLine();
                Console.WriteLine("Price");
                var price = decimal.Parse(Console.ReadLine());
                Console.WriteLine("Quantity");
                var quantity = int.Parse(Console.ReadLine());

                await inventory.AddProduct(new Product(Guid.NewGuid(), name, price, quantity));
            break;

            case "2":
                var products = await inventory.ListProducts();
                products.ForEach(p =>
                    Console.WriteLine($"name:{p.Name} - price:{p.Price} - quantity:{p.Quantity}"));
            break;

            case "3":
                Console.WriteLine("Search by name");
                var search = Console.ReadLine();

                var product = await inventory.SearchProductByName(search);
                if (product == null)
                {
                    Console.WriteLine("Product not found");
                }
                else
                {
                    Console.WriteLine($"name:{product.Name} - price:{product.Price} - quantity:{product.Quantity}");
                }
            break;
            
            case "4":
                Console.WriteLine("Product name");
                var productName = Console.ReadLine();
                Console.WriteLine("Updated price");
                var productPrice = int.Parse(Console.ReadLine());

                var response = await inventory.UpdateProductPrice(productName, productPrice);
                Console.WriteLine($"Product Updated name:{response.Name} - price:{response.Price} - quantity:{response.Quantity}");
            break;
            
            case "5":
                Console.WriteLine("Product name");
                var newName = Console.ReadLine();

                Console.WriteLine("Updated quantity");
                var newPrice = int.Parse(Console.ReadLine());

                var responseProd = await inventory.UpdateProductQuantity(newName, newPrice);
                Console.WriteLine($"Product Updated name:{responseProd.Name} - price:{responseProd.Price} - quantity:{responseProd.Quantity}");
            break;
            
            case "6":
                Console.WriteLine("Product name");
                var deleteName = Console.ReadLine();

                await inventory.DeleteProduct(deleteName);
                Console.WriteLine($"Product Deleted");
            break;
            
            case "7":
                decimal value = await inventory.GetTotalInventoryValue();
                Console.WriteLine($"Inventory Value is {value}");
            break;
            
            case "8":
                var highestValuedProduct = await inventory.GetHighestPricedProduct();
                Console.WriteLine($"Highest Valued product is {highestValuedProduct.Name} - priced at {highestValuedProduct.Price}");
            break;



            case "9":
            return;
        }
    }
    catch (System.Exception ex)
    {
        Console.WriteLine("Error in input", ex);
        throw;
    }
}