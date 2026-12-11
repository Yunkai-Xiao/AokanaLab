# 05 - Own-store customer acquisition and channel economics

Research date: 11 December 2026. Market: US and Canada. Currency: USD unless marked CAD.

## Question

What does it cost an own online store (Shopify-type, not Etsy, not Amazon) to win a customer for custom business cards (LED acrylic, plain acrylic, NFC, metal), and how do small sellers in this category actually get sales?

Sub-questions: Google Ads CPC and US search volume for the category keywords; Meta and TikTok CPM/CPC benchmarks; Shopify conversion rate and AOV benchmarks; Shopify plan and payment fees (US and Canada); costs of personalization and proof-approval apps; founder case studies with numbers; B2B channels (realtors, salons, teams, Faire); how often buyers reorder. Then an indicative cost per acquired customer (CAC) for paid search and paid social, with formulas.

## Method

Access labels used below: **fetched** = page opened and read; **snippet** = only a search-engine summary/snippet seen; **computed** = my own arithmetic, formula shown.

Searches run (WebSearch, US index): "custom business cards" keyword CPC; Facebook ads benchmarks 2025 CPM CPC ecommerce; metal business cards founder revenue Starter Story; "acrylic business cards" volume CPC; Shopify conversion rate 2025 Littledata; TikTok ads CPM CPC 2025 ecommerce; WordStream Google Ads benchmarks; Shopify pricing 2026 rates; NFC business card founder revenue; Shopify proof approval apps; Customily pricing; business card reorder frequency; realtor brokerage bulk NFC cards; reddit Shopify metal business card store; mymetalbusinesscard pricing; Faire NFC/metal business card; rankhero clear/acrylic business cards; "digital business card" CPC; Popl revenue; V1CE revenue; Linq revenue; Dot cards founder; Starter Story NFC; NAR membership 2026; Meta CPM US vs Canada; Faire commission; Popl Teams pricing; Zakeke pricing; metal card laser side-hustle earnings; Starter Story business card interviews.

Pages opened (fetched), via WebFetch or the Apify web-fetch tool when WebFetch was blocked:
- RankHero keyword pages: custom-business-cards, metal-business-cards, nfc-business-card, business-cards-near-me, luxury-business-card
- SpyFu keyword overview (JS-rendered): custom business cards, acrylic business cards, metal business cards, nfc business card, light up business cards, business cards near me
- Triple Whale benchmark pages (.md versions): Facebook/Meta, TikTok, Google Ads
- WordStream 2026 Google Ads benchmarks
- Littledata Shopify benchmarks: conversion rate, AOV
- Shopify pricing (US page) and Shopify pricing (Canada page)
- Shopify App Store: MakeApproved, Proof & Pay, Customily listing; customily.com/pricing
- Starter Story: Wave Connect story
- TechCrunch: Popl 2021
- MOO blog: "Are business cards still relevant?" (AU) and "This is how you MOO it" (CA)
- Vistaprint hub: importance of business cards (2025 survey)
- CSUF news: MyMetalBusinessCard founder
- mymetalbusinesscard.com blog (cheap metal cards)
- Flashion Statement custom LED business cards
- bcardscreation acrylic business cards product page
- V1CE metal NFC card product page; V1CE bulk-order help article
- Blinq NFC business card page
- Lebesgue Facebook CPM by country

Pages that failed or were unusable:
- WebFetch returned HTTP 403 for spyfu.com, rankhero.com, triplewhale.com, wordstream.com, faire.com (worked through Apify except Faire, not retried).
- rankhero.com/keywords/acrylic-business-cards and /acrylic-business-card: 404 (no page for the acrylic term).
- bcardscreation.com: WebFetch HTTP 429; worked through Apify.
- apps.shopify.com/teeinblue-product-personalizer: 404.
- apps.shopify.com/customily-product-personalizer: listing says the app "is not currently available on the Shopify App Store" (pricing taken from customily.com instead).
- buy.linqapp.com Engel & Volkers card: 301 redirect to a generic page; not followed.
- SpyFu pages did not render the headline CPC figure; only volumes, advertisers and "monthly clicks worth $X for #1 rank" were captured.
- Reddit thread via Apify RAG browser: timed out.
- MOO "This is how you MOO it" (2022) did not contain the reorder statistic; the statistic is on the 2026 "Are business cards still relevant?" page.

