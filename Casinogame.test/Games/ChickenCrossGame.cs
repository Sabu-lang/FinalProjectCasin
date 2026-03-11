public class ChickenCrossGame : IGame
{
    Random rand = new Random();

public void Play(Player player)
    {
        Console.Clear();

        decimal bet;

        while (true)
        {
            Console.Write("Enter bet: ");
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out bet) && bet > 0)
                break;

            Console.WriteLine("Invalid bet.");
        }

        if (!player.Wallet.Withdraw(bet))
            return;

        decimal multiplier = 1.0m;
        int level = 1;

        while (true)
        {
            Console.Clear();

            Console.WriteLine("🐔 CHICKEN CROSS");
            Console.WriteLine($"Level: {level}");
            Console.WriteLine($"Multiplier: x{multiplier}");

            Console.WriteLine("\n1 Cross");
            Console.WriteLine("2 Cashout");

            int choice;

            while (true)
            {
                string input = Console.ReadLine();

                if (int.TryParse(input, out choice) && (choice == 1 || choice == 2))
                    break;

                Console.WriteLine("Invalid option.");
            }

            if (choice == 2)
            {
                decimal win = bet * multiplier;
                player.Wallet.Deposit(win);

                Console.WriteLine($"\nYou cashed out {win}");
                Console.ReadLine();
                return;
            }

            int death = rand.Next(1, 5);

            if (death == 1)
            {
                Console.WriteLine("\n💀 Chicken died");
                Console.ReadLine();
                return;
            }

            multiplier += 0.5m;
            level++;
        }
    }


}
