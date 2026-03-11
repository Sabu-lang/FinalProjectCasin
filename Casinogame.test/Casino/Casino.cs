using System.Text.Json;

public class Casino
{
    private List<Player> _players = new List<Player>();
    private string _playerFile = "Data/players.json";
    private string _transactionFile = "Data/transactions.txt";


public async Task LoadPlayers()
    {
        if (!File.Exists(_playerFile))
        {
            _players = new List<Player>();
            return;
        }

        var json = await File.ReadAllTextAsync(_playerFile);

        if (string.IsNullOrWhiteSpace(json))
        {
            _players = new List<Player>();
            return;
        }

        var players = JsonSerializer.Deserialize<List<Player>>(json);

        if (players != null)
            _players = players;
    }

    public async Task SavePlayers()
    {
        var json = JsonSerializer.Serialize(_players, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_playerFile, json);
    }

    public async Task Register()
    {
        Console.Clear();

        string username;

        while (true)
        {
            Console.Write("Create username: ");
            username = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(username))
                break;

            Console.WriteLine("Invalid username.");
        }

        if (_players.Any(p => p.Username == username))
        {
            Console.WriteLine("Username already exists.");
            return;
        }

        string password;

        while (true)
        {
            Console.Write("Create password: ");
            password = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(password))
                break;

            Console.WriteLine("Invalid password.");
        }

        Player player = new Player(username, password, 1000);

        _players.Add(player);

        await SavePlayers();

        Console.WriteLine("Account created.");
        Console.ReadLine();
    }

    public Player Login()
    {
        Console.Clear();

        Console.Write("Username: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        var player = _players
            .FirstOrDefault(p => p.Username == username && p.Password == password);

        if (player == null)
        {
            Console.WriteLine("Invalid login.");
            Console.ReadLine();
            return null;
        }

        Console.WriteLine($"Welcome {player.Username}");
        Console.WriteLine($"Balance: {player.Wallet.Balance}");

        Console.ReadLine();

        return player;
    }

    public async Task Start(Player player)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("===== CASINO =====");
            Console.WriteLine($"Balance: {player.Wallet.Balance}\n");

            Console.WriteLine("1 Blackjack");
            Console.WriteLine("2 Roulette");
            Console.WriteLine("3 Coin Flip");
            Console.WriteLine("4 Chicken Cross");
            Console.WriteLine("5 Russian Roulette");
            Console.WriteLine("6 Deposit");
            Console.WriteLine("7 Transactions");
            Console.WriteLine("8 Leaderboard");
            Console.WriteLine("9 Exit");

            int choice;

            while (true)
            {
                Console.Write("Choose option: ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out choice) && choice >= 1 && choice <= 9)
                    break;

                Console.WriteLine("Invalid option.");
            }

            switch (choice)
            {
                case 1:
                    new BlackjackGame().Play(player);
                    break;

                case 2:
                    new RouletteGame().Play(player);
                    break;

                case 3:
                    new CoinFlipGame().Play(player);
                    break;

                case 4:
                    new ChickenCrossGame().Play(player);
                    break;

                case 5:
                    new RussianRouletteGame().Play(player);
                    break;

                case 6:
                    Deposit(player);
                    break;

                case 7:
                    ShowTransactions(player);
                    break;

                case 8:
                    ShowLeaderboard();
                    break;

                case 9:
                    await SavePlayers();
                    return;
            }
        }
    }

    private void Deposit(Player player)
    {
        Console.Clear();

        decimal amount;

        while (true)
        {
            Console.Write("Deposit amount: ");
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out amount) && amount > 0)
                break;

            Console.WriteLine("Invalid amount.");
        }

        player.Wallet.Deposit(amount);

        Directory.CreateDirectory("Data");

        File.AppendAllText(
            _transactionFile,
            $"{player.Username} deposited {amount}\n"
        );

        Console.WriteLine($"New balance: {player.Wallet.Balance}");
        Console.ReadLine();
    }

    private void ShowTransactions(Player player)
    {
        Console.Clear();

        if (!File.Exists(_transactionFile))
        {
            Console.WriteLine("No transactions.");
            Console.ReadLine();
            return;
        }

        var lines = File.ReadAllLines(_transactionFile)
            .Where(l => l.StartsWith(player.Username));

        Console.WriteLine("=== Transactions ===\n");

        foreach (var line in lines)
            Console.WriteLine(line);

        Console.ReadLine();
    }

    private void ShowLeaderboard()
    {
        Console.Clear();

        Console.WriteLine("=== Leaderboard ===\n");

        var top = _players
            .OrderByDescending(p => p.Wallet.Balance)
            .Take(5);

        foreach (var p in top)
        {
            Console.WriteLine($"{p.Username} - {p.Wallet.Balance}");
        }

        Console.ReadLine();
    }


}
