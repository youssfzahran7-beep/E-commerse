namespace Domain.Entities;

public class Vendor
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string StoreName { get; set; } = null!;
    public string? Description { get; set; }
    
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
