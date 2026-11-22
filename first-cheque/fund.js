(function (root) {
  "use strict";

  const constants = { cash: 160, time: 10, workshopTime: 2, workshopCost: 2 };
  const companies = [
    {
      id: "night", name: "夜航", industry: "零售软件", product: "面包店夜间补货系统",
      founder: "沈禾", role: "创始人 · 前连锁烘焙运营主管",
      pitch: "每天打烊后，我们告诉中央厨房，明早该给每家店送多少面包。我想先陪两家新店上完晚班，再让销售去敲下一扇门。",
      ask: { amount: 52, equity: 15 }, rival: { name: "迅流资本", amount: 60, equity: 14 },
      facts: [{ label: "使用门店", value: "30 家" }, { label: "单店月费", value: "680 元" }, { label: "资金用途", value: "跨店试点" }],
      investigations: [
        { id: "customers", label: "翻阅客户名单", cost: 1, text: "30 家门店里有 24 家属于同一个集团。它的采购总监愿意续约，但希望先看到跨品牌门店的数据。", insight: "sales" },
        { id: "shadow", label: "跟一次关店晚班", cost: 2, text: "店长每天把收银机里的数再抄一遍，小票旁压着一张纸条：谁忙不过来，谁就把盘点留到明早。沈禾留下来帮店员数完最后一架。", insight: "product" }
      ],
      commitments: [
        { id: "pilot", label: "陪团队跑门店", summary: "接手一次产品试点，陪店员完成打烊。", fit: 14 },
        { id: "channel", label: "引荐连锁采购", summary: "牵线第二家连锁，约一次采购会。", fit: 5 },
        { id: "autonomy", label: "团队自主经营", summary: "保留创始团队的产品决策权。", fit: 2 }
      ],
      voice: "我更想要一个愿意跟我们值晚班的人。销售合伙人则希望赶上连锁店的采购季。",
      conversation: { question: "一家连锁愿意演示，老店却约了同晚复盘。你想让我们先去哪边？", options: [
        { id: "lateShift", label: "跟店长复盘，请采购换个时间", approach: "pilot",
          response: "沈禾把晚班地址写给你：我想听店长说说昨天为什么漏报。销售合伙人翻开日历：那我去给采购解释。" },
        { id: "buyer", label: "赴采购约，把老店复盘改到次日晚班", approach: "channel",
          response: "销售合伙人点头：错过这次要再等一季。沈禾也答应了，但请你把次日晚班一并约好，别让老店一直等。" }
      ] },
      growth: [
        { id: "intro", label: "约连锁采购试点", summary: "用自己的人脉约一场试点会，拉进第二个独立客户。", cost: 4, time: 2, tag: "sales", promise: "channel", gain: 10,
          result: "第二家连锁同意三店付费试用，收入不再完全跟着老客户的预算走。", extra: "你拿出客户名单说明集中度，对方决定把三家不同商圈的门店都放进试点。" },
        { id: "delegate", label: "委托实施顾问", summary: "付费请驻店顾问完成培训，把时间留给其他项目。", cost: 7, time: 1, gain: 6,
          result: "实施顾问把交接清单留在各门店，晚班漏交的盘点表少了。" }
      ],
      market: { bid: 1.03, future: 1.19, risk: "老客户的续约带来稳定订阅，第二条销售线决定后续空间。",
        strong: "新连锁的试点扩到整片区域，夜航拿到第二份年度合同。", weak: "老客户把续约预算砍了一成，新的连锁采购仍在审核。",
        outside: "夜航拿到连锁集团的订单，也接受了排他条款，其他品牌的试点暂时搁置。" }
    },
    {
      id: "clear", name: "澄芯", industry: "消费硬件", product: "免工具换芯的家用净水器",
      founder: "梁屿", role: "创始人 · 前家电结构工程师",
      pitch: "师傅上门一次，用户就要请半天假。我们把换滤芯改成徒手操作。经销商愿意摆上货架，我想先守住返修率。",
      ask: { amount: 58, equity: 16 }, rival: { name: "众拓实业", amount: 63, equity: 15 },
      facts: [{ label: "试用家庭", value: "180 户" }, { label: "单机售价", value: "899 元" }, { label: "资金用途", value: "首批量产" }],
      investigations: [
        { id: "returns", label: "跟一趟售后回访", cost: 1, text: "第一批返修里，泵体大多完好。用户听见轻响，以为新滤芯已经扣牢。梁屿在工位上留了一台漏水样机。", insight: "product" },
        { id: "supplier", label: "核对代工厂排期", cost: 2, text: "工厂允许先跑一小批，但量产后改模要重新排队。经销商催着要货，工程团队坚持自己决定放行时间。", insight: "supply" }
      ],
      commitments: [
        { id: "autonomy", label: "由工程团队放行", summary: "把是否量产的最后决定留给工程团队。", fit: 14 },
        { id: "pilot", label: "亲自跟换芯试点", summary: "跟首批用户试装，验证换芯步骤。", fit: 8 },
        { id: "channel", label: "引荐量产伙伴", summary: "约工厂建立可靠的抽检和交付安排。", fit: 0 }
      ],
      voice: "我可以接受慢一个月上市。签字放货的人要承担漏水的后果，我希望这个人还是我。",
      conversation: { question: "渠道下周有展位，工程样机还差一轮认证。你会怎样安排？", options: [
        { id: "engineer", label: "工程师签字后再定公开展示日期", approach: "autonomy",
          response: "梁屿合上排期表：工程师能决定哪天把样机放进用户家里，我就放心。渠道合伙人说，他会重新谈展位档期。" },
        { id: "household", label: "保留展位，只邀老客户现场试换滤芯", approach: "pilot",
          response: "渠道合伙人拿出三位老客户的名单。梁屿把条件写在旁边：场内测试、师傅在场、样机不能带回家。" }
      ] },
      growth: [
        { id: "supplier", label: "谈分批量产", summary: "约代工厂重谈交付节奏，先做可返工的小批次。", cost: 5, time: 2, tag: "supply", promise: "channel", gain: 10,
          result: "工厂把首单拆成两批，团队在交付前复查了第一批的锁扣。", extra: "你事先核对过排期，谈成了第二次免排队校准。" },
        { id: "delegate", label: "委托售后培训", summary: "请资深安装师傅组织经销商培训。", cost: 8, time: 1, gain: 6,
          result: "经销商学会现场演示锁紧动作，首批上门维修少了。" }
      ],
      market: { bid: 1.22, future: 0.95, risk: "家电品牌愿意买下渠道和模具；独立经营仍要承担下一批备货压力。",
        strong: "第二批产品的返修率受控，渠道同意按季度补货。", weak: "渠道拉长账期，公司又垫付了一批零件款。",
        outside: "澄芯赶上渠道促销季，滤芯卡扣的售后工单也跟着堆了起来。" }
    },
    {
      id: "class", name: "见习社", industry: "职业教育", product: "在职转岗实操晚课",
      founder: "唐蕙", role: "创始人 · 前职业学校教研组长",
      pitch: "我们让想转岗的人下班后练真实工单。招生广告可以很快买到报名，真正缺的是愿意给学员试岗的雇主。",
      ask: { amount: 42, equity: 14 }, rival: { name: "桥北教育", amount: 48, equity: 13 },
      facts: [{ label: "付费学员", value: "96 人" }, { label: "课程周期", value: "6 周" }, { label: "资金用途", value: "雇主试岗" }],
      investigations: [
        { id: "roster", label: "旁听学员排班会", cost: 1, text: "有学员交完钱才发现周二晚班满员，只能退款。唐蕙在纸上手动给兼夜班的学员换时间。", insight: "product" },
        { id: "employers", label: "走访用人主管", cost: 2, text: "两家合作企业盯着同一批能值夜班的学员。附近物流园愿意提供白班岗位，但需要有人牵头对齐考核标准。", insight: "sales" }
      ],
      commitments: [
        { id: "channel", label: "引荐雇主岗位", summary: "带团队走进新的用人单位，谈试岗名额。", fit: 15 },
        { id: "autonomy", label: "保护教学自主", summary: "课程设置由教研团队决定。", fit: 5 },
        { id: "pilot", label: "改进学员报名", summary: "陪学员走完报名和选班，做一次改版。", fit: 3 }
      ],
      voice: "谁能带来愿意给机会的师傅，我就愿意多谈一次。不能靠夸大就业率招生。",
      conversation: { question: "一位雇主愿给六个试岗名额，条件是新增半天自己的工单训练。你怎么看？", options: [
        { id: "placement", label: "邀请雇主带真实工单来试教", approach: "channel",
          response: "唐蕙问起用人主管的空档：我想听他当面解释哪些错误会让学员丢掉试岗机会。教研伙伴要求这节课先设成选修。" },
        { id: "curriculum", label: "让教研先选题，把专用工单留给试岗日", approach: "autonomy",
          response: "教研伙伴递过通用技能大纲：换一家单位也得用得上。唐蕙赞同先选题，提醒你继续跟进那六个名额。" }
      ] },
      growth: [
        { id: "employers", label: "谈试岗名额", summary: "与物流企业共拟实操考核，争取新的试岗岗位。", cost: 3, time: 2, tag: "sales", promise: "channel", gain: 11,
          result: "物流园拿出了第一批白班试岗名额，班里轮夜班的学员也能参加。", extra: "你提前问清了考核标准，有一家企业愿意共同承担实训费用。" },
        { id: "delegate", label: "委托教务跟班", summary: "聘请班主任处理候补、换班和学员回访。", cost: 6, time: 1, gain: 6,
          result: "班主任逐个确认候补意向，把几个空位补给真正能到场的学员。" }
      ],
      market: { bid: 1.05, future: 1.12, risk: "雇主愿意续签就有下一期收入；单纯靠广告招生会继续侵蚀利润。",
        strong: "合作雇主续签了两个学期，主动转介绍成为稳定的生源。", weak: "春季招聘延后，下一期班仍要靠付费广告凑齐。",
        outside: "见习社接下教育集团的招生预算，学生多了，试岗名额增长却较慢。" }
    }
  ];

  const byId = Object.fromEntries(companies.map(company => [company.id, company]));
  const roundMoney = n => Math.round(n * 10) / 10;
  const ok = (message, values) => Object.assign({ ok: true, message }, values || {});
  const fail = message => ({ ok: false, message });
  const finite = value => typeof value === "number" && Number.isFinite(value);

  function create() {
    const deals = {};
    for (const { id } of companies) {
      deals[id] = { status: "open", evidence: [], actions: [], invested: 0, stake: 0, trust: 50,
        reason: "", news: "", conversation: null, commitment: null, fulfilled: false, gain: 0, exit: null };
    }
    return { version: 1, cash: constants.cash, time: constants.time, round: 0, phase: "deal", deals, log: [] };
  }

  function current(s) {
    return s.phase === "deal" ? companies[s.round] : null;
  }

  function record(s, company, type, text) {
    s.log.push({ id: company.id, company: company.name, type, text });
  }

  function advance(s) {
    s.round += 1;
    if (s.round === companies.length) {
      s.phase = Object.values(s.deals).some(d => d.status === "owned") ? "operations" : "complete";
    }
  }

  function investigate(s, id) {
    const company = current(s);
    if (!company) return fail("本轮会谈已经结束。");
    const d = s.deals[company.id];
    const item = company.investigations.find(i => i.id === id);
    if (!item) return fail("缺少调查对象。");
    if (d.evidence.some(i => i.id === id)) return fail("这条线索已经记录。");
    if (s.time < item.cost) return fail("空闲工作日不足。");
    s.time -= item.cost;
    d.evidence.push({ id, label: item.label, text: item.text, insight: item.insight });
    record(s, company, "investigate", item.text);
    return ok(item.text);
  }

  function talk(s, replyId) {
    const company = current(s);
    if (!company) return fail("本轮会谈已经结束。");
    const d = s.deals[company.id];
    if (d.conversation) return fail("这场谈话已经记入会谈纪要。");
    const reply = company.conversation.options.find(o => o.id === replyId);
    if (!reply) return fail("请选择一个回应。");
    d.conversation = { id: reply.id, label: reply.label, response: reply.response, approach: reply.approach };
    record(s, company, "talk", reply.label + "。 " + reply.response);
    return ok(reply.response);
  }

  function terms(s, input = {}) {
    const company = current(s);
    if (!company) return null;
    const { amount, equity, commitment } = input;
    return { valuation: finite(amount) && finite(equity) && equity > 0 ? roundMoney(amount * 100 / equity) : 0,
      remainingCash: finite(amount) ? roundMoney(s.cash - amount) : s.cash, founderHint: company.voice,
      commitmentLabel: company.commitments.find(c => c.id === commitment)?.label || "" };
  }

  function offer(s, input = {}) {
    const company = current(s);
    if (!company) return fail("当前没有待报价项目。");
    const { amount, equity, commitment } = input;
    const priority = company.commitments.find(c => c.id === commitment);
    if (!priority || !finite(amount) || !finite(equity) || equity < 1 || equity > 49 || amount <= 0 ||
        Math.abs(roundMoney(amount) - amount) > 1e-8 || Math.abs(roundMoney(equity) - equity) > 1e-8) return fail("请填写有效的金额和股权，并选一项合作承诺。");
    if (amount > s.cash) return fail("基金可用现金不足。");
    const d = s.deals[company.id];
    const valuationRatio = (amount / equity) / (company.ask.amount / company.ask.equity);
    const runway = amount / company.ask.amount;
    const rivalRatio = (company.rival.amount / company.rival.equity) / (company.ask.amount / company.ask.equity);
    // A higher implied valuation helps only when the cheque actually funds the next milestone.
    const economics = Math.min(1.65, valuationRatio) * 48 + Math.min(1.35, runway) * 17;
    const rivalScore = Math.min(1.65, rivalRatio) * 48 + company.rival.amount / company.ask.amount * 17;
    // Matching a written commitment to the approach discussed earns a small credibility edge.
    let credibility = 0;
    if (d.conversation) credibility = d.conversation.approach === commitment ? 4 : -2;
    const accepted = runway >= 0.72 && economics + priority.fit + credibility + d.evidence.length * 1.5 >= rivalScore;
    if (accepted) {
      s.cash = roundMoney(s.cash - amount);
      Object.assign(d, { status: "owned", invested: amount, stake: equity, commitment, trust: 49 + priority.fit + d.evidence.length * 3 + credibility,
        reason: priority.fit >= 10 ? company.founder + "选择了你。你写进协议的「" + priority.label + "」正是团队看重的条件。"
          : company.founder + "接受了报价。这笔现金和保留的股份足以让团队承担下一阶段的风险。" });
      if (credibility > 0) d.reason += "对方特意指出：刚才谈过的安排也写进协议了。";
    } else {
      d.status = "lost";
      d.reason = runway < 0.72 ? "这笔钱撑不到下一阶段，" + company.founder + "选择了" + company.rival.name + "。"
        : company.founder + "综合比较资金、剩余股权和你承诺的支持，最终签了" + company.rival.name + "。";
      if (runway >= 0.72 && credibility < 0) d.reason += "你在会谈中优先考虑的事，和协议里的承诺有出入。";
      d.news = company.market.outside;
    }
    record(s, company, "offer", d.reason);
    advance(s);
    return ok(d.reason, { accepted });
  }

  function pass(s) {
    const company = current(s);
    if (!company) return fail("当前没有可以跳过的项目。");
    const d = s.deals[company.id];
    Object.assign(d, { status: "passed", reason: "你保留了这笔现金，" + company.rival.name + "拿到了交易。", news: company.market.outside });
    record(s, company, "pass", d.reason);
    advance(s);
    return ok(d.reason);
  }

  function available(s, id, time, cost) {
    if (!["deal", "operations"].includes(s.phase) || s.deals[id]?.status !== "owned") return fail("这家企业当前无法安排投后行动。");
    if (s.time < time) return fail("本季空闲工作日不足。");
    if (s.cash < cost) return fail("基金现金不足以支付这次行动。");
    return null;
  }

  function operation(s, company, action, gain, promise) {
    const d = s.deals[company.id];
    s.time -= action.time;
    s.cash = roundMoney(s.cash - action.cost);
    d.gain += gain;
    d.fulfilled ||= Boolean(promise && d.commitment === promise);
    d.trust = Math.min(100, d.trust + (promise && d.commitment === promise ? 12 : 4));
    d.actions.push(action);
    record(s, company, action.id, action.summary);
    return ok(action.summary);
  }

  function operate(s, id, actionId) {
    const company = byId[id];
    const action = company?.growth.find(x => x.id === actionId);
    if (!action) return fail("没有这项经营行动。");
    const denied = available(s, id, action.time, action.cost);
    if (denied) return denied;
    const d = s.deals[id];
    if (d.actions.some(a => a.id === actionId)) return fail("这项行动已经完成。");
    const prepared = action.tag && d.evidence.some(e => e.insight === action.tag);
    const summary = action.result + (prepared ? action.extra : "");
    return operation(s, company, { id: actionId, label: action.label, cost: action.cost, time: action.time, summary },
      action.gain + (prepared ? 4 : 0), action.promise);
  }

  function workshop(s, id, product = {}) {
    const denied = available(s, id, constants.workshopTime, constants.workshopCost);
    if (denied) return denied;
    const d = s.deals[id];
    if (d.actions.some(a => a.id === "workshop")) return fail("本季的产品版本已经发布。");
    const score = product.score ?? product.quality;
    if (!finite(score) || score < 0 || score > 100 || typeof product.summary !== "string" || !product.summary.trim()) return fail("请先完成用户试用，再提交改版。");
    const release = product.release === "rollout" ? "rollout" : "pilot";
    const action = { id: "workshop", label: release === "rollout" ? "推行产品改版" : "开展改版试点", score, release,
      changes: Array.isArray(product.changes) ? product.changes.filter(c => typeof c === "string" && c.length > 0) : [],
      summary: product.summary, time: constants.workshopTime, cost: constants.workshopCost };
    const gain = Math.round((score - 38) * (release === "rollout" ? 0.35 : 0.26));
    return operation(s, byId[id], action, gain, "pilot");
  }

  function closeOperations(s) {
    if (s.phase !== "operations") return fail("当前不在投后经营阶段。");
    for (const company of companies) {
      const d = s.deals[company.id];
      if (d.status !== "owned") continue;
      if (d.commitment === "autonomy") d.fulfilled = true;
      if (!d.fulfilled) d.trust = Math.max(0, d.trust - 10);
      const quarterNews = d.actions.map(action => {
        if (action.id === "workshop" && action.changes?.length) return "团队" + action.changes.join("、") + "。" + action.summary;
        return ["workshop", "delegate"].includes(action.id) ? action.summary : company.market.strong;
      });
      d.news = quarterNews.length ? quarterNews.join(" ") : company.market.weak;
      const promise = company.commitments.find(c => c.id === d.commitment);
      record(s, company, "quarter", d.news + (d.fulfilled ? " 已兑现「" : " 尚未兑现「") + promise.label + "」的约定。");
    }
    s.phase = "exit";
    return ok("季度经营简报已到，买方带来了股权收购报价。");
  }

  function positionBase(company, d) {
    return company.ask.amount / (company.ask.equity / 100) * d.stake / 100;
  }

  function exitOptions(s, id) {
    const c = byId[id], d = s.deals[id];
    if (!c || d?.status !== "owned" || s.phase !== "exit" || d.exit) return [];
    const sell = roundMoney(positionBase(c, d) * (c.market.bid + d.gain / 100));
    return [
      { id: "sell", label: "接受收购", summary: "按本季报价卖出持股，回笼 " + sell + " 万元。", value: sell },
      { id: "hold", label: "继续持有", summary: c.market.risk + " 持有至下季，按届时估值结算。", value: null }
    ];
  }

  function exitPosition(s, id, choice) {
    const option = exitOptions(s, id).find(o => o.id === choice);
    if (!option) return fail("这项退出决定当前不可用。");
    const c = byId[id], d = s.deals[id];
    let value = option.value;
    let reason = "本季的收购已交割，现金到账。";
    if (choice === "hold") {
      const execution = d.gain >= 9 ? 0.12 : -0.23;
      const alignment = d.fulfilled ? 0.12 : -0.07;
      value = roundMoney(positionBase(c, d) * (c.market.future + d.gain / 95 + execution + alignment));
      reason = d.fulfilled
        ? "双方完成了原定合作，创始团队邀请你继续陪跑。下一轮报价将留存股权估为 " + value + " 万元。"
        : "合作承诺仍有欠账，后续投资人按较审慎的条件报价，留存股权估为 " + value + " 万元。";
    } else {
      s.cash = roundMoney(s.cash + value);
    }
    d.exit = { choice, value, reason };
    record(s, c, choice, reason);
    if (Object.values(s.deals).every(item => item.status !== "owned" || item.exit)) s.phase = "complete";
    return ok(reason);
  }

  function report(s) {
    let holdings = 0;
    const rows = companies.map(c => {
      const d = s.deals[c.id];
      let value = d.exit ? d.exit.value : d.invested;
      if (d.status === "owned" && d.exit?.choice !== "sell") holdings += value;
      const costs = d.actions.reduce((n, a) => n + a.cost, 0);
      return { id: c.id, name: c.name, status: d.status, news: d.news, reason: d.reason, invested: d.invested, stake: d.stake,
        value, profit: roundMoney(value - d.invested - costs), exit: d.exit, actions: d.actions, fulfilled: d.fulfilled, conversation: d.conversation };
    });
    const nav = roundMoney(s.cash + holdings);
    const profit = roundMoney(nav - constants.cash);
    const owned = rows.filter(r => r.status === "owned");
    const title = !owned.length ? "留着第一张支票" : profit >= 20 ? "把眼光变成了回报" : profit >= 0 ? "第一季站稳脚跟" : "为判断付过学费";
    return { cash: s.cash, holdings: roundMoney(holdings), nav, profit, rate: roundMoney(profit / constants.cash * 100), title,
      summary: !owned.length ? "三场会谈都已落定。基金保留全部现金，三家公司的消息仍然送到了你的桌上。"
        : "本季投了 " + owned.length + " 家企业，兑现了 " + owned.filter(r => r.fulfilled).length + " 项合作约定。结算净值由现金和仍持有的股权组成。", companies: rows };
  }

  const api = { constants, companies, create, current, investigate, talk, terms, offer, pass, operate, workshop, closeOperations, exitOptions, exit: exitPosition, report };
  root.Fund = api;
  if (typeof module !== "undefined" && module.exports) module.exports = api;
})(typeof window !== "undefined" ? window : globalThis);
