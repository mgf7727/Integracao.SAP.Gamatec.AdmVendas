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
            vg.Ambiente = "SAP_PRD"; //Usar [ SAP_QAS para acessar o SAP de qualidade ] ou SAP_PRD para acessar o SAP de produção]
            vg.URL = (vg.Ambiente == "SAP_PRD") ? "http://localhost:5002/" : "http://localhost:5000/";

            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();                   
                    webBuilder.UseUrls(vg.URL);
                });

    }
}
