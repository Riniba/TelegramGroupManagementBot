namespace TelegramGroupManagementBot;

public class Startup : AppStartup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddLoggingSetup();
        services.AddSqlSugarSetup();
        services.AddConsoleFormatter();
        services.AddControllers()
        .AddInjectWithUnifyResult()
        .AddNewtonsoftJson(options =>
        {
            JsonSetup.ConfigureNewtonsoftSettings(options.SerializerSettings);
        });
        services.AddSchedule(options =>
        {
            options.LogEnabled = true;
            options.AddJob(App.EffectiveTypes.ScanToBuilders());
        });
        services.AddTelegram();
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseRouting();

        app.UseInject(string.Empty);

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
        });
    }
}