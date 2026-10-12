# CS Deep Research 宣传片样片

**一句话结论：** 一支约 112 秒的英文宣传片样片，有发布会的气场（大字号、产品亮相、镜头推近），但语气克制："轻舟已过万重山"，难的部分已经过去，平静地讲出来。

**现状：** 草稿。画面和配乐都由代码生成；所有数字、数据源名称和报告内容都是占位示意。

## 产出物

- `output/cs-deep-research-teaser.mp4`：1920×1080、30fps、111.5 秒，带配乐（−16 LUFS）
- 配乐：合成的钢琴加 pad，D 大调，对齐每个画面切换点；亮相前有上升音效和低沉的落点。单独的音轨不入库，用 `python music.py score.wav` 几秒即可重新生成。

## 结构

| 时间 | 章节 | 段落 | 画面 |
|---|---|---|---|
| 0–6s | 问题 | 开场 | *Every day, millions of customers tell us what went wrong.* |
| 6–13s | | Transcripts | *No one can read them all.* 消费者原话滚动，联络量计数 |
| 13–24.5s | | Signals | *What they say isn't always what they mean.* 一通联络被标出 CRC、RC、Signal，再放大到本周全量 RC 排名 |
| 24.5–33s | 亮相 | Introducing | 上升音效 → 落点：渐变色加扫光的 **CS Deep Research**，背后有光晕；*An AI research agent for every customer conversation.* |
| 33–44.5s | | 全景 | *It took many pieces to make it feel simple.* Inputs → Signals → Agent → Report → Decisions |
| 44.5–54s | How it works | Plan | *First, it makes a plan.* 加载 skill，写出研究问题和 5 步计划 |
| 54–64.5s | | Query | *Next, it finds the evidence.* 每一步计划变成一个 MCP 查询，结果逐个返回并打勾 |
| 64.5–77.5s | | Analyze | *Then, it splits the work and stays on course.* 4 个 subagent 并行；其中一个拐向错误方向（琥珀色，*drifting into returns policy*），停留 2 秒多；steering 出现后线变蓝并弯回正确路径，最后才汇合到 synthesis |
| 77.5–92s | | Report | *Leadership has five minutes. One page is enough.* 一页报告：发现、趋势图、证据、建议 |
| 92–100.5s | 决策 | Decision | *And then, a decision gets made.* Q4 优先级重新排序，*informed by CS Deep Research* |
| 100.5–111.5s | 结尾 | Close | *These were all hard problems, once.* → 标识再次亮相，*Every conversation, understood.* |

**标题配色规则：** 灰色只用于铺垫（顺序词 *First, / Next, / Then, / And then,*，以及 *What they say* 这种表面陈述），白色是重点；没有铺垫和重点之分的句子统一用白色。琥珀色只用于跑偏的 subagent。

How it works 四段顶部有一条贯穿的步骤条（Plan · Query · Analyze · Report），下划线随步骤滑动；这四段共用一次连续的镜头推近，切换时步骤条不会跳动。

示例故事线（虚构）：消费者反馈"显示已送达但没收到" → RC：Premature delivery scan → 计划 5 步 → 查到 GPS 不匹配的签收扫描集中在 3 个站点、第 6 周有路线调整 → subagent 分析，steering 把跑偏的分析拉回范围 → 报告建议在这 3 个站点加送达拍照核验 → Q4 优先级调整。

## 待办 / 未解决的问题

- [ ] 确认 CRC / RC 标签的内部定义和写法
- [ ] 换成真实（或脱敏后的近似）数字和真实案例
- [ ] MCP 数据源和查询名称：用通用名称还是真实系统名，取决于观众范围
- [ ] 正式对外前换成曲库里的真实配乐；合成配乐只适合当样片和情绪参考
- [ ] 品牌字体和颜色（目前用 Segoe UI 和一个淡蓝色强调色，亮相用蓝 → 紫 → 暖色渐变）

## 如何复现

依赖：Python 3.12、Pillow、numpy、scipy，以及 ffmpeg（可以用 `pip install imageio-ffmpeg`，它自带一个 ffmpeg 可执行文件）。字体使用 Windows 自带的 Segoe UI（含 Semibold）和 Cascadia Mono。

```bash
mkdir -p previews && cd previews
python ../render.py stills 29.0 50.5 69.5 71.9     # 导出几张关键帧检查
python ../render.py video <ffmpeg绝对路径> silent.mp4   # 渲染画面，几分钟
python ../music.py score.wav                        # 合成配乐，几秒
<ffmpeg> -i silent.mp4 -i score.wav -map 0:v -map 1:a -c:v copy \
  -af "loudnorm=I=-16:TP=-1.5:LRA=11" -ar 48000 -c:a aac -b:a 192k \
  -shortest -movflags +faststart ../output/cs-deep-research-teaser.mp4
```

- 画面的时间轴在 `render.py` 底部的 `SCENES` 里。`music.py` 按场景名读取每段的起止时间（例如 `at("query", 1.9)`），改了时长后重新跑一遍配乐就能对齐；只有段落内部的音符点位（相对每段开头的秒数）需要跟着动画手动调。
- 每段的停留时长按阅读量设定：所有内容出现后至少留 4–6 秒再淡出。
- 文案和示例数据都直接写在各个 `scene_*` 函数和 `PLAN` / `QUERIES` 里。
