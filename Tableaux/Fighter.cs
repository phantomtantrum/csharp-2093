namespace Tableaux;

public class Fighter
{
    public string Name { get; }
    public int Health { get; private set; }
    
    public int MaxHealth { get; }
    public int MinDamage { get; }
    public int MaxDamage { get; }
    
    public bool IsAlive  => Health > 0;
    
    public Fighter(string name, int maxHealth, int minDemage, int maxDemage)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentException("MaxHealth cannot be less than or equal to zero.");
        }

        if (minDemage < 0)
        {
            throw new ArgumentException("MinDemage cannot be less than or equal to zero.");
        }

        if (maxDemage <= minDemage)
        {
            throw new ArgumentException("MaxDemage cannot be less than minDemage.");
        }
        Name = name;
        Health = maxHealth;
        MaxHealth = maxHealth;
        MinDamage = minDemage;
        MaxDamage = maxDemage;
    }

    public void TakeDamage(int amount)
    {
        Health =  Math.Max(0, Health - amount);
    }

    public void Heal(int amount)
    {
        Console.WriteLine($"{Name} {Health} HP");
        Health = Math.Min(MaxHealth, Health + amount);
    }

    public void Attack(Fighter target)
    {
        Random random = new Random();
        int value = random.Next(MinDamage, MaxDamage + 1);
        target.TakeDamage(value);
        Console.WriteLine($"{Name} б'є {target.Name} на {value} шкоди");
        
    }

    public override string ToString()
    {
        return $"{Name}/{Health} HP";
    }
}