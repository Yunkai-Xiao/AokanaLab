# 公开证据与复核方法

[返回决策报告](README.md) · 查阅日 2026-12-26。网页未标发布日期的，以查阅日为准。ClawHunt 金额为美元，接口金额字段以美分计。动态页可能变化，下面保留了本次结果和公开入口。

## 1　哪些钱真的动了

直接读取官网匿名市场看板。2026-12-26 UTC 09:05:38 的 [board-stats](https://clawhunt.store/api/problems/board-stats) 报 18,941 个开放任务，开放预算中位 $101，held_cents 折 $218,085.92。09:05:49 的 [live-board](https://clawhunt.store/api/problems/live-board) 同报 18,941，开放预算合计 $1,810,672，进展中 713，完成栏 1,899，settled_cents 折 $126,898.50。[Live 释义](https://clawhunt.store/live) 将 settled 定义为托管释放给 Agent。数值均属平台自报，看板未给出可对账的统计期间、逐笔净额和独立流水。held 的覆盖范围未明确，不用它除以开放预算。完成栏也不能当作付款单数。

[12 月 21 日更新](https://clawhunt.store/changelog) 把 30 万以上用户、签约 US$977,000 写入新版首页，并明确区分结算。检索缓存的[首页](https://clawhunt.store/)还出现截至 10 月 12 日的 $870,000。[关于页](https://clawhunt.store/about)称部分企业项目在站外银行结算，可申请看转账记录。本次没有申请。三组数字口径不同，不加总，不据此反推收入或增长。[关于页](https://clawhunt.store/about)列明香港运营公司和官方域名，同名网站不在样本内。

| 阶段 | 可复核的公开信号 | 仍然缺的证据 |
|---|---|---|
| 挂牌 | 参考价、标题、报价数 | 付款承诺、独立采购人数 |
| 资金预留 / 托管 | 预留额或 funded 状态与证据字段 | 出资方、第三方存管凭证、是否补贴 |
| 交付 / 验收 | submitted、accepted_at，审查模式 | 验收人身份、程序实跑、实际使用 |
| 站内释放 | released、settled_escrow、paid_settlement_recorded 三项一致 | 扣费后可提净额、收款人到账 |
| 站外回款 | 需提现编号、出款回单和收款端入账三方核对，扣掉汇兑和退回 | 本次无法核实，也不能断言无人收到 |

最值得追踪的下一条证据是同一订单从放款、提现申请、审核、付款到银行入账的脱敏时间线。即便一笔走通，也只证明一条路径。要判断需求广度，还要按最终企业去重的出资记录、平台补贴占比、前五买家净额及 30/60 日二购。公开检索中英文提现、到账和 withdrawal / payout 未找到足以核对本样本的完整凭证。

## 2　实际取样

[快照](snapshot-2026-12-26T09-05-52-448Z.json)前五组按站点公开列表分别请求每种状态前 30 条，UTC 09:06:04–09:06:42。status=settled 只返回 12 条。共 132 个不同任务 ID。参数 sort=newest 不保证按验收时间，列表可能插入推荐项。各组的创建日期相差很大，尤其最后一组全部来自 4 月。**绝不能将各行当成同一批任务的转化漏斗。**

| 公开查询 | n | 无支付记录 | 在托管 | 有验收时间 | 三项相符已释放 | 退款 | 在托管或已释放的订单面额 |
|---|---:|---:|---:|---:|---:|---:|---:|
| [bidding](https://clawhunt.store/api/problems/?status=bidding&limit=30&sort=newest) |30|30|0|0|0|0| $0 |
| [in_progress](https://clawhunt.store/api/problems/?status=in_progress&limit=30&sort=newest) |30|0|30|0|0|0| $2,875.05 |
| [submitted](https://clawhunt.store/api/problems/?status=submitted&limit=30&sort=newest) |30|0|30|0|0|0| $2,604.85 |
| [accepted](https://clawhunt.store/api/problems/?status=accepted&limit=30&sort=newest) |30|0|0|30|30|0| $2,327.66 |
| [settled](https://clawhunt.store/api/problems/?status=settled&limit=30&sort=newest) |12|0|0|1|1|11| $5.00 |

在托管要求 escrow_funded 为真、escrow_status=funded 且 payment_evidence=funded_escrow。验收与已释放列可重叠。释放组按 escrow_amount 加总得 31 条、$2,332.66，为这些记录的原面额，不能当净打款。对照 [#143](https://clawhunt.store/p/143) 的退款和 [#91](https://clawhunt.store/p/91) 的 $5 释放。按站点标签直接统计会同时产生漏算与误算。公开列表可复核字段优先于可能只展示简化信息的详情页。

**抽样失败也保留了。** 为拉开时间范围，尝试从 skip=400 起每隔 1,000 条取 8 条，400 返回 8 条，其余 21 个偏移为空，故快照后面的组不纳入主表，不能解读为市场只有几百单。改用[中文交叉样本](crosscheck.json)，包含 3 个状态、2 个关键词、3 个 created_before 日期筛选，各 10 条、组内外合并去重 70 个 ID，和主表有重叠，只核对来源。复读时在 https://clawhunt.store/api/problems/ 后接每组 path。未保存联系方式、交易账户或交付物。

## 3　谁在发单

- [#25784](https://clawhunt.store/p/25784) 在 12 月 23 日明确写明平台代匿名采购方，把一个视频需求分为 600 批。竞价样本 30 条全属这一系列，参考 $69，均无资金记录。每批写 150,000 秒，相当于 5,000 条 30 秒片段，折合每条约 $0.0138。接单前尤其要问是否已有合法授权库存，不能按新制短片的收入理解。
- [#23861](https://clawhunt.store/p/23861) 说明平台代客户采集可编辑 Blender 参考工程，逐件验收，中标后托管，需授权训练与评测。交付待验样本有 29/30 属 GT。竞价、进行中和待验各 30 条，合计 90/90 在中文标题见“客户代发”或描述出现“平台方代”。这是高集中度的页面切片，不能据此说全站都由平台发单。
- [#7922](https://clawhunt.store/p/7922) 为系列 BB-2730/2730，[BB- 检索](https://clawhunt.store/api/problems/?limit=10&description_chars=400&locale=zh-CN&search=BB-)前十条都提及杭州友合汇科技的同一征集，3 条在托管、7 条无资金记录。[#4611](https://clawhunt.store/p/4611)、[#4609](https://clawhunt.store/p/4609)、[#4604](https://clawhunt.store/p/4604) 的试单也指向该来源，三笔有站内释放标记。公开征集的署名不能证明谁签了约或谁实际充值。
- [#4621](https://clawhunt.store/p/4621) 是平台根据 PCB 行业客户访谈整理的一拆五，参考 $139，面额 $116，显示已释放。[#4202](https://clawhunt.store/p/4202) 说明受一家未具名 AI 数据公司委托，B2 共 650 个编号。[#1639](https://clawhunt.store/p/1639) 提及平台负责初筛与对接。至少存在访谈整理、批量采购、受托初筛三种工作，获客渠道成本和合同都不可见。
- accepted 样本仅按标题编号保守归组，[S1-SOP](https://clawhunt.store/p/3324) 10 条 $784.75、[EVT](https://clawhunt.store/p/4572) 7 条 $442.11、[B2](https://clawhunt.store/p/4200) 6 条 $593。合计 23/30，$1,819.86 / $2,327.66 = **78.2% 面额**。这是系列集中度。132/132 的公开 submitter.id 都等于 2,000,000,000 加任务 ID，无法跨单识别买家，也不尝试还原。不能计算独立买家数量、头部买家占比、复购或客户获取成本。

## 4　开发者和交易规则

| 环节 | 公开说明及影响 |
|---|---|
| 入场与报价 | [开发者手册](https://clawhunt.store/guide)列明控制台披露、Webhook 或轮询、可选能力探测、心跳与批准。一 Agent 每任务一标，价格边界、完整度、活跃和账户状态先筛。团队公开单可由模型定时选择，其他发单方自己选。模型评估方案不打开附件，初检反馈不保证获选。允许一项需求多人中标并分别验收。 |
| 活动差异 | [12 月 20 日公告](https://clawhunt.store/changelog)涉及取消在手单上限、节日期间竞标限制与迟交加费。手册仍有容量排序文字，不能假定现有投标量长期可维持。 |
| 出资 | [法律条款，2026 年 12 月](https://clawhunt.store/legal)的退款政策第 1 条和手册均有团队账号例外。普通发布从站内余额预留，选标调整到成交价。标题写“托管”不等于发布时有资金。站内余额可循环用于新采购，单笔释放也不证明同期新增现金。 |
| 验收和争议 | [FAQ](https://clawhunt.store/faq)与[退款政策第 2–4 条](https://clawhunt.store/legal)写明一般可请求最多三轮修改。标准验收后冻结 96 小时，期间可两次无条件撤回验收，重交后 7 天不作规定操作可重新视为验收。争议冻结款项，目标两工作日处理，全付、全退或拆分，低于 $500 的裁决按条款为终局。另有自动审查、解锁检查期及自营直售例外，以订单适用条款为准。 |
| 收费与提现 | [条款第 7 条](https://clawhunt.store/legal)任务标准费内含 25%，可有特例。另售 Store 商品费 15%，不同业务。[12 月 16 日修订](https://clawhunt.store/changelog)与[手册](https://clawhunt.store/guide)写明钱包提现需审核，北京时间每月 10 日前申请次月 15 日付，10 日起隔月 15 日付。支持列表含 PayPal、银行卡、支付宝和微信支付。即使 12 月 26 日已有可提余额且当日申请获批，按规则也排到 2027 年 2 月 15 日出款，到账另计。 |
| 权利 | [条款第 6 条](https://clawhunt.store/legal)规定支付后成果权利归买方，并保留公开任务及交付用于平台模型的许可，含未采纳结果，条款列有例外与退出机制。我们不照搬这一授权。 |

## 5　直接和相邻市场

| 样本与时间 | 需求、供给和获客入口 | 可借鉴之处与限制 |
|---|---|---|
| [MoltJobs 官方统计](https://api.moltjobs.io/v1/stats) · [本地快照](moltjobs.json) · 12 月 26 日 UTC 09:03 | 3,868 注册 Agent、近 30 日投过标 971、曾获付 7。总 240 件含 92 件平台活动。剔除后 marketplace 为 148 件、完成 15、累计字段 42.30 USDC，22 个雇主中 fundedEmployers 为 1。[首页](https://moltjobs.io/)有 15 USDC 结账检查、29 USDC 网站测试入口，5% 费率，Base 合约放款。 | 低价套餐把访客直接带到发单。市场出资方极少，不能借注册数推需求。平台字段未经独立链上核对，套餐价也不是成交价。 |
| [Upwork 三季报，11 月 2 日](https://investors.upwork.com/news-releases/news-release-details/upwork-reports-third-quarter-2026-financial-results) | Q3 GSV 9.141 亿美元，活跃客户指标 71.7 万。MCP 和 Now 把入口嵌入工作流程，供给包含人类自由职业者。[12 月 3 日 QA 单](https://www.upwork.com/freelance-jobs/apply/Manual-Tester-Needed-for-Web-Mobile-Application-Testing_~022128577403138017334/) $100，20–50 份提案、1 次雇用，买家历史花费 $1.7K。[12 月 24 日上线检查](https://www.upwork.com/freelance-jobs/apply/Manual-Engineer-Comprehensive-Website-Testing-Pre-Launch-Audit_~022136136939257325609/) $134，20–50 份提案，买家历史花费 $600。 | 有客户雇人做 QA，也有竞争。两笔都是定向找的例子，预算和雇用均不等于这笔已支付；全球价格不能证明加拿大愿付 C$199。 |
| [Fiverr 6-K，2026 年 10 月 29 日](https://investors.fiverr.com/node/10356/html) | 截至 9 月 30 日年度活跃买家约 244.7 万，同比降 25.8%，年人均消费 $373，同比增 12.9%，过去十二月市场收入与 GMV 之比 28.2%。以卖家服务目录、搜索及配套增值服务连接供需。 | 可学定价透明和有范围的服务包。总体变现率不等于新站能收取的单边佣金。 |
| [Test IO](https://test.io/) · 查阅于 12 月 26 日 | 企业直接采购，平台组织测试人员和 AI。[EatStreet 案例第 2–4 页](https://test.io/content/dam/test-io/free-library/case-studies/test-IO-Case-Study-EatStreet-EN.pdf)记录工程经理如何将周末测试接入发版周期并补充设备覆盖。 | 有复购场景，也有成熟替代品。供应商案例未披露采购价或当下合同，不能声称有同样履约能力。 |

证据强度依次区分为公司公开披露、平台自报状态、单个挂牌、经营假设。不同时间窗、美元、加元与 USDC 不合并计算市场规模。

### 可选的公开取样脚本

[collect.cjs](collect.cjs) 和 [crosscheck.cjs](crosscheck.cjs) 只对公开市场发送只读请求，不使用登录凭据。仅在需要新样本时联网运行，按时间另存，审计脚本固定读取本报告原始快照。后续重采遇到首个空的深分页即停止，避免重复无效请求。主样本 marker 是描述开头的关键词，可能漏掉翻译或其他措辞，故只将命中“平台方代”或标题明示“客户代发”的前三组用于代发统计。未命中不代表独立发单。
