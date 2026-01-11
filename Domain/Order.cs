namespace Domain;

public class Order : EntityBase<Order>
{
    public DateTime CreatedDate { get; set; }

    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; }

    public ICollection<Product> Products { get; set; } = [];

    public decimal TotalAmount { get; set; }

    protected Order() { }

    public Order(Customer customer, ICollection<Product> products) : base()
    {
        Customer = customer;
        CustomerId = customer.Id;

        Products = products;

        CreatedDate = DateTime.Now;
        TotalAmount = Products.Sum(p => p.Price);
    }
}
