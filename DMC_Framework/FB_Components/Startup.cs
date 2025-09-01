using Blazorise.Bootstrap;
using Blazorise;
using Login_App.Data;
using TF_Common_Logics;
using Blazorise.Icons.FontAwesome;

namespace FB_Components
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
            //services.AddSingleton<WeatherForecastService>();
            services.AddSingleton<DMC_Service>();
            //services.AddSingleton<fxSessionService>();
            services.AddTransient<fxSessionService>();
            services.AddTransient<LoginService>();

            services
                .AddBlazorise(options =>
                {
                    options.ChangeTextOnKeyPress = true; // optional
                    //options.DelayTextOnKeyPress = true;
                    //options.DelayTextOnKeyPressInterval = getDelayDuration();
                })
                .AddBootstrapProviders()
                .AddFontAwesomeIcons();

            services.AddSignalR(e => {
                e.MaximumReceiveMessageSize = 102400000;
            });



            services.AddHttpContextAccessor();



        }


        //private int? getDelayDuration()
        //{
        //    int rv = 0;

        //    DMC_DataService dmcS = new DMC_DataService();
        //    rv = dmcS.getDelayDuration();

        //    return rv;
        //}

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

            app.ApplicationServices
                .UseBootstrapProviders()
                .UseFontAwesomeIcons();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
