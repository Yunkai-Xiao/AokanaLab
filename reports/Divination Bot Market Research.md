# Divination / Astrology Chatbots: Market Research

*9 December 2026. Goal: build a divination bot for a female audience and monetise through e-commerce (crystals, bracelets, collectibles).*

## How to read this report

The research ran 5 search angles, fetched 23 sources, extracted 100 claims and adversarially verified the top 25 (3 independent checks each; all 25 survived). Each statement below carries one of four evidence tags:

| Tag | Meaning |
|---|---|
| **[V]** | Verified: survived 3-of-3 adversarial checks against the source |
| **[S]** | Single source: read from a fetched page, not adversarially checked |
| **[Q]** | Quick follow-up search: from search-result summaries, source page not opened |
| **[I]** | My inference from the above |

Company-reported figures are flagged as such. "Users" at Nebula and Cece means cumulative registrations or downloads, not active users.

## Bottom line

1. **AI chat is not where incumbents make money.** The two largest players, Nebula (West) and Cece/测测 (China), earn from human advisors billed per minute and from auto-renewing subscriptions sold through cheap "personalised reading" funnels. [V]
2. **That model is now a liability.** The FTC sued Nebula's parent group in June 2026 over subscription practices; Cece has roughly 800 to 1,000 consumer complaints and individual loss stories of RMB 40,000 and more. [V]
3. **The reading-to-crystal loop is real but unmeasured.** In early 2025 DeepSeek bazi readings prescribed specific crystal bracelets and sent buyers into Douyin livestreams. Nobody has published conversion, margin after returns, or repeat-purchase data for a bot-led store. [V]
4. **Building the bot is cheap; getting users is the hard part.** Indie builders report costs near $0.001 per reading and almost no revenue. [S]
5. **The opening:** a bot that computes charts deterministically, sells transparent one-off products instead of subscription traps, and makes no healing claims. This is a hypothesis to test, not a proven model. [I]

## 1. Who the customer is

**United States (Pew, 9,593 adults, fielded October 2024)** [V]

- 30% of adults consult astrology, tarot or a fortune teller at least once a year (28% astrology, 11% tarot, 6% fortune teller).
- 37% of women consult astrology yearly; 46% of women aged 18 to 49.
- 43% of women aged 18 to 49 say they believe in astrology, against 27% of all adults.
- Most use is casual: 20% of adults engage "just for fun" against 10% for "helpful insights". Only 6% take part weekly, and 1% rely on it heavily for major decisions.

**China**

- Cece reports 75% to 85% female users, 80% in tier-1/2 cities, core age 18 to 35 (company-reported). [S]
- Douyin crystal livestream viewers were 77.6% and 83.6% female at two example sellers. [V]
- On Douyin, 18-to-30-year-olds reportedly account for about 80% of crystal sales, over 70% women. [S]

**What this means:** the audience is large and female, but most of it treats divination as entertainment. Design for low-commitment use, with a smaller high-intent core. That core spends the most and is also where the documented harm cases come from. [I]

## 2. How incumbents make money

| Player | Model | Scale | Evidence |
|---|---|---|---|
| **Nebula** (OBRIO / Genesis Tech) | Marketplace of human astrologers and psychics, per-minute chat, plus auto-renewing subscriptions. Free intro chat is the hook. | ~$40-50M annual revenue and "30M users" in 2023, company-reported | [V] |
| **Cece / 测测** (心言集团) | 26,000 contracted human advisors on per-minute voice calls paid in in-app coins; membership at RMB 9.9 first month, then RMB 25/month | ~55M registered users (end 2025); revenue "hundreds of millions RMB"; only "several hundred thousand" paying members; profitable since 2019, all company-reported | [V] scale, [S] pricing and revenue |
| **CHANI** | Subscription only ($11.99/month, $107.99/year), no ads, no venture capital, all content written by human astrologers | ~$14M annual revenue (Inc. estimate relayed by a blog), 2M+ downloads | [S] |
| **Co-Star** | Freemium with in-app purchases; "The Void" AI Q&A since 2023 | ~$21M raised; ~$296,500 U.S. in-app revenue in July 2024 (ranked third); reportedly acquired by Midjourney in July 2026 | [Q] |
| **Astrology & Palmistry Coach** | Weekly/monthly/yearly subscriptions with a short trial | ~$14M of the $39.7M U.S. top-10 spend in 2019 | [V] |

