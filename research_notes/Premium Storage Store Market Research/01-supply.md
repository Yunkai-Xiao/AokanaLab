# Trigger listing and Chinese supply

## Q1. The trigger listing (云物生活 / Yunwu Life)

**Answer**

*Finding the listing.* I could not open the Tmall/Taobao item itself: every Taobao search and list page returned a captcha ("bxpunish") to curl, WebFetch and Apify alike. The best evidence is Google snippets of Taobao's own SEO page "Top 100件yunwu收纳 – 2026年12月更新":
- "**云物生活桌面置物架餐桌防尘收纳盒咖啡杯子化妆品口红多层收纳架**. 超级立减活动价 **¥410**. 已售100以内件. **58评价**". The title matches the brief's title. The price is higher than the brief's ¥254–340. It could be a larger size or variant, or a different date; I cannot tell which. [snippet]
- Sister items from the same brand: "云物生活抽拉置物架防尘杯子收纳柜防尘收纳盒咖啡角餐边柜收纳盒 … **¥190**, 已售100以内, 72评价" and "云物生活玄关桌面收纳盒化妆品收纳柜盲盒杯子…". [snippet]
- Sales signal: under 100 sold per listing in the snippets (the brief's app view showed 200+). So this is a niche-volume item even in China, not a hit.

*What the brand makes.* Yunwu Life looks like a **metal-focused storage brand**:
- ETMall Taiwan resells a "云物生活" sports storage cart: material 金屬 (metal), item no. STC002, TWD 2,227. [opened]
- SMZDM lists a "云物生活 不锈钢台面收纳" stainless seasoning rack at ¥76.9 and up. [opened]
- A Taobao reseller lists "甄选云物生活调料置物架" at ¥232.90. [opened]
- Shopee TW lists "云物生活小光收納柜…防塵柜". [snippet]
- The 1688 brand search "云物生活" returned no supplier listings. [opened]

So the brand probably sells under its own name on Tmall and buys from an OEM; its factory is not public.

*Material, size, weight, knocked-down.* **Not found** for the exact item. A white powder-coated **carbon-steel** frame with acrylic or PET sliding doors is a reasonable guess from the brand's metal range and the closest factory products (below), but it is unverified. Shipping knocked-down is also unverified. Comparable metal cabinets in the US arrive "No Assembly" (MOZIMABOX) or "mostly assembled; just attach the handle" (O'House/RebornJ). Only some, such as the O'House/YD Mall slim sliding organizer, say "assembly required". [opened]

*Price in USD* (Alpha Vantage spot rates, 11 Dec 2026 22:10 UTC: CNY→USD 0.14971, CAD→USD 0.6956):

| Price | USD |
|---|---|
| ¥254 (after subsidy) | **US$38.03** |
| ¥340 (before discount) | **US$50.90** |
| ¥410 (SEO snippet) | US$61.38 |
| App's CA$56.06–69.08 | US$39.00–48.05 |

*Factory and wholesale price of comparable products.* I could not identify the exact OEM. The closest items:

| Source | Product | Price | Notes |
|---|---|---|---|
| Made-in-China, Dongguan Yingying Hardware | Carbon-steel desktop cabinet with sliding translucent fluted door ("Kitchen Iron … Desktop Storage Cabinet with Sliding Translucent Fluted Door") | **US$21.29/pc at 300–2,999**; US$21.00 at 3,000+ | Listing MOQ 300 (company profile says MOQ 100); sample US$29.9; baking-paint finish; 20 kg load. A twin "Iron Dustproof Countertop Storage Cabinet … Coffee Accessories" has the same prices. [opened] |
| 1688 | "钢制桌面收纳柜…台面大容量**推拉门**储物柜" (江苏炎恩家具) | **¥129 (≈US$19.31)** | 1 pc MOQ [opened] |
| 1688 | "桌面咖啡机侧收纳架 杯子防尘收纳置物架 家用咖啡杯玻璃杯收纳柜" (东莞市益成金属制品) | **¥125 (≈US$18.71)** | [opened] |
| 1688, mostly Longquan bamboo factories | Bamboo/wood dust-proof cup cabinets with sliding acrylic or 长虹 fluted-glass doors | **¥24–60** (≈US$3.6–9.0), 1-pc MOQ | Volume tiers: 南美胡桃木双层…长虹玻璃推拉门 ¥28 at MOQ 500; 黑胡桃木…玻璃推拉门三层 ¥68 at MOQ 200; 实木…推拉门 Caoxian factories ¥355–650. [opened] |

