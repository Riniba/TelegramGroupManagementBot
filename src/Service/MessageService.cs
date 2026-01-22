using Telegram.Bot.Types;
using TL;
using WTelegram.Types;

namespace TelegramGroupManagementBot;

public class MessageService
{
    private readonly ILogger<MessageService> _logger;
    private readonly SystemCacheServices _systemCacheServices;
    private readonly IJsonSerializerProvider _jsonSerializer;

    public MessageService(ILogger<MessageService> logger, SystemCacheServices systemCacheServices, IJsonSerializerProvider jsonSerializer)
    {
        _logger = logger;
        _systemCacheServices = systemCacheServices;
        _jsonSerializer = jsonSerializer;
    }

    public async Task<int> SendMessageAsync(
        Bot bot, long chatId, string messageText, InlineKeyboardMarkup inlineKeyboardMarkup = null, ParseMode parseMode = ParseMode.Html, ReplyParameters replyParameters = null, bool isTemp = false, bool deleteReplyParameters = false)
    {
        try
        {
            if (string.IsNullOrEmpty(messageText))
                return 0;

            var sendMessage = await bot.SendMessage(
                chatId,
                messageText,
                parseMode: parseMode,
                replyParameters: replyParameters,
                linkPreviewOptions: new LinkPreviewOptions { IsDisabled = true },
                replyMarkup: inlineKeyboardMarkup
            );
            var botSendMessage = new BotSendMessages
            {
                ChatId = chatId,
                ChatTitle = string.Empty,
                ChatMainUserName = string.Empty,
                ChatUserNames = string.Empty,
                MessageId = sendMessage.MessageId,
                MessageText = messageText,
                MessageJson = SafeSerialize(sendMessage),
                MessageTime = sendMessage.Date.Kind == DateTimeKind.Utc
                ? sendMessage.Date.ToLocalTime()
                : sendMessage.Date,
                MessageType = sendMessage.Type.ToString(),
                SendTime = DateTime.Now,
                IsTemp = isTemp,
                IsDeleted = false
            };
            FillChatInfo(botSendMessage, bot.Chat(sendMessage.Chat.Id));
            await _systemCacheServices.AddBotSendMessageAsync(botSendMessage);
            if (deleteReplyParameters && replyParameters != null)
            {
                await ActionDeleteMessageAsync(bot, chatId, replyParameters.MessageId);
            }
            return sendMessage.MessageId;
        }
        catch (Exception e)
        {
            _logger.LogError($"发送消息失败。ChatId:{chatId} 内容:{messageText},{e.Message}");
            return 0;
        }
    }

    public async Task EditMessageAsync(Bot bot, long chatId, int messageId, string messageText, InlineKeyboardMarkup inlineKeyboardMarkup = null, ParseMode parseMode = ParseMode.Html, ReplyParameters replyParameters = null, bool isTemp = false)
    {
        try
        {
            if (string.IsNullOrEmpty(messageText))
                return;

            var eidtMessage = await bot.EditMessageText(
                  chatId,
                  messageId,
                  messageText,
                  parseMode: parseMode,
                  linkPreviewOptions: new LinkPreviewOptions { IsDisabled = true },
                  replyMarkup: inlineKeyboardMarkup
              );
            var botSendMessage = new BotSendMessages
            {
                ChatId = chatId,
                ChatTitle = string.Empty,
                ChatMainUserName = string.Empty,
                ChatUserNames = string.Empty,
                MessageId = eidtMessage.MessageId,
                MessageText = messageText,
                MessageJson = SafeSerialize(eidtMessage),
                MessageTime = eidtMessage.Date.Kind == DateTimeKind.Utc
                    ? eidtMessage.Date.ToLocalTime()
                    : eidtMessage.Date,
                MessageType = eidtMessage.Type.ToString(),
                SendTime = DateTime.Now,
                IsTemp = isTemp,
                IsDeleted = false
            };
            FillChatInfo(botSendMessage, bot.Chat(eidtMessage.Chat.Id));
            await _systemCacheServices.AddBotSendMessageAsync(botSendMessage);
        }
        catch (Exception ex)
        {
            _logger.LogError($"修改消息失败。ChatId:{chatId} MessageId:{messageId},{ex.Message}");
        }
    }

    private void FillChatInfo(BotSendMessages botSendMessages, WTelegram.Types.Chat chat)
    {
        if (chat == null) return;

        switch (chat.Type)
        {
            case ChatType.Channel:
            case ChatType.Supergroup:
                if (chat.TLInfo is TL.Channel channel)
                {
                    botSendMessages.ChatTitle = channel.Title ?? string.Empty;
                    botSendMessages.ChatMainUserName = channel.MainUsername ?? string.Empty;
                    botSendMessages.ChatUserNames = channel.ActiveUsernames != null
                        ? string.Join(',', channel.ActiveUsernames)
                        : string.Empty;
                }
                break;

            case ChatType.Group:
                if (chat.TLInfo is TL.Chat group)
                {
                    botSendMessages.ChatTitle = group.Title ?? string.Empty;
                    botSendMessages.ChatMainUserName = group.MainUsername ?? string.Empty;
                }
                break;

            case ChatType.Private:
                if (chat.TLInfo is TL.User user)
                {
                    botSendMessages.ChatTitle = $"{user.first_name} {user.last_name}".Trim();
                    botSendMessages.ChatMainUserName = user.MainUsername ?? string.Empty;
                    botSendMessages.ChatUserNames = user.ActiveUsernames != null
                        ? string.Join(',', user.ActiveUsernames)
                        : string.Empty;
                }
                break;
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

    public async Task ActionDeleteMessageAsync(Bot bot, long chatId, int messageId)
    {
        try
        {
            await DeleteMessagessAsync(bot, chatId, new[] { messageId });
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ActionDeleteMessageAsync\t{e.Message}");
        }
    }

    public async Task ActionDeleteAllMessageSAsync(Bot bot, long chatId, int[] messageIds)
    {
        try
        {
            await DeleteMessagessAsync(bot, chatId, messageIds);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ActionDeleteAllMessageSAsync\t{e.Message}");
        }
    }

    public async Task ActionDeleteAllMessagesAsync(Bot bot, long chatId, int messageId, long userId)
    {
        try
        {
            var messageIds = Enumerable.Range(messageId - 99, 100).ToArray();
            var messages = await bot.GetMessagesById(chatId, messageIds);
            var deleteIds = messages.Where(m => m != null && m.From.Id == userId).Select(m => m.MessageId).ToArray();
            await DeleteMessagessAsync(bot, chatId, deleteIds);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ActionDeleteAllMessagesAsync\t{e.Message}");
        }
    }

    private async Task DeleteMessagessAsync(Bot bot, long chatId, int[] messageIds)
    {
        try
        {
            await bot.DeleteMessages(chatId, messageIds);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:DeleteMessagessAsync\t{e.Message}");
        }
    }

    public async Task ActionBanMessageAsync(Bot bot, long chatId, long userId, int delMessageId, DateTime untilDate = default, bool revokeMessages = true)
    {
        try
        {
            await bot.BanChatMember(chatId, userId, untilDate, revokeMessages);
            await ActionDeleteAllMessagesAsync(bot, chatId, delMessageId, userId);
            await SendMessageAsync(bot, chatId, $"用户已被干掉。\n用户Id:{userId}", isTemp: true);
        }
        catch (Exception e)
        {
            throw Oops.Oh($"错误代码:ActionBanMessageAsync\t{e.Message}");
        }
    }
}