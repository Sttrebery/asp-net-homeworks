namespace homework_8.Models;

public class Cart
{
    public string CartId  { get; set; }

    public List<Product> Products { get; set; } = new();
}