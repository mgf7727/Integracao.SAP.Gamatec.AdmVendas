using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace SAP.Model
{
    public class IntegrationDBContext : DbContext
    {
        //private readonly IConfiguration _configuration;
        //public IntegrationDBContext(IConfiguration configuration)
        //{
        //    _configuration = configuration;
        //}

        public IntegrationDBContext(DbContextOptions<IntegrationDBContext> options) : base(options)
        {

        }
        public virtual DbSet<LogApi> LogApi { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlite("Data Source=blog.db");
        //    //    if (!optionsBuilder.IsConfigured)
        //    //    {
        //    //        optionsBuilder.UseSqlite("Data Source=blog.db");
        //    // optionsBuilder.UseSqlServer(_configuration["DefaultConnection"]);
        //    //    }
        //}
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //}



    }
}