Points worth copying or noting:

- **Human contact is the high-revenue product.** Nebula's CEO said AI is used for reminders and notifications because it is not "empathetic enough" for readings. [V]
- **Low entry price, then renewal.** Secondary coverage describes a Nebula funnel of a $5 "personalised reading" renewing at about $45 per 30 days. Cece uses RMB 9.9 then RMB 25. [V] [S]
- **A brand can win on trust.** CHANI charges a plain subscription, positions against AI-generated content, and reportedly grew about 50% a year. [S]
- **Reach is not revenue.** Co-Star is the best-known brand yet ranks behind lesser-known subscription apps on revenue. [Q] [V]
- **Paid Facebook ads started Nebula;** it claimed about 50% organic traffic by late 2023 (single unverified data point). [V]

**Market size:** no current figure survived checking. The only solid number is a 2019 Sensor Tower estimate ($39.7M U.S. spend in the top 10 apps, up 64.7%), which excludes web billing and advisor marketplaces. Market-research-firm projections found in searches are unsourced and I have left them out. [V]

## 3. How the bots are built

- **Compute the chart in code; let the LLM only interpret.** Cantian AI's open-source Bazi MCP server exists because general LLMs often get chart calculation wrong. [V] A vendor test found a frontier LLM off by a mean of 8.3 degrees on fast-moving bodies when drawing a birth chart unaided, with the Ascendant in the wrong sign. [S]
- **Validate the LLM output.** One Telegram bot rejects rewrites that mention planets absent from the computed chart; this triggers on 2% to 3% of outputs. [S]
- **Memory:** re-inject the saved chart JSON as system context on every turn. [S]
- **Licensing trap:** Swiss Ephemeris, the usual Western calculation engine, is AGPL. A commercial web service needs a paid licence, a hosted API, or another library. [S]
- **Cheap entry point:** Cantian launched as a custom GPT in the GPT Store before building its own site and app. [V]
- **Running cost is negligible:** about $0.001 per reading and under $5 a month on DeepSeek plus Vercel's free tier (self-reported, pre-traffic). [S]

**Indie reality check** [S]

| Project | Usage after ~30 days | Revenue |
|---|---|---|
| CosmoCast (Telegram, 13 systems) | 83 users, DAU/MAU ~9%, 1 referral | None; not attempted |
| KundliAI (India, Hindi SEO) | 10,000+ charts, 55-65 daily users | One payment of Rs 99 (~$1) |

Both founders conclude that distribution, not the product, is the bottleneck. KundliAI's founder claims local-language content draws about 3x the engagement of English.

## 4. The reading-to-crystal loop

**What is documented**

- In early 2025, DeepSeek readings prescribed specific stones and bead counts from a user's bazi. Buyers arrived in livestream rooms citing AI advice, and merchants listed "DeepSeek private custom" bracelets, one with 3,000+ units sold. Causation is anecdotal and the effect may not have lasted beyond that viral peak. [V]
- Human sellers already run this loop: a one-to-one chart and five-elements reading, then a custom-strung bracelet. Part of the price premium is the bundled reading. [S]
- Douyin single-day crystal livestream sales grew nearly 10x in the year to February 2025; two creators each passed RMB 100M cumulative sales (third-party modelled, gross of returns). [V]

**Pricing and margin signals** [S unless marked]

