namespace MiniWalletAPI.Models
{
    public class Wallet
    {
        //Properties
        public int WalletID { get; set; }
        public decimal Balance { get; set; }
        //Foreign Key
        public int UserID { get; set; }
        //Navigation properties
        public User Owner { get; set; }

        public ICollection<TransactionData> walletTransactions { get; set; } = new List<TransactionData>();
    }
}
