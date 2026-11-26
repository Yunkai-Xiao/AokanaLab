# TokenEconomizer 的工作方式

## 这个名字对应什么

### Takeaway
按名字和使用场景，最匹配的是 UC Berkeley、Microsoft Research、Microsoft Security 合作的开源编码助手插件。它按仓库和助手积累经验，通过助手已有的提示、工具配置和事件接口减少后续工作。 [作者项目页](https://tokeneconomizer.github.io/) [官方代码](https://github.com/microsoft/TokenEconomizer)

### Cited Findings
- 论文公开于 2026 年 10 月，实验正文和附录给出方法、成本口径和示例。项目采用 MIT 许可。 [论文](https://arxiv.org/abs/2610.22732) [许可证](https://github.com/microsoft/TokenEconomizer/blob/main/LICENSE)
- 三种机制分别减少重新探索项目的回合、反复携带无用工具说明的上下文、反复执行失败操作的回合。 [方法](https://tokeneconomizer.github.io/#method)

### Inferences
- 在任务集中于某个仓库且会另开多个会话时，更容易让同一条经验帮上忙。 [论文与实验范围](https://arxiv.org/abs/2610.22732)

### Gaps
- 用户未给出处，无法确认其听说的一定是这个同名项目。

## 哪些机制开箱生效

### Takeaway
工具裁剪和失败循环提醒默认开启；最容易被当作卖点的仓库经验（micro-skills）默认关闭。作者解释，归纳经验需要额外模型调用，而收益取决于仓库与工作类型。 [官方设置](https://github.com/microsoft/TokenEconomizer#settings)

### Cited Findings
- 开启微技能后，插件既从反复出现的失败里学习，也默认每 3 个会话调用模型提议经验。一般要有 3 个会话确认，后续会话开头才会看到短提示，若被后续证据推翻可撤下。`microskills=envfacts` 仅从重复失败学习，可省去归纳模型调用。 [README](https://github.com/microsoft/TokenEconomizer#settings)
- 作者的 SymPy 实例中，默认运行先遇到 pytest 未安装，又尝试一个只出警告、没有跑到测试的入口，之后才找到项目自带的 `sympy.test(...)`。有了经验后，助手直接调用后者。两组都得到 72 个通过、2 个预期失败，全任务从 15 轮降到 11 轮。该案例出自论文实验。 [论文附录 I.1](https://arxiv.org/html/2610.22732v1#A9.SS1)
- 工具裁剪通常需要至少 2 个会话合计 10 条提示都未使用，或连续 5 个会话未使用；核心工具有保护，部分能力门槛更高。可以设为 `toolprune=propose` 让插件仅列出建议，或使用 `toolprune restore` 恢复。 [插件手册](https://github.com/microsoft/TokenEconomizer/blob/main/plugin/README.md#what-to-expect)
- 失败干预会先积累正常完成回合的样本，遇到反复失败时可以让模型检查近期操作，默认在一个用户回合内最多提醒一次换路，仍卡住就提示人手动停止。论文实验有自动停止机制，日常插件由人决定，因此两者成本不可直接等同。 [日常插件](https://github.com/microsoft/TokenEconomizer#when-a-turn-gets-stuck) [论文方法](https://tokeneconomizer.github.io/#method)
- 仓库级状态保存在本机 `~/.tokeneconomizer`。默认需要的辅助模型调用走原助手账号，报告纳入其成本；本地落盘与模型调用处理摘要是两个环节。 [插件模型调用说明](https://github.com/microsoft/TokenEconomizer/blob/main/plugin/README.md#model-calls-and-api-keys)

### Inferences
- 对已有详尽 AGENTS.md 的仓库，长期维持的项目规范可继续手写，插件还能检验人没提前写下的环境细节是否常出现。本文未在 AokanaLab 内安装并验证。 [公开运行案例](https://arxiv.org/html/2610.22732v1#A9.SS1)

### Gaps
- 无法从公开实验得出同一用户的真实节省比例。

## Codex 会裁掉哪些工具

### Takeaway
Codex 针对一组能力，Claude Code 针对单个工具，Copilot CLI 针对整台 MCP 服务。项目按助手和仓库学习，工具列表多并不代表每个已安装工具都可裁剪。 [宿主差异](https://github.com/microsoft/TokenEconomizer#what-it-does-on-each-agent)

### Cited Findings
- Codex 的可裁剪项包括子代理协作、goals 和图像，项目设置写到 `.codex/config.toml`。用过一次的包会保留，网页访问、向用户提问和内置 skills 受保护。如果项目已跟踪这份配置，插件只提出建议。 [Codex 手册](https://github.com/microsoft/TokenEconomizer/blob/main/plugin/README.md#codex) [工具裁剪实现](https://github.com/microsoft/TokenEconomizer/blob/main/tokeneconomizer/toolprune/README.md)
- Claude Code 将单项规则写到 `.claude/settings.local.json`，Copilot CLI 将 MCP 服务规则写到 `.github/copilot/settings.local.json`，Pi 不裁剪工具。 [宿主差异](https://github.com/microsoft/TokenEconomizer#what-it-does-on-each-agent)

### Inferences
- 对偶尔才调用图像或子代理的 Codex 用户，单仓试用时，先查看建议及其证据更容易判断是否想采用这些取舍。 [Codex 手册](https://github.com/microsoft/TokenEconomizer/blob/main/plugin/README.md#codex)

### Gaps
- 引用的跨宿主验证主要是 CLI；这些结论本身不能证明当前 Codex 桌面会话的相同效果。
