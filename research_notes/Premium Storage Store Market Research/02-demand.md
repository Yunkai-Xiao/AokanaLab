# Category and niche demand

## Scope and method

This covers Q2 and Q3 only. Data was collected on 11 Dec 2026. The shared web-search budget ran out partway through, so several items could not be searched for: Jungle Scout, Helium 10 and MerchantWords blog figures; current r/lego, r/PopMart and r/espresso counts; NRF seasonality; Pop Mart's 2026 results. After that point I only opened specific known pages and data endpoints. Sources used:
- **Google search volume:** RankHero keyword pages (rankhero.com/keywords/<term>), [opened]. RankHero is an Etsy SEO tool. Each page shows a "global search volume" with a country split. The values fall in Google Keyword Planner's rounding buckets (880 / 1,600 / 2,900 / 6,600…), but RankHero does not say where the data comes from. Treat it as a single third-party estimate (medium-weak). The data window varies by page, roughly Oct 2025 to Nov 2026. One cross-check: Exploding Topics gives "coffee station" 90.5K, the same as RankHero's 90,500.
- **Google Trends (US):** pulled from the Trends API (trends.google.com/trends/explore?geo=US&date=2021-01-01 2026-12-10&q=<term>), [opened].
  - Anomaly: from Jan to Jul 2026, unrelated terms spike at the same time. "pizza" averages 27 in Apr–Jun 2026 against a baseline of about 17. "home organization" reads 63–100 in Jan–Jul 2026, against 24–42 in late 2025, then falls back to 24–32 from Aug to Dec 2026. I treat this as a data artefact.
  - Because of that, the 5-year trend is the Aug–Nov 2026 average divided by the Aug–Nov 2021 average ("5y"). Year-on-year is Aug–Nov 2026 divided by Aug–Nov 2025 ("YoY"). Terms with index values below about 3 are coarse.
- **Amazon search volume:** ASINSIGHT report pages (asinsight.com/report/US/<term>), [opened]. These are single-week US estimates derived from Amazon's Search Frequency Rank. Weak-medium: two different terms show an identical 4,474 at the same rank, which suggests model output.
- **Amazon buyer evidence:** page 1 of amazon.com search, fetched 11 Dec 2026 in USD, [opened]. I add up the minimums of the "X+ bought in past month" badges, sponsored listings included. This is a lower bound, and generic cross-category items are mixed in.
- **TikTok:** tiktok.com/api/challenge/detail/?challengeName=<tag>, [opened], 11 Dec 2026. Counts are global and all-time.
- **Reddit:** direct access was blocked (403 or a redirect to login). Counts come from third-party directories.

## Q2. Category overview

**Answer**

*US home storage and organization market size.* The figures span about $6B to $15.8B because the firms define the market differently.

| Source | Figure | Notes | Strength |
|---|---|---|---|
| Mordor Intelligence (page updated 12 Sep 2025) | US$12.05B in 2025 → US$15.21B in 2030, 4.78% CAGR | Storage boxes are 34.56% of 2024 demand. Hypermarkets/supermarkets take 47.31% of 2024 revenue. Online is the fastest channel (7.24% CAGR) and modular units the fastest product (5.91%). | Weak (paid-report teaser) |
| Bonafide Research (published 18 Sep 2026) | ">US$12.72B in 2025" | No CAGR or channel split on the page | Weak |
| Freedonia, *US Home Organization Products 2024*, via Woodworking Network (13 Mar 2024) | +1.5%/yr to US$15.8B in 2028 | Manufacturer level, includes installed closet systems. Growth is slower than the 2020–21 spike, and high prices through 2023 hurt unit sales. Consumers are shifting "to higher-end materials like wood and textiles over plastic." | Medium (respected firm, press summary only) |
| Freedonia via MarketResearch.com | "$14.2B industry", US$15.3B in 2028 | Conflicts with the $15.8B figure | Medium, [snippet] |
| Emergen Research | US$12.5B (2024) → US$22.3B (2034), 6.2% CAGR | Page now returns 410 | Weak, [snippet] |
| Verified Market Research | ~US$6B (2024) → US$8.86B | Narrower scope | Weak, [snippet] |

