# 09 - Gap: parcel freight and Canada brokerage for a 100-card order drop-shipped from China

Research date: 11 December 2026. Prices in USD unless marked CAD. CAD to USD at 1.438 CAD per USD (the rate used in 03-supply.md, not re-checked here).

## Question

What does it cost to ship one 100-card order from a Chinese factory to a single customer in the US or Canada, and to clear it through customs? Answer for four products (LED acrylic, plain 3 mm acrylic, PVC NFC, metal), for the cheapest option and the express option, with delivery days. The specific gaps:

- (a) shipped weight per 100 cards from listing package-weight fields;
- (b) December 2026 prices for 0.5-2 kg parcels China to US and China to Canada, from e-commerce DDP lines, Alibaba shipping estimates and courier retail rates;
- (c) published Canadian clearance/brokerage fees (UPS, FedEx, DHL Express, Purolator) for shipments valued at CAD 40-500, and Canada Post's handling fee;
- (d) whether DDP lines accept goods containing button cells.

## Method

**Searches.** I attempted three WebSearch queries (UPS Canada brokerage fees, FedEx Canada clearance fees, Canada Post handling fee). The search tool refused all three because the shared search budget for the run was used up. No other searches were run. Everything below comes from pages opened directly on carrier, platform and supplier sites, by WebFetch or in a Chrome tab. I did not use search engines through the browser.

**Pages opened (fetched):**

