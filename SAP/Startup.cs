using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using SAP.Model;
using SAP.SAPERPConnect;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;
using Microsoft.Extensions.Logging;

namespace SAP
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddLogging(builder =>
            {
                builder.SetMinimumLevel(LogLevel.Trace);
                builder.AddFilter("Microsoft", LogLevel.Warning);
                builder.AddFilter("System", LogLevel.Error);
                builder.AddFilter("Engine", LogLevel.Warning);
            });

            #region SWAGGER
            // Register the Swagger generator, defining 1 or more Swagger documents
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = $"APIs integração ambiente { vg.Ambiente.Replace("_", " ").Replace("SAP","") } - SAP S/4 HANA",
                    Version = "v1",
                    Description = "![Eternit](https://raw.githubusercontent.com/M7A7-TECNOLOGIA/IMAGENS/main/LogoEternitPequeno.jpg)   APIs responsaveis pela leitura de tabelas e chamadas RFC no **SAP**, estas APIs serão consumidas pelo produto **GAMATEC**",
                    Contact = new OpenApiContact
                    {
                        Name = @"Marcelo Fonseca",
                        Email = @"marcelo.fonseca@eternit.com.br",
                        Url = new Uri("https://www.eternit.com.br")
                    }
                });
                // Gera documentação via comentario XML no topo do método
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "Cabeçalho de autorização JWT usando o esquema Bearer. \r\n\r\n Entre 'Bearer' [space] e, em seguida, seu token na entrada de texto abaixo.\r\n\r\nExemplo: \"Bearer 12345abcdef\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement()
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            },
                            Scheme = "oauth2",
                            Name = "Bearer",
                            In = ParameterLocation.Header,

                        },
                        new List<string>()
                    }
                });

            });
            #endregion

            #region SQLite
            services.AddDbContext<IntegrationDBContext>(options => options.UseSqlite("Data Source=DbIntegracaoSAP.db"));
            #endregion

            #region "JWT"
            //especifica o esquema usado para autenticacao do tipo Bearer
            // e 
            //define configurações como chave, algoritmo, validade, data expiração...
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = "integracao.net",
                        //ValidAudience = "https://localhost",
                        ValidAudiences = new List<string>
                                                {
                                                    "https://localhost",
                                                    "https://10.202.48.67",
                                                    "https://10.202.48.6",
                                                    "https://10.198.38.191"
                                                },
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Configuration["SecurityKey"]))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Console.WriteLine("Token Invalido..." + context.Exception.Message);
                            return Task.CompletedTask;
                        },

                        OnTokenValidated = context =>
                        {
                            Console.WriteLine("Token Valido..." + context.SecurityToken);
                            return Task.CompletedTask;
                        }

                    };
                });
            #endregion

            services.AddControllers();

        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {


            //if (env.IsDevelopment())
            //{
            //    app.UseDeveloperExceptionPage();

            //    vg.IP = Configuration["dev:SAP:IP"];
            //    vg.SN = Int16.Parse(Configuration["dev:SAP:SN"]);
            //    vg.User = Configuration["dev:SAP:User"];
            //    vg.Password = Configuration["dev:SAP:Password"];
            //    vg.Language = Configuration["dev:SAP:Language"];
            //    vg.Client = Configuration["dev:SAP:Client"];
            //    vg.KeyERP = "CPDW286P75";
            //    vg.KeyAPI = Configuration["SAP:KeyAPI"];

            //}
            //else
            //{
            //    //app.UseExceptionHandler("/Home/Error");

            vg.IP = Configuration[$"{vg.Ambiente}:IP"];
            vg.SN = Int16.Parse(Configuration[$"{vg.Ambiente}:SN"]);
            vg.User = Configuration[$"{vg.Ambiente}:User"];
            vg.Password = Configuration[$"{vg.Ambiente}:Password"];
            vg.Language = Configuration[$"{vg.Ambiente}:Language"];
            vg.Client = Configuration[$"{vg.Ambiente}:Client"];
            vg.KeyERP = "CPDW286P75";
            vg.KeyAPI = Configuration[$"{vg.Ambiente}:KeyAPI"];
            //}

        //    app.UseHttpsRedirection();

            app.UseRouting();

            #region JWT
            app.UseAuthentication();

            app.UseAuthorization();
            #endregion

            #region SWAGGER  MIDDLEWARE
            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();
            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.),
            // specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", Configuration[$"{vg.Ambiente}:Titulo"] + " - " + Configuration["Versao"]);
                // c.RoutePrefix = string.Empty;
            });
            #endregion

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
