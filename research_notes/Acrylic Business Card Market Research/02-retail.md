# 02 - Retail prices, competitors and evidence of sales volume

Research date: 11 December 2026. All prices were observed on that date unless another date is given.

## Question

What do the four card types (LED light-up acrylic, plain acrylic, NFC, metal) sell for to US and Canadian buyers? Who sells them? Is there evidence of real sales volume at those prices?

## Method

**Access labels used below**
- **fetched**: I opened the page through WebFetch, the Apify web-fetch actor, or Chrome, and read the value on the page.
- **snippet**: the value comes only from a search-result summary.
- **computed**: I worked the value out myself. The formula is shown.

**Amazon.com search pages.** Fetched through Apify web-fetch on 11 Dec 2026 and parsed with a local script. Searches run:
- `acrylic business cards`
- `custom clear acrylic business cards personalized`
- `LED business card`
- `light up business card`
- `custom led acrylic business card light up logo`
- `metal business cards`
- `custom metal business cards personalized`
- `NFC business card`

Two Amazon searches failed with HTTP 503: `custom acrylic business cards` and `custom nfc business card with logo`. Amazon blocks direct WebFetch (503) and Chrome. One caveat: the `metal business cards` search was served to a non-US location (every result said "Ships to Seychelles"). Its prices are in USD, but its ranking and badges may differ from what a US buyer sees. The other searches showed US delivery dates.

**Etsy.** Fetched through Chrome, which was in Etsy's Canada locale, so prices are in CAD. One listing (BKGift) was also fetched through Apify, which showed USD. WebFetch gets HTTP 403 from Etsy. Etsy shows both currencies on some listings, for example "USD 121.00 (CA$181.94)", which implies **1.5036 CAD per USD** (computed: 181.94 / 121.00). Etsy's displayed rate may include a conversion margin. I convert CAD to USD with this rate and label every conversion as computed.
- Searches run: `acrylic business cards`, `metal business cards`, `led light up business card`, `nfc business card`, and the page /market/led_business_card.
- I opened about 15 listing pages to read the quantity options, review counts, shop sales and shop location.

**DTC brands and printers.** Opened: Vistaprint.com and Vistaprint.ca (clear plastic pricing guide, read in Chrome), Vistaprint's help article on NFC, 4over4 (metal, clear), Metal Kards, My Metal Business Card, shopPOPdisplays, Flashion Statement, Custom Card Tools (Apify), Mobilo (pricing page and metal card page), Blinq (Shopify product JSON), V1CE (CA storefront and FAQ), Popl (pricing page), and Linq (business-cards page).

**Pages that failed or gave no prices**
- Printpeppermint metal: 403.
- Talkback Products LED card: the page is now 404, so only the search snippet remains.
- Popl and Linq "collections/all": no prices.
- dotlinkme.com: DNS failure.
- Blinq custom metal JSON: 429.
- UPrinting and GotPrint: prices not retrieved.
- MOO: no acrylic or metal product found.
- Zazzle: "metal" cards are printed paper (snippet).

## Key findings (short)

1. **LED light-up business cards have almost no retail presence in North America.**
   - Amazon.com: no custom LED pocket business card appears in the first 48 results for any of three LED searches (289, 162 and 168 total results). The results are LED name badges, LED desk "card lights", neon signs, and two unbranded LED "business card light" nameplates at $6.66 and $8.97 with **zero ratings**.
   - Etsy: no LED pocket business card in the top results.
   - The only North American sellers I found are small: Flashion Statement (Maine), at $6.50/card for 5+ down to $2.99/card for 500+, and Custom Card Tools, from $5.99/card with **1 review**.
   - There is **no evidence of real sales volume for LED cards at any price**.
2. **"Acrylic business cards" on Amazon are almost entirely card holders, place cards and blanks, not custom cards.**
   - The custom "clear" cards that do sell on Amazon are frosted or translucent **PVC** at **$11.95-$12.99 per 100 cards** (about $0.12-$0.13 per card), with 81-146 ratings and "100+ bought in past month" on one listing.
   - Real 3 mm acrylic is sold mainly through Etsy and small DTC shops:
     - BKGift: $0.80/card at 100, up to $6.18/card at 5.
     - WooMaker, a Canadian shop: about US$4.3-4.7/card at 25-50.
     - MimiKatiHandmade, laser-engraved: about US$3.5-3.8/card at 50-100.
