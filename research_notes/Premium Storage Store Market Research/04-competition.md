# Competitors, price bands and premium brands (non-perfume niches)

## Scope and method (Q5 and Q6, non-perfume niches)

On **11 Dec 2026, around 22:00 UTC**, I captured page 1 of Amazon US search results (about 40 to 60 listings each) for ten queries using the Apify web-fetch reader. For each listing I recorded price, star rating, rating count and the "bought in past month" badge.

Caveats on the Amazon data:
- It is one snapshot, taken in the **pre-Christmas gifting peak**, so badges are probably inflated for giftable items (watch and jewellery boxes).
- Page 1 includes some off-category items (spice racks, shoe boxes) and duplicate ASINs. The "units/mo" totals below are lower bounds and only indicative.

Other limits:
- **Temu was not retrieved.** Its search page redirected to a security-verification page, and temu.com is not indexed by the search tools. I use the lowest Amazon or Walmart prices as a proxy for the price floor.
- My web-search budget ran out near the end. Personalisation price premiums and a wider list of failed storage DTC brands are therefore incomplete.

---

## Q5. Competitors and price bands per niche (US)

**Answer**

### Page-1 Amazon summary, 11 Dec 2026 (USD, all [opened])

| Query | Price range (min / median / max) | Volume-weighted avg price | Share of page-1 "bought" units at ≥$50 | Sum of badges (lower bound, units/mo) |
|---|---|---|---|---|
| lego display case | $10.97 / $84.94 / $249.99 | $78.02 | 38.9% | ~35,750 |
| graded card display case | $14.99 / $45.99 / $199.99 | $42.94 | 20.8% | ~25,250 |
| watch box | $6.99 / $34.11 / $1,490 (winder safe) | $32.50 | 9.6% | ~56,350 |
| jewelry box | $4.79 / $39.99 / $209.99 | $31.79 | 15.1% | ~105,750 |
| labubu display case | $6.99 / $25.49 / $149.99 | $27.49 | 11.8% | ~18,600 |
| funko pop display case | $6.39 / $29.99 / $149.99 | $26.45 | 8.5% | ~20,600 |
| coffee station organizer | $14.99 / $25.99 / $79.99 | $23.69 | 0.6% | ~67,400 |
| makeup organizer | $7.99 / $29.69 / $38.69 | $21.73 | 0% | ~116,400 |
| sunglasses organizer | $6.59 / $25.99 / $59.99 | $19.25 | 0.4% | ~25,850 |
| mug organizer | $8.49 / $23.99 / $38.99 | $18.87 | 0% | ~48,100 |

Collectibles display (LEGO, graded cards) is the only group where a meaningful share of Amazon volume sits above $50. Mug, coffee-station, makeup and sunglasses storage are all priced under $40 on page 1.

### Coffee / mug storage
- **Mass market (Amazon).**
  - MyLifeUNIT mug tree: $16.99, 4.7★ (10.9K ratings), 3K+ bought/mo.
  - YearningHome hard-shell mug storage box, 2-pack: $36.99, 4.8★ (336), 1K+/mo.
  - The most expensive mug item on page 1 was $38.99.
  - Coffee station leaders are Mind Reader cup/condiment organisers ($15.39, 4.8★ 8.1K, 4K+/mo) and AmazonBasics K-cup drawer ($16.00, 29.7K ratings, 7K+/mo).
  - Upper end: Homsorout wood/metal coffee bar organiser ($39.99, 1K+/mo) and Mind Reader 3-tier ($79.99, 100+/mo).
  - Furniture-type "coffee bar" bakers racks are cheap: SUPERJARE at $47.99, 5K ratings, 2K+/mo.