| Signal | Figure |
|---|---|
| Obsidian bracelet, wholesale vs retail | RMB 20-30 vs ~RMB 200 (anecdotal) [V] |
| Honest retail gross margin | 20% to 30%; above 70% only when goods are misgraded |
| Origin-focused sellers | Under RMB 200 per item |
| Metaphysics-positioned sellers | RMB 1,000 to 10,000+ per bracelet |
| Best-selling band by units | RMB 50-100 (29% of units) |
| Largest share of sales value | Items above RMB 2,000 |
| High-ticket bundle | RMB 6,998 "wealth and career" crystal set, 381 sold in one livestream |
| Return rates | Reportedly above 90% in some Douyin jewellery rooms [V] |

**Supply:** Donghai County, Jiangsu, reports crystal transactions above RMB 46 billion in 2024, with cross-border e-commerce at about 65% of 2023 volume. [S]

**Overseas:** TikTok Shop crystal sellers exist at scale (one reported above $1M GMV in two months; listings from $2 flash sales to $10 grab bags), but the evidence is seller blogs and third-party estimates, and SCMP reports overseas buyers pulling back. [Q]

**What this means:** metaphysical framing is what lifts the price from under RMB 200 to over RMB 1,000, and it is also where the compliance and fraud risk sits. Margin after returns is the number to find out first. [I]

## 5. What is wrong with existing products

**Subscription traps (U.S.)** [V]
The FTC complaint (June 2026, N.D. Cal.) alleges a free or low one-time price with auto-renewal buried in fine print, added charges without consent, missing cancellation options, and charges after cancellation. A court temporarily halted the enterprise. These are allegations against the group's products collectively; the roughly $250M cited is not Nebula-specific.

**Per-minute emotional dependence (China)** [V]
Cece complaints on Heimao (861 as of 3 March 2026) cite induced spending, false advertising, refund difficulty and uneven advisor quality. One user reported spending over RMB 40,000 on readings promising an ex would return. These are unadjudicated self-reports.

**Crystal efficacy claims (UK)** [V]
The ASA says it has seen no evidence that crystal therapy treats medical conditions. It ruled even a generic reference to the "healing power" of crystals misleading, and a contradictory disclaimer did not fix it.

**China's official stance**
State media describe "AI fortune-telling" as a money-extraction chain (the Xinhua quote dates from 2019, before LLMs). [V] The Cyberspace Administration ran AI-misuse campaigns in 2025 and 2026 that removed thousands of mini-programs and apps; I found no rule aimed specifically at LLM fortune-telling. [Q] Douyin and Xiaohongshu label the "DeepSeek算命" topic entertainment-only with a fraud warning. [S]

**App Store saturation**
Apple's guideline 4.3(b) reportedly lists fortune-telling apps among categories rejected unless meaningfully different, and was tightened in June 2026. Developers report rejections of astrology apps as duplicates. Check the current guideline text before committing to a native iOS app. [Q] [S]

**Social platform automation**
One builder's Instagram/Threads account was disabled for fully automated posting, not for astrology content. [S]

## 6. Opportunities for a new entrant

All of this section is inference. [I]

1. **Accuracy as a claim.** Deterministic chart engine, LLM for interpretation only, validation on output. Generic chatbots cannot make this claim.
2. **Sell products, not minutes.** Free or cheap entertainment-grade readings leading to a transparent one-off purchase. This avoids both the FTC subscription pattern and the Cece dependence pattern.
3. **Symbolic, not medical.** Product copy framed as ritual, aesthetic and personal meaning. No health, healing or guaranteed-outcome wording.
4. **Guardrails as a feature.** No promised reconciliation dates, visible spending limits, plain cancellation. Incumbents' complaint records make this a differentiator.
5. **Skip the native app first.** Test on web, a GPT Store listing, or Telegram. App Store review is hostile to the category and distribution is the real constraint.
6. **Narrow language and culture.** Bazi-based crystal matching for an English-speaking audience, sourced from Donghai, is less crowded than either generic Western astrology or the domestic Chinese livestream market.

## What the research did not answer

