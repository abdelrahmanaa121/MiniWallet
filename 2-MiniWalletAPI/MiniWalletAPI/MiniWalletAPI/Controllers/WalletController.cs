using Microsoft.AspNetCore.Mvc;
using MiniWalletAPI.Services;
using MiniWalletAPI.DTOs;
using MiniWalletAPI.Data;

namespace MiniWalletAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WalletController : ControllerBase
    {
        private readonly IWalletService _walletService;
        public WalletController(IWalletService walletService)
        {
            _walletService = walletService;
        }

        [HttpGet("{id}/balance")]
        public async Task<IActionResult> GetBalance(int id)
        {
            var balance = await _walletService.GetBalanceAsync(id);
            return Ok(new { WalletId = id, Balance = balance });
        }

        [HttpPost("Deposite")]
        public async Task<IActionResult> Deposite([FromBody] TransactionRequestDto requestDto)
        {
            var success = await _walletService.DepositAsync(requestDto.WalletID, requestDto.Amount);

            if (!success)
            {
                return BadRequest(new { Message = "failed" });
            }
            return Ok(new { Message = "Done" });
        }
        [HttpPost("Withdraw")]
        public async Task<IActionResult> Withdraw([FromBody] TransactionRequestDto requestDto)
        {
            var success = await _walletService.WithdrawAsync(requestDto.WalletID, requestDto.Amount);

            if (!success)
            {
                return BadRequest(new { Message = "failed" });
            }
            return Ok(new { Message = "Done" });
        }
        [HttpPost("Create")]
        public async Task<IActionResult> CreateWallet(string UserName)
        {
            var newWalletID = await _walletService.CreateWalletAsync(UserName);
            return Ok(new { Message = "Wallet Created", WalletId = newWalletID });
        }
    }
    }

