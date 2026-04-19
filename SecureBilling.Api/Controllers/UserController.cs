using Microsoft.AspNetCore.Mvc;
using SecureBilling.Application.DTOs;
using SecureBilling.Application.Interfaces;
using System.Security.Claims;

namespace SecureBilling.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IBillService _billService;
        private readonly IPaymentService _paymentService;

        public UserController(IUserService userService, IBillService billService, IPaymentService paymentService)
        {
            _userService = userService;
            _billService = billService;
            _paymentService = paymentService;
        }

        private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard() => Ok(await _userService.GetUserDashboardAsync(GetUserId()));

        [HttpGet("my-bills")]
        public async Task<IActionResult> GetMyBills() => Ok(await _billService.GetUserBillsAsync(GetUserId()));

        [HttpPost("pay-bill")]
        public async Task<IActionResult> PayBill(PayBillRequest request)
        {
            try { return Ok(await _paymentService.ProcessPaymentAsync(request)); }
            catch (Exception ex) { return BadRequest(ex.Message); }
        }

        [HttpGet("payment-history")]
        public async Task<IActionResult> GetPaymentHistory() => Ok(await _paymentService.GetUserPaymentHistoryAsync(GetUserId()));

        [HttpPut("update-profile")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileRequest request) => Ok(await _userService.UpdateProfileAsync(GetUserId(), request));

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
        {
            if (await _userService.ChangePasswordAsync(GetUserId(), request)) return Ok("Password changed successfully.");
            return BadRequest("Failed to change password.");
        }
    }
}
