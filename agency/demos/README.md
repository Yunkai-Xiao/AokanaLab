# 品牌官网与演示作品集

[线上首页演示](https://aokanalab.com/#demo)录自[工作台](../website/desk.html)。三个[作品](https://aokanalab.com/#portfolio)均为自有样例。没有真实客户数据、商家背书、已接入 HighLevel 的承诺或业绩数字。

[返回项目首页](../README.md) · [建设任务](../启动清单.md) · [单页服务介绍](../website/AokanaLab-services.pdf)

## 录屏和演示入口

| 场景 | 入口 | 可以展示的操作 |
|---|---|---|
| [油漆报价](../website/videos/quote.mp4) · [手机竖版](../website/videos/portrait.mp4) | [工作台](../website/desk.html?demo=quote) | 选择项目和社区，生成回电任务，记录已回电，报价仍待处理 |
| [水管回拨](../website/videos/call.mp4) | [工作台](../website/desk.html?demo=call) | 手动记录留言、分配回拨和记录结果 |
| [宠物美容](../website/videos/booking.mp4) | [工作台](../website/desk.html?demo=booking) | 申请新时间、暂停提醒、标记已核对，仍需顾客确认 |

页面仅在当前标签内演示，离开即清空。可导出示例 CSV。网页没有实际收发电话、短信、邮件或修改日历。另有[Excel 报价表](../website/AokanaLab-Quote-Log.xlsx)及[图纸核验工具](https://rfq.aokanalab.com/demo/)，点击 “Try a sample” 使用虚构询价资料。

[旧版复核](官网信任度复核.md)与[早期 15 秒样片](Quote-in-15s.mp4)留作设计历史。勿将旧版旁白、时间或情节与新版混用。

## 官网、品牌和可信度

官网采用主域名，博客使用子域名。前面提过的 `/business` 和 `automation.aokanalab.com` 是早期备选，不额外建站。

| 页面区块 | 内容与验收 |
|---|---|
| 首屏 | 暂用 “Stop losing customers while you’re busy running your business.” 说明帮助温哥华服务商跟进咨询、报价和预约。两个入口为 “See a Live Demo” 和 “Book a 15-Minute Call” |
| 三项服务 | 来电与询盘、报价跟进、预约与复购。每项链接到相应的可体验场景 |
| 行业入口 | 油漆及承包商、水管及暖通、汽车美容、宠物美容、美容院。先做第一个，根据反馈扩展 |
| 合作过程 | 了解现状、配置一个流程、与员工共同测试、上线后复盘。展示创始人真照、姓名、真实技术经验、LinkedIn 和支持方式 |
| 联系及信任 | 域名邮箱、可回拨商业电话、真实业务通讯地址、预约日历、隐私和服务条款。提供一页 PDF、演示视频和获授权的真实案例 |

## 作品集与四条演示

建议用三个虚构样板承载四条流程。Pacific Painting Co.、Maple Home Services 和 Happy Paws Grooming 是占位名，公开前查重。每个样板包含客户侧入口、店员工作台、自动化动作、可操作示例和短视频。使用虚构数据并标注 “Sample workflow”，展示限制和人工接手环节。

| 演示 | 要让老板亲自体验的内容 | 当前缺口 |
|---|---|---|
| 油漆报价 | 表单与照片归集、资料补齐、人工估价。举例在第 2 天确认收到、第 5 天询问疑问、第 10 天转人工。遇到回复、拒绝或成交即停，成交后交接排期与收款 | 离线示例采用第 3 天内部提醒，真实跟进频率按商家同意及业务周期决定 |
| 漏接回拨 | 9:00 未接，认领任务，9:08 提醒主管，超过十分钟转交，回拨后关闭。重复来电去重，自动短信不计作人工回拨 | 已有离线分支。需接入测试号码验证忙线、留言、超时、去重和人工回拨 |
| AI 电话前台 | 让商家自己拨加拿大测试号。说明 AI 身份，回答常见问题，收需求，查空档或转人工。挂断后展示联系人、摘要、预约、通知和待办 | 尚未接通。要测试口音、未知答案、转接失败及重复预约。复杂定价留给人 |
| 预约与复购 | 两分钟内选服务、人员和时间，查看待确认状态、店员日历、订金、确认和改期。按取消期限提前提醒，取消后尝试补位，完工后邀请真实评价并按授权提醒复约 | 尚未接通。按店规处理电话取消、人工确认与第三方日历，避免重复通知 |

## 一页英文服务介绍应写什么

**Headline**　Keep track of every estimate waiting for photos, a visit or a reply.

**Who I am**　填写真人姓名、可核实的工作资料、可回拨号码和已测试收发的域名邮箱。只陈述真实所在地、经历和合作关系。

**Example workflow**　放一个标明 Sample workflow 的场景、[一张图](estimate.png)和一段一分钟操作视频。标注适配现有工具需要核验。若被问及平台，说明使用 HighLevel 做配置和维护，示例界面是独立原型。

**Pilot**　One intake channel, one person responsible, one weekly review. We’ll agree on the fee, access and stop date before anything goes live.

**Next step**　Show me how you handle one anonymized request in a 10-minute call.
