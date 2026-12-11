# 01 · Demand signals and buyer segments (US and Canada)

Research date: 11 December 2026. Scope: the four product types under study (LED light-up acrylic, plain acrylic, NFC, metal), compared with ordinary business cards and digital (app-based) cards.

Evidence labels used throughout:
- **fetched**: I opened the page and read the number on it.
- **snippet**: I saw it only in a search-result snippet or a shopping ad and did not open the page.
- **computed**: I calculated it myself; the formula is shown.
- **weak**: vendor marketing, press-release "market research", SEO/AI content farms, or a self-selected poll. Read these as directional only.

Reddit comments are paraphrased rather than copied, to keep long quotations out of this file.

---

## 1. Question

Is there real, current demand in the US and Canada for each of the four card types? Is it growing or shrinking, and who buys?

## 2. Method

### 2.1 Tools and sources
- **Google Trends** (trends.google.com, Classic Explore), read in a browser. The weekly tables came from page text, so the values below are exact Trends index values, not estimates read off a chart.
  - US, past 5 years, set A: `business cards, digital business card, metal business cards, NFC business card, LED business card`. URL: https://trends.google.com/trends/explore?date=today%205-y&geo=US&q=business%20cards,digital%20business%20card,metal%20business%20cards,NFC%20business%20card,LED%20business%20card&hl=en
  - US, past 5 years, set B: `acrylic business cards, metal business cards, NFC business card, digital business card, clear business cards`. URL: https://trends.google.com/trends/explore?date=today%205-y&geo=US&q=acrylic%20business%20cards,metal%20business%20cards,NFC%20business%20card,digital%20business%20card,clear%20business%20cards&hl=en
  - US, past 12 months, set C: `acrylic business cards, metal business cards, NFC business card, light up business card, LED business card`. URL: https://trends.google.com/trends/explore?date=today%2012-m&geo=US&q=acrylic%20business%20cards,metal%20business%20cards,NFC%20business%20card,light%20up%20business%20card,LED%20business%20card&hl=en
  - Canada, past 5 years, set D: `business cards, digital business card, metal business cards, NFC business card, acrylic business cards`. URL: https://trends.google.com/trends/explore?date=today%205-y&geo=CA&q=business%20cards,digital%20business%20card,metal%20business%20cards,NFC%20business%20card,acrylic%20business%20cards&hl=en
  - US, past 5 years, control set E: `business cards, vistaprint, flyers, custom stickers, business card design`. URL: https://trends.google.com/trends/explore?date=today%205-y&geo=US&q=business%20cards,vistaprint,flyers,custom%20stickers,business%20card%20design&hl=en
  - Yearly and seasonal averages were computed with a small Python script over the weekly values (262 weeks, 5 Dec 2021 to 6 Dec 2026).
- **Keyword volumes**: RankHero keyword pages, an Etsy SEO tool that also publishes Google search volumes with a per-country split. The volumes come in Google Keyword Planner's rounded buckets (9,900 / 12,100 / 14,800 ...), so they are probably Keyword Planner data resold. Opened in a browser because WebFetch returned 403.
- **Reddit**: Reddit blocks the browser extension and WebSearch's domain filter. I found threads through Google result pages, then read them through the Apify web-fetch tool.
- **TikTok** discover pages, read through Apify web-fetch. **YouTube** search result pages, read in the browser.
- Survey and market pages: Vistaprint, ContentGrip (Adobe Express survey), TechCrunch (Blinq), IBISWorld, Cognitive Market Research.

### 2.2 Searches run (main ones)
- WebSearch: metal business cards search volume trend 2025; NFC business card Google Trends growth exploding topics; North America business card printing market size 2025; survey percent of professionals still use paper business cards 2025; "metal business cards" "search volume"; "nfc business card" search volume US; reddit realtors metal business cards; reddit NFC business card gimmick; reddit acrylic business cards tattoo; reddit light up / LED business card; Popl/Blinq/Linq users 2026; business cards market size 2025; NFC business card market size; Popl brokerage partnership.
- Google (in browser): reddit "metal business cards" realtor; reddit NFC business card worth it OR gimmick; reddit "acrylic business cards"; tiktok "light up business card" OR "LED business card"; "light up" acrylic business card LED (video tab); clear acrylic business cards lash tech OR nail tech OR tattoo artist.
- YouTube (in browser): LED light up business card; metal business cards; acrylic business cards.
- The shared WebSearch budget ran out near the end. Two last checks on what caused the spring-2026 spike were not run (see Gaps).

