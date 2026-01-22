namespace TelegramGroupManagementBot;

public static class JsonSetup
{
    public static void ConfigureNewtonsoftSettings(Newtonsoft.Json.JsonSerializerSettings settings)
    {
        settings.Converters.AddDateTimeTypeConverters("yyyy-MM-dd HH:mm:ss", true);
        settings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
        settings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();
        settings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Include;
        settings.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.IsoDateFormat;
        settings.DateTimeZoneHandling = Newtonsoft.Json.DateTimeZoneHandling.Local;
    }
}
