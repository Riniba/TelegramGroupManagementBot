namespace TelegramGroupManagementBot;

public class NewtonsoftJsonSerializerProvider : Furion.JsonSerialization.IJsonSerializerProvider, ISingleton
{
    public string Serialize(object value, object jsonSerializerOptions = null)
    {
        var settings = (jsonSerializerOptions ?? GetSerializerOptions()) as Newtonsoft.Json.JsonSerializerSettings;
        return Newtonsoft.Json.JsonConvert.SerializeObject(value, settings);
    }
    public T Deserialize<T>(string json, object jsonSerializerOptions = null)
    {
        var settings = (jsonSerializerOptions ?? GetSerializerOptions()) as Newtonsoft.Json.JsonSerializerSettings;
        return Newtonsoft.Json.JsonConvert.DeserializeObject<T>(json, settings);
    }
    public object Deserialize(string json, Type type, object jsonSerializerOptions = null)
    {
        var settings = (jsonSerializerOptions ?? GetSerializerOptions()) as Newtonsoft.Json.JsonSerializerSettings;
        return Newtonsoft.Json.JsonConvert.DeserializeObject(json, type, settings);
    }
    public object GetSerializerOptions()
    {
        var settings = new Newtonsoft.Json.JsonSerializerSettings();
        JsonSetup.ConfigureNewtonsoftSettings(settings);
        return settings;
    }
}
