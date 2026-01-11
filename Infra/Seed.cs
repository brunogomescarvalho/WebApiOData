using Domain;
using Microsoft.Extensions.DependencyInjection;

namespace Infra;

public static class Seed
{
    public static void RunSeed(AppDbContext db)
    {

        db.Database.EnsureCreated();

        if (db.Customers.Any())
            return;

        // Customers
        var customer1 = new Customer("John Dee");
        var customer2 = new Customer("Anna Lee");
        var customer3 = new Customer("Lian Bee");
        var customer4 = new Customer("Mark Sun");

        // Products
        var product1 = new Product(
            "Notebook",
            "Dell Intel Core i7",
            799.00M
        );

        var product2 = new Product(
            "Monitor",
            "24 inch Full HD LED Monitor",
            299.90M
        );

        var product3 = new Product(
            "Mouse",
            "Wireless optical mouse",
            29.45M
        );

        var product4 = new Product(
            "USB Cable",
            "USB-A to USB-C cable, 1m",
            6.49M
        );

        var product5 = new Product(
            "Keyboard",
            "Mechanical keyboard with RGB lighting",
            149.90M
        );

        // Orders
        var order1 = new Order(
            customer1,
            [product1]
        );

        var order2 = new Order(
            customer2,
            [product2]
        );

        var order3 = new Order(
            customer3,
            [product3, product4]
        );

        var order4 = new Order(
            customer4,
            [product1, product5]
        );

        // Persistência
        db.Customers.AddRange(customer1, customer2, customer3, customer4);
        db.Products.AddRange(product1, product2, product3, product4, product5);
        db.Orders.AddRange(order1, order2, order3, order4);

        db.SaveChanges();
    }
}
