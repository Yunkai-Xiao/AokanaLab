/* First Cheque. The fund owns economic decisions; this file owns the player's desk. */
(() => {
  'use strict';
  const app = document.getElementById('app');
  const dialog = document.getElementById('gameDialog');
  const dialogContent = document.getElementById('dialogContent');
  const storeKey = 'first-cheque-desk-v1';
  const locations = {
    night: ['打烊后的面包房', '一间门店的晚班盘点', '面包店补货软件'],
    clear: ['净水器试装台', '一枚即将换下的滤芯', '家用净水器'],
    class: ['城市夜校实训室', '一堂晚班实训课', '职业培训服务'],
  };
  const phaseNames = { deal: '项目会面', operations: '投后经营', exit: '退出窗口', complete: '基金结算' };
  const e = (x) =>
    String(x ?? '').replace(
      /[&<>"']/g,
      (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' })[c],
    );
  const num = (x) => Number(x).toLocaleString('zh-CN', { maximumFractionDigits: 1 });
  const money = (x) => num(x) + ' 万';
  const firm = (id) => Fund.companies.find((c) => c.id === id);
  const fresh = () => ({
    fund: Fund.create(),
    screen: 'desk',
    focus: null,
    offer: null,
    drafts: {},
    receipt: null,
  });
  function resume() {
    try {
      const s = JSON.parse(localStorage.getItem(storeKey));
      if (
        s &&
        s.fund?.version === Fund.create().version &&
        phaseNames[s.fund.phase] &&
        s.drafts &&
        Fund.companies.every((c) => s.fund.deals[c.id])
      )
        return s;
    } catch {
      /* A private browser can still run the full session. */
    }
    return fresh();
  }
  let session = resume();
  let storageFailed = false;
  function save() {
    try {
      localStorage.setItem(storeKey, JSON.stringify(session));
    } catch {
      storageFailed = true;
    }
  }
  const state = () => session.fund;
  const holdings = () => Fund.companies.filter((c) => state().deals[c.id].status === 'owned');
  const current = () => Fund.current(state());
  const btn = (action, label, style = '', id = '', disabled = false) =>
    '<button type="button" class="btn ' +
    style +
    '" data-action="' +
    e(action) +
    '" data-id="' +
    e(id) +
    '"' +
    (disabled ? ' disabled' : '') +
    '>' +
    e(label) +
    '</button>';
  function picture(c) {
    return (
      '<figure class="case-visual"><img src="assets/' +
      c.id +
      '.webp" alt="' +
      e(locations[c.id][0]) +
      '"><figcaption class="photo-caption">' +
      e(locations[c.id][0]) +
      '</figcaption></figure>'
    );
  }
  function metrics(items) {
    return (
      '<div class="metric-grid">' +
      items
        .map(
          ([k, v]) =>
            '<div class="metric"><small>' + e(k) + '</small><strong>' + e(v) + '</strong></div>',
        )
        .join('') +
      '</div>'
    );
  }
  const note = (msg) => '<p class="status-note">' + e(msg) + '</p>';
  const quote = (msg, author) =>
    '<blockquote class="quote">' + e(msg) + '<cite>—— ' + e(author) + '</cite></blockquote>';
  function chapter(title, label, phase, description = '') {
    const names = ['会面', '经营', '退出', '结算'];
    return (
      '<header class="chapter"><div class="chapter-label"><p class="kicker">' +
      e(label) +
      '</p><h1>' +
      e(title) +
      '</h1>' +
      (description ? '<p>' + e(description) + '</p>' : '') +
      '</div><div class="stepper" aria-label="基金进程">' +
      names
        .map((n, i) => '<span' + (i === phase ? ' aria-current="step"' : '') + '>' + e(n) + '</span>')
        .join('<i aria-hidden="true">／</i>') +
      '</div></header>'
    );
  }
  const body = (content) => '<div class="sheet-body">' + content + '</div>';
  const spread = (left, right) =>
    '<div class="spread"><article class="sheet deal-sheet">' +
    left +
    '</article><aside class="rail">' +
    right +
    '</aside></div>';
  const statusText = { open: '待会面', owned: '已签约', lost: '对方另签', passed: '已婉拒' };
  function queue() {
    return (
      '<section class="queue"><h2>本季项目</h2><div class="queue-list">' +
      Fund.companies
        .map((c) => {
          let d = state().deals[c.id],
            selected = state().phase === 'deal' && current()?.id === c.id;
          return (
            '<div class="queue-item' +
            (selected ? ' current' : '') +
            '"><img src="assets/' +
            c.id +
            '.webp" alt=""><div><small>' +
            e(selected ? '正在会面' : statusText[d.status]) +
            '</small><strong>' +
            e(c.name) +
            ' · ' +
            e(locations[c.id][2]) +
            '</strong></div></div>'
          );
        })
        .join('') +
      '</div></section>'
    );
  }
  function desk() {
    const c = current(),
      d = state().deals[c.id];
    return (
      chapter(
        '投资案头',
        '第一期基金　／　项目 0' + (Fund.companies.indexOf(c) + 1) + ' · 共 3 家',
        0,
        state().round === 0
          ? '你有 160 万元和 10 个工作日。挑选合伙人，帮产品找到客户，让这期基金获得回报。'
          : '',
      ) +
      spread(
        picture(c) +
          body(
            '<p class="kicker">' +
              e(c.industry) +
              '　／　项目档案</p><h2 class="hero-title">' +
              e(c.name) +
              '</h2><p class="lead">' +
              e(c.pitch) +
              '</p>',
          ),
        '<p class="kicker">融资邀约</p><h2>创始人的条件</h2>' +
          metrics([
            ['本轮融资', money(c.ask.amount)],
            ['出让股份', num(c.ask.equity) + '%'],
          ]) +
          quote(c.voice, c.founder) +
          '<div class="action-stack">' +
          btn('meet', d.evidence.length ? '继续调查' : '见创始人，查项目', 'primary') +
          btn('offerPage', '拟一份报价') +
          btn('passPrompt', '婉拒这次邀约', 'ghost') +
          '</div>' +
          (holdings().length ? btn('portfolio', '去看已投公司', 'ghost') : ''),
      ) +
      queue()
    );
  }
  function evidence(c, d) {
    return d.evidence
      .map((x) => '<div class="evidence-entry"><h3>' + e(x.label) + '</h3><p>' + e(x.text) + '</p></div>')
      .join('');
  }
  function conversation(c, d) {
    if (!c.conversation) return '';
    const reply = d.conversation;
    return (
      '<section class="founder-talk"><h3>' +
      e(c.founder) +
      '也想问你</h3><p>' +
      e(c.conversation.question) +
      '</p>' +
      (reply
        ? '<p><strong>你的答复</strong>　' + e(reply.label) + '</p>' + quote(reply.response, c.founder)
        : c.conversation.options
            .map(
              (o) =>
                '<button class="choice" data-action="talk" data-id="' +
                e(o.id) +
                '">' +
                e(o.label) +
                '</button>',
            )
            .join('')) +
      '</section>'
    );
  }
  function meeting() {
    const c = current(),
      d = state().deals[c.id];
    return (
      chapter('与' + c.founder + '会面', c.name + '　／　尽职调查', 0) +
      spread(
        body(
          '<p class="kicker">' +
            e(c.role) +
            '</p>' +
            quote(c.voice, c.founder) +
            '<h2 class="section-title">你想先弄清什么？</h2><p>每次调查会用掉本季的工作日。手里的线索足够时，就可以报价。</p><div class="research-list">' +
            c.investigations
              .map((x) => {
                const done = d.evidence.find((v) => v.id === x.id);
                return done
                  ? '<article class="evidence-entry" tabindex="-1" data-evidence="' +
                      e(x.id) +
                      '"><small>已查证</small><h3>' +
                      e(x.label) +
                      '</h3><p>' +
                      e(done.text) +
                      '</p></article>'
                  : '<button class="choice" data-action="investigate" data-id="' +
                      e(x.id) +
                      '" ' +
                      (state().time < x.cost ? 'disabled' : '') +
                      '><strong>' +
                      e(x.label) +
                      '</strong><small>调查 · ' +
                      e(x.cost) +
                      ' 个工作日</small></button>';
              })
              .join('') +
            '</div>' +
            conversation(c, d),
        ),
        '<p class="kicker">会面记录</p><h2>' +
          e(c.name) +
          '</h2>' +
          metrics(c.facts.map((x) => [x.label, x.value])) +
          '<p>你已查证 ' +
          d.evidence.length +
          ' 条线索，本季还剩 ' +
          state().time +
          ' 个工作日。</p><div class="action-stack">' +
          btn('offerPage', '拟一份报价', 'primary') +
          btn('desk', '回到投资案头', 'ghost') +
          '</div>',
      )
    );
  }
  function defaultOffer(c) {
    return { id: c.id, amount: c.ask.amount, equity: c.ask.equity, commitment: null };
  }
  function offerPage() {
    const c = current(),
      d = state().deals[c.id],
      o = session.offer?.id === c.id ? session.offer : (session.offer = defaultOffer(c));
    return (
      chapter('写下你的条件', c.name + '　／　投资报价', 0) +
      spread(
        body(
          '<p class="kicker">投资意向书</p><h2 class="section-title">' +
            e(c.name) +
            ' · 本轮条款</h2><div class="form-grid"><label>出资金额（万元）<input type="number" step="0.1" min="0.1" id="offerAmount" value="' +
            e(o.amount) +
            '"></label><label>要求持股（1–49%）<input type="number" step="0.1" min="1" max="49" id="offerEquity" value="' +
            e(o.equity) +
            '"></label></div><div id="termsPreview"></div><h3>你准备带来什么？</h3><div>' +
            c.commitments
              .slice()
              .sort((a, b) => a.id.localeCompare(b.id))
              .map(
                (x) =>
                  '<button class="choice" data-action="commit" data-id="' +
                  e(x.id) +
                  '" aria-pressed="' +
                  (o.commitment === x.id) +
                  '"><strong>' +
                  e(x.label) +
                  '</strong><small>' +
                  e(x.summary) +
                  '</small></button>',
              )
              .join('') +
            '</div><div class="action-row">' +
            btn(
              'sendOffer',
              o.commitment ? '递交并听答复' : '先选一项合作承诺',
              'primary',
              '',
              !o.commitment,
            ) +
            btn('meet', '回去调查', 'ghost') +
            '</div>',
        ),
        '<p class="kicker">谈判桌对面</p><h2>另一份报价</h2><p>' +
          e(c.rival.name) +
          '</p>' +
          metrics([
            ['出资', money(c.rival.amount)],
            ['要求股份', c.rival.equity + '%'],
          ]) +
          quote(c.voice, c.founder) +
          evidence(c, d),
      )
    );
  }
  function updateTerms() {
    const el = document.getElementById('termsPreview');
    if (!el) return;
    const o = session.offer;
    const valid =
      Number.isFinite(o.amount) &&
      Number.isFinite(o.equity) &&
      o.amount > 0 &&
      o.equity >= 1 &&
      o.equity <= 49;
    if (!valid) {
      el.innerHTML = note('请填入正数金额及 1% 到 49% 之间的持股比例，最多保留一位小数。');
      return;
    }
    const t = Fund.terms(state(), o);
    el.innerHTML = metrics([
      ['投后估值', money(t.valuation ?? (o.amount * 100) / o.equity)],
      ['签约后可用', money(t.remainingCash ?? state().cash - o.amount)],
    ]);
  }
  function receipt() {
    const r = session.receipt,
      c = firm(r.id),
      d = state().deals[c.id];
    const won = d.status === 'owned';
    return (
      chapter(won ? '支票已签' : '会面结束', c.name + '　／　创始人来信', 0) +
      spread(
        picture(c) +
          body(
            '<p class="kicker">' +
              e(statusText[d.status]) +
              '</p><h2 class="section-title">' +
              e(c.name) +
              '</h2>' +
              note(r.text),
          ),
        '<p class="kicker">接下来的日程</p><h2>' +
          (won ? '签约只是开始' : '把这一笔记下来') +
          '</h2>' +
          (won
            ? metrics([
                ['投入', money(d.invested)],
                ['持股', d.stake + '%'],
              ])
            : '') +
          '<p>' +
          (won
            ? '你可以亲自进现场改产品，也可以去见下一位创始人。调查与经营共用这本日程。'
            : '季末手记会记录这家公司后来发生的事。') +
          '</p><div class="action-stack">' +
          (won ? btn('manage', '走进' + c.name, 'primary', c.id) : '') +
          btn('desk', nextLabel(), won ? 'ghost' : 'primary') +
          '</div>',
      )
    );
  }
  function nextLabel() {
    return {
      deal: '看下一份邀约',
      operations: '查看投后日程',
      exit: '进入退出窗口',
      complete: '查看基金结算',
    }[state().phase];
  }
  function portfolio() {
    const list = holdings();
    const c = list.find((c) => c.id === session.focus) || list[0];
    if (!c) return desk();
    session.focus = c.id;
    const d = state().deals[c.id],
      k = Fund.constants;
    const canWorkshop = state().time >= k.workshopTime && state().cash >= k.workshopCost;
    const used = d.actions.some((a) => a.id === 'workshop');
    return (
      chapter('投后工作室', '第一期基金　／　经营日程', 1) +
      '<div class="op-tabs">' +
      list
        .map(
          (v) =>
            '<button class="btn ' +
            (v.id === c.id ? 'primary' : 'ghost') +
            '" data-action="manage" data-id="' +
            v.id +
            '" aria-pressed="' +
            (c.id === v.id) +
            '">' +
            e(v.name) +
            '</button>',
        )
        .join('') +
      '</div>' +
      spread(
        picture(c) +
          body(
            '<p class="kicker">' +
              e(c.industry) +
              '　／　持股 ' +
              e(d.stake) +
              '%</p><h2 class="section-title">' +
              e(c.name) +
              '的产品现场</h2><p>' +
              e(c.product) +
              '</p>' +
              note(
                '签约时的约定：' +
                  c.commitments.find((x) => x.id === d.commitment).label +
                  '。' +
                  (d.fulfilled ? '你已经兑现了这项承诺。' : '创始人会在季末回看这项约定。'),
              ) +
              '<div class="action-row">' +
              btn(
                'editProduct',
                used ? '本轮改版已交付' : '亲自改产品',
                'primary',
                c.id,
                used || !canWorkshop,
              ) +
              '</div><small>交付占用 ' +
              k.workshopTime +
              ' 个工作日及 ' +
              money(k.workshopCost) +
              '元试点经费。' +
              (!used && !canWorkshop ? '本季余量不足。' : '') +
              '</small>' +
              d.actions.map((a) => note(a.summary || a.text || a.label)).join(''),
          ),
        '<p class="kicker">合伙人日程</p><h2>还有哪些事能做？</h2>' +
          c.growth
            .map((x) => {
              const done = d.actions.some((a) => a.id === x.id);
              return (
                '<button class="choice" data-action="growth" data-id="' +
                e(x.id) +
                '" ' +
                (done || state().cash < x.cost || state().time < x.time ? 'disabled' : '') +
                '><strong>' +
                e(x.label) +
                '</strong><small>' +
                e(x.summary) +
                '</small><small>' +
                e(x.time) +
                ' 天 · ' +
                money(x.cost) +
                '元' +
                (done ? ' · 已完成' : '') +
                '</small></button>'
              );
            })
            .join('') +
          '<div class="action-stack">' +
          (state().phase === 'deal'
            ? btn('desk', '继续会面', 'ghost')
            : btn('endOpsPrompt', '结束经营，进入退出窗口', 'ghost')) +
          '</div>',
      )
    );
  }
  function exitPage() {
    const c = holdings().find((c) => !state().deals[c.id].exit);
    if (!c) return report();
    const d = state().deals[c.id];
    return (
      chapter('决定何时离场', c.name + '　／　退出窗口', 2) +
      spread(
        picture(c) + body('<h2 class="section-title">' + e(c.name) + '</h2>' + note(d.news || d.reason)),
        '<p class="kicker">持仓处置</p><h2>这张支票的下一站</h2>' +
          metrics([
            ['最初投入', money(d.invested)],
            ['持股', d.stake + '%'],
          ]) +
          Fund.exitOptions(state(), c.id)
            .map(
              (x) =>
                '<button class="choice" data-action="exit" data-id="' +
                x.id +
                '"><strong>' +
                e(x.label) +
                (x.value != null ? ' · ' + money(x.value) + '元' : '') +
                '</strong><small>' +
                e(x.summary) +
                '</small></button>',
            )
            .join(''),
      )
    );
  }
  function report() {
    const r = Fund.report(state());
    return (
      chapter('合伙人季报', '第一期基金　／　最终结算', 3) +
      '<section class="result"><p class="kicker">基金结算</p><h2 class="hero-title">' +
      e(r.title) +
      '</h2><p class="lead">' +
      e(r.summary) +
      '</p>' +
      metrics([
        ['起始资本', money(Fund.constants.cash)],
        ['结余现金', money(r.cash)],
        ['留存股权', money(r.holdings)],
        ['期末净值', money(r.nav)],
        ['总回报', (r.rate > 0 ? '+' : '') + num(r.rate) + '%'],
      ]) +
      '</section><section class="queue"><h2>三家公司的后来</h2><div class="end-list">' +
      r.companies
        .map(
          (x) =>
            '<article class="end-card"><img src="assets/' +
            x.id +
            '.webp" alt=""><div><small>' +
            e(statusText[x.status]) +
            '</small><h3>' +
            e(x.name) +
            '</h3><p>' +
            e(x.news) +
            '</p>' +
            (x.exit ? '<p>' + e(x.exit.reason) + '</p>' : '') +
            (x.status === 'owned'
              ? '<strong>出资 ' + money(x.invested) + '元　·　经营支出 ' +
                money(x.actions.reduce((total, action) => total + action.cost, 0)) +
                '元　·　期末价值 ' + money(x.value) + '元　·　项目盈亏 ' +
                (x.profit > 0 ? '+' : '') + money(x.profit) + '元</strong>'
              : '') +
            '</div></article>',
        )
        .join('') +
      '</div></section><div class="action-row">' +
      btn('restartPrompt', '再开一期基金', 'primary') +
      btn('journal', '翻阅投资手记', 'ghost') +
      '</div>'
    );
  }
  function render(scroll = true) {
    const s = state();
    const deskLabel = { receipt: '会面回信', workshop: '亲自改版', portfolio: '投后经营' };
    document.getElementById('weekLabel').textContent = deskLabel[session.screen] || phaseNames[s.phase];
    document.getElementById('cashLabel').textContent = money(s.cash) + '元';
    document.getElementById('timeLabel').textContent = num(s.time) + ' 天';
    if (session.screen === 'workshop') {
      const id = session.focus;
      if (s.deals[id]?.status === 'owned' && ['deal', 'operations'].includes(s.phase)) {
        app.innerHTML =
          chapter('产品改版现场', firm(id).name + '　／　现场试用', 1) + '<div id="workshopHost"></div>';
        Workshop.open(
          document.getElementById('workshopHost'),
          id,
          (payload) => {
            const out = Fund.workshop(s, id, { ...payload, score: payload.quality });
            if (!out.ok) {
              show('暂时无法交付', note(out.message));
              return;
            }
            delete session.drafts[id];
            go('portfolio');
            show(payload.release === 'rollout' ? '上线交付记录' : '试点交付记录', note(out.message));
          },
          () => go('portfolio'),
          {
            draft: session.drafts[id],
            onDraft: (draft) => {
              session.drafts[id] = draft;
              save();
            },
          },
        );
        if (scroll) window.scrollTo(0, 0);
        return;
      }
      session.screen = 'desk';
    }
    let html;
    if (session.screen === 'receipt' && session.receipt) html = receipt();
    else if (s.phase === 'complete') html = report();
    else if (s.phase === 'exit') html = exitPage();
    else if ((session.screen === 'portfolio' || s.phase === 'operations') && holdings().length)
      html = portfolio();
    else if (session.screen === 'meet') html = meeting();
    else if (session.screen === 'offer') html = offerPage();
    else html = desk();
    app.innerHTML = html + (storageFailed ? note('浏览器禁止了本地存档。你仍可在本页完成这局。') : '');
    updateTerms();
    if (scroll) {
      window.scrollTo(0, 0);
      app.focus({ preventScroll: true });
    }
  }
  function go(screen, focus) {
    session.screen = screen;
    if (focus) session.focus = focus;
    save();
    render();
  }
  function show(title, html) {
    dialogContent.innerHTML = '<h2>' + e(title) + '</h2>' + html;
    if (!dialog.open) dialog.showModal();
  }
  function close() {
    if (dialog.open) dialog.close();
  }
  function journal() {
    const log = state().log;
    show(
      '投资手记',
      '<p>本季你的决定、创始人的回应和公司的进展。</p>' +
        (log.length
          ? log
              .slice()
              .reverse()
              .map(
                (x) =>
                  '<div class="journal-entry"><small>' +
                  e(x.company) +
                  '</small><p>' +
                  e(x.text) +
                  '</p></div>',
              )
              .join('')
          : note(
              '本季还未落笔。基金有 160 万元和 10 个工作日；三场会面后，持股公司的经营与退出决定最终回报。',
            )) +
        (storageFailed ? note('当前浏览器未允许保存，离开后可能丢失进度。') : ''),
    );
  }
  function restartPrompt() {
    show(
      '重新开始这期基金？',
      '<p>当前这一局的资金、手记和产品草稿会被新记录覆盖。</p><div class="action-row">' +
        btn('restart', '重新开局', 'primary') +
        btn('dismiss', '继续当前一局', 'ghost') +
        '</div>',
    );
  }
  function recordDeal(result, id) {
    if (!result.ok) {
      show('这份条款还不能递交', note(result.message));
      return;
    }
    session.offer = null;
    session.receipt = { id, text: state().deals[id].reason || result.message };
    go('receipt');
  }
  function act(action, id) {
    const s = state();
    switch (action) {
      case 'desk':
        return go('desk');
      case 'meet':
        return go('meet');
      case 'offerPage':
        return go('offer');
      case 'portfolio':
        return go('portfolio');
      case 'manage':
        return go('portfolio', id);
      case 'editProduct':
        return go('workshop', id);
      case 'journal':
        return journal();
      case 'restartPrompt':
        return restartPrompt();
      case 'dismiss':
        return close();
      case 'restart':
        close();
        session = fresh();
        save();
        return render();
      case 'investigate': {
        const r = Fund.investigate(s, id);
        save();
        render(false);
        if (!r.ok) show('调查日程', note(r.message));
        else {
          const result = app.querySelector('[data-evidence="' + id + '"]');
          result?.focus({ preventScroll: true });
        }
        return;
      }
      case 'talk': {
        const r = Fund.talk(s, id);
        save();
        render(false);
        if (!r.ok) show('会面记录', note(r.message));
        return;
      }
      case 'commit':
        session.offer.commitment = id;
        save();
        render(false);
        return;
      case 'sendOffer': {
        const c = current();
        return recordDeal(Fund.offer(s, session.offer), c.id);
      }
      case 'passPrompt':
        return show(
          '婉拒' + current().name + '？',
          '<p>对方会继续融资。你可以在季末看到这家公司后来的消息。</p><div class="action-row">' +
            btn('pass', '婉拒并记入手记', 'primary') +
            btn('dismiss', '再考虑一下', 'ghost') +
            '</div>',
        );
      case 'pass': {
        close();
        const c = current();
        return recordDeal(Fund.pass(s), c.id);
      }
      case 'growth': {
        const r = Fund.operate(s, session.focus, id);
        save();
        render(false);
        return show(r.ok ? '经营回信' : '经营日程', note(r.message));
      }
      case 'endOpsPrompt':
        return show(
          '结束本季经营？',
          '<p>之后将依次决定每家持仓公司的退出方式。</p><div class="action-row">' +
            btn('endOps', '进入退出窗口', 'primary') +
            btn('dismiss', '留在工作室', 'ghost') +
            '</div>',
        );
      case 'endOps': {
        close();
        const r = Fund.closeOperations(s);
        if (!r.ok) return show('经营日程', note(r.message));
        return go('desk');
      }
      case 'exit': {
        const c = holdings().find((c) => !s.deals[c.id].exit);
        const r = Fund.exit(s, c.id, id);
        save();
        render();
        return show(c.name + ' · 退出记录', note(r.message));
      }
    }
  }
  document.addEventListener('click', (ev) => {
    const target = ev.target.closest('[data-action]');
    if (target && !target.disabled) act(target.dataset.action, target.dataset.id);
  });
  app.addEventListener('input', (ev) => {
    const key = { offerAmount: 'amount', offerEquity: 'equity' }[ev.target.id];
    if (key) {
      session.offer[key] = ev.target.value === '' ? null : Number(ev.target.value);
      save();
      updateTerms();
    }
  });
  document.getElementById('journalBtn').onclick = journal;
  document.getElementById('restartBtn').onclick = restartPrompt;
  document.getElementById('closeDialog').onclick = close;
  render(false);
})();
