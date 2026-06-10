using ProductStoreMVC.Models;

namespace ProductStoreMVC.Data;

public static class MockData
{
    public static List<Product> Products = new List<Product>
    {
        new Product
        {
            Id = 1,
            ProductName = "iPhone 15",
            Description = "Apple smartphone",
            Image = "/images/iphone15.jpeg",
            Price = 1000
        },

        new Product
        {
            Id = 2,
            ProductName = "Samsung S24",
            Description = "Samsung smartphone",
            Image = "/images/s24.jpeg",
            Price = 500
        },

        new Product
        {
            Id = 3,
            ProductName = "MacBook Pro",
            Description = "Apple laptop",
            Image = "/images/Macboocpro.jpeg",
            Price = 9000
        }
    };
}