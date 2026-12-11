# 10 - Gap: local finishing of imported blanks vs US white-label vs China drop-ship

Research date: 11 December 2026. All prices in USD unless marked CAD. "fetched" = page opened (WebFetch or Chrome); "snippet" = search-result text only; "computed" = my arithmetic, formula shown.

## Question

Only China drop-ship has been costed (see `03-supply.md`, section 7). This note costs the two alternatives:

- **(a) Blanks + local finishing:** buy blank stainless/aluminium, 3 mm acrylic and NTAG215 cards in bulk, then laser-mark, UV-print and NFC-encode in North America. What do the machines cost, what does each card cost, how fast is it, and at what monthly volume does it beat China drop-ship?
- **(b) US white-label:** what do US trade or blind-shipping suppliers charge per card at 25, 50 and 100, how fast are they, and do they blind-ship?

Why it matters: NFC cards sell one per person, and many acrylic and metal orders are 25-75 cards. China suppliers mostly set a minimum of 100 per design. China drop-ship also needs 5-15 working days of production before shipping. Competitors ship in 48 hours (Blinq) or 5 business days (My Metal Business Card Quick Cards).

## Method

- **WebSearch:** none. The shared web-search budget for this run was already used up when this task started (the tool returned "web search budget is used up"). All data below comes from opening vendor pages whose URLs were known, found by following links from vendor home pages, or taken from earlier notes in this folder. Vendor sites' own catalogue and search pages were used. No general search engine was queried.
- **Pages opened (WebFetch):** mymetalbusinesscard.com/wholesale, its home page, and four product pages (stainless steel, stainless steel Quick, metal NFC, Quick metal NFC, 24-hour); 4over.com/plastic-business-cards; yousendweprint.com/product/clear-acrylic; commarker.com; store.gototags.com (home, blank NFC cards, NTAG215 card, desktop NFC hardware); gototags.com/software; taptag.shop white-label page; Apple App Store NFC Tools listing; two Chongqing Colorful acrylic blank product pages on Made-in-China.
- **Pages opened (Chrome, own tab, closed afterwards):** xtool.com F2 Ultra, F1 Ultra, F2 Ultra UV, aluminium business cards and conveyor product pages; eufymake.com E1 product page; store.commarker.com B4 page; monportlaser.com fiber-laser collection; made-in-china.com "Stainless Steel Business Card" and "Blank Acrylic Card" listing pages; taptag.shop/collections/all.
- **Failed:** WebFetch got HTTP 429 from xtool.com, monportlaser.com, store.commarker.com, nfctagify.com and taptag.shop (Chrome was used instead). eufymake.com/products/e1 and several guessed xTool, GoToTags and Jukebox Print URLs returned 404. The Made-in-China listing pages returned 403 to WebFetch (Chrome worked). An Alibaba showroom page showed a CAPTCHA wall in Chrome; it was not bypassed. Google Play's NFC Tools page came back truncated. gotprint.com guessed URL 404. atomm.com project search returned nothing usable.
- **Inputs reused from `03-supply.md` (same folder):** China drop-ship landed cost per card at 100 pcs, US duty rates (stainless article 7326 = 77.9%; acrylic 3926.90.99 = 25.3%; NFC 8523.52 = 37.5%), forwarder express USD 8.50/kg, DHL China-US published rate table × 1.185 fuel, entry fees USD 20.27 per shipment.

## Findings

### A. Equipment for local finishing (US prices, 11 Dec 2026, holiday sale prices)

