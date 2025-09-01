using Blazored.SessionStorage;
using Blazorise;
using Blazorise.Bootstrap;
using Blazorise.Icons.FontAwesome;
using DMC.Data;
using FBUtility;
using HMS_App.Services;
using Login_App.Data;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Blazor.WebMethod.Core;
using TF_Common_Logics;
using TFEntity;
using TFEntity.DMC;
using TFEntity.DMC.Hub;

namespace HMS_App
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
            services.AddServerSideBlazor(o => o.DetailedErrors = true);
            //services.AddHttpContextAccessor();



            //services.AddTransient<IFloraBankCBS_Service, FloraBankCBS_Service>();
            services.AddTransient<IHMS_Service, HMS_Service>();


			services.AddHttpContextAccessor();

			services.AddTransient<DMC_DataService>();
			services.AddTransient<DMC_Service>();
			//services.AddSingleton<AdminService>();


			//services.AddTransient<tfSessionService>();
			services.AddTransient<fxSessionService>();
			services.AddTransient<Login_App.Data.LoginService>();


			//services.AddTransient<NewForm_Service>();



			//services.AddDistributedSqlServerCache(o =>
			//{
			//    o.ConnectionString = Configuration["ConnectionStirng:SqlCacheCon"];
			//    o.SchemaName = "dbo";
			//    o.TableName = Configuration["SessionTable:TableName"];
			//});
			var tokenExipiration = Convert.ToInt32(GetConStrFromAppSettings("ConfigurationOptions:TokenExpiration")) * 60;
			services.AddSession(options =>
			{
				// Set a short timeout for easy testing.
				options.IdleTimeout = TimeSpan.FromSeconds(tokenExipiration);
				options.Cookie.HttpOnly = true;
				// Make the session cookie essential
				options.Cookie.IsEssential = true;
			});

			services.AddBlazoredSessionStorage();


			//        services
			//.AddBlazorise(options =>
			//{
			//    options.Immediate = true;
			//})
			//.AddBootstrapProviders()
			//.AddFontAwesomeIcons();

			services
				.AddBlazorise(options =>
				{
					options.ChangeTextOnKeyPress = true; // optional
														 //options.DelayTextOnKeyPress = true;
														 //options.DelayTextOnKeyPressInterval = getDelayDuration();
				})
				.AddBootstrapProviders()
				.AddFontAwesomeIcons();


			services.AddResponseCaching();
			services.AddMvc();

			services.AddSignalR(e =>
			{
				e.MaximumReceiveMessageSize = 102400000;
				//e.
			});


			services.AddScoped<FormSettings>();

			/*commented by zaman at 05-12-2023
			services.AddScoped<HubService>();
			string DatabaseType = "DatabaseType".getSettingsValue();
			if (DatabaseType == "SQL")
			{
				services.AddResponseCompression(o =>
				{
					o.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
						new[] { "application/octet-stream" });
				});
			}
			*/



			services.AddScoped<ConnectedUser>();
			services.AddSingleton<ConnectedUserList>();
			services.AddSingleton<InspectSystemMethod>();

			//services.AddScoped<XmlProcessingService>();
			services.AddHttpClient();
		}


		// This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
		public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
		{
			/*commented by zaman at 05-12-2023
			string DatabaseType = "DatabaseType".getSettingsValue();
			if (DatabaseType == "SQL")
			{
				app.UseResponseCompression();
			}
			*/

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


			//app.UseResponseCaching();

			//app.Use(async (context, next) =>
			//{
			//	context.Response.Headers.Add("Cache-Control", "no-cache, no-store, must-revalidate");
			//	context.Response.Headers.Add("Pragma", "no-cache");
			//	context.Response.Headers.Add("Expires", "10");
			//	await next();
			//});


			//app.UseHttpsRedirection();
			app.UseStaticFiles();

			//			app.UseStaticFiles(
			//	new StaticFileOptions()
			//	{
			//		OnPrepareResponse = ctx =>
			//		{
			//			ctx.Context.Response.Headers.Append("Access-Control-Allow-Origin", "*");
			//		}
			//	}
			//);



			//app.UseRazorComponentsRuntimeCompilation();

			app.UseRouting();

			app.UseSession();

			app.ApplicationServices
			   .UseBootstrapProviders()
			   .UseFontAwesomeIcons();


			app.UseEndpoints(endpoints =>
			{
				endpoints.MapBlazorHub();
				/*commented by zaman at 05-12-2023
				if (DatabaseType == "SQL")
				{
					endpoints.MapHub<FbHub>("/fbhub");
				}
				*/
				endpoints.MapFallbackToPage("/_Host");
			});

			//app.UseResponseCaching();


		}


		public string GetConStrFromAppSettings(string strcon)
        {
            var configurationBuilder = new ConfigurationBuilder();
            //var path = Path.GetFullPath(Path.Combine(@"..\..\Shared", "appsettings.json"));
            var path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
            configurationBuilder.AddJsonFile(path, false);
            var root = configurationBuilder.Build();
            string connectionString = root.GetSection(strcon).Value;
            return connectionString;
        }

    }
}