- **No enclosed countertop cup cabinet like the trigger product** (white cabinet, sliding doors) appeared on page 1 of either query.
- **Premium tier.** Yamazaki Home steel countertop pieces on its own site:
  - Two-tier cabinet (mug) organiser $38; countertop rack with drawer $70; kitchen appliance rack $115.
  - Countertop drawer with pull-out shelf $195 (a Good Housekeeping Kitchen Awards 2026 winner); wide version $295.
  - Product tags list Macy's, Bloomingdale's and Verishop channels.
- **Floor:** about $8.49 to $9.98 (mug trees, clip-on hangers).

### Collectibles display
- **Labubu / Pop Mart.** Generic, unbranded acrylic cases at $8.99 to $46.99 with thin review counts:
  - 2-pack magnetic case: $40.99, 91 ratings, 100+/mo.
  - BOHOIDEE 3-tier: $18.99, 1K ratings, 1K+/mo.
  - Choowin 24-inch case: $69.99, 456 ratings.
  - No brand dominates.
- **LEGO.** Two very different premium pools:
  - **Lighted glass curio cabinets, flat-packed furniture, with real volume.** BROTTAR 4-tier: $179.99, 4.4★ (2.1K), 2K+/mo. BROTTAR 71-inch: $219.99, 1K+/mo. Lvifur 10-tier with motion sensor: $249.99, 1K+/mo. AODK RGB cabinet: $109.99, 900+/mo.
  - **Set-specific LED acrylic cases, with very little Amazon traction.** $110 to $200 with only 1 to 24 ratings each. Example: Star Trek Enterprise case $199.99, 50+/mo.
  - Licensed or branded benchmark: Room Copenhagen LEGO minifigure case 3-pack, $99.99, 4.8★ (4.5K).
  - Premium DTC: Wicked Brick (UK) prices in USD on its US store run **$20 to $274; median $79** across the first 41 products returned. Its Godzilla (21375) case is **$196 clear / $222 printed background**, shipping weight 9.5 kg.
- **Funko.** Mostly commodity:
  - Pop protector: $6.39, 4.9K ratings, 2K+/mo.
  - Acrylic shelves: $10 to $34.
  - High end: 20-pack hard-acrylic protectors at $119.99, 100+/mo.
- **Graded trading cards.**
  - Amazon: VERANI 35-slab wall case $49.49, 650 ratings, 2K+/mo. Pro-Collector "98% UV" 36-slab case $59.95, 400+/mo. VERANI LED version $82.99, 400+/mo. Aluminium LED card-show case $199.99, 50+/mo.
  - Premium DTC: Phantom Display sells single-slab acrylic displays at **$30 to $135 per piece (median $50)** across 21 products. It markets crystal cast acrylic and claims up to 99.6% UV protection (its own claim).

### Watch, sunglasses and jewellery boxes
- **Watch boxes**
  - Mass: ProCase 6-slot $24.99, 4.6★ (7.8K), **8K+/mo**. ProCase 12-slot $31.99, 5K+/mo. SONGMICS 12-slot $18.99, 16.9K ratings, 3K+/mo.
  - Amazon premium: Rothwell 12-slot solid walnut $149.95, 1.5K ratings, 400+/mo. Rothwell 8-slot leather $104.95, 300+/mo. Tawbury Bayswater 8-slot $169, 4.9★ (1K), 200+/mo. Holme & Hadfield 4-slot $134.99, 1.3K ratings, 500+/mo (sponsored).
  - Luxury DTC: **Wolf 1834 US watch boxes $385 to $929** (26 items; Brogue 10-piece $739, Earth 5-piece $929).
- **Sunglasses organisers.** There is no premium tier on page 1:
  - The top price was NEWLOOP at $59.99.
  - Leaders: Lolalet $25.99 (1.4K ratings, 1K+/mo) and ProCase 18-slot $35.99 (2.4K, 300+/mo).
