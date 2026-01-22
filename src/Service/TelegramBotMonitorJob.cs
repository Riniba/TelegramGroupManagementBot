[JobDetail("job_bot_monitor", Description = "机器人检测", GroupName = "default")]
[PeriodMinutes(5, TriggerId = "trigger_bot_monitor", Description = "每5分钟检测一次", RunOnStart = false)]
public class TelegramBotMonitorJob : IJob
{
    private readonly ILogger<TelegramBotMonitorJob> _logger;
    private readonly TelegramBotService _telegramBotService;

    public TelegramBotMonitorJob(
        ILogger<TelegramBotMonitorJob> logger,
        TelegramBotService telegramBotService)
    {
        _logger = logger;
        _telegramBotService = telegramBotService;
    }

    public async Task ExecuteAsync(JobExecutingContext context, CancellationToken stoppingToken)
    {
        _logger.LogInformation("检测机器人状态");
        var isAlive = await _telegramBotService.CanPingTelegramAsync();

        if (!isAlive)
        {
            _logger.LogInformation("机器人不响应，尝试重新初始化...");
            try
            {
                await _telegramBotService.RestartBotAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "重新初始化机器人实例失败");
            }
        }
        else
        {
            _logger.LogInformation("机器人正常运行中");
        }
    }
}