3. **NFC cards have the clearest proof of sales volume, but they sell as one card per person, not in packs.**
   - dot. Card, $29.99: 2.3K ratings and "1K+ bought in past month" on its black colour alone.
   - dot. Band, $29.99: "1K+ bought".
   - Blinq Classic, $15.99: "400+ bought".
   - Brand custom cards cost $40-$60 each: Blinq Custom Classic $59.99; Mobilo Custom Design $39 list.
   - **Vistaprint discontinued NFC cards** (help article updated 12 Nov 2026), **Linq no longer sells cards**, and MOO dropped NFC in March 2020.
4. **Metal cards: Amazon demand is mostly DIY blanks.** Packs of 50-500 aluminium blanks at $0.07-$0.13 per blank carry 400+ to 600+ "bought in past month" badges.
   - Custom engraved metal cards on Amazon cost $25.56-$26.99 per 20-50 cards, have 2-39 ratings and no purchase badges.
   - US printers and DTC shops charge $2.39-$5.25 per card at 50-100 cards: 4over4, Metal Kards, My Metal Business Card.

## Price table

Abbreviations:
- **SS** = stainless steel.
- **Alu** = aluminium.
- **"Bought/mo"** = Amazon's "X bought in past month" badge.
- **Shop sales** = Etsy's lifetime shop sales count, which covers all of a shop's products, not just this listing.

### 1. LED light-up acrylic cards

| Seller (location) | Channel | Qty | Price | Per card | Sales signal | Access | Source |
|---|---|---|---|---|---|---|---|
| Flashion Statement (Auburn, ME, US) | DTC | 5+ / 10+ / 50+ / 100+ / 250+ / 500+ | unit price | $6.50 / $5.50 / $4.50 / $3.99 / $3.50 / $2.99 | none shown | fetched | https://www.flashionstatement.com/product/custom-led-business-cards/ |
| Custom Card Tools | DTC (ships from "global production locations") | starting | $5.99 | $5.99 | 1 review | fetched | https://customcardtools.com/products/led-custom-business-cards |
| Custom Card Tools | DTC | 1,000 | - | $3.59 | - | snippet | same URL |
| Talkback Products (promo distributor) | B2B promo | 300 to 10,000 | - | $3.57 to $2.21 (snippet says freight to USA included) | page now 404 | snippet | https://www.talkbackproducts.com/p/product/b0d70961-cd5b-4802-8d9d-264980205f72/custom-led-acrylic-light-up-business-card |
| Unbranded "LED Business Card Light Acrylic Nameplate" | Amazon | 1 | $8.97 / $6.66 | - | 0 ratings, no badge | fetched | https://www.amazon.com/s?k=LED+business+card (ASINs B0GYF4S29L, B0G4QVSXZP) |
| "Transparent PVC Auto-Glow LED NFC Card", blank | Amazon | 5-pack | $14.90 | $2.98 | 0 ratings | fetched | same search (B0GY1HPW1B) |
| VeinVowCraftory (NY): desk "card light", not a pocket card | Etsy | 1 | CA$17.54 | about US$11.67 (computed: 17.54/1.5036) | shop 88 sales, 5 ratings | fetched | https://www.etsy.com/listing/4581791699 |
| US eBay seller: 3 blank rechargeable LED DIY cards | eBay | 3 | $40.99 + $4.47 shipping | about $13.66 (computed: 40.99/3) | - | snippet | https://www.ebay.com/itm/276634453768 |

Three LED searches on Amazon returned no custom LED pocket business card in the top 48: `LED business card` (289 results), `light up business card` (162) and `custom led acrylic business card light up logo` (168).
- Sources: https://www.amazon.com/s?k=LED+business+card, https://www.amazon.com/s?k=light+up+business+card, https://www.amazon.com/s?k=custom+led+acrylic+business+card+light+up+logo (fetched).
- The page https://www.etsy.com/market/led_business_card, opened in Chrome, showed metal, acrylic and NFC cards and the desk light above, but no LED pocket card in the top 20.

### 2. Plain acrylic cards, and the clear or frosted plastic cards that compete with them