- **Jewellery boxes**
  - Mass: Homde 5-layer $39.99, 4.8★ (7.5K), 8K+/mo. GeeBom $21.98, 7K+/mo. SONGMICS LED mirror jewellery armoire $74.99, 4.7★ (19.9K), 7K+/mo.
  - Amazon premium: Homruilink black walnut 6-layer locking box $209.99, 413 ratings, 200+/mo (sponsored).
  - Stackers: £90 for a classic set of 3 at John Lewis (UK) [snippet]; US$89.99 for a classic starter set at The Container Store (undated deals page) [snippet].

### Makeup organisers (the crowded benchmark)
- Vtopmart 25-pack drawer organisers: $17.99, 4.7★ (49.9K), **50K+/mo**.
- Rotating organiser: $15.99, 10K+/mo.
- StorBin 5-tier acrylic: $29.99, 9K+/mo.
- Sorbus 7-drawer acrylic: $38.69, 31.5K ratings.
- No page-1 item cost $50 or more.
- Premium sits at mass retailers rather than in DTC: OnDisplay handmade acrylic organisers at $59 to $179 on Target and Walmart [snippet].

### Price floor (Temu proxy)
Temu: not retrieved (bot verification; not in search indexes). The lowest page-1 Amazon prices were:
- watch box $6.99 to $18.99
- jewellery travel case $4.79
- Labubu case $6.99 to $8.99
- mug tree $8.49
- makeup organiser $7.99

Walmart 12-slot watch boxes were about $19 to $31 [snippet].

### Where are the empty premium slots?
1. **Designer-toy (Labubu / Pop Mart) display.** Amazon offers only unbranded $9 to $47 acrylic with fewer than 1K ratings per item. There is no lit, UV-protected or premium-finish branded line at $60 to $150. Risks: fad risk, and trademark limits on using the "Labubu" name.
2. **A better-made lighted collectibles cabinet.** Volume is already proven at $110 to $250 (BROTTAR 2K+/mo), but ratings are only 4.3 to 4.5★, which leaves room for a quality upgrade at $250 to $400. Freight and breakage are the problem: glass, plus a 9.5 kg Wicked Brick case as a reference point.
3. **Watch boxes at $170 to $385.** This gap sits between Tawbury ($169) and Wolf ($385+). Established review moats (Rothwell 1.1K to 1.5K ratings; Glenor 6.1K) make it hard to break in.
4. **Premium coffee-cup / countertop cabinet.** This slot is empty on Amazon (nothing above $39 in "mug organizer"), but Yamazaki already covers $70 to $295 in steel through department stores. The emptiness may mean there is no demand rather than an opportunity.
5. **Sunglasses and makeup.** Sunglasses are empty above $60, but there is no sign of willingness to pay more. Makeup is saturated at under $40.

**Confidence:** high for the Amazon snapshot figures (opened, one date); medium for what they imply about premium slots (December seasonality; page 1 only); low for Temu (not found).

**Sources**
- Amazon US searches, all [opened] 11 Dec 2026 via Apify web-fetch:
  - https://www.amazon.com/s?k=watch+box
  - https://www.amazon.com/s?k=jewelry+box
  - https://www.amazon.com/s?k=sunglasses+organizer
  - https://www.amazon.com/s?k=lego+display+case
  - https://www.amazon.com/s?k=labubu+display+case
  - https://www.amazon.com/s?k=funko+pop+display+case
  - https://www.amazon.com/s?k=graded+card+display+case
  - https://www.amazon.com/s?k=mug+organizer
  - https://www.amazon.com/s?k=coffee+station+organizer
  - https://www.amazon.com/s?k=makeup+organizer
