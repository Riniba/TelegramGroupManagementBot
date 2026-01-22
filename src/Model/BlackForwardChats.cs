namespace TelegramGroupManagementBot;

[SugarTable(TableName = "BlackForwardChats", TableDescription = "转发频道黑名单")]
public class BlackForwardChats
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

    [SugarColumn(ColumnName = "ForwardChatId", ColumnDescription = "转发会话Id")]
    public long ForwardChatId { get; set; }

    [SugarColumn(ColumnName = "ForwardChatTitle", ColumnDescription = "转发会话标题", IsNullable = true)]
    public string ForwardChatTitle { get; set; }

    [SugarColumn(ColumnName = "ForwardChatMainUserName", ColumnDescription = "转发会话主用户名", IsNullable = true)]
    public string ForwardChatMainUserName { get; set; }

    [SugarColumn(ColumnName = "ForwardChatUserNames", ColumnDescription = "转发会话用户名", IsNullable = true)]
    public string ForwardChatUserNames { get; set; }

    [SugarColumn(ColumnName = "Action", ColumnDescription = "处理动作")]
    public ActionEnum Action { get; set; }

    [SugarColumn(ColumnName = "CreatorId", ColumnDescription = "创建者Id")]
    public long CreatorId { get; set; }

    [SugarColumn(ColumnName = "CreatorTitle", ColumnDescription = "创建者标题", IsNullable = true)]
    public string CreatorTitle { get; set; }

    [SugarColumn(ColumnName = "CreatorMainUserName", ColumnDescription = "创建者主用户名", IsNullable = true)]
    public string CreatorMainUserName { get; set; }

    [SugarColumn(ColumnName = "CreatorUserNames", ColumnDescription = "创建者用户名", IsNullable = true)]
    public string CreatorUserNames { get; set; }

    [SugarColumn(ColumnName = "CreateTime", ColumnDescription = "创建时间")]
    public DateTime CreateTime { get; set; }
}