Best reading: the market is about **US$12–16B and mature, growing roughly 1.5–5% a year in nominal terms**.

*Online share.* No credible figure specific to this category was found. Context:
- US Census: e-commerce was **17.9% of all US retail in Q3 2026** (US$347.3B seasonally adjusted, released 19 Nov 2026). E-commerce grew 10.4% year on year against 5.6% for total retail.
- Mordor (2024): mass offline retail still holds about 47% of the category, with online the fastest-growing channel.

*Structural signal.* The Container Store's revenue went from about US$1B (FY2021) to US$848M (FY2023). It filed Chapter 11 on 23 Dec 2024, emerged on 28 Jan 2025, and was bought by Bed Bath & Beyond Inc. for US$150M (completed 8 Jul 2026). Its 98 remaining stores are being co-branded. Specialty organization retail shrank after the pandemic spike.

*Google Trends 2021–2026, US core organization terms.* Full-year averages, with 2021 as the pandemic-elevated base:

| Term | 2021 | 2025 | Change | Aug–Nov 2026 vs 2021 |
|---|---|---|---|---|
| home organization | 19.3 | 28.5 | +48% | 1.43x (YoY 0.85) |
| storage bins | 72.4 | 65.9 | −9% | 1.01x |
| closet organizer | 63.7 | 46.0 | −28% | — |
| pantry organization | 62.8 | 36.8 | −41% | — |
| drawer organizer | 32.1 | 32.5 | flat | — |
| organizer | 36.8 | 39.8 | +8% | — |
| storage cabinet | 20.7 | 24.4 | +18% | — |
| spice rack / shoe rack / towel rack | — | — | −16% / −8% / −10% | — |

Generic functional storage is flat to declining over five years. Growth is concentrated in display and collection terms (see Q3).

*Seasonality.* Monthly Trends averages for 2022–2025, indexed within each term:
- **January "get organized" peak for functional storage:**
  - storage bins: January 86 vs October 58
  - closet organizer: January 68 vs October 44
  - pantry organization: January 66 vs May/October 37
  - drawer organizer: January 44 vs October 28
- **July–August back-to-school / college move-in bump:** storage bins Jul/Aug 73; closet organizer August 56; drawer organizer August 38; shoe rack peaks in August at 67.
- **Moving season (May–Sep):** no distinct peak. May is among the lowest months for closet, pantry and drawer terms. Only shoe and towel racks are high in Jun–Aug.
- **Q4 gifting is the dominant peak for single-category display niches:**

| Term | Dec index | Trough | Ratio |
|---|---|---|---|
| perfume organizer | 18 | Apr/May 6 | ~3x |
| cologne organizer | 27 | May 5 | ~5x |
| mug organizer | 18 | Mar/Apr 6 | ~3x |
| jewelry box | 71 | Sep 29 | ~2.4x |
| makeup organizer | 37 | Sep/Oct 17 | ~2.2x |
| watch box | 10 | Mar 5 | ~2x |

  - RankHero's global monthly figures agree: perfume organizer 27,100 (Dec 2025) vs 14,800 (Feb–Jul 2026); cologne stand 18,100 (Dec 2025) vs 3,600 (Apr 2025); jewelry box 550,000 vs 246,000.

Implication: a perfume, cologne or watch store is a Nov–Dec gift business, with peak months 2–5x the spring trough. It is not a January organization business.

**Confidence:** market size low-medium (weak sources that disagree); Trends direction medium (2026 artefact handled); seasonality medium-high.