| Seller (location) | Material | Channel | Qty: price | Per card | Sales signal | Access | Source |
|---|---|---|---|---|---|---|---|
| BKGift (made in Türkiye, ships from Northvale NJ) | 3 mm clear acrylic, UV print, laser cut | Etsy | 5: $30.89; 10: $42.89; 20: $55.25; 50: $67.64; 100: $80.01 (sale, 40% off until 31 Dec) | $6.18 / $4.29 / $2.76 / $1.35 / $0.80 (computed) | item 21 reviews; shop 52.4k sales, 12.3k ratings | fetched (Apify, USD) | https://www.etsy.com/listing/1475233727 |
| WooMaker (Canada) | clear acrylic | Etsy | 25 (1-sided): CA$175.92; 50: CA$321.77 | CA$7.04 / CA$6.44; about US$4.68 / US$4.28 (computed) | item 5 reviews; shop 3.9k sales, 914 ratings | fetched | https://www.etsy.com/listing/1318557335 |
| MimiKatiHandmade (Cheltenham, UK) | laser-engraved frosted or coloured acrylic | Etsy | 1 sample: CA$8.75; 10: CA$62.98; 50: CA$284.29; 100: CA$524.80 | CA$5.69 at 50, CA$5.25 at 100; about US$3.78 / US$3.49 (computed) | item 18 reviews; shop 10.4k sales, 1.3k ratings; "In 10 baskets" | fetched | https://www.etsy.com/listing/960022912 |
| NutsLaser (US) | clear card, logo and QR | Etsy | 100: CA$281.92; 200: CA$360.86; 500: CA$575.13 | about US$1.87 at 100, US$0.76 at 500 (computed) | shop 89 sales, 16 ratings | fetched | https://www.etsy.com/listing/4558024042 |
| shopPOPdisplays (Woodland Park, NJ) | 0.06" clear acrylic, second-surface print | DTC | 100: $141.00 | $1.41 (computed) | "No Reviews Yet" | fetched | https://www.shoppopdisplays.com/15605/premium-06-thick-clear-acrylic-business-cards-pack-of-100.html |
| DefPrint (Türkiye) | clear PVC (titled "Acrylic") | Etsy | 50: $121; 100: $139; 200: $160; 500: $269 | $2.42 / $1.39 / $0.80 / $0.54 (computed) | item 122 reviews; shop 1.4k sales, 484 ratings | fetched | https://www.etsy.com/listing/1297408357 |
| ApachePlanetShop (California) | clear or frosted plastic | Etsy | 50 single-sided: CA$75.18; 100: CA$120.29; 500: CA$375.90 | about US$1.00 / US$0.80 / US$0.50 (computed) | item 211 reviews; shop 1.9k sales; "In 11 baskets" | fetched | https://www.etsy.com/listing/1405584054 |
| Custle (Kyiv, Ukraine) | clear PVC, silkscreen | Etsy | 50 thin: CA$141.34-291.70; 100 thin: CA$178.93-336.81 | about US$1.19+ at 100 (computed) | item 18 reviews; shop 1.5k sales | fetched | https://www.etsy.com/listing/1232213336 |
| Amazon seller | custom frosted translucent PVC | Amazon | 100: $11.95 | about $0.12 (computed) | 4.3 stars, 81 ratings, **100+ bought/mo** | fetched | https://www.amazon.com/s?k=custom+clear+acrylic+business+cards+personalized (B0G1SX1ZD5) |
| Amazon seller | custom frosted PVC | Amazon | 100: $12.95 | about $0.13 | 146 ratings | fetched | same (B0D9CXLW94) |
| Amazon seller | custom semiclear PVC | Amazon | 100: $12.99 | about $0.13 | 117 ratings | fetched | same (B0D46CPFQR) |
| Amazon seller | custom PVC 0.38 mm | Amazon | 200: $18.99 | $0.09 (Amazon unit price) | 350 ratings, **100+ bought/mo** | fetched | https://www.amazon.com/s?k=acrylic+business+cards |
| Vistaprint US | clear plastic, 0.02" or 0.03" | printer | 25: $52.99; 50: $83.99; 100: $109.99; 250: $155.99; 500: $259.99 | $2.12 / $1.68 / $1.10 / $0.63 / $0.52 | 4.3 stars, 505 reviews | fetched (Chrome, pricing guide) | https://www.vistaprint.com/business-cards/plastic/clear |
| Vistaprint Canada | clear plastic | printer | 25: $49.99; 50: $82.00; 100: $107.00; 250: $152.00 (CAD, as shown on .ca) | $2.00 / $1.64 / $1.07 / $0.61 | - | fetched | https://www.vistaprint.ca/business-cards/plastic/clear |
| 4over4 | 20 pt clear rigid vinyl | printer | 250: $125.22; 500: $130.72; 1,000: $163.67 | $0.50 / $0.26 / $0.16 | - | fetched | https://www.4over4.com/product/clear-business-cards |