### 2.3 Pages that failed
| Page | Result |
|---|---|
| explodingtopics.com/topic/metal-business-cards, /nfc-business-card, /digital-business-card | 404 |
| rankhero.com keyword pages via WebFetch | 403 (worked in the browser) |
| rankhero.com/keywords/acrylic-business-cards, acrylic-business-card, led-business-card, clear-business-cards | 404 (no data page) |
| seodata.dev/keyword/acrylic-business-cards and led-business-card | "No data yet" (I did not click its paid or "Get data" lookup) |
| reddit.com in the browser, WebSearch with domain filter reddit.com | Blocked |
| old.reddit.com search via Apify | Redirected to login |
| lr.eu.psf.lt (Reddit mirror) | TLS error |
| DuckDuckGo HTML, Bing | Bot challenge. Not bypassed; stopped. |
| Apify rag-web-browser | Timed out |
| TikTok search page | Server error |
| TikTok discover slugs acrylic-business-cards, light-up-business-card, led-business-card, nfc-business-card | "Page not available" (redirected to home) |
| amazon.com search | Blocked in the browser; Apify fetch timed out |
| cognitivemarketresearch.com business card report | Opened, but all figures are locked ("xxxx") |

---

## 3. Key findings (short version)

1. **Metal is the largest of the four by search demand, but it is flat.** "metal business cards" has about 9,900 searches/month worldwide, 6,600 of them in the US (CPC $3.88). Its Trends index was flat from 2022 to 2025 and is back at 2024 levels in autumn 2026.
2. **NFC is similar in size but crowded by platforms.** "nfc business card" has about 14,800/month worldwide, only 5,400 in the US (CPC $2.00). Rising related queries are brand names: Popl, Blinq, Linq, Dot. Digital-card apps are the real substitute: Blinq claims 2.5M users, 80% of its customers in the US.
3. **Plain acrylic and LED light-up are tiny.** "acrylic business cards" averages 0–1 on the same Trends scale where metal averages 3–16, and no keyword tool has a volume page for it. "LED business card" interest rose from late 2025 to spring 2026 and has since collapsed to about 1. LED business-card videos on YouTube get 51–1,200 views each.
4. **Overall paper business-card interest is flat, not growing.** The US Trends index for "business cards" averaged 41.9 in Sep–Nov 2026, against 40.9 in Sep–Nov 2024. A one-off surge between mid-2025 and mid-2026 (peak in April 2026) has unwound, and its cause is unknown.
5. **Buyers who show up in the evidence:** realtors (most discussed, but many have moved to digital cards, and brokerages control or supply cards); beauty techs (lash, nail, esthetician), who are targeted with clear/frosted plastic cards; B2B event networkers (NFC with CRM sync); luxury and high-ticket sellers (metal, led by one viral jet broker); and DIY laser-engraving hobbyists, who make metal and acrylic cards themselves and so compete with a store.

---

## 4. Search demand

### 4.1 Monthly Google search volumes (RankHero; Keyword Planner buckets)

| Keyword | Global avg/month | US | Canada | CPC (USD) | Monthly pattern (Nov 2025 – Oct 2026) | Page / access |
|---|---|---|---|---|---|---|
| business cards | 550,000 | 301,000 (55%) | 22,200 (4%) | $5.22 | 550K most months; Dec 2025 450K; Mar–Apr 2026 673K | https://www.rankhero.com/keywords/business-cards · fetched (page "Updated Nov 16, 2026") |
| digital business card | 49,500 | 27,100 (55%) | n/a | $3.88 | 40,500–49,500 | https://www.rankhero.com/keywords/digital-business-card · fetched |
| nfc business card | 14,800 | 5,400 (36%) | n/a (UK 1,000) | $2.00 | 14,800 Nov–Jan; 22,200 Feb 2026; 18,100 Mar; 12,100 Apr–Jun; 14,800 Jul–Oct | https://www.rankhero.com/keywords/nfc-business-card · fetched |
| metal business cards | 9,900 | 6,600 (67%) | n/a | $3.88 | 9,900 most months; Dec 2025 8,100; Mar 2026 12,100 | https://www.rankhero.com/keywords/metal-business-cards · fetched |
| acrylic business card(s) | no page | – | – | – | – | 404 |
| LED / light up business card | no page | – | – | – | – | 404 |

