using CHUSHKA.Models;

public class Order
{
    public int Id { get; set; }

    // Връзка към Product
    public int ProductId { get; set; }
    public Product Product { get; set; }

    public int UserId { get; set; }
    public User User { get; set; }

    public DateTime OrderedOn { get; set; }
}