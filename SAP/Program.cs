using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SAP.SAPERPConnect;
using System;
using System.IO;
using System.Linq;

namespace SAP
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            //Faz referencia ao arquivo JSON appsettings.json com as configurações
            var config1 = new ConfigurationBuilder()
                    .SetBasePath(Directory.GetCurrentDirectory())
                    .AddJsonFile("appsettings.json", optional: false)   
                    .Build();

            //Guarda o ambiente e o endpoint
            vg.Ambiente = config1["Ambiente"].ToString();
            vg.URL = config1[$"{vg.Ambiente}:URL"].ToString();

            return Host.CreateDefaultBuilder(args)
                 .ConfigureWebHostDefaults(webBuilder =>
                 {
                     webBuilder.UseConfiguration(config1);
                     webBuilder.UseStartup<Startup>();
                     webBuilder.UseUrls(vg.URL);
                 });
        }
    }
}
