# 08 - Gap: metal card factory cost and US/Canada duty classification

Research date: 11 December 2026. Angle: check the factory cost and the duty classification for metal business cards (plain stainless and metal NFC), the likely lead product. Market: US and Canada. Currency: USD unless stated.

## Question

1. What does a custom stainless-steel business card really cost from a Chinese factory at 100, 250 and 500 cards per design? The same question for metal NFC cards. Until now, the plain-metal cost (US$0.38 at 100, US$0.20 at 500) rested on one unchecked listing (03-supply.md).
2. Which US tariff heading applies to a metal business card: 7326.90.86 (Section 232 steel derivative, 77.9% total) or 8310.00.00 (37.5% total)? Is there a CBP ruling?
3. Is 7326.90.86 in the Section 232 steel-derivative list, and is it in the 50% or the 25% tier?
4. Is 7326.90.90 still on Canada's 25% steel-derivative surtax schedule (SOR/2025-267)?
5. What is the landed cost per card at 100 cards once these are corrected?

## Method

**Search budget.** WebSearch was unavailable: the shared session budget was used up before my first query. No general web searches were run. I worked only from known URLs, site catalogue pages and government databases.

**Pages opened (fetched)**
- Made-in-China catalogue pages, through Apify web-fetch (WebFetch is blocked there). I parsed 30 listings from each page:
  - https://www.made-in-china.com/products-search/hot-china-products/Stainless_Steel_Business_Card.html
  - https://www.made-in-china.com/products-search/hot-china-products/Metal_NFC_Business_Card.html
- 20 product pages opened with WebFetch (11 plain, 9 NFC). URLs are in the tables below.
- CBP CROSS, in my own Chrome tab, closed afterwards. 12 queries:
  - `metal business card` (98 hits)
  - `"metal card"` (2)
  - `stainless steel card` (60)
  - `"business cards" metal` (66)
  - `"business card" 8310` (0)
  - `"business cards" 7326` (1)
  - `"business cards" 4911` (2)
  - `aluminum card 7616` (4)
  - `NFC card metal` (3)
  - `NFC card` (18)
  - `"RFID card"` (5)
  - `stainless steel name plate 8310` (1)
- Rulings opened: NY N361767 and NY N361009.
- USITC HTS:
  - REST API for 7326.90.86, 8310.00.00 and 8523.52.00.
  - Release list, which shows Revision 24 (2026) as current from 7 Dec 2026.
  - The full Chapter 99 PDF of Revision 24, converted to text and searched for note 16 (Section 232), note 20(f) (Section 301 List 3) and note 52 (Section 301 forced-labour action).
- Canada:
  - Justice Laws consolidated text of SOR/2025-267 (Steel Derivative Goods Surtax Order) and SOR/2024-187 (China Surtax Order (2024)).
  - CBSA Customs Tariff 2026, chapters 73, 83 and 85.
- US retail checks: My Metal Business Card starter pack and the Metal Kards home page.

**Pages that failed**
- Alibaba showroom page: HTTP 410.
- Alibaba search through Apify: returned an empty AI-search shell with no listings.
- CROSS JSON API by direct HTTP: 403, "Security parameters are missing". It worked in Chrome.
- Apify fetch of CROSS: timed out.

No Alibaba listing was read in this pass, so all factory prices below come from Made-in-China. CBP CSMS messages were not opened, because I could not search for them. The HTS Chapter 99 legal text was used instead (see section 5).

**Injected text.** One supplier page (the Sails RFID stainless NFC listing) contained embedded text addressed to the extraction tool. It was ignored, and only product data was kept.

**Caveats.** Listing prices are self-reported, ex-works or FOB, and change over time. Many pages contradict themselves (MOQ, material, thickness). These conflicts are noted in the tables, not resolved. No supplier was contacted.

## Findings

### 1. Factory price: custom plain stainless business cards (Made-in-China, fetched 11 Dec 2026)

