public class SlotsGame : IGame
{
    private readonly string[] symbols = new string[]
    {
        "QQQ","JJJ","KKK","AAA","10","999","888","777"
    };

    public void Play(Player player)
    {
        Random rand = new Random();

        while (true) 
        {
            Console.Clear();

            decimal bet;
            while (true)
            {
                Console.Write("Enter bet: ");
                if (decimal.TryParse(Console.ReadLine(), out bet) && bet > 0)
                    break;

                Console.WriteLine("Invalid bet.");
            }

            if (!player.Wallet.Withdraw(bet))
            {
                Console.WriteLine("Not enough balance.");
                Console.ReadLine();
                return;
            }

            player.GamesPlayed++;
            player.TotalWagered += bet;

            string[] result = new string[3];

            Console.WriteLine("\nSpinning...\n");

            for (int i = 0; i < 15; i++)
            {
                Console.SetCursorPosition(0, 3);

                for (int j = 0; j < 3; j++)
                {
                    string temp = symbols[rand.Next(symbols.Length)];
                    Console.Write($" {temp} ");
                }

                Thread.Sleep(80);
            }

            for (int i = 0; i < 3; i++)
                result[i] = symbols[rand.Next(symbols.Length)];

            Console.SetCursorPosition(0, 3);
            Console.WriteLine($" {result[0]}  {result[1]}  {result[2]} \n");

            decimal multiplier = 0;

            if (result[0] == result[1] && result[1] == result[2])
            {
                multiplier = 5;
            }
            else if (result[0] == result[1] || result[1] == result[2] || result[0] == result[2])
            {
                multiplier = 2;
            }

            if (multiplier > 0)
            {
                decimal win = bet * multiplier;

                player.Wallet.Deposit(win);
                player.GamesWon++;
                player.TotalWon += win;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($" WIN! x {multiplier} → {win}");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("LOST");
            }

            Console.ResetColor();

            Console.WriteLine($"\nBalance: {player.Wallet.Balance}");

         
            Console.WriteLine("\nPlay again?");
            Console.WriteLine("1 Yes");
            Console.WriteLine("2 Exit");

            string choice = Console.ReadLine();

            if (choice != "1")
                return; 
        }
    }
}