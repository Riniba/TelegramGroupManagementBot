namespace TelegramGroupManagementBot;

[SugarTable(TableName = "ManagerConfig", TableDescription = "管理配置")]
public class ManagerConfig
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

    [SugarColumn(ColumnName = "IsManager", ColumnDescription = "是否管理")]
    public bool IsManager { get; set; } = false;

    [SugarColumn(ColumnName = "AllowAnimation", ColumnDescription = "允许动画")]
    public bool AllowAnimation { get; set; } = true;

    [SugarColumn(ColumnName = "AllowAudio", ColumnDescription = "允许音频")]
    public bool AllowAudio { get; set; } = true;

    [SugarColumn(ColumnName = "AllowDocument", ColumnDescription = "允许文档")]
    public bool AllowDocument { get; set; } = true;

    [SugarColumn(ColumnName = "AllowPaidMedia", ColumnDescription = "允许付费媒体")]
    public bool AllowPaidMedia { get; set; } = true;

    [SugarColumn(ColumnName = "AllowPhoto", ColumnDescription = "允许照片")]
    public bool AllowPhoto { get; set; } = true;

    [SugarColumn(ColumnName = "AllowSticker", ColumnDescription = "允许贴纸")]
    public bool AllowSticker { get; set; } = true;

    [SugarColumn(ColumnName = "AllowStory", ColumnDescription = "允许故事")]
    public bool AllowStory { get; set; } = true;

    [SugarColumn(ColumnName = "AllowVideo", ColumnDescription = "允许视频")]
    public bool AllowVideo { get; set; } = true;

    [SugarColumn(ColumnName = "AllowVideoNote", ColumnDescription = "允许视频便笺")]
    public bool AllowVideoNote { get; set; } = true;

    [SugarColumn(ColumnName = "AllowVoice", ColumnDescription = "允许语音")]
    public bool AllowVoice { get; set; } = true;

    [SugarColumn(ColumnName = "AllowChecklist", ColumnDescription = "允许清单")]
    public bool AllowChecklist { get; set; } = true;

    [SugarColumn(ColumnName = "AllowContact", ColumnDescription = "允许联系人")]
    public bool AllowContact { get; set; } = true;

    [SugarColumn(ColumnName = "AllowDice", ColumnDescription = "允许骰子")]
    public bool AllowDice { get; set; } = true;

    [SugarColumn(ColumnName = "AllowGame", ColumnDescription = "允许游戏")]
    public bool AllowGame { get; set; } = true;

    [SugarColumn(ColumnName = "AllowPoll", ColumnDescription = "允许投票")]
    public bool AllowPoll { get; set; } = true;

    [SugarColumn(ColumnName = "AllowVenue", ColumnDescription = "允许地点")]
    public bool AllowVenue { get; set; } = true;

    [SugarColumn(ColumnName = "AllowLocation", ColumnDescription = "允许位置")]
    public bool AllowLocation { get; set; } = true;

    [SugarColumn(ColumnName = "AllowExternalReply", ColumnDescription = "允许外部回复")]
    public bool AllowExternalReply { get; set; } = false;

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