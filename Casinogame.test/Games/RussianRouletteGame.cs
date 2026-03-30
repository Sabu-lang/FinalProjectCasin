public class RussianRouletteGame : IGame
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

        int remainingChambers = 6;
        decimal currentMultiplier = 2m;

        Console.WriteLine("\nSpinning...");
        Thread.Sleep(1500);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== RUSSIAN ROULETTE ===\n");
            Console.WriteLine($"Remaining chambers: {remainingChambers}");
            Console.WriteLine($"Current cashout: {bet * currentMultiplier}");
            Console.WriteLine($"Current multiplier: x{currentMultiplier}");
            Console.WriteLine();

            int chamber = rand.Next(1, remainingChambers + 1);

            if (chamber == 1)
            {
                WriteColored("BANG! You lost.", ConsoleColor.Red);
                Console.ReadLine();
                return;
            }

            WriteColored("You survived this round!", ConsoleColor.Green);

            if (remainingChambers == 2)
            {
                decimal finalWin = bet * currentMultiplier;
                player.Wallet.Deposit(finalWin);

                player.GamesWon++;
                player.TotalWon += finalWin;

                WriteColored($"\nFinal round survived! You win {finalWin}", ConsoleColor.Green);
                Console.ReadLine();
                return;
            }

            Console.WriteLine($"\nIf you cash out now, you get: {bet * currentMultiplier}");
            Console.WriteLine("\n1. Shoot again");
            Console.WriteLine("2. Cash out");

            string choice = Console.ReadLine();

            if (choice == "2")
            {
                decimal win = bet * currentMultiplier;
                player.Wallet.Deposit(win);

                player.GamesWon++;
                player.TotalWon += win;

                WriteColored($"\nYou cashed out and won {win}", ConsoleColor.Green);
                Console.ReadLine();
                return;
            }

            remainingChambers--;
            currentMultiplier *= 2;

            Console.WriteLine("\nThe risk increases...");
            Thread.Sleep(1200);
        }
    }

    private void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}