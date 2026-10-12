# CS Deep Research 宣传片样片

**一句话结论：** 一支约 90 秒的英文宣传片样片，用"解决过的难题"讲 CS Deep Research，语气克制（"轻舟已过万重山"的意思：难的部分已经过去，平静地讲出来）。

**现状：** 草稿。画面和配乐都由代码生成；所有数字、数据源名称和报告内容都是占位示意。

## 产出物

- `output/cs-deep-research-teaser.mp4`：1920×1080、30fps、89 秒，带配乐（−16 LUFS）
- 配乐：合成的钢琴加 pad，D 大调，对齐每个画面切换点。单独的音轨不入库，用 `python music.py score.wav` 约 3 秒即可重新生成。

## 结构

| 时间 | 段落 | 画面 |
|---|---|---|
| 0–5s | 开场 | *Every customer conversation holds an answer.* |
| 5–12s | 01 Transcripts | *No one can read millions of conversations.* 消费者原话滚动，联络量计数 |
| 12–24s | 02 Signals | 一通联络被标出 CRC、RC、Signal，再放大到本周全量 RC 排名 |
| 24–34s | 03 MCP | agent 连接 8 个数据源，下方显示调用记录 |
| 34–44s | 04 Subagents | 加载 skill，4 个 subagent 并行，steering 纠偏，汇合到 synthesis |
| 44–56s | 全景 | *It took many pieces to make it feel simple.* Inputs → Signals → Agent → Report → Decisions |
| 56–71s | 报告 | 一页报告：发现、趋势图、证据、建议 |
| 71–79s | 决策 | Q4 优先级重新排序，*informed by CS Deep Research* |
| 79–89s | 结尾 | *These were all hard problems, once.* → **CS Deep Research** |

示例故事线（虚构）：消费者反馈"显示已送达但没收到" → RC：Premature delivery scan → MCP 查到 GPS 不匹配的签收扫描集中在 3 个站点、第 6 周有路线调整 → 报告建议在这 3 个站点加送达拍照核验 → Q4 优先级调整。

## 待办 / 未解决的问题

- [ ] 确认 CRC / RC 标签的内部定义和写法
- [ ] 换成真实（或脱敏后的近似）数字和真实案例
- [ ] MCP 数据源名称：用通用名称还是真实系统名，取决于观众范围
- [ ] 正式对外前换成曲库里的真实钢琴配乐；合成配乐只适合当样片和情绪参考
- [ ] 品牌字体和颜色（目前用 Segoe UI 和一个淡蓝色强调色）

## 如何复现

依赖：Python 3.12、Pillow、numpy，以及 ffmpeg（可以用 `pip install imageio-ffmpeg`，它自带一个 ffmpeg 可执行文件）。字体使用 Windows 自带的 Segoe UI 和 Cascadia Mono。

```bash
mkdir -p previews && cd previews
python ../render.py stills 23.0 33.5 69.5          # 导出几张关键帧检查
python ../render.py video <ffmpeg绝对路径> silent.mp4   # 渲染画面，约 1.5 分钟
python ../music.py score.wav                        # 合成配乐，约 3 秒
<ffmpeg> -i silent.mp4 -i score.wav -map 0:v -map 1:a -c:v copy \
  -af "loudnorm=I=-16:TP=-1.5:LRA=11" -ar 48000 -c:a aac -b:a 192k \
  -shortest -movflags +faststart ../output/cs-deep-research-teaser.mp4
```

- 画面的时间轴在 `render.py` 底部的 `SCENES` 里。`music.py` 直接从这里读取每段的边界，改了时长后重新跑一遍配乐就能对齐；只有段落内部的音符点位（相对每段开头的秒数）需要手动跟着调。
- 每段的停留时长按阅读量设定：所有内容出现后至少留 4–6 秒再淡出。
- 文案和示例数据都直接写在各个 `scene_*` 函数里。
