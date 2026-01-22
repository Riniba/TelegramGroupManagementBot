namespace TelegramGroupManagementBot;

public class GroupManagementService
{
    private readonly ILogger<GroupManagementService> _logger;
    private readonly MessageService _messageService;

    public GroupManagementService(ILogger<GroupManagementService> logger, MessageService messageService)
    {
        _logger = logger;
        _messageService = messageService;
    }

    //待完善入群检测功能
}