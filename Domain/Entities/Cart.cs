namespace Domain.Entities;

public class Cart
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    
    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
}