The Tmall retail price of ¥254–340 is therefore roughly **2–2.7×** the price of comparable metal products on 1688.

*Same or similar products in the US*

| Seller / product | Price | Reviews and sales signals | Specs and source |
|---|---|---|---|
| Amazon, MOZIMABOX 3-Tier Desktop Storage Cabinet (metal, adjustable shelves, sliding dust-proof door), ASIN B0G38YQGCH | **US$118.99** | 3.9★ from 23 ratings (18% are 1–2★); BSR #369,167 in Kitchen & Dining; "400+ viewed in past week"; no "bought" badge | 4.92"D × 21.45"W × 17.95"H; ships from Amazon [opened] |
| Amazon, MOZIMABOX Metal dustproof countertop cabinet, acrylic cover, "No Assembly" | L US$89.99 / S US$85.99 | 4.1★ from 25 ratings | [opened] |
| Amazon, "Small Metal Cup Storage Cabinet … with Sliding Door", 3 sizes | US$129.99 | no reviews shown | [opened] |
| O'House (US marketplace for Korean design) | Zipdri Mid-Century Slide Steel Storage Cabinet **US$194** ("coffee stations"); RebornJ White Sliding Door Metal Storage Cabinet **US$215**; YD Mall Slim Sliding Metal Storage Organizer **US$224–256** | none visible | Store JSON [opened] |

Wood and bamboo lookalikes on the same Amazon search [opened]:
- Coffee Bar Station with mesh doors: US$45.99, 4.3★ (57), **200+ bought in past month**.
- Ikee Design 2-tier cabinet with wavy doors: US$46.99, 4.9★ (74), **100+ bought/month**.
- COLLECTIVE HOME mini countertop cabinet: US$49.99, 4.4★ (232).
- Tiita bamboo cabinet with glass doors: US$74.99–106.99, 4.4★ (105).
- Ikee Design cabinet with magnetic door, marketed "For Perfume, Figurines, and Coffee Cups": US$39.55, 4.0★ (69).
- Open mug racks: US$10–38, many with 50–200+ bought/month.

Caveat: Apify fetched the search page from a non-US exit node ("Ships to Seychelles"); the prices shown are Amazon.com USD prices.

Not verified: Walmart (bot wall; snippets only show wooden dust-proof cup cabinets about 13.78 × 7.87 × 10.63 in), Temu and Wayfair (no matching listing found), and TikTok Shop (not checked).

*Takeaway.* The exact metal design sells in the US at **US$86–130 on Amazon with weak velocity**, and at **US$194–256 in the Korean-design premium tier** with no sales evidence. The volume in the category sits in **US$25–50 wood/bamboo cabinets and open racks**.

**Confidence:** medium on the brand and price evidence; low on the trigger's own material, dimensions and knocked-down status (not found).