In the first 48 Amazon results for `acrylic business cards`, there were **no custom acrylic business cards**. The results were card holders, place-card blanks, metal blanks and paper or PVC custom cards. The top holder listings carried badges such as "4K+ bought in past month" for a $3.99 HSYMQ-brand holder (B09Y1SPGVC).
- Source: https://www.amazon.com/s?k=acrylic+business+cards (fetched).

### 3. NFC cards

| Seller | Product | Channel | Price | Sales signal | Access | Source |
|---|---|---|---|---|---|---|
| dot. | dot. Card (black) | Amazon | $29.99 | 4.5 stars, **2.3K ratings, 1K+ bought/mo** (other colours 100+ to 400+) | fetched | https://www.amazon.com/s?k=NFC+business+card (B0C8Q5FMTW) |
| dot. | dot. Card Metal | Amazon | $49.99 | 459 ratings, **200+ bought/mo** | fetched | same (B0CPKQ6P6V) |
| dot. | dot. Band (wristband) | Amazon | $29.99 | 1.6K ratings, **1K+ bought/mo** | fetched | same (B0CP9Z6LV5) |
| dot. | dot. Thin | Amazon | $25.49 (typical $29.99) | 690 ratings, 300+ bought/mo | fetched | same (B0CR6Y9HY5) |
| Blinq | Classic Card (black) | Amazon | $15.99 | 288 ratings, **400+ bought/mo** | fetched | same (B0FNVZGZJY) |
| Blinq | Metal Card | Amazon | $35.99 | 73 ratings | fetched | same (B0G5WQX6HG) |
| Popl | Popl Card (black) | Amazon | $8.99 (typical $11.99) | 1K ratings, 50+ bought/mo | fetched | same (B09BGW5WDC) |
| Popl | Popl Card Metal Black | Amazon | $36.74 (typical $48.99) | 122 ratings | fetched | same |
| Generic | "Digital Business Card - No Subscription" | Amazon | $14.99 | 331 ratings, 100+ bought/mo | fetched | same (B0C9SVCWVC) |
| VTAG.ID | custom NFC card with your logo | Amazon | $19.99 | 12 ratings | fetched | https://www.amazon.com/s?k=custom+led+acrylic+business+card+light+up+logo (B0GX2NGTTB) |
| Blank NTAG215 PVC cards | 20 / 50 / 200 pcs | Amazon | $9.99 / $15.99-17.99 / $36.99 | $0.50 / $0.32-0.36 / $0.18 per card; 200+ bought/mo on the 20-pack | fetched | https://www.amazon.com/s?k=NFC+business+card |
| Blinq | Custom Classic (full-colour, own artwork) | DTC | **$59.99 USD** each | - | fetched (Shopify JSON, updated 2026-12-12) | https://shop.blinq.me/products/custom-nfc-card.json |
| Mobilo | Custom Design / Wood / Metal Custom | DTC | list $39 / $59 / $139; two sale sets shown ($10 / $15 / $20 and $19.50 / $29.50 / $69.50); Teams $4/user/month | claims "1M+ cards and 25k+ team activations" (vendor claim) | fetched | https://www.mobilocard.com/pricing |
| V1CE (CA storefront) | Original / Bamboo / Metal | DTC | C$114 / C$158 / C$209 | claims 510,000+ members; Trustpilot 4.4 from 1,098 reviews (vendor claim) | fetched | https://v1ce.co/collections/nfc-business-cards |
| Popl | cards and teams | DTC | no public prices; teams quoted after a demo | G2 widget shows 5,292 reviews; "5K+ happy teams" (vendor claim) | fetched | https://popl.co/pages/pricing |
| Linq | - | DTC | **no longer sells NFC cards or team plans** | - | fetched | https://linqapp.com/s/business-cards |
| Vistaprint | NFC cards with VistaConnect | printer | **discontinued**; help article updated 12 Nov 2026 | - | fetched | https://www.vistaprint.com/es/atencion-al-cliente/centro-de-ayuda/179388220885 |
| MOO | NFC Business Cards+ | printer | discontinued 31 Mar 2020 (older source) | - | snippet | https://support.moo.com/hc/en-gb/articles/360036195632-NFC-Business-Cards-discontinued |
| TheLaserLadShop (UK) | NFC metal card | Etsy | front only CA$33.93 (about US$22.57, computed); front and back CA$38.78 | item 63 reviews; shop 25.2k sales, 4.6k ratings; "In 20+ baskets" | fetched | https://www.etsy.com/listing/1613013123 |
| Abutic (California) | custom metal tap card | Etsy | front only CA$45.11-52.63 (about US$30.00, computed); 5 cards CA$210.50 (about US$28/card) | item 145 reviews; shop 826 sales; "In 20+ baskets" | fetched | https://www.etsy.com/listing/1449402018 |
| WooMaker (Canada) | black metal NFC, programmed | Etsy | 1 piece CA$187.95 | - | fetched | https://www.etsy.com/listing/1779448625 |