Price columns are US$ per card at a per-design quantity. "n/a" means no tier covers that quantity. "n/s" means not stated.

| # | Supplier (type, place) | Spec claimed | @100 | @250 | @500 | MOQ per design | Sample | Production time | Weight | Declared HS | Setup / film / colour-fill fee | URL |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Shenzhen Congyue Technology (listed as trading co.; 7 staff) | SS 0.3-0.6 mm; silver, gold, black, rose gold; brushed, mirror, frost; etch, laser, UV, silk | 0.38 | 0.38 | 0.20 | 100 | "US$0/Piece" (unclear) | within 15 working days | n/s | 8523520000 | n/s | https://congyue.en.made-in-china.com/product/TFAGDfSvbqkI/China-Wholesale-Custom-Engraved-Printing-Credit-Card-Size-Sliver-Stainless-Steel-Metal-Business-Card.html |
| 2 | Dongguan Unique Pins & Gifts (Dongguan) | SS mirror polished; gold, silver, black | 0.85 | 0.85 | 0.75 (1,000+: 0.45) | 100 (also claims "no minimum") | free sample claimed; 5-10 days | 12-15 days | n/s | 390110000 (a polymer code, wrong) | "30% lower in die charge", no figure | https://uniquepinsandgifts.en.made-in-china.com/product/UFaGSOqVZnfN/China-Free-Custm-Design-Visiting-Polished-Finish-Mirror-Business-Metal-Card-Fashion-Stainless-Steel-Metal-VIP-Membership-Card.html |
| 3 | Quanzhou Hecere Electronic (Fujian) | 304 SS, 0.15-1.3 mm; brushed, mirror; black, gold, rose-gold plating; etch, engrave, cut-out, silk; "Chip: Nothing" | 0.80 | 0.80 | 0.80 (5,000+: 0.50) | 300 stated, but tier starts at 100 | US$1 | 8-10 working days after deposit | 7.5 kg gross per 500 pcs at 0.3 mm (15 g/card, computed) | 8523521000 | n/s | https://hecere.en.made-in-china.com/product/bSeJqDaTgzRX/China-Stainless-Steel-Electroplate-Matt-Blank-Metal-Business-Card.html |
| 4 | Shenzhen Ai-Mich Science and Technology (mfr and trading) | "Stainless", laser-cut, black or silver; material field "Paper/Paperboard/Metal" | n/a | 1.20 | 0.90 (1,000+: 0.82) | 200 or 500 (conflict) | US$0.05, refundable | "31 days" for 1-100 pcs vs "2-5 working days" (conflict) | n/s | n/s | n/s | https://ai-mich.en.made-in-china.com/product/vAIRKUobXHWL/China-AI-MICH-Wholesale-Custom-Engraved-Stainless-Steel-Laser-Cut-Black-Silver-Metal-Business-Name-Card.html |
| 5 | Zhongshan Peakeen Gifts (mfr and trading) | Natural SS, black, rose gold, copper; chemical etching; price "includes all cut-through and 10% surface etching"; thickness stated as 3-4 mm and material "Iron" (both doubtful) | n/a | 2.18 | 2.18 (1,000+: 1.98) | 200 | n/s | about 1 month | n/s | n/s | n/s | https://peakeengifts.en.made-in-china.com/product/CTGrHqScCOWx/China-Custom-Company-Professional-Manager-Metal-Stainless-Steel-Business-Card-Custom-Metal-Business-Cards.html |
| 6 | Chengdu MIND IOT (mfr, Sichuan) | SS 0.3-0.5 mm or Al 0.3 mm; black, gold, rose-gold plating; silk, etch plus silk, engrave plus ink fill, UV | n/a | n/a | 1.50 (10,000+: 1.00) | "100/200" vs 500 (conflict) | stock samples free | 7-15 days | carton 6.5 kg per 1,000 | 85235210 | "no mold charge" for shapes | https://cdmind.en.made-in-china.com/product/BdwtkLHOlDUz/China-Factory-Customized-Logo-Printing-Metal-Business-Card-Stainless-Steel-Card.html |
| 7 | Zhongshan Niya Metal (mfr) | Materials listed as brass, zinc or iron (stainless only in the title); laser, enamel | n/a | n/a | 0.50 (300-499: 0.55) | 300 | US$9.99, refundable | 12-15 days after sample approval | n/s | n/s | n/s | https://zsniya-gift.en.made-in-china.com/product/YJjRnKSEqWUu/China-High-Quality-Embossed-Laser-Custom-Logo-Metal-Name-Card-Stainless-Steel-Sublimable-Aluminium-Metal-Business-Cards.html |
| 8 | Chifeng Bashiker Import & Export (Inner Mongolia; sheet-metal and investment firm) | Q345 structural steel, powder coat; most of the page is about bridges and structures | 2.00 | 2.00 | 2.00 | 100 | US$10 | 15 workdays to 1 month | n/s | n/s | n/s | https://bashiker.en.made-in-china.com/product/rZgThdQEqoam/China-Custom-Stainless-Steel-Business-Cards-with-Logo-Design.html |
| x | Shenzhen Yanming Plate Process (mfr) | SS, Al or Cu, etched | range 0.10-6.00, no tiers | | | 500 | garbled | 15-20 days if not in stock | n/s | n/s | "low tooling cost", no figure | https://szymbp.en.made-in-china.com/product/EdxtvLzGYocS/China-Stainless-Steel-Aluminum-Copper-Luxury-Etched-Metal-Business-Card.html |
| x | Shijiazhuang Chuanlin (Hebei) hollow-out card | Attribute says aluminium | range 1.15-1.25, no tiers | | | 100 | US$1 | 21-30 days | n/s | n/s | n/s | https://sjzchuanlin.en.made-in-china.com/product/cPurgdeKhmVU/China-Custom-Hollow-out-Stainless-Steel-Business-Card-Laser-Cut-Metal-Membership-Card.html |
| x | Zhongshan Hongdebo Crafts | Attribute says aluminium (anodized) | range 0.15-0.50, no tiers | | | 100 | US$3 | 10 days (7-day rush) | n/s | n/s | n/s | https://hongdebo.en.made-in-china.com/product/uQYUnVFbqDpL/China-Personalized-Anodized-Visit-Name-Matte-Black-Laser-Engraving-Logo-Aluminum-Stainless-Steel-Blank-Custom-Metal-Business-Card.html |

