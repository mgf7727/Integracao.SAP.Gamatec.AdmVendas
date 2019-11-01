using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace M7A7.Model
{
    public class SQLiteDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source = DATA/SQLiteDb.db");            
        }
        public SQLiteDBContext(DbContextOptions<SQLiteDBContext> options) : base(options)
        {

        }
        public virtual DbSet<LogApi> LogApi { get; set; }

    }
}