Notes:
- The RankHero metal and NFC pages say "Not enough data yet" for the Etsy side, but they still show the Google volume, country split and monthly figures above.
- The 12-month volume series for metal and NFC is **flat** from Nov 2025 to Oct 2026 (Oct 2026 = Nov 2025). The only bump is a one- or two-bucket rise in Feb–Mar 2026.

### 4.2 Estimated volumes where no tool page exists (computed)

From Trends set C (US, 12 months), the average index values are acrylic 1, metal 16, NFC 15, light up 2, LED 18. Source: set C URL above; fetched.

| Keyword | Formula | Estimate (US searches/month) | Confidence |
|---|---|---|---|
| acrylic business cards | (1 / 16) × 6,600 | ≈ 410 (because of Trends rounding, anything from about 200 to 620 is plausible) | Low |
| light up business card | (2 / 16) × 6,600 | ≈ 825 (about 410 to 1,240); most weeks are 0 | Low |
| LED business card | Not estimable | – | The rising related queries for this term include "american express business gold card", "chase business credit card" and "amazon business american express card", so its Trends line mixes in credit-card searches |

Share of premium head terms in US business-card searches (computed): (6,600 metal + 5,400 NFC + about 410 acrylic + about 825 light-up) / 301,000 "business cards" ≈ 13,235 / 301,000 ≈ **4.4%**. This counts head terms only; long-tail and brand searches such as "popl" and "linq" are excluded.

### 4.3 Google Trends, US, 5 years: yearly and seasonal averages (computed)

Set A ("business cards" is the scale reference; peak week 12 Apr 2026 = 100):

| Term | CY2022 | CY2023 | CY2024 | CY2025 | 2026 (Jan 4–Dec 6) | Sep–Nov 2024 | Sep–Nov 2025 | Sep–Nov 2026 |
|---|---|---|---|---|---|---|---|---|
| business cards | 50.9 | 50.2 | 42.9 | 52.6 | 66.5 | 40.9 | 60.7 | 41.9 |

Set B (its own scale; "digital business card" in the week of 29 Mar 2026 = 100):

| Term | CY2022 | CY2023 | CY2024 | CY2025 | 2026 (Jan 4–Dec 6) | Sep–Nov 2024 | Sep–Nov 2025 | Sep–Nov 2026 |
|---|---|---|---|---|---|---|---|---|
| digital business card | 10.5 | 12.0 | 11.7 | 23.0 | 31.3 | 11.8 | 35.2 | 14.8 |
| metal business cards | 2.9 | 3.1 | 3.0 | 3.4 | 6.1 | 2.9 | 4.2 | 2.8 |
| NFC business card | 1.2 | 1.5 | 1.4 | 1.8 | 5.5 | 1.2 | 2.5 | 1.2 |
| acrylic business cards | 5-year average 0 (Trends-rounded); never above 2 | | | | | | | |
| clear business cards | 5-year average 1; its rising related queries are credit-card searches, so it is not usable | | | | | | | |

Formula: the arithmetic mean of the weekly index values whose week-start date falls in the window. Seasonal windows use the same months in each year, to avoid confusing seasonality with trend. Source URLs are in 2.1; fetched; averages computed.

Reading:
- **Metal**: flat for 4 years (2.9 → 3.4). Autumn 2026 (2.8) equals autumn 2024 (2.9).
- **NFC**: tiny and flat, apart from the spring-2026 spike. Autumn 2026 (1.2) equals autumn 2024 (1.2).
- **Digital (app) cards**: the only term with a structural rise. It doubled in mid-2025 (Jun–Nov 2025: 18 → 56), and autumn 2026 (14.8) is still about 25% above autumn 2024 (11.8).
- **Generic "business cards"**: CY2024 was the low year (42.9). Autumn 2026 (41.9) is back to that level.

### 4.4 Google Trends, US, 12 months, set C (weekly values, selected)