**Sources**
- https://www.mordorintelligence.com/industry-reports/united-states-home-organizers-and-storage-market [opened]
- https://www.bonafideresearch.com/product/2609001801/united-states-home-storage-and-organization-market [opened]
- https://www.woodworkingnetwork.com/closets/home-organization-products-market-reach-158-billion [opened]
- https://marketresearch.com/Freedonia-Group-Inc-v1247/Home-Organization-Products-8979730 [snippet]
- https://www.emergenresearch.com/industry-report/us-home-organization-products-market [snippet]
- https://www.verifiedmarketresearch.com/product/us-home-organizers-and-storage-market/ [snippet]
- https://www.census.gov/retail/ecommerce.html [opened]
- https://en.wikipedia.org/wiki/The_Container_Store [opened; secondary]
- https://trends.google.com/trends/explore?geo=US&date=2021-01-01%202026-12-10&q=home%20organization (and one URL per term) [opened via the Trends API]
- https://www.rankhero.com/keywords/jewelry-box, …/cologne-stand [opened]

## Q3. Demand by niche

**Answer**

### Summary table (US unless stated)

| Niche | Google head term, US/month | Amazon head term, US/week | 5y trend | YoY | Etsy median (share ≥$100) | Community |
|---|---|---|---|---|---|---|
| Perfume | perfume organizer 6,600 | cologne organizer for men 10,077 | 2.45x (cologne organizer 8.5x) | 1.45 | $120 (52%) | r/fragrance >2.4M; #perfumetok 2.82M videos |
| Coffee/mug | coffee bar 74,000; mug organizer 880 | coffee bar 34,571; coffee bar cabinet 15,898 | coffee bar 1.67x; mug rack 0.81x | 1.07 | coffee bar organizer $105 (57%) | r/Coffee ~2.5M; #coffeebar 219k |
| Collectibles | lego display case 14,800 | lego display case 4,474 | 2.16x; Labubu −94% YoY | 1.09 | lego display $28.99 (7%) | #lego 7.74M; #labubu 3.68M |
| Watch/sunglasses/jewellery | watch box 22,200; jewelry box 135,000 | jewelry organizer 64,863; watch case 11,744 | watch box 2.35x; jewelry box 0.88x | 1.39 / 0.96 | watch display case $112 (57%) | r/Watches ~3.5M |
| Makeup | makeup organizer 27,100 | makeup organizer 80,788 | 0.86x | 1.04 | $24.99 (16%) | r/MakeupAddiction ~7.6M |
| Vinyl storage (alternative) | vinyl record storage 12,100 | 12,327 | 1.53x | 1.23 | $158.50 (61%) | #vinylcollection 753k |

### 1. Perfume and fragrance storage (lead hypothesis)

- **Google US monthly (RankHero):**
  - 6,600 each: perfume organizer (global 18,100; US share 36%; CPC $0.45); fragrance organizer; perfume tray
  - 5,400 each: perfume stand; cologne stand
  - 3,600: perfume shelf
  - 2,900 each: perfume display; perfume storage; perfume holder; perfume cabinet; cologne organizer
  - smaller: cologne holder 1,600; cologne display 1,000; perfume rack 1,000; perfume display case 880
  - "fragrance cabinet": no data
  - The raw sum, excluding "perfume tray", is about 47k a month. Real unique demand is lower: Keyword Planner groups close variants, and "perfume display" and "fragrance display" have identical series.
- **Trend:**

| Term | 5y | YoY |
|---|---|---|
| perfume organizer | 2.45x | 1.45 |
| perfume display | 3.3x | 1.02 |
| perfume storage | 5.2x (low base) | 1.26 |
| cologne organizer | 8.5x | 1.51 |
| perfume cabinet | 6.8x (low base) | 1.71 |
| perfume shelf | 2.9x | 1.24 |
| perfume collection | 2.7x | 1.14 |

  - RankHero's 12-month change (first month vs last month, so seasonality distorts it): +22–23% for perfume organizer, display, storage and stand; +125% for perfume cabinet (Apr 2025→Mar 2026); +83% for cologne stand.