- Wolf watch boxes: https://www.wolf1834.com/collections/watch-boxes [opened]
- Wicked Brick prices: https://www.wickedbrick.com/en-us/products.json?limit=250 and https://www.wickedbrick.com/en-us/products/display-case-for-lego-ideas-godzilla-21375.json [opened; price_currency USD]
- Phantom Display: https://phantomdisplay.com/products.json?limit=250 [opened]; UV claim https://phantomdisplay.com/blogs/blog/psa-slab-case-101 [snippet; vendor claim]
- Yamazaki Home countertop items: https://theyamazakihome.com/search/suggest.json?q=coffee [opened]
- Stackers: https://www.johnlewis.com/stackers-glass-classic-jewellery-box-set-of-3-layers/light-pink/p5273673 [snippet]; https://www.foxnews.com/deals/stackers-jewelry-organizers [snippet]
- OnDisplay organisers: https://www.target.com/p/ondisplay-acqua-luxury-handmade-acrylic-cosmetic-makeup-organizer/-/A-91709831 [snippet]
- Walmart watch boxes: https://www.walmart.com/browse/jewelry/watch-boxes/3891_3906_7285797 [snippet]
- Temu attempt: https://www.temu.com/search_result.html?search_key=watch%20box [opened; returned a verification page]

---

## Q6. Can storage be sold premium? Drivers, winners, failures

**Answer**

### What earns a premium (evidence from the price ladders above)
- **Lighting.** Sells at volume:
  - Unlit acrylic figure cases cluster at $15 to $40; lit glass curio cabinets sell 500 to 2K+/mo at $110 to $250 (Amazon, opened).
  - Graded-card cases: the VERANI LED version is $82.99 against $49.49 unlit (+68%).
  - Light My Bricks built a business selling only lighting for LEGO (see below).
- **Exact fit to a specific set or object, plus a printed backdrop.** Wicked Brick designs each case for one LEGO set number. Median price is $79; limited editions reach $261 to $274. The printed background adds $26 on the Godzilla case ($196 to $222, +13%).
- **Materials.**
  - Rothwell 4-slot solid walnut box is $99.95 against $44.95 for its 4-slot carbon-look glass-top box.
  - ProCase "High End Wooden" 2-layer box is $62.99 against $21.99 to $24.99 for its PU boxes.
  - Walnut 6-layer jewellery boxes reach $209.99. Volume falls sharply, though: 100 to 400 units/mo against 3K to 8K+ for $20 to $40 boxes.
- **UV glass / acrylic and locks.** These are standard selling points in the $45 to $60 card cases ("98% UV", "Lockable") and in $100 to $210 jewellery and watch boxes. I found no retailer test of the UV claims; treat them as vendor claims.
- **Heritage and craftsmanship.** Wolf sells boxes at $385 to $929. Grips (third-party estimate, weak) puts wolf1834.com's AOV at about $925 to $950 in Oct 2026.
- **Personalisation / engraving.** I found no priced evidence before the search budget ran out. Status: not found.

### Case studies (storage or display brands)

