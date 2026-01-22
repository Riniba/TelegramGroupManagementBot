namespace TelegramGroupManagementBot;

[SugarTable(TableName = "WhiteUsers", TableDescription = "用户白名单")]
public class WhiteUsers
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

    [SugarColumn(ColumnName = "WhiteUserId", ColumnDescription = "白名单用户Id")]
    public long WhiteUserId { get; set; }

    [SugarColumn(ColumnName = "WhiteUserTitle", ColumnDescription = "白名单用户标题", IsNullable = true)]
    public string WhiteUserTitle { get; set; }

    [SugarColumn(ColumnName = "WhiteUserMainUserName", ColumnDescription = "白名单用户主用户名", IsNullable = true)]
    public string WhiteUserMainUserName { get; set; }

    [SugarColumn(ColumnName = "WhiteUserUserNames", ColumnDescription = "白名单用户用户名", IsNullable = true)]
    public string WhiteUserUserNames { get; set; }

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