# Windows 上的 Codex 与实际收益

## 当前环境能否使用

### Takeaway
原生 Windows 可以运行项目的 Codex hooks。当前 PowerShell 默认命令过旧，桌面版内置二进制与它不同。

### Cited Findings
- 微软列出的 Codex 正式版本范围为 0.153.1–0.171.0，称 0.141.0 前完全不会运行插件 hooks。Windows 原生 hooks 通过系统 shell 调用 PATH 上的 `python`，要求 3.10 或以上，文档未要求 WSL。CLI 的安装要在信任仓库和 hooks 后重开会话才能验证。 [版本表](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/README.md#supported-versions) [Windows 与 Codex 使用文档](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#codex)

### Inferences
- 本机 2026-11-25 只读实查 `codex --version` 为 `0.131.0`（PowerShell 默认找到 npm 版）；在 `Get-Command codex -All` 返回的桌面应用资源目录中直接执行 `codex.exe --version` 得到 `0.171.0-alpha.13`。`python --version` 为 `3.12.10`。前者明确缺少插件需要的 hooks，后者是预发布构建，文档列出的正式版区间未单列该构建。

### Gaps
- 没有安装插件、运行桌面 UI 集成测试或修改配置，因此没有本机兼容性或节省实测结果。

## 默认行为与数据边界

### Takeaway
当前分发版的仓库经验学习默认关，工具裁剪默认会自动应用。Codex 裁剪限于文档列出的三组能力；插件仍会为判断循环调用宿主模型。

### Cited Findings
- 想要论文中用到的经验学习须显式启用 `microskills=on`，或选择不调用模型的 `envfacts`。裁剪可设为 `toolprune=propose` 只生成待审批的建议。 [设置](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#settings)
- Codex 裁剪对象是 `collaboration`、`goals`、`image_media`，不裁网页、提问、内置技能。会向受信任项目的 `.codex/config.toml` 写入设置，已被 Git 跟踪的该配置只给提议；`toolprune restore` 可恢复。 [Codex 文档](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#codex)
- 学到的信息保存在本机 `~/.tokeneconomizer`。按作者说明，辅助模型调用不发送文件正文或用户原始提示词，但会经现有 CLI 和账号处理摘要，可含截短命令、编辑文件名和错误特征；`status` 会报告辅助调用开销。 [数据范围与开销](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#model-calls-and-api-keys)

### Inferences
- 当前用户项目如果偶尔才用协作或图像，先以单仓提议模式观察更合适。单凭启用插件，不能推断众多 MCP 的描述都会被裁掉。

### Gaps
- 按项目文档描述数据处理，未审计所有源码、发包流量或宿主侧数据留存。

## 如何评估自己是否受益

### Takeaway
在经常回访的仓库，按相同模型、推理强度和验收规则比较完成同类任务的累计成本与通过率，并把刚开始学习的任务计入总账。

### Cited Findings
- `toolprune measure` 在 Codex 可在不调用模型的条件下对比工具定义变化。`status` 报告实际会话成本及插件开销。前者衡量上下文变化，后者只记录跑过的会话，未跑的同一任务无记录。 [Codex 文档](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#codex) [模型调用](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#model-calls-and-api-keys)

### Inferences
- 本机收益可对照试验：固定同一批历史问题、每题同一起始提交和单次验收测试，在插件关闭/开启的相互隔离环境依次跑相同任务流，记录每组成败、重试和全部任务合计的缓存计价成本，含插件额外调用。按订阅付费时另外观察自己实际关心的额度消耗；论文的美元估算无法直接换算成每月订阅折扣。

### Gaps
- 本次只做调研与版本检查，未消耗额外额度跑上述 A/B。
