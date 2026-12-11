# 07 - Gap: can a new store buy customers profitably?

Competitor ad longevity (Meta, TikTok, Google) and a second US CPC source for metal, acrylic and NFC card terms.

Research date: 11 December 2026. All ad observations are a snapshot taken on that day.

## Question

1. Do competitors keep paid ads running for metal, acrylic/clear, NFC and light-up business cards in the US and Canada? Ads that run for 60 days or more suggest the advertiser earns a positive return on ad spend (ROAS).
2. What is a reconciled US cost per click (CPC) for "metal business cards", "custom metal business cards", "acrylic business cards" and "nfc business cards", using a second free tool to check RankHero ($3.88 metal, $2.00 NFC) and SpyFu?
3. What does search CAC become (CAC = CPC / CVR at 1.4% and 3.0%)?

Why it matters: earlier notes (05-acquisition.md) found that a $199 metal order needs about 24% gross margin at a Meta CAC of about $42, and about 79% at a search CAC of about $151. All of these CAC figures came from benchmarks for established brands.

## Method

### Tools and access

- Meta Ad Library (facebook.com/ads/library): opened in the Chrome browser through the Claude-in-Chrome extension, in a new tab. No login step was performed by the agent. Settings: Ad category "All ads", "Active" ads only, `search_type=keyword_exact_phrase` (exact phrase, to avoid noise). One broader `keyword_unordered` run was added for "acrylic business card". The page text was parsed with JavaScript: per ad card it reads "Started running on", the page (advertiser) name, the number of versions, and any `$` amounts in the ad text. Infinite scroll was triggered 4-8 times per query. For large result sets, not every ad was loaded (for example 146 of about 290).
- Ad age = 11 Dec 2026 minus "Started running on" (computed). "60 days or more" means started on or before 12 Oct 2026.
- TikTok Creative Center Top Ads: opened in Chrome, region United States, last 180 days, keyword typed into the site's search box.
- Google Ads Transparency Center: opened in Chrome. Region United States, "Last 30 days", platform filter `SEARCH` and `SHOPPING`, looked up by domain.
- CPC tools: WordStream Free Keyword Tool (keyword typed in, "All Industries", "United States"; no email given), SpyFu keyword overview (public page, rendered in Chrome), Ubersuggest (unregistered: one free search). The Ahrefs Free Keyword Generator was opened, but its free output has no CPC column and it did not run from URL parameters, so it was not used.
- Google's definition of "top of page bid" ranges: WebFetch.

### Searches and pages

| What | URL pattern | Result |
|---|---|---|
| Meta US "metal business card" | https://www.facebook.com/ads/library/?active_status=active&ad_type=all&country=US&q=%22metal%20business%20card%22&search_type=keyword_exact_phrase&media_type=all | OK, ~43 results |
| Meta US "metal business cards" | same pattern, q=%22metal%20business%20cards%22 | OK, ~51 results (run twice) |
| Meta US "acrylic business card" | same, q=%22acrylic%20business%20card%22 | OK, 0 results |
| Meta US "acrylic business cards" | same, q=%22acrylic%20business%20cards%22 | OK, ~1 result |
| Meta US acrylic business card (unordered) | https://www.facebook.com/ads/library/?active_status=active&ad_type=all&country=US&q=acrylic%20business%20card&search_type=keyword_unordered&media_type=all | OK, ~82 results, mostly noise |
| Meta US "clear business cards" | same, q=%22clear%20business%20cards%22 | OK, 0 results |
| Meta US "NFC business card" | same, q=%22NFC%20business%20card%22 | OK, ~8 results |
| Meta US "light up business card" | same, q=%22light%20up%20business%20card%22 | OK, 0 results |
| Meta US "LED business card" (extra) | same, q=%22LED%20business%20card%22 | OK, ~1 result (not a card seller) |
| Meta US "digital business card" (extra, NFC proxy) | same, q=%22digital%20business%20card%22 | OK, ~290 results, 146 loaded |
| Meta CA, same terms | same patterns with country=CA | OK (see table) |
| TikTok Top Ads | https://ads.tiktok.com/business/creativecenter/inspiration/topads/pc/en?period=180&region=US | Partial: only 4 ads visible without login |
| Google Ads Transparency | https://adstransparency.google.com/?region=US&domain=DOMAIN&platform=SEARCH&preset-date=Last+30+days (and platform=SHOPPING) | OK for 10 domains |
| WordStream FKT | https://tools.wordstream.com/fkt?website=metal+business+cards (and acrylic, nfc, light up, custom business cards) | OK |
| SpyFu | https://www.spyfu.com/keyword/overview?query=metal%20business%20cards (and 5 more terms) | OK; CPC rendered in Chrome |
| Ubersuggest | https://ubersuggest.com/en/research-topics/ai-keyword-overview?lang=en&keyword=metal%20business%20cards&locId=2840 | OK for 1 term; more terms need sign-up |
| Google Ads Help "About Keyword Planner forecasts" | https://support.google.com/google-ads/answer/3022575 | OK |
| Quick Metal Cards product page | https://quickmetalcards.com/product/black-quick-metal-cards---classic | OK (Chrome) |
| Engraven Card home | https://www.engravencard.com/ | OK (Chrome) |