- **Amazon weekly (ASINSIGHT):**
  - cologne organizer for men: 10,077 (5–11 Jul 2026)
  - perfume shelf: 3,429 (12–18 Jul 2026)
  - perfume holder: 3,155 (15–21 Mar 2026)
  - cologne organizer: 1,669
  - cologne display: 737; perfume organizer for dresser: 628; cologne holder: 569
  - fragrance organizer: 363 (2–8 Aug 2026)
  - "perfume organizer": page not available
- **Amazon page 1:**
  - "perfume organizer": badges add up to at least 108,800 a month. The top items are generic rotating makeup organizers ($15.99, 10K+) and a Lifewit acrylic stand (7,284 ratings, 4K+). Median price of the top 20 is $27.99.
  - "cologne organizer": at least 66,450; median $32.99. Men's wooden organizers at $26.99–47.99 each sell 3K–5K+ a month.
  - "perfume display case": at least 86,950; median $38.99, led by $6.98 acrylic risers.
  - So on Amazon this demand is currently met by cheap generic acrylic and makeup-style organizers.
- **Etsy (RankHero sample of 79 listings):** median $120; 52% of listings at $100 or more. That is the highest price acceptance among the five original niches.
- **Community:**
  - Reddit: r/fragrance over 2.4M members (ScentVerdict, updated 6 Jul 2026; a snippet gives 2,420,098); r/Colognes about 288k (8 Jul 2026).
  - TikTok: #perfumetok 2.82M videos / 42.9B views; #fragrancetok 1.48M / 23.8B; #perfumecollection 1.28M / 10.9B; #fragrancecollection 267k / 3.25B; #colognecollection 44k / 0.98B.
  - Storage-specific tags are tiny: #perfumeorganizer 13.7k / 112M; #perfumedisplay 6.5k; #perfumestorage 2.6k.
  - Buyer anecdote: an r/fragrance post on 11 Dec 2026, "ISO Travel perfume case for samples", asked where to buy just the case.
- **Read:** the hobby is large and growing fast. Storage-specific search is mid-small: about a quarter of "makeup organizer" on Google US, and its largest Amazon term (cologne organizer for men, 10,077/week) is about an eighth of "makeup organizer". It is the fastest-growing of the original niches, has a strong men's cologne gift angle, and has the best Etsy price acceptance.

### 2. Coffee bar and mug storage

- **Google US:**
  - coffee bar 74,000 (global 165,000)
  - coffee station 90,500 global (US share not shown). Exploding Topics: 90.5K volume, +47% over 2 years, status "peaked".
  - coffee mug holder 2,900; mug holder 2,900; mug rack 2,400; coffee bar organizer 1,600; mug organizer 880; mug display 880
- **Trend:**
  - coffee bar 1.67x (YoY 1.07); coffee station 1.67x (1.10); mug organizer 2.0x (1.06)
  - mug rack 0.81x
  - "coffee bar ideas": full-year 69.0 (2021) → 57.5 (2025), and lower again in 2026
- **Amazon weekly:**
  - coffee bar 34,571
  - coffee bar accessories 17,292 (7–13 Jun 2026)
  - coffee bar cabinet 15,898 (5–11 Jul 2026)
  - coffee station 9,645
  - coffee station organizer 7,763 (1–7 Mar 2026)
  - mug holder 4,559; coffee cup holder 4,474; mug rack 1,185; mug organizer 1,007; coffee mug rack 436
- **Amazon page 1:**
  - "coffee bar organizer": at least 36,950; median $30.99 (syrup rack $25.99 at 4K+; 2-tier wooden station $21.99 at 2K+)
  - "mug organizer": at least 34,000; median $24.99
  - "mug rack": at least 26,350
- **Etsy:** coffee bar organizer median $105, 57% at $100 or more (n=83); coffee station median $34.14.
- **Community:**
  - Reddit: r/Coffee about 2.5M, of whom about 102K joined in the past year (Hive Index). r/espresso: not found.
  - TikTok: #coffeebar 219k videos / 2.15B views; #coffeestation 30.6k; #mugcollection 36.4k.
