public class MinesGame : IGame
{
    class Tile
    {
        public int Number { get; set; }
        public bool IsMine { get; set; }
        public bool IsRevealed { get; set; }
    }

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

       
        int mines;
        while (true)
        {
            Console.Write("How many mines (1–24): ");
            if (int.TryParse(Console.ReadLine(), out mines) && mines >= 1 && mines < 25)
                break;

            Console.WriteLine("Invalid number.");
        }

        var board = GenerateBoard(mines);
        int safeClicks = 0;

        while (true)
        {
            Console.Clear();
            PrintBoard(board);

            double currentMultiplier = GetMultiplier(safeClicks, mines);

            Console.WriteLine($"\nSafe picks: {safeClicks}");
            Console.WriteLine($"Multiplier: x{currentMultiplier:F2}");
            Console.WriteLine($"Potential win: {(bet * (decimal)currentMultiplier):F2}");
            Console.WriteLine("Pick tile (1–25) OR type 'cashout'");

            string input = Console.ReadLine().ToLower();

            if (input == "cashout")
            {
                double multiplier = GetMultiplier(safeClicks, mines);
                decimal win = bet * (decimal)multiplier;

                Console.Clear();

                Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine("\n CASHED OUT!");
                Console.WriteLine($"Multiplier: x{multiplier:F2}");
                Console.WriteLine($"Won: {win:F2}");

                player.Wallet.Deposit(win);

                Thread.Sleep(2000);
                Console.ResetColor();

                return;
            }

            if (!int.TryParse(input, out int choice))
                continue;

            var tile = board.FirstOrDefault(t => t.Number == choice);

            if (tile == null || tile.IsRevealed)
            {
                Console.WriteLine("Invalid choice.");
                Console.ReadLine();
                continue;
            }

            tile.IsRevealed = true;

            
            if (tile.IsMine)
            {
                Console.Clear();
                RevealAll(board);
                PrintBoard(board);

                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine("\n BOOM! You hit a mine!");
                Console.WriteLine("You lost your bet.");

                Thread.Sleep(2000);
                Console.ResetColor();

                return;
            }

            
            safeClicks++;
        }
    }

    private List<Tile> GenerateBoard(int mineCount)
    {
        var board = new List<Tile>();

        for (int i = 1; i <= 25; i++)
        {
            board.Add(new Tile
            {
                Number = i,
                IsMine = false,
                IsRevealed = false
            });
        }

        Random rand = new Random();
        int placed = 0;

        while (placed < mineCount)
        {
            int index = rand.Next(0, 25);

            if (!board[index].IsMine)
            {
                board[index].IsMine = true;
                placed++;
            }
        }

        return board;
    }

    private void PrintBoard(List<Tile> board)
    {
        for (int i = 0; i < board.Count; i++)
        {
            var tile = board[i];

            if (tile.IsRevealed)
            {
                Console.Write(tile.IsMine ? "x" : "<3");
            }
            else
            {
                Console.Write($"{tile.Number:D2} ");
            }

            if ((i + 1) % 5 == 0)
                Console.WriteLine();
        }
    }

    private void RevealAll(List<Tile> board)
    {
        foreach (var tile in board)
            tile.IsRevealed = true;
    }

    private double GetMultiplier(int safeClicks, int mines)
    {
        return 1 + (safeClicks * (mines * 0.2));
    }
}