### Pages that failed or were limited

- WebFetch of quickmetalcards.com and mymetalbusinesscard.com returned no prices (JavaScript-rendered pages). Prices for Quick Metal Cards were then read in Chrome.
- TikTok Creative Center: the keyword in the URL was ignored. After typing the keyword, only 4 ads were shown, with "Log in to access all Top Ads". Not logged in, so the full list is a gap.
- Ubersuggest: the unregistered version allows one search. Only "metal business cards" was checked.
- Semrush keyword overview needs an account. Not attempted.
- Ahrefs Free Keyword Generator shows volume and difficulty, not CPC. Not used for CPC.
- The WebSearch budget for this session ran out near the end. No further searches were possible, so the last steps used direct page fetches only.

## Findings

### 1. Meta Ad Library: active advertisers by term (11 Dec 2026)

"Results" is Meta's own approximate count. It counts ad versions, so it can be higher than the number of ad cards. "Card sellers" counts advertisers whose ad sells the card itself. Laser-machine makers, card-holder sellers, Temu and unrelated ads are excluded.

| Term (exact phrase) | US results | US distinct pages | US card sellers | CA results | CA card sellers |
|---|---|---|---|---|---|
| metal business card | ~43 | 18 (Dot.cards creator pages counted separately) | 4: My Business Card (mymetalbusinesscard.com), Quickmetalcards.com, Dot.cards (with 7 creator partnership pages), Everyday Carry (engravencard.com) | ~3 | 0 (1 advertiser, Meritessia, sells a card holder) |
| metal business cards | ~51 | 15 | 6 pages / 5 companies: My Business Card, Quickmetalcards.com (same Google advertiser as My Metal Business Card LLC, see section 3), Dot.cards (creator ad), Gifts Made Great Engraving Co, Oros Custom Laser Engravings, Everyday Carry | 0 | 0 |
| acrylic business card | 0 | 0 | 0 | 0 | 0 |
| acrylic business cards | ~1 | 1 | 0 (Spa TD, a Vietnamese-language local print shop, started 8 Dec 2026) | not run | - |
| clear business cards | 0 | 0 | 0 | 0 | 0 |
| NFC business card | ~8 | 3 | 2: Blinq (4 ads), TapRaven (1 ad). The third page (Flowtica) sells an AI voice recorder | ~1 | 1: TapRaven |
| light up business card | 0 | 0 | 0 | 0 | 0 |
| LED business card (extra) | ~1 | 1 | 0 (the same Spa TD print-shop ad) | not run | - |
| digital business card (extra, NFC proxy) | ~290 (146 loaded) | 39 | about 10 sellers of NFC or digital cards (Dot.cards, HeyDrop, Ovou, Contact Co., One Tap, OneTapConnect, Oh It's Live, TapRaven, Cardaro, Mar-kit). Many other pages are realtors whose listing ads link to HiHello or Popl profiles | ~18 | 3: Ovou, HeyDrop, a page named "Digital Business Card" |

Broad run, unordered "acrylic business card" in the US: about 82 results from 31 pages. No direct-to-consumer acrylic business-card seller was found. Hits included Alibaba.com (3 ads, from 29 Oct 2026, showing $5.45 / $250 / $1.70 amounts), "Acrylic custom made" (a B2B acrylic maker offering 50-piece minimums, from 18 Nov 2026), xTool and WeCreat laser machines, nail salons and Vietnamese-language print shops. Source: https://www.facebook.com/ads/library/?active_status=active&ad_type=all&country=US&q=acrylic%20business%20card&search_type=keyword_unordered&media_type=all (fetched in Chrome).

### 2. Advertiser longevity, price and pack size (US unless stated)

Age is in days to 11 Dec 2026 (computed). "Ads 60 days or more" counts only the ads that matched the query.

| Advertiser (domain) | Product | Query where seen | Active ads matched | Oldest still-running ad started | Age (days) | Ads 60 days or more | Price / pack in creative | Source |
|---|---|---|---|---|---|---|---|---|
| My Business Card (mymetalbusinesscard.com) | Metal cards, US-made | metal business cards | 13 ads (14 versions) | 22 Jan 2025 | 688 | 11 of 13 | No price in ad text. One ad offers a money-back promise from the founder. Site starter pack (from 02-retail.md): 75 cards $199.50 | Meta US "metal business cards" (fetched in Chrome); price from https://mymetalbusinesscard.com/product/starter-pack via 02-retail.md |
| Quickmetalcards.com (same owner as above, per Google) | Budget black metal cards | metal business card / metal business cards | 1 / 7 | 25 Feb 2026 | 289 | 1 of 1 / 4 of 7 (oldest in plural query 28 Jul 2026, 136 days) | "about $1.50 each" and "~$1.50/Card"; compares with "$3-$5 per card". Site: 25 = $99 ($3.96), 50 = $125 ($2.50), 100 = $150 ($1.50), 150 = $210 ($1.40), 200 = $264 ($1.32), 250 = $305 ($1.22) | Meta US (fetched in Chrome); https://quickmetalcards.com/product/black-quick-metal-cards---classic (fetched in Chrome); 150 and 200 quantities computed as $210 / $1.40 and $264 / $1.32 |
| Dot.cards (dotcards.net) | NFC card, band and metal card, with app | digital business card | 83 ads (own page plus creator "with Dot.cards" partnership pages) | 13 Oct 2025 | 424 | 21 of 83 | No price in ad text. The ads say one "dot.metal" purchase includes a free lifetime profile. Amazon (02-retail.md): dot. Card $29.99, Card Metal $49.99 per single card | Meta US "digital business card" (fetched in Chrome) |
| Dot.cards creator partnership ads | same | metal business card | 9 ads across 8 pages | 13 Nov 2026 | 28 | 0 | none | Meta US "metal business card" (fetched in Chrome) |
| Blinq (blinq.me) | Metal NFC card plus free app | NFC business card | 4 | 2 Dec 2026 | 9 | 0 | "No subscriptions"; "The NFC card that sold out 3x" (brushed silver, gold, rose gold, black). Amazon metal card $35.99 (02-retail.md) | Meta US "NFC business card" (fetched in Chrome) |
| TapRaven (tapraven.com) | NFC card bundled with SaaS | NFC business card (US and CA) | 1 | 5 Dec 2026 | 6 | 0 | First classic NFC card free with a paid annual Pro or Business plan; "U.S. and Canada" | Meta US and CA (fetched in Chrome) |
| Ovou (ovou.com) | NFC cards plus teams | digital business card (US and CA) | 1 | 31 Oct 2026 | 41 | 0 | none in text | Meta US and CA (fetched in Chrome) |
| HeyDrop | Digital card app | digital business card (US and CA) | 2 | 2 Jun 2026 | 192 | 1 of 2 | none (links to the app store) | Meta US and CA (fetched in Chrome) |
| Contact Co. (contactco.com) | Apple Watch band used as an NFC digital card | digital business card | 10 | 18 Nov 2026 | 23 | 0 | "58% off"; $75 / $60 amounts in text | Meta US (fetched in Chrome) |
| OneTapConnect / One Tap / Oh It's Live / Cardaro | Digital and NFC cards | digital business card | 1-3 each | 21 Nov to 5 Dec 2026 | 6-20 | 0 | $99 (OneTapConnect Black Friday; Oh It's Live "$99 once"); Cardaro $6.99 | Meta US (fetched in Chrome) |
| Everyday Carry (engravencard.com, Boise, Idaho) | Metal cards; the main line is metal credit-card conversions at $189-$291 | metal business card(s) | 2 | 9 Dec 2026 | 2 | 0 | "Order 25 to 1,000 cards"; proof before production | Meta US (fetched in Chrome); https://www.engravencard.com/ (fetched in Chrome) |
| Oros Custom Laser Engravings | Local laser shop, metal cards | metal business cards | 1 | 6 Dec 2026 | 5 | 0 | "Business Card Packages Starting at $75" (pack size not stated); targets realtors, contractors, barbers | Meta US (fetched in Chrome) |
| Gifts Made Great Engraving Co | Local engraver | metal business cards | 1 | 21 Nov 2026 | 20 | 0 | none | Meta US (fetched in Chrome) |
| Spa TD | Vietnamese-language US print shop | acrylic business cards / LED business card | 1 | 8 Dec 2026 | 3 | 0 | none | Meta US (fetched in Chrome) |

