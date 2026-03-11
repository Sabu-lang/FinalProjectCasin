public class Player
{
    public string Username { get; set; }
    public string Password { get; set; }
    public Wallet Wallet { get; set; }

    public Player() { }

    public Player(string username, string password, decimal balance)
    {
        Username = username;
        Password = password;
        Wallet = new Wallet(balance);
    }
}