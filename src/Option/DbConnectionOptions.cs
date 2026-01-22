namespace TelegramGroupManagementBot;

public class DbConnectionOptions : IConfigurableOptions
{
    public string ConnectionString { get; set; }
    public string DbType { get; set; }
}