| Week starting | acrylic | metal | NFC | light up | LED |
|---|---|---|---|---|---|
| 7 Dec 2025 | 0 | 10 | 8 | 0 | 11 |
| Pre-spike average, 7 Dec 2025 – 15 Mar 2026 (15 weeks, computed) | 0 | 12.5 | 10.5 | 1.1 | 13.0 |
| 29 Mar 2026 (peak) | 4 | 32 | 100 | 8 | 71 |
| 12 Apr 2026 | 0 | 43 | 60 | 11 | 82 |
| 30 Aug 2026 | 0 | 11 | 6 | 0 | 5 |
| Average, 6 Sep – 29 Nov 2026 (13 weeks, computed) | 0 | 7.6 | 3.5 | 0.4 | 4.0 |
| 6 Dec 2026 (partial week) | 0 | 6 | 3 | 1 | 1 |

Source: set C URL; fetched. Rising related queries in this window: for metal, "vistaprint" +600%, "stainless steel business cards" +350%, "black metal business cards" +130%, "aluminum business cards" +70%; for NFC, "linq business card" +450%, "nfc keychain" +160%, "nfc google review card" +140%. Acrylic and light-up had too little data for Google to list related queries.

### 4.5 The spring-2026 spike (unexplained; treat with caution)
- Every card term rose and fell together: NFC peaked in the week of 29 Mar 2026, digital in the same week, and generic "business cards" on 12 Apr 2026 (US). In Canada, "business cards" peaked at 100 in the weeks of 8–15 Mar 2026 (set D). Source: the Trends URLs above; fetched.
- In control set E, "vistaprint" and "custom stickers" also rose in Feb–Apr 2026 (vistaprint 4 → 6–7; stickers 1 → 2–3), so a general print-search lift was under way.
- Keyword Planner buckets show a much smaller move: "business cards" went from 550K to 673K in Mar–Apr 2026 (+22%), "metal" from 9,900 to 12,100 in March, and "NFC" from 14,800 to 22,200 in February. Then NFC dropped to 12,100 for Apr–Jun. **Computed:** 673,000 / 550,000 − 1 = 22%.
- Conclusion: the Trends spike overstates real volume, and by Jul–Sep 2026 every term was back at or below its early-2025 level. I could not establish the cause because the search budget ran out. Leads I could not check: "dot cards" (+700%) and "linktree" (+750%) are rising related queries for "business cards", which points to NFC/link-in-bio products.

### 4.6 Canada (Trends set D)
- "business cards" (Canada) averaged 50.0 / 50.6 / 46.1 / 50.2 in CY2022–2025 and 71.1 in 2026 to date. Sep–Nov averages: 46.2 (2024), 56.1 (2025), 53.5 (2026). **Computed** from set D; fetched. Canada is still about 16% above autumn 2024, unlike the US.
- Metal, NFC and acrylic register **0 in most weeks** in Canada, and "digital business card" averages 2. Search volume for the niche terms is too small for Trends to measure. Canada is 22,200 of the 550,000 global "business cards" searches (4%) (RankHero, fetched).
- Canada's rising queries include "blank metal business cards" (Breakout), "metal business cards with qr code" (Breakout) and "best nfc business cards" (Breakout).

---

## 5. Social video signals

