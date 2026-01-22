using Dm.util;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Telegram.Bot.Types;
using static System.Net.Mime.MediaTypeNames;

namespace TelegramGroupManagementBot;

public class ProcessMessageService
{
    private readonly ILogger<ProcessMessageService> _logger;
    private readonly IJsonSerializerProvider _jsonSerializer;
    private readonly SystemCacheServices _systemCacheServices;
    private readonly MessageService _messageService;
    private readonly ISqlSugarClient _db;

    public ProcessMessageService(ILogger<ProcessMessageService> logger, IJsonSerializerProvider jsonSerializer, SystemCacheServices systemCacheServices, MessageService messageService, ISqlSugarClient db)
    {
        _logger = logger;
        _jsonSerializer = jsonSerializer;
        _systemCacheServices = systemCacheServices;
        _messageService = messageService;
        _db = db;
    }

    public async Task OnMessageAsync(Bot bot, WTelegram.Types.Message message, UpdateType type)
    {
        var telegramMessages = new TelegramMessages
        {
            ChatId = 0,
            ChatTitle = string.Empty,
            ChatMainUserName = string.Empty,
            ChatUserNames = string.Empty,
            SenderId = 0,
            SenderTitle = string.Empty,
            SenderMainUserName = string.Empty,
            SenderUserNames = string.Empty,
            MessageId = message.MessageId,
            MessageText = message.Text ?? message.Caption ?? string.Empty,
            MessageJson = SafeSerialize(message),
            UpdateJson = string.Empty,
            MessageTime = message.Date.Kind == DateTimeKind.Utc
            ? message.Date.ToLocalTime()
            : message.Date,
            MessageType = message.Type.ToString(),
            ReceiveTime = DateTime.Now,
            UpdateType = type.ToString()
        };
        var chat = bot.Chat(message.Chat.Id);
        FillChatInfo(telegramMessages, chat);
        switch (type)
        {
            case UpdateType.Message:
            case UpdateType.EditedMessage:
                await ProcessMessageUpdateAsycn(telegramMessages, bot, message);
                break;

            case UpdateType.ChannelPost:
            case UpdateType.EditedChannelPost:
                ProcessChannelPostUpdate(telegramMessages, bot, message);
                break;

            case UpdateType.BusinessMessage:
            case UpdateType.EditedBusinessMessage:
                ProcessBusinessMessageUpdate(telegramMessages, bot, message);
                break;
        }
        if (telegramMessages.ChatId != 0)
        {
            var entity = await _db.Insertable(telegramMessages).ExecuteReturnEntityAsync();
        }
    }

    private async Task ProcessMessageUpdateAsycn(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)

    {
        telegramMessages.ChatId = message.Chat.Id;
        FillChatInfo(telegramMessages, bot.Chat(message.Chat.Id));
        if (message.Chat.Type == ChatType.Group || message.Chat.Type == ChatType.Supergroup)
        {
            await HandleGroupAsync(telegramMessages, bot, message);
        }
        else if (message.Chat.Type == ChatType.Private)
        {
            await HandlePrivateAsync(telegramMessages, bot, message);
        }
    }

