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
    public class SchedulesController : ControllerBase
    {
        private readonly KindergartenDbContext _context;
        public SchedulesController(KindergartenDbContext context) => _context = context;

        [HttpGet]
        public async Task<IActionResult> GetSchedules()
        {
            var list = await _context.ScheduleItems.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> AddSchedule([FromBody] ScheduleItem item)
        {
            _context.ScheduleItems.Add(item);
            await _context.SaveChangesAsync();
            return Ok(item);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSchedule(string id)
        {
            var item = await _context.ScheduleItems.FindAsync(id);
            if (item == null) return NotFound();
            _context.ScheduleItems.Remove(item);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Deleted successfully" });
        }
    }
}