| Brand | Key numbers | Takeaway |
|---|---|---|
| **Wolf** (watch winders and boxes, LA; founded 1834) | Interview: "a $20 million business" in 2016, 60% jewellery cases. 148 UK retail accounts, 175 points of sale, trading in 50 countries. The CEO said reaching consumers directly was "expensive" (WatchPro, Feb 2017, old). Similarweb company page: revenue band $25M to $50M, 51 to 200 staff [snippet]. Grips (weak): 2025 about $20M; Oct 2026 about $2.1M, 100K sessions, conversion 2.0% to 2.5%. | Premium was built **through wholesale, trade shows and jewellers**, not pure DTC. |
| **Wicked Brick** (UK LEGO display; Ltd incorporated 31 Jan 2017) | Companies House accounts to 31 Jul 2025: **net liabilities £1,150,854** (2024: £922,258); profit-and-loss reserves –£1.15M; no P&L filed (small-company regime). Grips (weak): 2025 GMV $3.6M, down 10% to 20%; AOV $125 to $150. Semrush (weak): 374K visits in Nov 2026, 54% from the US. | A strong brand and premium prices still sit on an **accumulated deficit**. |
| **Light My Bricks** (Melbourne, LEGO lighting) | "In 2023, we grew 53 per cent, reaching $10.86 million in revenue"; six-year average growth 82%. Credits Facebook/Instagram paid ads plus organic content, regional websites and 3PLs (Inside Small Business, 26 Jun 2024; currency not stated, likely AUD). Vendor case study: grew "$10M to $15M" with "little profit", then about 15% profit after restructuring. Grips (weak): lightmybricks.com 2025 GMV $5.3M. | Collectibles **add-ons can scale through paid social**, but profit lagged growth. |
| **"Lite Brix"** | Not found: no brand by that name surfaced. Light My Bricks is probably the intended brand. | |
| **Stackers** (parent LC Designs Co. Ltd, UK, founded 1922) | FY to 31 Mar 2025: turnover **£13,141,914, +25.3%** (from £10,486,825); gross margin 44.4%; "Rest of world" sales **£4.48M vs £2.26M**; 46 employees. Caveat: LC Designs distributes other giftware and housewares too, so not all of this is Stackers. | Modular "build your own" jewellery box, sold through John Lewis, The Container Store and its own site. Overseas sales doubled. |
| **Glenor Co** (Amazon-native watch boxes) | B01D0MRXCC: **$59.33** (list $79.95), 4.8★ from 6,107 ratings, but Best Sellers Rank **#314 in Watch Cabinets & Cases** on 11 Dec 2026. Fakespot (2023) rated about 75.8% of reviews reliable [snippet]. | A big review count did not protect its ranking against $20 to $30 ProCase and SONGMICS boxes. Revenue: not found. |
| **Yamazaki Home** (Japanese steel minimalism) | Particl (weak): about $9.2M e-commerce sales Jan to Jun 2026; 392 products; top-10 sellers priced $79 to $198. Canada launch 4 Mar 2026 (Dish Rack CA$135, Cart CA$213). Sold via Crate & Barrel, Target, Best Buy, Wayfair, Macy's and Bloomingdale's. | A design-led premium of roughly 2 to 5 times Amazon prices, with **multichannel wholesale** distribution. |
| **Open Spaces** (Pattern Brands storage DTC, launched 2019) | Pattern Brands raised $60M in debt and equity to buy home DTC brands (2021) [snippet]. Its entryway rack sold for $174 to $184 [snippet]. On 11 Dec 2026 **getopenspaces.com redirects to patternbrands.com, which lists only Onsen, Miracle Made and GIR**. Grips (weak): 2025 GMV $916K, down 50%+; Oct 2026 about 265 sessions. | A **premium storage DTC brand that appears to have been wound down**. |
| **Folden Lane** (vegan-leather storage, NY) | DTC first, then shifted around 2023 to almost 100% wholesale (about 10,000 doors: HomeGoods, Kohl's, West Elm, BJ's) to escape customer acquisition costs; about $3M raised (Modern Retail, Feb 2025). | DTC economics failed; wholesale worked. |
| **The Container Store** | Revenue about $1B in 2021 and $848M in FY2023 (net loss about $103M). Chapter 11 filed 23 Dec 2024; emerged 28 Jan 2025 owned by its lenders. Bed Bath & Beyond Inc. agreed on 2 Apr 2026 to buy it for about **$150M in stock and convertible notes**; deal **closed 8 Jul 2026**. About 98 to 100+ stores are being co-branded "The Container Store/Bed Bath & Beyond", and up to 30% of inventory was liquidated (Apr 2026). Comparable sales fell 12.5% in the quarter before filing; Target and Walmart are cited as competitors. | Specialist storage retail lost to mass retailers and a weak housing market. |
| **The Home Edit / Brightroom** | Walmart's The Home Edit line: $9.98 to $24.98 (Jan 2022). Target's Brightroom: 450+ products, from $1, mostly under $25 (Jan 2022). No 2025–26 sales figures found. | Mass retailers anchor "aesthetic organising" below $25. |

### Synthesis
Storage can sell at premium prices, but premium volume clusters in **collectibles display** (lit cabinets, set-specific cases, slab displays) and **heritage watch and jewellery boxes**. It does not cluster in mug, coffee, makeup or sunglasses organisers.

