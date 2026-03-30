public class Player
{
    public string Username { get; set; }
    public string Password { get; set; }
    public Wallet Wallet { get; set; }

    public bool IsAdmin { get; set; } = false;
    public bool CanPlay { get; set; } = true;

    public int GamesPlayed { get; set; }
    public int GamesWon { get; set; }
    public decimal TotalWagered { get; set; }
    public decimal TotalWon { get; set; }
    public decimal NetProfit => TotalWon - TotalWagered;
    public decimal WinRate => GamesPlayed == 0 ? 0 : (decimal)GamesWon / GamesPlayed * 100;
    public Player() { }
    public Player(string username, string password, decimal balance, bool isAdmin = false)
    {
        Username = username;
        Password = password;
        Wallet = new Wallet(balance);

        IsAdmin = isAdmin;
        CanPlay = !isAdmin;
    }
}