**Sources:**
- https://www.taobao.com/list/product/wap/yunwu%E6%94%B6%E7%BA%B3.htm [snippet; page blocked by captcha]
- https://www.etmall.com.tw/i/100004036918 [opened]
- https://wiki.smzdm.com/list/kqr74gy/ [opened]
- https://www.taobao.com/list/item/dHlOb3p1ai9hS0kyUC8xclVLekdiQT09.htm [opened]
- https://shopee.tw/*%E4%BA%91%E7%89%A9%E7%94%9F%E6%B4%BB%E5%B0%8F%E5%85%89%E6%94%B6%E7%B4%8D%E6%9F%9C%E5%BB%9A%E6%88%BF%E5%A4%9A%E5%B1%A4%E6%A0%BC%E5%AD%90%E6%94%B6%E7%B4%8D%E6%9F%9C%E8%AA%BF%E5%91%B3%E6%96%99%E5%A4%9A%E5%8A%9F%E8%83%BD%E7%BD%AE%E7%89%A9%E6%9E%B6%E9%98%B2%E5%A1%B5%E6%9F%9C%E5%BB%B7%E4%BB%94%E7%99%BE%E8%B4%A7-i.2527890.19487043021 [snippet]
- https://www.1688.com/chanpin/-D4C6CEEFC9FABBEE.html [opened, no results]
- https://yy-steelstructure.en.made-in-china.com/product/LYXUJnZdCSWH/China-Kitchen-Iron-Rust-Resistant-Space-Saving-Desktop-Storage-Cabinet-with-Sliding-Translucent-Fluted-Door-for-Tea-Bag-Spice-Bottle-Tableware.html [opened]
- https://yy-steelstructure.en.made-in-china.com/product/EpvYJUFPsBhf/China-Iron-Dustproof-Countertop-Storage-Cabinet-Holder-with-Multi-Compartment-Side-Hooks-for-Kitchen-Pantry-Coffee-Accessories.html [opened]
- https://www.1688.com/chanpin/-D7C0C3E6CAD5C4C9B9F120CDC6C0ADC3C5.html [opened]
- https://www.1688.com/chanpin/-D7C0C3E6B7C0B3BECAD5C4C9B9F1.html [opened]
- https://www.1688.com/chanpin/-B7C0B3BEB1ADBCDC20CDC6C0ADC3C5.html [opened]
- https://www.1688.com/chanpin/-BFA7B7C8B1ADCAD5C4C9B9F1.html [opened]
- https://www.amazon.com/dp/B0G38YQGCH [opened]
- https://www.amazon.com/s?k=dustproof+mug+storage+cabinet+countertop [opened]
- https://shop.ohouse.com/products/mid-century-slide-steel-storage-cabinet [opened]
- https://shop.ohouse.com/products/white-sliding-door-metal-storage-cabinet [opened]
- https://shop.ohouse.com/products/slim-sliding-metal-storage-organizer [opened]
- Exchange rates: Alpha Vantage CURRENCY_EXCHANGE_RATE API, 11 Dec 2026

## Q8. Supply: factory prices at 50 / 100 / 300 units

All prices are US$ per piece, FOB or EXW China, as listed on Made-in-China.com in December 2026, unless marked ¥ (1688 domestic list price, lowest variant, per piece). "—" means that quantity is below the listing's MOQ. All Made-in-China pages were [opened].

**(a) Perfume display cabinet or shelf**

| Supplier / product | 50 | 100 | 300 | MOQ | Sample | Logo / customisation | Lead time | Packed |
|---|---|---|---|---|---|---|---|---|
| Eonjoy Plastics (Guangzhou), acrylic perfume cabinet with dust-proof door, wall or desk, no LED | 28.90 | 25.90 | 25.90 (100–499) | 50 | US$10 | customisable | samples 3–15 days; mass 21–40 days | 53×43×35 cm, 2.0 kg |
| Ningbo Paiaopai, miniature perfume cabinet, acrylic with door, LED logo top | — | 99.90 (100–699) | 99.90 | 100 | US$300 | LED-logo MOQ 100; "small batch customization MOQ 50" | — | 60×35×190 cm, 20 kg (tall unit) |
| Shanghai Xutai, enclosed acrylic case with base drawer (cosmetics and perfume) | — | 48.88 | 48.88 | 100 | US$100 | — | "7 days (1–1000 pcs)" | flat-packed, 142×40×40 cm, 15 kg |
| Guangdong Yixing, LED acrylic case with walnut base (single item) | — | 13.50 | 13.50 | 100 | US$13.5 | — | — | — |

