# TokenEconomizer 怎样帮 Codex 少走弯路

你听到的很可能是 **TokenEconomizer**，由加州大学伯克利分校和微软研究人员合作开发的开源编码助手插件。它针对的是一种常见浪费：每次重新打开同一个代码仓库，助手都花几轮摸索怎么运行测试，或反复尝试已经失败的命令。作者在两个 Codex 配置中测得，**平均完成一项任务的模型用量成本下降约四分之一**。这使它值得经常回到同一项目的人关注。对你而言，有两个条件会直接影响结果：发布版默认关闭跨会话经验学习，你电脑上 PowerShell 默认调用的 Codex CLI 也低于插件要求。[作者项目页](https://tokeneconomizer.github.io/) · [论文表 1](https://arxiv.org/html/2610.22732v1#S4.T1) · [插件设置与支持版本](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/README.md)

## 一条测试经验，让同一个修复从 15 轮降到 11 轮

论文举了一个 SymPy 的例子。助手修完代码后先调用 pytest，发现环境没装，又试了另一个入口，只得到警告。最后才找到项目自带的 `sympy.test(...)`。积累仓库经验后，助手一开始便选对了入口。**两次都得到 72 个测试通过、2 个预期失败，完成整个任务所用的交互从 15 轮减到 11 轮。** 这也是容易理解的一种收益：后续会话可直接使用前面已经付过探索成本的知识。[论文附录中的原始案例](https://arxiv.org/html/2610.22732v1#A9.SS1)

| 机制 | 发布版默认 | 在 Codex 里具体做什么 |
| --- | --- | --- |
| 跨会话经验（micro-skills） | 关闭 | 开启后，从多个会话里识别反复成立的仓库经验，在新会话开头注入短提示。后续证据推翻旧经验时可以撤下。 |
| 工具裁剪（tool pruning） | 开启 | 根据使用历史，后续会话可省去长期不用的子代理协作、目标管理或图像能力包及其说明。Codex 的裁剪粒度是能力包，无法据此逐个移除 MCP 工具。 |
| 失败循环提醒（loop guard） | 开启 | 遇到重复失败，请模型判断助手是否卡住，必要时提示换一种做法。若仍然卡住，日常插件把停止决定留给用户。 |

论文里的控制器可以结束持续失败的回合，安装版只给提醒。因此，即使用同一个模型，照默认设置安装后，运行方式也与论文实验有差别。插件把仓库经验保存在本机，辅助模型调用走现有助手账号，会处理可能包含截短命令、文件名和错误特征的摘要，其用量也有成本。[插件设置](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/README.md#settings) · [Codex 裁剪范围](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#codex) · [辅助模型调用说明](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#model-calls-and-api-keys) · [论文中的失败干预](https://arxiv.org/html/2610.22732v1#S3.SS3)

## 作者测出的“四分之一”怎么算

研究团队取了 SWE-Bench 中 **6 个仓库的 277 个问题**，在每个仓库里按时间顺序执行，比较相同高推理强度下的表现，每种配置跑三个随机种子。成本按未缓存输入、缓存读取及输出各自的价格加权，并计入插件自身的模型调用。一次通过率衡量助手第一次作答就通过官方验收的任务比例。[实验方法与结果](https://arxiv.org/html/2610.22732v1#S4) · [计费口径](https://arxiv.org/html/2610.22732v1#A5)

| 作者测试的配置 | 平均任务成本变化 | 一次通过率变化 |
| --- | ---: | ---: |
| Codex · GPT-5.6 Terra | −24.7% | 73.8% → 74.7% |
| Codex · GPT-5.6 Sol | −26.1% | 80.1% → 81.7% |
| Claude Code · Opus 4.8 | −30.9% | 74.0% → 73.0% |

两个 Codex 配置都更省，一次通过率也略高。宣传中容易被记住的 **30.9%** 来自表中 Opus 配置，同时付出了通过率下降 1 个百分点的代价。在另一组连续网站开发任务中，Codex 的平均降幅缩到 **16.0%**。任务类型会影响收益，这些数字也无法直接换算成订阅月费折扣、额度延长时间或原始 token 数量。本次核对的是作者的实验，没有本机对照数据。[SWE-Bench 完整结果](https://arxiv.org/html/2610.22732v1#S4.T1) · [Web-Bench 结果](https://arxiv.org/html/2610.22732v1#S4.T2)

## 你这台 Windows 电脑，先看实际启动的是哪个 Codex

截至 2026 年 11 月 25 日，本机只读检查显示，PowerShell 执行 `codex --version` 返回 **0.131.0**，早于能运行插件 hooks 的 0.141.0。桌面应用自带另一份可执行文件，版本为 **0.171.0-alpha.13**；官方列出的已测正式版范围为 0.153.1 至 0.171.0，桌面内置的这个预发布版本没有单列验证。**原生 Windows 有官方接入方式**，本机 Python 3.12.10 也满足 3.10 以上的要求。本次仅检查版本，未安装插件或改动配置。[官方版本表](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/README.md#supported-versions) · [Windows 与 Codex 使用说明](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#codex)

如果要判断它对 AokanaLab 值不值得用，我会先挑一批已经完成、能用测试验收的历史问题。用受支持的 CLI，固定模型和推理强度，两组从相同的代码版本分别按相同顺序重做这些题。开启插件的一组从空的学习记录起步，把最初几次学习开销也算进去，同时记下每组**总用量成本、通过题数和重试次数**。如果特别想验证 SymPy 案例那样的收益，要显式开启 `microskills=on`。偶尔会用到协作或图像包，可以先设 `toolprune=propose` 查看它建议裁掉什么。这样最终能回答的是你实际关心的问题：在自己的开发流程里，通过同一批验收到底能省多少。[插件配置说明](https://github.com/microsoft/TokenEconomizer/blob/747b8016538c13da7ba9d455b89e5e6595bf5294/plugin/README.md#settings)
