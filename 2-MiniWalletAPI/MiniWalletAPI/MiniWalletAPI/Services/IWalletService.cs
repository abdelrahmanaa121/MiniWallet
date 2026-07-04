namespace MiniWalletAPI.Services
{
    public interface IWalletService
    {
        Task<decimal> GetBalanceAsync(int walletid);
        Task<bool> DepositAsync(int walletid, decimal amount);
        Task<bool> WithdrawAsync(int walletid, decimal amount);
        Task<int> CreateWalletAsync(string userName);
    }
}