## Findings

### 1. Google search demand and CPC (US)

Two third-party keyword tools, both vendor tools (weak-to-medium sources). RankHero is an Etsy-seller SEO tool that shows Google-style volume buckets (9,900 / 12,100 / 27,100 look like Keyword Planner rounding, but this is my inference) and a CPC. SpyFu is a PPC/SEO tool; its keyword overview shows US monthly volume. The two disagree, sometimes by 2-3x.

| Keyword | US monthly searches (SpyFu) | Global / US volume (RankHero) | CPC (RankHero) | Source / access |
|---|---|---|---|---|
| custom business cards | 10,700 | 27,100 global; trend Nov-2025 to Oct-2026 ranged 18,100-49,500 | $4.70 | SpyFu https://www.spyfu.com/keyword/overview?query=custom%20business%20cards (fetched); RankHero https://www.rankhero.com/keywords/custom-business-cards (fetched, dateModified 17 Oct 2026) |
| metal business cards | 4,900 | 9,900 global, 6,600 US | $3.88 | SpyFu https://www.spyfu.com/keyword/overview?query=metal%20business%20cards (fetched); RankHero https://www.rankhero.com/keywords/metal-business-cards (fetched) |
| nfc business cards / nfc business card | 1,800 / 570 | 14,800 global, 5,400 US ("nfc business card") | $2.00 | SpyFu https://www.spyfu.com/keyword/overview?query=nfc%20business%20card (fetched); RankHero https://www.rankhero.com/keywords/nfc-business-card (fetched) |
| digital business card | 5,900 | 60,500 (snippet only) | $3.82 (snippet only) | SpyFu nfc page "also ranks for" (fetched); RankHero https://www.rankhero.com/keywords/digital-business-card (snippet) |
| acrylic business cards | 440 | no RankHero page (404) | n/a | SpyFu https://www.spyfu.com/keyword/overview?query=acrylic%20business%20cards (fetched) |
| clear acrylic business cards | 190 | - | - | same SpyFu page (fetched) |
| plastic business cards | 2,400 | - | - | same SpyFu page (fetched) |
| light up business cards | 90 | - | - | SpyFu https://www.spyfu.com/keyword/overview?query=light%20up%20business%20cards (fetched) |
| business cards that light up (for sale) | 80 (110) | - | - | same (fetched) |
| led business card / led business cards / led light business card | 44 each | - | - | same (fetched) |
| business cards near me | 34,700 | 22,200 | $3.62 | SpyFu https://www.spyfu.com/keyword/overview?query=business%20cards%20near%20me (fetched); RankHero https://www.rankhero.com/keywords/business-cards-near-me (fetched) |
| luxury business card | - | 3,600 global, 1,300 US | $4.52 | RankHero https://www.rankhero.com/keywords/luxury-business-card (fetched, dateModified 19 Sep 2026) |
| business cards / business card | 258,000 / 37,600 | 550,000 (snippet) | $3.93 (snippet) | SpyFu related-keyword lists (fetched) |

Computed demand ceilings (sum of SpyFu US volumes for product-specific terms, excluding holder/brand terms):
- LED/light-up: 110 + 90 + 80 + 80 + 44 + 44 + 44 + 12 = **504 searches/month** (computed). Even if a store captured every one of these searches as a click at Littledata's median 1.4% conversion, that is 504 x 0.014 = about **7 orders/month** (computed). Search cannot carry an LED-card business; demand would have to come from social/visual discovery or B2B.
- Acrylic-specific: 440 + 190 = 630/month; 3,030 if "plastic business cards" (2,400) is included (computed).
- NFC-specific: 1,800 + 570 + 220 + 125 = 2,715/month (computed); the larger "digital business card" (5,900) cluster is mostly app/SaaS intent.
- Metal-specific: 4,900 + 510 + 540 + 240 + 70 = 6,260/month (computed).

