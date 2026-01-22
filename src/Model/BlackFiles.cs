namespace TelegramGroupManagementBot;

[SugarTable(TableName = "BlackFiles", TableDescription = "文件黑名单")]
public class BlackFiles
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

    [SugarColumn(ColumnName = "FileUniqueId", ColumnDescription = "文件标识")]
    public string FileUniqueId { get; set; }

    [SugarColumn(ColumnName = "MediaType", ColumnDescription = "文件类型")]
    public string FileType { get; set; }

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