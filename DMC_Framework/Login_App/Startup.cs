using Login_App.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Blazored.SessionStorage;
using TFEntity;

namespace Login_App
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddRazorPages();
            services.AddServerSideBlazor();
            services.AddSingleton<WeatherForecastService>();


            services.AddSingleton<LoginService>();


            services.AddTransient<fxSessionService>();

            #region for Session
            services.AddScoped<MySession>();
            services.AddHttpContextAccessor();




            //services.AddTransient<IHttpContextAccessor, HttpContextAccessor>();
            //services.AddHttpContextAccessor();

            //Redis Sql Server Cache. For Oracle Database we will use this 
            //http://www.binaryintellect.net/articles/c4f46271-c889-44ef-9b78-c062dc3ed3de.aspx
            services.AddDistributedSqlServerCache(o =>
            {
                string conString = getSessionConString();
                o.ConnectionString = conString;//Configuration["ConnectionStirng:SqlCacheCon"];
                o.SchemaName = "dbo";
                o.TableName = Configuration["SessionTable:TableName"];
                o.DefaultSlidingExpiration = TimeSpan.FromSeconds(300);
            });

            //Redis Distributed Redis Cache. For Oracle Database we will use this
            //https://medium.com/net-core/in-memory-distributed-redis-caching-in-asp-net-core-62fb33925818
            //services.AddStackExchangeRedisCache(option =>
            //{
            //    option.Configuration = Configuration["ConnectionStirng:RedisCacheCon"];
            //    //option.InstanceName = "master";//no need
            //});

            services.AddSession(options =>
            {
                options.Cookie.Name = ".FX.Session";
                // Set a short timeout for easy testing.
                options.IdleTimeout = TimeSpan.FromSeconds(300);
                options.Cookie.HttpOnly = true;
                // Make the session cookie essential
                options.Cookie.IsEssential = true;
            });
            services.AddBlazoredSessionStorage();

            #endregion


        }

        private string getSessionConString()
        {
            string rv = "";

            LoginService ads = new LoginService();
            rv = ads.getConString();

            //DMC_DataService dmc = new DMC_DataService();
            //rv = dmc.getConString();




            return rv;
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
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