| Platform / page | Product | What is visible | Who posts | Access, date |
|---|---|---|---|---|
| TikTok discover "metal business cards" https://www.tiktok.com/discover/metal-business-cards | Metal | Page states "6.2M posts" (TikTok's own count, probably broad). Top items: The Jet Business "Why I have a metal business card" 500.6K likes (posted about 27 Jan 2025, decoded from video ID); engraven.card 34.5K likes / 286 comments (about 27 Sep 2026); others 2–537 likes | Mostly sellers (metal-card shops) and laser-machine affiliates (xTool, LaserPecker). One famous end user (a jet broker). | fetched; page updated 7 Dec 2026 |
| TikTok discover "clear business cards" https://www.tiktok.com/discover/clear-business-cards | Clear / acrylic / PVC | "255K posts". Top items 33–559 likes. Many Philippine print shops ("calling cards"). One US realtor post (about 4 Feb 2025) says her brokerage provides free Popl cards. One seller post tagged #lashtechbusinesscards (about 15 Sep 2026) | Sellers; one realtor | fetched; updated 7 Dec 2026 |
| TikTok discover slugs acrylic-business-cards, light-up-business-card, led-business-card, nfc-business-card | – | "Page not available". This is a weak sign that TikTok has not built a topic page; it does not prove there is no content. | – | fetched (failed) |
| YouTube search "metal business cards" https://www.youtube.com/results?search_query=metal+business+cards | Metal | Shorts: "Why I have a metal business card." 943K views (about 1 year old); "Metal QR Code Business Cards…" 216K (3 years); "ASMR Unboxing Metal Business Cards" 137K (5 years); "NFC mirror stainless steel business card" 32K (3 years); "Customized digital NFC gold metal business card" 15K (2 years) | Mostly sellers; one end user (jet broker) | fetched 11 Dec 2026 |
| YouTube search "acrylic business cards" https://www.youtube.com/results?search_query=acrylic+business+cards | Acrylic | "Acrylic Business Cards – RockDesign.com" 23K (6 years); "A blank acrylic tag → an $8+ digital business card" (xTool) 5.8K (4 months); "Custom UV Printed Acrylic Business Cards" 4K (1 year); 2.1K; 1.6K | Print shops, laser-machine marketing | fetched 11 Dec 2026 |
| YouTube search "LED light up business card" https://www.youtube.com/results?search_query=LED+light+up+business+card | LED | "1Card Glow White LED NFC Business Card | Lights Up on Every Tap" 1.2K views (3 months); "Led Business Card" 932 (3 years); "Light Up Business Card LED Blinking With UV Print For Promotion" 176 (6 years, apparently a supplier); 1Card Radiance 102; LED NFC guide 81; "Unique Light Up LED Name Card" 51 | Sellers / suppliers only | fetched 11 Dec 2026 |
| Google video tab, "light up" acrylic business card LED | LED | Results were almost all LED acrylic **signs**, not business cards | – | fetched 11 Dec 2026 |

Reading: metal has proven viral reach, though it is concentrated in one creator. Clear/acrylic content gets hundreds of likes at most. LED-card content is almost absent. The LED cards that do appear are mostly **battery-free "LED NFC" cards**, which light up from the phone's NFC field when tapped. That variant matters for the compliance and product angles because it has no coin cell.

---

## 6. Forum sentiment (Reddit)

All rows are fetched unless marked otherwise. Dates are post dates. Relative ages ("5mo ago") were converted against 11 Dec 2026.