Rows marked "x" give only a price range and are left out of the medians. Hongdebo and Chuanlin also appear to be aluminium.

**Medians (computed from the tiers above)**

| Quantity per design | Prices used | Median, all | Median without #8 (Bashiker, a non-specialist on carbon steel) |
|---|---|---|---|
| 100 | 0.38, 0.80, 0.85, 2.00 | **$0.83** (n=4) | **$0.80** (n=3) |
| 250 | 0.38, 0.80, 0.85, 1.20, 2.00, 2.18 | $1.03 (n=6) | **$0.85** (n=5) |
| 500 | 0.20, 0.50, 0.75, 0.80, 0.90, 1.50, 2.00, 2.18 | $0.85 (n=8) | **$0.80** (n=7) |

Reading:
- Congyue's US$0.38 and US$0.20, the basis of the earlier cost model, is the lowest quote in the set (the minimum), not a typical one.
- The typical quote is about **US$0.80 per card** at both 100 and 500. The median does not fall with volume, because the suppliers that quote at 500 are a different, pricier mix.
- Only 4 of 8 listings with tiers quote at 100 per design. The others start at 200-500.

### 2. Factory price: metal NFC cards (Made-in-China, fetched 11 Dec 2026)

| # | Supplier | Spec claimed | @100 | @250 | @500 | MOQ | Sample | Production | Weight | Declared HS | URL |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Sails RFID Smart Card (listed as trading co., Shenzhen) | SS, Al, brass or Cu, 0.3-1.2 mm; chip "N213/215/216"; construction n/s | 0.51 | 0.51 | 0.51 (5,000+: 0.45) | 100 | US$1 | 9 days for 1-1,000 | 0.010 kg | 8308100000 vs 852352 (conflict) | https://sailscard.en.made-in-china.com/product/BYdpIKMSLWVa/China-Stainless-Steel-NFC-RFID-Business-Card-with-N-213-215-216-Chip.html |
| 2 | Zhongshan Qianyue Hardware (mfr and trading), model "Metal Card NFC-8" | SS; "Built-in NFC chip"; spec 8 x 5.5 x 0.1 cm (about 1 mm, inferred); gold or silver | 0.60 | 0.60 | 0.45 (1,000+: 0.40) | 50 | US$3; 5-7 working days | within 15 workdays | 0.006 kg | 8310000000 | https://zsqy-mic.en.made-in-china.com/product/APvYmuFCOfkx/China-Customized-Brand-Factory-Metal-Card-Stainless-Steel-Material-Business-Card.html |
| 3 | Shenzhen Jianhe Smartcard (mfr and trading) | Brushed SS, Al or brass, 0.76-0.86 mm; chip not named | 1.00 | 0.84 | 0.76 (1,000+: 0.60) | 50 or 100 | US$5 | 7-15 working days | n/s | 8523529000 | https://jhsmartcard.en.made-in-china.com/product/qtlrHzLPIYhA/China-Stainless-Steel-Brushed-Business-Metal-RFID-NFC-Credit-Card-Size-Smart-Card.html |
| 4 | Quanzhou Hecere Electronic, "programmable" metal ID/IC card | Material field PVC/PET vs description SS or Al (conflict) | 3.50 | 3.50 | 3.50 (10,000+: 1.20) | from 100 | US$1 | n/s | n/s | 8523521000 | https://hecere.en.made-in-china.com/product/lEYUQGvzBrha/China-Custom-Wholesale-Programmable-RFID-Black-Business-Card-NFC-ID-IC-Metal-Cards.html |
| 5 | Chongqing Colorful Technology (mfr and trading) | Hybrid PVC plus metal, 0.76 mm; chip "213/215/216" | 3.90 | 3.90 | 3.50 (50-99: 4.50) | 50 | US$10 | "3-5 days" after approval vs "20 days" | about 6.5 g (6.5 kg per 1,000) | 3926909090 | https://cqcolorfulcard.en.made-in-china.com/product/hZsTjrYlZuab/China-Matte-Blank-Black-Hybrid-PVC-Metal-NFC-Business-Card-Stainless-Steel-Smart-Digital-Contactless-13-56MHz-RFID-Tap-Cards-with-Spot-UV-Logo.html |
| 6 | Chengdu MIND IOT, "Full Metal NFC" | SS 0.3-0.5 mm; chip n/s | n/a | n/a | 1.50 (10,000+: 1.00) | conflict (100/200 vs 500) | stock samples free | 7 days up to 10,000, with or without encoding | carton 6.5 kg per 1,000 | 85235210 | https://cdmind.en.made-in-china.com/product/xdzaLItbvvRG/China-Metal-NFC-Customized-Business-Cards-Full-Metal-NFC-Cards-NFC-Card-Metal-Business.html |
| 7 | Quanzhou Jianghe Technology (factory) | SS, NTAG213, 0.86 mm | n/a | n/a | 3.00 (5,000+: 2.50) | 500 | US$0.2 or free (conflict) | 8-20 days | 25 g | 8523521000 | https://qzjianghe.en.made-in-china.com/product/CtfRGvFjMShw/China-13-56MHz-NFC-Metal-Business-Card-ISO14443A-NFC213-Stainless-Steel-Card.html |
| x | Shijiazhuang Chuanlin, plated NFC card | Attribute says aluminium | range 1.15-1.25 | | | 100 | US$1 | 21-30 days | n/s | n/s | https://sjzchuanlin.en.made-in-china.com/product/ZfdUnuJlvgRD/China-Factory-Supply-Stainless-Steel-Plated-NFC-Blank-Metal-Business-Card.html |
| x | Sails RFID, "Smart Social Media NFC metal card with QR" | SS, 0.3 or 0.8 mm | range 1.50-2.75 | | | 100 | US$3 | 7-10 days | n/s | 74092900 | https://sailscard.en.made-in-china.com/product/nOxajAYoHFtv/China-Smart-Social-Media-NFC-Digital-Metal-Business-Card-with-Qr-Code.html |

