
using MiniWalletAPI.Data;
using MiniWalletAPI.Models;
using System.Transactions;

namespace MiniWalletAPI.Services
{
    public class WalletService : IWalletService
    {
        private readonly Context _context;
        public WalletService(Context context)
        {
            _context = context;
        }
        public async Task<decimal> GetBalanceAsync(int walletid)
        {
            var wallet = await _context.wallets.FindAsync(walletid);
            return wallet == null ? 0 : wallet.Balance;
        }
        public async Task<bool> DepositAsync(int walletid, decimal amount)
        {
            return await ProcessTransactionAsync(walletid, amount, isDeposit: true);
        }
        public async Task<bool> WithdrawAsync(int walletid, decimal amount)
        {
            return await ProcessTransactionAsync(walletid, amount, isDeposit: false);
        }

        private async Task<bool> ProcessTransactionAsync(int walletid, decimal amount, bool isDeposit)
        {
            if (amount <= 0) return false;
            var wallet = await _context.wallets.FindAsync(walletid);
            if (wallet == null) return false;
            if (!isDeposit && wallet.Balance < amount) return false;
            wallet.Balance += isDeposit ? amount : -amount;

            var transactions = new TransactionData
            {
                walletID = walletid,
                Amount = amount,
                TransactionType = isDeposit? "Deposit" : "Withdraw"
            };
            await _context.walletTransactions.AddAsync(transactions);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<int> CreateWalletAsync(string userName)
        {
            var newUser = new User
            {
                Name = userName,
                Email=$"{userName}@test.com"
            };
            await _context.users.AddAsync(newUser);
            await _context.SaveChangesAsync();
            var newWallet = new Wallet
            {
                UserID=newUser.UserID,
                Balance = 0
            };
            await _context.wallets.AddAsync(newWallet);
            await _context.SaveChangesAsync();
            return newWallet.UserID;
        }
    }
}