SpyFu also shows "monthly clicks worth $X for #1 organic rank". Dividing gives an implied value per click (computed, SpyFu's own valuation, treat as rough): custom business cards $11.9k / 1.8k = $6.61; metal business cards $4.05k / 810 = $5.00; nfc business card $896 / 90 = $9.96; business cards near me $73.4k / 5.7k = $12.88; acrylic business cards $2.94k / 70 = $42 (looks anomalous; not used).

Who you bid against (SpyFu advertiser estimates, fetched): Vistaprint est. $4.13M/month and Zazzle est. $1.95M/month Google Ads budgets, Blinq $53.6k/month (light-up page, https://www.spyfu.com/keyword/overview?query=light%20up%20business%20cards). Current ads on "metal business cards" include mymetalbusinesscard.com, Pure Metal Cards, MOO, Silk Cards, Zazzle, GotPrint. Current ads on "nfc business card" include Mobilo ("Mobilo Card - Now $4.99"), Tago, TapTag, Vistaprint (VistaConnect), TAPiTAG, Dot. ("Your Last Business Card"). Current ads on "acrylic business cards": Zazzle, Vistaprint, MOO. SpyFu found **no recent ads** for "light up business cards".

"Business cards near me" organic top 10 is Walgreens, FedEx, Walmart Business Print, Staples, Office Depot, local print shops (SpyFu, fetched): the intent is same-day local pickup, which a China-sourced store cannot serve.

### 2. Paid search benchmarks (Google Ads)

| Metric | Value | Basis / period | Source / access |
|---|---|---|---|
| Median CPA, Google Ads, ecommerce | $29.43 (+14.55% YoY) | 21,000+ Triple Whale brands, Nov 2025-Oct 2026, platform-reported | https://www.triplewhale.com/blog/google-ads-benchmarks.md (fetched; vendor data) |
| Median CVR, Google Ads | 3.01% (-7.02% YoY) | same | same |
| Median AOV, Google Ads | $88.83 | same | same |
| Median CPM / CTR | $16.21 / 1.72% | same | same |
| Business Supplies & Equipment: CPA / CVR / AOV / ROAS | $40.59 / 2.57% / $120.19 / 2.98 | same | same |
| Toys, Art & Collectibles: CPA / CVR | $25.44 / 2.95% | same | same |
| Average CPC, all industries (search) | $5.42 | 13,474 US search campaigns, 1 Apr 2025-31 Mar 2026; "averages" are medians | https://www.wordstream.com/blog/2026-google-ads-benchmarks (fetched; vendor data) |
| Average conversion rate / cost per lead | 8.18% / $66.69 | same; conversions include leads, not only purchases | same |
| Shopping, Collectibles & Gifts: CPC / CVR / CPL | $4.14 / 4.01% / $49.40 | same | same |
| Business Services: CPC / CVR / CPL | $5.87 / 4.85% / $93.69 | same | same |

Note: Triple Whale brands are established Shopify/DTC brands with trained ad accounts and brand-search traffic; their CPA is biased low for a new store. WordStream conversions include lead forms, so its CVR overstates purchase conversion.

### 3. Paid social benchmarks (Meta, TikTok)

| Platform / metric | Value | Basis / period | Source / access |
|---|---|---|---|
| Meta median CPM | $15.93 (+13.5% YoY) | 36,532 Triple Whale brands, 1 Dec 2025-30 Nov 2026 | https://www.triplewhale.com/blog/facebook-ads-benchmarks.md (fetched; vendor data) |
| Meta median CTR / CVR | 2.51% / 1.52% | same | same |
| Meta median CPA / ROAS / AOV | $40.10 / 1.89 / $75.74 | same | same |
| Meta by industry, CPA: Toys, Art & Collectibles / Lifestyle & Boutique / Home & Garden | $35.06 / $32.10 / $48.99 | same | same |
| Meta CPM, US vs Canada | US $16.08, Canada $11.47 | "2026 ecommerce benchmark data", 50 countries, no sample stated; published 27 Jul 2026 | https://lebesgue.io/facebook-ads/facebook-cpm-by-country (fetched; vendor content) |
| Meta CPM, US range from other vendors | about $16-23; Canada about $11-14 | various 2026 vendor blogs | search summary of adligator.com, admakeai.com, adamigo.ai (snippet; weak sources) |
| TikTok median CPM | $4.08 (-19.05% YoY) | 6,000+ Triple Whale brands, 1 Nov 2025-31 Oct 2026 | https://www.triplewhale.com/blog/tiktok-benchmarks.md (fetched; vendor data) |
| TikTok median CTR / CVR | 0.61% / 1.35% | same | same |
| TikTok median CPA / ROAS / AOV | $15.78 / 1.46 / $51.06 | same | same |
| TikTok Toys, Art & Collectibles: CPA / CVR / AOV | $17.90 / 1.58% / $48.43 | same | same |
| Ad spend share (Triple Whale brands) | Meta 67.41%, Google 21.65%, TikTok 3.52% | Dec 2025-Nov 2026 | Meta benchmark page (fetched) |

TikTok inconsistency: CPM $4.08 / (1000 x 0.61%) = CPC $0.669; $0.669 / 1.35% = $49.54 per click-through purchase (computed), but Triple Whale reports a median CPA of $15.78. The gap suggests platform-attributed (view-through) conversions are counted in CPA. Treat TikTok's $15.78 as optimistic.

### 4. Shopify store conversion and AOV benchmarks

| Metric | Value | Basis | Source / access |
|---|---|---|---|
| Shopify ecommerce conversion rate, median | 1.4% (mean 2.0%) | 457 Shopify stores, 7 Sep-5 Dec 2026 | https://www.littledata.io/average/ecommerce-conversion-rate-(all-devices) (fetched; vendor benchmark) |
| Top 20% / top 10% threshold | 2.9% / 4.2% | same | same |
| Shopify AOV, median | $114 | same 457 stores | https://www.littledata.io/average/average-order-value-(all-devices) (fetched) |
| AOV bottom 20% / top 20% | $60 / $328 | same | same |

No benchmark specific to print or custom business-card stores was found (gap).

Category price anchors that set AOV (fetched unless noted):
| Product | Price | Quantity basis | Source |
|---|---|---|---|
| Metal (stainless) starter pack, incl. design and shipping | $199 (shown "retail $320") | per 100 cards | https://mymetalbusinesscard.com/blog/cheap-metal-business-cards/ (fetched, updated 29 Jul 2026) |
| Metal black executive pack | $399 | per 100 cards | same |
| Metal cards, 4over4 | $350.39 | per 100 cards | https://www.4over4.com/product/metal-business-cards (snippet) |
| LED business cards, USB rechargeable | $6.50 (5+), $4.50 (50+), $3.99 (100+), $2.99 (500+) | per card; min 5; 1-3 weeks | https://www.flashionstatement.com/product/custom-led-business-cards/ (fetched) |
| Acrylic business cards with foil | $94.00 | per 50 cards (base variant) | https://bcardscreation.com/products/acrylic-business-cards-real-gold-silver-rosegold-orange-neon-black-foil (fetched) |
| Frosted/clear plastic cards (Etsy, salon/spa targeted) | $95.00 | per 200 cards | RankHero top-listing sample on https://www.rankhero.com/keywords/custom-business-cards (fetched) |
| NFC cards, Blinq | Classic $24.99, Eco $29.99, Metal $49.99; custom designs $59.99-$79.99 | per card, no subscription | https://blinq.me/nfc-business-card (fetched) |
| NFC card, Wave Connect | $29.99 | per card | https://www.starterstory.com/stories/wave-cnct (fetched) |
| NFC card, Mobilo (ad copy) | "Now $4.99" | per card | SpyFu ad capture on nfc page (fetched) |
| V1CE metal NFC card | C$209 (1), C$146 each at 50 | per card, CAD as displayed to a Canadian visitor | https://v1ce.co/product/metal-nfc-business-cards (fetched) |
| Etsy "custom business cards" | median $20; 38% of listings $10-25 | per listing (76 listings) | RankHero (fetched) |

### 5. Platform and payment fees

| Item | US | Canada | Source / access |
|---|---|---|---|
| Shopify Basic | $39/mo monthly, $29/mo billed yearly | CA$49/mo monthly, CA$37/mo yearly | https://www.shopify.com/pricing (fetched via Apify, US) ; https://www.shopify.com/ca/pricing (fetched) |
| Shopify Grow | $105 / $79 | CA$132 / CA$99 | same |
| Online card rate, Basic | 2.9% + 30c; premium cards 3.5% + 30c; international +1% | 2.8% + 30c; Amex 3.5% + 30c; international 3.5% + 30c | same |
| Online card rate, Grow | 2.7% + 30c | 2.6% + 30c | same |
| Third-party gateway fee | Basic 2%, Grow 1%, Advanced 0.6% | same tiers | same |
| Intro offer | 3 days free, then $1/month for 3 months | - | US pricing page (fetched) |
| Tax calculation fee (Shopify Tax, after intro) | 0.35% | - | US pricing page (fetched) |

Personalization and proof-approval apps:
| App | Price | Limits | Source / access |
|---|---|---|---|
| Customily (live preview personalizer) | from $49/mo per platform + $1/item (1-100 items), $0.50 (101-1,000), $0.25, $0.10 | fees per personalized item sold | https://customily.com/pricing (fetched) |
| Zakeke (2D/3D customizer) | $69.90/mo (10 products, 1.9% per sale) to $299.90/mo via Shopify; $59-$255 on own site | per-sale fee | search summary (snippet) |
| MakeApproved (proof approvals) | Free (15 proofed orders/mo); about CA$12.97 (40), CA$41.78 (150), CA$70.60 (500) | CAD estimates as displayed; 0 reviews | https://apps.shopify.com/makeapproved (fetched) |
| Proof & Pay (proofs + deposits) | about CA$20.17/mo (displayed); $14/mo per search summary; unlimited proofs | 0 reviews | https://apps.shopify.com/proof-and-pay (fetched) |
| Other proof apps (ProofLock, ProofStage, Proofdesk, ProofRelay, Nemi Proofs, Proofed) | free to $99/mo | various | search summary (snippet) |

Indicative fixed software cost (computed): Shopify Basic $39 + Customily $49 + proof app ~$14 = **$102/month** on monthly billing ($92 with yearly Shopify billing), before per-item Customily fees, domain, and ad spend.

### 6. Indicative cost per acquired customer (computed)

Formula for search: CAC = CPC / CVR (purchase conversion rate of ad clicks).

| CPC input | CVR 3.01% (Triple Whale Google median) | CVR 2.57% (TW Business Supplies) | CVR 1.4% (Littledata Shopify median) |
|---|---|---|---|
| $2.00 "nfc business card" (RankHero) | $66.45 | $77.82 | $142.86 |
| $3.88 "metal business cards" (RankHero) | $128.90 | $150.97 | $277.14 |
| $4.14 WordStream Shopping/Gifts avg | $137.54 | $161.09 | $295.71 |
| $4.70 "custom business cards" (RankHero) | $156.15 | $182.88 | $335.71 |
| $5.87 WordStream Business Services avg | $195.02 | $228.40 | $419.29 |

Formula for social: CPC = CPM / (1000 x CTR); CAC = CPC / CVR.
- Meta at Triple Whale medians: $15.93 / (1000 x 0.0251) = $0.635 CPC; $0.635 / 0.0152 = **$41.75** (consistent with TW's reported median CPA $40.10).
- Meta at US CPM $23 (upper vendor estimate): $0.916 CPC; / 0.0152 = $60.29.
- Meta at Canada CPM $11.47 (Lebesgue): $0.457 CPC; / 0.0152 = $30.06.
- Sensitivity, new store converting at half the median (0.75%, my assumption, not a sourced figure): $84.62 at $15.93 CPM; $122.18 at $23 CPM.
- TikTok at TW medians: $4.08 / (1000 x 0.0061) = $0.669 CPC; / 0.0135 = $49.54 click-based (TW reported CPA $15.78, see caveat above).

Break-even test without inventing COGS: required gross margin on the first order = (CAC + payment fee) / AOV, payment fee = 2.9% x AOV + $0.30 (US Basic).

| Order | AOV | Fee | Margin needed, search CAC $151 | Search CAC $336 | Meta CAC $41.75 | Meta CAC $60.29 |
|---|---|---|---|---|---|---|
| Metal 100-pack | $199 | $6.07 | 78.9% | 171.8% | 24.0% | 33.3% |
| LED 100 cards at $3.99 | $399 | $11.87 | 40.8% | 87.1% | 13.4% | 18.1% |
| Acrylic 50 cards | $94 | $3.03 | 163.8% | 360.4% | 47.6% | 67.4% |
| NFC single metal card | $49.99 | $1.75 | 305.5% | 675.1% | 87.0% | 124.1% |
| NFC single plastic card | $24.99 | $1.02 | 608.2% | 1347.5% | 171.2% | 245.3% |

(All computed. Margin needed above 100% means the first order cannot pay back the ad cost at any product cost.)

Reading: generic Google search is too expensive for anything except high-AOV packs (LED 100+, metal 100+) at better-than-median conversion. Single NFC cards cannot be bought with paid traffic on the first order; they need multi-card team orders or repeat/subscription revenue. Meta at benchmark efficiency is workable only for orders of roughly $100+ with healthy margin, and the benchmark comes from established brands.

### 7. How small sellers in this category actually got sales (case studies)

| Company | Product | Numbers | Channel evidence | Source / access |
|---|---|---|---|---|
| Wave Connect (Montreal) | NFC/QR cards, later team SaaS | $25K/month revenue; $300,000 revenue at a point; ~400 pre-orders at $15; retail $29.99; "12,000 customers" | Founder TikTok videos (100k+ impressions, 1,000-person waitlist); paid ads on Facebook, Instagram, YouTube, Google, LinkedIn called "a disaster" (high CPC, thin margins); "Most of our 12,000 customers were acquired organically on LinkedIn"; pivoted to B2B teams | https://www.starterstory.com/stories/wave-cnct (fetched; published 22 Sep 2023, older than 2025) |
| Popl | NFC tag/card + app | 700,000+ units, $2.7M sales, $450k+ ARR subscription (April 2021) | TikTok videos up to 80M views; Facebook/Instagram paid about 60% of growth, 40% organic; bulk sales for events | https://techcrunch.com/2021/04/19/popl-tops-2-7m-in-sales-for-its-technology-that-replaces-business-cards (fetched; 2021, old) |
| MyMetalBusinessCard (La Habra, CA) | Metal cards | Founded 2011; called "World's Largest Metal Business Card Company"; customers include Tesla, Yale; no revenue | Ranks #1 organic for "metal business cards" and also runs Google Ads; ad copy mentions "Wholesale Program" and "Pro Reseller Support" | https://news.fullerton.edu/2020/06/metal-business-card-entrepreneur (fetched; 2020, old); SpyFu metal page (fetched) |
| V1CE (UK) | Metal NFC cards | Latka lists about $2.2M 2025 revenue, 20 staff, bootstrapped (company-reported/estimated, entity match uncertain) | Bulk tiers 5+/10+/25+/50+ with team names and per-employee QR | https://getlatka.com/companies/v1ce.co (snippet; weak); https://v1cehelp.zohodesk.eu/portal/en/kb/articles/pricing-and-bulk-order-discounts-for-v1ce-cards (fetched) |
| Linq | NFC cards + CRM | Dealroom: about $8.8M revenue and 87 staff in 2026 (other databases disagree) | Brokerage-branded product (Engel & Volkers Linq card) | https://dealroom.co/companies/linqapp/ (snippet; weak) |
| Laser side-hustle claims (metal cards) | Metal cards made locally | $80-150 per 100 cards, "$2,800 per week" owner example | Laser-machine vendor marketing; unverifiable | https://tyvok.com/blogs/news/10-ways-make-1000-week-laser-engraving-2026 (snippet; vendor marketing, weak) |

No Starter Story, Indie Hackers or Reddit case with numbers was found for an acrylic or LED card store (gap). Shopify Community threads repeatedly advise getting organic sales before paying for Meta ads and report Meta-driven conversion as low as 0.49% (https://community.shopify.com/ threads, snippet only).

### 8. B2B channels

- Realtors: NAR membership 1,438,569 as of late June 2026, down from 1,463,352 a year earlier (https://www.nar.realtor/newsroom/experienced-realtors-anchor-the-industry-as-housing-affordability-remains-top-hurdle-new-nar-report, snippet). Brokerage-wide card orders are normal in print: one printer describes uploading a spreadsheet so a "500-card order becomes 20 agents with 25 cards each" (4over4 help page, https://www.4over4.com/help/placing-an-order/can-i-order-real-estate-printing-materials-for-my-entire-team, snippet). Linq sells an Engel & Volkers-branded card (snippet). No independent case study of brokerages buying premium/NFC cards in bulk was found.
- Team pricing that competitors use: Blinq 10% off 20-49 cards, 15% 50-99, 20% 100-199, 25% 200+ (fetched, https://blinq.me/nfc-business-card). Popl Teams $5/user/month monthly or $4 yearly, 5-member minimum (https://support.popl.co/en/articles/11116371-pricing-for-small-teams, snippet). The NFC players monetize teams through SaaS, not card reorders.
- Salons/beauty: acrylic and frosted cards on Etsy are explicitly marketed to "Salon, Spa" and "Hairstylist, Nail Tech, Lash" buyers (RankHero listing sample, fetched). Evidence of demand exists; evidence of bulk B2B contracts does not.
- Wedding planners: no evidence found (gap).
- Faire: standard marketplace commission 15%, 0% on Faire Direct retailers (Faire help centre, https://www.faire.com/support/articles/360015893392, snippet). Faire sells stock to retailers; a few NFC "tap" cards are listed (e.g. Tap and Share, $67.50 minimum order, snippet), but personalized business cards do not fit a wholesale-to-retail model.
- Reseller route: MyMetalBusinessCard advertises a wholesale/reseller program (SpyFu ad capture, fetched) - a US supplier that could replace China sourcing for metal.

### 9. Repeat purchase

| Statistic | Value | Basis | Source / access |
|---|---|---|---|
| Share of MOO business-card orders that are reorders | 32% in 2025; "nearly a third", steady for years | MOO order data 2021-2025 | https://www.moo.com/blog/au/inspiration/are-business-cards-still-relevant (fetched; dated 17 May 2026, figures "Updated October 2026"; company data) |
| MOO 2024 card customers who reordered within 12 months | 34.75% | same | same |
| US professionals who still hand out cards | 78% at least occasionally; more than half weekly | 800 US working professionals, 2025 survey | https://vistaprint.com/hub/the-importance-of-business-cards (fetched; published 25 Sep 2026; vendor survey) |
| "88% of cards thrown away in a week" | MOO says the stat cannot be traced to a primary source | - | MOO page above (fetched) |
| Subscription reorder offered by an acrylic card seller | monthly / 3-month / 6-month same-design subscriptions at a discount | product options | bcardscreation product page (fetched) |

Computed: with a 34.75% 12-month reorder rate and one reorder per returning buyer, expected first-year orders per new customer = 1 + 0.3475 = 1.35 (computed; an upper-bound simplification for paper cards at MOO, which has brand and habit advantages). NFC cards are sold as a replacement for reorders ("Your Last Business Card" in Dot.'s Google ad; Mobilo "80% Cheaper Than Paper Cards", SpyFu ad captures, fetched), so NFC repeat revenue comes from new staff and subscriptions, not reorders. No reorder data for metal, acrylic or LED cards was found.

## Conclusions for the go/no-go decision

1. Paid search on generic terms is the expensive channel: indicative CAC $129-$336 for "metal"/"custom business cards" at CPC $3.88-$4.70 and 1.4%-3.0% conversion (computed). It only pays back on 100-card packs with high margins, and search volume for the LED and acrylic niches is tiny (about 500 and 630 US searches/month).
2. Paid social is cheaper per purchase on benchmarks (Meta about $42-$60, TikTok $16-$50), but the benchmarks come from established brands; a new store's CVR is likely lower and the CAC would roughly double (sensitivity only).
3. The founders with numbers grew through organic video (TikTok), founder-led LinkedIn, and B2B team sales, not through paid ads on single cards.
4. The B2B team/brokerage order (many cards per account, SaaS-style team pricing) is the structure that makes the economics work for NFC and metal; for LED and acrylic there is no direct evidence of B2B bulk buyers.
5. Reorders exist for paper cards (about a third of orders at MOO) and help lifetime value, but one reorder per year does not rescue a $150+ search CAC.

## Open questions

- Real Google Keyword Planner CPC and volume for "acrylic business cards", "LED business cards", "nfc business card" (US and Canada separately); the two tools disagree by 2-3x and Canada data was not found.
- Conversion rate and AOV for stores selling custom/personalized print products specifically (no benchmark found).
- Any founder case study with numbers for an acrylic or LED business card store in North America.
- Reorder rates for metal, acrylic, LED and NFC cards (only MOO paper-card data exists).
- Whether realtor brokerages, salon chains or wedding planners place bulk premium-card orders, at what size and price; no independent evidence found.
- Meta/TikTok performance for a new store with no pixel history and no reviews (benchmarks are from established brands).
- Google Shopping/Performance Max CPC for these products (not separately found).
