namespace MiniWalletAPI.Models
{
    public class User
    {
        //Properties
        public int UserID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        //Navigation properties
        public Wallet UserWallet { get; set; }
    }
}