Other price points:
- Alibaba, RAY YI LED acrylic perfume stand: US$29–42, MOQ 30, custom logo MOQ 100. [snippet]
- 1688: dust-proof acrylic perfume cabinets ¥39–85 (1 pc); 三层柜门 acrylic cabinet ¥91.99 at MOQ 100. [opened]
- Retail-store fixtures (US$120–1,500) are not consumer products and are excluded.

**(b) Perfume drawer or organizer**

| Supplier / product | 50 | 100 | 300 | MOQ | Sample | Logo / customisation | Lead time | Packed |
|---|---|---|---|---|---|---|---|---|
| Qingdao Flourish, solid pine cologne organizer, 2 drawers, 3 tiers, fully assembled | **36.80** | **34.50** | **32.20** | 50 | — | logo, packaging and colour customisable | customised orders 15–30 days | 40×25×18 cm, 3.2 kg per piece |
| Fujian Hoyee, wooden ladder perfume organizer, 33×23.9×11 cm | — | — | — (9.60 at 500–999) | 500 | US$50 | laser or silkscreen logo | sample 5–7 days; production 45–50 days | — |

The Flourish listing also says: price 30.50 at 500+, supplier rating 5.0 from 48 reviews, HS 4420909090.

Other price points:
- Wenzhou Xybp acrylic perfume organizer: US$5.10–6.60 at MOQ 100; Bravo leather-wrapped organizer: US$8.80–10.50 at MOQ 500 (search cards only).
- Alibaba 3-tier countertop perfume tray: US$6.00 (200–499) / 5.70 / 5.40; custom logo MOQ 1,000. [snippet]
- 1688: wooden perfume chest with drawers ¥45 at MOQ 200; two-tier wood with drawer ¥29 at MOQ 200; acrylic step racks ¥1.9–13. [opened]

**(c) Countertop dust-proof cabinet like the trigger**

| Supplier / product | 50 | 100 | 300 | MOQ | Sample | Notes |
|---|---|---|---|---|---|---|
| Dongguan Yingying, carbon-steel cabinet with sliding fluted door | — | — | **21.29** | 300 | US$29.9 | packed size listed as 40×40×40 cm, 3.0 kg (looks generic) |
| Shandong Feilu, walnut-colour bamboo cabinet with tempered ribbed-glass door | — | **25.90** | 25.90 | 100 | US$35.9 | laser-engraved logo MOQ 100; samples 3–5 working days; ≤50 pcs 7–10 working days (rest of the lead-time text truncated) |
| Ningbo Ezfocus, bamboo cabinet with flip-up acrylic door, 50×28×40 cm | — | 31.36–37.63 | same | 100 | US$376.30 | delivery within 30 days |
| Shenzhen Bogart, dust-proof countertop cup cabinet, 30×30×50 cm | 25.00 | 25.00 | — | 20 | — | "12 days (1–100 pcs)" |

1688 domestic: steel sliding-door ¥125–129; bamboo/wood ¥24–60. [opened]

**(d) LED acrylic display case for blind-box figures or LEGO**

| Supplier / product | 50 | 100 | 300 | MOQ | Sample | Lead time | Notes |
|---|---|---|---|---|---|---|---|
| Eonjoy, clear acrylic case with LED for Pop Mart figures | **7.75** | **7.55** | 7.55 | 20 (US$7.95) | US$100 | mass 21–40 days | — |
| Xiamen F-Orchid, 3-tier LED magnetic stackable case (Funko) | 25.99 (1–99) | 24.99 | 24.99 | 50 | — | sample 7–10 days; production 25–30 days | — |
| Xiamen F-Orchid, 4-tier clear acrylic case with LED, 32×31×30 cm | — | 10.99 | 9.99 | 100 | — | — | — |
| Dongguan DND, 3-tier acrylic figure case, no LED | — | 15.90 | 14.90 (200+) | 100 | US$50 | — | — |