| Machine | What it does for cards | Price (sale / list) | Key specs | Source | Access |
|---|---|---|---|---|---|
| xTool F1 Ultra (20 W fiber + 20 W diode, enclosed) | Marks and engraves stainless and aluminium (fiber). Diode engraves only "some dark opaque acrylic", not clear | **$2,299** standalone (MSRP shown $2,999 / $3,599); + conveyor $2,749; deluxe $3,959; "ships in 1 business day" | 220 × 220 mm bed; up to 10,000 mm/s; Class 4; 250-275 W | https://www.xtool.com/products/xtool-f1-ultra-20w-fiber-diode-dual-laser-engraver | fetched (Chrome) |
| xTool F2 Ultra (60 W MOPA + 40 W diode) | Colour marking on stainless (MOPA), deep engrave, cut thin metal. Same acrylic limits as F1 | **$4,899** (MSRP $5,299); + conveyor $5,149 | 220 × 220 mm; 15,000 mm/s; 48 MP dual cameras | https://www.xtool.com/products/xtool-f2-ultra-60w-mopa-40w-diode-dual-laser-engraver | fetched (Chrome) |
| xTool F2 Ultra UV (5 W UV) | Engraves glass, crystal and **acrylic**; cuts acrylic only if "Not Fully Transparent" | **$3,599** (MSRP $4,299); "MOPA+UV Ultimate Business Duo" $7,099 | 15,000 mm/s; dual 48 MP cameras | https://www.xtool.com/products/xtool-f2-ultra-uv-5w-uv-laser-engraver | fetched (Chrome) |
| ComMarker B4 fiber (open galvo, not enclosed) | Marks stainless and aluminium | **$1,299** for 110 V / 20 W, no rotary (was $1,999); 30/50/100 W options priced higher (not captured) | 110 mm and 200 mm lenses; 11 kg; LightBurn/EZCAD2; 4.94/5 from 330 reviews | https://store.commarker.com/products/b4-fiber-laser-engraver | fetched (Chrome) |
| ComMarker Omni XE (UV) | UV engraving (acrylic, glass) | "Starting From $3299" | - | https://www.commarker.com/ | fetched |
| Monport GM Pro 20/30/50 W fiber (integrated, autofocus) | Metal marking | Sale $1,410-2,788 (range across wattages) | - | https://monportlaser.com/collections/fiber-laser-engravers | fetched (Chrome) |
| eufyMake E1 UV printer | Full-colour + white ink on acrylic, metal, PVC | **$2,409** Basic bundle (E1 + ink set); Deluxe Plus $3,709; ink cartridge "Start from $19.99" | Flatbed up to 330 × 420 mm; 1440 DPI; "In stock. Ships in 1-3 business days" | https://www.eufymake.com/products/eufymake-e1 | fetched (Chrome) |
| ACS ACR122U NFC reader/writer (GoToTags) | Encodes NTAG215 from a PC | **$49.59** (ACR1252U $44.32) | - | https://store.gototags.com/hardware/nfc-hardware/desktop-nfc-hardware/ | fetched |
| GoToTags Desktop App | Bulk NFC encoding software | Paid by "prepaid credits" (rate not shown) | - | https://gototags.com/software | fetched |
| NFC Tools (iOS) | Writes URLs to NTAG213/215/216 from a phone | **Free**; Pro in-app $3.99; 4.6 from ~15K ratings | - | https://apps.apple.com/us/app/nfc-tools/id1252962749 | fetched |

Things that matter more than price:
- **No fiber or diode machine engraves clear acrylic.** xTool's own spec table lists diode-engravable acrylic only as "Some Dark Opaque Acrylic". Clear acrylic needs a UV laser ($3,299-3,599) or the UV printer. A CO2 laser was not priced.
- ComMarker B4 and Monport GM Pro are open galvo lasers. Laser glasses, an enclosure and fume extraction are extra and were not priced. xTool F1/F2 Ultra are enclosed.
- **Vendor ink cost for the UV printer:** eufyMake's own worked example puts ink at **$0.63** for a 50 × 70 mm white + CMYK print (fridge magnet; material $0.43; retail $6.00). Scaled to a CR80 card (85.5 × 54 mm = 4,617 mm² vs 3,500 mm²), that is **$0.83 per full-coverage side** (computed: 0.63 × 4,617 / 3,500). A logo-only print would use less. Source: eufymake.com E1 page "Is a UV Printer Worth it? Costs and Profits" (vendor marketing).

### B. Blank prices (500-1,000 units unless noted)

