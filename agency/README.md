# AokanaLab Agency

面向温哥华中小企业提供定制软件、自动化与系统集成。[Agency 官网](https://aokanalab.com/)与[技术博客](https://blog.aokanalab.com/)均已上线。[行业原型](https://aokanalab.com/portfolio)与 [C$99 手动报价表试点](https://aokanalab.com/#tracker)分开介绍。付费邮箱留到真实外联前再开通。

**本地预览**　[英文官网](website/index.html) · [桌面截图](demos/website-desktop.jpg) · [手机截图](demos/website-mobile.jpg) · [一页英文介绍](website/AokanaLab-services.pdf)

**从[启动清单](启动清单.md)开始。** 所有待办和完成状态集中在这一份清单中。客户需求、报价和试点条件仍待验证。

| 要做的事 | 打开资料 |
|---|---|
| 配置邮箱、筹备官网、迁移博客、安排试点 | [启动清单](启动清单.md) |
| 查看已上线的博客及后续切换 | [线上状态、复测与回退](operations/博客切换.md) |
| 看新版工作台录屏 | [油漆报价](website/videos/quote.mp4) · [手机竖版](website/videos/portrait.mp4) · [漏接回拨](website/videos/call.mp4) · [预约改期](website/videos/booking.mp4) |
| 向商家展示报价跟进 | [公开样表与空白模板](website/AokanaLab-Quote-Log.xlsx) · [30 天试点 PDF](sales/Founding-client-pilot.pdf) · [条款草稿](sales/Pilot-terms.md) |
| 准备首轮外联 | [三封英文草稿](sales/首批三封开发信.md) · [内部接洽记录、成本和试点复盘表](sales/试点成本与跟进.xlsx) |
| 确定服务范围、估算成本、比较两种定价方案 | [服务与定价](服务与定价.md) |
| 找第一批客户 | [温哥华 22 家商家调研](sales/温哥华商家.md) · [可筛选的 Excel 名单](sales/Vancouver-GHL-Prospects.xlsx) |
| 写首次邮件、打电话、到店沟通、录个性化视频 | [首次接洽手册](sales/首次接洽手册.md) |
| 准备英文官网、作品集和一页服务介绍 | [品牌与演示](demos/README.md) |
| 现场展示或发送截图 | [离线演示](demos/Service-desk-demo.html) · [报价](demos/estimate.png) · [回拨](demos/callback.png) |

## 相关项目和研究

- [HighLevel 界面与功能图谱](<../reports/HighLevel 界面与功能 图谱.md>)及其[官方功能索引](<../research_notes/HighLevel 界面与功能 图谱/官方功能索引.md>)是共享技术参考。
- [现有博客](../blog/README.md)和[RFQ 子站](../cloudflare/rfq/wrangler.jsonc)保留各自的代码和部署配置。
- 早期研究可参阅[中小企业 Agent 定制服务](<../reports/中小企业 Agent 定制服务.md>)和[大温制造业首单调查](<../reports/大温 Agent 首单 调查.md>)。

## 以后资料放哪里

客户调研、名单和联系话术放在 `sales/`，独立演示、截图及展示文案放在 `demos/`。跨项目研究沿用仓库的 `reports/` 和 `research_notes/`，在这里链接原文即可。

## 官网预览与检查

只将 `website/` 作为静态站点目录，避免公开客户名单、内部定价和话术。可直接用浏览器打开 `website/index.html`，无需构建或登录。三个演示只使用虚构数据，通话请求通过访客的邮件应用发送。上线前实测收信、回复身份和退订处理。

本地浏览器回归检查可在仓库根目录用 Playwright 的 Run Code 加载 `agency/tests/website.js`，先打开本地预览。脚本只操作本地页面，不调用邮件客户端。更新文案后用浏览器重新打印首页为 `website/AokanaLab-services.pdf`，选择 Letter、背景图形、无边距、关闭页眉页脚，确认只有一页。
