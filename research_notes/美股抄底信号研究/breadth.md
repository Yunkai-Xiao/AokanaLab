# 市场广度、波动率和资金行为

## 市场下跌有没有扩散，是否出现广度企稳？

### Takeaway

以 2026 年 11 月 19 日最近一个完整交易日为准，抛售已扩散至大部分标普 500 成分股，长期广度仍约在半数水平。两个数据回答不同问题，当天近乎普跌，但仍有约一半股票站在各自 200 日均线上。

### Cited Findings

- 11 月 19 日标普 500 收于 7,175.83，跌约 2.02%，较上月收盘纪录低 8.2%，成分股超过九成下跌。罗素 2000 同日跌约 2.18%。[Associated Press](https://apnews.com/article/wall-street-stocks-dow-nasdaq-2f178054aea79d282e5ccf8d62f26a28)
- 标普 500 等权价格指数 11 月 19 日收于 8,566.99，跌 1.77%，仅比市值加权标普 500 好约 0.25 个百分点。等权指数包括相同成分，按季度重调至每家公司约 0.2%。[S&P DJI 11 月 19 日指数数据](https://www.spglobal.com/spdji/jp/indices/equity/sp-500-equal-weight-index/) [S&P DJI 等权方法](https://www.spglobal.com/spdji/en/indices/equity/sp-500-equal-weight-index/)
- FINZR 纳入有当日价格的 474 只成分股，39 涨、434 跌、1 平，200 日均线以上为 252/472（53%），50 日以上为 232/474（49%）。ChartRow 用另一覆盖口径，为 243/497（49%）高于 200 日均线。这两套覆盖有差异，使用“约一半”合适。ChartRow FAQ 同时混合盘中涨跌与收盘均线，引用其明确标注 11 月 19 日的 200 日数据。[FINZR 市场广度](https://finzr.co/market-breadth) [ChartRow 市场广度及方法](https://chartrow.com/sp500/market-breadth)
- IBD 11 月 19 日数据板上的 NYSE 上涨 274、下跌 1,941、持平 49（该发布的覆盖）。ScreenerCharts 更广的美股普通股样本 986 涨、4,625 跌，31% 在 200 日均线以上。不同市场、不同股票范围，数字不能与标普成分直接拼接。[IBD 11 月 19 日市场指标](https://www.investors.com/wp-content/uploads/2026/11/DailyGMI_111926.pdf) [ScreenerCharts 美股广度历史](https://screenercharts.com/us/market-breadth)

### Inferences

- 科技大市值权重对指数重要，但等权和小盘都明显下跌，压力已超出几只 AI 权重股。单日九成下跌显示压力，不足以确认最后一轮卖盘。判断加仓时可观察上涨家数在多个完整交易日是否超过下跌家数，并看同一数据源的 50/200 日覆盖率和新低数有没有改善。不要把这些当成经回测的硬门槛。

### Gaps

- 未核实纽约证券交易所一手公开涨跌家数时间序列，也未对广度进行历史择时回测。11 月 20 日上午盘中数据未与完整收盘直接比较。

## 期权波动率、投资者情绪和实际资金行为显示什么？

### Takeaway

近端期权保护需求明显增加。散户调查的看跌占比高于历史常态，但较上周下降，实际股票配置和基金资金流未显示在最近一轮完整数据覆盖期内广泛撤资。

### Cited Findings

- 11 月 19 日 VIX 收盘 28.44，此前 11 月 18 日 24.56，11 月 13 日 19.30。3 个月标普 500 隐含波动率同日 27.03，此前 11 月 13 日 20.62。近端减远端为 +1.41 点，11 月 13 日为 -1.32 点。VIX 反映期权隐含未来 30 天波动幅度，和方向不同。[FRED/Cboe VIX](https://fred.stlouisfed.org/series/VIXCLS) [FRED/Cboe 3 个月波动率](https://fred.stlouisfed.org/series/VXVCLS)
- Cboe 11 月 19 日期货日结算 12 月合约 24.5357，1 月 23.989，2 月 23.7349，同样显示近月高于远月。Cboe 的 2022 年研究指出倒挂反映近期风险和对冲成本加重，且随后的股市方向不一致；其当时分析自 2010 年期货曲线倒挂低于 20% 的时间。作为波动规模参照，2024 年 8 月 5 日 VIX 收 38.57，2025 年 4 月 8 日 52.33，2020 年 3 月 16 日 82.69。参照为收盘样本，不代表底部需要某个 VIX 数值。[Cboe VIX 期货结算](https://www.cboe.com/markets/us/futures/market-statistics/settlement/futures/daily/) [Cboe 期货曲线分析](https://www.cboe.com/insights/posts/inside-volatility-trading-is-vix-backwardation-necessarily-a-sign-of-a-future-down-market/) [FRED/Cboe VIX 历史表](https://fred.stlouisfed.org/data/VIXCLS)
- 11 月 19 日 AAII 周报，未来六个月看跌 42.2%，高于历史均值 31.5%，但较上周 51.4% 回落 9.2 个百分点。看涨 33.3%（历史 37.5%），多空差 -8.9 个百分点（历史 +6.5 个百分点），看跌已经连续 41 周高于均值。AAII 认为 42.2% 异常偏高；2013 年研究所用的超常看跌即超过两倍历史标准差阈值 50.8%，用作旧样本参照，不能假定其仍是当下精确阈值。[AAII 11 月 19 日周报](https://www.aaii.com/latest/article/571354-aaii-sentiment-survey-pessimism-backtracks) [AAII 2013 年回顾](https://www.aaii.com/journal/article/is-the-aaii-sentiment-survey-a-contrarian-indicator)
- AAII 的 2021 年复盘用一个标准差以上的“异常看跌”定义。六个月后，标普 500 平均价格回报 +5.6%、中位数 +6.5%，全样本 +4.6% 和 +5.3%。十二个月后，平均 +8.1%、中位数 +12.5%，全样本 +9.2% 和 +10.9%。研究每周取样，因此前瞻回报窗口重叠。一般偏悲观的信号相对基准并不强，也不能定位底部时点。[AAII 2021 年回顾](https://www.aaii.com/investor-update/article/13404-pessimism-was-high-in-2020-but-investors-stayed-with-stocks) [AAII 2013 年研究方法](https://www.aaii.com/journal/article/is-the-aaii-sentiment-survey-a-contrarian-indicator)
- AAII 10 月资产配置调查在 11 月 2 日公布。受访者股票和股票基金占 70.1%，环比 -1.7 个百分点，仍连续 48 个月高于历史平均 62.0%；现金 13.3%，低于历史 22.0%。这是 11 月抛售之前的散户调查样本，不代表当前全市场持仓。[AAII 10 月资产配置](https://www.aaii.com/latest/article/561341-october-aaii-asset-allocation-survey-bond-allocations-rise)
- 11 月 18 日发布的 ICI 一手数据估计，截至 11 月 11 日当周美国国内股票共同基金和 ETF 合计净流入 315.05 亿美元，前一周 119.13 亿美元。更新的路透 11 月 20 日上午转述 LSEG Lipper 数据，截至 11 月 18 日当周美国股票基金净流入 457.1 亿美元，连续三周净流入，最大单周自 9 月 23 日以来。同期大盘基金净流入 317 亿美元，科技基金净流入 103 亿美元，中盘和小盘基金净流出。两家口径不同，不宜在同一序列直接比较，均不含 11 月 19 日大跌后的资金流。[ICI 合并资金流](https://www.ici.org/research/stats/combined_flows) [Reuters 引用 LSEG Lipper 当周资金流](https://www.investing.com/news/stock-market-news/us-equity-funds-draw-inflows-for-a-third-straight-week-5041601)
- Schwab 客户 10 月末保证金借款余额 1967 亿美元，创该经纪商纪录，较 2025 年末 +75%；这是单一经纪商且数据滞后，不能据此推断 11 月 19 日有或没有强制平仓。[Schwab 11 月 13 日月报](https://pressroom.aboutschwab.com/press-releases/press-release/2026/Schwab-Reports-Monthly-Activity-Highlights-522f3351b/default.aspx)

### Inferences

- 当前信号是近端保护变贵，当前资讯不充分支持“抛无可抛”。观察 30 天与 3 个月 Cboe 波动率的倒挂是否回落，若同时上涨家数恢复、信用利差稳定，判断企稳的依据会更多。VIX 下降自身可能仅反映事件落地。
- 股基仍有净申购提供需求侧线索，尤其大盘和科技流入集中，难以说明普遍去风险已经完成。调查的担忧与资金配置可不同步，亦不宜以单个样本推全市场状态。

### Gaps

- 缺乏 11 月 19 日大跌后覆盖全市场持仓、机构杠杆或赎回的高频数据。NAAIM 的最新官方读数需要订阅。没有做匹配当前估值、利率、信用条件的波动倒挂回测。 [NAAIM 指数口径和访问方式](https://naaim.org/programs/naaim-exposure-index/faqs/)