| Blank | Supplier | Price | MOQ / tier | Notes | Source | Access |
|---|---|---|---|---|---|---|
| Stainless steel blank card | Zhongshan Xiangda Metal Arts (Made-in-China) | **$0.35** | 500 | "Stainless Steel Blank Laser Engraving" | https://www.made-in-china.com/products-search/hot-china-products/Stainless_Steel_Business_Card.html | fetched (Chrome) |
| Stainless/aluminium blank, anodized black | Shenzhen Ai-Mich (Made-in-China) | $0.15-0.45 | 500 | material mix not clear | same listing page | fetched (Chrome) |
| Stainless "leather texture gold brushed" card | Shenzhen Jianhe Smartcard | $0.16-0.20 | 500 | | same | fetched (Chrome) |
| Blank metal (Al/Cu/stainless) | Yicheng Industrial | $0.28-0.38 | 5,000 | | same | fetched (Chrome) |
| Stainless NFC blank (NTAG213/215/216) | Sails RFID | $0.45-0.51 | 100 | | same | fetched (Chrome) |
| **Aluminium business cards, US retail** | xTool (ships from US, free shipping over $89) | **$29.99 per 300** = **$0.10/card** (computed 29.99 / 300); $10.99 per 60 = $0.18 | pack | **0.18 mm** thick, 3.39" × 2.13", black/blue/frosted/multicolour; much thinner than 0.5 mm stainless | https://www.xtool.com/products/metal-business-cards | fetched (Chrome) |
| 3 mm clear acrylic CR80 blank (2/3/5 mm options) | Chongqing Colorful Technology | **$0.22-0.56** | 100 (elsewhere "200") | "5-7 Working Days"; 5 days for 1-1,000 pcs; express 3-5 days; sample US$10 | https://cqcolorfulcard.en.made-in-china.com/product/HdiagYqcgsGx/China-Printable-Transparent-Acrylic-Sheet-Manufacturer-Blank-Clear-Acrylic-Cards-for-UV-Printing.html | fetched |
| 3 mm clear acrylic CR80 blank | Chongqing Colorful Technology | **$0.14-0.34** | 1,000 (page conflicts: "usually 200") | 5 days for 1-1,000 pcs; 7 days for 1,001-10,000 | https://cqcolorfulcard.en.made-in-china.com/product/twOAhkuJYyTm/China-Custom-Printable-Acrylic-Card-Blank-Clear-Acrylic-PVC-Alternative-Card-Supplier.html | fetched |
| Clear acrylic CR80 blank | Chongqing Colorful | $0.10 | 10,000 | thickness not shown on listing | Blank_Acrylic_Card listing page | fetched (Chrome) |
| **NTAG215 white PVC card, US** | GoToTags (US distributor) | **$0.48 (10+), $0.35 (100+), $0.33 (1,000+), $0.27 (10,000+)**; 200-pack $49.98 = $0.25/card (computed) | | CR80, 0.9 mm; "printable with select card printers" incl. UV | https://store.gototags.com/nfc-pvc-card-ntag215/ ; https://store.gototags.com/nfc-tags/nfc-cards/blank-nfc-cards/ | fetched |
| NTAG213 white PVC card, US | GoToTags | $0.30 (as low as $0.20); 200-pack $47.98 = $0.24 | | | same | fetched |
| NTAG215 printed PVC, China | Shenzhen Topuwang | $0.50 (650-1,299), $0.40 (1,300-12,999) | 120-130 | from `03-supply.md` | see 03 | fetched (earlier) |

**Landed cost of imported blanks (computed, US, same method and rates as `03-supply.md` section 7):**

- Stainless blank, 500 pcs at $0.35: goods $175.00 + duty 77.9% (HTS 7326) $136.33 + shipping 10 kg ($85.00 forwarder at $8.50/kg, or $220.24 DHL published × 1.185 fuel) + entry fees $20.27 = $416.60-551.84 → **$0.83-1.10 per blank**.
- 3 mm acrylic blank, 1,000 pcs: weight 16.5 g each (85.5 × 54 × 3 mm × 1.19 g/cm³), so about 20 kg billable. Low: $0.14 × 1,000 = $140 + duty 25.3% $35.42 + $170.00 shipping + $20.27 = $365.69 → **$0.37**. High: $0.34 × 1,000 = $340 + $86.02 + DHL (107.97 + 15 × 15.58) × 1.185 = $404.88 + $20.27 = $851.17 → **$0.85 per blank**.
- NTAG215 PVC: the US price from GoToTags ($0.25-0.35) is already below China's price plus 37.5% duty and freight, so no import is needed.

### C. Variable cost per finished card, local model (computed, excluding labour, packaging and outbound postage)

| Card | Blank | Process cost | Total per card | Note |
|---|---|---|---|---|
| Metal, aluminium (US blank) | $0.10 | laser only; electricity not sourced, assumed near zero | **$0.10** | 0.18 mm card; thinner product |
| Metal, stainless (imported) | $0.83-1.10 | laser only | **$0.83-1.10** | 0.5 mm-class product |
| Plain acrylic, UV-printed full colour (one side, full coverage) | $0.37-0.85 | ink $0.83 | **$1.20-1.68** | upper bound; logo-only uses less ink |
| Plain acrylic, UV-laser engraved | $0.37-0.85 | ~0 | **$0.37-0.85** | needs a $3,299-3,599 UV laser |
| NFC PVC, UV-printed one side + encoded | $0.25-0.35 ($0.48 at 10+) | ink $0.83; encoding free with phone app | **$1.08-1.18** ($1.31 at 10+ tier) | |

