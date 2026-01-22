namespace TelegramGroupManagementBot;

[SugarTable(TableName = "TelegramMessages", TableDescription = "Telegram消息")]
public class TelegramMessages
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

    [SugarColumn(ColumnName = "SenderId", ColumnDescription = "发送方Id")]
    public long SenderId { get; set; }

    [SugarColumn(ColumnName = "SenderTitle", ColumnDescription = "发送方标题", IsNullable = true)]
    public string SenderTitle { get; set; }

    [SugarColumn(ColumnName = "SenderMainUserName", ColumnDescription = "发送方主用户名", IsNullable = true)]
    public string SenderMainUserName { get; set; }

    [SugarColumn(ColumnName = "SenderUserNames", ColumnDescription = "发送方用户名", IsNullable = true)]
    public string SenderUserNames { get; set; }

    [SugarColumn(ColumnName = "MessageId", ColumnDescription = "消息Id")]
    public int MessageId { get; set; }

    [SugarColumn(ColumnName = "MessageText", ColumnDescription = "消息文本", IsNullable = true)]
    public string MessageText { get; set; }

    [SugarColumn(ColumnName = "MessageJson", ColumnDescription = "原始消息", IsNullable = true)]
    public string MessageJson { get; set; }

    [SugarColumn(ColumnName = "UpdateJson", ColumnDescription = "原始更新消息", IsNullable = true)]
    public string UpdateJson { get; set; }

    [SugarColumn(ColumnName = "MessageTime", ColumnDescription = "原始消息时间")]
    public DateTime MessageTime { get; set; }

    [SugarColumn(ColumnName = "MessageType", ColumnDescription = "Telegram消息类型")]
    public string MessageType { get; set; }

    [SugarColumn(ColumnName = "ReceiveTime", ColumnDescription = "收到消息时间")]
    public DateTime ReceiveTime { get; set; }

    [SugarColumn(ColumnName = "UpdateType", ColumnDescription = "Telegram更新类型")]
    public string UpdateType { get; set; }
}