**Medians (computed)**

| Quantity | Prices used | Median |
|---|---|---|
| 100 | 0.51, 0.60, 1.00, 3.50, 3.90 | **$1.00** (n=5) |
| 250 | 0.51, 0.60, 0.84, 3.50, 3.90 | $0.84 (n=5) |
| 500 | 0.45, 0.51, 0.76, 1.50, 3.00, 3.50, 3.50 | **$1.50** (n=7) |

Reading:
- The quotes fall into two clusters: under $1.00 (Sails, Qianyue, Jianhe) and $1.50-3.90 (Chengdu MIND, Jianghe, Hecere, Colorful hybrid). The median moves between them depending on which suppliers quote at each quantity.
- No listing states the price of encoding (writing the URL to the chip). Chengdu MIND's lead-time table separates "with encoding" from "without encoding" but gives no fee.
- Whether the sub-$1 full-metal cards read reliably on phones cannot be judged from the listings. It needs physical samples (see open questions).

### 3. Setup fees, samples, production time, weight (from the listings above)

- **Setup, film, plate and colour-fill fees.** No listing gave a figure. The only mentions are Chengdu MIND ("no mold charge" for shapes), Unique Pins ("30% lower in die charge") and Yanming ("low tooling cost"). On retail sites these costs are bundled: My Metal Business Card includes artwork setup.
- **Sample prices** range from US$0 to US$10 per piece. Several are refundable against an order.
- **Production times** run from 3 days (Colorful, after approval) to about 1 month (Peakeen, Bashiker). The typical figure is 7-15 working days. Add express transit of about 4-5 days (Hecere says DHL/UPS/FedEx 4-5 days). This compares with My Metal Business Card at "approximately 2-3 weeks from proof approval".
- **Unit weight** is rarely stated. Theoretical stainless card weight, using 85.6 x 54 mm and density 7.93 g/cm3 (computed): **0.3 mm = 11.0 g; 0.5 mm = 18.3 g; 0.86 mm = 31.5 g**. Hecere's carton implies 15 g gross per 0.3 mm card. Qianyue's stated 6 g looks too light for steel.
- **Declared HS codes are unreliable.**
  - 12 listings state a code. 7 of them give 8523.52 (smart cards), including 3 of the 4 plain chipless cards (Congyue, Hecere, Chengdu MIND).
  - Only Qianyue gives 8310.
  - Others give 3926 (plastics), 3901 (polymers), 7409 (copper plate) and 8308.
  - The importer of record carries the classification risk, not the supplier.

