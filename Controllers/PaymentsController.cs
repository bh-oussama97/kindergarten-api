using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KindergartenApi.Data;
using KindergartenApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace KindergartenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PaymentsController : ControllerBase
    {
        private readonly KindergartenDbContext _context;
        public PaymentsController(KindergartenDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetPayments() => Ok(await _context.PaymentTransactions.ToListAsync());

        [HttpPost]
        public async Task<IActionResult> AddPayment([FromBody] PaymentTransaction payment)
        {
            _context.PaymentTransactions.Add(payment);
            await _context.SaveChangesAsync();
            return Ok(payment);
        }
    }
}
