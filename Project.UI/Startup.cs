using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Project.Infrastructure.Data;
using Project.UI.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Project.UI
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
            services.AddDbContext<ApplicationDbContext>(options =>
            {
            options.UseSqlServer(Configuration.GetConnectionString("PrimaryDbConnection"));
            });
            services.AddControllersWithViews();
            services.AddSwaggerGen(options => 
            {
                options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                {
                    Title="Project.UI API",
                    Version="v1",
                    Description="Swagger API services",
                    Contact=new Microsoft.OpenApi.Models.OpenApiContact
                    { 
                        Name="Vishwa",
                        Email="Vishwa.email.com",
                        Url=new Uri("https://swaggerapi.com")    
                        
                    },
                    License=new Microsoft.OpenApi.Models.OpenApiLicense 
                    { 
                        Name="License: Vishwa and Company"
                    }
                    
                });
            });
            services.RegisterService();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                   name: "product",
                   pattern: "{controller=Product}/{action=Index}/{id?}");
            });
            app.UseSwagger();
            app.UseSwaggerUI(options=> options.SwaggerEndpoint("/swagger/v1/swagger.json", "MyApp Api"));
        }
    }
}