### 4. Metal cards

| Seller (location) | Material | Channel | Qty: price | Per card | Sales signal | Access | Source |
|---|---|---|---|---|---|---|---|
| 4over4 (US printer) | SS default; black or white +25% | printer | 50: $262.52; 100: $350.39; 250: $767.77; 1,000: $2.83/card | $5.25 / $3.50 / $3.07 / $2.83 | - | fetched | https://www.4over4.com/product/metal-business-cards |
| Metal Kards (Denver, CO) | 0.3 mm matte silver / 0.5 mm matte black | DTC | 75: $179; 100: $379 | $2.39 / $3.79 (computed) | testimonials only | fetched | https://metalkards.com/ |
| My Metal Business Card (La Habra, CA) | 0.5 mm 304 SS | DTC | 75: $199.50; 250 at $1.90/card | $2.66 / $1.90 ($475 total at 250, computed) | "thousands of 5 star reviews" claimed, none shown | fetched | https://mymetalbusinesscard.com/product/starter-pack |
| WooMaker (Canada) | black metal | Etsy | 25 (1-sided): CA$225.54; 100: CA$604.45 | about US$6.00 / US$4.02 (computed) | item 72 reviews; shop 3.9k sales | fetched | https://www.etsy.com/listing/828648991 |
| boxboybiz (Toronto) | black metal | Etsy | 1: CA$14; 10: CA$125; 100: CA$1,200 | CA$12.00 at 100 (about US$7.98) | item 16 reviews; shop 3.6k sales, 713 ratings | fetched | https://www.etsy.com/listing/1718251743 |
| GSJJPROMO (California) | engraved aluminium | Etsy | 50: CA$191.71; 100: CA$276.06; 300: CA$724.66 | about US$2.55 / US$1.84 / US$1.61 (computed) | item 1 review; shop 2.8k sales | fetched | https://www.etsy.com/listing/4476260813 |
| GalacticLasers | laser-engraved metal with QR | Etsy | 10: CA$50.51; 50: CA$113.04; 100: CA$180.40 | about US$1.50 at 50, US$1.20 at 100 (computed) | item 7 reviews; "In 9 baskets" | fetched | https://www.etsy.com/listing/1238451555 |
| Amazon sellers (China-fulfilled; delivery about 5 Jan) | custom 0.5 mm aluminium, double-sided engraving | Amazon | base option $25.56-$26.99 (unit labels imply 20-50 cards) | $0.54-$1.35 (Amazon unit labels) | 2-39 ratings, **no bought badge** | fetched | https://www.amazon.com/s?k=custom+metal+business+cards+personalized (B0FF93T4WN, B0FDP4BY6N, B0FLT42KLN, B0H6WTZBLV) |
| Amazon seller | custom SS, laser-engraved | Amazon | 10: $23.99 | $2.40 | 0 ratings | fetched | same (B0H6Z4WYBF) |
| Amazon sellers | aluminium blanks (DIY) | Amazon | 50: $5.99-$6.39; 100: $9.99-$11.99; 350: $30.99 | $0.09-$0.13 | **500+ to 600+ bought/mo** on several listings | fetched | https://www.amazon.com/s?k=metal+business+cards (non-US geo, see caveat) |
| Amazon seller | 304 SS blanks, 0.8 mm | Amazon | 30: $24.99 | $0.83 | 499 ratings, 200+ bought/mo | fetched | same (B0BN1V8R7C) |

