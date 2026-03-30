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

        player.GamesPlayed++;
        player.TotalWagered += bet;

        decimal multiplier = 1.0m;

        while (true)
        {
            Console.Clear();

            Console.WriteLine($"Multiplier: x{multiplier}");
            Console.WriteLine("1 Continue");
            Console.WriteLine("2 Cashout");

            int choice = int.Parse(Console.ReadLine());

            if (choice == 2)
            {
                decimal win = bet * multiplier;
                player.Wallet.Deposit(win);

                player.GamesWon++;
                player.TotalWon += win;

                WriteColored($"You cashed out {win}", ConsoleColor.Green);
                Console.ReadLine();
                return;
            }

            if (rand.Next(1, 5) == 1)
            {
                WriteColored("💀 You died!", ConsoleColor.Red);
                Console.ReadLine();
                return;
            }

            multiplier += 0.5m;
        }
    }

    private void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}