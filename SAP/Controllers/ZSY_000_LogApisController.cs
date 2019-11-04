using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SAP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SAP.Controllers
{
    [Route("api/[controller]")]
    [ApiController] 
    [Authorize(Roles = "Administrator")]
    public class ZSY_000_LogApisController : ControllerBase
    {
        private readonly IntegrationDBContext _context;

        public ZSY_000_LogApisController(IntegrationDBContext context)
        {
            _context = context;
        }

        // GET: api/LogApis
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogApi>>> GetLogApi()
        {
            return await _context.LogApi.ToListAsync();
        }

        // GET: api/LogApis/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LogApi>> GetLogApi(int id)
        {
            var logApi = await _context.LogApi.FindAsync(id);

            if (logApi == null)
            {
                return NotFound();
            }

            return logApi;
        }

        // PUT: api/LogApis/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLogApi(int id, LogApi logApi)
        {
            if (id != logApi.LogId)
            {
                return BadRequest();
            }

            _context.Entry(logApi).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LogApiExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/LogApis
        [HttpPost]
        public async Task<ActionResult<LogApi>> PostLogApi(LogApi logApi)
        {
            _context.LogApi.Add(logApi);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetLogApi", new { id = logApi.LogId }, logApi);
        }

        // DELETE: api/LogApis/5
        [HttpDelete("{id}")]
        public async Task<ActionResult<LogApi>> DeleteLogApi(int id)
        {
            var logApi = await _context.LogApi.FindAsync(id);
            if (logApi == null)
            {
                return NotFound();
            }

            _context.LogApi.Remove(logApi);
            await _context.SaveChangesAsync();

            return logApi;
        }

        private bool LogApiExists(int id)
        {
            return _context.LogApi.Any(e => e.LogId == id);
        }
    }
}
