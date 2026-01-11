namespace Domain;

public class Customer : EntityBase<Customer>
{
    public string Name { get; set; } = string.Empty;

    public ICollection<Order> Orders { get; set; } = [];

    protected Customer() { }

    public Customer(string name) : base()
    {
        Name = name;
    }
}
