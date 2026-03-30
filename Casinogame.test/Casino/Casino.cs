using System.Text.Json;

public class Casino
{
    private List<Player> _players = new List<Player>();
    private List<WithdrawalRequest> _withdrawalRequests = new List<WithdrawalRequest>();
    private List<DepositRequest> _depositRequests = new List<DepositRequest>();

    private string _playerFile = "Data/players.json";
    private string _transactionFile = "Data/transactions.txt";
    private string _withdrawalFile = "Data/withdrawals.json";
    private string _depositFile = "Data/deposits.json";

    public async Task LoadPlayers()
    {
        Directory.CreateDirectory("Data");

        if (!File.Exists(_playerFile))
        {
            _players = new List<Player>();
            CreateDefaultAdmin();
            await SavePlayers();
        }
        else
        {
            var json = await File.ReadAllTextAsync(_playerFile);

            if (string.IsNullOrWhiteSpace(json))
            {
                _players = new List<Player>();
                CreateDefaultAdmin();
                await SavePlayers();
            }
            else
            {
                var players = JsonSerializer.Deserialize<List<Player>>(json);
                _players = players ?? new List<Player>();

                if (!_players.Any(p => p.IsAdmin))
                {
                    CreateDefaultAdmin();
                    await SavePlayers();
                }
            }
        }

        await LoadWithdrawals();
        await LoadDeposits();
    }

    private async Task LoadWithdrawals()
    {
        Directory.CreateDirectory("Data");

        if (!File.Exists(_withdrawalFile))
        {
            _withdrawalRequests = new List<WithdrawalRequest>();
            await SaveWithdrawals();
            return;
        }

        var json = await File.ReadAllTextAsync(_withdrawalFile);

        if (string.IsNullOrWhiteSpace(json))
        {
            _withdrawalRequests = new List<WithdrawalRequest>();
            await SaveWithdrawals();
            return;
        }

        var requests = JsonSerializer.Deserialize<List<WithdrawalRequest>>(json);
        _withdrawalRequests = requests ?? new List<WithdrawalRequest>();
    }

    private async Task SaveWithdrawals()
    {
        Directory.CreateDirectory("Data");

        var json = JsonSerializer.Serialize(_withdrawalRequests, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_withdrawalFile, json);
    }

    private async Task LoadDeposits()
    {
        Directory.CreateDirectory("Data");

        if (!File.Exists(_depositFile))
        {
            _depositRequests = new List<DepositRequest>();
            await SaveDeposits();
            return;
        }

        var json = await File.ReadAllTextAsync(_depositFile);

        if (string.IsNullOrWhiteSpace(json))
        {
            _depositRequests = new List<DepositRequest>();
            await SaveDeposits();
            return;
        }

        var requests = JsonSerializer.Deserialize<List<DepositRequest>>(json);
        _depositRequests = requests ?? new List<DepositRequest>();
    }

    private async Task SaveDeposits()
    {
        Directory.CreateDirectory("Data");

        var json = JsonSerializer.Serialize(_depositRequests, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await File.WriteAllTextAsync(_depositFile, json);
    }

    private void CreateDefaultAdmin()
    {
        if (_players.Any(p => p.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)))
            return;

        _players.Add(new Player("admin", "admin123", 0, true));
    }

