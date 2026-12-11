# 03 - Supply cost, landed cost and import duties

Research date: 11 December 2026. All prices are as displayed on the date of access unless stated otherwise.

## Question

What does each card type (LED light-up acrylic, plain acrylic, NFC, metal) really cost to source from China and land in the US and Canada, per card, at 100 and 500 cards per order? Is the US$0.2181 headline price on the Henan "Shengda" Alibaba listing a real LED-card price? What tariffs, de minimis rules, fees and shipping restrictions apply as of December 2026? Are there US-based trade/wholesale alternatives?

## Method

Access labels used below: **fetched** = page opened and read; **snippet** = only a search-result summary was seen; **computed** = my own arithmetic, formula shown.

Searches run (WebSearch, about 30 queries): Henan Grandprint / Shengda LED card; LED acrylic business card prices on Alibaba and Made-in-China; IEEPA / Section 122 / Section 301 status Dec 2026; de minimis status 2026; Section 301 forced-labor tariff 9903.05.31; Section 301 list status for HTS 3926.90.99, 7326.90.86, 8523.52; Section 232 metals (Proclamation 11021) and 7326; CBP classification rulings for business cards; DHL/FedEx/UPS China-US rates; lithium button-cell shipping rules; CBP user fees FY2027; DHL/UPS brokerage fees; Canada surtaxes on Chinese goods; CBSA low-value courier thresholds; Reese's Law and CPSC eFiling; US wholesale metal / acrylic / NFC card suppliers. The session's web-search budget ran out before Canadian courier brokerage fees and a few other items could be searched (see Open questions).

Pages opened (fetched), main ones:
- Alibaba listing of the trigger product, via Chrome (Canada delivery, CA$ display) and via a server-side fetch (USD display): https://www.alibaba.com/product-detail/Fast-Production-Free-Design-Luxury-LED_1601588270476.html
- The supplier's own store search for "LED": https://sd2000.en.alibaba.com/search/product?SearchText=LED
- Alibaba search results page (Chrome, CA$ display) for "Henan Grandprint LED acrylic business card" (about 60 listings captured)
- Alibaba LED card listings: Shenzhen Red Shark (1600998914481), Shenzhen Helan Lighting (1601877254385)
- Made-in-China.com search pages "LED Business Card", "Metal Business Card", "Acrylic Business Card" (via Apify web-fetch) and product pages for GLORIOUS PROMO, SZ Better, Shenzhen Congyue, Chongqing Colorful, Shenzhen Topuwang
- Federal Register API records for 91 FR 47318 (Section 301 forced-labor action), 91 FR 78284 (proposed Section 301 excess-capacity action on China), 91 FR 37789 (de minimis suspension), 91 FR 64532 (Low-Value Shipments NPRM); full text of 2026-15181
- tariffs.wove.com duty pages for 3926.90.99.89, 4911.99.80.00, 7326.90.86.88, 8310.00.00.00, 8523.52.00.90, 9405.42.84.40, 9405.61.60.00 (third-party tool reading the CBP HTS reference file of 9 Nov 2026)
- USITC HTS REST search for 3926.90.99, 4911.99, 9405.61
- govinfo text of Proclamation 11021 (Section 232 metals, April 2026)
- beatocapital.com China tariff guide; acb-us.com December 2026 newsletter; greatlakescustomslaw.com forced-labor tariff page
- sino-shipping.com DHL vs FedEx vs UPS rate comparison
- FedEx "Battery Overview" January 2026 PDF (pages 1-3)
- Livingston article on FY2027 CBP user fees
- CBSA Memorandum D8-2-16; CBSA Customs Tariff 2026 chapters 39, 73, 85, 94; CBSA CN 25-33; Canada Gazette SOR/2025-267 (steel derivative surtax); clearit.com Canada surtax overview; tariffcalc.ca China-Canada guide; CRA GST/HST rate page
- mymetalbusinesscard.com wholesale page and blog; 4over plastic cards; yousendweprint.com clear acrylic
- Alpha Vantage FX: USD/CNY 6.671 and USD/CAD 1.438 on 2026-12-11 18:44-18:53 UTC

Pages that failed: made-in-china.com search pages via WebFetch (HTTP 403; worked via Apify); Alibaba product pages via Chrome after a few page views (slider CAPTCHA, not attempted - stopped using Chrome on Alibaba); federalregister.gov HTML pages (bot wall; used the API instead); ups.com import-fee and Canada brokerage pages (Access Denied); dhl.com US customs-services page (timeout); FedEx and DHL rate-guide PDFs (binary, not parsed); Green Worldwide Section 232 guide PDF (image-only); laws-lois.justice.gc.ca (connection reset; used Canada Gazette instead). 1688.com and DHgate were not attempted.

## Findings

### 1. The trigger listing: the "US$0.2181 LED card" is a printed plastic card price