Key reading:
- Only two sellers keep card ads running for 60+ days: **My Metal Business Card**, including its Quick Metal Cards brand (11 of 13 ads 60+ days, oldest 688 days), and **Dot.** (21 of 83 ads 60+ days, oldest 424 days). Both are established brands. MMBC has operated since 2011 per 05-acquisition.md. Dot. sells an app-linked NFC product. Every other card seller's matching ads started within the last 41 days.
- **No acrylic, clear or light-up/LED card seller advertises on Meta in the US or Canada** under these terms. HeyDrop is an app, not a card.
- **Canada is almost empty**: 0 metal sellers, 0 acrylic, 0 light-up, 1 NFC (TapRaven, 6 days old). Under "digital business card" only Ovou (41 days) and HeyDrop (192 days) appear.

### 3. Google Ads Transparency Center (region US, last 30 days to 11 Dec 2026)

Counts are ad creatives shown in the period. They are not spend.

| Domain | Verified advertiser | Search ads | Shopping ads | Notes |
|---|---|---|---|---|
| mymetalbusinesscard.com | My Metal Business Card LLC | 68 | 1 | 69 Search ads "any time"; 71 ads all platforms |
| quickmetalcards.com | My Metal Business Card LLC | 8 | 2 | Search ad headline "Metal Cards Low As $0.95 Each", "Etched In The USA", "Free USA Shipping" |
| puremetalcards.com | Tak Man Tam | 22 | 0 | |
| engravencard.com | Travis Jean LLC | 3 | not checked | an all-platform query on first load showed 1 ad |
| dotcards.net | dot cards, Inc | 90 | ~200 | heavy Shopping |
| blinq.me | Blinq Technologies Pty Ltd | 59 | 14 | |
| ovou.com | OVOU Inc. (plus 2 individual advertisers) | 22 | 0 | |
| popl.co | Popl Co | 87 | 0 | |
| mobilocard.com | Lulu Systems, Inc. | 63 | 22 | |
| tapraven.com | none | 0 (all platforms) | - | Meta only |

