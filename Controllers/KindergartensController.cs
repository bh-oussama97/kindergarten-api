using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KindergartenApi.Data;
using KindergartenApi.Models;
using Microsoft.AspNetCore.Authorization;

namespace KindergartenApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class KindergartensController : ControllerBase
    {
        private readonly KindergartenDbContext _context;

        public KindergartensController(KindergartenDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Kindergartens.ToListAsync();
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Kindergarten kindergarten)
        {
            _context.Kindergartens.Add(kindergarten);
            await _context.SaveChangesAsync();
            return Ok(kindergarten);
        }
    }
}