**Throughput (cards per hour): no vendor or reviewer figure for marking one business card was found.** The only vendor claim is xTool's "In just 30 seconds, F1 Ultra can earn extra by customization" (F1 Ultra page, vendor marketing, not card-specific). Bed geometry (computed): the xTool 220 × 220 mm bed holds 2 × 4 = 8 CR80 cards per load (220/85.5 = 2.57; 220/54 = 4.07). ComMarker's 110 mm lens holds 1 × 2 = 2 cards, and the 200 mm lens 2 × 3 = 6. If a card took 30 s (the vendor's generic figure) and loading were ignored, the ceiling would be 120 cards/hour (computed 3,600 / 30). Treat this as a scenario, not a measured rate.

### D. US white-label / trade suppliers

**My Metal Business Card (MMBC) reseller programme** (https://mymetalbusinesscard.com/wholesale, fetched):
- "Discounts go as high as 41%, but will vary by product and quantity ordered". Trade prices show only after login.
- No minimum order. Blind shipping available: the order ships to your client with no MMBC branding.
- Standard production about 3 weeks; Quick Cards ship within 5 business days of artwork confirmation.
- Eligibility: print brokers, printers, graphic designers and ad agencies, with a business licence. Excluded: "individuals selling or gifting cards" and resellers outside the art/print industry. An online card store would need to qualify as a print reseller.

Retail per card (fetched from product pages, 11 Dec 2026) and **best-case trade price at 41% off** (computed: retail × 0.59). Real discounts may be smaller.

| MMBC product | Production time | Retail @25 | @50 | @100 | Trade @25 (-41%) | @50 | @100 | Source |
|---|---|---|---|---|---|---|---|---|
| Stainless Quick Metal Cards (0.5 mm, full colour or laser etch both sides) | "as little as 5 business days" after proof; 24/48 h options listed at $0 | $7.00 | $4.00 | $2.50 | $4.13 | $2.36 | $1.475 | https://mymetalbusinesscard.com/product/stainless-steel-quick-metal-cards/ |
| 24 Hour Metal Business Cards (0.5 mm matte black, silver etch, no colour) | "ready-to-ship within 24 hours of artwork approval" | $12.00 | $7.00 | $5.30 | $7.08 | $4.13 | $3.13 | https://mymetalbusinesscard.com/product/24-hour-metal-business-cards/ |
| Stainless Steel (fully custom, 0.5 mm) | "2-3 weeks" after artwork | $7.70 | $4.40 | $2.75 | $4.54 | $2.60 | $1.62 | https://mymetalbusinesscard.com/product/stainless-steel-business-cards/ |
| Quick Metal NFC (1 mm black stainless, NTAG213) | 24 h / 48 h / 5 days | $9.25 | $8.75 | $8.45 | $5.46 | $5.16 | $4.99 | https://mymetalbusinesscard.com/product/quick-metal-nfc-business-cards/ |
| Metal NFC (custom, NTAG215, free encoding) | "roughly 2-3 weeks" | $18.40 | $10.35 | $7.19 | $10.86 | $6.11 | $4.24 | https://mymetalbusinesscard.com/product/metal-nfc-business-cards/ |

Single-card prices: Quick Metal NFC $75.00 for 1 and $29.00 each at 5. Custom Metal NFC $172.50 for 1. Single metal cards are therefore not viable through MMBC. All MMBC products ship by FedEx Ground; the shipping charge was not shown.

**Tap Tag (Hopewell, NY) NFC white-label** (https://taptag.shop/pages/white-label-nfc-items-digital-business-cards, fetched):
- Partner price 30% below retail. Most products get 50% off at 10-99 units and up to 70% off at 1,000+, but "Classic cards stay at a flat 30% off."
- No minimum and no monthly fee; a refundable prepaid deposit of $200 or more is required.
- Plain packaging; packing slip shows your order number. Ships next business day from NY. US shipping flat $8 by USPS Ground (about 5-7 business days); international flat $38.
- The tap-profile software is "not white-labeled".
- Retail prices on taptag.shop/collections/all were displayed in **CAD** (the store had geolocated to Canada; fetched in Chrome): Custom Plastic Tap Card from **CAD 44**, Custom Black Anodized Stainless Steel from CAD 73, Custom Bamboo CAD 44, Iridescent Chrome CAD 73, Anodized Brass CAD 88, Gold-Plated Stainless CAD 117. Partner price for a plastic card = CAD 44 × 0.70 = **CAD 30.80, about US$21.42** at 1.438 (computed), plus $8 US shipping.

**Other US trade options checked:**
- **4over** (trade printer): 20 pt clear, frosted and white plastic cards; turnaround "4 business days or 7 business days". Prices only via "Get a custom estimate" or a reseller account. Blind shipping not mentioned on the page. https://4over.com/plastic-business-cards (fetched).
- **YouSendWePrint** (wholesalers only): clear acrylic 3/5/6 mm, priced per square foot inside the order form. Volume discounts 10% (17-64 sq ft) to 19.65% (161+ sq ft); "Minimum order for this product is $56.9". No business-card size and no blind shipping mentioned. https://www.yousendweprint.com/product/clear-acrylic (fetched).
- No US blind-shipping wholesaler with **published per-card trade prices for acrylic business cards** was found.

### E. Comparison of the three supply models (US customer)

China drop-ship figures are from `03-supply.md` section 7: landed per card at 100 pcs, low (forwarder) to high (DHL) shipping, US duty included. At 25 and 50, the per-card figure assumes the buyer must still pay for the supplier's 100-per-design minimum (computed: 100-pc order cost ÷ cards delivered).

| | China drop-ship | Blanks + local finishing | US white-label |
|---|---|---|---|
| **Metal, per card @100** | $1.05-1.60 (stainless, 77.9% duty) | $0.83-1.10 (imported stainless) or $0.10 (US aluminium) + labour | MMBC Quick $1.475-2.50; custom $1.62-2.75 |
| **Metal @50** | $2.10-3.20 (MOQ 100) | same per-card as @100 | MMBC Quick $2.36-4.00 |
| **Metal @25** | $4.20-6.40 (MOQ 100) | same per-card | MMBC Quick $4.13-7.00 |
| **Plain acrylic @100** | $0.71-1.21 | $1.20-1.68 UV-printed (full coverage), or $0.37-0.85 UV-laser engraved | no published trade price found |
| **Acrylic @50 / @25** | $1.42-2.42 / $2.84-4.84 (MOQ 100) | same per-card as @100 | - |
| **NFC @100** | $1.32-1.78 (PVC, 37.5% duty) | $1.08-1.18 (printed PVC) | MMBC metal NFC $4.24-7.19; Tap Tag plastic: not quoted at 100 |
| **NFC, 1 card** | not available (MOQ 100-130 per design; smallest seen MOQ 10) | ~$1.31 + postage | Tap Tag plastic ≈ CAD 30.80 (≈US$21.42) + $8 shipping; MMBC Quick metal NFC $44.25-75.00 |
| **Upfront cost** | samples about $1-10 each | $1,299 (ComMarker B4, metal only) to $2,299 (F1 Ultra); + $2,409 eufyMake E1 for colour/NFC printing; + $49.59 reader (or a free phone app). Metal + colour + NFC kit = **$4,757.59** (computed 2,299 + 2,409 + 49.59). Clear-acrylic engraving needs +$3,299-3,599. Blank stock: 500 stainless ≈ $417-552; 1,000 acrylic ≈ $366-851 (computed above) | $0 (MMBC: business licence plus approval); Tap Tag: $200 refundable deposit |
| **Lead time to ship** | production 5-15 working days (acrylic 5 days, metal and NFC "within 15 working days") + express 3-5 days, so about 2-4 weeks door to door | limited by own capacity; blanks restock 2-4 weeks | MMBC 24-hour metal: 24 h; Quick: ≤5 business days; custom: 2-3 weeks. Tap Tag: next business day + USPS 5-7 business days. 4over plastic: 4 or 7 business days |
| **Blind shipping** | possible, but parcel shows China origin and customs paperwork | yes (you ship it yourself) | MMBC yes; Tap Tag yes (plain packaging); 4over and YouSendWePrint not stated |

### F. Break-even of local finishing (computed, excluding labour)

1. **Metal, xTool F1 Ultra ($2,299) vs China drop-ship, 100-card orders:**
   - Imported stainless blank: saving $0.22-0.50 per card (1.05 − 0.83; 1.60 − 1.10). Break-even 4,598-10,450 cards, or **383-871 cards/month** to pay back in 12 months.
   - US aluminium blank: saving $0.95-1.50 per card. Break-even 1,533-2,420 cards, or 128-202 cards/month.
2. **Metal, 50-card orders vs China (forced to buy 100):** a China order costs $105-160; a local order costs $41.50-55 (stainless) or $5 (aluminium). That saves $63.50-105 (stainless) or $100-155 (aluminium) per order. Break-even **22-36 orders** (stainless) or 15-23 orders (aluminium) with the F1 Ultra, or about 2-3 orders a month over a year.
3. **Metal vs MMBC Quick at best-case trade price:**

   | Order size | Saving per order, stainless blank | F1 Ultra break-even | ComMarker B4 ($1,299) break-even |
   |---|---|---|---|
   | 50 cards | $63.00-76.50 | 30-37 orders | 17-21 orders |
   | 100 cards | $37.50-64.50 | 36-61 orders | 20-35 orders |

   With aluminium blanks the F1 Ultra pays back in 17-20 orders (computed).
4. **Acrylic with the eufyMake E1 ($2,409), 50-card orders vs China:** saves only $11-37 per order, so break-even is 65-219 orders. **At 100-card orders, full-coverage UV printing costs more per card than China.** Local acrylic is justified by speed and small orders, not by unit cost.
5. **NFC with E1 + ACR122U ($2,458.59):**
   - vs China at 100: saves $0.24-0.60 per card, break-even 4,098-10,244 cards. Not worth it.
   - vs Tap Tag white-label for **single printed plastic cards**: saves about US$20.11 per card (21.42 − 1.31), so break-even is about **122 single-card orders**.
   - Encoding only (blank white card, no print) needs ≤$50 capex.

## Takeaways for the decision

- The cheapest test with no inventory is US white-label. MMBC blind-ships metal with no minimum and ships Quick Cards in 5 business days or 24-hour cards in a day. Tap Tag blind-ships NFC next business day. The catch is margin: best-case MMBC trade at 50 Quick stainless is $2.36/card ($118 per order). A single white-label plastic NFC card costs about US$21 + $8 shipping before any markup.
- The cheapest metal capex is a $1,299 ComMarker B4 (open frame; safety kit extra) or a $2,299 enclosed xTool F1 Ultra. Against China's 100-per-design minimum, local metal pays back in about 20-40 orders of 50 cards.
- Clear acrylic is the weak spot for local finishing: fiber and diode lasers cannot engrave it. UV-printing it costs more per card than China at 100 pcs. Engraving it needs a $3,300-3,600 UV laser.
- NFC is the strongest case for local finishing at one card per order. US blanks cost $0.25-0.48 and a phone app is free. China cannot serve single cards. White-label costs about $21+ per card.

## Open questions

1. Measured marking time per card for metal (fiber) and acrylic (UV laser), and UV-print time per card on the eufyMake E1. No vendor or reviewer figure was found because web search was unavailable. Labour cost per card is therefore not costed.
2. Actual MMBC broker discount per product and quantity (the 41% is a ceiling), MMBC FedEx Ground charge, and whether an online card store qualifies for the programme.
3. Tap Tag partner prices in USD and the per-card partner price for plastic cards at 10-99 (the "classic cards" flat 30% rule needs confirming).
4. 4over trade prices for 20 pt clear/frosted plastic cards at 100/250, and whether 4over blind-ships. YouSendWePrint price per sq ft for 3 mm clear acrylic.
5. Any US blind-ship wholesaler of acrylic business cards with published prices (none found).
6. Cost of laser safety kit (OD-rated glasses, enclosure, fume extractor) for an open galvo laser; electricity per hour.
7. Safety of laser-marking PVC NFC cards (PVC is widely said to release chlorine when lasered); not verified here. If true, NFC PVC cards should be UV-printed, not lasered.
8. Canada: shipping a US white-label order to a Canadian customer (Tap Tag charges $38 international flat; MMBC cross-border rate unknown). Also the Canadian landed cost of imported blanks (the 25% steel-derivative surtax may apply to 7326 stainless blanks; see `03-supply.md`).
9. Alibaba (as opposed to Made-in-China) blank prices at 500-1,000: the Alibaba page showed a CAPTCHA wall and was not opened.
10. Whether the 0.18 mm US aluminium blanks are acceptable to buyers expecting 0.5 mm "metal card" weight.
