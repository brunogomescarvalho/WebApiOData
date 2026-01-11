namespace Domain;

public class Product : EntityBase<Product>
{
    public string Name { get; set; }

    public string Description { get; set; }

    public decimal Price { get; set; }

    public ICollection<Order> Orders { get; set; } = [];

    protected Product() { }

    public Product(string name, string description, decimal price) : base()
    {
        Name = name;
        Description = description;
        Price = price;
    }
}