The brands that reached $10M or more (Wolf, Stackers' parent, Light My Bricks, Yamazaki) relied on wholesale, marketplaces or paid social across several regional stores. Pure-DTC premium storage brands show losses or decline (Wicked Brick's deficit, Open Spaces wound down, Folden Lane's pivot). The specialist retailer (The Container Store) went bankrupt.

**Confidence:** medium. Companies House, interview and press figures are solid. Grips, Particl and Semrush estimates are weak. Personalisation premiums: not found.

**Sources**
- Wolf: https://www.watchpro.com/watchpro-feature-hungry-like-a-wolf/ [opened, 2017]; https://www.similarweb.com/company/wolf1834.com [snippet]; https://gripsintelligence.com/insights/retailers/wolf1834.com [opened, weak]
- Wicked Brick: https://find-and-update.company-information.service.gov.uk/company/10593685/filing-history [opened] and accounts iXBRL (filed 22 Apr 2026) [opened]; https://gripsintelligence.com/insights/retailers/wickedbrick.com [opened, weak]; https://pt.semrush.com/website/wickedbrick.com/overview [opened, weak]
- Light My Bricks: https://insidesmallbusiness.com.au/management/growth/lego-in-a-whole-new-light [opened]; https://www.the-entourage.com/case-studies-old/how-a-passion-project-became-a-15m-business [opened, vendor case study]; https://gripsintelligence.com/insights/retailers/lightmybricks.com [opened, weak]
- Stackers / LC Designs: https://find-and-update.company-information.service.gov.uk/company/00360505/filing-history [opened] and FY2025 accounts iXBRL [opened]
- Glenor Co: https://www.amazon.com/dp/B01D0MRXCC [opened 11 Dec 2026]; https://www.fakespot.com/product/glenor-co-watch-box-for-men-12-slot-luxury-carbon-fiber-design-display-case-large-holder-metal-buckle-black [snippet]
- Yamazaki Home: https://particl.com/company/yamazaki-home [opened, weak]; https://www.newswire.ca/news-releases/yamazaki-home-launches-in-canada-bringing-small-space-solutions-to-the-north-857600796.html [opened]; https://www.crateandbarrel.com/yamazaki-tower-small-white-kitchen-steel-rack/s516167 [snippet]
- Open Spaces: https://getopenspaces.com/ → https://www.patternbrands.com/ [opened]; https://www.modernretail.co/startups/dtc-briefing-pattern-brands-pivots-to-acquiring-startups/ [snippet]; https://gripsintelligence.com/insights/retailers/getopenspaces.com [opened, weak]; https://www.madewell.com/open-spaces-entryway-storage-rack-N1746.html [snippet]
- Folden Lane: https://www.modernretail.co/operations/how-a-home-storage-solutions-startup-navigated-the-transition-from-dtc-to-homegoods-and-kohls/ [opened]
- The Container Store: https://www.retaildive.com/news/bed-bath-beyond-agrees-acquire-container-store-150m/816448/ [opened]; https://www.autobound.ai/companies/bed-bath-beyond/8-k/bed-bath-and-beyond-completed-its-acquisition-43ac0cf0 [opened]; https://en.wikipedia.org/wiki/The_Container_Store [opened]; https://fortune.com/2024/12/23/the-container-store-files-for-bankruptcy-housing-crisis-cash-flow/ [opened]
- The Home Edit: https://corporate.walmart.com/news/2022/01/04/walmart-expands-home-assortment-helps-make-organizing-simple-stylish-and-affordable-with-the-home-edit-collection [opened]
- Brightroom: https://corporate.target.com/article/2022/01/brightroom-home-storage-and-organization [opened]

**Not found / limits:** Temu prices; personalisation and engraving price premiums; Glenor and Stackers-brand-only revenue; any 2025–26 Home Edit sales figures. My web-search budget ran out before I could search more widely for other failed storage DTC brands.
