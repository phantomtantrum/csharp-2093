namespace Tableaux;

public static class InventoryDemo
{
    public static void Run()
    {
        var backpack = new Inventory(10);

        Console.WriteLine(backpack.TryAdd(new Item("Меч", 3.5, 120)));   // True
        Console.WriteLine(backpack.TryAdd(new Item("Щит", 4, 80)));      // True
        Console.WriteLine(backpack.TryAdd(new Item("Зілля", 0.5, 25)));  // True
        Console.WriteLine(backpack.TryAdd(new Item("Броня", 6, 300)));   // False (8 + 6 > 10)

        Console.WriteLine(backpack);
        
        Console.WriteLine($"Загальна вартість: {backpack.TotalValue} 💰");   // 225
        Console.WriteLine($"Найцінніше: {backpack.FindMostValuable()}");     // Меч (3.5 кг, 120 💰)

        Console.WriteLine(backpack.Remove("Щит"));   // True
        Console.WriteLine(backpack.Remove("Лук"));   // False

        Console.WriteLine(backpack.TryAdd(new Item("Броня", 6, 300)));   // True (тепер влазить: 4 + 6 = 10)
        Console.WriteLine($"Найцінніше: {backpack.FindMostValuable()}");     // Броня (6 кг, 300 💰)

        var empty = new Inventory(5);
        Console.WriteLine(empty.FindMostValuable() == null);   // True
    }
}