### 4. Spec match to the US retail comparables

| Retail product | Spec | Price | Per card | Closest factory listings | Source |
|---|---|---|---|---|---|
| My Metal Business Card starter pack | 75 cards; 0.5 mm 304 SS; front and back; chemical cutting and etching, cut-through included; one screen-printed colour front and back; artwork setup, domestic shipping and sleeves included; about 2-3 weeks | $199.50; 250 cards at $1.90 each | $2.66 | Hecere #3 (304 SS, etch, cut-out, silk, $0.80 at 100); Peakeen #5 (etch with cut-through, $2.18 at 200+); Congyue #1 ($0.38) | https://mymetalbusinesscard.com/product/starter-pack (fetched 11 Dec 2026) |
| Metal Kards Personal | 75 cards; 0.3 mm matte silver; etching, 1-colour silkscreen, cut-outs included | $179 | $2.39 (computed) | Congyue #1, Hecere #3 | https://metalkards.com/ (fetched 11 Dec 2026) |
| Metal Kards Professional | 100 cards; 0.5 mm matte black SS; same inclusions | $379 | $3.79 (computed) | Unique Pins #2 (black, $0.85); Chengdu MIND #6 (black plating, $1.50 at 500) | https://metalkards.com/ |
| 4over4 stainless | 100 cards (50 at $262.52) | $350.39 | $3.50 | - | https://www.4over4.com/product/metal-business-cards (from 02-retail.md; not re-opened today) |

