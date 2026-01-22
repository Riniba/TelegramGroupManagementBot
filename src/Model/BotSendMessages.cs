namespace TelegramGroupManagementBot;

[SugarTable(TableName = "BotSendMessages", TableDescription = "Bot发送的消息")]
public class BotSendMessages
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true, ColumnName = "Id", ColumnDescription = "主键Id")]
    public int Id { get; set; }

    [SugarColumn(ColumnName = "ChatId", ColumnDescription = "会话Id")]
    public long ChatId { get; set; }

    [SugarColumn(ColumnName = "ChatTitle", ColumnDescription = "会话标题", IsNullable = true)]
    public string ChatTitle { get; set; }

    [SugarColumn(ColumnName = "ChatMainUserName", ColumnDescription = "会话主用户名", IsNullable = true)]
    public string ChatMainUserName { get; set; }

    [SugarColumn(ColumnName = "ChatUserNames", ColumnDescription = "会话用户名", IsNullable = true)]
    public string ChatUserNames { get; set; }

    [SugarColumn(ColumnName = "MessageId", ColumnDescription = "消息Id")]
    public int MessageId { get; set; }

    [SugarColumn(ColumnName = "MessageText", ColumnDescription = "消息文本", IsNullable = true)]
    public string MessageText { get; set; }

    [SugarColumn(ColumnName = "MessageJson", ColumnDescription = "原始消息", IsNullable = true)]
    public string MessageJson { get; set; }

    [SugarColumn(ColumnName = "MessageTime", ColumnDescription = "原始消息时间")]
    public DateTime MessageTime { get; set; }

    [SugarColumn(ColumnName = "MessageType", ColumnDescription = "Telegram消息类型")]
    public string MessageType { get; set; }

    [SugarColumn(ColumnName = "SendTime", ColumnDescription = "发送消息时间")]
    public DateTime SendTime { get; set; }

    [SugarColumn(ColumnName = "IsTemp", ColumnDescription = "是否是临时消息")]
    public bool IsTemp { get; set; } = false;

    [SugarColumn(ColumnName = "IsDeleted", ColumnDescription = "是否在telegram中删除")]
    public bool IsDeleted { get; set; } = false;
}