| Thread | Date | Size | Product | What people say (paraphrased) |
|---|---|---|---|---|
| r/mildlyinteresting, "My real estate agent has gold metal business cards…" https://www.reddit.com/r/mildlyinteresting/comments/13ktyqz/my_real_estate_agent_has_gold_metal_business_cards/ | 18 May 2023 (**older than 2025**) | 2.5K+ comments (Google snippet) | Metal | Recipients mostly mocked it as pretentious and a sign the client is overpaying. Top comment: "A sure sign you're paying too much" (408 replies). A minority said it would make them think twice before binning it. One commenter priced similar cards at about $1.80 each. |
| r/realtors, "Is metal business cards too tacky?" https://www.reddit.com/r/realtors/comments/1awuopu/is_metal_business_cards_too_tacky/ | 22 Feb 2024 (older) | 10+ comments | Metal | Agents call it overkill. A self-described top producer says the top producers he knows use heavy paper, not metal. One agent buys premium thick paper at about $150 per 1,000. The OP could buy blanks on Amazon at about $0.16 each. A metal-card maker says paper is fine for most businesses. |
| r/realtors, "What makes realtor business cards look luxurious…" https://www.reddit.com/r/realtors/comments/1umxsl2/what_makes_realtor_business_cards_look_luxurious/ | about Jul 2026 | 50+ comments | Premium paper / metal / digital | The top comment has used only a digital card for years. Most others recommend thick matte or soft-touch paper (Moo Luxe); one pays about $0.75 per card and says every recipient comments on it. Two recall receiving a metal card and finding it impressive. One notes that in New York the broker chooses agents' cards. **Caution:** the OP's update names a printer with a promo code and a shortened link, so the thread may be a covert ad. |
| r/realtors, "Realtor Business cards question" https://www.reddit.com/r/realtors/comments/1vicjpn/realtor_business_cards_question/ | about 8 Aug 2026 | 20+ comments | Paper / digital | Several agents have not handed out physical cards for years and use Blinq or texted contact cards. Others say their market still expects a card to be left at showings; one claims a $500 fine if not. Brokerages often supply or approve card designs. |
| r/smallbusiness, "Anyone here actually ditched paper business cards for digital ones?" https://www.reddit.com/r/smallbusiness/comments/1mrs31l/anyone_here_actually_ditched_paper_business_cards/ | 16 Aug 2025 | 170+ comments | Digital / NFC vs paper | The top comment argues that contacts tapped into a phone get lost among thousands of others, while a paper card prompts follow-up. One person bought a V1CE NFC card and everyone asked for a physical one. A senior-tech-support business prefers paper cards and magnets. One team uses Popl for CRM and team sharing. |
| r/smallbusiness, "Oh my god, please don't buy the NFC Business card from Vistaprint" https://www.reddit.com/r/smallbusiness/comments/1qy6r2u/oh_my_god_please_dont_buy_the_nfc_business_card/ | about 7 Feb 2026 | small | NFC | A photographer complains that Vistaprint's NFC landing page could not be customised and could not redirect to their own site, and that reordering after a rebrand still linked to the old page. A commenter confirms the chip is locked. Buyers want an **open, rewritable chip**. |
| r/Entrepreneur, "Would you use a NFC business card (or tap-and-share)?" https://www.reddit.com/r/Entrepreneur/comments/1dpotzc/would_you_use_a_nfc_business_card_or_tapandshare/ | 27 Jun 2024 (older) | Poll, 92 votes | NFC | Poll: 10 already use one, 43 open to trying, 39 not for them. **Computed:** 10/92 = 11%, 43/92 = 47%, 39/92 = 42%. Self-selected and small; weak. Comments: a paper card works as a physical reminder; NFC taps fail with thick cases or old phones; a QR code is easier. |
| r/AI_Sales, "Do digital business cards actually work or just look cool?" https://www.reddit.com/r/AI_Sales/comments/1wgchv1/do_digital_business_cards_actually_work_or_just/ | about Sep 2026 | 20+ comments | NFC / digital | A B2B sales rep values Mobilo because contacts go straight into the CRM. Others say tapped contacts disappear into the phone and that a LinkedIn QR code works better. Several replies are from founders of card tools (self-promotion). |
| r/lasercutting, "Business cards?" (Google snippet) | about Nov 2026 | 7 comments | Acrylic / wood / metal (DIY) | Makers laser their own cards in acrylic, wood and metal. **snippet**; thread not opened. |
| r/graphic_design, "Colored Gel Business Cards – Help" (Google snippet) | 11 Apr 2023 (older) | 7 comments | Clear plastic / acrylic | Suggests Vistaprint's transparent plastic cards and acrylic-card vendors. **snippet**. |

Not reached: r/tattoo, r/lashextensions, r/photography, r/weddingplanning, r/printing. Reddit itself blocks search, and the Google search budget ran out (see Gaps). No Reddit thread about **LED light-up business cards** surfaced in any search I ran. The only hits were hobby-electronics PCB projects on Hackaday and Hackster, and no buyers or recipients were discussing them.

---

## 7. Buyer segments

