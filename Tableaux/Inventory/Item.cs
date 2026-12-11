namespace Tableaux;

public class Item
{
    public Item(string name, double weight, int price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        if (weight <= 0)
        {
            throw new ArgumentException("Weight must be greater than zero.");
        }

        if (price < 0)
        {
            throw new ArgumentException("Price cannot be negative.");
        }

        Name = name;
        Weight = weight;
        Price = price;
    }

    public string Name { get; }
    public double Weight { get; }
    public int Price { get; }

    public override string ToString()
    {
        return $"{Name} ({Weight} кг, {Price} 💰)";
    }
}