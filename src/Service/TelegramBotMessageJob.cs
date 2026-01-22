[JobDetail("job_bot_message_monitor", Description = "机器人检测", GroupName = "default")]
[PeriodSeconds(30, TriggerId = "trigger_bot_message_monitor", Description = "每30秒检测一次", RunOnStart = false)]
public class TelegramBotMessageJob : IJob
{
    private readonly ILogger<TelegramBotMessageJob> _logger;
    private readonly TelegramBotService _telegramBotService;
    private readonly SystemCacheServices _systemCacheServices;
    private readonly MessageService _messageService;

    public TelegramBotMessageJob(
        ILogger<TelegramBotMessageJob> logger,
        TelegramBotService telegramBotService,
        SystemCacheServices systemCacheServices,
        MessageService messageService)
    {
        _logger = logger;
        _telegramBotService = telegramBotService;
        _systemCacheServices = systemCacheServices;
        _messageService = messageService;
    }

    public async Task ExecuteAsync(JobExecutingContext context, CancellationToken stoppingToken)
    {
        var bot = _telegramBotService.GetBotInstance();
        var tempMessages = await _systemCacheServices.GetAllTempBotSendMessageListAsync();
        var chat_tempMessages = tempMessages.GroupBy(m => m.ChatId);
        foreach (var chatGroup in chat_tempMessages)
        {
            try
            {
                var chatId = chatGroup.Key;
                var delemessage = chatGroup.ToList();
                foreach (var item in delemessage)
                {
                    item.IsDeleted = true;
                }
                var delemessageIds = chatGroup.Select(m => m.MessageId).ToArray();
                await _messageService.ActionDeleteAllMessageSAsync(bot, chatId, delemessageIds);
                await _systemCacheServices.UpdateBotSendMessageAsync(delemessage);
            }
            catch (Exception e)
            {
                throw Oops.Oh($"删除临时消息失败:{e.Message}");
            }
        }
    }
}