    public async Task SavePlayers()
    {
        Directory.CreateDirectory("Data");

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

        if (_players.Any(p => p.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("Username already exists.");
            Console.ReadLine();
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

        var player = _players.FirstOrDefault(p =>
            p.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            p.Password == password);

        if (player == null)
        {
            Console.WriteLine("Invalid login.");
            Console.ReadLine();
            return null;
        }

        Console.WriteLine($"Welcome {player.Username}");
        Console.WriteLine($"Balance: {player.Wallet.Balance}");
        Console.WriteLine($"Role: {(player.IsAdmin ? "Admin" : "Player")}");

        Console.ReadLine();
        return player;
    }

    public async Task Start(Player player)
    {
        if (player.IsAdmin)
        {
            await AdminPanel(player);
            return;
        }

        while (true)
        {
            Console.Clear();

            Console.WriteLine("===== CASINO =====");
            Console.WriteLine($"Player: {player.Username}");
            Console.WriteLine($"Balance: {player.Wallet.Balance}");
            Console.WriteLine();

            Console.Write("Profit: ");
            WriteProfit(player.NetProfit);

            Console.WriteLine($"Games Played: {player.GamesPlayed}");
            Console.WriteLine($"Games Won: {player.GamesWon}");
            Console.WriteLine($"Win Rate: {player.WinRate:F2}%");
            Console.WriteLine();

            if (!player.CanPlay)
            {
                Console.WriteLine("Your account is blocked from playing.");
                Console.WriteLine("Press ENTER to logout...");
                Console.ReadLine();
                await SavePlayers();
                return;
            }

            Console.WriteLine("1. Games");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. My Deposits");
            Console.WriteLine("5. My Withdrawals");
            Console.WriteLine("6. Transactions");
            Console.WriteLine("7. Leaderboard");
            Console.WriteLine("8. Exit");

            Console.Write("\nChoose option: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    GamesMenu(player);
                    await SavePlayers();
                    break;

                case "2":
                    await RequestDeposit(player);
                    break;

                case "3":
                    await RequestWithdrawal(player);
                    break;

                case "4":
                    ShowMyDeposits(player);
                    break;

                case "5":
                    ShowMyWithdrawals(player);
                    break;

                case "6":
                    ShowTransactions(player);
                    break;

                case "7":
                    ShowLeaderboard();
                    break;

                case "8":
                    await SavePlayers();
                    await SaveWithdrawals();
                    await SaveDeposits();
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private void GamesMenu(Player player)
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine("===== GAMES =====");
            Console.WriteLine($"Player: {player.Username}");
            Console.WriteLine($"Balance: {player.Wallet.Balance}");
            Console.WriteLine();

            Console.WriteLine("1. Blackjack");
            Console.WriteLine("2. Roulette");
            Console.WriteLine("3. Coin Flip");
            Console.WriteLine("4. Chicken Cross");
            Console.WriteLine("5. Russian Roulette");
            Console.WriteLine("6. Mines");
            Console.WriteLine("7. Slots");
            Console.WriteLine("8. Crash");
            Console.WriteLine("9. Back");

            Console.Write("\nChoose game: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    new BlackjackGame().Play(player);
                    break;
                case "2":
                    new RouletteGame().Play(player);
                    break;
                case "3":
                    new CoinFlipGame().Play(player);
                    break;
                case "4":
                    new ChickenCrossGame().Play(player);
                    break;
                case "5":
                    new RussianRouletteGame().Play(player);
                    break;
                case "6":
                    new MinesGame().Play(player);
                    break;
                case "7":
                    new SlotsGame().Play(player);
                    break;
                case "8":
                    new CrashGame().Play(player);
                    break;
                case "9":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private async Task AdminPanel(Player admin)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== ADMIN PANEL =====");
            Console.WriteLine($"Admin: {admin.Username}");
            Console.WriteLine();

            Console.WriteLine("1. View all users");
            Console.WriteLine("2. View one user");
            Console.WriteLine("3. Change user balance");
            Console.WriteLine("4. Edit user stats");
            Console.WriteLine("5. Block / Unblock user from playing");
            Console.WriteLine("6. Promote user to admin");
            Console.WriteLine("7. Demote admin to player");
            Console.WriteLine("8. Transactions of a user");
            Console.WriteLine("9. Deposit requests");
            Console.WriteLine("10. Withdrawal requests");
            Console.WriteLine("11. Logout");

            Console.Write("\nChoose option: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowAllUsers();
                    break;
                case "2":
                    ShowSingleUser();
                    break;
                case "3":
                    ChangeUserBalance();
                    await SavePlayers();
                    break;
                case "4":
                    EditUserStats();
                    await SavePlayers();
                    break;
                case "5":
                    ToggleUserCanPlay();
                    await SavePlayers();
                    break;
                case "6":
                    PromoteUserToAdmin();
                    await SavePlayers();
                    break;
                case "7":
                    DemoteAdminToPlayer(admin);
                    await SavePlayers();
                    break;
                case "8":
                    ShowTransactionsForAdmin();
                    break;
                case "9":
                    await DepositRequestsAdminMenu();
                    break;
                case "10":
                    await WithdrawalRequestsAdminMenu();
                    break;
                case "11":
                    await SavePlayers();
                    await SaveWithdrawals();
                    await SaveDeposits();
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private async Task RequestDeposit(Player player)
    {
        Console.Clear();
        Console.WriteLine("===== DEPOSIT =====\n");

        string casinoCryptoAddress = "ltc1qn0gtrx5mr2vcs6nv7zqccdhxwn9prf7p6y8ezd";

        Console.WriteLine("Send your crypto to this address:");
        Console.WriteLine(casinoCryptoAddress);
        Console.WriteLine();

        decimal amount;

        while (true)
        {
            Console.Write("Enter amount sent: ");
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out amount) && amount > 0)
                break;

            Console.WriteLine("Invalid amount.");
        }

        Console.Write("Enter TX ID: ");
        string txId = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(txId))
        {
            Console.WriteLine("TX ID cannot be empty.");
            Console.ReadLine();
            return;
        }

        int nextId = _depositRequests.Count == 0 ? 1 : _depositRequests.Max(x => x.Id) + 1;

        DepositRequest request = new DepositRequest
        {
            Id = nextId,
            Username = player.Username,
            Amount = amount,
            CryptoAddress = txId,
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        _depositRequests.Add(request);

        Directory.CreateDirectory("Data");
        File.AppendAllText(
            _transactionFile,
            $"{player.Username} requested deposit {amount} with TX ID {txId} [{request.Status}]\n"
        );

        await SaveDeposits();

        Console.WriteLine("\nDeposit request submitted and waiting for admin review.");
        Console.ReadLine();
    }

    private void ShowMyDeposits(Player player)
    {
        Console.Clear();
        Console.WriteLine("===== MY DEPOSITS =====\n");

        var requests = _depositRequests
            .Where(x => x.Username.Equals(player.Username, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(x => x.Id)
            .ToList();

        if (requests.Count == 0)
        {
            Console.WriteLine("No deposit requests found.");
            Console.ReadLine();
            return;
        }

        foreach (var request in requests)
        {
            Console.WriteLine($"ID: {request.Id}");
            Console.WriteLine($"Amount: {request.Amount}");
            Console.WriteLine($"TX ID: {request.CryptoAddress}");
            WriteStatusLine(request.Status);
            Console.WriteLine($"Created: {request.CreatedAt}");
            Console.WriteLine(new string('-', 35));
        }

        Console.ReadLine();
    }

    private async Task RequestWithdrawal(Player player)
    {
        Console.Clear();
        Console.WriteLine("===== WITHDRAW =====\n");

        decimal amount;

        while (true)
        {
            Console.Write("Enter amount: ");
            string input = Console.ReadLine();

            if (decimal.TryParse(input, out amount) && amount > 0)
                break;

            Console.WriteLine("Invalid amount.");
        }

        Console.Write("Enter crypto address: ");
        string cryptoAddress = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(cryptoAddress))
        {
            Console.WriteLine("Crypto address cannot be empty.");
            Console.ReadLine();
            return;
        }

        if (!player.Wallet.Withdraw(amount))
        {
            Console.ReadLine();
            return;
        }

        int nextId = _withdrawalRequests.Count == 0 ? 1 : _withdrawalRequests.Max(x => x.Id) + 1;

        WithdrawalRequest request = new WithdrawalRequest
        {
            Id = nextId,
            Username = player.Username,
            Amount = amount,
            CryptoAddress = cryptoAddress,
            Status = "Pending",
            CreatedAt = DateTime.Now
        };

        _withdrawalRequests.Add(request);

        Directory.CreateDirectory("Data");
        File.AppendAllText(
            _transactionFile,
            $"{player.Username} requested withdrawal {amount} to {cryptoAddress} [{request.Status}]\n"
        );

        await SavePlayers();
        await SaveWithdrawals();

        Console.WriteLine("\nWithdrawal request submitted and is now pending admin review.");
        Console.WriteLine($"New balance: {player.Wallet.Balance}");
        Console.ReadLine();
    }

    private void ShowMyWithdrawals(Player player)
    {
        Console.Clear();
        Console.WriteLine("===== MY WITHDRAWALS =====\n");

        var requests = _withdrawalRequests
            .Where(x => x.Username.Equals(player.Username, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(x => x.Id)
            .ToList();

        if (requests.Count == 0)
        {
            Console.WriteLine("No withdrawal requests found.");
            Console.ReadLine();
            return;
        }

        foreach (var request in requests)
        {
            Console.WriteLine($"ID: {request.Id}");
            Console.WriteLine($"Amount: {request.Amount}");
            Console.WriteLine($"Address: {request.CryptoAddress}");
            WriteStatusLine(request.Status);
            Console.WriteLine($"Created: {request.CreatedAt}");
            Console.WriteLine(new string('-', 35));
        }

        Console.ReadLine();
    }

    private async Task DepositRequestsAdminMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== DEPOSIT REQUESTS =====\n");

            var requests = _depositRequests
                .OrderByDescending(x => x.Id)
                .ToList();

            if (requests.Count == 0)
            {
                Console.WriteLine("No deposit requests.");
            }
            else
            {
                foreach (var request in requests)
                {
                    Console.Write($"ID: {request.Id} | User: {request.Username} | Amount: {request.Amount} | TX ID: {request.CryptoAddress} | ");
                    WriteStatusInline(request.Status);
                }
            }

            Console.WriteLine();
            Console.WriteLine("1. Approve deposit");
            Console.WriteLine("2. Reject deposit");
            Console.WriteLine("3. Back");

            Console.Write("\nChoose option: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    await ApproveDepositRequest();
                    break;
                case "2":
                    await RejectDepositRequest();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private async Task ApproveDepositRequest()
    {
        Console.Write("\nEnter request ID to approve: ");

        if (!int.TryParse(Console.ReadLine(), out int requestId))
        {
            Console.WriteLine("Invalid ID.");
            Console.ReadLine();
            return;
        }

        var request = _depositRequests.FirstOrDefault(x => x.Id == requestId);

        if (request == null)
        {
            Console.WriteLine("Request not found.");
            Console.ReadLine();
            return;
        }

        if (request.Status != "Pending")
        {
            Console.WriteLine("Only pending requests can be approved.");
            Console.ReadLine();
            return;
        }

        var player = FindPlayer(request.Username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        player.Wallet.Deposit(request.Amount);
        request.Status = "Approved";

        File.AppendAllText(
            _transactionFile,
            $"{request.Username} deposit {request.Amount} approved with TX ID {request.CryptoAddress}\n"
        );

        await SavePlayers();
        await SaveDeposits();

        Console.WriteLine("Deposit approved and balance added.");
        Console.ReadLine();
    }

    private async Task RejectDepositRequest()
    {
        Console.Write("\nEnter request ID to reject: ");

        if (!int.TryParse(Console.ReadLine(), out int requestId))
        {
            Console.WriteLine("Invalid ID.");
            Console.ReadLine();
            return;
        }

        var request = _depositRequests.FirstOrDefault(x => x.Id == requestId);

        if (request == null)
        {
            Console.WriteLine("Request not found.");
            Console.ReadLine();
            return;
        }

        if (request.Status != "Pending")
        {
            Console.WriteLine("Only pending requests can be rejected.");
            Console.ReadLine();
            return;
        }

        request.Status = "Rejected";

        File.AppendAllText(
            _transactionFile,
            $"{request.Username} deposit {request.Amount} rejected with TX ID {request.CryptoAddress}\n"
        );

        await SaveDeposits();

        Console.WriteLine("Deposit rejected.");
        Console.ReadLine();
    }

    private async Task WithdrawalRequestsAdminMenu()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("===== WITHDRAWAL REQUESTS =====\n");

            var requests = _withdrawalRequests
                .OrderByDescending(x => x.Id)
                .ToList();

            if (requests.Count == 0)
            {
                Console.WriteLine("No withdrawal requests.");
            }
            else
            {
                foreach (var request in requests)
                {
                    Console.Write($"ID: {request.Id} | User: {request.Username} | Amount: {request.Amount} | ");
                    WriteStatusInline(request.Status);
                }
            }

            Console.WriteLine();
            Console.WriteLine("1. Approve request");
            Console.WriteLine("2. Reject request");
            Console.WriteLine("3. Back");

            Console.Write("\nChoose option: ");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    await ApproveWithdrawalRequest();
                    break;
                case "2":
                    await RejectWithdrawalRequest();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    private async Task ApproveWithdrawalRequest()
    {
        Console.Write("\nEnter request ID to approve: ");

        if (!int.TryParse(Console.ReadLine(), out int requestId))
        {
            Console.WriteLine("Invalid ID.");
            Console.ReadLine();
            return;
        }

        var request = _withdrawalRequests.FirstOrDefault(x => x.Id == requestId);

        if (request == null)
        {
            Console.WriteLine("Request not found.");
            Console.ReadLine();
            return;
        }

        if (request.Status != "Pending")
        {
            Console.WriteLine("Only pending requests can be approved.");
            Console.ReadLine();
            return;
        }

        request.Status = "Approved";

        File.AppendAllText(
            _transactionFile,
            $"{request.Username} withdrawal {request.Amount} approved to {request.CryptoAddress}\n"
        );

        await SaveWithdrawals();

        Console.WriteLine("Withdrawal approved.");
        Console.ReadLine();
    }

    private async Task RejectWithdrawalRequest()
    {
        Console.Write("\nEnter request ID to reject: ");

        if (!int.TryParse(Console.ReadLine(), out int requestId))
        {
            Console.WriteLine("Invalid ID.");
            Console.ReadLine();
            return;
        }

        var request = _withdrawalRequests.FirstOrDefault(x => x.Id == requestId);

        if (request == null)
        {
            Console.WriteLine("Request not found.");
            Console.ReadLine();
            return;
        }

        if (request.Status != "Pending")
        {
            Console.WriteLine("Only pending requests can be rejected.");
            Console.ReadLine();
            return;
        }

        var player = FindPlayer(request.Username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        player.Wallet.Deposit(request.Amount);
        request.Status = "Rejected";

        File.AppendAllText(
            _transactionFile,
            $"{request.Username} withdrawal {request.Amount} rejected and refunded\n"
        );

        await SavePlayers();
        await SaveWithdrawals();

        Console.WriteLine("Withdrawal rejected and user refunded.");
        Console.ReadLine();
    }

    private void ShowAllUsers()
    {
        Console.Clear();
        Console.WriteLine("===== ALL USERS =====\n");

        if (_players.Count == 0)
        {
            Console.WriteLine("No users found.");
            Console.ReadLine();
            return;
        }

        foreach (var p in _players.OrderBy(x => x.Username))
        {
            Console.WriteLine($"Username: {p.Username}");
            Console.WriteLine($"Role: {(p.IsAdmin ? "Admin" : "Player")}");
            Console.WriteLine($"Can Play: {p.CanPlay}");
            Console.WriteLine($"Balance: {p.Wallet.Balance}");
            Console.WriteLine($"Games Played: {p.GamesPlayed}");
            Console.WriteLine($"Games Won: {p.GamesWon}");
            Console.WriteLine($"Total Wagered: {p.TotalWagered}");
            Console.WriteLine($"Total Won: {p.TotalWon}");
            Console.Write("Net Profit: ");
            WriteProfit(p.NetProfit);
            Console.WriteLine($"Win Rate: {p.WinRate:F2}%");
            Console.WriteLine(new string('-', 30));
        }

        Console.ReadLine();
    }

    private void ShowSingleUser()
    {
        Console.Clear();
        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        var player = FindPlayer(username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine($"\nUsername: {player.Username}");
        Console.WriteLine($"Role: {(player.IsAdmin ? "Admin" : "Player")}");
        Console.WriteLine($"Can Play: {player.CanPlay}");
        Console.WriteLine($"Balance: {player.Wallet.Balance}");
        Console.WriteLine($"Games Played: {player.GamesPlayed}");
        Console.WriteLine($"Games Won: {player.GamesWon}");
        Console.WriteLine($"Total Wagered: {player.TotalWagered}");
        Console.WriteLine($"Total Won: {player.TotalWon}");
        Console.Write("Net Profit: ");
        WriteProfit(player.NetProfit);
        Console.WriteLine($"Win Rate: {player.WinRate:F2}%");

        Console.ReadLine();
    }

    private void ChangeUserBalance()
    {
        Console.Clear();
        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        var player = FindPlayer(username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        Console.WriteLine($"Current balance: {player.Wallet.Balance}");
        Console.Write("Enter new balance: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal newBalance) || newBalance < 0)
        {
            Console.WriteLine("Invalid balance.");
            Console.ReadLine();
            return;
        }

        player.Wallet.Balance = newBalance;

        Console.WriteLine("Balance updated.");
        Console.ReadLine();
    }

    private void EditUserStats()
    {
        Console.Clear();
        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        var player = FindPlayer(username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        Console.Write($"Games Played ({player.GamesPlayed}): ");
        if (int.TryParse(Console.ReadLine(), out int gamesPlayed) && gamesPlayed >= 0)
            player.GamesPlayed = gamesPlayed;

        Console.Write($"Games Won ({player.GamesWon}): ");
        if (int.TryParse(Console.ReadLine(), out int gamesWon) && gamesWon >= 0)
            player.GamesWon = gamesWon;

        Console.Write($"Total Wagered ({player.TotalWagered}): ");
        if (decimal.TryParse(Console.ReadLine(), out decimal totalWagered) && totalWagered >= 0)
            player.TotalWagered = totalWagered;

        Console.Write($"Total Won ({player.TotalWon}): ");
        if (decimal.TryParse(Console.ReadLine(), out decimal totalWon) && totalWon >= 0)
            player.TotalWon = totalWon;

        Console.WriteLine("Stats updated.");
        Console.ReadLine();
    }

    private void ToggleUserCanPlay()
    {
        Console.Clear();
        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        var player = FindPlayer(username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        if (player.IsAdmin)
        {
            Console.WriteLine("Admins are management-only accounts.");
            Console.ReadLine();
            return;
        }

        player.CanPlay = !player.CanPlay;

        Console.WriteLine(player.CanPlay
            ? "User can now play."
            : "User is now blocked from playing.");

        Console.ReadLine();
    }

    private void PromoteUserToAdmin()
    {
        Console.Clear();
        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        var player = FindPlayer(username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        player.IsAdmin = true;
        player.CanPlay = false;

        Console.WriteLine("User promoted to admin.");
        Console.ReadLine();
    }

    private void DemoteAdminToPlayer(Player currentAdmin)
    {
        Console.Clear();
        Console.Write("Enter admin username: ");
        string username = Console.ReadLine();

        var player = FindPlayer(username);

        if (player == null)
        {
            Console.WriteLine("User not found.");
            Console.ReadLine();
            return;
        }

        if (!player.IsAdmin)
        {
            Console.WriteLine("That user is not an admin.");
            Console.ReadLine();
            return;
        }

        if (player.Username.Equals(currentAdmin.Username, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("You cannot demote yourself.");
            Console.ReadLine();
            return;
        }

        player.IsAdmin = false;
        player.CanPlay = true;

        Console.WriteLine("Admin demoted to player.");
        Console.ReadLine();
    }

    private void ShowTransactionsForAdmin()
    {
        Console.Clear();
        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        if (!File.Exists(_transactionFile))
        {
            Console.WriteLine("No transactions.");
            Console.ReadLine();
            return;
        }

        var lines = File.ReadAllLines(_transactionFile)
            .Where(l => l.StartsWith(username + " ", StringComparison.OrdinalIgnoreCase));

        Console.WriteLine($"\n=== Transactions for {username} ===\n");

        foreach (var line in lines)
            Console.WriteLine(line);

        Console.ReadLine();
    }

    private Player FindPlayer(string username)
    {
        return _players.FirstOrDefault(p =>
            p.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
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
            .Where(l => l.StartsWith(player.Username + " ", StringComparison.OrdinalIgnoreCase));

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
            .Where(p => !p.IsAdmin)
            .OrderByDescending(p => p.Wallet.Balance)
            .Take(5);

        foreach (var p in top)
        {
            Console.WriteLine($"{p.Username} - {p.Wallet.Balance}");
        }

        Console.ReadLine();
    }

    private void WriteStatusLine(string status)
    {
        if (status == "Approved")
            Console.ForegroundColor = ConsoleColor.Green;
        else if (status == "Rejected")
            Console.ForegroundColor = ConsoleColor.Red;
        else
            Console.ForegroundColor = ConsoleColor.White;

        Console.WriteLine($"Status: {status}");
        Console.ResetColor();
    }

    private void WriteStatusInline(string status)
    {
        if (status == "Approved")
            Console.ForegroundColor = ConsoleColor.Green;
        else if (status == "Rejected")
            Console.ForegroundColor = ConsoleColor.Red;
        else
            Console.ForegroundColor = ConsoleColor.White;

        Console.WriteLine($"Status: {status}");
        Console.ResetColor();
    }

    private void WriteProfit(decimal profit)
    {
        if (profit > 0)
            Console.ForegroundColor = ConsoleColor.Green;
        else if (profit < 0)
            Console.ForegroundColor = ConsoleColor.Red;
        else
            Console.ForegroundColor = ConsoleColor.White;

        Console.WriteLine(profit);
        Console.ResetColor();
    }
}