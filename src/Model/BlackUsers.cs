namespace TelegramGroupManagementBot;

[SugarTable(TableName = "BlackUsers", TableDescription = "用户黑名单")]
public class BlackUsers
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

    [SugarColumn(ColumnName = "BlackUserId", ColumnDescription = "黑名单用户Id")]
    public long BlackUserId { get; set; }

    [SugarColumn(ColumnName = "BlackUserTitle", ColumnDescription = "黑名单用户标题", IsNullable = true)]
    public string BlackUserTitle { get; set; }

    [SugarColumn(ColumnName = "BlackUserMainUserName", ColumnDescription = "黑名单用户主用户名", IsNullable = true)]
    public string BlackUserMainUserName { get; set; }

    [SugarColumn(ColumnName = "BlackUserUserNames", ColumnDescription = "黑名单用户用户名", IsNullable = true)]
    public string BlackUserUserNames { get; set; }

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