- **Unit economics of a bot-led crystal store:** reading-to-purchase conversion, average order value, gross margin after returns, repeat rate. No published figure exists; a small paid test is the only way to get them.
- **Current market size**, and per-user revenue at Co-Star, The Pattern, Sanctuary, Moonly, Labyrinthos, 准了, 问真八字 and 灵机文化.
- **Exact platform rules** at WeChat, Douyin, Xiaohongshu, Google Play and TikTok Shop for divination content and "luck-changing" products.
- **Whether AI-referred crystal demand persisted** after the early-2025 peak.
- Character.AI, Discord and WhatsApp divination bots, and Shopify crystal stores, were not covered.

## Sources

Verified [V]
- Pew Research Center, 21 May 2025: https://www.pewresearch.org/religion/2025/05/21/3-in-10-americans-consult-astrology-tarot-cards-or-fortune-tellers/
- Sensor Tower, 2019 astrology app revenue: https://sensortower.com/blog/astrology-apps-2019-revenue-downloads
- Tech.eu on OBRIO/Nebula, 5 December 2023: https://tech.eu/2023/12/05/obrio/
- FTC press release, 17 June 2026: https://ftc.gov/news-events/news/press-releases/2026/06/ftc-sues-stop-sprawling-enterprise-operating-unlawful-subscription-schemes
- Cece coverage: https://www.36kr.com/p/3699586209443457 , https://www.donews.com/news/detail/1/6440127.html , https://www.donews.com/news/detail/1/6471211.html , https://www.donews.com/news/detail/1/6488429.html
- Cantian AI Bazi MCP: https://github.com/cantian-ai/bazi-mcp
- DeepSeek and crystals: https://www.tmtpost.com/7463218.html , https://www.huxiu.com/article/3992201.html , https://finance.sina.cn/stock/jdts/2025-12-19/detail-inhcicep7795531.d.html?vt=4
- ASA crystal therapy guidance and ruling: https://www.asa.org.uk/advice-online/health-crystal-therapy.html , https://www.asa.org.uk/rulings/Spirit-Walker-Crystals-A13-221910.html

Single source [S]
- CHANI: https://www.builtbyfoundry.io/blog/chani-nicholas-chani-astrology-app
- Cece product review: https://www.woshipm.com/evaluating/6391148.html
- Crystal commerce: https://www.woshipm.com/share/6237748.html , https://www.thepaper.cn/newsDetail_forward_29935512 , https://www.tmtpost.com/7442861.html
- Build logs: https://dev.to/shustyk/how-i-built-a-multi-system-astrology-bot-in-python-and-what-meta-banned-me-for-1j4e , https://dev.to/song_jack_599ca99593afc8a/how-i-built-a-global-ai-fortune-telling-website-as-a-one-person-company-296i , https://www.indiehackers.com/post/30-days-10-000-kundlis-first-revenue-building-indias-first-ai-astrology-platform-solo-f1a7b3d70b
- Technical: https://roxyapi.com/blogs/ai-chatbot-hallucinates-birth-charts-grounding , https://huggingface.co/blog/rajdeep-dev/how-to-build-an-ai-astrology-app
- App Store rejection thread: https://developer.apple.com/forums/thread/852875

Quick search [Q]
- Statista, U.S. horoscope app revenue: https://statista.com/statistics/1451664/top-horoscope-apps-us-market-revenue
- Co-Star funding: https://www.axios.com/2021/04/14/astrology-app-co-star-raises-15-million-funding
- App Store guideline changes: https://www.macrumors.com/2020/03/04/apple-shares-updated-app-store-guidelines/ , https://macrumors.com/2026/06/09/app-store-guidelines-low-quality-apps/
- TikTok Shop crystals: https://www.echotik.live/blog/gmv-dollar750000-this-small-tiktok-shop-in-the-us-attracts-a-million-followers-by-selling-stones-or-echotik-product-insight-clqx6r6z050461wpevet0sm2g/ , https://www.scmp.com/economy/china-economy/article/3297792/out-luck-how-global-downturn-took-shine-chinas-crystal-industry
- CAC AI campaigns: https://www.news.cn/politics/20250620/b71eab9b1d7d43bd9eca8846bbe7ca71/c.html , https://www.news.cn/politics/20260430/5a335918ff184d098c169c3dc0401508/c.html
