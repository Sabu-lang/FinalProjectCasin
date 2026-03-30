public class RouletteGame : IGame
{
    Random rand = new Random();

    int[] redNumbers =
    {
        1,3,5,7,9,12,14,16,18,
        19,21,23,25,27,30,32,34,36
    };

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

        Console.WriteLine("\nChoose bet type:");
        Console.WriteLine("1 Number (35x)");
        Console.WriteLine("2 Red / Black (2x)");
        Console.WriteLine("3 Even / Odd (2x)");

        int choice;

        while (true)
        {
            Console.Write("Option: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out choice) && choice >= 1 && choice <= 3)
                break;

            Console.WriteLine("Invalid option.");
        }

        int pickNumber = -1;
        string pickColor = "";
        string pickEO = "";

        if (choice == 1)
        {
            while (true)
            {
                Console.Write("Pick number (0-36): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out pickNumber) && pickNumber >= 0 && pickNumber <= 36)
                    break;

                Console.WriteLine("Invalid number.");
            }
        }

        if (choice == 2)
        {
            while (true)
            {
                Console.Write("Choose red or black: ");
                pickColor = Console.ReadLine().ToLower();

                if (pickColor == "red" || pickColor == "black")
                    break;

                Console.WriteLine("Invalid color.");
            }
        }

        if (choice == 3)
        {
            while (true)
            {
                Console.Write("Choose even or odd: ");
                pickEO = Console.ReadLine().ToLower();

                if (pickEO == "even" || pickEO == "odd")
                    break;

                Console.WriteLine("Invalid option.");
            }
        }

        Console.WriteLine("\nSpinning...");
        Thread.Sleep(2000);

        int result = rand.Next(0, 37);

        bool isRed = Array.Exists(redNumbers, n => n == result);
        string color = result == 0 ? "Green" : (isRed ? "Red" : "Black");

        Console.WriteLine($"\nNumber: {result}");
        Console.WriteLine($"Color: {color}");

        bool win = false;
        decimal payout = 0;

        if (choice == 1)
        {
            if (pickNumber == result)
            {
                win = true;
                payout = bet * 35;
            }
        }

        if (choice == 2)
        {
            if (pickColor == color.ToLower())
            {
                win = true;
                payout = bet * 2;
            }
        }

        if (choice == 3 && result != 0)
        {
            if (pickEO == "even" && result % 2 == 0)
            {
                win = true;
                payout = bet * 2;
            }

            if (pickEO == "odd" && result % 2 == 1)
            {
                win = true;
                payout = bet * 2;
            }
        }

        if (win)
        {
            player.Wallet.Deposit(payout);
            player.GamesWon++;
            player.TotalWon += payout;

            WriteColored($"\nYou win {payout}!", ConsoleColor.Green);
        }
        else
        {
            WriteColored("\nYou lost.", ConsoleColor.Red);
        }

        Console.WriteLine($"\nBalance: {player.Wallet.Balance}");

        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }

    private void WriteColored(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}