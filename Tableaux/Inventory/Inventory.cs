namespace Tableaux;

public class Inventory
{
    private readonly List<Item> _items = new();

    public Inventory(double maxWeight)
    {
        if (maxWeight <= 0)
        {
            throw new ArgumentException("MaxWeight must be greater than zero.");
        }
        MaxWeight = maxWeight;
    }

    public IReadOnlyList<Item> Items => _items;
    public double MaxWeight { get; }

    public double TotalWeight
    {
        get
        {
            double sum = 0;
            for (int i = 0; i < _items.Count; i++)
            {
                sum += _items[i].Weight;
            }
            return sum;
        }
    }

    public int TotalValue
    {
        get
        { 
            int sum = 0;
            for (int x = 0; x < _items.Count; x++)
            {
                sum += _items[x].Price;
            }
            return sum;
        }
        
    }

    public bool TryAdd(Item item)
    {
        if (TotalWeight + item.Weight > MaxWeight)
        {
            return false;   
        }
        _items.Add(item);
        return true;
    }

    public bool Remove(string name)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Name == name)
            {
                _items.RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    public Item? FindMostValuable()
    {
        if (_items.Count == 0)
        {
            return null;
        }

        Item best = _items[0];
        for (int i = 1; i < _items.Count; i++)
        {
            if (_items[i].Price > best.Price)
            {
                best = _items[i];
            }
        }
        return best;
    }

    public override string ToString()
    {
        string result = $"Інвентар ({TotalWeight}/{MaxWeight} кг):\n";
        for (int i = 0; i < _items.Count; i++)
        {
            result += $"{i + 1}. {_items[i]}\n";
        }
        return result;
    }
}