    private void ProcessChannelPostUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)

    {
        try
        {
            telegramMessages.SenderId = message.Chat.Id;
            telegramMessages.ChatId = message.Chat.Id;
            FillSenderInfo(telegramMessages, bot.Chat(message.Chat.Id));
            FillChatInfo(telegramMessages, bot.Chat(message.Chat.Id));
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessChannelPostUpdate\t{e.Message}");
        }
    }

    private void ProcessBusinessMessageUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)

    {
        telegramMessages.SenderId = message.Chat.Id;
        telegramMessages.ChatId = message.Chat.Id;
        FillSenderInfo(telegramMessages, bot.Chat(message.Chat.Id));
        FillChatInfo(telegramMessages, bot.Chat(message.Chat.Id));
    }

    public async Task ProcessUpdateAsync(Bot bot, WTelegram.Types.Update update)
    {
        var telegramMessages = new TelegramMessages
        {
            ChatId = 0,
            ChatTitle = string.Empty,
            ChatMainUserName = string.Empty,
            ChatUserNames = string.Empty,
            SenderId = 0,
            SenderTitle = string.Empty,
            SenderMainUserName = string.Empty,
            SenderUserNames = string.Empty,
            MessageId = 0,
            MessageText = string.Empty,
            MessageJson = string.Empty,
            UpdateJson = SafeSerialize(update),
            MessageTime = TryGetDateFromObject(update.TLUpdate),
            MessageType = "Update",
            ReceiveTime = DateTime.Now,
            UpdateType = update.Type.ToString()
        };
        switch (update.Type)
        {
            case UpdateType.Unknown:
                ProcessUnknownUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.Message:
                ProcessMessageUpdate(telegramMessages, bot, update.Message);
                break;

            case UpdateType.EditedMessage:
                ProcessMessageUpdate(telegramMessages, bot, update.EditedMessage);
                break;

            case UpdateType.ChannelPost:
                ProcessMessageUpdate(telegramMessages, bot, update.ChannelPost);
                break;

            case UpdateType.EditedChannelPost:
                ProcessMessageUpdate(telegramMessages, bot, update.EditedChannelPost);
                break;

            case UpdateType.BusinessMessage:
                ProcessMessageUpdate(telegramMessages, bot, update.BusinessMessage);
                break;

            case UpdateType.EditedBusinessMessage:
                ProcessMessageUpdate(telegramMessages, bot, update.EditedBusinessMessage);
                break;

            case UpdateType.InlineQuery:
                ProcessInlineQueryUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.ChosenInlineResult:
                ProcessChosenInlineResultUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.CallbackQuery:
                ProcessCallbackQueryUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.ShippingQuery:
                ProcessShippingQueryUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.PreCheckoutQuery:
                ProcessPreCheckoutQueryUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.Poll:
                ProcessPollUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.PollAnswer:
                ProcessPollAnswerUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.MyChatMember:
                ProcessChatMemberUpdate(telegramMessages, bot, update.MyChatMember);
                break;

            case UpdateType.ChatMember:
                ProcessChatMemberUpdate(telegramMessages, bot, update.ChatMember);
                break;

            case UpdateType.ChatJoinRequest:
                ProcessChatJoinRequestUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.MessageReaction:
                ProcessMessageReactionUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.MessageReactionCount:
                ProcessMessageReactionCountUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.ChatBoost:
                ProcessChatBoostUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.RemovedChatBoost:
                ProcessRemovedChatBoostUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.BusinessConnection:
                ProcessBusinessConnectionUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.DeletedBusinessMessages:
                ProcessDeletedBusinessMessagesUpdate(telegramMessages, bot, update);
                break;

            case UpdateType.PurchasedPaidMedia:
                ProcessPurchasedPaidMediaUpdate(telegramMessages, bot, update);
                break;

            default:
                break;
        }
        if (telegramMessages.ChatId != 0)
        {
            var entity = await _db.Insertable(telegramMessages).ExecuteReturnEntityAsync();
        }
    }

    private void ProcessUnknownUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            switch (update.TLUpdate)
            {
                case TL.UpdateDeleteChannelMessages udcm:
                    telegramMessages.ChatId = udcm.channel_id;
                    FillChatInfo(telegramMessages, bot.Chat(udcm.channel_id));
                    telegramMessages.MessageText = $"{udcm.messages.Length} 条消息被删除";
                    break;

                case TL.UpdateDeleteMessages udm:
                    telegramMessages.ChatId = -1;
                    _logger.LogInformation($"{udm.messages.Length} 条消息被删除，来源：用户或小型私聊群组");
                    break;

                case TL.UpdateReadChannelOutbox urco:
                    telegramMessages.ChatId = urco.channel_id;
                    FillChatInfo(telegramMessages, bot.Chat(urco.channel_id));
                    telegramMessages.MessageText = $"已读消息至 ID: {urco.max_id}";
                    break;
            }
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessUnknownUpdate\t{e.Message}");
        }
    }

    private void ProcessInlineQueryUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)

    {
        try
        {
            var inlineQuery = update.InlineQuery;
            telegramMessages.MessageJson = SafeSerialize(inlineQuery);
            telegramMessages.SenderId = inlineQuery.From.Id;
            telegramMessages.SenderTitle = inlineQuery.From.FirstName + inlineQuery.From.LastName;
            telegramMessages.SenderMainUserName = inlineQuery.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", inlineQuery.From.TLUser().ActiveUsernames);
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessInlineQueryUpdate\t{e.Message}");
        }
    }

    private void ProcessChosenInlineResultUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var chosenInlineResult = update.ChosenInlineResult;
            telegramMessages.MessageJson = SafeSerialize(chosenInlineResult);
            telegramMessages.SenderId = chosenInlineResult.From.Id;
            telegramMessages.SenderTitle = chosenInlineResult.From.FirstName + chosenInlineResult.From.LastName;
            telegramMessages.SenderMainUserName = chosenInlineResult.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", chosenInlineResult.From.TLUser().ActiveUsernames);
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessChosenInlineResultUpdate\t{e.Message}");
        }
    }

    private void ProcessCallbackQueryUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var callbackQuery = update.CallbackQuery;
            telegramMessages.MessageJson = SafeSerialize(callbackQuery);
            telegramMessages.SenderId = callbackQuery.From.Id;
            telegramMessages.SenderTitle = callbackQuery.From.FirstName + callbackQuery.From.LastName;
            telegramMessages.SenderMainUserName = callbackQuery.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", callbackQuery.From.TLUser().ActiveUsernames);
            telegramMessages.ChatId = callbackQuery.Message.Chat.Id;
            var chat = bot.Chat(callbackQuery.Message.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessCallbackQueryUpdate\t{e.Message}");
        }
    }

    private void ProcessMessageUpdate(TelegramMessages telegramMessages, Bot bot, Telegram.Bot.Types.Message message)
    {
        try
        {
            telegramMessages.MessageJson = SafeSerialize(message);
            telegramMessages.SenderId = message.From.Id;
            telegramMessages.SenderTitle = message.From.FirstName + message.From.LastName;
            telegramMessages.SenderMainUserName = message.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", message.From.TLUser().ActiveUsernames);
            telegramMessages.ChatId = message.Chat.Id;
            telegramMessages.MessageTime = message.Date.Kind == DateTimeKind.Utc
                ? message.Date.ToLocalTime()
                : message.Date;
            var chat = bot.Chat(message.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessMessageUpdate\t{e.Message}");
        }
    }

    private void ProcessShippingQueryUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var shippingQuery = update.ShippingQuery;
            telegramMessages.MessageJson = SafeSerialize(shippingQuery);
            telegramMessages.SenderId = shippingQuery.From.Id;
            telegramMessages.SenderTitle = shippingQuery.From.FirstName + shippingQuery.From.LastName;
            telegramMessages.SenderMainUserName = shippingQuery.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", shippingQuery.From.TLUser().ActiveUsernames);
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessShippingQueryUpdate\t{e.Message}");
        }
    }

    private void ProcessPreCheckoutQueryUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var preCheckoutQuery = update.PreCheckoutQuery;
            telegramMessages.MessageJson = SafeSerialize(preCheckoutQuery);
            telegramMessages.SenderId = preCheckoutQuery.From.Id;
            telegramMessages.SenderTitle = preCheckoutQuery.From.FirstName + preCheckoutQuery.From.LastName;
            telegramMessages.SenderMainUserName = preCheckoutQuery.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", preCheckoutQuery.From.TLUser().ActiveUsernames);
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessPreCheckoutQueryUpdate\t{e.Message}");
        }
    }

    private void ProcessPollUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var poll = update.Poll;
            telegramMessages.MessageJson = SafeSerialize(poll);
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessPollUpdate\t{e.Message}");
        }
    }

    private void ProcessPollAnswerUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var pollAnswer = update.PollAnswer;
            telegramMessages.MessageJson = SafeSerialize(pollAnswer);
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessPollAnswerUpdate\t{e.Message}");
        }
    }

    private void ProcessChatMemberUpdate(TelegramMessages telegramMessages, Bot bot, ChatMemberUpdated chatMember)
    {
        try
        {
            telegramMessages.MessageJson = SafeSerialize(chatMember);
            telegramMessages.SenderId = chatMember.From.Id;
            telegramMessages.SenderTitle = chatMember.From.FirstName + chatMember.From.LastName;
            telegramMessages.SenderMainUserName = chatMember.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", chatMember.From.TLUser().ActiveUsernames);
            telegramMessages.MessageTime = chatMember.Date.Kind == DateTimeKind.Utc
                 ? chatMember.Date.ToLocalTime()
                 : chatMember.Date;
            telegramMessages.ChatId = chatMember.Chat.Id;
            var chat = bot.Chat(chatMember.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessChatMemberUpdate\t{e.Message}");
        }
    }

    private void ProcessChatJoinRequestUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var chatJoinRequest = update.ChatJoinRequest;
            telegramMessages.MessageJson = SafeSerialize(chatJoinRequest);
            telegramMessages.SenderId = chatJoinRequest.From.Id;
            telegramMessages.SenderTitle = chatJoinRequest.From.FirstName + chatJoinRequest.From.LastName;
            telegramMessages.SenderMainUserName = chatJoinRequest.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", chatJoinRequest.From.TLUser().ActiveUsernames);
            telegramMessages.MessageTime = chatJoinRequest.Date.Kind == DateTimeKind.Utc
                 ? chatJoinRequest.Date.ToLocalTime()
                 : chatJoinRequest.Date;
            telegramMessages.ChatId = chatJoinRequest.Chat.Id;
            var chat = bot.Chat(chatJoinRequest.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessChatJoinRequestUpdate\t{e.Message}");
        }
    }

    private void ProcessMessageReactionUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var messageReaction = update.MessageReaction;
            telegramMessages.MessageJson = SafeSerialize(messageReaction);
            telegramMessages.SenderId = messageReaction.User.Id;
            telegramMessages.SenderTitle = messageReaction.User.FirstName + messageReaction.User.LastName;
            telegramMessages.SenderMainUserName = messageReaction.User.Username;
            telegramMessages.SenderUserNames = string.Join(",", messageReaction.User.TLUser().ActiveUsernames);
            telegramMessages.MessageTime = messageReaction.Date.Kind == DateTimeKind.Utc
                 ? messageReaction.Date.ToLocalTime()
                 : messageReaction.Date;
            telegramMessages.ChatId = messageReaction.Chat.Id;
            var chat = bot.Chat(messageReaction.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessMessageReactionUpdate\t{e.Message}");
        }
    }

    private void ProcessMessageReactionCountUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var messageReactionCount = update.MessageReactionCount;
            telegramMessages.MessageJson = SafeSerialize(messageReactionCount);
            telegramMessages.MessageId = messageReactionCount.MessageId;
            telegramMessages.MessageTime = messageReactionCount.Date.Kind == DateTimeKind.Utc
                 ? messageReactionCount.Date.ToLocalTime()
                 : messageReactionCount.Date;
            telegramMessages.ChatId = messageReactionCount.Chat.Id;
            var chat = bot.Chat(messageReactionCount.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessMessageReactionCountUpdate\t{e.Message}");
        }
    }

    private void ProcessChatBoostUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var chatBoost = update.ChatBoost;
            telegramMessages.MessageJson = SafeSerialize(chatBoost);
            telegramMessages.ChatId = chatBoost.Chat.Id;
            var chat = bot.Chat(chatBoost.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessChatBoostUpdate\t{e.Message}");
        }
    }

    private void ProcessRemovedChatBoostUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var removedChatBoost = update.RemovedChatBoost;
            telegramMessages.MessageJson = SafeSerialize(removedChatBoost);
            telegramMessages.ChatId = removedChatBoost.Chat.Id;
            var chat = bot.Chat(removedChatBoost.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessRemovedChatBoostUpdate\t{e.Message}");
        }
    }

    private void ProcessBusinessConnectionUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var businessConnection = update.BusinessConnection;
            telegramMessages.MessageJson = SafeSerialize(businessConnection);
            telegramMessages.SenderId = businessConnection.User.Id;
            telegramMessages.SenderTitle = businessConnection.User.FirstName + businessConnection.User.LastName;
            telegramMessages.SenderMainUserName = businessConnection.User.Username;
            telegramMessages.SenderUserNames = string.Join(",", businessConnection.User.TLUser().ActiveUsernames);
            telegramMessages.MessageTime = businessConnection.Date.Kind == DateTimeKind.Utc
                 ? businessConnection.Date.ToLocalTime()
                 : businessConnection.Date;
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessBusinessConnectionUpdate\t{e.Message}");
        }
    }

    private void ProcessDeletedBusinessMessagesUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var deletedBusinessMessages = update.DeletedBusinessMessages;
            telegramMessages.MessageJson = SafeSerialize(deletedBusinessMessages);
            var chat = bot.Chat(deletedBusinessMessages.Chat.Id);
            FillChatInfo(telegramMessages, chat);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessDeletedBusinessMessagesUpdate\t{e.Message}");
        }
    }

    private void ProcessPurchasedPaidMediaUpdate(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Update update)
    {
        try
        {
            var purchasedPaidMedia = update.PurchasedPaidMedia;
            telegramMessages.MessageJson = SafeSerialize(purchasedPaidMedia);
            telegramMessages.SenderId = purchasedPaidMedia.From.Id;
            telegramMessages.SenderTitle = purchasedPaidMedia.From.FirstName + purchasedPaidMedia.From.LastName;
            telegramMessages.SenderMainUserName = purchasedPaidMedia.From.Username;
            telegramMessages.SenderUserNames = string.Join(",", purchasedPaidMedia.From.TLUser().ActiveUsernames);
            telegramMessages.ChatId = -1;
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ProcessPurchasedPaidMediaUpdate\t{e.Message}");
        }
    }

    private string SafeSerialize(object obj)
    {
        if (obj == null)
        {
            return string.Empty;
        }

        try
        {
            return _jsonSerializer.Serialize(obj);
        }
        catch (Exception ex)
        {
            throw Oops.Oh(ex, $"序列化对象失败，对象类型：{obj.GetType().FullName}");
        }
    }

    private DateTime TryGetDateFromObject(TL.Update tlUpdate)
    {
        if (tlUpdate != null)
        {
            var type = tlUpdate.GetType();

            var dateField = type.GetField("date", BindingFlags.Public | BindingFlags.Instance);
            if (dateField != null)
            {
                var value = dateField.GetValue(tlUpdate);

                if (value is DateTime dt)
                {
                    return dt.Kind == DateTimeKind.Utc ? dt.ToLocalTime() : dt;
                }

                if (value is int unixTimestamp)
                {
                    return DateTimeOffset.FromUnixTimeSeconds(unixTimestamp).LocalDateTime;
                }
            }
        }
        return DateTime.MinValue;
    }

    private async Task HandlePrivateAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)
    {
        telegramMessages.SenderId = message.From.Id;
        FillSenderInfo(telegramMessages, bot.Chat(message.From.Id));
        if (telegramMessages.MessageText == null) return;
        var text = telegramMessages.MessageText.ToLower();

        if (text.StartsWith("/start"))
        {
            await SendInfoCommandAsync(bot, message);
        }
        else if (text.StartsWith("/info"))
        {
            await SendInfoCommandAsync(bot, message);
        }
    }

    private async Task HandleGroupAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)
    {
        var isBotAdmin = await IsBotAdministratorAsync(bot, message.Chat.Id);
        if (isBotAdmin)
        {
            var managerConfig = await _systemCacheServices.GetManagerConfigByChatIdAsync(telegramMessages.ChatId);
            if (managerConfig != null && managerConfig.IsManager)
            {
                await HandleSystemMessageAsync(telegramMessages, bot, message);
                await HandleFileMessageAsync(telegramMessages, bot, message, managerConfig);
                await CheckBlackFilesAsync(telegramMessages, bot, message);
                await CheckBlackKeyWordAsync(bot, message, telegramMessages.MessageText);
                await CheckBlackUserAsync(bot, message);
                await CheckExternalReplyAsync(telegramMessages, bot, message, managerConfig);
            }
        }

        await CheckTextAsycn(telegramMessages, bot, message);
    }

    private void FillChatInfo(TelegramMessages telegramMessages, WTelegram.Types.Chat chat)
    {
        if (chat == null) return;

        switch (chat.Type)
        {
            case ChatType.Channel:
            case ChatType.Supergroup:
                if (chat.TLInfo is TL.Channel channel)
                {
                    telegramMessages.ChatTitle = channel.Title ?? string.Empty;
                    telegramMessages.ChatMainUserName = channel.MainUsername ?? string.Empty;
                    telegramMessages.ChatUserNames = channel.ActiveUsernames != null
                        ? string.Join(',', channel.ActiveUsernames)
                        : string.Empty;
                }
                break;

            case ChatType.Group:
                if (chat.TLInfo is TL.Chat group)
                {
                    telegramMessages.ChatTitle = group.Title ?? string.Empty;
                    telegramMessages.ChatMainUserName = group.MainUsername ?? string.Empty;
                }
                break;

            case ChatType.Private:
                if (chat.TLInfo is TL.User user)
                {
                    telegramMessages.ChatTitle = $"{user.first_name} {user.last_name}".Trim();
                    telegramMessages.ChatMainUserName = user.MainUsername ?? string.Empty;
                    telegramMessages.ChatUserNames = user.ActiveUsernames != null
                        ? string.Join(',', user.ActiveUsernames)
                        : string.Empty;
                }
                break;
        }
    }

    private void FillSenderInfo(TelegramMessages telegramMessages, WTelegram.Types.Chat chat)
    {
        if (chat == null) return;

        switch (chat.Type)
        {
            case ChatType.Channel:
            case ChatType.Supergroup:
                if (chat.TLInfo is TL.Channel channel)
                {
                    telegramMessages.SenderTitle = channel.Title ?? string.Empty;
                    telegramMessages.SenderMainUserName = channel.MainUsername ?? string.Empty;
                    telegramMessages.SenderUserNames = channel.ActiveUsernames != null
                        ? string.Join(',', channel.ActiveUsernames)
                        : string.Empty;
                }
                break;

            case ChatType.Group:
                if (chat.TLInfo is TL.Chat group)
                {
                    telegramMessages.SenderTitle = group.Title ?? string.Empty;
                    telegramMessages.SenderMainUserName = group.MainUsername ?? string.Empty;
                }
                break;

            case ChatType.Private:
                if (chat.TLInfo is TL.User user)
                {
                    telegramMessages.SenderTitle = $"{user.first_name} {user.last_name}".Trim();
                    telegramMessages.SenderMainUserName = user.MainUsername ?? string.Empty;
                    telegramMessages.SenderUserNames = user.ActiveUsernames != null
                        ? string.Join(',', user.ActiveUsernames)
                        : string.Empty;
                }
                break;
        }
    }

    private async Task CheckBlackFilesAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)
    {
        var isWhiteUser = await IsWhiteUser(telegramMessages.ChatId, message.From);
        if (isWhiteUser) return;

        var fileUniqueIds = message.Type switch
        {
            MessageType.Photo => message.Photo?
                .Select(p => !string.IsNullOrWhiteSpace(p.FileUniqueId) ? p.FileUniqueId : p.FileId)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .ToList(),
            MessageType.Video => new List<string> { !string.IsNullOrWhiteSpace(message.Video?.FileUniqueId) ? message.Video.FileUniqueId : message.Video?.FileId },
            MessageType.Audio => new List<string> { !string.IsNullOrWhiteSpace(message.Audio?.FileUniqueId) ? message.Audio.FileUniqueId : message.Audio?.FileId },
            MessageType.Voice => new List<string> { !string.IsNullOrWhiteSpace(message.Voice?.FileUniqueId) ? message.Voice.FileUniqueId : message.Voice?.FileId },
            MessageType.Document => new List<string> { !string.IsNullOrWhiteSpace(message.Document?.FileUniqueId) ? message.Document.FileUniqueId : message.Document?.FileId },
            MessageType.Animation => new List<string> { !string.IsNullOrWhiteSpace(message.Animation?.FileUniqueId) ? message.Animation.FileUniqueId : message.Animation?.FileId },
            MessageType.Sticker => new List<string> { !string.IsNullOrWhiteSpace(message.Sticker?.FileUniqueId) ? message.Sticker.FileUniqueId : message.Sticker?.FileId },
            MessageType.VideoNote => new List<string> { !string.IsNullOrWhiteSpace(message.VideoNote?.FileUniqueId) ? message.VideoNote.FileUniqueId : message.VideoNote?.FileId },
            _ => new List<string>()
        };

        fileUniqueIds = fileUniqueIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToList();

        var blackFiles = await _systemCacheServices.GetBlackFileListAsync(telegramMessages.ChatId);
        if (fileUniqueIds == null || fileUniqueIds.Count == 0) return;
        if (blackFiles == null || blackFiles.Count == 0) return;

        var fileUniqueIdSet = new HashSet<string>(fileUniqueIds.Where(id => !string.IsNullOrWhiteSpace(id)));
        var blackFile = blackFiles.FirstOrDefault(bf => fileUniqueIdSet.Contains(bf.FileUniqueId));
        if (blackFile == null) return;
        await HandleActionAsync(blackFile.Action, bot, message);
    }

    private async Task HandleFileMessageAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message, ManagerConfig managerConfig)
    {
        var isAllowed = message.Type switch
        {
            MessageType.Animation => managerConfig.AllowAnimation,
            MessageType.Audio => managerConfig.AllowAudio,
            MessageType.Document => managerConfig.AllowDocument,
            MessageType.PaidMedia => managerConfig.AllowPaidMedia,
            MessageType.Photo => managerConfig.AllowPhoto,
            MessageType.Sticker => managerConfig.AllowSticker,
            MessageType.Story => managerConfig.AllowStory,
            MessageType.Video => managerConfig.AllowVideo,
            MessageType.VideoNote => managerConfig.AllowVideoNote,
            MessageType.Voice => managerConfig.AllowVoice,
            MessageType.Checklist => managerConfig.AllowChecklist,
            MessageType.Contact => managerConfig.AllowContact,
            MessageType.Dice => managerConfig.AllowDice,
            MessageType.Game => managerConfig.AllowGame,
            MessageType.Poll => managerConfig.AllowPoll,
            MessageType.Venue => managerConfig.AllowVenue,
            MessageType.Location => managerConfig.AllowLocation,
            _ => true
        };
        var isWhiteUser = await IsWhiteUser(telegramMessages.ChatId, message.From);
        if (!isAllowed && !isWhiteUser)
        {
            await _messageService.ActionDeleteMessageAsync(bot, message.Chat.Id, message.Id);
        }
        FillSenderInfo(telegramMessages, bot.Chat(message.From.Id));
    }

    private async Task HandleSystemMessageAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)
    {
        switch (message.Type)
        {
            case MessageType.NewChatMembers:
            case MessageType.LeftChatMember:
            case MessageType.NewChatTitle:
            case MessageType.NewChatPhoto:
            case MessageType.DeleteChatPhoto:
            case MessageType.GroupChatCreated:
            case MessageType.SupergroupChatCreated:
            case MessageType.ChannelChatCreated:
            case MessageType.MigrateFromChatId:
            case MessageType.MigrateToChatId:
            case MessageType.MessageAutoDeleteTimerChanged:
            case MessageType.ChatBackgroundSet:
                FillSenderInfo(telegramMessages, bot.Chat(message.From.Id));
                await _messageService.ActionDeleteMessageAsync(bot, message.Chat.Id, message.Id);
                break;
        }
    }

    private async Task<bool> IsWhiteUser(long chatId, User user)
    {
        var whiteUsers = await _systemCacheServices.GetWhiteUserListAsync(chatId);
        if (whiteUsers == null || whiteUsers.Count == 0) return false;
        var whiteUser = whiteUsers.FirstOrDefault(wu => wu.WhiteUserId == user.Id);
        if (whiteUser == null) return false;
        return true;
    }

    private async Task CheckTextAsycn(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)
    {
        if (message.Type == MessageType.Text)
        {
            FillSenderInfo(telegramMessages, bot.Chat(message.From.Id));
            if (telegramMessages.MessageText == null) return;
            var rawText = telegramMessages.MessageText.Trim();
            var text = rawText.ToLowerInvariant();

            if (text.StartsWith("/start"))
            {
                await SendInfoCommandAsync(bot, message, true);
            }
            else if (text.StartsWith("/info"))
            {
                await SendInfoCommandAsync(bot, message, true);
            }
            else if (text.Equals("/addmanager"))
            {
                await AddManagerCommandAsync(telegramMessages, bot, message);
            }
            else if (text.Equals("/delmanager"))
            {
                await DelManagerCommandAsync(telegramMessages, bot, message);
            }
            else if (text.StartsWith("/settings"))
            {
                await SendSettingsCommandAsync(bot, message, true);
            }
            else if (text.StartsWith("/config"))
            {
                await SendConfigCommandAsync(bot, message, true);
            }
            else if (text.StartsWith("/id"))
            {
                await SendIdCommandAsync(bot, message, rawText);
            }
            else if (text.StartsWith("/ban"))
            {
                await ExecuteModerationCommandAsync(bot, message, ActionEnum.Ban, "ban", rawText);
            }
            else if (text.StartsWith("/sb"))
            {
                await ExecuteModerationCommandAsync(bot, message, ActionEnum.Ban, "sb", rawText);
            }
            else if (text.StartsWith("/delmsg"))
            {
                await ExecuteModerationCommandAsync(bot, message, ActionEnum.DeleteMessage, "delmsg", rawText);
            }
            else if (text.StartsWith("/white"))
            {
                await AddWhiteUserCommandAsync(telegramMessages, bot, message, rawText);
            }
            else if (text.StartsWith("/blackfile"))
            {
                await AddBlackFileCommandAsync(telegramMessages, bot, message, rawText);
            }
            else if (text.StartsWith("/blackforward"))
            {
                await AddBlackForwardChatCommandAsync(telegramMessages, bot, message, rawText);
            }
            else if (text.StartsWith("/black"))
            {
                await AddBlackUserCommandAsync(telegramMessages, bot, message, rawText);
            }
        }
    }

    private async Task CheckExternalReplyAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message, ManagerConfig managerConfig)
    {
        if (message.ExternalReply != null)
        {
            var externalReply = message.ExternalReply;
            if (!managerConfig.AllowExternalReply)
            {
                await _messageService.ActionDeleteMessageAsync(bot, message.Chat.Id, message.MessageId);
            }
            else
            {
                var blackForwardChats = await _systemCacheServices.GetBlackForwardChatListAsync(telegramMessages.ChatId);
                var forwardChat = externalReply.Chat;
                var blackForwardChat = blackForwardChats.FirstOrDefault(bf => bf.ForwardChatId == forwardChat.Id);
                if (blackForwardChat == null) return;
                await HandleActionAsync(blackForwardChat.Action, bot, message);
            }
        }
    }

    private async Task HandleActionAsync(ActionEnum action, Bot bot, WTelegram.Types.Message message)
    {
        switch (action)
        {
            case ActionEnum.Ban:
                await _messageService.ActionBanMessageAsync(bot, message.Chat.Id, message.From.Id, message.MessageId);
                break;

            case ActionEnum.DeleteMessage:
                await _messageService.ActionDeleteMessageAsync(bot, message.Chat.Id, message.Id);
                break;

            case ActionEnum.Reply:
                break;

            default:
                break;
        }
    }

    private async Task HandleActionAsync(ActionEnum action, Bot bot, Telegram.Bot.Types.Message message)
    {
        switch (action)
        {
            case ActionEnum.Ban:
                await _messageService.ActionBanMessageAsync(bot, message.Chat.Id, message.From.Id, message.MessageId);
                break;

            case ActionEnum.DeleteMessage:
                await _messageService.ActionDeleteMessageAsync(bot, message.Chat.Id, message.Id);
                break;

            case ActionEnum.Reply:
                break;

            default:
                break;
        }
    }

    private async Task CheckBlackKeyWordAsync(Bot bot, WTelegram.Types.Message message, string text)
    {
        var isWhiteUser = await IsWhiteUser(message.Chat.Id, message.From);
        if (isWhiteUser) return;

        var blackKeyWords = await _systemCacheServices.GetBlackKeyWordListAsync(message.Chat.Id);
        if (blackKeyWords == null || blackKeyWords.Count == 0) return;
        if (string.IsNullOrWhiteSpace(text)) return;

        foreach (var blackKeyWord in blackKeyWords)
        {
            if (string.IsNullOrWhiteSpace(blackKeyWord?.KeyWord)) continue;

            try
            {
                if (!Regex.IsMatch(text, blackKeyWord.KeyWord, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                {
                    continue;
                }
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "关键词正则无效，已跳过：{KeyWord}", blackKeyWord.KeyWord);
                continue;
            }

            await HandleActionAsync(blackKeyWord.Action, bot, message);
            return;
        }
    }

    private async Task CheckBlackUserAsync(Bot bot, WTelegram.Types.Message message)
    {
        var isWhiteUser = await IsWhiteUser(message.Chat.Id, message.From);
        if (isWhiteUser) return;

        var blackUsers = await _systemCacheServices.GetBlackUserListAsync(message.Chat.Id);
        if (blackUsers == null || blackUsers.Count == 0) return;
        foreach (var blackUser in blackUsers)
        {
            if (blackUser.BlackUserId == message.From.Id || blackUser.BlackUserMainUserName == message.From.Username)
            {
                await HandleActionAsync(blackUser.Action, bot, message);
                return;
            }
            else
            {
                var user = message.From.TLUser();
                if (user?.ActiveUsernames == null || user.ActiveUsernames.Count() == 0) continue;
                if (string.IsNullOrWhiteSpace(blackUser.BlackUserUserNames)) continue;

                var activeUserNameSet = new HashSet<string>(
                    user.ActiveUsernames.Where(name => !string.IsNullOrWhiteSpace(name)),
                    StringComparer.OrdinalIgnoreCase);

                var blackUserNameList = blackUser.BlackUserUserNames
                    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                if (blackUserNameList.Any(activeUserNameSet.Contains))
                {
                    await HandleActionAsync(blackUser.Action, bot, message);
                    return;
                }
            }
        }
    }

    private async Task<bool> IsAdministratorAsync(Bot bot, long chatId, long userId)
    {
        var chatMember = await bot.GetChatMember(chatId, userId);
        return chatMember.Status == ChatMemberStatus.Creator ||
               chatMember.Status == ChatMemberStatus.Administrator;
    }

    private async Task<bool> IsBotAdministratorAsync(Bot bot, long chatId)
    {
        var me = await bot.GetMe();
        var chatMember = await bot.GetChatMember(chatId, me.Id);

        return chatMember switch
        {
            ChatMemberOwner => true,
            ChatMemberAdministrator admin => admin.CanDeleteMessages && admin.CanRestrictMembers,
            _ => false
        };
    }

    private async Task<bool> IsProtectedTargetAsync(Bot bot, long chatId, Telegram.Bot.Types.User targetUser)
    {
        if (targetUser == null) return false;
        if (targetUser.IsBot) return true;
        var me = await bot.GetMe();
        if (me != null && targetUser.Id == me.Id) return true;
        return await IsAdministratorAsync(bot, chatId, targetUser.Id);
    }

    private async Task ExecuteModerationCommandAsync(Bot bot, WTelegram.Types.Message message, ActionEnum action, string command, string rawText)
    {
        var isUserAdmin = await IsAdministratorAsync(bot, message.Chat.Id, message.From.Id);
        if (!isUserAdmin)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "只有管理员才能使用此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (!TryGetTargetToken(rawText, command, out var targetToken))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, $"命令格式：/{command} @用户名 或 /{command} 用户ID。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (!string.IsNullOrWhiteSpace(targetToken))
        {
            var targetUser = await TryResolveTargetUserAsync(bot, message.Chat.Id, targetToken);
            if (targetUser == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "无法识别该用户，请确认 @用户名/ID 是否正确。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }

            if (await IsProtectedTargetAsync(bot, message.Chat.Id, targetUser))
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "管理员或机器人不可执行该操作。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }

            await ExecuteModerationActionForUserAsync(bot, message, targetUser, action);
            return;
        }

        var replyMessage = message.ReplyToMessage;
        if (replyMessage == null)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "必须回复要处理的消息，或在命令后指定 @用户名/ID。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        await HandleActionAsync(action, bot, replyMessage);
    }

    private async Task SendIdCommandAsync(Bot bot, WTelegram.Types.Message message, string rawText)
    {
        Telegram.Bot.Types.User targetUser = null;

        if (!TryGetTargetToken(rawText, "id", out var targetToken))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "命令格式：/id @用户名 或 /id 用户ID。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (!string.IsNullOrWhiteSpace(targetToken))
        {
            targetUser = await TryResolveTargetUserAsync(bot, message.Chat.Id, targetToken);
            if (targetUser == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "无法识别该用户，请确认 @用户名/ID 是否正确。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }
        }
        else if (message.ReplyToMessage?.From != null)
        {
            targetUser = message.ReplyToMessage.From;
        }
        else
        {
            targetUser = message.From;
        }

        var userIdText = targetUser == null ? "未知" : targetUser.Id.ToString();
        var userNameText = targetUser == null || string.IsNullOrWhiteSpace(targetUser.Username)
            ? "无"
            : $"@{targetUser.Username}";
        var nickName = targetUser == null
            ? "未知"
            : $"{targetUser.FirstName} {targetUser.LastName}".Trim();

        var chat = bot.Chat(message.Chat.Id);
        var chatIdText = message.Chat.Id.ToString();
        var chatTitleText = GetChatTitle(chat);

        var messageText = new StringBuilder()
            .AppendLine($"ID: {userIdText}")
            .AppendLine($"用户名: {userNameText}")
            .AppendLine($"昵称: {nickName}")
            .AppendLine($"当前群组ID: {chatIdText}")
            .AppendLine($"当前群组名称: {chatTitleText}")
            .ToString();

        await _messageService.SendMessageAsync(bot, message.Chat.Id, messageText, replyParameters: message, isTemp: true, deleteReplyParameters: true);
    }

    private static string GetChatTitle(WTelegram.Types.Chat chat)
    {
        if (chat == null) return "未知";

        switch (chat.Type)
        {
            case ChatType.Channel:
            case ChatType.Supergroup:
                if (chat.TLInfo is TL.Channel channel)
                {
                    return channel.Title ?? "";
                }
                break;

            case ChatType.Group:
                if (chat.TLInfo is TL.Chat group)
                {
                    return group.Title ?? "";
                }
                break;

            case ChatType.Private:
                if (chat.TLInfo is TL.User user)
                {
                    return $"{user.first_name} {user.last_name}".Trim();
                }
                break;
        }

        return chat.Title ?? "";
    }

    private async Task AddManagerCommandAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)
    {
        var isbotAdmin = await IsBotAdministratorAsync(bot, message.Chat.Id);
        var isUserAdmin = await IsAdministratorAsync(bot, message.Chat.Id, message.From.Id);
        if (isUserAdmin)
        {
            if (isbotAdmin)
            {
                var managerConfig = await _systemCacheServices.GetManagerConfigByChatIdAsync(telegramMessages.ChatId);
                if (managerConfig == null)
                {
                    managerConfig = CreateDefaultManagerConfig(telegramMessages.ChatId, message);
                    await _systemCacheServices.AddManagerConfigAsync(managerConfig);
                    await _messageService.SendMessageAsync(bot, message.Chat.Id, "本群管理已更新为启用状态噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                }
                else
                {
                    managerConfig.IsManager = true;
                    await _systemCacheServices.UpdateManagerConfigAsync(managerConfig);
                    await _messageService.SendMessageAsync(bot, message.Chat.Id, "本群管理已更新为启用状态噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                }
            }
            else
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "请将我设置为管理员并给予删除消息和封禁成员权限后之后再执行此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            }
        }
        else
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "只有管理员才能使用此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
        }
    }

    private async Task DelManagerCommandAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message)
    {
        var isUserAdmin = await IsAdministratorAsync(bot, message.Chat.Id, message.From.Id);
        if (isUserAdmin)
        {
            var managerConfig = await _systemCacheServices.GetManagerConfigByChatIdAsync(telegramMessages.ChatId);
            if (managerConfig == null)
            {
                managerConfig = CreateDefaultManagerConfig(telegramMessages.ChatId, message);
                await _systemCacheServices.AddManagerConfigAsync(managerConfig);
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "本群管理已更新为停止状态噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            }
            else
            {
                managerConfig.IsManager = false;
                await _systemCacheServices.UpdateManagerConfigAsync(managerConfig);
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "本群管理已更新为停止状态噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            }
        }
        else
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "只有管理员才能使用此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
        }
    }

    private async Task AddWhiteUserCommandAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message, string rawText)
    {
        var isUserAdmin = await IsAdministratorAsync(bot, message.Chat.Id, message.From.Id);
        if (!isUserAdmin)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "只有管理员才能使用此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (!TryGetTargetToken(rawText, "white", out var targetToken))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "命令格式：/white @用户名 或 /white 用户ID。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        Telegram.Bot.Types.User targetUser = null;
        if (!string.IsNullOrWhiteSpace(targetToken))
        {
            targetUser = await TryResolveTargetUserAsync(bot, message.Chat.Id, targetToken);
            if (targetUser == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "无法识别该用户，请确认 @用户名/ID 是否正确。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }
        }
        else
        {
            var replyMessage = message.ReplyToMessage;
            if (replyMessage == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "必须回复要添加的用户消息，或在命令后指定 @用户名/ID。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }

            targetUser = replyMessage.From;
            if (targetUser == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "无法识别要添加的用户。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }
        }
        if (await IsProtectedTargetAsync(bot, message.Chat.Id, targetUser))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "管理员或机器人不可加入黑名单。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var whiteUsers = await _systemCacheServices.GetWhiteUserListAsync(telegramMessages.ChatId);
        if (whiteUsers.Any(wu => wu.WhiteUserId == targetUser.Id))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "该用户已在白名单中。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var targetTl = targetUser.TLUser();
        var whiteUser = new WhiteUsers
        {
            ChatId = telegramMessages.ChatId,
            ChatTitle = telegramMessages.ChatTitle,
            ChatMainUserName = telegramMessages.ChatMainUserName,
            ChatUserNames = telegramMessages.ChatUserNames,
            WhiteUserId = targetUser.Id,
            WhiteUserTitle = $"{targetUser.FirstName} {targetUser.LastName}".Trim(),
            WhiteUserMainUserName = targetUser.Username,
            WhiteUserUserNames = targetTl?.ActiveUsernames != null ? string.Join(",", targetTl.ActiveUsernames) : string.Empty,
            CreatorId = message.From.Id,
            CreatorTitle = telegramMessages.SenderTitle,
            CreatorMainUserName = telegramMessages.SenderMainUserName,
            CreatorUserNames = telegramMessages.SenderUserNames,
            CreateTime = DateTime.Now
        };

        await _systemCacheServices.AddWhiteUserAsync(whiteUser);
        await _messageService.SendMessageAsync(bot, message.Chat.Id, "已添加白名单用户。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
    }

    private async Task AddBlackUserCommandAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message, string rawText)
    {
        var isUserAdmin = await IsAdministratorAsync(bot, message.Chat.Id, message.From.Id);
        if (!isUserAdmin)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "只有管理员才能使用此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (!TryParseActionAndTarget(rawText, "black", out var action, out var targetToken))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, $"命令格式：/black [action] @用户名 或 /black [action] 用户ID\n可用 action：{GetActionHelpTextWithDescription()}。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        Telegram.Bot.Types.User targetUser = null;
        if (!string.IsNullOrWhiteSpace(targetToken))
        {
            targetUser = await TryResolveTargetUserAsync(bot, message.Chat.Id, targetToken);
            if (targetUser == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "无法识别该用户，请确认 @用户名/ID 是否正确。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }
        }
        else
        {
            var replyMessage = message.ReplyToMessage;
            if (replyMessage == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "必须回复要添加的用户消息，或在命令后指定 @用户名/ID。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }

            targetUser = replyMessage.From;
            if (targetUser == null)
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id, "无法识别要添加的用户。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
                return;
            }
        }
        if (await IsProtectedTargetAsync(bot, message.Chat.Id, targetUser))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "管理员或机器人不可加入黑名单。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var blackUsers = await _systemCacheServices.GetBlackUserListAsync(telegramMessages.ChatId);
        var existingBlackUser = blackUsers.FirstOrDefault(bu =>
            bu.BlackUserId == targetUser.Id ||
            (!string.IsNullOrWhiteSpace(bu.BlackUserMainUserName) && bu.BlackUserMainUserName == targetUser.Username));
        if (existingBlackUser != null)
        {
            if (existingBlackUser.Action != action)
            {
                existingBlackUser.Action = action;
                await _systemCacheServices.UpdateBlackUserAsync(existingBlackUser);
                await _messageService.SendMessageAsync(bot, message.Chat.Id,
                    $"已更新黑名单用户动作为 {action}（{GetActionDescription(action)}）。",
                    replyParameters: message, isTemp: true, deleteReplyParameters: true);
            }
            else
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id,
                    $"该用户已在黑名单中，动作为 {action}（{GetActionDescription(action)}）。",
                    replyParameters: message, isTemp: true, deleteReplyParameters: true);
            }
            return;
        }

        var targetTl = targetUser.TLUser();
        var blackUser = new BlackUsers
        {
            ChatId = telegramMessages.ChatId,
            ChatTitle = telegramMessages.ChatTitle,
            ChatMainUserName = telegramMessages.ChatMainUserName,
            ChatUserNames = telegramMessages.ChatUserNames,
            BlackUserId = targetUser.Id,
            BlackUserTitle = $"{targetUser.FirstName} {targetUser.LastName}".Trim(),
            BlackUserMainUserName = targetUser.Username,
            BlackUserUserNames = targetTl?.ActiveUsernames != null ? string.Join(",", targetTl.ActiveUsernames) : string.Empty,
            Action = action,
            CreatorId = message.From.Id,
            CreatorTitle = telegramMessages.SenderTitle,
            CreatorMainUserName = telegramMessages.SenderMainUserName,
            CreatorUserNames = telegramMessages.SenderUserNames,
            CreateTime = DateTime.Now
        };

        await _systemCacheServices.AddBlackUserAsync(blackUser);
        await _messageService.SendMessageAsync(bot, message.Chat.Id,
            $"已添加黑名单用户，动作为 {action}（{GetActionDescription(action)}）。",
            replyParameters: message, isTemp: true, deleteReplyParameters: true);
    }

    private async Task AddBlackFileCommandAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message, string rawText)
    {
        var isUserAdmin = await IsAdministratorAsync(bot, message.Chat.Id, message.From.Id);
        if (!isUserAdmin)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "只有管理员才能使用此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var replyMessage = message.ReplyToMessage;
        if (replyMessage == null)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "必须回复要添加的文件消息。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }
        if (replyMessage.From != null && await IsProtectedTargetAsync(bot, message.Chat.Id, replyMessage.From))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "管理员或机器人发送的消息不可加入黑名单文件。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (!TryParseAction(rawText, "blackfile", out var action))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, $"命令格式：/blackfile [action]\n可用 action：{GetActionHelpTextWithDescription()}。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var fileUniqueIds = GetFileUniqueIds(replyMessage, out var fileType);
        if (fileUniqueIds.Count == 0)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "该消息不是文件类型，无法加入黑名单。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var blackFiles = await _systemCacheServices.GetBlackFileListAsync(telegramMessages.ChatId);
        var added = 0;
        var updated = 0;
        var existed = 0;
        foreach (var fileUniqueId in fileUniqueIds)
        {
            var existingBlackFile = blackFiles.FirstOrDefault(bf => bf.FileUniqueId == fileUniqueId);
            if (existingBlackFile != null)
            {
                if (existingBlackFile.Action != action)
                {
                    existingBlackFile.Action = action;
                    await _systemCacheServices.UpdateBlackFileAsync(existingBlackFile);
                    updated++;
                }
                else
                {
                    existed++;
                }
                continue;
            }

            var blackFile = new BlackFiles
            {
                ChatId = telegramMessages.ChatId,
                ChatTitle = telegramMessages.ChatTitle,
                ChatMainUserName = telegramMessages.ChatMainUserName,
                ChatUserNames = telegramMessages.ChatUserNames,
                FileUniqueId = fileUniqueId,
                FileType = fileType,
                Action = action,
                CreatorId = message.From.Id,
                CreatorTitle = telegramMessages.SenderTitle,
                CreatorMainUserName = telegramMessages.SenderMainUserName,
                CreatorUserNames = telegramMessages.SenderUserNames,
                CreateTime = DateTime.Now
            };

            await _systemCacheServices.AddBlackFileAsync(blackFile);
            added++;
        }

        var resultText = $"黑名单文件：新增 {added}，更新 {updated}，已存在 {existed}，动作为 {action}（{GetActionDescription(action)}）。";
        await _messageService.SendMessageAsync(bot, message.Chat.Id, resultText, replyParameters: message, isTemp: true, deleteReplyParameters: true);
    }

    private async Task AddBlackForwardChatCommandAsync(TelegramMessages telegramMessages, Bot bot, WTelegram.Types.Message message, string rawText)
    {
        var isUserAdmin = await IsAdministratorAsync(bot, message.Chat.Id, message.From.Id);
        if (!isUserAdmin)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "只有管理员才能使用此命令噢。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var replyMessage = message.ReplyToMessage;
        if (replyMessage == null)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "必须回复要添加的转发消息。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }
        if (replyMessage.From != null && await IsProtectedTargetAsync(bot, message.Chat.Id, replyMessage.From))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "管理员或机器人发送的消息不可加入黑名单转发会话。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (!TryParseAction(rawText, "blackforward", out var action))
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, $"命令格式：/blackforward [action]\n可用 action：{GetActionHelpTextWithDescription()}。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        if (replyMessage.ExternalReply == null)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "该消息不是外部回复消息，无法加入黑名单转发会话。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var forwardChat = replyMessage.ExternalReply.Chat;
        if (forwardChat == null)
        {
            await _messageService.SendMessageAsync(bot, message.Chat.Id, "无法识别转发会话信息。", replyParameters: message, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var blackForwardChats = await _systemCacheServices.GetBlackForwardChatListAsync(telegramMessages.ChatId);
        var existingForwardChat = blackForwardChats.FirstOrDefault(bf => bf.ForwardChatId == forwardChat.Id);
        if (existingForwardChat != null)
        {
            if (existingForwardChat.Action != action)
            {
                existingForwardChat.Action = action;
                await _systemCacheServices.UpdateBlackForwardChatAsync(existingForwardChat);
                await _messageService.SendMessageAsync(bot, message.Chat.Id,
                    $"已更新黑名单转发会话动作为 {action}（{GetActionDescription(action)}）。",
                    replyParameters: message, isTemp: true, deleteReplyParameters: true);
            }
            else
            {
                await _messageService.SendMessageAsync(bot, message.Chat.Id,
                    $"该转发会话已在黑名单中，动作为 {action}（{GetActionDescription(action)}）。",
                    replyParameters: message, isTemp: true, deleteReplyParameters: true);
            }
            return;
        }

        var blackForwardChat = new BlackForwardChats
        {
            ChatId = telegramMessages.ChatId,
            ChatTitle = telegramMessages.ChatTitle,
            ChatMainUserName = telegramMessages.ChatMainUserName,
            ChatUserNames = telegramMessages.ChatUserNames,
            ForwardChatId = forwardChat.Id,
            ForwardChatTitle = forwardChat.Title ?? string.Empty,
            ForwardChatMainUserName = forwardChat.Username ?? string.Empty,
            ForwardChatUserNames = string.Empty,
            Action = action,
            CreatorId = message.From.Id,
            CreatorTitle = telegramMessages.SenderTitle,
            CreatorMainUserName = telegramMessages.SenderMainUserName,
            CreatorUserNames = telegramMessages.SenderUserNames,
            CreateTime = DateTime.Now
        };

        await _systemCacheServices.AddBlackForwardChatAsync(blackForwardChat);
        await _messageService.SendMessageAsync(bot, message.Chat.Id,
            $"已添加黑名单转发会话，动作为 {action}（{GetActionDescription(action)}）。",
            replyParameters: message, isTemp: true, deleteReplyParameters: true);
    }

    public async Task SendInfoCommandAsync(Bot bot, WTelegram.Types.Message msg, bool isTemp = false)
    {
        var messageText = new StringBuilder()
            .AppendLine("💎 <b>开源地址:</b> 💎")
            .AppendLine("https://github.com/Riniba/TelegramGroupManagementBot")
            .AppendLine()
            .ToString();

        await _messageService.SendMessageAsync(bot, msg.Chat.Id, messageText, replyParameters: msg, isTemp: isTemp, deleteReplyParameters: false);
    }

    public async Task SendSettingsCommandAsync(Bot bot, WTelegram.Types.Message msg, bool isTemp = false)
    {
        var managerConfig = await _systemCacheServices.GetManagerConfigByChatIdAsync(msg.Chat.Id);
        if (managerConfig == null)
        {
            managerConfig = CreateDefaultManagerConfig(msg.Chat.Id, msg);
        }
        var configJson = JsonConvert.SerializeObject(new
        {
            managerConfig.IsManager,
            managerConfig.AllowAnimation,
            managerConfig.AllowAudio,
            managerConfig.AllowDocument,
            managerConfig.AllowPaidMedia,
            managerConfig.AllowPhoto,
            managerConfig.AllowSticker,
            managerConfig.AllowStory,
            managerConfig.AllowVideo,
            managerConfig.AllowVideoNote,
            managerConfig.AllowVoice,
            managerConfig.AllowChecklist,
            managerConfig.AllowContact,
            managerConfig.AllowDice,
            managerConfig.AllowGame,
            managerConfig.AllowPoll,
            managerConfig.AllowVenue,
            managerConfig.AllowLocation,
            managerConfig.AllowExternalReply
        }, Formatting.Indented);
        var messageText = new StringBuilder()
            .AppendLine("💎 <b>群管理配置</b> 💎")
            .AppendLine("发送 /config 后跟 JSON 进行更新（支持多行）。仅需传入下列配置项，其他字段由程序自动填充入库。")
            .AppendLine()
            .AppendLine("配置说明：")
            .AppendLine("IsManager 是否管理群组")
            .AppendLine("AllowAnimation 允许动画")
            .AppendLine("AllowAudio 允许音频")
            .AppendLine("AllowDocument 允许文档")
            .AppendLine("AllowPaidMedia 允许付费媒体")
            .AppendLine("AllowPhoto 允许照片")
            .AppendLine("AllowSticker 允许贴纸")
            .AppendLine("AllowStory 允许故事")
            .AppendLine("AllowVideo 允许视频")
            .AppendLine("AllowVideoNote 允许视频便笺")
            .AppendLine("AllowVoice 允许语音")
            .AppendLine("AllowChecklist 允许清单")
            .AppendLine("AllowContact 允许联系人")
            .AppendLine("AllowDice 允许骰子")
            .AppendLine("AllowGame 允许游戏")
            .AppendLine("AllowPoll 允许投票")
            .AppendLine("AllowVenue 允许地点")
            .AppendLine("AllowLocation 允许位置")
            .AppendLine("AllowExternalReply 允许外部回复")
            .AppendLine()
            .AppendLine("说明：若对应类型不允许，则会删除消息（白名单用户发送的消息除外）。")
            .AppendLine()
            .AppendLine("命令说明（回复消息或指定 @用户名/ID）：")
            .AppendLine("/white  回复用户消息或 /white @用户名/ID：添加白名单用户")
            .AppendLine("/black <action>  回复用户消息或 /black <action> @用户名/ID：添加黑名单用户")
            .AppendLine("/blackfile <action>  回复文件消息：添加黑名单文件")
            .AppendLine("/blackforward <action>  回复外部回复消息：添加黑名单转发会话")
            .AppendLine("/ban  回复消息或 /ban @用户名/ID：禁止并删除所有消息")
            .AppendLine("/sb  回复消息或 /sb @用户名/ID：禁止并删除所有消息")
            .AppendLine("/delmsg  回复消息或 /delmsg @用户名/ID：删除消息")
            .AppendLine($"action 可选：{GetActionHelpTextWithDescription()}")
            .AppendLine("未传 action 时默认 DeleteMessage（删除消息）")
            .AppendLine()
            .AppendLine("当前配置：")
            .AppendLine("<pre>")
            .AppendLine(configJson)
            .AppendLine("</pre>")
            .ToString();

        await _messageService.SendMessageAsync(bot, msg.Chat.Id, messageText, replyParameters: msg, isTemp: isTemp);
    }

    public async Task SendConfigCommandAsync(Bot bot, WTelegram.Types.Message msg, bool isTemp = true)
    {
        var isUserAdmin = await IsAdministratorAsync(bot, msg.Chat.Id, msg.From.Id);
        if (!isUserAdmin)
        {
            await _messageService.SendMessageAsync(bot, msg.Chat.Id, "只有管理员才能修改配置噢。", replyParameters: msg, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var text = msg.Text ?? string.Empty;
        var match = Regex.Match(text, @"^/config(@\w+)?\s*(?<json>[\s\S]*)$", RegexOptions.IgnoreCase);
        if (!match.Success)
        {
            await _messageService.SendMessageAsync(bot, msg.Chat.Id, "命令格式错误，请使用 /config 后跟 JSON。", replyParameters: msg, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var json = match.Groups["json"].Value?.Trim();
        if (string.IsNullOrWhiteSpace(json))
        {
            await SendSettingsCommandAsync(bot, msg, true);
            return;
        }

        JObject jsonObject;
        try
        {
            var token = JsonConvert.DeserializeObject<JToken>(json);
            if (token is not JObject obj)
            {
                await _messageService.SendMessageAsync(bot, msg.Chat.Id, "配置 JSON 必须是对象格式。", replyParameters: msg, isTemp: true, deleteReplyParameters: true);
                return;
            }
            jsonObject = obj;
            _ = jsonObject.ToObject<ManagerConfig>();
        }
        catch (Exception ex)
        {
            await _messageService.SendMessageAsync(bot, msg.Chat.Id, $"配置 JSON 解析失败：{ex.Message}", replyParameters: msg, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var managerConfig = await _systemCacheServices.GetManagerConfigByChatIdAsync(msg.Chat.Id);
        var isNew = managerConfig == null;
        managerConfig ??= CreateDefaultManagerConfig(msg.Chat.Id, msg);
        FillChatInfo(managerConfig, bot.Chat(msg.Chat.Id));

        if (!ApplyManagerConfigChanges(managerConfig, jsonObject))
        {
            await _messageService.SendMessageAsync(bot, msg.Chat.Id, "未检测到可更新的配置字段。", replyParameters: msg, isTemp: true, deleteReplyParameters: true);
            return;
        }

        var savedEntity = isNew
            ? await _systemCacheServices.AddManagerConfigAsync(managerConfig)
            : null;
        var saved = isNew
            ? savedEntity != null
            : await _systemCacheServices.UpdateManagerConfigAsync(managerConfig);

        if (saved)
        {
            await _messageService.SendMessageAsync(bot, msg.Chat.Id, "配置已更新。", replyParameters: msg, isTemp: isTemp, deleteReplyParameters: true);
        }
        else
        {
            await _messageService.SendMessageAsync(bot, msg.Chat.Id, "配置保存失败，请稍后重试。", replyParameters: msg, isTemp: true, deleteReplyParameters: true);
        }
    }

    private ManagerConfig CreateDefaultManagerConfig(long chatId, WTelegram.Types.Message msg)
    {
        var user = msg.From?.TLUser();
        return new ManagerConfig
        {
            ChatId = chatId,
            IsManager = true,
            AllowAnimation = true,
            AllowAudio = true,
            AllowDocument = true,
            AllowPaidMedia = true,
            AllowPhoto = true,
            AllowSticker = true,
            AllowStory = true,
            AllowVideo = true,
            AllowVideoNote = true,
            AllowVoice = true,
            AllowChecklist = true,
            AllowContact = true,
            AllowDice = true,
            AllowGame = true,
            AllowPoll = true,
            AllowVenue = true,
            AllowLocation = true,
            AllowExternalReply = false,
            CreatorId = msg.From?.Id ?? 0,
            CreatorTitle = msg.From == null ? string.Empty : $"{msg.From.FirstName} {msg.From.LastName}".Trim(),
            CreatorMainUserName = msg.From?.Username ?? string.Empty,
            CreatorUserNames = user?.ActiveUsernames != null ? string.Join(",", user.ActiveUsernames) : string.Empty,
            CreateTime = DateTime.Now
        };
    }

    private void FillChatInfo(ManagerConfig managerConfig, WTelegram.Types.Chat chat)
    {
        if (managerConfig == null || chat == null) return;

        switch (chat.Type)
        {
            case ChatType.Channel:
            case ChatType.Supergroup:
                if (chat.TLInfo is TL.Channel channel)
                {
                    managerConfig.ChatTitle = channel.Title ?? string.Empty;
                    managerConfig.ChatMainUserName = channel.MainUsername ?? string.Empty;
                    managerConfig.ChatUserNames = channel.ActiveUsernames != null
                        ? string.Join(',', channel.ActiveUsernames)
                        : string.Empty;
                }
                break;

            case ChatType.Group:
                if (chat.TLInfo is TL.Chat group)
                {
                    managerConfig.ChatTitle = group.Title ?? string.Empty;
                    managerConfig.ChatMainUserName = group.MainUsername ?? string.Empty;
                }
                break;

            case ChatType.Private:
                if (chat.TLInfo is TL.User user)
                {
                    managerConfig.ChatTitle = $"{user.first_name} {user.last_name}".Trim();
                    managerConfig.ChatMainUserName = user.MainUsername ?? string.Empty;
                    managerConfig.ChatUserNames = user.ActiveUsernames != null
                        ? string.Join(',', user.ActiveUsernames)
                        : string.Empty;
                }
                break;
        }
    }

    private static bool ApplyManagerConfigChanges(ManagerConfig target, JObject jsonObject)
    {
        if (target == null || jsonObject == null) return false;
        var updated = false;

        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.IsManager), v => target.IsManager = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowAnimation), v => target.AllowAnimation = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowAudio), v => target.AllowAudio = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowDocument), v => target.AllowDocument = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowPaidMedia), v => target.AllowPaidMedia = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowPhoto), v => target.AllowPhoto = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowSticker), v => target.AllowSticker = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowStory), v => target.AllowStory = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowVideo), v => target.AllowVideo = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowVideoNote), v => target.AllowVideoNote = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowVoice), v => target.AllowVoice = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowChecklist), v => target.AllowChecklist = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowContact), v => target.AllowContact = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowDice), v => target.AllowDice = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowGame), v => target.AllowGame = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowPoll), v => target.AllowPoll = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowVenue), v => target.AllowVenue = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowLocation), v => target.AllowLocation = v);
        updated |= ApplyBoolIfProvided(jsonObject, nameof(ManagerConfig.AllowExternalReply), v => target.AllowExternalReply = v);

        return updated;
    }

    private static bool ApplyBoolIfProvided(JObject jsonObject, string propertyName, Action<bool> apply)
    {
        var token = jsonObject.GetValue(propertyName, StringComparison.OrdinalIgnoreCase);
        if (token == null || token.Type == JTokenType.Null)
        {
            return false;
        }

        if (token.Type == JTokenType.Boolean)
        {
            apply(token.Value<bool>());
            return true;
        }

        if (bool.TryParse(token.ToString(), out var parsed))
        {
            apply(parsed);
            return true;
        }

        return false;
    }

    private static bool TryParseAction(string rawText, string command, out ActionEnum action)
    {
        action = ActionEnum.DeleteMessage;
        if (string.IsNullOrWhiteSpace(rawText)) return false;
        var pattern = $@"^/{Regex.Escape(command)}(@\w+)?(?:\s+(?<action>\w+))?";
        var match = Regex.Match(rawText.Trim(), pattern, RegexOptions.IgnoreCase);
        if (!match.Success) return false;
        var actionText = match.Groups["action"].Value;
        if (string.IsNullOrWhiteSpace(actionText)) return true;
        return Enum.TryParse(actionText, true, out action);
    }

    private static bool TryParseActionAndTarget(string rawText, string command, out ActionEnum action, out string targetToken)
    {
        action = ActionEnum.DeleteMessage;
        targetToken = null;
        var tokens = GetCommandTokens(rawText, command);
        if (tokens == null) return false;

        foreach (var token in tokens)
        {
            if (IsTargetToken(token))
            {
                targetToken = token;
                continue;
            }

            if (Enum.TryParse(token, true, out ActionEnum parsed))
            {
                action = parsed;
                continue;
            }

            return false;
        }

        return true;
    }

    private static bool TryGetTargetToken(string rawText, string command, out string targetToken)
    {
        targetToken = null;
        var tokens = GetCommandTokens(rawText, command);
        if (tokens == null) return false;

        foreach (var token in tokens)
        {
            if (IsTargetToken(token))
            {
                targetToken = token;
                return true;
            }
        }

        return tokens.Count == 0;
    }

    private static List<string> GetCommandTokens(string rawText, string command)
    {
        if (string.IsNullOrWhiteSpace(rawText)) return null;
        var match = Regex.Match(rawText.Trim(), $@"^/{Regex.Escape(command)}(@\w+)?\s*(?<args>[\s\S]*)$", RegexOptions.IgnoreCase);
        if (!match.Success) return null;

        var args = match.Groups["args"].Value ?? string.Empty;
        return Regex.Split(args, @"\s+")
            .Where(token => !string.IsNullOrWhiteSpace(token))
            .ToList();
    }

    private static bool IsTargetToken(string token)
        => !string.IsNullOrWhiteSpace(token) && (token.StartsWith("@") || long.TryParse(token, out _));

    private async Task<WTelegram.Types.User> TryResolveTargetUserAsync(Bot bot, long chatId, string targetToken)
    {
        if (string.IsNullOrWhiteSpace(targetToken)) return null;

        var chat = await bot.GetChat(targetToken);
        var tLinfo = chat?.TLInfo;
        if (tLinfo is TL.User user)
        {
            return user.User();
        }
        return null;
    }

    private async Task ExecuteModerationActionForUserAsync(Bot bot, WTelegram.Types.Message commandMessage, Telegram.Bot.Types.User targetUser, ActionEnum action)
    {
        var chatId = commandMessage.Chat.Id;
        var userId = targetUser.Id;

        switch (action)
        {
            case ActionEnum.Ban:
                await _messageService.ActionBanMessageAsync(bot, chatId, userId, commandMessage.ReplyToMessage.MessageId);
                break;

            case ActionEnum.DeleteMessage:

                await _messageService.ActionDeleteMessageAsync(bot, chatId, commandMessage.ReplyToMessage.MessageId);
                break;
        }
    }

    private static string GetActionHelpTextWithDescription()
        => string.Join(" / ", Enum.GetValues(typeof(ActionEnum))
            .Cast<ActionEnum>()
            .Select(a => $"{a}({GetActionDescription(a)})"));

    private static string GetActionDescription(ActionEnum action)
    {
        var field = typeof(ActionEnum).GetField(action.ToString());
        var attr = field?.GetCustomAttribute<DescriptionAttribute>();
        return attr?.Description ?? action.ToString();
    }

    private static List<string> GetFileUniqueIds(Telegram.Bot.Types.Message message, out string fileType)
    {
        fileType = message.Type.ToString();
        var fileUniqueIds = message.Type switch
        {
            MessageType.Photo => message.Photo?
                .Select(p => !string.IsNullOrWhiteSpace(p.FileUniqueId) ? p.FileUniqueId : p.FileId)
                .Where(id => !string.IsNullOrWhiteSpace(id))
                .ToList(),
            MessageType.Video => new List<string> { !string.IsNullOrWhiteSpace(message.Video?.FileUniqueId) ? message.Video.FileUniqueId : message.Video?.FileId },
            MessageType.Audio => new List<string> { !string.IsNullOrWhiteSpace(message.Audio?.FileUniqueId) ? message.Audio.FileUniqueId : message.Audio?.FileId },
            MessageType.Voice => new List<string> { !string.IsNullOrWhiteSpace(message.Voice?.FileUniqueId) ? message.Voice.FileUniqueId : message.Voice?.FileId },
            MessageType.Document => new List<string> { !string.IsNullOrWhiteSpace(message.Document?.FileUniqueId) ? message.Document.FileUniqueId : message.Document?.FileId },
            MessageType.Animation => new List<string> { !string.IsNullOrWhiteSpace(message.Animation?.FileUniqueId) ? message.Animation.FileUniqueId : message.Animation?.FileId },
            MessageType.Sticker => new List<string> { !string.IsNullOrWhiteSpace(message.Sticker?.FileUniqueId) ? message.Sticker.FileUniqueId : message.Sticker?.FileId },
            MessageType.VideoNote => new List<string> { !string.IsNullOrWhiteSpace(message.VideoNote?.FileUniqueId) ? message.VideoNote.FileUniqueId : message.VideoNote?.FileId },
            _ => new List<string>()
        };

        return fileUniqueIds
            .Where(id => !string.IsNullOrWhiteSpace(id))
            .Distinct()
            .ToList();
    }
}