Other price points:
- Alibaba generic LED acrylic box: US$2.80–9.80 at MOQ 100; logo, packaging and graphics MOQ 500 each. [opened, but Alibaba labels this a third-party-generated summary page]
- 1688: "带灯" blind-box boxes ¥5.58–39.9; lighted figure cabinets ¥52–78; glass or steel lighted cabinets ¥292–545. [opened]

**(e) Watch or sunglasses box**

| Supplier / product | 50 | 100 | 300 | MOQ | Sample | Lead time | Notes |
|---|---|---|---|---|---|---|---|
| Dongguan Huishengya, wooden watch box with 5/6/8/12/18 slots (12-slot is 85×215×375 mm) | **21.60** | **21.60** | 21.60 | 2 (US$23.60 for 2–49) | — | in stock 5–15 days; otherwise 15–30 days after sample approval | 15.50 at 500+; rating 5.0 from 340 reviews; US$190,000+ transactions in 6 months |
| Xiamen Le Young, 6-slot PU watch box | — | — | 2.96–5.84 | 300 | US$50 | 25 working days | emboss or hot-stamp logo |
| Dongguan DianYa, 4-slot handmade wooden watch box | 15–45 | — | — | 50 | US$200 | — | — |
| Dongguan Bravo, 8-slot sunglasses box (MDF + PU, acrylic window) | — | — | — | 500 (12.50–14.50) | US$500 (refundable) | sample 15–20 days; production 50–60 days | — |

1688: six-slot leather watch box ¥14; multi-slot windowed leather boxes ¥11.6–16.5. [opened]

**Private label and packaging, summarised.** Logo MOQs run 100 (Feilu, RAY YI, Paiaopai LED logo) to 500–1,000 (Alibaba LED box, perfume tray). Custom packaging typically needs 200–500 pieces. Samples cost US$10–500; most are US$30–100.

**Mould cost for a custom design: not found.** I checked supplier FAQs on about 25 product pages. Acrylic and bamboo items are laser-cut, bonded or CNC-made, and suppliers quote prototyping in 3–5 days (Eonjoy) with no tooling line. Injection or stamping tooling prices were not listed anywhere I looked.

**Quality risks (thin evidence; see the search note at the end):**
- Eonjoy says it uses bubble wrap, carton and a wooden case, and requires photos or video **within 3 days** to replace damaged goods.
- The MOZIMABOX metal cabinet has **18% 1–2★ ratings**.
- A JD buyer of a wood/acrylic cup cabinet (喻品 ZW273, ¥169) complained of **difficult assembly** and a narrow top tier.
- ETMall's cross-border rules for a 云物生活 cart say sea freight can leave "slight collision marks", which they do not treat as defects.
- Acrylic panels are thin: 3 mm (Paiaopai) and 4 mm (Zhanyue), so scratches and cracks are a real risk (my inference from the thickness).
- Many listings carry **placeholder or contradictory carton data** (10×10×10 cm, 40×40×40 cm, Zhanyue "pre-assembled" but packed smaller than the product). Cartons must be checked on a sample.

**Confidence:** high that these listed prices exist as of December 2026. Medium that they would hold in a real quote: listings are indicative, may exclude logo and packaging, and are ex-works.

