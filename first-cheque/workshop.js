(function (root, factory) {
  const workshop = factory();
  if (typeof module === 'object' && module.exports) module.exports = workshop;
  if (root) root.Workshop = workshop;
})(typeof window === 'undefined' ? undefined : window, function () {
  'use strict';

  // The same three operations drive all products. Cases define what the operations
  // mean to the customer, which users need a check, and the cost of doing it late.
  const cases = {
    night: {
      company: '夜航',
      artifact: '晚班盘点单',
      document: '门店交接联',
      color: 'rust',
      brief: '晚班店员要逐项填完 40 种面包。关店时多数已经卖光，冷柜却容易漏盘。',
      goal: '让店员尽快交班，同时保住冷藏品的准确库存。',
      steps: { inspect: '查看冷柜余量', apply: '填写货架库存', commit: '提交补货单' },
      notes: {
        inspect: '核对冷藏品当天的实物余量。',
        apply: '记录本架剩下的品种和数量。',
        commit: '中央厨房按这份数字准备明早的货。',
      },
      order: ['apply', 'commit', 'inspect'],
      mode: '填写方式',
      modes: ['逐项输入', '本架批量归零'],
      guard: '提交前复点',
      guards: ['直接提交', '只复点冷藏架', '每架都复点'],
      guardNote: '复点会占用交班时间，也能发现漏填。',
      pilot: '先在两家直营店试用一周',
      full: '更新所有试点门店的盘点单',
      founder: '产品负责人',
      reason: '中央厨房一旦备错货，门店明早就得自己补。',
      measure: '交班用时',
      unit: '分钟',
      schedule: '晚班交班',
      original: '原盘点单',
      users: [
        {
          name: '阿莲',
          role: '社区店 · 常温货架',
          scene: '关店只剩三只吐司，另外几层架子已空。',
          time: 16,
          fast: 9,
          deadline: 14,
          risk: false,
          orderRisk: false,
          modeRisk: false,
          good: '厨房收到的吐司数量与货架一致。',
          slow: '清点正确，接班同事却多等了一会儿。',
          missed: '盘点未完成，厨房已经锁定补货单。',
          badMode: '批量归零覆盖了还在售的面包。',
        },
        {
          name: '小田',
          role: '商场店 · 独立冷柜',
          scene: '面包架已空，冷柜里还有六份三明治。',
          time: 15,
          fast: 7,
          deadline: 16,
          risk: true,
          orderRisk: true,
          modeRisk: true,
          good: '六份三明治被记入库存，厨房相应减少了备货。',
          slow: '冷柜记录正确，店员为交单多留了一会儿。',
          missed: '冷柜在交单后才查，厨房按零库存备货。',
          badMode: '批量归零把冷柜的六份三明治一起抹掉了。',
        },
      ],
      checkTime: 3,
      lateTime: 2,
      guardResult: '复点时把漏记的余量补回了单子。',
    },
    clear: {
      company: '澄芯',
      artifact: '滤芯更换套件',
      document: '滤座样件与安装折页',
      color: 'blue',
      brief: '新用户常把半扣合的滤芯当成装好了。熟练用户又抱怨每次换芯都要重复一长串确认。',
      goal: '让第一次独立换芯的人装到位，让熟手也愿意照着做。',
      steps: { inspect: '认准锁定刻线', apply: '旋入新滤芯', commit: '打开进水阀' },
      notes: {
        inspect: '对照滤座上的两条刻线，辨认锁定位置。',
        apply: '将滤芯旋到安装位置。',
        commit: '通水后检查接口，完成换芯。',
      },
      order: ['apply', 'commit', 'inspect'],
      mode: '安装说明',
      modes: ['完整文字说明', '刻线对齐图'],
      guard: '通水前确认',
      guards: ['直接通水', '首次换芯时确认', '每次都确认'],
      guardNote: '要求用户停下来回拉滤芯，确认卡扣已经锁紧。',
      pilot: '在两家维修站由师傅陪同试装',
      full: '推广到全部授权维修站',
      founder: '结构工程师',
      reason: '有一位用户在没锁牢的情况下通水，我就不会签全量。',
      measure: '换芯用时',
      unit: '分钟',
      schedule: '换芯现场',
      original: '原安装折页',
      users: [
        {
          name: '周女士',
          role: '住户 · 首次换芯',
          scene: '第一次自己换芯，旋到第一个阻力点就想松手。',
          time: 13,
          fast: 5,
          deadline: 13,
          risk: true,
          orderRisk: true,
          modeRisk: false,
          good: '刻线完全重合，开阀后接口保持干燥。',
          slow: '滤芯已经锁牢，她来回确认后才敢通水。',
          missed: '开阀时滤芯还没锁牢，接口开始渗水。',
          badMode: '用户没能找到锁定位置。',
        },
        {
          name: '老段',
          role: '物业师傅 · 熟练换芯',
          scene: '这户是早期滤座，他已换过七次，今天还要跑下一户。',
          time: 10,
          fast: 4,
          deadline: 8,
          risk: false,
          orderRisk: false,
          modeRisk: false,
          good: '装好后一次通水成功，赶得上下一个工单。',
          slow: '成功通水，重复操作推迟了下一张工单。',
          missed: '换芯工单被退回。',
          badMode: '图例没有说明到位标记。',
        },
      ],
      checkTime: 3,
      lateTime: 2,
      guardResult: '回拉检查发现了松动，重新锁紧后才开阀。',
    },
    class: {
      company: '见习社',
      artifact: '第一堂课报名页',
      document: '招生站点预览',
      color: 'green',
      brief: '不少学员付款后才发现晚班满了。招生说报名很热，老师却看到第一堂课有空椅子。',
      goal: '让学员报上能来的课，也把冲突挡在付款之前。',
      steps: { inspect: '查看可选班次', apply: '登记上课时段', commit: '支付报名费' },
      notes: {
        inspect: '显示当周各班的开课时间和余位。',
        apply: '为学员登记一个上课时段。',
        commit: '锁定报名记录，并向学员收费。',
      },
      order: ['commit', 'inspect', 'apply'],
      mode: '登记方式',
      modes: ['手选时段', '默认最早可约班次'],
      guard: '支付前核对',
      guards: ['直接付款', '限时段学员核对', '所有学员核对'],
      guardNote: '再次显示班次和候补状态，请学员确认能否到场。',
      pilot: '先在两个校区开放报名',
      full: '同步所有校区的报名页',
      founder: '教务负责人',
      reason: '如果有人付了款才发现来不了，上线后前台就要处理退费。',
      measure: '报名用时',
      unit: '分钟',
      schedule: '招生开放日',
      original: '原报名页',
      users: [
        {
          name: '许宁',
          role: '轮班护士 · 仅周二晚有空',
          scene: '周二晚班刚满，她愿意候补，但不能去白天的班。',
          time: 8,
          fast: 3,
          deadline: 10,
          risk: true,
          orderRisk: true,
          modeRisk: true,
          good: '她进入周二晚班候补名单，收到席位前无需付费。',
          slow: '确认了候补班次，前台多解释了一轮。',
          missed: '付款后才发现晚班满员，她向前台申请退费。',
          badMode: '默认日班与排班冲突，她无法出席第一堂课。',
        },
        {
          name: '陆齐',
          role: '应届生 · 时间灵活',
          scene: '这周都有空，希望尽快报上最早开课的班。',
          time: 8,
          fast: 4,
          deadline: 7,
          risk: false,
          orderRisk: false,
          modeRisk: false,
          good: '他收到了最早班次的到课通知。',
          slow: '报名成功，但确认班次比他预想的久。',
          missed: '付款后没有对应的班次。',
          badMode: '所选班次时间冲突。',
        },
      ],
      checkTime: 2,
      lateTime: 2,
      guardResult: '核对时发现时段冲突，改登候补，费用暂缓收取。',
    },
  };

  const components = {
    night: {
      slot: '库存输入模块',
      names: ['手工盘点表', '收银接口导入'],
      cost: '每店每月增加 90 元接口费',
      marginPenalty: 2,
      description: '导入账面余量，减少重复抄录；旧收银机仍需人工对照。',
      behavior: [
        { time: -5, note: '新款收银台自动带入账面数，店员只需核对剩货。' },
        {
          time: 2,
          causes: true,
          note: '旧收银机的冷藏品用自编码，接口找不到这六份三明治。',
          fault: '接口忽略了旧机的冷藏品编码，系统把六份三明治当成零库存。',
          repair: '复点冷柜时手工登记自编码，补回了六份三明治。',
        },
      ],
    },
    clear: {
      slot: '滤座锁定组件',
      names: ['标准旋扣', '机械止水联锁'],
      cost: '每台增加 8 元物料成本',
      marginPenalty: 2,
      description: '滤芯到位才会放水。早期滤座需加装转接环。',
      behavior: [
        { time: -3, prevents: true, note: '没旋到底时阀门保持关闭；她继续转动，联锁弹开才出水。' },
        {
          time: 2,
          causes: true,
          note: '早期滤座缺少定位槽，随附的转接环必须先扣进去。',
          fault: '旧滤座漏装转接环，阀门始终关闭，用户无法用水。',
          repair: '通水前检查发现缺少转接环，师傅补装后一次出水。',
        },
      ],
    },
    class: {
      slot: '席位分配模块',
      names: ['教务手工候补', '候补自动递补'],
      cost: '每次递补增加 0.12 元通知费',
      marginPenalty: 1,
      description: '满班时保留学员原时段，有人取消就通知递补。开课前的临时席位须二次确认。',
      behavior: [
        { time: -3, prevents: true, note: '系统保留周二晚班意向，只在确认有座时才允许收费。' },
        {
          time: 2,
          causes: true,
          note: '刚好有临时退位，自动递补要求学员再确认一次方能保留。',
          fault: '临时递补通知没有得到确认，席位自动转给了下一位。',
          repair: '核对时学员确认领取递补席位，系统随即锁定座位。',
        },
      ],
    },
  };
  const fieldNotes = {
    night: [
      {
        inspect: '扫过货架，山形吐司还剩三条。',
        manual: '从第一个品种开始逐格填写，空格逐项记零。',
        fast: '给空架一键归零，单独记下三条吐司。',
      },
      {
        inspect: '拐进冷柜，发现六份当日三明治。',
        manual: '从常温柜开始清点，逐格抄数量。',
        fast: '给整架点了归零，冷藏品也被一起选中。',
      },
    ],
    clear: [
      {
        inspect: '找到滤座上的刻线，知道卡扣要旋到哪里。',
        manual: '读了两遍说明，在第一个阻力点停下来。',
        fast: '看着对齐图下手，伸手去找滤座上的标记。',
      },
      {
        inspect: '凭经验很快找出滤座上的锁定线。',
        manual: '手已经就位，仍停下来逐句读完说明。',
        fast: '对照刻线，直接把滤芯旋到位。',
      },
    ],
    class: [
      {
        inspect: '看到周二晚班已满，下一个时段是白天。',
        manual: '写下只能参加周二晚班，接受候补。',
        fast: '系统预选周三日班，她的排班表上那天在岗。',
      },
      {
        inspect: '周三的空位正合适，其他时段也能参加。',
        manual: '逐项查看各班开课时间，手选周三。',
        fast: '保留系统推荐的最早空位。',
      },
    ],
  };
  const operations = ['inspect', 'apply', 'commit'];
  const key = (d) => [d.order.join('/'), d.mode, d.guard, d.component].join('|');
  function designFor(id, draft) {
    const c = cases[id];
    if (!c) throw new Error('未知产品');
    const order =
      draft &&
      Array.isArray(draft.order) &&
      draft.order.length === 3 &&
      operations.every((op) => draft.order.includes(op))
        ? draft.order
        : c.order;
    return {
      order: order.slice(),
      mode: draft?.mode === 1 ? 1 : 0,
      component: draft?.component === 1 ? 1 : 0,
      guard: [1, 2].includes(draft?.guard) ? draft.guard : 0,
    };
  }
  function trial(id, draft) {
    const c = cases[id],
      d = designFor(id, draft);
    return c.users.map((user, index) => {
      const afterCommit =
        d.order.indexOf('inspect') > d.order.indexOf('commit') ||
        d.order.indexOf('apply') > d.order.indexOf('commit');
      const missed = user.orderRisk && afterCommit;
      const unsafeMode = user.modeRisk && d.mode === 1;
      const checked = d.guard === 2 || (d.guard === 1 && user.risk);
      const part = d.component ? components[id].behavior[index] : null;
      const procedureRisk = (missed || unsafeMode) && !part?.prevents;
      const issue = procedureRisk || Boolean(part?.causes);
      const incident = issue && !checked;
      const recovery = checked && issue;
      const recoveryNote = part?.causes ? part.repair : c.guardResult;
      const time = Math.max(
        1,
        user.time -
          (d.mode === 1 ? user.fast : 0) +
          (checked ? c.checkTime : 0) +
          (missed && !part?.prevents ? c.lateTime : 0) +
          (part?.time || 0),
      );
      const delayed = time > user.deadline;
      const outcome = incident
        ? part?.fault || (missed ? user.missed : user.badMode)
        : delayed
          ? user.slow
          : user.good;
      const field = fieldNotes[id][index];
      const events = d.order.flatMap((op) => {
        const items = [];
        if (op === 'commit' && checked) {
          items.push({
            step: c.guards[d.guard],
            note: recovery ? recoveryNote : '按要求核对一遍，记录与实际情况相符。',
          });
        }
        const note =
          op === 'inspect'
            ? field.inspect
            : op === 'apply'
              ? d.mode
                ? field.fast
                : field.manual
              : recovery
                ? user.good
                : outcome;
        items.push({ step: c.steps[op], note });
        if (op === 'apply' && part) items.push({ step: components[id].names[1], note: part.note });
        return items;
      });
      return {
        name: user.name,
        role: user.role,
        scene: user.scene,
        time,
        incident,
        delayed,
        recovered: recovery,
        detail: recovery ? recoveryNote : outcome,
        events,
        componentNote: part?.note || '',
        status: incident ? '出现差错' : delayed ? '完成，耗时偏长' : '顺利完成',
      };
    });
  }
  function evaluate(id, draft) {
    const design = designFor(id, draft),
      c = cases[id],
      runs = trial(id, design),
      baseline = trial(id);
    const errors = runs.filter((r) => r.incident).length;
    const oldTime = baseline.reduce((s, r) => s + r.time, 0),
      time = runs.reduce((s, r) => s + r.time, 0);
    const saved = oldTime - time;
    const overhead = design.component ? components[id].marginPenalty : 0;
    const score = Math.min(
      100,
      Math.max(
        0,
        Math.round(
          76 - errors * 26 - runs.filter((r) => r.delayed).length * 4 + saved * 0.95 - overhead,
        ),
      ),
    );
    const changed = key(design) !== key(designFor(id));
    const changes = [];
    if (design.order.join() !== c.order.join()) changes.push('调整了' + c.artifact + '的操作顺序');
    if (design.mode) changes.push('采用“' + c.modes[design.mode] + '”');
    if (design.guard) changes.push('增加“' + c.guards[design.guard] + '”');
    if (design.component) changes.push('装上“' + components[id].names[1] + '”');
    return {
      design,
      runs,
      baseline,
      errors,
      saved,
      score,
      changed,
      changes,
      rolloutAllowed: changed && errors === 0 && !runs.every((r) => r.delayed),
    };
  }
  const html = (s) =>
    String(s).replace(
      /[&<>"']/g,
      (v) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[v],
    );

  // Visual material is printed on the working artifact itself.
  function material(id, d) {
    if (id === 'night')
      return (
        '<div class="ws-mini ws-inventory"><div class="ws-mini-title">东街店 · ' +
        (d.component ? '收银接口同步清单' : '下班前最后一架') +
        '</div><div><span>山形吐司</span><b>' +
        (d.component ? '账面 3 条' : '3 条') +
        '</b></div><div><span>海盐卷</span><b>' +
        (d.mode ? '归零' : '0 个') +
        '</b></div><div><span>冷柜 / 三明治</span><b>' +
        (d.component ? '需匹配编码' : d.guard ? '待复点' : '6 份') +
        '</b></div></div>'
      );
    if (id === 'clear')
      return (
        '<div class="ws-mini ws-diagram"><div class="ws-cutaway ' +
        (d.component ? 'ws-interlock' : '') +
        '" aria-hidden="true"><i></i><b></b>' +
        (d.component ? '<em></em>' : '') +
        '</div><div><strong>' +
        (d.component ? '机械联锁滤座 · 止水销' : '标准滤座 · 锁定刻线') +
        '</strong><span>' +
        (d.component ? '锁紧后止水销回弹，进水阀开启' : d.mode ? '刻线重合即锁定' : '顺时针旋紧滤芯') +
        '</span><small>' +
        (d.guard ? '开阀前回拉检查' : '开进水阀') +
        '</small></div></div>'
      );
    return (
      '<div class="ws-mini ws-scheduler"><div class="ws-mini-title">城西校区 · 本周课表</div><div><strong>周二 晚班</strong><span>' +
      (d.component ? '开启自动递补' : '候补') +
      '</span></div><div><strong>周三 日班</strong><span>' +
      (d.mode ? '默认选中' : '剩 3 席') +
      '</span></div></div>'
    );
  }
  function open(container, id, onFinish, onCancel, options = {}) {
    options = options || {};
    const c = cases[id];
    if (!container || !c) throw new Error('无法打开产品工作台');
    let design = designFor(id, options.draft?.design),
      tested = Boolean(options.draft?.tested);
    let release = options.draft?.release === 'rollout' ? 'rollout' : 'pilot',
      ended = false,
      componentOpen = design.component === 1;
    const shell = document.createElement('section');
    shell.className = 'ws-shell ws-' + c.color;
    shell.setAttribute('aria-label', c.company + '产品工作台');
    container.replaceChildren(shell);
    function save() {
      if (options.onDraft) options.onDraft({ design: designFor(id, design), tested, release });
    }
    function render(focus) {
      const e = evaluate(id, design);
      if (!e.rolloutAllowed) release = 'pilot';
      const part = components[id];
      const segment = (field, items, selected) =>
        '<div class="ws-options" role="group" aria-label="' +
        html(field === 'component' ? part.slot : field === 'mode' ? c.mode : c.guard) +
        '">' +
        items
          .map(
            (label, i) =>
              '<button type="button" data-field="' +
              field +
              '" data-value="' +
              i +
              '" aria-pressed="' +
              (selected === i) +
              '">' +
              html(label) +
              '</button>',
          )
          .join('') +
        '</div>';
      const steps = design.order
        .map(
          (op, i) =>
            '<li class="ws-step"><div class="ws-position">' +
            (i + 1) +
            '</div><div class="ws-step-body"><strong>' +
            html(c.steps[op]) +
            '</strong><p>' +
            html(c.notes[op]) +
            '</p>' +
            (op === 'apply'
              ? segment('mode', c.modes, design.mode)
              : op === 'commit'
                ? segment('guard', c.guards, design.guard)
                : '') +
            '</div>' +
            '<div class="ws-arrows"><button type="button" data-move="' +
            op +
            '" data-offset="-1" aria-label="上移' +
            html(c.steps[op]) +
            '" ' +
            (i === 0 ? 'disabled' : '') +
            '>↑</button><button type="button" data-move="' +
            op +
            '" data-offset="1" aria-label="下移' +
            html(c.steps[op]) +
            '" ' +
            (i === 2 ? 'disabled' : '') +
            '>↓</button></div></li>',
        )
        .join('');
      const trials = tested
        ? '<div class="ws-trials" data-results tabindex="-1"><h3>现场试用记录</h3>' +
          e.runs
            .map(
              (r, i) =>
                '<article class="ws-trial"><div><strong>' +
                html(r.name) +
                '</strong><span>' +
                html(r.role) +
                '</span></div><p>' +
                html(r.scene) +
                '</p><div class="ws-metrics"><b class="' +
                (r.incident ? 'ws-fail' : 'ws-success') +
                '">' +
                html(r.status) +
                '</b><span>' +
                html(c.measure) +
                ' ' +
                e.baseline[i].time +
                ' → <strong>' +
                r.time +
                ' ' +
                c.unit +
                '</strong></span></div><p class="ws-observation">' +
                html(r.detail) +
                '</p>' +
                (r.componentNote
                  ? '<p class="ws-component-note">' +
                    html(part.names[1]) +
                    ' · ' +
                    html(r.componentNote) +
                    '</p>'
                  : '') +
                '<details class="ws-replay"><summary>逐步回看' +
                html(r.name) +
                '的操作</summary><ol>' +
                r.events
                  .map((ev) => '<li><b>' + html(ev.step) + '</b><span>' + html(ev.note) + '</span></li>')
                  .join('') +
                '</ol></details></article>',
            )
            .join('') +
          '</div>'
        : '<div class="ws-untested"><h3>本轮试用人</h3>' +
          c.users
            .map(
              (r) =>
                '<div><strong>' +
                html(r.name) +
                '</strong><span>' +
                html(r.role) +
                '</span><p>' +
                html(r.scene) +
                '</p></div>',
            )
            .join('') +
          '</div>';
      const signoff = tested
        ? '<div class="ws-signoff"><h3>和' +
          html(c.founder) +
          '确定上线范围</h3><p>“' +
          html(c.reason) +
          '”</p><div class="ws-release-options">' +
          ['pilot', 'rollout']
            .map(
              (k, i) =>
                '<button type="button" data-release="' +
                k +
                '" aria-pressed="' +
                (release === k) +
                '" ' +
                (i && !e.rolloutAllowed ? 'disabled' : '') +
                '>' +
                html(i ? c.full : c.pilot) +
                '</button>',
            )
            .join('') +
          '</div>' +
          (!e.changed
            ? '<small>当前还是原版。请至少改动一处，再安排上线。</small>'
            : !e.rolloutAllowed
              ? '<small>负责人只同意小范围试点。修正试用中暴露的问题，可以再谈全面上线。</small>'
              : '<small>负责人同意这两种方案。小范围试点保留调整空间，全面上线会放大本次效果。</small>') +
          '<button type="button" class="ws-action ws-confirm" data-finish ' +
          (!e.changed ? 'disabled' : '') +
          '>' +
          (release === 'pilot' ? '签发试点版本' : '签发上线版本') +
          ' <span aria-hidden="true">↗</span></button></div>'
        : '';
      shell.innerHTML =
        '<header class="ws-heading"><div><span class="ws-kicker">' +
        html(c.company) +
        ' / 产品工作台</span><h2>' +
        html(c.artifact) +
        '</h2></div><button class="ws-back" type="button" data-cancel>返回公司</button></header>' +
        '<div class="ws-brief"><strong>现场问题</strong><p>' +
        html(c.brief) +
        '</p></div><div class="ws-layout"><div class="ws-sheet"><div class="ws-sheet-head"><span>' +
        html(c.document) +
        '</span><b>编辑中</b></div>' +
        material(id, design) +
        '<details data-component-picker class="ws-component" ' +
        (componentOpen ? 'open' : '') +
        '><summary>更换' +
        html(part.slot) +
        ' <b>' +
        html(part.names[design.component]) +
        '</b></summary>' +
        segment('component', part.names, design.component) +
        '<p>' +
        html(part.description) +
        '</p><small>替换成本 · ' +
        html(part.cost) +
        '</small></details>' +
        '<div class="ws-edit-title"><h3>编辑操作流程</h3><p>用箭头移动步骤，点选方案直接改这份产品。</p></div><ol class="ws-steps">' +
        steps +
        '</ol>' +
        '<p class="ws-footnote">' +
        html(c.guardNote) +
        '</p><button type="button" class="ws-action" data-test>' +
        (tested ? '再次运行试用' : '让两位用户试用') +
        ' <span aria-hidden="true">→</span></button></div>' +
        '<aside class="ws-field"><span class="ws-kicker">' +
        html(c.schedule) +
        '</span>' +
        trials +
        signoff +
        '</aside></div>';
      if (focus) {
        const target = shell.querySelector(focus);
        if (target) target.focus({ preventScroll: !target.hasAttribute('data-results') });
      }
    }
    shell.addEventListener('click', (event) => {
      const b = event.target.closest('button');
      if (!b || b.disabled || ended) return;
      componentOpen = shell.querySelector('[data-component-picker]').open;
      const a = b.dataset;
      if ('cancel' in a) {
        ended = true;
        if (onCancel) onCancel();
        return;
      }
      if ('finish' in a) {
        const e = evaluate(id, design);
        if (!tested || !e.changed || (release === 'rollout' && !e.rolloutAllowed)) return;
        ended = true;
        const scope = release === 'pilot' ? '小范围试点' : '全面上线';
        if (onFinish) {
          const accepted = onFinish({
            quality: e.score,
            score: e.score,
            release,
            design: e.design,
            changes: e.changes,
            metrics: {
              incidents: e.errors,
              savedMinutes: e.saved,
              users: e.runs.length,
              component: components[id].names[design.component],
              unitCost: design.component ? components[id].cost : '无新增组件成本',
            },
            summary:
              c.artifact +
              '已' +
              scope +
              '。' +
              (design.component
                ? '采用' + components[id].names[1] + '，' + components[id].cost + '。'
                : '') +
              '两人试用' +
              (e.errors ? '出现 ' + e.errors + ' 次差错' : '均无差错') +
              '，总用时' +
              (e.saved < 0 ? '增加 ' + -e.saved : e.saved === 0 ? '与原版相同' : '缩短 ' + e.saved) +
              (e.saved === 0 ? '。' : ' 分钟。'),
          });
          if (accepted === false) ended = false;
        }
        return;
      }
      let focus;
      if ('test' in a) {
        tested = true;
        focus = '[data-results]';
      } else if (a.release) {
        release = a.release;
        focus = '[data-release="' + a.release + '"]';
      } else if (a.field) {
        const value = Number(a.value);
        if (design[a.field] === value) return;
        design[a.field] = value;
        tested = false;
        focus = '[data-field="' + a.field + '"][data-value="' + value + '"]';
      } else if (a.move) {
        const i = design.order.indexOf(a.move),
          j = i + Number(a.offset);
        if (i < 0 || j < 0 || j > 2) return;
        [design.order[i], design.order[j]] = [design.order[j], design.order[i]];
        tested = false;
        focus = '[data-move="' + a.move + '"]:not(:disabled)';
      } else return;
      render(focus);
      save();
    });
    render();
  }
  return { open, designFor, trial, evaluate };
});
