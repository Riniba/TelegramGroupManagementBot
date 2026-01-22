namespace TelegramGroupManagementBot;

[Description("匹配动作枚举")]
public enum ActionEnum
{
    [Description("禁止")]
    Ban = 1,

    [Description("删除消息")]
    DeleteMessage = 2,

    [Description("回复")]
    Reply = 3
}