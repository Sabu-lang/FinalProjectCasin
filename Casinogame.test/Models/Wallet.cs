public class Wallet
{
    public decimal Balance { get; set; }

    public Wallet() { }

    public Wallet(decimal balance)
    {
        Balance = balance;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= 0)
            return false;

        if (Balance < amount)
        {
            Console.WriteLine("Not enough balance.");
            return false;
        }

        Balance -= amount;
        return true;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            Balance += amount;
    }
}