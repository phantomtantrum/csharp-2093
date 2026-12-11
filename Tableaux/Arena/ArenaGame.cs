namespace Tableaux;

public static class ArenaGame
{
    public static void Run()
    {
        Fighter player = new Fighter("Player", 100, 1, 15);
        Fighter opponent = new Fighter("Opponent", 100, 1, 15);

        Console.WriteLine("=== ARENA ===");  

        while (player.IsAlive && opponent.IsAlive)
        {
            Console.WriteLine($"\n{player}  vs  {opponent}");
            Console.Write("1 — атакувати, 2 — лікуватися: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    player.Attack(opponent);
                    break;
                case 2:
                    player.Heal(8);
                    break;
            }

            if (opponent.IsAlive)
            {
                opponent.Attack(player);
            }
        }

        // TODO: тут виведи, хто переміг (перевір player.IsAlive)
    }
}