**Baseline for comparison: paper cards on Amazon.** "Custom Business Cards - 16pt - Made in the USA (50 to 10,000 Cards)" costs $7.95 ($0.04/count), has 3.2K ratings and **8K+ bought in past month**.
- Source: https://www.amazon.com/s?k=acrylic+business+cards (B0F162CHKG), fetched.

## Typical retail price bands, as of Dec 2026

All figures computed from the tables above.

| Type | Mainstream band, per card at 50-100 qty | Cheapest serious competitor | Volume evidence |
|---|---|---|---|
| LED light-up | $3.99-$5.50 (Flashion 50-100+); $5.99 starting (Custom Card Tools) | Flashion Statement: $3.99/card at 100+, $2.99 at 500+ | **None found**: no Amazon listing with ratings, no Etsy pocket-card listing, 1 review at Custom Card Tools |
| Plain acrylic, 3 mm | $0.80-$1.41 (BKGift, shopPOPdisplays) to $3.5-$4.7 (MimiKati, WooMaker) | BKGift at $0.80/card per 100 (sale price, ships from NJ, made in Türkiye) | Moderate on Etsy (BKGift shop 52.4k sales across all products, but this listing has 21 reviews). The low end is fought by frosted PVC at $0.12-$0.13/card on Amazon and $1.10/card at Vistaprint (100) |
| NFC | $15-$30 per single card (Amazon brands); $40-$60 for custom brand cards (Mobilo list $39, Blinq $59.99) | Popl Card $8.99; generic $14.99; blank NTAG215 cards $0.18-$0.50 | **Strongest**: dot. 1K+/mo (two SKUs), Blinq 400+/mo. Sold as 1 card per person, not 100-packs |
| Metal | $1.84-$3.79 (GSJJPROMO, Metal Kards, My Metal Business Card, 4over4 at 100) up to $4-$12 (Etsy CA shops) | Amazon China-fulfilled aluminium at about $0.54-$1.35/card; GSJJPROMO about $1.84 at 100 | Weak for custom (Amazon custom listings have under 40 ratings, no badge); strong for DIY blanks (500+/mo) |

## Interpretation for the go/no-go decision

These points are my inference from the evidence above.
- The Alibaba LED card at a headline $0.22 would retail against North American LED prices of $3-$6 per card. But I found **no proof that buyers in the US or Canada buy LED business cards in volume**. The category has almost no listings on Amazon or Etsy. This could mean an untapped niche, or it could mean there is no demand. No data here separates the two.
- Plain acrylic competes with cheap frosted PVC, which shoppers often cannot tell apart from acrylic. The low end is at or below $1/card per 100 (BKGift $0.80; Vistaprint plastic $1.10). Premium Etsy acrylic sells at $3.5-$4.7 per card, but with low review counts per listing.
- NFC demand is real but concentrated in single-card, app-linked brands (dot., Blinq, Popl, Mobilo, V1CE). Two incumbents, Vistaprint and Linq, left the category in 2026. A one-off store would compete on the physical card against $15-$30 Amazon brands that bundle a free profile app.
- Metal: custom orders at $2-$4 per card are offered by several US printers. Amazon China-fulfilled sellers already undercut them at about $0.54-$1.35 per card, but have few reviews.

## Open questions

- I did not see Amazon's own US-located ranking for `metal business cards`; the page was served with a non-US location. I did not see a US-located page for `custom nfc business card with logo` either, because it returned 503.
- I have no sales counts for Flashion Statement or Custom Card Tools (LED). Their order volumes are unknown.
- I could not confirm the Talkback Products LED price tiers ($3.57-$2.21) on a live page; the page is now 404.
- I found no per-listing sales counts on Etsy. Etsy shows shop-level lifetime sales and per-listing review counts only, so listing-level volume is unknown.
- I did not retrieve UPrinting, GotPrint, MOO or Printpeppermint prices for plastic or metal cards.
- I do not know whether any North American printer (Vistaprint, MOO, 4over4) offers real acrylic, as opposed to PVC or vinyl, business cards. None was found.
- Etsy's implied CAD/USD rate (1.5036) may include Etsy's conversion margin. The USD equivalents above are approximate.
- Some Etsy prices are temporary sale prices: BKGift 40% off until 31 Dec; NutsLaser 25% off. Mobilo shows two different sale sets on one page.
