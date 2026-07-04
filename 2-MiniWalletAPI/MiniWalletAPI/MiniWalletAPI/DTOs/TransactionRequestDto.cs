namespace MiniWalletAPI.DTOs
{
    public class TransactionRequestDto
    {
        public int WalletID { get; set; }
        public decimal Amount { get; set; }
    }
}
