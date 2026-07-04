using System.ComponentModel.DataAnnotations;

namespace MiniWalletAPI.Models
{
    public class TransactionData
    {
        [Key]
        public int ID { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; }
        public DateTime DateTime { get; set; }
        //FK
        public int walletID { get; set; }
        // Navigation Property
        public Wallet Wallet { get; set; }
    }
}
