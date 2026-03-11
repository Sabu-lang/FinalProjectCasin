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

        Console.WriteLine("\nSpinning chamber...");
        Thread.Sleep(2000);

        int chamber = rand.Next(1, 7);

        if (chamber == 1)
        {
            Console.WriteLine("\n💀 BANG! You lost.");
        }
        else
        {
            decimal win = bet * 4;
            player.Wallet.Deposit(win);

            Console.WriteLine($"\nYou survived! Win {win}");
        }

        Console.WriteLine($"\nBalance: {player.Wallet.Balance}");
        Console.ReadLine();
    }


}