- **Read:** the big demand is coffee-bar furniture and décor. "Coffee bar cabinet" is the real category of the trigger listing. Mug storage itself is small and cheap.

### 3. Collectibles display

- **Google US:**
  - display case 27,100 (CPC $1.50); lego display case 14,800; acrylic display case 6,600; lego display 5,400
  - card storage box 3,600; pokemon card display 2,400; figure display case 1,600; funko pop display 1,600; trading card display 1,600; graded card display 720
  - pop mart display 320; blind box display 210
  - labubu display 880 global (US share not shown), −79% from Oct 2025 to Sep 2026
- **Trend:**
  - lego display case 2.16x (YoY 1.09); acrylic display case 1.91x (1.19); display case 1.40x
  - funko pop display 0.80x (0.90)
  - **"labubu" peaked in June 2025. Aug–Nov 2026 averages 3.0 against 46.5 in Aug–Nov 2025 (−94%). "labubu display" is down 83%.**
- **Amazon weekly:**
  - labubu 26,751 (9–15 Aug 2026)
  - display case 16,662
  - lego display case 4,474; lego display 2,983
  - pokemon card display 1,023
  - funko pop display case 522
- **Amazon page 1:**
  - "lego display case": at least 29,000; median $42.44 (minifigure case $42.95 at 1K+)
  - "labubu display case": at least 6,500; median $32.99 (generic acrylic figure cases)