| Segment | Evidence | Strength | Best-fit product (demand view) |
|---|---|---|---|
| Real-estate agents | Most-discussed segment on Reddit (section 6). Vendor pages target realtors (mymetalbusinesscard.com, snippet). Countervailing: many agents use digital cards (Blinq); brokerages control or supply cards (NY rule mentioned; free Popl cards at one US brokerage, TikTok, Feb 2025); recipients mock flashy metal (2023 viral thread). Some markets still require a card at showings, which sustains paper volume. | Strong evidence of discussion, mixed evidence of willingness to pay for novelty | Premium paper first; metal for a luxury minority; NFC competes with free brokerage or app cards |
| Beauty pros (lash, nail, esthetician) | Vistaprint sells "Custom Clear Business Cards, 25 qty" positioned for "Beauty Salons, Lash Extensions, Cosmetics" at **$49.99 per 25** (Google Shopping, snippet, Dec 2026). Etsy frosted/clear listings are tagged "Lash, Nail, Tattoo" (snippet; for example a CA$269.68 listing and a $179.09 listing). TikTok seller posts tagged #lashtechbusinesscards (fetched). | Moderate | Clear/frosted PVC and plain acrylic |
| Tattoo / piercing artists | Etsy and Google Shopping listings tag tattoo (snippet). A plastic-card printer blog targets tattoo shops (snippet, vendor, weak). A former piercer on r/smallbusiness put aftercare instructions on the back of paper cards so clients kept them (fetched). | Weak to moderate | Clear acrylic/PVC; functional backs |
| B2B salespeople and event networkers | r/AI_Sales (Sep 2026): CRM sync is the reason to use NFC/digital. Blinq: 2.5M users and 500,000 companies, 80% of customers in the US (TechCrunch, May 2025, fetched). Vistaprint survey: 14% use NFC. | Moderate, but captured by SaaS platforms (per-seat pricing) | NFC tied to a profile or CRM, which is a software business rather than a print business |
| Luxury / high-ticket sellers | The Jet Business metal-card video: 943K YouTube views, 500.6K TikTok likes (fetched). Luxury-condo agent thread (Jul 2026), though most replies there favoured thick paper. | Moderate (one viral exemplar) | Metal |
| Photographers and creatives | The NFC complaint thread above was a photographer. One r/smallbusiness commenter says cards act as "mini portfolios" in their industry. | Weak | Acrylic/clear with imagery; NFC linking to a portfolio |
| DIY laser makers (a competitor, not a customer) | The Trends rising query for metal cards includes "xtool" (Breakout). Most TikTok metal and acrylic content comes from xTool/LaserPecker affiliates. The RankHero "business cards" top Etsy listings include metal-card engraving jigs. Blanks cost about $0.16 each on Amazon (Reddit, 2024). | Strong | They buy blanks, so this is relevant to the "import blanks + finish locally" model, but local makers also compete on price and turnaround |
| Seniors-serving local businesses | r/smallbusiness: a senior-tech-support business and another commenter prefer plain paper and magnets because their clients do not use digital cards. | Weak | Paper (not a novelty-card customer) |
| Weddings / events, crypto / tech | **No evidence found** in this pass | – | Gap |

---

## 8. Overall market and paper-card usage