**Sources:**
- https://eonjoyplastics.en.made-in-china.com/product/tpWReQPERXhG/China-Perfume-Cabinet-Acrylic-Display-Case-with-Door-Wall-Mounted-for-Sunglass.html [opened]
- https://nbpopdisplay.en.made-in-china.com/product/yOLAEwIjfCaR/China-Miniature-Perfume-Cabinet-Acrylic-Display-Case-with-Door-Wall-Mounted-for-Mini-Funko-Pop-Figures-Sunglass-Retial-Store-Display-Shelves.html [opened]
- https://xutaishiye.en.made-in-china.com/product/NtiRcOBUnZrf/China-Enclosed-Shelves-Base-Drawer-Acrylic-Display-Case-for-Cosmetics-and-Perfume.html [opened]
- https://yxacrylic169.en.made-in-china.com/product/zJRpDlKMRntL/China-LED-Acrylic-Display-Case-with-Black-Walnut-Base-for-Collectibles.html [opened]
- https://sdflourish.en.made-in-china.com/product/MwxGtQLcvdap/China-Real-Pine-Wood-Cologne-Organizer-for-Men-2-Drawer-Anti-Tip-3-Tier-Perfume-Stand-for-Large-Bottles-Fully-Assembled-Dresser-Valet-Tray-Luxury-Elegant-Gift-for.html [opened]
- https://hoyeehousehold.en.made-in-china.com/product/kxypiVQwnFcg/China-Wooden-Perfume-Organizer-for-Dresser.html [opened]
- https://feilufurniture.en.made-in-china.com/product/iaErSOzdhBRt/China-Walnut-Bamboo-Desktop-Storage-Cabinet-with-Glass-Door.html [opened]
- https://ezfocus2.en.made-in-china.com/product/gOpafxqAIctk/China-Kitchen-Cabinets-Countertop-with-Doors-Bl27799.html [opened]
- https://bokarstar.en.made-in-china.com/product/qPDUjbAJsxhg/China-Capsules-Beverage-Countertop-Storage-Rack-Dustproof-Desktop-Sideboard-Cabinet-Water-Cups.html [opened]
- https://eonjoyplastics.en.made-in-china.com/product/qamUZReAsIph/China-Clear-Acrylic-Display-Case-with-LED-for-Mart-Figures.html [opened]
- https://forchidgroup.en.made-in-china.com/product/RpXUAMlOEBVS/China-3-Tier-LED-Magnetic-Stackable-Acrylic-Display-Case-for-Funko-Pop.html [opened]
- https://forchidgroup.en.made-in-china.com/product/yukUcisdkJhN/China-4-Tier-Clear-Acrylic-Display-Case-with-LED-Light.html [opened]
- https://dnddisplay.en.made-in-china.com/product/PLRUMxNdCYVj/China-Three-Tier-Transparent-Acrylic-Figure-Display-Case.html [opened]
- https://watch168.en.made-in-china.com/product/ILurmhDOYpWV/China-New-Design-Popular-5-6-8-12-18-Watch-Decoration-Gift-Packaging-Box-Dustproof-Portable-Wooden-Watch-Box.html [opened]
- https://xmleather.en.made-in-china.com/product/mEPUNvbJJuWe/China-PU-Leather-Case-Organizer-Wooden-Storage-Display-Men-s-Women-s-Gift-Business-6-Slots-Watch-Box.html [opened]
- https://dianya518.en.made-in-china.com/product/NabYCnhynKUL/China-Luxury-Handmade-Wooden-Watch-Box-with-4-Slots-Premium-Multi-Watch-Storage-Case-Organizer-for-Collectors-and-Brands.html [opened]
- https://bravopack.en.made-in-china.com/product/rfApJlqOVYIi/China-Stylish-Sunglasses-Organizer-with-Transparent-Acrylic-Display-Window.html [opened]
- https://www.alibaba.com/product-introduction/Acrylic-LED-Display-Case-Custom-Made_1600357956370.html [opened; third-party summary]
- https://www.alibaba.com/product-introduction/RAY-YI-Custom-Counter-Top-Display_1601215337251.html [snippet]
- https://www.alibaba.com/product-introduction/3-Tier-Countertop-Perfume-Tray-and_1601009905172.html [snippet]
- 1688 pages [opened]: https://www.1688.com/chanpin/-CFE3CBAECAD5C4C9BAD0.html ; https://www.1688.com/chanpin/-CFE3CBAED5B9CABEB9F1.html ; https://www.1688.com/chanpin/-CFE3CBAECAD5C4C9B9F120D1C7BFCBC1A6.html ; https://www.1688.com/chanpin/-C3A4BAD0D5B9CABEBAD020B4F8B5C6.html ; https://www.1688.com/chanpin/-CAD6B0ECD5B9CABEB9F120B7A2B9E2.html ; https://www.1688.com/chanpin/-CAD6B1EDCAD5C4C9BAD0.html
- https://item.jd.com/product/MevWdVKu7sbXzZPbAd4oHQ.html [opened]

