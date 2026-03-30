public class CoinFlipGame : IGame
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

        Console.WriteLine("1 Heads");
        Console.WriteLine("2 Tails");

        int choice;

        while (true)
        {
            string input = Console.ReadLine();

            if (int.TryParse(input, out choice) && (choice == 1 || choice == 2))
                break;

            Console.WriteLine("Invalid choice.");
        }

        int result = rand.Next(1, 3);

        if (choice == result)
        {
            decimal win = bet * 2;
            player.Wallet.Deposit(win);

            player.GamesWon++;
            player.TotalWon += win;

            WriteColored($"You won {win}", ConsoleColor.Green);
        }
        else
        {
            WriteColored("You lost.", ConsoleColor.Red);
        }

        Console.WriteLine($"Balance: {player.Wallet.Balance}");
        Console.ReadLine();
    }

    private void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}