namespace TelegramGroupManagementBot;

public class TelegramBotService : BackgroundService
{
    private readonly ILogger<TelegramBotService> _logger;
    private readonly ProcessMessageService _processMessageService;
    private readonly SemaphoreSlim _restartLock = new(1, 1);
    private readonly TelegramOptions _options;
    private Bot _bot;

    public TelegramBotService(
        ILogger<TelegramBotService> logger,
        SystemCacheServices systemCacheServices,
        ProcessMessageService processMessageService)
    {
        _logger = logger;
        _options = App.GetConfig<TelegramOptions>("Telegram") ?? throw Oops.Oh("未在配置中找到 Telegram 节点");
        _processMessageService = processMessageService;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await EnsureBotInitializedAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("机器人后台服务已取消");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "机器人启动失败");
        }
    }

    public Task EnsureBotInitializedAsync(CancellationToken cancellationToken = default)
        => InitializeInternalAsync(forceRestart: false, cancellationToken);

    public Task RestartBotAsync(CancellationToken cancellationToken = default)
        => InitializeInternalAsync(forceRestart: true, cancellationToken);

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("正在停止机器人后台服务");
        StopBot();
        await base.StopAsync(cancellationToken);
    }

    public bool HasActiveBot
    {
        get
        {
            return _bot != null;
        }
    }

    public void StopBot()
    {
        if (_bot == null) return;

        try
        {
            _bot.Dispose();
            _logger.LogInformation("机器人实例已释放");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "释放机器人实例时出错");
        }
        finally
        {
            _bot = null;
        }
    }

    public async Task<bool> CanPingTelegramAsync()
    {
        var bot = _bot;

        if (bot == null)
        {
            _logger.LogWarning("机器人实例不存在，无法检测连接");
            return false;
        }

        try
        {
            var cmds = await bot.GetMyCommands();
            return cmds != null;
        }
        catch (ObjectDisposedException)
        {
            _logger.LogWarning("机器人实例已被释放，无法检测连接");
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "检测机器人连接失败");
            return false;
        }
    }

    private async Task InitializeInternalAsync(bool forceRestart, CancellationToken cancellationToken)
    {
        await _restartLock.WaitAsync(cancellationToken);
        try
        {
            if (!forceRestart && HasActiveBot)
            {
                _logger.LogDebug("检测到机器人已在线，跳过初始化");
                return;
            }

            _logger.LogInformation(forceRestart ? "正在重新初始化机器人..." : "正在初始化机器人...");
            _bot = CreateBot();
            var me = await _bot.GetMe();
            _logger.LogInformation($"机器人启动: @{me.Username}");

            await ConfigureBotAsync();
        }
        finally
        {
            _restartLock.Release();
        }
    }

    private async Task ConfigureBotAsync()
    {
        var commands = new[]
        {
            new Telegram.Bot.Types.BotCommand { Command = "start", Description = "启动机器人" },
            new Telegram.Bot.Types.BotCommand { Command = "info", Description = "关于" },
        };

        foreach (var cmd in commands)
        {
            _logger.LogInformation($"命令：{cmd.Command} 描述：{cmd.Description}");
        }

        await _bot.SetMyCommands(commands, new BotCommandScopeAllPrivateChats());
        await _bot.DropPendingUpdates();
        _logger.LogInformation("机器人丢弃未处理的更新");

        ConfigureErrorHandling();
        ConfigureMessageHandling();
    }

    private void ConfigureErrorHandling()
    {
        _bot.WantUnknownTLUpdates = true;
        _bot.OnError += (e, s) =>
        {
            _logger.LogError($"机器人错误: {e}");
            return Task.CompletedTask;
        };
    }

    private void ConfigureMessageHandling()
    {
        _bot.OnMessage += async (msg, type) => await _processMessageService.OnMessageAsync(_bot, msg, type);
        _bot.OnUpdate += async update =>
        {
            _logger.LogInformation("机器人处理更新");
            await _processMessageService.ProcessUpdateAsync(_bot, update);
        };

        _logger.LogInformation("机器人监听中...");
    }

    private Bot CreateBot()
    {
        try
        {
            StopBot();

            var basePath = AppContext.BaseDirectory;
            var dbPath = Path.Combine(basePath, "TelegramBot.sqlite");
            var connection = new Microsoft.Data.Sqlite.SqliteConnection($"Data Source={dbPath}");

            _bot = new Bot(
                _options.BotToken,
                _options.ApiId,
                _options.ApiHash,
                connection,
                SqlCommands.Sqlite);

            _logger.LogInformation("创建新机器人实例成功");
            return _bot;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建机器人实例失败");
            throw Oops.Oh(ex, "启动机器人时发生错误");
        }
    }

    public Bot GetBotInstance()
    {
        if (_bot == null)
        {
            throw Oops.Oh("机器人实例未初始化");
        }
        return _bot;
    }
}