## Q7 (supply side). Which hero products Chinese suppliers offer knocked-down, with carton data

**Answer**

| Product | Assembled size | Packed carton, gross weight | Packed volume as % of assembled | Knocked-down? |
|---|---|---|---|---|
| Feilu bamboo desktop cabinet, glass door (US$25.90) | 50×30×55 cm (82.5 L) | **55×35×14 cm (27.0 L), 4.8 kg** | **33%** | Yes: hardware, tools and English illustrated instructions included [opened] |
| F-Orchid 3-tier LED magnetic stackable acrylic case (US$24.99–25.99) | 30.0×17.5×23.0 cm (12.1 L) | **31×14×8 cm (3.5 L), 3.12 lb** | **29%** | Implied by the dimensions (magnetic panels) [opened] |
| Paiaopai swing-door acrylic blind-box case, 15 cm cube (US$1.00, MOQ 100 sets) | 15×15×15 cm | 20×20×20 cm, 0.6 kg (listing value) | — | Yes: "Detachable Glue-Free", "Flat-Pack Shipping Design", tool-free in about 5 min [opened] |
| Xutai enclosed acrylic cosmetics/perfume case | not stated | "Flat Packing", 142×40×40 cm, 15 kg | — | Yes [opened] |
| Qingdao Flourish pine cologne organizer | 36.8×23.5×11.4 cm (9.9 L) | 40×25×18 cm (18 L), 3.2 kg | 183% | No: ships fully assembled [opened] |
| Ezfocus bamboo/acrylic counter cabinet | 50×28×40 cm (56 L) | 51×29×41 cm (60.6 L), 2.0 kg | ~108% | No: ships assembled [opened] |
| Eonjoy acrylic perfume cabinet with door | not stated | 53×43×35 cm, 2.0 kg | — | Unclear [opened] |
| Metal sliding-door cabinets (US examples) | — | — | — | Mostly not: MOZIMABOX "No Assembly"; O'House RebornJ "mostly assembled"; O'House YD Mall "assembly required". Yingying's 40×40×40 cm carton looks generic [opened] |
| Watch boxes | rigid, small | Le Young 6-slot 19.5×16×8 cm, 0.5 kg; DianYa 4-slot 28×14×11 cm, 1.0 kg | — | No, but the cartons are already small [opened] |

**Illustrative dimensional weight.** This assumes the common 139 in³/lb divisor; the 2026 carrier rules were not verified here and are left for the logistics researcher.
- Feilu knocked-down carton: 21.7×13.8×5.5 in = 1,644 in³ → 11.8 lb dimensional vs 10.6 lb actual.
- The same cabinet boxed assembled (about 52×32×57 cm): about 41.6 lb dimensional.
- Knocking down therefore cuts billable weight by about 70% for countertop cabinets.

**Implication.**
- Bamboo or wood cabinets and magnetic or snap-fit acrylic cases are already sold knocked-down.
- Bonded acrylic perfume cabinets and metal sliding-door cabinets usually ship assembled. Making them knocked-down would need a modified design (screw or magnet joints) and a sample to verify.

**Confidence:** medium. Supplier carton fields are often placeholders, so these must be checked on samples.

**Search note.** The shared web-search budget ran out partway through this run, so I did not do further complaint mining (Amazon reviews, QC-firm defect rates) or Temu, Wayfair or Walmart pricing. A follow-up run could fill those gaps.