Gap: no factory listing says whether its price covers both sides plus colour fill, which the retail packs include.

### 5. US classification precedent (CBP CROSS)

**NY N361767, 22 June 2026, aluminium business cards** (https://rulings.cbp.gov/ruling/N361767; fetched)
- Goods: aluminium business cards and table signs, 3.375 x 2.125 in, imported from Canada. They were printed either by laser ablation on anodized aluminium or by sublimation on polymer-coated aluminium, and were imported with the information already printed.
- Classification: **8310.00.0000**, the heading for sign plates, name plates and similar plates of base metal. General duty rate Free.
- Limits: the ruling applies only to the goods described, and it does not address Chapter 99 duties. Even so, it is the only CBP ruling found on metal business cards. It treats a printed metal business card as a name plate of heading 8310, not as printed matter (4911) or "other articles" of aluminium (7616).
- By analogy, a stainless card would go to 8310 rather than 7326, because heading 8310 covers any base metal. This is an inference. No stainless-steel ruling exists.

**No ruling was found** for stainless-steel business cards, for metal NFC cards, or for any business card under 7326.

**NY N361009, 5 May 2026** (https://rulings.cbp.gov/ruling/N361009; fetched)
- Goods: RFID card inlay sheets (chips and antenna laminated in PVC), described as unfinished smart cards.
- Classification: **8523.52.0010**, "smart cards", unrecorded. Free.
- This is the nearest precedent for the chip part of an NFC card.

**HQ 953087, 6 April 1993** (old; seen only in a CROSS result row, so snippet)
- Business cards and trading cards of paper printed by lithography were classified in 4911.99.6000. This applies to paper only.

### 6. US duty stack, from HTS Revision 24 (2026), effective 7 Dec 2026

Sources: Chapter 99 PDF at https://hts.usitc.gov/reststop/file?release=currentRelease&filename=Chapter%2099 (fetched; release date from https://hts.usitc.gov/reststop/releaseList) and the HTS REST search at https://hts.usitc.gov/reststop/search?keyword=7326.90.86 (also keyword 8310.00.00 and 8523.52.00).

**Section 232 (note 16)**
- Note 16(c)(iv), "Derivative steel articles", lists **7326.90.8688** (also .8605, .8610, .8630, .8635 and .8645).
- Heading 9903.82.02 applies to subdivisions (c)(i)-(v) at "the applicable subheading + 50%". The 10% heading 9903.82.06 applies only where at least 85% of the steel was melted and poured in the US.
- 7326.90.8660, .8675, .8676 and .8677 are on the separate list (c)(vii). Heading 9903.82.09 applies to that list at +25%.
- A business card under 7326.90.86 falls in the residual ".88 Other" line, so it takes **the 50% tier**.
- 8310.00.00 and 8523.52.00 appear on **no** note 16 list. Section 232 does not apply to them.

**Section 301 List 3 (note 20(f), heading 9903.88.03, 25%)**
- The list includes 7326.90.86, **8310.00.00** and **8523.52.00**.

**Section 301 forced-labour action (heading 9903.05.31)**
- China: "+12.5%".
- Note 52(f)(1) exempts articles subject to 9903.82.02. So this duty does not stack on a 7326 card that pays Section 232.

**MFN rates (USITC REST):** 7326.90.86 2.9%; 8310.00.00 Free; 8523.52.00 Free.

| Heading | MFN | Sec. 301 List 3 | Sec. 301 forced labour | Sec. 232 | **Total** |
|---|---|---|---|---|---|
| 8310.00.00 (plain or NFC metal card, following N361767) | 0 | 25 | 12.5 | none | **37.5%** |
| 7326.90.86.88 | 2.9 | 25 | exempt | 50 | **77.9%** |
| 8523.52.00 (NFC card as a "smart card") | 0 | 25 | 12.5 | none | **37.5%** |

IEEPA status: not re-checked here. 03-supply.md (secondary source) says IEEPA duties stopped being collected on 24 Feb 2026. The Chapter 99 text still prints heading 9903.01.24, so a broker should confirm before filing.

### 7. Canada

**Steel derivative surtax, SOR/2025-267** (https://laws-lois.justice.gc.ca/eng/regulations/SOR-2025-267/FullText.html; fetched)
- The consolidated text is "current to 2026-11-29 and last amended on 2026-09-08". It imposes a 25% surtax on value for duty.
- The schedule **still lists 7326.90.90**, along with 7326.11.00, 7326.20.00 and 7326.90.10.
- **8310.00.00 and 8523.52.00 are not listed.**
- Exceptions include casual goods and goods already subject to the China Surtax Order (2024).

**China Surtax Order (2024), SOR/2024-187** (https://laws-lois.justice.gc.ca/eng/regulations/SOR-2024-187/FullText.html; fetched)
- Schedule 2 covers only primary steel and aluminium (72xx, 7301-7306, 76xx). It does not cover 7326 or 8310, so it does not displace the derivative surtax for a Chinese 7326.90.90 card.

**MFN rates, CBSA Customs Tariff 2026** (https://www.cbsa-asfc.gc.ca/trade-commerce/tariff-tarif/2026/html/00/ch83-eng.html , ch73-eng.html , ch85-eng.html; fetched)
- 8310.00.00: 7%.
- 7326.90.90: 6.5%.
- 8523.52.00: Free.

China is not GPT-eligible (03-supply.md).

| Heading in Canada | MFN | Surtax | **Total** |
|---|---|---|---|
| 8310.00.00 | 7 | 0 | **7%** |
| 7326.90.90 | 6.5 | 25 | **31.5%** |
| 8523.52.00 | 0 | 0 | **0%** |

Not covered above:
- GST/HST of 5-15% on top, recoverable by registrants.
- Courier brokerage fees: not sourced.
- No CBSA ruling on metal business cards was searched for.

### 8. Recomputed landed cost per card at 100 cards (computed)

**Formulas**
- US: landed per card = (unit x 100 + shipping + unit x 100 x duty% + 20.27) / 100.
- Canada: landed per card = (unit x 100 + shipping + unit x 100 x (duty% + surtax%)) / 100. No brokerage fee and no GST/HST included.

**Inputs carried over from 03-supply.md (sourced there)**
- Weight: 2.0 kg per 100 cards, based on 0.5 mm cards plus packing.
- Shipping LOW: $17.00 (forwarder at $8.50/kg).
- Shipping HIGH: $72.57 (DHL published 2 kg rate of $61.24 x 1.185 fuel surcharge).
- US per-shipment fees: $20.27 (MPF $2.77 + DHL processing $17.50).
- US duty applies to the goods value only.

| Card, unit cost | Heading and rate | US $/card (low / high shipping) | Canada heading and rate | Canada $/card (low / high), USD |
|---|---|---|---|---|
| Plain metal, **$0.80** (median) | 8310, 37.5% | **1.47 / 2.03** | 8310, 7% | **1.03 / 1.58** |
| Plain metal, $0.80 | 7326.90.86, 77.9% | 1.80 / 2.35 | 7326.90.90, 31.5% | 1.22 / 1.78 |
| Plain metal, $0.38 (Congyue minimum) | 8310, 37.5% | 0.90 / 1.45 | 8310, 7% | 0.58 / 1.13 |
| Plain metal, $0.38 | 7326, 77.9% | 1.05 / 1.60 (matches 03-supply.md) | 7326.90.90, 31.5% | 0.67 / 1.23 |
| Plain metal, $0.85 (sensitivity) | 8310 / 7326 | 1.54 / 2.10; 1.88 / 2.44 | 7% / 31.5% | 1.08 / 1.64; 1.29 / 1.84 |
| Metal NFC, **$1.00** (median) | 8523.52 or 8310, 37.5% | **1.75 / 2.30** | 8523.52, 0% (8310: 7%) | **1.17 / 1.73** (1.24 / 1.80) |
| Metal NFC, $1.00 (if forced into 7326) | 77.9% | 2.15 / 2.71 | 31.5% | 1.49 / 2.04 |

Worked example (plain metal, 8310, high shipping, US): goods 0.80 x 100 = $80.00; duty 80.00 x 37.5% = $30.00; shipping $72.57; fees $20.27. Total $202.84, divided by 100 = **$2.03 per card**.

**Gross margin against the retail per-card price** (computed as (price - landed) / price; before payment fees, ads, packaging and returns)

| Retail price | Plain, 8310 (low / high shipping) | Plain, 7326 (low / high) | NFC, 37.5% (low / high) |
|---|---|---|---|
| $2.39 (Metal Kards, 75 x 0.3 mm silver) | 38.5% / 15.1% | 24.7% / 1.7% | 26.8% / 3.8% |
| $2.66 (My Metal Business Card, 75 x 0.5 mm) | 44.7% / 23.7% | 32.3% / 11.7% | 34.2% / 13.5% |
| $3.50 (4over4, 100) | 58.0% / 42.0% | 48.6% / 32.9% | 50.0% / 34.3% |
| $3.79 (Metal Kards, 100 x 0.5 mm black) | 61.2% / 46.4% | 52.5% / 38.0% | 53.8% / 39.3% |

What this shows:
- The realistic factory cost is about twice the earlier assumption at 100 cards and about four times at 500.
- Classification is the second lever. The 8310 precedent supports 37.5% rather than 77.9%, which is worth about $0.33 per card at 100 (computed: 0.80 x (0.779 - 0.375)).
- Freight plus fixed fees still add $0.37-0.93 per card at 100. Matching the lowest retail price ($2.39) leaves little or no margin at DHL list rates.

## Open questions

1. **Setup, film and colour-fill fees, and two-sided work.** No listing states them. A request for quotes (RFQ) is needed for: 0.5 mm 304 SS, double-sided etch with one colour fill, 100 per design, many designs per month.
2. **Real per-design MOQ for a stream of 100-card orders** with different designs. Several listings have conflicting MOQs (50, 100, 200, 300, 500).
3. **Whether sub-$1 full-metal NFC cards** (Sails $0.51, Qianyue $0.60) actually read on iPhone and Android. Samples cost $1-10 each.
4. **A binding CBP ruling for stainless business cards**, 8310 versus 7326, requested through eRulings. N361767 covers aluminium only. Also needed: CBP's view on an NFC metal card (8523.52 versus 8310).
5. **Canada:** CBSA classification of metal business cards (8310 versus 7326.90.90) and courier brokerage fees.
6. **IEEPA:** whether China IEEPA headings (9903.01.24) are truly not collected. This rests on a secondary source.
7. **CSMS:** no Section 232 CSMS message was opened to cross-check the HTS note 16 list.
8. **Alibaba:** no listing was accessible (410 error or empty AI-search shell), so Alibaba prices were not compared.
