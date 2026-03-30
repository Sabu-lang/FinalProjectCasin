public class WithdrawalRequest
{
    public int Id { get; set; }
    public string Username { get; set; }
    public decimal Amount { get; set; }
    public string CryptoAddress { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}