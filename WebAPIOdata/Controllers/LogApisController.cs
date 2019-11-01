using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using M7A7.Model;

namespace WebAPIOdata.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogApisController : ControllerBase
    {
        private readonly SQLiteDBContext _context;

        public LogApisController(SQLiteDBContext context)
        {
            _context = context;
        }

        // GET: api/LogApis
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogApi>>> GetLogApi()
        {
            return await _context.LogApi.ToListAsync();
        }

        //// GET: api/LogApis2
        //[HttpGet("{parametro}")]
        //public async Task<ActionResult<IEnumerable<LogApi>>> GetLogApi(string parametro)
        //{
        //   // return _context.LogApi.Where(t => t.UserName.Contains("Marcelo")).ToList();


        //    //string nome = "Marcelo";
        //    string nome = $"{parametro}";
        //    string appFilter = "bbbbbb";
        //    var sql = $"SELECT * FROM LogApi WHERE {parametro}";
        //    var x = _context.LogApi.FromSqlInterpolated($"SELECT * FROM LogApi WHERE UserName = {nome} and appFilter = {appFilter}");
        //   // var x = _context.LogApi.FromSqlInterpolated($"SELECT * FROM LogApi WHERE {parametro}");
        //    return await x.ToListAsync();
        //    // return await _context.LogApi.ToListAsync();
        //}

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
        //// GET: api/LogApis/5
        //[HttpGet("{parametro}")]
        //public ActionResult<LogApi> GetLogApi(string parametro)
        //{
        //    if (parametro == null)
        //    {
        //        return NotFound();
        //    }

        //    return tbl_menu.Where(t => t.Status == true).ToList();
        //    var x =  _context.LogApi.FromSqlInterpolated($"SELECT * FROM LogApi WHERE {parametro}");
        //    return x.ToList<>);
        //}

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