Source: https://adstransparency.google.com/?region=US&domain=DOMAIN&platform=SEARCH&preset-date=Last+30+days and the same URL with platform=SHOPPING (fetched in Chrome, 11 Dec 2026).

Reading: all 5 metal sellers and 4 of the 5 NFC sellers checked run Google Search ads. Dot., Blinq, Mobilo and the MMBC brands also run Shopping ads. Quick Metal Cards is run by the same verified Google advertiser as MyMetalBusinessCard, so the market leader also owns the low-price ($0.95-$1.50 per card) brand.

### 4. TikTok Creative Center Top Ads (US, last 180 days, keyword "business card")

Logged out, the site shows 4 ads: a perfume brand, Design.com's AI logo generator, a second "IT Services" ad, and "JOJO" (Bags category, a card-holder style product). None is a metal, acrylic, NFC or LED card seller. The page says "Log in to access all Top Ads". Source: https://ads.tiktok.com/business/creativecenter/inspiration/topads/pc/en?period=180&region=US (fetched in Chrome). The full list is a gap.

### 5. Second US CPC source and reconciliation

Source definitions:
- WordStream Free Keyword Tool shows Google Ads "Top of page bid (low range)" and "(high range)". Google defines the low range as "an approximation of the 20th percentile" and the high range as an approximation of the 80th percentile of what advertisers historically paid (https://support.google.com/google-ads/answer/3022575, fetched). These are bid ranges, not average CPC. WordStream is a vendor tool, but the data comes from Google.
- SpyFu "Cost Per Click" is a single modelled estimate (vendor).
- Ubersuggest "Cost Per Click" is a single estimate (vendor).
- RankHero is an Etsy-seller SEO tool; market not stated (from 05-acquisition.md; vendor).

| Term (US) | WordStream volume | WordStream top-of-page bid, low-high (midpoint, computed) | SpyFu CPC (volume, advertisers) | Ubersuggest CPC | RankHero CPC | Reconciled planning range | Point used |
|---|---|---|---|---|---|---|---|
| metal business cards | 6,600 | $1.24-$8.34 ($4.79) | $2.62 (Google SV 6,600; 41 advertisers) | $6.10 (SV 6.6K) | $3.88 | $2.62-$6.10 (all point estimates); bid band $1.24-$8.34 | $3.88 (median of 3 point sources, computed) |
| custom metal business cards | 590 | $1.23-$7.93 ($4.58) | $9.00 (Google SV 110; 12 advertisers; thin data) | not checked | none | $4.58-$9.00; bid band $1.23-$7.93 | $4.58 (WordStream midpoint) |
| acrylic business cards | 210 | $1.03-$5.90 ($3.47) | $2.72 (Google SV 320; 12 advertisers; SpyFu-estimated monthly spend only $7.20) | not checked | none (404) | $2.72-$3.47; bid band $1.03-$5.90 | $3.47 (WordStream midpoint) |
| nfc business cards | 5,400 | $1.06-$5.26 ($3.16) | "nfc business cards" $0.00 (no data, 34 advertisers); "nfc business card" $1.52 (Google SV 720; 22 advertisers) | not checked | $2.00 ("nfc business card") | $1.52-$3.16; bid band $1.06-$5.26 | $2.00 (median of 3, computed) |
| light up business cards (context) | 90 | $1.65-$8.46 | n/a | n/a | n/a | - | - |
| custom business cards (context) | 22,200 | $2.25-$8.32 | $6.25 (58 advertisers; SpyFu-estimated $16,214/month) | - | $4.70 | - | - |

Sources: WordStream https://tools.wordstream.com/fkt?website=metal+business+cards, ...=acrylic+business+cards, ...=nfc+business+cards, ...=light+up+business+cards, ...=custom+business+cards (fetched in Chrome, US, All Industries); SpyFu https://www.spyfu.com/keyword/overview?query=metal%20business%20cards, ?query=custom%20metal%20business%20cards, ?query=acrylic%20business%20cards, ?query=nfc%20business%20cards, ?query=nfc%20business%20card, ?query=custom%20business%20cards, ?query=metal%20business%20card ("metal business card": $2.87, 15 advertisers) (fetched in Chrome); Ubersuggest (fetched in Chrome); RankHero via 05-acquisition.md.

Reconciliation verdict: on CPC, the "2-3x" disagreement between RankHero and SpyFu does not hold. RankHero's $3.88 (metal) and $2.00 (NFC) sit inside the range of the other tools, and close to the median. SpyFu is about 30% lower for metal ($2.62) and Ubersuggest about 60% higher ($6.10). The 2-3x gap in 05-acquisition.md was in search volume, not CPC. WordStream (Google data) confirms the US volume figures: 6,600 metal, 5,400 NFC. For acrylic it shows 210 (SpyFu 440 own / 320 Google).

### 6. Recomputed search CAC (US)

Formula: CAC = CPC / CVR, where CVR = purchase conversion rate of paid clicks. CVR 1.4% = Littledata Shopify median; 3.0% is close to the Triple Whale Google median of 3.01% (both from 05-acquisition.md). All values computed.

| Term | CPC input | CAC at 1.4% | CAC at 3.0% |
|---|---|---|---|
| metal business cards | $1.24 (WS low) | $88.57 | $41.33 |
| | $2.62 (SpyFu) | $187.14 | $87.33 |
| | **$3.88 (median)** | **$277.14** | **$129.33** |
| | $4.79 (WS mid) | $342.14 | $159.67 |
| | $6.10 (Ubersuggest) | $435.71 | $203.33 |
| custom metal business cards | $1.23 (WS low) | $87.86 | $41.00 |
| | **$4.58 (WS mid)** | **$327.14** | **$152.67** |
| | $9.00 (SpyFu) | $642.86 | $300.00 |
| acrylic business cards | $1.03 (WS low) | $73.57 | $34.33 |
| | $2.72 (SpyFu) | $194.29 | $90.67 |
| | **$3.47 (WS mid)** | **$247.50** | **$115.50** |
| nfc business cards | $1.06 (WS low) | $75.71 | $35.33 |
| | $1.52 (SpyFu) | $108.57 | $50.67 |
| | **$2.00 (median)** | **$142.86** | **$66.67** |
| | $3.16 (WS mid) | $225.71 | $105.33 |

Example: $3.88 / 0.014 = $277.14; $3.88 / 0.030 = $129.33.

Break-even gross margin on the first order = (CAC + 2.9% x AOV + $0.30) / AOV (Shopify US Basic card fee, from 05-acquisition.md). All computed:

| AOV | CAC $41.33 (metal, WS low, 3%) | CAC $87.33 (SpyFu, 3%) | CAC $129.33 (median, 3%) | CAC $187.14 (SpyFu, 1.4%) |
|---|---|---|---|---|
| $199 (about 75-100 premium metal cards) | 23.8% | 46.9% | 68.0% | 97.1% |
| $150 (100 cards at the Quick Metal Cards price) | 30.7% | 61.3% | 89.3% | 127.9% |
| $49.99 (one Dot.-style metal NFC card) | 86.2% | 178.2% | 262.2% | 377.9% |

The search CAC at the central CPC ($3.88, 3% CVR) is $129. That is close to the $151 used before. The finding that search pays back only on large, high-margin metal orders stands. For single NFC cards ($30-$50 AOV), search CAC is above the order value at almost any CPC in the range. Only brands with a recurring subscription or team seats can afford it.

## What this means for the go/no-go

- **Proof that paid acquisition works exists only for incumbents.** Two advertisers keep card ads running for 60+ days on Meta: MMBC with Quick Metal Cards (since Jan 2025) and Dot. (since Oct 2025). They also run large Google Search and Shopping programmes. A new store would bid against them, and the US-etched, free-shipping price floor is $150 per 100 metal cards ($1.50/card; "low as $0.95" in Google ads).
- **For acrylic, clear and light-up/LED cards, no seller in the US or Canada runs Meta ads**, and none of the 4 TikTok top ads visible without login is a card seller. The paid channel is unproven for exactly the product that triggered this project. Search volume is also tiny (210 and 90 US searches/month on WordStream).
- **Canada has almost no paid competition for these terms**, which could mean low CPMs. But no advertiser has shown that the channel works there.
- New metal entrants (Everyday Carry, Oros, Gifts Made Great) all started their ads in the last 2-20 days. Watching whether their ads are still live in February 2027 is a cheap test of whether a small player can make Meta pay.

## Open questions

- TikTok Creative Center full Top Ads list for "business card", "metal business card" and "NFC card" (needs login).
- Real Keyword Planner average CPC (not bid ranges) for the four terms, and Canada CPC. Neither WordStream nor SpyFu was run for Canada.
- Ubersuggest and Semrush CPC for the acrylic, custom metal and NFC terms (need sign-up).
- Meta Ad Library keyword search only matches ad text. Ads that say "metal cards" without "business card" (likely many MMBC and Quick Metal Cards ads) are missed, so counts are lower bounds. Searching by advertiser page (for example MMBC's full page) would give total ad counts.
- Whether Dot.'s creator partnership ads are paid whitelisting or affiliate ads. Their spend and ROAS are not visible.
- Actual conversion rates for a new store (no public data). The 1.4%-3.0% range comes from benchmarks for established stores.
- Whether "Pure Metal Cards" (advertiser Tak Man Tam, 22 Search ads) imports from China. That would be a direct comparable for the drop-ship model. Not checked.
