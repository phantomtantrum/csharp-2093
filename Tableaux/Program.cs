namespace Tableaux;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== C# ===");
        Console.WriteLine("1 — Аналіз температур");
        Console.WriteLine("2 — Арена");
        Console.WriteLine("3 — Інвентар");
        Console.Write("Обери: ");

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                TemperatureAnalyzer.Run();
                break;
            case "2":
                ArenaGame.Run();
                break;
            case "3":
                InventoryDemo.Run();
                break;
            default:
                Console.WriteLine("Невідомий вибір");
                break;
        }
    }
}