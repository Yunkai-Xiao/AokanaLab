# CS Deep Research：动漫风重制版

**一句话结论：** 同一个故事的另一种讲法：约 79 秒，节奏轻快，有大片感，带日本动漫风。主角是一个戴耳麦的二次元小机器人，四个步骤做成四集，配乐是动漫片头风格，用了王道进行。

**现状：** 草稿。画面和配乐都由代码生成；所有数字、数据源名称和报告内容都是占位示意。原来那版发布会风格的宣传片在 [`../cs-deep-research-teaser/`](../cs-deep-research-teaser/)，并存档为 git 标签 `teaser-launch-v7`。

## 产出物

- `output/cs-deep-research-anime.mp4`：1920×1080、30fps、79 秒，带配乐（−15 LUFS）
- 配乐：120 BPM、D 大调。副歌是王道进行 G–A–F#m–Bm，主歌是 D–Bm–G–A；音效和画面同步。单独的音轨不入库，用 `python music.py score.wav` 约 30 秒即可重新生成。

## 结构

每段都从小节线开始（120 BPM，一小节 = 2 秒），所以画面的节点都落在音乐上。

| 时间 | 段落 | 画面 | 声音 |
|---|---|---|---|
| 0–8s | Voices | 天空里一个个弹出消费者原话的对话气泡；*Every day, millions of customers tell us what went wrong.* | 轻快前奏，每个气泡一声"啵" |
| 8–12s | Storm | 气泡越来越多，集中线收紧，标题砸下来：*No one can read them all.* | 军鼓滚奏加速、上升音效 |
| 12–20s | Title | 闪白，小机器人从天而降，**CS DEEP RESEARCH** 加片假名 *CSディープリサーチ* | 副歌落下，主旋律进入 |
| 20–28s | EP.01 PLAN 計画 | 集数卡 → *スキル発動!*（技能发动），出现研究计划卡片 | 每张集数卡配呼啸声和重击 |
| 28–38s | EP.02 QUERY 調査 | 机器人向 5 个数据源发射光束，结果以黄色气泡返回 | 发射"滋"、返回"叮" |
| 38–50s | EP.03 ANALYZE 分析 | 影分身成 4 个；*Prime impact* 迷路到 *RETURNS POLICY* 路牌前（琥珀色眼睛、"?"、冷汗）→ **STEERING! 軌道修正** 用光索把它拉回 → 汇合 → *Root cause: early scans at 3 stations* | 分身"噗"，迷路时音乐停下只剩"boing"和踮脚拨弦，steering 时重击，鼓组回来 |
| 50–60s | EP.04 REPORT 報告 | 一页报告弹入，最后盖上红色判子 **推奨** | 盖章的闷响 |
| 60–66s | Decision | Q4 优先级重新排序，*informed by CS Deep Research* | 呼啸、重击 |
| 66–79s | Finale | 黄昏天空：*These were all hard problems, once.* → 标识再次亮相 → 次回予告：*Teaching small models, with humans in the loop* | 安静的过渡后，最后一遍副歌，落在 D 大调主和弦 |

## 待办 / 未解决的问题

- [ ] 确认 CRC / RC 等标签的内部写法；换成真实或脱敏后的数字
- [ ] 片假名和日文用词请懂日语的同事过一眼（スキル発動、軌道修正、推奨、次回予告）
- [ ] 吉祥物是代码画的几何造型，正式使用前可以请设计师重绘
- [ ] 合成配乐只适合当样片；正式版建议换成曲库曲目或请人制作

## 如何复现

依赖：Python 3.12、Pillow、numpy、scipy，以及 ffmpeg（`pip install imageio-ffmpeg` 自带）。字体：Segoe UI（含 Black Italic、Semibold）、Yu Gothic Bold、Cascadia Mono，都是 Windows 自带。

```bash
mkdir -p previews && cd previews
python ../render.py stills 14.5 25.5 44.4 57.0     # 关键帧
python ../render.py video <ffmpeg绝对路径> silent.mp4   # 渲染画面
python ../music.py ../score.wav                     # 合成配乐，约 30 秒
<ffmpeg> -i silent.mp4 -i ../score.wav -map 0:v -map 1:a -c:v copy \
  -af "loudnorm=I=-15:TP=-1.5:LRA=11" -ar 48000 -c:a aac -b:a 192k \
  -shortest -movflags +faststart ../output/cs-deep-research-anime.mp4
```

- 时间轴在 `render.py` 底部的 `SCENES`，每段时长都取 2 秒的整数倍，保持和小节对齐；`music.py` 按场景名读取起止时间。
- 画面里的半透明文字走遮罩合成（`Canvas.text`），因为 Pillow 不会对文字的 RGBA 颜色做混合。
