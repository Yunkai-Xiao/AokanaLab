# Round 2, Claude's seat: peer review and rulings (11 December 2026)

All sources were opened today unless marked [snippet]. Amazon began returning HTTP 503 partway through, so only one Amazon search was re-pulled. The Feilu listing URL recorded in Claude's Round 1 now returns 404, so its inputs (FOB $25.90 at 100 pcs, carton 55×35×14 cm, 4.8 kg) are carried forward as reported, not re-verified.

## 1. Peer review

### GPT: five most consequential errors

1. **"Exact Google volume for *perfume organizer* not found."** It is on the same RankHero site GPT used for "perfume tray": **US 6,600/month**, 18,100 global, **+23%** from Nov 2025 to Oct 2026 (https://www.rankhero.com/keywords/perfume-organizer [opened]). GPT then set vinyl's 12,000 against "perfume tray" at 6,600, which is not a like-for-like comparison.
2. **It described the excess-capacity proposal as "up to 20%, net".** 91 FR 78284 also proposes "up to 10 percent" on Annex A goods, exemptions for Annex B goods, and an alternative of "up to **40 percent**, net of the rate of duty" on all Chinese goods if talks fail (https://www.govinfo.gov/content/pkg/FR-2026-12-03/html/2026-24549.htm [opened]). In that worst case a 4420.90.80 cabinet goes from 40.7% to 68.2%.
3. **It missed CBP's foreign-importer-of-record rule (91 FR 69977, interim final, effective 5 Jan 2027).** GPT's bulk model assumes the Canadian founder clears goods through an ordinary broker ($274.95 at Clearit). Under the rule, a foreign IOR must be CTPAT-validated or must use a CTPAT-validated licensed broker, and CBP "lacks an estimate" of the extra fee (https://www.govinfo.gov/content/pkg/FR-2026-11-06/html/2026-22735.htm [opened]).
4. **Its $109 perfume-cabinet target ("packed FOB ≤ $24.90 leaves $32") borrows the LP-rack logistics: a 15×13×2 in, 2 kg carton.** A glass-door cabinet does not ship 2 in thick. The only opened knocked-down (KD) cabinet carton is 55×35×14 cm and 4.8 kg. That carton bills at USPS Cubic tier 1.0 (Zone 5 **$18.68** now, **$16.93** from 17 Jan) and takes about 4× the ocean volume. The true FOB ceiling is therefore lower than GPT says.
5. **The vinyl lead's evidence is thinner than presented.**
   - RIAA's +20.9% (26.5M units in H1 2026) counts shipments. Luminate's consumer vinyl sales grew only **2.4%** (https://www.digitalmusicnews.com/2026/09/01/us-recorded-music-revenue-h1-2026/ [snippet]; https://www.ecoustics.com/news/cd-sales-surge-2026/ [snippet]).
   - The $31.64 contribution uses a modeled carton (an 84.6% KD saving) and another supplier's $10.50 rack. GPT's own measured KD shelf saved only 14%.
   - Minor: it left Section 232 for steel as "25% or 50%". The CBP reference file shows 25% for 7323.99.90 (D4).

### Gemini: five most consequential errors

1. **"Cleanest empty US premium slot ($95–250)."**
   - Today's Amazon search for "perfume cabinet with glass door" returns generic glass curio cabinets at **$139.99–227.99 with 50+ to 1K+ bought per month**: BROTTAR 6-tier $219.99 (1K+), BROTTAR 4-tier $139.99 (1K+), Dystler 71" $186.99 (500+) (https://www.amazon.com/s?k=perfume+cabinet+with+glass+door [opened]).
   - Gemini's own perfume sales evidence tops out at $12–55.
   - So the band has buyers. What is missing is a perfume-specific product with proven sales.
2. **The $67.62 contribution at $149 is built on unsupported inputs.**
   - FOB $22 is Gemini's own "weak" estimate, and I found no listing at that price.
   - It uses duty heading 4420.90.65 (lined boxes) instead of 4420.90.80 (40.7%).
   - Inbound freight uses $300/CBM, below the Gateway rate of $477.13/CBM station-to-station (before drayage) that Gemini itself cites.
   - Card fees of 2.9% + $0.30 are a US-merchant rate; a Canadian merchant pays 3.5% + C$0.30 on US cards.
   - The China-direct line ($31.50 for 3.18 kg) compares with ShopRest's published **$21.23/kg + $2.07, about $69.58** (https://shoprest.global/blog/china-to-us-shipping-cost-per-kg [opened]).
   - Corrected, the cabinet leaves about **$54** at $149 (D3).
3. **It made TikTok Shop US the main channel and told the founder to form a US LLC.**
   - TikTok's own rule: "You must reside in the country you choose for your shop" (https://ads.tiktok.com/help/article/requirements-to-register-as-a-seller-on-tiktok-shop?lang=en [opened]).
   - Under 91 FR 69977, an entity is a "U.S. IOR" only if it is US-organized and located, and either at least 51% of its beneficial owners are US citizens or permanent residents with control, or it owns significant unencumbered US real property. A Canadian-owned LLC is still a **foreign IOR**.
   - The $1,250 LLC budget line therefore buys nothing on the customs side.
4. **It misread the case studies.**
   - Holme & Hadfield's "gross margin collapsed to 16.0%": FY23 was already **16.3%** (COGS $4,573,513 on revenue $5,462,268), so there was no collapse.
   - Stackers as the "clear winner": it made an **operating loss of £94,648** (£115,980 the year before) and reached profit only through £107,081 of interest income.
5. **"Watch box 120k–150k/month."** RankHero shows **US 22,200**, 90,500 global, and 135,000 global at the October 2026 peak (https://www.rankhero.com/keywords/watch-box [opened]). That overstates US demand 5–7×. Also unsupported: the claim that the trigger cabinet ships flat-packed with slotted steel panels, and its dimensions and weights, rest on no opened listing.

### What both missed

- **A US LLC does not turn a Canadian-owned importer into a US IOR**, so the CTPAT-broker requirement applies either way.
- **China-direct shipping kills the cabinet economics.** At ShopRest's 23 Nov 2026 table, a 4.8 kg cabinet costs about **$104** delivered duty paid (4.8 × $21.23 + $2.07). Model A works only for parcels under about 1 kg and for samples.
- **USPS's holiday surcharge** (Ground Advantage Zones 5–9: +$1.75 for Cubic tier 10 and 11–25 lb) is built into Notice 123 prices until 17 Jan 2027 (https://about.usps.com/newsroom/national-releases/2026/0825-usps-announces-temporary-price-change-for-2026-holiday-shipping-season.htm [opened]). Base Zone 5 tier 1.0 = $18.68 − $1.75 = $16.93.

## 2. Rulings

| # | Ruling | Who was right | Key evidence | Confidence |
|---|---|---|---|---|
| D1 | **Perfume-specific storage has volume only up to about $90** (Amazon $89.99, 100+/month; $69.99 LED, 800+, per Claude R1). The highest demonstrated perfume-specific sale is about **$109** (AhrarWood, 18 item reviews, lifetime). Etsy asking prices run to $300 (RankHero sample: a $299.94 "fragrance display cabinet" with unlabelled counts 237 / 2,559). The $95–250 band is **not empty of spending**: generic curio cabinets sell 50–1K+/month at $139.99–227.99. It is **unserved by a perfume brand**, and whether such a brand can capture that spending is the open question. | Claude mostly; GPT partly; Gemini wrong | Amazon search above [opened]; https://www.rankhero.com/keywords/perfume-organizer [opened]; AhrarWood (GPT R1, opened by GPT) | Medium |
| D2 | **Rank:** (1) perfume, **TEST, lead**; (2) vinyl, **TEST as the second arm**: Flipbin $89 with 226 reviews and a $99.99 stand with 500+/month (GPT R1, not re-opened: Flipbin returned 429), but RIAA shipments +20.9% vs Luminate sales +2.4%, and Flipbin's design is patented; (3) watch boxes, **benchmark only**: proven $135–169 at 200–500+/month and US search 22,200 (+49%), but entrenched incumbents, and Holme & Hadfield made a 16% gross margin and lost $829k on $5.0M; (4) graded-card displays, **later**: sales evidence only at $12–45. | Partly GPT (vinyl evidence), partly Claude (perfume lead) | RankHero watch-box [opened]; SEC C-AR [opened]; RIAA/Luminate [snippet] | Medium-low |
| D3 | (a) **Yes, the carton qualifies for Cubic pricing.** 55×35×14 cm = 21.65×13.78×5.51 in, rounded down to 21.5×13.75×5.5 = 1,625.9 in³ = 0.94 ft³ → **tier 1.0**. It is 10.6 lb (≤20) and 21.5 in long (≤22). Zone 2/5/8 = $13.39 / **$18.68** / $27.35 until 16 Jan; Zone 5 **$16.93** after. Claude's $22.13 was $3.45–5.20 too high, and even by weight USPS bills the actual 11 lb ($19.87), not 14 lb. (b) **No opened listing** for a walnut + UV cast-acrylic KD cabinet at about $22 FOB. (c) Contribution ≈ **$37 at $129** and **$54 at $149** with 8% returns/damage ($32–41 and $49–59 across 5–12%). See section 4 for the formula. | Claude's method, with errors in USPS and duty; Gemini overstated; GPT mis-derived | https://pe.usps.com/text/dmm300/Notice123.htm [opened]; https://pe.usps.com/TEXT/dmm300/283.htm [opened] | Medium-high (a); medium (c) |
| D4 | Note 2 to Chapter 94 sends countertop items to material headings. (a) Steel + acrylic countertop cabinet: **7323.99.90 = 53.4%** (3.4% + List 3 25% under 9903.88.03 + Section 232 **25%** under 9903.82.09; exempt from the 12.5% via 9903.05.90). (b) Wood or bamboo countertop cabinet with glass doors: **4420.90.80 = 40.7%** (bamboo counts as "wood" under Chapter 44 Note 6). (c) Acrylic countertop cabinet: **3924.90.56 = 23.4%**. (d) Wooden cologne organizer with drawers: **4420.90.80 = 40.7%**. A cabinet stays in 9403 if it sits on a stand or is wall-hung or stackable (N356872). Floor-standing → 9403.20/9403.60 (37.5% unless listed for Section 232). 7323.99.90 is on List 3. | (a) Gemini and Claude; (b) GPT; (c) all; (d) Claude and GPT | https://tariffs.wove.com/us/tariff/7323.99.90, /4420.90.80, /3924.90.56 [opened; CBP HTS file of 9 Nov 2026]; https://open-gov.usebase.io/rulings/N356872 [opened]; Proclamation 11021 https://www.govinfo.gov/content/pkg/FR-2026-04-09/html/2026-06960.htm [opened; annexes are images] | Medium-high on rates; medium on classification |
| D5 | **Trigger cabinet KD: not found.** No model opened a listing, so Gemini's "slotted steel panels" claim is unsupported. Under 1 ft³: screw-together wood or bamboo panel cabinets with glass or acrylic doors (Feilu carton 0.94 ft³, at the limit, so specify ≤21.75 in) and screw-cube acrylic cases. Bonded acrylic, welded steel and open MDF shelving gain little (14% measured by GPT). Gemini's 79–89% savings come from its own hypothetical cartons. | Claude and GPT partly | Chinese searches [nothing found]; GPT's F-Orchid carton (GPT R1) | Low (trigger); medium (rest) |
| D6 | **Model A is not viable for 3–5 kg cabinets.** ShopRest economy general line, 23 Nov 2026 table, peak surcharge included: **3 kg $65.76, 5 kg $108.22**; above 2 kg, $21.23/kg + $2.07; DDP within an undisclosed value cap; 6–12 working days; /8,000 divisor. Express costs more (DHL: about $197 for a 3 kg band, GPT). Use it only for samples and parcels under 1 kg. | GPT | ShopRest [opened] | Medium |
| D7 | **TikTok Shop US needs US residency.** The founder can drive TikTok creator traffic to Shopify instead. **The foreign-IOR rule exists:** CBP Dec. 26-19, published 6 Nov 2026, effective and comments due **5 Jan 2027**. Foreign IORs must be CTPAT-validated or use a CTPAT-validated licensed broker, and informal entries on their own behalf are barred unless CTPAT-validated. **The founder can be IOR** (a foreign IOR plus bond) through such a broker. Baseline broker cost is about $275 per entry (Clearit, GPT R1); **the CTPAT premium was not found.** | Gemini (the rule exists), GPT (TikTok); Gemini wrong on the LLC remedy | govinfo 2026-22735 [opened]; TikTok help [opened]; https://www.mds.co/blog/tiktok-shop-seller-requirements [snippet] | High (rule); medium (cost) |
| D8 | (a) **Both are right.** FY to Mar 2025: turnover £13,141,914 (+25.3%); gross profit 44.4%; operating loss £94,648; profit before tax £12,433; profit after tax £3,417; net assets £4,787,588; cash £3,729,502; rest-of-world sales £4,483,226 (vs £2,257,327); 46 staff. (b) Revenue $5,035,553; COGS $4,232,280 → **16.0% gross margin** (FY23 16.3%); net loss $829,068; cash $87,155; short-term debt $1,560,341. (c) Pop Mart Q3 2026 revenue **−45 to −50%**, Americas −70 to −75% (27 Oct 2026). Claude's −89% is a different metric (searches). (d) **Gemini is right:** up to 20% net; Annex A up to 10%; alternative up to 40% net; hearings 25 Jan 2027. | (a) both; (b) Gemini on numbers, not the "collapse"; (c) Gemini; (d) Gemini | Companies House 00360505 FY2025 accounts [opened]; https://www.sec.gov/Archives/edgar/data/2022919/000202291925000002/primary_doc.xml [opened]; https://www.rootdata.com/news/803636 [opened]; FR 2026-24549 [opened] | High |
| D9 | "Perfume organizer": **US 6,600/month**; 18,100 global (27,100 in Dec 2025, 22,200 in Oct 2026); +23%. "Watch box": **US 22,200**; 90,500 global; +49%. Source is RankHero, an Etsy keyword tool showing Google-Planner-style buckets (weak). Cologne organizer 2,900 and perfume display case 880 come from Claude R1 and were not re-opened. **Drop the five-year multipliers** (unverified). | Claude; GPT wrong; Gemini wrong for the US | RankHero pages [opened] | Medium-low |
| D10 | The test must take **real charged orders** and judge paid CAC against contribution. Gemini's add-to-cart and waitlist metrics do not test payment. GPT's 13 orders on $250 per concept is too noisy, and its $20 CAC is below any benchmark. Claude's design is right in kind, but its China-direct fulfilment is not viable (D6). Final test in section 4. | Claude, in design | Section 4 | Medium |

## 3. What I changed from my Round 1 answer, and why

- **Last-mile cost.** I billed USPS at 14 lb ($22.13) for a 0.94 ft³ carton. The correct charge is Cubic tier 1.0: $18.68 in Zone 5 until 16 Jan, then $16.93.
- **Classification.** I wrongly put countertop items in Chapter 94. Bamboo cabinet: 9403.82 at 37.5% → **4420.90.80 at 40.7%**. Countertop steel: **7323.99.90 at 53.4%**. Countertop acrylic: **3924.90.56 at 23.4%**.
- **China-direct.** My $4–10/kg was unsupported. The published rate is about $21/kg, about $104 for the cabinet. Validation orders now ship from one consolidated lot, not China-direct.
- **Excess-capacity proposal.** I said up to 20%. The notice also has an Annex A 10% tier and an **up to 40%** alternative.
- **Foreign-IOR rule** (missed). There is now a CTPAT-broker requirement with an unknown premium, and a US LLC does not help.
- **Control arm.** I replaced the watch-box control with a **vinyl-rack arm**. A control niche we would never enter teaches little; vinyl is a real pivot option with sales evidence at $89–100.
- **Contribution.** $34.34 at $129 → **about $37** (corrected USPS and duty, 8% returns, GPT's itemised inbound formula). The hero price moves to $139 (about $46).
- **Stackers.** I now add the 44.4% gross margin and £4.79M net assets. "Growth without operating profit" still stands.
- Dropped the unverified five-year search multipliers.

## 4. Final recommendation

**Verdict: TEST, not GO.** The perfume hypothesis holds only partly. Specialist storage sells at $27–90. Above $100, spending goes to generic curio cabinets, and no perfume brand has proven it can capture it.

**Lead niche:** fragrance-collector countertop display, with copy aimed at collectors and at the people who buy gifts for them.

**Hero products:**
1. **KD collector cabinet**: bamboo or walnut-finish frame, ribbed tempered-glass or UV-filtering acrylic doors, 20–30 bottles. Carton ≤21.75×13.75×5.5 in and ≤20 lb. **$139.**
2. **Cabinet + nesting acrylic riser bundle**: **$159** (riser FOB about $3, Bayida via GPT R1).
3. **Cologne valet organizer**: **$79**, only if FOB ≤ $12 (the 1688 tier). At $34.50 FOB it loses money (R1).
4. **Second arm:** an $89 sleeve-safe flat-pack vinyl rack.

**Fulfilment:** Model B. Bulk LCL through a CTPAT-validated broker to a no-minimum US 3PL. Model A only for samples and sub-1 kg add-ons.

**Contribution per order:**

CM = P − (F + D + I + H + S) − (0.035P + 0.21) − r·P

| Input | Value | Basis |
|---|---|---|
| F (factory) | $25.90 | Feilu FOB at 100 pcs (R1; unverifiable today) |
| D (duty) | 40.7% × 25.90 = $10.54 | 4420.90.80 |
| I (inbound) | ($477.13 × 2.70 m³ + $274.95 broker/ISF/bond + $34.58 MPF + $250 transfers) ÷ 100 = $18.48 | GPT's formula. Excludes the unknown CTPAT premium |
| H (3PL) | $5.30 | Vantage via GPT: $0.35 receiving + $2.00 storage + $2.95 pick |
| S (last mile) | $16.93 | USPS Cubic tier 1.0, Zone 5, from 17 Jan |
| Landed L | **$77.15** | Sum of the above |
| r (returns/damage) | 8% | Assumption; range 5–12% |

| Price P | CM |
|---|---|
| $129 | **$36.81** |
| $139 | **$45.66** |
| $149 | **$54.51** |

- Each 4-point change in r moves CM by about $5.
- Settling payouts in CAD costs another 2% of P (about $2.78 at $139).
- If the 40% excess-capacity alternative is adopted, CM at $139 falls by $7.12.

**First 30 customers:**
- Seed product to 3–5 fragrance creators. US UGC video rates run $100–450 on Collabstr (R1 and GPT).
- Run their videos as Meta ads.
- Run Google Shopping and Search on "cologne organizer", "perfume cabinet" and "perfume display case" (CPC about $0.45–0.51, weak).
- Target Valentine's Day gift buyers.
- Use the r/fragrance daily shopping thread only within its rules.
- Etsy only if the design is genuinely original and the production partner is disclosed. Amazon only after validation.

**Validation test**
- **Dates:** 18 Jan–14 Feb 2027, after the USPS holiday surcharge ends and running up to Valentine's Day.
- **Budget: about $2,400:**
  - Ads: $1,400 ($700 per arm)
  - Creator UGC: $400
  - Samples + express: $300
  - Shopify and apps: $100
  - Refund and fee reserve: $200
- **Mechanics:**
  - Full-price card checkout, with an honest "ships by 31 Mar 2027" date (Lunar New Year falls on 6 Feb) and a refund on request until shipping.
  - Orders are fulfilled from one consolidated lot.
  - Count deduplicated, paid, uncancelled orders, with creator costs included in CAC.

| Metric | Pass | Iterate once | Fail |
|---|---|---|---|
| Perfume arm, paid orders on $700 + $200 creator | **≥23 (CAC ≤ $39)** | 14–22 | ≤13 (CAC ≥ $69) |
| Share of perfume orders at ≥$139 | ≥60% | 40–59% | <40% |
| Vinyl arm, paid orders on $700 + $200 creator | ≥30 (CAC ≤ $30) | 18–29 | ≤17 |
| Session-to-order conversion | ≥1.0% | 0.5–0.99% | <0.5% |
| Sample QC | Glass intact after drop test; holes align; assembly ≤20 min; carton ≤1 ft³ and ≤22 in | One fixable defect | Repeated breakage or misfit |
| Written quotes | FOB ≤ $26 at 100 pcs; CTPAT broker ≤ $500 per entry all-in | — | Above either |

- **Decision rule:** buy inventory for the arm whose post-CAC contribution per visitor is higher, and only if it passes the paid-order threshold and both gates.
- **If neither passes,** keep the remaining roughly $7,600.

## 5. Remaining disagreements

- **Perfume vs vinyl as lead.** Vinyl has better evidence of sales at $89–100. Perfume has better founder fit, gift seasonality and growth. Only the head-to-head test can settle it.
- **Return and damage rate** for KD glass and acrylic. 5% vs 12% swings contribution by about $10.
- **Small-lot inbound cost and the CTPAT broker premium.** Neither is published.
- **Classification.** CBP could treat a cabinet as Note 2(a) furniture. Bamboo under 4420 should be confirmed with a binding ruling before the first entry.
- **Whether $149 converts.** No perfume-specific sales above about $109 have been observed.
- **Trigger cabinet.** Construction and KD status remain unknown.
- **Unconfirmed figures.** The Amazon figures above $90 for perfume-specific items could not be re-pulled (503), and Flipbin returned 429.
