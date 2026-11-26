# TokenEconomizer 实验依据

## 作者怎么衡量节省

### Takeaway

论文衡量每项任务的平均模型使用成本，保留默认高推理强度，同时计算优化器自身开销。[论文第 4 节和附录 E](https://arxiv.org/html/2610.22732v1#S4)

### Cited Findings

- SWE-Bench 主实验取六个仓库的 277 项问题，按各自基准提交的先后顺序执行，五种代理和模型组合分别运行三个随机种子。所选题混合 Verified 与 full split，不能称为 277 道全部来自 Verified。一次通过率采用官方判分。[论文第 4 节及附录 D](https://arxiv.org/html/2610.22732v1#S4)
- 未缓存输入、缓存读取、输出分别按对应价格加权。控制器的额外模型调用也归到相应任务，包括提炼经验、评估工具、识别卡住以及撰写引导。[附录 E](https://arxiv.org/html/2610.22732v1#A5)

### Inferences

- 用量价格和订阅配额的换算口径不同，论文数字不能直接换算成个人月费、额度增幅或原始 token 数量。[附录 E](https://arxiv.org/html/2610.22732v1#A5)

### Gaps

- 本次没有在用户设备上跑成本对照，也没有核验第三方复现实验。

## 成本和一次通过率分别怎样变化

### Takeaway

两个 Codex 配置的平均成本各降约四分之一，一次通过率均小幅上升。五种配置均有节省，质量变化方向有别。[论文表 1](https://arxiv.org/html/2610.22732v1#S4.T1)

### Cited Findings

- Codex GPT-5.6 Terra 节省 24.7%（三次种子的标准差 1.2 个百分点），一次通过率 73.8% → 74.7%。Codex GPT-5.6 Sol 节省 26.1%（标准差 2.1 个百分点），通过率 80.1% → 81.7%。[论文表 1](https://arxiv.org/html/2610.22732v1#S4.T1)
- Claude Code Sonnet 5 节省 23.6%，74.7% → 76.0%；Claude Code Opus 4.8 节省 30.9%，74.0% → 73.0%；Copilot CLI Sonnet 5 节省 18.4%，75.0% → 77.6%。[论文表 1](https://arxiv.org/html/2610.22732v1#S4.T1)
- 6 个仓库与 5 套配置形成的 30 组比较，平均成本全部下降，降幅 5.2%–40.1%。各仓库到第六个任务累计成本均已低于基线，这一回本图专指两个 Claude Code 配置的平均；六个仓库中五个起初更贵。[论文图 5](https://arxiv.org/html/2610.22732v1#S4.F5)
- 换到连续网站开发任务，Codex 平均成本降幅缩至 16.0%，两次尝试内通过率（Pass@2）64.0% → 66.5%。[论文表 2](https://arxiv.org/html/2610.22732v1#S4.T2)

### Inferences

- 这些数字支持“在受测配置中降低平均成本”，小的通过率波动不足以承诺成功率一定提高。[论文表 1](https://arxiv.org/html/2610.22732v1#S4.T1)

### Gaps

- 本轮检索的主证据是同一作者团队的开源研究与预印本，未得到用户当前模型和项目的直接测量。[论文](https://arxiv.org/abs/2610.22732)

## 向真实项目外推有哪些限制

### Takeaway

论文协议和日常交互式插件存在差异。作者对复现开放了实验代码，并明确指出实验任务流由同仓库相互独立的问题组成。[论文局限](https://arxiv.org/html/2610.22732v1#S6) [项目仓库](https://github.com/microsoft/TokenEconomizer#reproducing-the-experiments)

### Cited Findings

- 实验控制器在重复失败等条件满足时能强制停止，供用户安装的插件只建议停止，由用户决定。实际节省可能因此不同。[论文第 3.3 节](https://arxiv.org/html/2610.22732v1#S3.SS3) [插件说明](https://github.com/microsoft/TokenEconomizer)
- 研究者列出三种可能失误：旧经验已经失效、偶尔需要的工具被裁剪，以及困难但正在取得进展的任务被误判卡住。[局限性](https://arxiv.org/html/2610.22732v1#S6)
- Web-Bench 的 5 个项目为方便比较连续任务而挑选，并排除了默认执行很早即失败的项目，因而并非随机覆盖整个基准。[附录 D](https://arxiv.org/html/2610.22732v1#A4)

### Inferences

- 对于反复维护同一项目的用户，采用同一模型、推理强度、工具集及验收标准，按可比较任务组同时记录加权用量与通过率，会比查看某次会话总 token 更能判断价值。[论文方法](https://arxiv.org/html/2610.22732v1#S4)

### Gaps

- 本轮材料中没有用户长期、跨项目日常会话的对照数据。[论文局限](https://arxiv.org/html/2610.22732v1#S6)
