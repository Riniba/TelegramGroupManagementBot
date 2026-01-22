# TelegramGroupManagementBot

telegram 群组管理机器人

### AD -- 机场推广

**机场 - 老百姓自己的机场**：[https://老百姓自己的机场.com](https://老百姓自己的机场.com)

**机场 - 人民机场**：[https://renminjichang.com](https://renminjichang.com)

**百姓机场为百姓，人民机场为人民**

## 推荐部署环境

- **强烈推荐使用 Linux 服务器进行长期挂机**：
  - 更稳定的网络连接和系统运行环境
  - 更低的资源占用
  - 推荐使用 Ubuntu 20.04+ 或 Debian 11+ 系统

## 其他说明

- 本软件免费无毒，可在虚拟机中运行进行长期挂机。
- Telegram 联系作者：https://t.me/Riniba
- Telegram 交流群：https://t.me/RinibaGroup
- Telegram 发布频道：https://t.me/RinibaChannel

# Telegram关键词监控 使用说明

## 系统与环境要求

- 最新发布版下载：https://github.com/Riniba/TelegramGroupManagementBot/releases/latest
- 发布包提供常见的系统版本已经包含运行时。
- 如需其他可自行编译
- 可以通过Web界面配置账号、监控状态以及代理设置
- Wiki教程 https://github.com/Riniba/TelegramGroupManagementBot/wiki

### 演示机器人

- 演示机器人
  [@RinibaGroupManagementBot](https://t.me/RinibaGroupManagementBot)


---

## 💎 群管理配置 💎

**发送/settings会提示配置说明**

**发送 /config 后跟 JSON 进行更新（支持多行）。仅需传入下列配置项，其他字段由程序自动填充入库。**

> 配置说明：
>
> - IsManager 是否管理群组
> - AllowAnimation 允许动画
> - AllowAudio 允许音频
> - AllowDocument 允许文档
> - AllowPaidMedia 允许付费媒体
> - AllowPhoto 允许照片
> - AllowSticker 允许贴纸
> - AllowStory 允许故事
> - AllowVideo 允许视频
> - AllowVideoNote 允许视频便笺
> - AllowVoice 允许语音
> - AllowChecklist 允许清单
> - AllowContact 允许联系人
> - AllowDice 允许骰子
> - AllowGame 允许游戏
> - AllowPoll 允许投票
> - AllowVenue 允许地点
> - AllowLocation 允许位置
> - AllowExternalReply 允许外部回复
>
> 说明：若对应类型不允许，则会删除消息（白名单用户发送的消息除外）。
>
> 命令说明（回复消息或指定 @用户名/ID）：
>
> - /white  回复用户消息或 /white @用户名/ID：添加白名单用户
> - /black   回复用户消息或 /black  @用户名/ID：添加黑名单用户
> - /blackfile   回复文件消息：添加黑名单文件
> - /blackforward   回复外部回复消息：添加黑名单转发会话
> - /ban  回复消息或 /ban @用户名/ID：禁止
> - /ban1  回复消息或 /ban1 @用户名/ID：禁止并删除消息
> - /ban2  回复消息或 /ban2 @用户名/ID：禁止并删除所有消息
> - /delmsg  回复消息或 /delmsg @用户名/ID：删除消息
> - /delallmsgs  回复消息或 /delallmsgs @用户名/ID：删除所有消息
> - action 可选：Ban(禁止) / DeleteMessage(删除消息) / Reply(回复)
> - 未传 action 时默认 DeleteMessage（删除消息）

示例

```
/config {
  "IsManager": true,
  "AllowAnimation": true,
  "AllowAudio": true,
  "AllowDocument": true,
  "AllowPaidMedia": true,
  "AllowPhoto": true,
  "AllowSticker": true,
  "AllowStory": true,
  "AllowVideo": true,
  "AllowVideoNote": true,
  "AllowVoice": true,
  "AllowChecklist": true,
  "AllowContact": true,
  "AllowDice": true,
  "AllowGame": true,
  "AllowPoll": true,
  "AllowVenue": true,
  "AllowLocation": true,
  "AllowExternalReply": false
}
```