- **Etsy:** lego display median $28.99; display case $74.16.
- **Community:**
  - TikTok: #lego 7.74M videos / 129B views, but #legodisplay only 26.3k / 578M. #labubu 3.68M / 61.7B; #popmart 2.04M; #blindbox 2.59M; #funkopop 3.63M.
  - Reddit: r/labubu over 87k (June 2025, [snippet]). Current r/lego and r/PopMart counts: not found (Reddit blocked; Fanlore's 600k for r/lego dates from about 2020).
  - Labubu brought in US$423M for its company "last year" (NBC, [snippet], undated).
- **Read:** LEGO display is steady, with a mid-priced (~$40) Amazon market. Labubu is a collapsed fad in US search, so do not build on it.

### 4. Watch, sunglasses and jewellery boxes

- **Google US:**
  - jewelry box 135,000; jewelry organizer 22,200
  - watch box 22,200 (global 90,500); watch case 18,100; watch display case 5,400; watch organizer 1,000
  - jewelry display 4,400; sunglasses organizer 3,600
- **Trend:**
  - watch box 2.35x (YoY 1.39); watch case 2.18x (1.17)
  - sunglasses organizer 4.4x (very low base; YoY 2.33)
  - jewelry box 0.88x (0.96); jewelry organizer 0.96x
- **Amazon weekly:**
  - jewelry organizer 64,863; jewelry box 59,102
  - sunglass organizer 14,548; watch case 11,744
  - sunglasses organizer 7,476 (8–14 Mar 2026); watch box for men 3,931; watch boxes 411
- **Amazon page 1:**
  - "watch box": at least 39,100; median $31.99. ProCase holds the top four, including a 6-slot box at $24.99 with 8K+ sold and 7,885 ratings.
  - "sunglasses organizer": at least 25,200; median $27.54.
- **Etsy:** watch display case median $112 (57% at $100 or more); watch organizer $78; watch box $69.99; sunglasses organizer $73.30; jewelry box $35.
- **Community:** r/Watches about 3.5M; TikTok #watchcollection 257k / 1.69B; #watchbox 22.9k; #jewelrybox 185k / 1.02B.

### 5. Makeup and skincare organizers (crowded benchmark)

- **Google US:** makeup organizer 27,100 (global 49,500); makeup storage 18,100 global; vanity organizer 6,600; skincare organizer 3,600.
- **Trend:** makeup organizer 0.86x (full year −21% from 2021 to 2025); vanity organizer 1.98x.
- **Amazon:**
  - makeup organizer 80,788 searches a week (5–11 Jul 2026)
  - page-1 badges at least 258,200 a month; median $30.99
  - Vtopmart drawer organizers sell 50K+ a month (49,914 ratings)
- **Etsy:** median $24.99; 16% at $100 or more.
- **Community:** r/MakeupAddiction about 7.6M; r/SkincareAddiction about 5.1M; TikTok #makeuporganizer 275k / 1.84B.
- **Read:** the biggest demand, falling search interest, and low prices.

### 6. Other single-category niches checked

- **Vinyl record storage:** the strongest premium evidence of any term checked.
  - Google US: 12,100, plus "record storage" 8,100, which has the highest CPC observed ($2.17).
  - Amazon: 12,327 a week (22–28 Mar 2026).
  - Trend: 1.53x (YoY 1.23).
  - Etsy: median $158.50; 61% at $100 or more.
  - TikTok: #vinylcollection 753k videos / 4.08B views.
  - Downside: these are bulky furniture items.
- **Trading-card display and storage:** the fastest growth.
  - Trend: pokemon card display 7.4x (YoY 1.51); card display case 4.1x.
  - TikTok: #pokemoncards 5.85M videos. Reddit: r/PokemonTCG about 1.5M.
  - Prices are cheap: Etsy medians $18–22; Amazon page-1 median $23.99 (binders dominate).
- **Hat organizer:** huge volume but cheap.
  - Amazon: 85,982 searches a week (5–11 Jul 2026); page-1 badges at least 161,150 a month; median $21.99.
  - Google US: hat rack 22,200; hat organizer 8,100.

**Overall read on demand:** perfume storage is not the biggest niche, but it is the fastest-growing original niche with clear premium acceptance on Etsy. Watch display and vinyl storage are the strongest alternatives for premium pricing. Makeup is large but low-priced, and Labubu has collapsed.

**Confidence:** medium-low for absolute volumes (one tool each for Google and Amazon); medium for trend direction; medium-high for TikTok and Amazon badges as of the fetch date; low-medium for Reddit counts (third-party estimates).

**Sources**
- https://www.rankhero.com/keywords/perfume-organizer (and …/makeup-organizer, …/watch-box, …/lego-display-case, …/coffee-bar, …/vinyl-record-storage, …/pokemon-card-display, …/hat-organizer, etc.) [opened]
- https://explodingtopics.com/topic/coffee-station [opened]
- https://www.asinsight.com/report/US/makeup-organizer, …/cologne-organizer-for-men, …/lego-display-case, …/watch-case, …/hat-organizer, …/coffee-bar-cabinet, …/labubu, …/vinyl-record-storage [opened]
- https://www.amazon.com/s?k=perfume+organizer (and the other 11 queries; 11 Dec 2026) [opened]
- https://www.tiktok.com/api/challenge/detail/?challengeName=perfumetok (and the other tags) [opened]
- https://scentverdict.com/directory/community/r-fragrance [opened]
- https://scentverdict.com/directory/community/r-colognes [opened]
- https://thehiveindex.com/communities/r-watches/, …/r-makeupaddiction/, …/r-coffee/, …/r-pokemontcg/, …/r-skincareaddiction/ [opened]
- https://www.reddit.com/r/fragrance/ [opened, post list only]
- https://amp.knowyourmeme.com/memes/subcultures/labubu-toys [snippet]
- https://www.nbcnewyork.com/news/business/money-report/this-30-labubu-doll-became-an-international-status-symbol-it-brought-in-423-million-for-its-company-last-year/6335150/ [snippet]
- https://fanlore.org/wiki/R/lego [snippet, outdated]

## Biggest uncertainties
- All absolute Google volumes come from a single tool (RankHero) that does not say where its data comes from.
- Amazon volumes are model estimates from single weeks.
- Google Trends had an artefact in Jan–Jul 2026, and low-volume terms may have drifted upward for reasons unrelated to demand.
- No category-specific online share was found.
- Current subscriber counts for r/lego, r/PopMart and r/espresso were not found.
