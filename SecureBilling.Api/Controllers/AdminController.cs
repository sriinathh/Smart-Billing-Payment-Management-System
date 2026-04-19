using Microsoft.AspNetCore.Mvc;
using SecureBilling.Application.DTOs;
using SecureBilling.Application.Interfaces;

namespace SecureBilling.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;
        private readonly IBillService _billService;
        private readonly IPaymentService _paymentService;

        public AdminController(IAdminService adminService, IBillService billService, IPaymentService paymentService)
        {
            _adminService = adminService;
            _billService = billService;
            _paymentService = paymentService;
        }

        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard() => Ok(await _adminService.GetAdminDashboardAsync());

        [HttpPost("create-bill")]
        public async Task<IActionResult> CreateBill(CreateBillRequest request) => Ok(await _billService.CreateBillAsync(request));

        [HttpGet("payment-report")]
        public async Task<IActionResult> GetPaymentReport() => Ok(await _paymentService.GetPaymentReportAsync());

        [HttpGet("export-payments")]
        public async Task<IActionResult> ExportPayments()
        {
            var payments = await _paymentService.GetPaymentReportAsync();
            var csv = SecureBilling.Application.Services.ExportService.GenerateCsv(payments);
            return File(csv, "text/csv", $"Payments_{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        [HttpGet("audit-logs")]
        public async Task<IActionResult> GetAuditLogs() => Ok(await _adminService.GetAuditLogsAsync());

        [HttpDelete("delete-bill/{id}")]
        public async Task<IActionResult> DeleteBill(int id)
        {
            if (await _adminService.DeleteBillAsync(id)) return Ok("Bill deleted.");
            return BadRequest("Could not delete bill.");
        }
    }
}