| Item | Finding | Source | Access |
|---|---|---|---|
| Supplier | The listing belongs to **Henan Shengda Art Printing Import & Export Co., Ltd.** (Zhengzhou, store sd2000.en.alibaba.com, brand "SHENGDA", 2 years on Alibaba, "#14 top-selling supplier in Plastic Printing", online revenue band $200K-$500K, store rating 4.8/5 from 293). No company called "Henan Grandprint" was found. | https://www.alibaba.com/product-detail/Fast-Production-Free-Design-Luxury-LED_1601588270476.html | fetched 2026-12-11 |
| Same listing confirmed | Title "Fast Production Free Design Luxury LED Acrylic Engrave Unique Light up Custom Printing Laser Business Card", 5.0 (4 reviews), 772 sold | same | fetched |
| Prices in USD (server-side fetch) | $0.50 (2-49 pcs), $0.35 (50-99), **$0.15 (100-9,999)**, $0.05 (>=10,000); promotion "10% off $1,000, 15% off $5,000" | same | fetched |
| Prices in CAD (Chrome, delivery to Canada) | CA$0.727 / CA$0.5089 / **CA$0.2181** / CA$0.0727; promotion "10% off CA$1,500, 15% off CA$7,200" | same | fetched |
| Meaning | The figures quoted in the brief (0.727 / 0.5089 / 0.2181, promo 1,500 / 7,200) are the **CAD** display, not USD. US$0.15 x 1.454 = CA$0.2181 (Alibaba's implied rate 1.454 vs market USD/CAD 1.438 on 2026-12-11). | computed: 0.2181 / 0.15 = 1.454; 0.727 / 0.50 = 1.454 | computed |
| Customization | Logo/pattern customization: min. order 200 pcs, "+ from $0.20/piece" (CA$0.2908) | same | fetched |
| Variants | Only one SKU ("Color: Custom"). No LED vs non-LED variant is offered. | same | fetched |
| Product attributes | Printing type "Offset Printing", handling "Digital Printing", material "Plastic", 2400 dpi LEP printing, CNC rounded corners; category path Packaging & Printing > Plastic Printing. No battery, LED, voltage or switch attribute. | same | fetched |
| Lead time | 1-199 pcs: 3 days; 200-500 pcs: 5 days; >500 negotiated. Custom design in 3 days, custom sample in 7 days. | same | fetched |
| Shipping shown (Canada) | Ocean freight via "FLY Logistics" from CAD 2.19/kg, minimum 21 kg, 25-30 days | same (Chrome, CA view) | fetched |
| Same price ladder on non-LED items | The same supplier lists a gold-foil clear PVC business card and a "PVC business card CMYK" card at the identical range CA$0.0727-0.727, MOQ 2 pcs | Alibaba search results page (Chrome), 2026-12-11 | fetched |
| Supplier's main products | Books and catalogs, notebooks, sticky notes, boxes and paper bags, flyers and posters | https://sd2000.en.alibaba.com/search/product?SearchText=LED | fetched |
| Same pattern elsewhere | On Made-in-China.com, Ningbo Xianying Packing Material lists several "LED Acrylic ... Light up Business Cards" at US$0.03-0.10, MOQ 1 piece - again paper/PVC-printer pricing attached to LED photos | https://www.made-in-china.com/products-search/hot-china-products/Acrylic_Business_Card.html | fetched (via Apify) |

Conclusion: the headline price is a **printed plastic (PVC-type) card** price ladder. A realistic all-in figure for this supplier's custom card is US$0.15 + US$0.20 logo fee = **US$0.35/card at 200-9,999 pcs** (computed), for a printed card, not an electronic one. The LED photo is very likely bait or a different product; only a written quote that names battery type and LED count would prove otherwise.

### 2. Supplier prices by card type (China, ex-works/FOB, USD per card)

CA$ prices from the Chrome session are converted at Alibaba's implied 1.454 (computed: CA$ / 1.454).

**LED light-up acrylic (battery + LEDs + switch)**

| Supplier / listing | Price tiers | MOQ | Battery / notes | Source | Access |
|---|---|---|---|---|---|
| Shenzhen Red Shark Luminous Toy Gift (Alibaba, 4 yrs, 200 sold, 5.0 from 6) | $1.00 (100-999), $0.95 (1,000-4,999), $0.85 (5,000-9,999), $0.75 (>=10,000) | 100 | "Coin cell battery type or rechargeable type"; 9 x 5.5 cm; single gross weight 0.05 kg; sample $10; lead time 16 days for 1-100 pcs; custom logo min 100, custom packaging min 1,000 | https://www.alibaba.com/product-detail/High-end-Luxury-Design-LED-Acrylic_1600998914481.html | fetched |
| Shenzhen Helan Lighting (Alibaba, 21 sold) | $0.95-1.36 | 10 | Built-in battery, 5 V, switch control, RGB, 90 x 53 mm, 0.1 kg single gross weight, "12-day delivery", no free sample | https://www.alibaba.com/product-detail/LED-Light-up-Transparent-Acrylic-Business_1601877254385.html | fetched |
| GLORIOUS PROMO CO. (Made-in-China) | US$0.80-1.20 | 100 | Battery, 1.5 V input, RGB 7 colours, 90 x 55 mm acrylic, sample US$1, battery MSDS + air/sea report, supplier HS code 3926909090 | https://ledglowlights.en.made-in-china.com/product/LaKpBiXUXZhn/China-Battery-Powered-LED-Business-Name-Card-RGB-7-Colors-Changeable-Card-for-Exhibition-Acrylic-LED-Card.html | fetched |
| SZ Better Limited (Made-in-China) | US$2.50 (1,000-1,999), 2.26 (2,000-4,999), 2.18 (5,000+) | 1,000 | 2 x CR2032, remote-controlled event card; sample 3-7 days; delivery 12-25 days | https://betterelec.en.made-in-china.com/product/JjMxNLSPnKWz/China-Custom-Logo-LED-Flashing-Acrylic-Business-Card.html | fetched |
| Other Alibaba LED cards (search page) | Yongfeng CA$0.99-1.87 (~US$0.68-1.29, MOQ 10); Shanghai Mke LED+NFC CA$1.02-2.19 (~US$0.70-1.51, MOQ 50, 113 sold); Gold Printing CA$1.40-2.84 (~US$0.96-1.95, MOQ 100); Guangzhou Hair I Need CA$2.62 (~US$1.80, MOQ 30, 130 sold); Shenzhen mySafety LED+NFC CA$2.33 (~US$1.60, MOQ 50, 831 sold); Yiwu Fuzhou CA$1.75-2.91 (~US$1.20-2.00, MOQ 1) | 1-100 | ranges only | Alibaba search page, Chrome, 2026-12-11 | fetched |
| Alibaba "product-introduction" pages (machine-generated descriptions, weak) | $1.20 (1-99), $1.00 (100-499), $0.80 (500+), custom logo min 200 | 1 | "DC 6V (battery-powered)" | https://www.alibaba.com/product-introduction/Business-Card-Custom-Print-LOGO-Acrylic_1600797657957.html | fetched (weak: auto-generated page, internally inconsistent) |

Takeaway: a genuine battery LED card costs about **US$0.80-1.40 per card at 100-500 pcs** from China, falling to about US$0.75 only at 10,000+ (Red Shark). That is 5-7x the US$0.15 "LED" headline.

Related but different: NFC/RFID "LED" cards that light up from the phone's field (no battery) are listed at US$0.37-1.52 (Fujian Jianxinsheng, MOQ 100) and US$0.76-1.25 (Quanzhou Jianghe, MOQ 1,000) on Made-in-China (search page, fetched via Apify). These avoid battery rules but only glow while being tapped.

**Plain acrylic (clear/frosted, UV print or laser engrave)**

| Supplier / listing | Price | MOQ | Notes | Source | Access |
|---|---|---|---|---|---|
| Chongqing Colorful Technology (Made-in-China) "Custom Unique UV Printed Plastic Acrylic Business Card" | US$0.10-0.30 (no tiers shown) | 100 | Sample "US$5/piece" but also "free stock samples"; production 5-7 working days after design approval; 1.5 mm (attributes) vs 2 mm (table); HS 3926909090 | https://cqcolorfulcard.en.made-in-china.com/product/ArqYRiaSOHkW/China-Custom-Unique-UV-Printed-Plastic-Acrylic-Business-Card.html | fetched |
| Chongqing Colorful mirror acrylic | US$0.10-0.80 | 100 | | Made-in-China Acrylic search page | fetched (Apify) |
| Qingdao Details Packaging (Alibaba) laser-engraved / hollow acrylic | CA$0.349-1.02 (~US$0.24-0.70) | 100 | 10 sold | Alibaba search page, Chrome | fetched |
| Shenzhen Qingtian Advertising Sign (Alibaba) UV-printed clear acrylic | CA$3.29-5.69 (~US$2.26-3.91) | 10 | 300 sold | Alibaba search page, Chrome | fetched |
| Clear/frosted PVC "plastic" cards (often sold alongside acrylic) | many listings CA$0.0146-0.58 (~US$0.01-0.40) | 100-1,000 | e.g. Guangdong Qicai CA$0.1309 (~US$0.09), MOQ 100, 6,755 sold; Shenzhen Boye CA$0.1309, 11,678 sold | Alibaba search page, Chrome | fetched |

**NFC cards**

| Supplier / listing | Price tiers | MOQ | Notes | Source | Access |
|---|---|---|---|---|---|
| Shenzhen Topuwang (Made-in-China) printed PVC/acrylic NFC card | $0.75 (130-259), $0.70 (260-649), $0.50 (650-1,299), $0.40 (1,300-12,999), $0.30 (13,000+) | 120-130 (page conflicts; profile says 20) | NTAG215 (NTAG213 option), custom logo printing, lead time within 15 workdays, FOB/CIF/CFR/EXW | https://wangtop.en.made-in-china.com/product/PgtpSOIcgzWa/China-Free-Shipping-8-55-5-4cm-NFC-Google-Review-Card-RFID-Card-504K-Business-Cards-for-Facebook-Ins-Google.html | fetched |
| Alibaba custom printed NTAG215 PVC | $0.24 (1,000-4,999), $0.20 (5,000-9,999), $0.19 (10,000-49,999), $0.18 (50,000+); customization min 100 | 100 (custom) | no 100/500 price shown | https://www.alibaba.com/product-introduction/Custom-Printing-Plastic-PVC-Contactless-NFC_1601255499766.html | snippet |
| Yiwu Zuoye (Alibaba) acrylic NFC NTAG213 card | CA$0.8724 (~US$0.60) | 10 | 112 sold | Alibaba search page, Chrome | fetched |
| NFC acrylic / review cards (Made-in-China) | US$0.60-1.65 | 50-100 | ToptagGroup, Card Cube, Hubei Youhao | Made-in-China Acrylic search page | fetched (Apify) |
| Metal NFC cards (Made-in-China) | US$1.50-2.18 (Peakeen, MOQ 200); US$0.60-1.00 stainless NFC (Jianhe, MOQ 100) | 100-200 | | Made-in-China Metal search page | fetched (Apify) |

**Metal cards (stainless steel / aluminium)**

| Supplier / listing | Price tiers | MOQ | Notes | Source | Access |
|---|---|---|---|---|---|
| Shenzhen Congyue Technology (Made-in-China; trading company, 7 staff) stainless | **$0.38 (100-499), $0.20 (500+)** | 100 per design | 0.3-0.6 mm, brushed/mirror/frost, etching/laser/UV print; lead time within 15 working days; sample shown as US$0; supplier HS code 8523520000 (not credible for a plain metal card) | https://congyue.en.made-in-china.com/product/TFAGDfSvbqkI/China-Wholesale-Custom-Engraved-Printing-Credit-Card-Size-Sliver-Stainless-Steel-Metal-Business-Card.html | fetched |
| Other metal listings (Made-in-China search) | Zhongshan Qianyue US$0.28-0.60 (MOQ 100); Chengdu MIND IOT stainless laser-engraved US$0.60-1.00 (MOQ 500); Zhongshan Niya US$0.35-0.55 (MOQ 300); anodized aluminium blanks US$0.45 (MOQ 10, Chuanlin); Zhongshan Echo aluminium US$0.38-0.57 (MOQ 500) | 10-500 | | https://www.made-in-china.com/products-search/hot-china-products/Metal_Business_Card.html | fetched (Apify) |

Supplier data caveats: Made-in-China/Alibaba price ranges are the sellers' own marketing and often omit setup, plate, logo and packaging fees; several pages contradict themselves (thickness, MOQ, sample price). Treat as list prices, not quotes.

### 3. US import cost (December 2026)

| Topic | Finding | Source | Access |
|---|---|---|---|
| IEEPA tariffs | Supreme Court (Learning Resources v. Trump, 20 Feb 2026) held IEEPA does not authorize tariffs; CBP stopped collecting IEEPA duties 24 Feb 2026; refunds via CBP "CAPE" from 20 Apr 2026 | https://beatocapital.com/guides/china-tariffs-2026/ | fetched (secondary, commercial guide) |
| Section 122 | 10% global surcharge ran 24 Feb - 24 Jul 2026 and expired | same | fetched (secondary) |
| **Section 301 forced-labor action (new)** | USTR imposed tariffs in 60 investigations; China rate **12.5%** "on products of China, except as provided in Annex I and Annex II"; applies to goods entered on/after 12:01 a.m. ET 24 Jul 2026; heading 9903.05.31; stacks on MFN and the 2018 Section 301 lists; Section 232 goods exempt; informational materials exempt (proposal) | 91 FR 47318, FR doc 2026-15181 (https://www.federalregister.gov/documents/2026/07/28/2026-15181/notice-of-actions-in-section-301-investigations-of-acts-policies-and-practices-of-various-economies); https://greatlakescustomslaw.com/section-301-forced-labor-tariff-rates-by-country-2026/ | fetched (primary FR text + law-firm page dated 17 Nov 2026) |
| Section 301 (2018 lists) | Lists 1-3 at 25%, List 4A at 7.5%, continued after the 2026 four-year review | beatocapital (above); https://acb-us.com/cargo-concierge-december-2026/ | fetched (secondary) |
| Proposed further Section 301 (China) | USTR found China's "structural excess capacity" actionable and proposed additional duties on all Chinese products (published 3 Dec 2026, 91 FR 78284); hearing requests due 5 Jan 2027; newsletter reports "up to 20%" for China, proposed only | https://www.federalregister.gov/documents/2026/12/03/2026-24549/notice-of-determination-and-request-for-comments-concerning-proposed-action-in-the-section-301 ; https://acb-us.com/cargo-concierge-december-2026/ | fetched |
| Section 232 metals | Proclamation 11021 (2 Apr 2026, effective 6 Apr 2026): Annex I-A 50%, Annex I-B 25%, Annex III transitional; duties on full customs value | https://www.govinfo.gov/content/pkg/FR-2026-04-09/html/2026-06960.htm | fetched (annex lists are images; 7326 placement not read from primary) |
| De minimis | Suspended for all countries since 29 Aug 2025 (China since 2 May 2025). CBP interim final rule effective 24 Jun 2026 "indefinitely suspends" de minimis for non-postal shipments (91 FR 37789); companion postal rule (FR 2026-12669). Statutory repeal 1 Jul 2027 per secondary sources. | https://www.federalregister.gov/documents/2026/06/24/2026-12670/... (API record fetched); beatocapital | fetched |
| Low-value entry rulemaking | CBP NPRM "Low-Value Shipments" (8 Oct 2026, 91 FR 64532; comments closed 7 Dec 2026): new electronic informal entry type for mail, extra data, bonding for certain informal entries | https://www.federalregister.gov/documents/2026/10/08/2026-20650/low-value-shipments | fetched (API record) |
| Foreign importer of record | New CBP interim final rule on foreign IORs takes effect 5 Jan 2027 | https://acb-us.com/cargo-concierge-december-2026/ | fetched (secondary) |
| MPF (FY2027, from 1 Oct 2026) | Informal entry, automated: **$2.77** per entry; formal entry 0.3464%, min $34.58, max $670.86; express consignment $0.48-1.38 per waybill | https://www.livingstonintl.com/cbp-to-increase-user-fees-for-fiscal-year-2027-effective-october-1-2026/ | fetched |
| Informal entry threshold | Shipments up to $2,500 can use informal entry; above that, formal entry (bond) | UPS tariff pages | snippet |
| Carrier fees | DHL US "duty tax processing" for non-account receivers: $17.50 or 2.5% of duty/tax, whichever is higher; UPS disbursement 2% of duty/tax, min $14 (from a non-US UPS page); UPS extra $3/line beyond 3 lines; couriers default to DDU; disbursement "$10-30 or a percentage" | DHL US customs-services page; UPS tariffs pages; https://www.sino-shipping.com/express-courier-shipping-from-china/costs/dhl-vs-fedex-vs-ups-cost-comparison/ | snippet (DHL, UPS); fetched (sino-shipping, forwarder content) |
| CPSC eFiling | Certificate data must be eFiled in ACE for imported products needing a CPSC certificate since 8 Jul 2026 | https://cpsc.gov/Newsroom/News-Releases/2026/CPSC-Implements-Mandatory-eFiling-for-Certificates-of-Compliance-Targeting-Dangerous-Foreign-Imports | snippet |
| Reese's Law | 16 CFR part 1263 applies to consumer products containing button/coin batteries made or imported on/after 23 Oct 2023; zinc-air excluded; certificates must cite 1263.3/1263.4; UL 4200A-2026 adopted by direct final rule reported 18 Nov 2026 | https://www.cpsc.gov/node/54058 ; https://www.sgs.com/en-at/news/2026/12/safeguards-16326-us-cpsc-updates-button-cell-and-coin-battery-safety-standard | snippet |

**US duty stack by likely HTS code (products of China, entries Dec 2026)**

All lines from tariffs.wove.com, which reads the CBP HTS reference file of 9 Nov 2026 (third-party tool; verify with a broker). Fetched 2026-12-11.

| Card type | Candidate HTS | MFN | Sec. 301 (2018) | Sec. 301 forced labor | Sec. 232 | Total |
|---|---|---|---|---|---|---|
| Plain acrylic | 3926.90.99.89 other plastic articles | 5.3% | 7.5% (9903.88.15, List 4A) | 12.5% (9903.05.31) | - | **25.3%** |
| Plain acrylic (alt., if printed matter) | 4911.99.80.00 other printed matter | Free | 7.5% (9903.88.15) | 12.5% | - | **20.0%** |
| LED card | 9405.61.60.00 illuminated name-plates, LED, other | 5.3% | 25% (9903.88.03, List 3) | 12.5% | - | **42.8%** |
| LED card (alt.) | 9405.42.84.40 LED luminaires other | 3.9% | 25% | 12.5% | - | **41.4%** |
| LED card (alt., supplier-declared HS 3926909090) | 3926.90.99.89 | 5.3% | 7.5% | 12.5% | - | **25.3%** |
| NFC card | 8523.52.00.90 smart cards | Free | 25% (9903.88.03) | 12.5% | - | **37.5%** |
| Metal card | 7326.90.86.88 other articles of iron/steel | 2.9% | 25% (9903.88.03) | exempt (9903.05.90, Sec. 232 good) | 50% (9903.82.02) | **77.9%** |
| Metal card (alt.) | 8310.00.00.00 name-plates and similar plates of base metal | Free | 25% | 12.5% | none listed | **37.5%** |

Classification is the single biggest lever for metal cards (77.9% vs 37.5%). No CBP ruling specific to plastic, acrylic or metal business cards was found (search of CROSS-type results returned only badge holders and paper cards; snippet).

### 4. Canada import cost

| Topic | Finding | Source | Access |
|---|---|---|---|
| Low-value relief | Courier imports: duties and taxes relieved only at CAD 20 or less for goods not shipped from the US/Mexico (CAD 150 duty / CAD 40 tax applies only to goods shipped from US/Mexico) | https://www.cbsa-asfc.gc.ca/publications/dm-md/d8/d8-2-16-eng.html (memo dated 15 Nov 2024) | fetched |
| MFN duty, China origin (China is not GPT-eligible) | 3926.90.99: 6.5%; 7326.90.90: 6.5%; 8523.52.00: Free; 9405.61.00 and 9405.69.00 (illuminated name-plates): 7%; 9405.42.90 (LED luminaires): 7% | CBSA Customs Tariff 2026, ch. 39, 73, 85, 94 (e.g. https://www.cbsa-asfc.gc.ca/trade-commerce/tariff-tarif/2026/html/00/ch39-eng.html) | fetched |
| Steel derivative surtax | **25% on value for duty** for listed steel derivative goods from all countries, since 26 Dec 2025 (SOR/2025-267); schedule lists 7326.11.00, 7326.20.00, 7326.90.10, **7326.90.90**; 8310.00.00 not listed; casual goods exempt | https://gazette.gc.ca/rp-pr/p2/2025/2025-12-31/html/sor-dors267-eng.html ; https://www.cbsa-asfc.gc.ca/publications/cn-ad/cn25-33-eng.html | fetched (a search snippet suggested a later consolidated version may list 7326.90.90 as not subject - unverified) |
| Other China surtaxes | China Surtax Order 2024: 25% on listed steel/aluminium goods; 100% EV surtax repealed 1 Mar 2026; no surtax found for plastics, smart cards or lamps | https://clearit.com/canada/blog/canada-surtax-orders-2026/ (published 9 Nov 2026) | fetched (secondary, broker blog) |
| GST/HST | GST 5% (AB, BC, MB, QC, SK, territories); HST 13% ON, 14% NS (from 1 Apr 2025), 15% NB/NL/PE; on imports GST/HST is charged on value for duty + duty + surtax; recoverable as input tax credit for GST registrants | https://www.canada.ca/en/revenue-agency/services/tax/businesses/topics/gst-hst-businesses/charge-collect-which-rate/calculator.html ; CBSA CN 26-23 example (snippet) | fetched / snippet |

### 5. Shipping from China

| Topic | Finding | Source | Access |
|---|---|---|---|
| Published express rates China -> US (forwarder benchmark, "checked in December 2026") | DHL 1 kg $45.66, 2 kg $61.24, 5 kg $107.97; FedEx 1 kg $43.32, 2 kg $59.33, 5 kg $110.52; UPS 1 kg $53.32, 2 kg $74.19, 5 kg $133.74; fuel surcharge about 18-19% on top, reset weekly; remote area $14+ (up to ~$32 DHL); residential +$7; UPS $0.32/lb trade surcharge on China/HK exports since 19 Apr 2026 | https://www.sino-shipping.com/express-courier-shipping-from-china/costs/dhl-vs-fedex-vs-ups-cost-comparison/ | fetched (forwarder marketing; dates on page conflict) |
| Forwarder express accounts | About $5-10/kg; one source "from approximately $8.50 per kilogram" | https://vantageforwarding.com/dhl-shipping-rates-per-kg-2026-complete-pricing-guide/ ; https://www.exfreight.com/shipping-from-china-to-usa/ | snippet (forwarder content) |
| China -> Canada express | No published 2026 rate found; quote-platform examples for 1 kg Guangzhou -> Ontario/BC were about US$30-39 (UPS/FedEx, 5-8 days), quotes valid Feb-Jun 2026 | https://scm-en.ecer.com/inquiry/165178.html (and similar) | snippet (stale) |
| Sea freight to Canada (Alibaba-offered) | CAD 2.19/kg, minimum 21 kg, 25-30 days | Alibaba listing above, Chrome CA view | fetched |
| Lithium coin cells in equipment | FedEx (Jan 2026): UN3091 PI970 Section II (cells <=1 g lithium, batteries <=2 g): no Shipper's Declaration, strong rigid outer packaging, **no dangerous-goods surcharge**; battery mark not required for packages containing only button cells installed in equipment; 5 kg battery limit per package | https://www.fedex.com/content/dam/fedex/us-united-states/services/Battery_Overview_2026.pdf | fetched (PDF pages 1-3) |
| DHL | Jan 2026 DHL HK leaflet classifies UN3091 PI970 as Section II; old battery mark usable until 31 Dec 2026 | https://www.dhl.com/discover/content/dam/hong-kong/6-shipping-with-dhl/getting-started/dhl-account-support-center/202601%20DHLE_HK_Lithium_Metal_Batteries_Leaflet_ENG.pdf | snippet |
| Battery documents from suppliers | GLORIOUS lists battery MSDS and air/sea transport report; a 1.5 V cell suggests alkaline button cells (not lithium) | GLORIOUS page above | fetched |

### 6. US/North American alternatives (trade, blind drop-ship)

| Vendor | What it offers | Price info | Source | Access |
|---|---|---|---|---|
| My Metal Business Card / mywholesalebusinesscard.com (La Habra, CA) | Reseller programme for print resellers (business licence needed): "up to 41%" off retail, no minimum, blind shipping, standard production about 3 weeks, Quick Cards ship within 5 business days; where made not stated | Broker price list gated | https://mymetalbusinesscard.com/wholesale | fetched |
| 4over (trade printer) | 20 pt clear, frosted and white plastic cards; 4 or 7 business-day turnaround; reseller accounts | No public prices | https://4over.com/plastic-business-cards | fetched |
| YouSendWePrint (wholesale-only, appears to be South Florida) | Clear acrylic 3, 5, 6 mm; priced per square foot; minimum order $56.90; wholesale permit required | No per-card prices | https://www.yousendweprint.com/product/clear-acrylic | fetched |
| NFC white-label (Tap Tag NY, Swft Connect, NFC World, Anexus) | Blind-ship / partner portals; Tap Tag "flat 30% off" classic cards | Retail benchmarks: PrintAWorld $10/card at 100, $6 at 500, +$2/card programming; Pocket Factory $698 per 100 (~$6.98) | https://prtwd.com/services/uv-printing/nfc-cards/ ; https://getpocketfactory.com/pages/personalized-nfc-business-cards ; https://taptag.shop/pages/white-label-nfc-items-digital-business-cards | snippet |
| Blanks for local finishing | 100 aluminium blank cards US$15.90 on eBay (~$0.16/card, computed 15.90/100); anodized aluminium blanks US$0.45, MOQ 10 (China) | | eBay listing seen only in a search summary (one of https://www.ebay.com/itm/156778663238, https://ebay.com/itm/355888653929, https://ebay.com/itm/276797789499; exact listing not confirmed); Made-in-China metal search (fetched) | snippet / fetched |

### 7. Indicative landed cost per card (computed)

Formula: landed per card = (unit price x qty + shipping + duty + fees) / qty.

Inputs and assumptions (all shown; prices in USD):
- Unit prices: LED $1.00 at 100 and 500 (Red Shark tier 100-999); plain acrylic $0.30 at both (top of Chongqing Colorful $0.10-0.30 range, no tiers published); NFC PVC $0.75 at 100 and $0.70 at 500 (Topuwang tiers 130-259 and 260-649; 100 pcs is below its MOQ); metal $0.38 at 100 and $0.20 at 500 (Congyue).
- Packed weight per card: LED 0.050 kg (Red Shark single gross weight); plain acrylic 0.012 kg (computed: 85.5 x 54 x 2 mm x 1.19 g/cm3 = 11 g + packaging); NFC PVC 0.006 kg (85.6 x 54 x 0.84 mm x 1.4 g/cm3 = 5.4 g + packaging); metal 0.020 kg (85.5 x 54 x 0.5 mm x 7.93 g/cm3 = 18.3 g + packaging).
- Shipping LOW = forwarder express $8.50/kg, billable weight rounded up to 0.5 kg, minimum 1 kg. Shipping HIGH = DHL published China-US rate (1 kg $45.66, 2 kg $61.24, 5 kg $107.97, linear between points and extrapolated above 5 kg at $15.58/kg) x 1.185 fuel. Battery-line premiums, remote-area and residential surcharges excluded.
- US: duty on goods value (US dutiable value excludes international freight) at the "primary" rate in section 3 (LED 42.8%, acrylic 25.3%, NFC 37.5%, metal 77.9%); fees = MPF $2.77 + DHL processing $17.50 = $20.27 per shipment. All orders are below $2,500 so informal entry.
- Canada: duty + surtax on goods value (LED 7%, acrylic 6.5%, NFC 0%, metal 6.5% + 25% surtax = 31.5%); same shipping as US (no verified China-Canada rate); courier brokerage fee **not included** (not sourced); GST/HST excluded because recoverable by GST registrants (cash outlay 5-15% on top). CAD at 1.438.

| Type | Qty | Goods $ | Weight kg | Ship low $ | Ship high $ | US duty % | US duty $ | US landed $/card (low ship) | US landed $/card (high ship) | CA landed $/card (low-high, USD) | CA high, CAD/card |
|---|---|---|---|---|---|---|---|---|---|---|---|
| LED acrylic | 100 | 100.00 | 5.0 | 42.50 | 127.94 | 42.8 | 42.80 | **2.06** | **2.91** | 1.50-2.35 | 3.38 |
| LED acrylic | 500 | 500.00 | 25.0 | 212.50 | 497.11 | 42.8 | 214.00 | **1.89** | **2.46** | 1.50-2.06 | 2.97 |
| Plain acrylic | 100 | 30.00 | 1.2 | 12.75 | 63.34 | 25.3 | 7.59 | **0.71** | **1.21** | 0.45-0.95 | 1.37 |
| Plain acrylic | 500 | 150.00 | 6.0 | 51.00 | 146.40 | 25.3 | 37.95 | **0.52** | **0.71** | 0.42-0.61 | 0.88 |
| NFC PVC | 100 | 75.00 | 0.6 | 8.50 | 54.11 | 37.5 | 28.12 | **1.32** | **1.78** | 0.83-1.29 | 1.86 |
| NFC PVC | 500 | 350.00 | 3.0 | 25.50 | 91.03 | 37.5 | 131.25 | **1.05** | **1.19** | 0.75-0.88 | 1.27 |
| Metal (7326, 77.9%) | 100 | 38.00 | 2.0 | 17.00 | 72.57 | 77.9 | 29.60 | **1.05** | **1.60** | 0.67-1.23 | 1.76 |
| Metal (7326, 77.9%) | 500 | 100.00 | 10.0 | 85.00 | 220.24 | 77.9 | 77.90 | **0.57** | **0.84** | 0.43-0.70 | 1.01 |

Alternative-classification US landed cost at high shipping (computed the same way): LED as 3926.90.99 (25.3%): $2.74 (100) / $2.29 (500); acrylic as 4911.99.80 (20%): $1.20 / $0.69; metal as 8310.00.00 (37.5%): $1.45 / $0.76.

Worked example (LED, 100, US, high shipping): goods $100.00 + shipping 107.97 x 1.185 = $127.94 + duty 100 x 42.8% = $42.80 + fees $20.27 = $291.01; / 100 = $2.91.

Reading the table:
- Freight, not the factory price, dominates small orders: for a 100-card LED order, shipping is $0.43-1.28 per card versus a $1.00 card.
- Per-order drop-ship from China to a US customer adds about $20 of fixed entry/processing fees per parcel ($0.20/card at 100) plus duties that are now unavoidable (no de minimis).
- Batch import (one consolidated shipment of many customers' orders, or blanks finished locally) is the only way to dilute fixed fees; sea freight to Canada was offered at CAD 2.19/kg (min 21 kg), e.g. 25 kg = CAD 54.75 (computed) versus about US$212-497 by express.
- A proposed extra Section 301 duty on China (up to 20%, proposed Dec 2026) would raise every US row further if adopted.

## Open questions

1. Henan Shengda: what would a written quote for a genuinely battery-powered LED card from this supplier be, and does it make LED cards at all (its catalogue is paper/PVC printing)? Not contacted, per instructions.
2. Binding US classification for each card (CBP ruling): 7326 vs 8310 for metal cards; 9405.61 vs 3926.90 for LED cards; 3926 vs 4911 for printed acrylic.
3. Whether 7326.90.86.88 is in Section 232 Annex I-A (50%) or I-B (25%): only a third-party tool and a snippet were seen; the proclamation annex is an image.
4. Canada: courier brokerage fees for CAD 100-1,000 commercial shipments from China (searching stopped at the session's search budget); whether 7326.90.90 is still on the SOR/2025-267 schedule after any 2026 amendment; Canada MFN rate for 8310.00.00 and 4911.
5. Real China-to-Canada express rates in Dec 2026, and battery-line premiums charged by Chinese forwarders for coin-cell products.
6. Cost and lead time of Reese's Law compliance (UL 4200A-2026 testing, warning labels, certificate, eFiling) for an LED card, and whether Health Canada has equivalent button-battery rules.
7. Per-card NFC encoding cost for unique URLs and who programs the chip.
8. Setup / plate / logo fees beyond the listed ones (only Shengda showed a per-piece logo fee; Red Shark's logo fee not shown).
9. 1688.com and DHgate prices not checked.
10. US domestic wholesale prices for acrylic, metal and NFC cards are behind trade logins; no per-card wholesale figures obtained.