| Page | Tool | Result |
|---|---|---|
| DHL Express Canada customs services, https://mydhl.express.dhl/ca/en/ship/customs-services.html | Chrome | OK. "Updated: December 1, 2026; Effective: January 1, 2027" |
| DHL Express US customs services, https://www.dhl.com/us-en/home/express/products-and-solutions/products-and-services-overview/customs-services.html | Chrome | OK. Same update and effective dates |
| FedEx Canada clearance fees (fedex.ca/clearancefees, which redirects to https://www.fedex.com/en-ca/ancillary-clearance-service.html) | Chrome (selected the country in the page's drop-down) | OK: "Canada, FedEx Express", "Canada, FedEx standard services", "United States, FedEx expedited services" |
| FedEx Canada duties and taxes FAQ, https://www.fedex.com/en-ca/shipping-services/international/duties-taxes.html | Chrome | OK |
| UPS Canada 2026 Rate and Service Guide PDF, https://assets.ups.com/adobe/assets/urn:aaid:aem:e359415f-4c37-47c2-b57d-c2ab60b6f527/original/as/rate-guide-ca-en.pdf (linked from https://www.ups.com/ca/en/support/shipping-support/shipping-costs-rates) | Chrome. WebFetch and curl were blocked. Chrome's viewer gave no text, so I decoded the PDF text in the page with JavaScript (font ToUnicode maps) | OK: printed page 115, "Customs Brokerage for the Importer" |
| Purolator: customs forms and brokerage, rest-of-world to Canada, rate and service guides pages (https://www.purolator.com/en/shipping/import-export/customs-forms-brokerage ; .../shipping-rest-of-world-to-canada ; https://www.purolator.com/en/shipping-rates-zones-service-guides) | Chrome | No fee schedule published. The Service Guide PDF link returns 404 |
| Canada Post, "How to pay duty and taxes", https://www.canadapost-postescanada.ca/cpc/en/support/kb/receiving/delivery-faq/how-to-pay-duty-and-taxes-online-canada-post.page | WebFetch | OK ($9.95 handling fee) |
| Canada Post, paying duty and taxes FAQ, https://www.canadapost-postescanada.ca/cpc/en/support/kb/receiving/delivery-faq/paying-duty-and-taxes-faq.page | WebFetch | OK (CAN$20 exemption) |
| CBSA postal imports, https://www.cbsa-asfc.gc.ca/import/personal-personnel/postal-postale-eng.html | WebFetch | OK (modified 2025-11-25; handling fee mentioned without an amount) |
| YunExpress shipping calculator, https://www.yunexpress.com/resource/shipping-calculator | Chrome | Viewed only. Getting a price needs a form submission, which this task forbids, so no price was taken |
| YunExpress line pages, https://www.yunexpress.com/our-solutions/b2c/32 (Priority), /33 (Standard), /34 (Economy) | Chrome | OK |
| 4PX global direct shipping, https://www.4px.com/view/send.html?pindex=0 | Chrome | OK (page footer shows © 2004-2024: older) |
| China Post EMS ePacket (e邮宝), https://www.ems.com.cn/productDetail/18 | Chrome | OK. Prices only through a quote tool (not used) |
| SINO Shipping forwarder pages: DHL vs FedEx vs UPS comparison; e-commerce parcel rates comparison; China to Canada guide; China to USA guide; average express cost; small-parcel tips (URLs in the tables) | WebFetch | OK. All vendor marketing content |
| AliExpress (Canada ship-to, CAD) listing 1005008275808701 (100 aluminium blank business cards) and search pages | Chrome | OK. Shipping options panel opened. No purchase, cart or login |
| Made-in-China listings (acrylic, NFC PVC, metal) | WebFetch / Chrome | OK. Package-weight fields are often template values |

**Pages that failed or were not used:**
- Alibaba product pages: slider CAPTCHA ("验证码拦截"). Not bypassed. No Alibaba "shipping to US/Canada" estimate was collected.
- CJdropshipping freight calculator: "Human verification" page. Not bypassed.
- DHgate: the browser extension required per-action user confirmation, so I left the site.
- UPS Canada brokerage-fee HTML URLs (several guesses): 404. The fee table was found in the rate-guide PDF instead.
- Purolator service guide PDF: 404. A FedEx surcharges URL guess: 404. A Canada Post duties URL guess: 404.
- YunExpress, 4PX and EMS price tools: not used, because they need a form submission or login.

## Findings

### (a) Shipped weight per 100 cards

| Product | Listing evidence | Weight per 100 used below | Source | Access |
|---|---|---|---|---|
| PVC NFC card (0.8-0.84 mm) | Package gross weight "0.007kg", package 9 x 6 x 1 cm. One card's weight, because 200 cards would be about 16 cm thick | **0.70 kg** (computed: 0.007 x 100) | https://jhsmartcard.en.made-in-china.com/product/ZGSpgHjPAAVC/China-NFC-213-215-216-RFID-Smart-PVC-Google-Review-Cards-Digital-Business-Tap-Card.html ; same values on https://jhsmartcard.en.made-in-china.com/product/SGIpkewAYYVx/China-Custom-Ntag213-Programmable-PVC-RFID-NFC-Google-Review-Card-for-Social-Media.html | fetched |
| Plain acrylic (listing is 1.5-2 mm) | Package 25 x 9 x 7 cm, gross weight 1.000 kg; quantity basis not stated (box fits one stack of about 100 cards) | 1.0 kg for 1.5-2 mm | https://cqcolorfulcard.en.made-in-china.com/product/ArqYRiaSOHkW/China-Custom-Unique-UV-Printed-Plastic-Acrylic-Business-Card.html | fetched |
| Plain acrylic, **3 mm** | No 3 mm listing weight found | **1.8 kg** (computed: 85.5 x 54 x 3 mm = 13.85 cm³ x 1.19 g/cm³ = 16.5 g per card; x 100 = 1.65 kg, + about 0.15 kg packaging) | computed | computed |
| Metal (stainless) | Listing weight fields unusable: two "metal" cards from one supplier show the PVC template (0.007 kg, 0.76-0.84 mm); others show 1.000 kg for a 1 x 1 x 1 cm package, or 0.200 kg with no quantity basis | **2.0 kg** for 0.5 mm (computed: 85.5 x 54 x 0.5 mm = 2.31 cm³ x 7.93 g/cm³ = 18.3 g; x 100 = 1.83 kg + about 0.15 kg); about 1.25 kg for 0.3 mm (11.0 g per card) | https://jhsmartcard.en.made-in-china.com/product/WZPGTUpLubAQ/China-Custom-Brushed-Metal-VIP-Card-Laser-Engraved-Stainless-Steel-Business-Card.html ; https://zsxdpins.en.made-in-china.com/product/xpyUhcwYXbkP/China-Customizable-Printing-Metal-Business-Card-Stainless-Steel-Blank-Laser-Engraving-Logo-Blank-Business-Card.html ; https://szymbp.en.made-in-china.com/product/EdxtvLzGYocS/China-Stainless-Steel-Aluminum-Copper-Luxury-Etched-Metal-Business-Card.html | fetched (fields) / computed (weight) |
| Metal (aluminium, 0.45 mm) | none | about 0.56 kg (computed: 86 x 54 x 0.45 mm = 2.09 cm³ x 2.70 g/cm³ = 5.6 g per card) | computed | computed |
| LED acrylic | "Single gross weight 0.05 kg" (Shenzhen Red Shark); another listing 0.1 kg | **5.0 kg** (0.05 x 100) | 03-supply.md, from https://www.alibaba.com/product-detail/High-end-Luxury-Design-LED-Acrylic_1600998914481.html (Alibaba was CAPTCHA-blocked today, so not re-checked) | fetched earlier (not today) |

Volumetric weight does not matter: a 25 x 9 x 7 cm box is 0.32 kg at /5000 (computed).

### (b) Parcel prices, China to US and China to Canada (December 2026 where available)

| Option | US price | Canada price | Transit | Source (all forwarder or platform pages are weak sources) | Access, date |
|---|---|---|---|---|---|
| DHL / FedEx / UPS published express, China to US | 1 kg: DHL $45.66, FedEx $43.32, UPS $53.32. 2 kg: $61.24 / $59.33 / $74.19. 0.5 kg: range "$42-68". Fuel surcharge about 18-19% on top (from 03-supply) | **No published China to Canada courier rate** on the page | 2-5 days (express) | https://www.sino-shipping.com/express-courier-shipping-from-china/costs/dhl-vs-fedex-vs-ups-cost-comparison/ | fetched. Page says "Updated July 2026" and "checked in December 2026" (conflict). Forwarder marketing |
| Forwarder DDP express, duties included | $26.12/kg, 2-4 days, "+35.3%" trend | $19.83/kg, 3-5 days; the page also quotes a SINO line rate of $16.58/kg | 2-5 days | https://www.sino-shipping.com/country-guides/shipping-from-china-to-usa/ ; https://www.sino-shipping.com/country-guides/shipping-from-china-to-canada/ | fetched, "Updated December 2026". Forwarder marketing. No minimums given |
| E-commerce "hybrid" lines (YunExpress, 4PX, UBI named) | $5-7/kg | same table for "US & Canada" | 6-9 days | https://www.sino-shipping.com/ecommerce-amazon-fba-china/small-parcel/ecommerce-parcel-rates-comparison/ | fetched, "Updated March 2026". Forwarder content. The page gives a general hybrid minimum of $20-25, not specific to the US or Canada |
| Postal (ePacket / China Post) | $3-5/kg for parcels under 2 kg | same | 10-20 days | same page | fetched, March 2026, weak |
| Cainiao / SF e-commerce programmes | $6-9/kg under 2 kg, minimum $18-22 | not separated | 3-7 days | https://www.sino-shipping.com/express-courier-shipping-from-china/costs/average-cost-for-express-shipping-from-china/ | fetched, March 2026, weak |
| Courier minimum charge for parcels under 2 kg | $35-55 per shipment | same | - | https://www.sino-shipping.com/express-courier-shipping-from-china/costs/cost-optimization-tips-for-small-parcels/ | fetched, March 2026, weak |
| AliExpress platform shipping (consumer price, Canada ship-to) for **100 aluminium blank business cards** | not checked (the browser was in Canada locale) | Standard **C$6.94** (= US$4.83, computed), delivery Dec 20-30. Express **C$30.22** (= US$21.02), delivery Dec 15-20. Same C$6.94 for the 0.2 mm and 0.45 mm variants. Item C$25.17 or C$44.36 per lot, "Tax excluded" | 9-19 days (Standard), 4-9 days (Express), counted from 11 Dec | https://www.aliexpress.com/item/1005008275808701.html | fetched (Chrome), 11 Dec 2026. Platform consumer price, probably subsidised |
| AliExpress Choice NFC 100-pack | - | Free shipping, delivery Dec 20-25 | 9-14 days | https://www.aliexpress.com/item/1005013097427205.html | fetched, 11 Dec 2026 |
| Alibaba "shipping to US/Canada" for 100 pcs | not collected (CAPTCHA) | not collected | - | - | failed |

Line facts (fetched):

| Line | Coverage | Battery | Transit | Billing rules | Source |
|---|---|---|---|---|---|
| YunExpress Priority Express | US, GB | "Battery-Powered, General Cargo" | US 5-8 business days | Volume divisor /8000; US weight limit 30 kg | https://www.yunexpress.com/our-solutions/b2c/32 |
| YunExpress Standard Express | GB, DE, FR, IT, US, ES, PL, AT, NL, **CA**, AU | "Battery-Powered, General Cargo" | US 5-8, **CA 8-10 business days** | CA: minimum billing 0.05 kg, /6000; others /8000 | https://www.yunexpress.com/our-solutions/b2c/33 |
| YunExpress Economy Express | about 65 countries incl. US, CA, MX | "Battery-Powered, General Cargo" | "Vary by region" | US minimum billing weight 30 g | https://www.yunexpress.com/our-solutions/b2c/34 |
| YunExpress calculator | - | Has an "Item Category: With Battery / Regular" toggle | - | Price needs a form submission (not used) | https://www.yunexpress.com/resource/shipping-calculator |
| 4PX 联邮通 (small-parcel line) | Americas: US, Brazil (Canada not listed) | "部分支持" (partly supports battery goods) | Line/standard 3-10 working days; super-economy 15-28 | Up to 3 kg | https://www.4px.com/view/send.html?pindex=0 (page © 2024, older) |
| 4PX 国际专线 (dedicated line) | UK, some Asian countries, Brazil (no US or CA) | "√" (supports battery goods) | 3-10 working days | Up to 30 kg | same |
| China Post ePacket (e邮宝) | US limit 5,000 g; Canada limit 2,000 g | not stated | "7-15 working days" (reference, key routes); international trunk "by water and land" | Price only through a quote tool | https://www.ems.com.cn/productDetail/18 |

### (c) Canadian clearance fees for CAD 40-500 shipments, and US comparison

The customs value of a 100-card order (03-supply unit prices x 1.438): acrylic $30 = CAD 43; metal $38 = CAD 55; NFC $75 = CAD 108; LED $100 = CAD 144 (computed). Every order is above the CAN$20 exemption (Canada Post FAQ, fetched; CBSA postal page, fetched). So duty, GST/HST and the carrier's fee apply to every drop-shipped order.

| Carrier / service | Fee for CAD 40-500 shipments | Notes | Source | Access |
|---|---|---|---|---|
| **DHL Express Canada** | **CAD 18.50 or 3% of fiscal charges, whichever is higher** (receivers without a DHL account); CAD 12.50 or 3% (account holders) | Per shipment. "Clearance Processing" CAD 16.50 applies only for other-government-agency requirements. Multiline CAD 5.50 per line after the 3rd. "Updated December 1, 2026; Effective January 1, 2027" | https://mydhl.express.dhl/ca/en/ship/customs-services.html | fetched |
| **UPS Canada**, Worldwide Express / Express Saver / Expedited (the services used from China) | **Entry Preparation Fee: free** for routine clearance (up to 3 classification lines). **Disbursement fee: greater of 3.7% of duty/tax or CAD 12.00** | ICOD fee CAD 6.00 when collected on delivery; extra tariff line CAD 6.00; government agency fee CAD 17.90 | UPS Canada 2026 Rate and Service Guide, printed p. 115, https://assets.ups.com/adobe/assets/urn:aaid:aem:e359415f-4c37-47c2-b57d-c2ab60b6f527/original/as/rate-guide-ca-en.pdf | fetched (PDF text decoded in browser). The 2027 guide was not seen |
| UPS Canada, UPS Standard or shipments arriving with **other couriers** that UPS clears | CAD 7.00 (20.01-40); **19.75 (40.01-60); 23.55 (60.01-100); 31.45 (100.01-150); 35.90 (150.01-200); 70.25 (200.01-350); 78.15 (350.01-500)**; 93.15 (500.01-750) | Disbursement greater of 3.7% or CAD 7.75 on UPS Standard | same PDF | fetched |
| **FedEx Express Canada** | No value-based clearance entry fee listed. **ROD fee CAD 12.00 + tax** (recipients with no account or a poor payment history); **disbursement 3.10% of duty/tax advanced or CAD 12.00**, whichever is greater | Additional line CAD 5.60 per line over 3; other government agency CAD 17.10 | https://www.fedex.com/en-ca/ancillary-clearance-service.html (Canada, FedEx Express) | fetched (2026 page) |
| FedEx standard services, Canada (Ground; mainly US-origin) | Clearance Entry Fee: CAD 0 (0-40); **17.25 (40.01-60); 21.25 (60.01-100); 27.50 (100.01-150); 32.25 (150.01-200); 54.00 (200.01-500)**; 62.00 (500.01-1,000) | Plus disbursement 3.10% or CAD 12.00 | same page (Canada, FedEx standard services) | fetched |
| **Purolator** | **Not published.** The site directs inbound brokerage to Livingston International and "Contact us" | Service Guide PDF 404 | https://www.purolator.com/en/shipping/import-export/customs-forms-brokerage ; https://www.purolator.com/en/shipping/import-export/shipping-rest-of-world-to-canada | fetched (no fee) |
| **Canada Post** (postal imports) | **CAD 9.95 handling fee**, "included in the amount owing" | Charged only when duty/tax is assessed (CBSA: "If the item is duty-free and tax exempt, no amount is charged") | https://www.canadapost-postescanada.ca/cpc/en/support/kb/receiving/delivery-faq/how-to-pay-duty-and-taxes-online-canada-post.page ; https://www.cbsa-asfc.gc.ca/import/personal-personnel/postal-postale-eng.html | fetched (Canada Post page undated; CBSA modified 2025-11-25) |

US comparison (fetched today):

| Carrier | Fee | Source |
|---|---|---|
| DHL Express US | Duty Tax Processing: USD 17.50 or 2.5% of fiscal charge, whichever is higher (account and non-account). Updated 1 Dec 2026, effective 1 Jan 2027 | https://www.dhl.com/us-en/home/express/products-and-solutions/products-and-services-overview/customs-services.html |
| FedEx US (expedited) | Disbursement 2.5% of duty and tax, minimum $17.50. **Duty and Tax Forwarding Fee (shipper pays duties from abroad, i.e. DDP): $15.00 or 2% of duty and tax if customs value is $800 or less.** Extra entry lines $3.50 each over 3 | https://www.fedex.com/en-ca/ancillary-clearance-service.html (United States, FedEx expedited services) |
| CBP MPF, informal entry | $2.77 per entry (FY2027), from 03-supply (Livingston, fetched earlier) | https://www.livingstonintl.com/cbp-to-increase-user-fees-for-fiscal-year-2027-effective-october-1-2026/ |

### (d) Do DDP lines accept button-cell goods?

- **YunExpress: yes, by its own product pages.** Priority (US), Standard (US, CA) and Economy (US, CA) all list item attributes "Battery-Powered, General Cargo". The calculator has a separate "With Battery" category, which implies different pricing (fetched). No battery surcharge figure was seen.
- **4PX:** 联邮通 "partly supports" battery goods and covers the US, not Canada (page © 2024, older).
- **China Post ePacket:** the product page does not state a battery rule (gap).
- **Couriers:** FedEx's January 2026 battery guide (03-supply, fetched earlier) treats button cells installed in equipment under PI 970 Section II, with no dangerous-goods surcharge.
- "Battery-powered" on line pages usually means lithium cells installed in equipment. Whether alkaline LR-type button cells need the battery channel was not confirmed.

### Output: per-order shipping plus clearance cost at 100 cards (computed)

Formula: per-order cost = freight + per-shipment clearance fee. Per card = per-order cost / 100. **Duty and GST/HST are excluded.** They depend on goods value and HS code; see 03-supply section 3-4 (for example, US duty at 100 cards: LED $42.80, acrylic $7.59, NFC $28.12, metal $29.60).

Assumptions:
- Weights: LED 5.0 kg, acrylic 3 mm 1.8 kg, NFC PVC 0.7 kg, metal (stainless 0.5 mm) 2.0 kg.
- Express = DHL published China-US rate (1 kg $45.66, 2 kg $61.24, 5 kg $107.97) x 1.185 fuel. NFC uses the 1 kg rate; acrylic and metal the 2 kg rate. US clearance = DHL $17.50 + MPF $2.77 = $20.27. Canada clearance = DHL CAD 18.50 = US$12.87, or UPS/FedEx CAD 12.00 = US$8.34. **No China-to-Canada courier rate was found, so the Canada express rows assume the China-US rate.**
- Cheapest = e-commerce line at $5-7/kg (SINO Shipping, March 2026, weak). For the US, clearance is assumed to be in the DDP line price (not confirmed). For Canada, add the Canada Post CAD 9.95 handling fee (US$6.92) for a postal-style DDU delivery. "With minimum" applies the forwarder's general $20-25 minimum, which YunExpress's own pages do not state (they give minimum billing weights of 30-50 g).

| Product (kg / 100) | US cheapest (line) | US express (DHL retail) | Canada cheapest (line + CP CAD 9.95) | Canada express (DHL retail + CAD 18.50) |
|---|---|---|---|---|
| LED acrylic (5.0) | $25.00-35.00 = **$0.25-0.35/card**; 5-9 days | 107.97 x 1.185 = 127.94 + 20.27 = **$148.21 = $1.48/card**; 2-5 days | 25.00-35.00 + 6.92 = **$31.92-41.92 = $0.32-0.42/card**; 8-10 business days | 127.94 + 12.87 = **$140.81 = $1.41/card** (with UPS/FedEx CAD 12 fee: $136.29); 3-5 days |
| Plain acrylic 3 mm (1.8) | $9.00-12.60 = **$0.09-0.13/card** ($20-25 = $0.20-0.25 with minimum) | 61.24 x 1.185 = 72.57 + 20.27 = **$92.84 = $0.93/card** | **$15.92-19.52 = $0.16-0.20/card** ($26.92-31.92 with minimum) | 72.57 + 12.87 = **$85.43 = $0.85/card** ($80.91 with CAD 12 fee) |
| NFC PVC (0.7) | $3.50-4.90 = **$0.04-0.05/card** ($20-25 with minimum) | 45.66 x 1.185 = 54.11 + 20.27 = **$74.38 = $0.74/card** | **$10.42-11.82 = $0.10-0.12/card** ($26.92-31.92 with minimum) | 54.11 + 12.87 = **$66.97 = $0.67/card** ($62.45) |
| Metal, stainless 0.5 mm (2.0) | $10.00-14.00 = **$0.10-0.14/card** ($20-25 with minimum) | **$92.84 = $0.93/card** | **$16.92-20.92 = $0.17-0.21/card** ($26.92-31.92 with minimum) | **$85.43 = $0.85/card** ($80.91) |

Middle option: a forwarder's discounted express account at $8.50/kg (03-supply, snippet), billed in 0.5 kg steps with a 1 kg minimum, plus the same clearance fees (computed):

| Product | US | Canada |
|---|---|---|
| LED | 42.50 + 20.27 = $62.77 ($0.63/card) | 42.50 + 12.87 = $55.37 |
| Acrylic | 17.00 + 20.27 = $37.27 ($0.37/card) | 17.00 + 12.87 = $29.87 |
| NFC | 8.50 + 20.27 = $28.77 ($0.29/card) | 8.50 + 12.87 = $21.37 |
| Metal | 17.00 + 20.27 = $37.27 ($0.37/card) | 17.00 + 12.87 = $29.87 |

SINO DDP express, duties included (computed, weak):

| Product | US at $26.12/kg | Canada at $19.83/kg |
|---|---|---|
| LED | $130.60 | $99.15 |
| Acrylic | $47.02 | $35.69 |
| NFC | $18.28 | $13.88 |
| Metal | $52.24 | $39.66 |

Reality check: AliExpress charges Canadian consumers C$6.94 (US$4.83) Standard and C$30.22 (US$21.02) Express for a 100-card aluminium pack (about 0.25-0.56 kg). These fall inside the "cheapest line" and "forwarder express" bands above, and far below DHL retail.

### What this means

1. **Retail express is the problem, not clearance.** The carrier's clearance fee per shipment is $20.27 in the US and US$8.34-12.87 in Canada, which is $0.08-0.20 per card at 100. The freight choice (DHL retail express vs e-commerce line, per-kg rates without the minimum) moves the order by about $55-85 for acrylic, NFC and metal, and by about $100-125 for LED (computed from the table below, US and Canada).
2. **Canada is not worse than the US at the courier level.** With express services from China, UPS charges no entry-preparation fee (only a CAD 12 disbursement minimum), FedEx Express charges CAD 12, and DHL charges CAD 18.50 (from Jan 2027). The value-banded fees (CAD 17.25-78.15) apply only to UPS Standard, FedEx Ground, or shipments UPS clears for other carriers.
3. **Drop-shipping each order works only on an e-commerce line or a discounted forwarder account**: about $0.04-0.35 per card on a line (5-10 business days) or $0.29-0.63 per card on a forwarder express account. At DHL retail it is $0.67-1.48 per card before duty, larger than the factory price of every product except LED.
4. **LED cards are the weak case.** They weigh about 5 kg per 100 and need a battery-capable line. YunExpress lists such lines for the US and Canada, but the surcharge is unknown.

## Open questions

1. Actual December 2026 tariffs (per-kg rate, per-parcel fee, battery surcharge) for YunExpress, 4PX, Yanwen, CNE and Cainiao to the US and Canada. The public tools need a form submission or login, and no published table was found. The $5-7/kg figure is one forwarder's March 2026 range.
2. Alibaba's "shipping to United States / Canada" estimate for 100 pieces: blocked by CAPTCHA today.
3. DHL, FedEx and UPS published export rates from China to Canada. None found; the Canada express rows assume China-US rates.
4. How DDP lines clear US entries since de minimis ended: the per-entry fee and how duties are billed (at cost or by a percentage).
5. Which last-mile carrier YunExpress Standard uses in Canada (Canada Post, which adds CAD 9.95 if duties are collected from the buyer, or a courier), and whether the line collects GST/duty up front.
6. Purolator's brokerage fee for overseas inbound shipments (not published).
7. UPS Canada's 2027 guide (rates usually change at the start of January). DHL's Canada and US fees above take effect 1 Jan 2027.
8. Whether alkaline (non-lithium) button cells in LED cards need the "With Battery" channel on DDP lines.
9. China Post ePacket prices to the US and Canada, and its battery policy.
10. Current DHL fuel surcharge (18.5% assumed from 03-supply) and Q4 peak surcharges ($1.50-3.50/kg per SINO, weak).
11. Real 3 mm acrylic and stainless-card package weights from a supplier (computed here).
