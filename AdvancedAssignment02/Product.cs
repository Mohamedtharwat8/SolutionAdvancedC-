namespace Assignment_session_2;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Category { get; set; } = default!;
    public double Price { get; set; }
    public int Stock { get; set; }

    public override string ToString()
    {
        return $"{Name} - ${Price} (Stock: {Stock})";
    }
}
