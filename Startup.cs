using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using store_net.Business;
using store_net.Data;

namespace store_net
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
            services.AddControllers();
            services.AddScoped<ITiendaDao, TiendaDao>();
            services.AddScoped<ITiendaService, TiendaService>();
            services.AddScoped<IArticuloDao, ArticuloDao>();
            services.AddScoped<IArticuloService, ArticuloService>();
            services.AddScoped<IClienteDao, ClienteDao>();
            services.AddScoped<IClienteService, ClienteService>();
            services.AddScoped<ICarritoService, CarritoService>();
            services.AddScoped<ICarritoDao, CarritoDao>();
            services.AddScoped<IUsuarioDao, UsuarioDao>();
            services.AddScoped<IUsuarioService, UsuarioService>();

            services.AddCors(options =>
            {
                options.AddPolicy(name: "policyfront", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                    .AllowCredentials()
                    .AllowAnyHeader()
                    .AllowAnyMethod();
                });
            });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseCors("policyfront");

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