| Fact | Number | Market / basis | Source | Access / quality |
|---|---|---|---|---|
| Professionals who still hand out cards | 78% "at least occasionally"; more than half weekly | US, n = 800 working professionals **who use business cards**, 2025 survey | https://www.vistaprint.com/hub/the-importance-of-business-cards (article dated 25 Sep 2026) | fetched; **weak (vendor survey; the sample is card users only)** |
| Same survey: QR / hybrid / NFC / premium / price | 36% of cards carry QR; 30% use both physical and digital; **14% NFC adoption**; 41% value premium materials; **45% rank affordability as the top priority** | US, n = 800 | same | fetched; weak |
| Consumers more likely to do business with someone who hands them a physical card | 62%; 61% remember details better from a paper card; only 21% of business owners prioritise QR/NFC features; 38% of Gen Z prefer traditional cards | n = 1,000 (210 owners, 790 consumers), SurveyMonkey; country not stated | https://www.contentgrip.com/adobe-business-card-survey (22 Dec 2025) | fetched; weak (vendor survey) |
| Digital-card platform scale | Blinq: >2.5M users, 500,000 companies; 80% of customers in the US | US, Canada, UK, Australia | https://techcrunch.com/2025/05/06/blinq-grabs-25m-series-a-for-its-digital-business-card-platform (6 May 2025) | fetched |
| US business-card print price benchmark | **$42.4 per 100 cards** (2026); low supplier concentration; top suppliers Cimpress, RR Donnelley, Deluxe, UPS, FedEx | US | https://www.ibisworld.com/united-states/procurement/business-card-printing/14591770 | fetched (2026 page) |
| US printing industry | $86.6B in 2025, −3.8% vs 2024 | US, all printing | IBISWorld (seen in a search summary; https://img3.ibisworld.com/united-states/market-size/printing/433) | snippet |
| North America commercial online printing (business cards are one segment) | $9.4B (2025) → $13.8B (2033), 5.1% CAGR | North America | https://datahorizzonresearch.com/commercial-online-printing-market-73627 | snippet; **weak (press-release research)** |
| NFC business card market | Estimates disagree by about 60×: US$19.4M (2024) → US$36.7M (2031), 9.7% CAGR (Global Info Research) vs US$1.2B (2025) with North America US$504.2M, 42.1% (Marketintelo) | Global / NA | https://marketresearch.com/GlobalInfoResearch-v4117/Global-NFC-Business-Card-Company-39350117 ; https://marketintelo.com/report/nfc-business-card-market | snippet; **weak** |
| Business-card market report | All figures locked; covers paper vs digital only, with no metal/plastic/NFC split | Global | https://www.cognitivemarketresearch.com/business-card-market-report | fetched; no usable numbers |
| "metal business cards" Trends peak | Index 50 in Nov 2025 (Accio's reading of Google Trends) | unspecified | https://www.accio.com/business/business_card_trends | snippet; **weak (AI/SEO content)**. My own Trends pull does not show a Nov 2025 peak for metal in the US (set B: 4–5). |

Direction: the overall print market is shrinking (IBISWorld). Business-card search interest is flat over 2022–2026 once the 2025–26 bump is excluded. App-based digital cards are the one category with a structural rise.

---

## 9. Demand verdict by product type (demand angle only)

| Product | US search demand (head term) | Direction (Trends, autumn 2026 vs autumn 2024) | Social proof | Buyer sentiment | Demand verdict |
|---|---|---|---|---|---|
| 1. LED light-up acrylic | Not measurable; Trends 0–6 since Jul 2026, 1 in Dec 2026; contaminated | Rose late 2025 to spring 2026, then collapsed | YouTube 51–1.2K views; no TikTok topic page | No buyer discussion found | **Very weak.** Novelty or promo item; no evidence of repeat demand |
| 2. Plain acrylic / clear | "acrylic business cards" ≈ 410/month (computed, low confidence); "clear business cards" not usable | Flat at about 0 | Clear cards: 255K TikTok posts, hundreds of likes; acrylic YouTube up to 23K | Positive among beauty sellers; Vistaprint already sells clear plastic at $49.99 per 25 | **Small niche**, concentrated in beauty and tattoo; incumbents present |
| 3. NFC | 5,400/month US (14,800 global) | Flat (1.2 vs 1.2) | Platform-driven (Popl, Blinq, Linq, Dot) | Mixed to negative for networking; positive for CRM workflows; locked-chip complaints | **Real but captured by SaaS platforms and free apps.** The hardware alone is a commodity |
| 4. Metal | 6,600/month US (9,900 global); CPC $3.88 | Flat (2.8 vs 2.9) | Strongest: 943K-view short, 6.2M "posts" | Polarised: memorable to some, pretentious to others | **Largest of the four, but flat and crowded**, including DIY laser makers |

---

## 10. Open questions

1. What caused the simultaneous spring-2026 spike across every business-card term in the US and Canada (Trends peaks 29 Mar – 12 Apr 2026 in the US, 8–15 Mar in Canada)? Was it a Google data change, a viral product (Dot cards? Linktree?), or something else? The search budget ran out before I could check.
2. What are the real US monthly volumes for "acrylic business cards", "clear business cards", "LED business card" and "light up business card"? Keyword Planner access, or a tool that has these terms, would settle it.
3. Do "LED business card" searchers want a wallet card or a desk light sign? Search and video results lean towards signs and name plates.
4. What do tattoo, lash, photography and wedding communities on Reddit say about acrylic or LED cards? Not reached (Reddit blocks search; budget exhausted).
5. Instagram reel view counts for acrylic, LED and metal cards (not accessed).
6. Amazon "bought in past month" counts for metal, NFC and acrylic cards (Amazon blocked).
7. An independent, non-vendor survey of 2025–2026 US paper-card usage.
8. A reliable North American business-card market size. The reports I found are paywalled or inconsistent.
9. How large are battery-free LED-NFC cards (for example "1Card Glow") as a substitute for coin-cell LED cards?
