using System;
using System.Threading;

public class CrashGame : IGame
{
    public void Play(Player player)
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

        Random rand = new Random();

        double crashPoint = 1 + rand.NextDouble() * 10;
        double multiplier = 1.00;

        Console.WriteLine("\nRocket launching...\n");
        Console.WriteLine("Press ENTER anytime to cashout!\n");

        while (true)
        {
            Console.SetCursorPosition(0, 4);
            Console.Write($"x{multiplier:F2} ↑      ");

            double speed = Math.Pow(multiplier, 1.2) * 0.01;
            multiplier += speed;

            Thread.Sleep(80);

            if (Console.KeyAvailable)
            {
                Console.ReadKey(true);

                decimal roundedMultiplier = Math.Round((decimal)multiplier, 2);
                decimal win = Math.Round(bet * roundedMultiplier, 2);

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine($"\n\n CASHED OUT at x{roundedMultiplier:F2}");
                Console.WriteLine($"Won: {win:F2}");

                player.Wallet.Deposit(win);
                player.GamesWon++;
                player.TotalWon += win;

                Thread.Sleep(2000);
                Console.ResetColor();
                return;
            }

            if (multiplier >= crashPoint)
            {
                decimal roundedCrashPoint = Math.Round((decimal)crashPoint, 2);

                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine($"\n\nCRASHED at x{roundedCrashPoint:F2}");
                Console.WriteLine("You lost!");

                Thread.Sleep(2000);
                Console.ResetColor();
                return;
            }
        }
    }
}