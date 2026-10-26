# CS Deep Research：下一步（平台化）宣传片

**一句话结论：** 一支约 92 秒、全英文的宣传片，讲 CS Deep Research 的下一步：从"一次只能研究一个问题的 agent"变成一个平台，在人的参与下训练小模型，让每一轮研究都比上一轮更深。主角是新设计的吉祥物：一只戴头灯的深海小章鱼。

**现状：** 草稿。画面、角色和配乐都由代码生成；所有数字（2.8M、5,000、300、94% 等）都是占位示意。

## 吉祥物

`output/mascot-concept.png` 是形象设定图，包括主形象、四种表情、128/64/32 px 的单色标志、作为"小模型"的小鱼，以及配色。

- **为什么是章鱼：** "Deep" 对应深海；八条手臂对应同时调用多个工具、分出多个 subagent 并行工作；章鱼本身也以聪明、会解决问题著称。
- **头灯：** 在黑暗的深海里照亮东西，也就是"找到洞见"。
- **大眼睛：** 缩小到 32 px 也能认出来。DeepSeek 鲸鱼标志被公认的一个缺点是缩小后眼睛看不见，这里特意避开了。
- **小鱼：** 平台训练出来的小模型，成群结队，每天游过全部对话。

## 结构

每段时长都是 2 秒的整数倍，对齐 120 BPM 的小节。画面越往后潜得越深，背景越来越暗。

| 时间 | 段落 | 画面 |
|---|---|---|
| 0–6s | Today | *Today, our agent researches one question at a time.* 章鱼拿着放大镜读一个问题 |
| 6–14s | The limit | *But every question starts from scratch.* 对话气泡堆满屏幕，只读到 2,140 / 2.8M；*Next question? Start over.* |
| 14–22s | Title | **NEXT** · **CS DEEP RESEARCH PLATFORM** · *Teaching small models, with people in the loop.* |
| 22–28s | 1 DISCOVER | 头灯照到贝壳，打开后是一颗发光的珍珠：*Premature delivery scans* |
| 28–36s | 2 LABEL | agent 起草信号定义，几千条样本飞速标注成一摞 |
| 36–46s | 3 REVIEW | 三位复核员逐条打勾或打叉，定义被修正（200 m → 150 m），形成 300 条的金标准集 |
| 46–54s | 4 TRAIN | 进度环填满，一群小鱼成形；*Agrees with reviewers 94% of the time*；没把握的交给 agent |
| 54–62s | 5 RUN | 鱼群游过全部对话流，每条都打上标签：*Tagged today: 2,847,193* |
| 62–68s | 6 REUSE | 新信号 `premature_scan_rate` 变成工具，扣进章鱼的工具腰带 |
| 68–80s | Loop | 飞轮 Discover → Label → Review → Train → Run 转动，章鱼下潜，深度计从 200 m 到 4,000 m |
| 80–92s | Finale | *People set the bar. Small models do the reading. The agent goes deeper.* → **CS DEEP RESEARCH PLATFORM** · *Coming next.* |

## 规则

- **画面上只出现英文。**
- 数字都是示意，正式使用前要换成真实或脱敏后的数据。

## 如何复现

依赖：Python 3.12、Pillow、numpy、scipy，以及 ffmpeg（`pip install imageio-ffmpeg` 自带）。字体：Segoe UI（含 Black Italic、Semibold）、Cascadia Mono，都是 Windows 自带。

```bash
python sheet.py output/mascot-concept.png          # 形象设定图
mkdir -p previews && cd previews
python ../render.py stills 16.5 26.8 41.5 73.0     # 关键帧
python ../render.py video <ffmpeg绝对路径> silent.mp4   # 渲染画面，约 15 分钟
python ../music.py ../score.wav                     # 合成配乐，约 10 秒
<ffmpeg> -i silent.mp4 -i ../score.wav -map 0:v -map 1:a -c:v copy \
  -af "loudnorm=I=-15:TP=-1.5:LRA=11,alimiter=limit=0.84" -ar 48000 -c:a aac -b:a 192k \
  -shortest -movflags +faststart ../output/cs-deep-research-next.mp4
```

- `engine.py`：画布（支持真正的透明混合）、缓动、带描边的文字、气泡、标签等通用组件。
- `mascot.py`：章鱼、小鱼、复核员三种角色。
- `render.py`：各段画面，以及深海背景（会随深度变暗）。
- `music.py`：乐器、音效和编排；按场景名读取 `render.py` 里每段的起止时间。
