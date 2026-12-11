# 06 - Digital and NFC substitution

Research date: 11 December 2026. Angle 6 of the acrylic / LED / NFC / metal business card market study.

## Question

Are physical business cards being replaced by digital and NFC cards in the US and Canada? Is "premium physical card + NFC" a better niche for a small Shopify-type store than LED light-up novelty cards? Sub-questions:

1. What do 2023-2026 surveys say about paper vs digital card use?
2. How big are the NFC / digital card companies (Popl, Linq, Blinq, HiHello, V1CE, Mobilo, Dot, Wave and others), what do they charge, and where are they heading?
3. What do NFC chips and finished NFC cards (PVC, metal, acrylic) cost from Chinese suppliers?
4. Does a reseller need its own profile software, or can a card just store a URL? What do white-label platforms charge?
5. What goes wrong with NFC cards (phone compatibility, metal, chip failure, subscription lock-in)?
6. Is there evidence that LED cards are gaining or losing attention relative to NFC?

## Method

- Tools: WebSearch (about 35 queries), WebFetch, and the Apify web-fetch tool for pages that blocked WebFetch (shop.blinq.me, G2, RankHero). One PDF (Ipsos) was downloaded and converted with pdftotext.
- Access labels used below: **fetched** = page opened and read; **snippet** = only a search-result summary was seen; **computed** = my own arithmetic, formula shown.
- Source quality labels: **[survey]** independent or named-sample survey; **[vendor]** company marketing or a vendor-run survey; **[press]** news/funding coverage; **[aggregator]** third-party data sites (CB Insights, Latka, RankHero, etc.); **[weak]** SEO content, press-release "market research", or unsourced.

### Pages opened (fetched)

| Page | Result |
|---|---|
| Ipsos GB "Death of the Business Card?" PDF, Feb 2024 | OK (via pdftotext) |
| Ipsos/MOO US poll press release, Oct 2012 (ipsos.com/en-us/node/130781) | OK (old) |
| Vistaprint "the importance of business cards" (2025 survey) | OK |
| Vistaprint 2026 business card trends | OK |
| Vistaprint help centre article 179388220885 (NFC retired) | OK |
| ContentGrip write-up of Adobe Express card survey | OK |
| TechCrunch: Blinq Series A (May 2025) | OK |
| TechCrunch: Linq Series A (Feb 2026) | OK |
| TechCrunch: Popl $2.7M sales (Apr 2021) | OK (old) |
| Popl pricing page | OK (no public prices) |
| Popl blog "Why physical NFC tap-to-share cards are not as seamless..." (Apr 2026) | OK |
| Trustpilot Popl page 8 | OK |
| Blinq pricing page | OK |
| shop.blinq.me custom NFC card (via Apify) | OK |
| V1CE contactless-business-card page and Original Firm Set product page | OK |
| Mobilo pricing page, Mobilo seed-funding post | OK |
| Wave Connect pricing page; Wave "are business cards still relevant" blog | OK |
| HiHello pricing page | OK |
| Tapni pricing page | OK |
| QRCodeChimp white-label page and pricing page | OK |
| G2 Swft Connect pricing page (via Apify) | OK |
| Apple developer doc "Adding support for background tag reading" (JSON) | OK |
| MyMetalBusinessCard blog on metal NFC engineering | OK |
| Alibaba: RZX NTAG215 PVC card; NFC metal card blank; luxury metal NFC/RFID card; two LED acrylic card listings | OK |
| GoToTags NTAG215 PVC card | OK |
| Yahoo Finance: Cimpress Q2 FY2026 call highlights | OK |
| Motley Fool: Cimpress Q4 FY2025 | OK |
| RankHero keyword pages: nfc business card(s), metal business cards, digital business card (via Apify) | OK |

### Pages that failed

| Page | Failure |
|---|---|
| Google Trends API and explore page (WebFetch, Apify web-fetch, Apify screenshot) | 502 / request failed. No Google Trends data in this note. |
| Amazon search "led light up business card" (Apify) | 503 bot block |
| ovou.com/pages/pricing | 404 |
| linqapp.com home | Loaded, but only the new messaging product; no card products |
| dotcards.net home | Truncated, no prices |
| Staples NFC digital business cards | 403 |
| Nasdaq Cimpress Q4 FY2026 highlights | Timed out (used snippet) |
| V1CE help article on trial cards stopping | 404 (used snippet) |
| Apple Community thread 254197383 | Redirected to support.apple.com (used snippet) |
| G2 (direct WebFetch), RankHero (direct WebFetch) | 403 (worked through Apify) |
| GoToTags printed NTAG213 card page | 404 |
| RankHero pages for "led business card(s)", "acrylic business card(s)" | 404 (keyword not in their database) |
| ASI Central Cimpress FY2025 article | Loaded but did not mention business cards |

---

## Findings

### 1. Paper vs digital: surveys 2023-2026

| Source | Market, sample, date | Key numbers | Access | Quality |
|---|---|---|---|---|
| Vistaprint 2025 survey ([link](https://vistaprint.com/hub/the-importance-of-business-cards)) | US, 800 working professionals **who use business cards**; page dated 25 Sep 2026 | 78% still hand out cards at least occasionally; just over half weekly; 30% use both physical and digital; 36% of cards carry a QR code; NFC adoption 14% overall, about double that among Gen Z; 41% say premium materials matter; 45% say affordability is the top ordering priority | fetched | [vendor] survey by the largest card printer; sample excludes non-users |
| Ipsos GB omnibus ([PDF](https://www.ipsos.com/sites/default/files/ct/news/documents/2024-02/ipsos-omnibus-poll-the-death-of-the-business-card-february-2024.pdf)) | Great Britain, 1,089 adults 16-75, 26-29 Jan 2024 | Only 23% have **ever** given out a physical business card (32% of 55-75s, 15% of 16-34s). Of those who have, 52% last did so more than 4 years ago; 23% of adults did so in the last 12 months (base 276). Of lapsed/non-users, 71% "have no need for them" and only 4% say they use a digital card instead. Of users, 21% likely to still use physical cards in 2 years, but 47% among 16-34s. 20% of all adults interested in digital cards (37% of 16-34s) | fetched | [survey] independent omnibus, but UK not US/Canada |
| Adobe Express survey, reported by ContentGrip ([link](https://contentgrip.com/adobe-business-card-survey/)) | Country not stated; ~1,000 respondents (790 consumers, 210 business owners); article 22 Dec 2025 | 62% of consumers more likely to do business with someone who hands them a physical card; 70% say a card exchange feels personal vs 45% for LinkedIn; 61% recall details better from a paper card; 38% of Gen Z prefer traditional cards; only 21% of business owners value tech features such as QR/NFC | fetched | [vendor] Adobe sells card design tools |
| Ipsos/MOO US poll ([link](https://www.ipsos.com/en-us/node/130781)) | US, 1,007 adults, Jul-Aug 2012 | 23% of Americans and 37% of small business owners had used a digital card app; only 3-5% said cards are how they typically network | fetched | [survey] **2012, outdated**, baseline only |
| Wave Connect stats blog ([link](https://wavecnct.com/blogs/are-business-cards-still-relevant)) | Feb 2026 | "88% of cards thrown away within a week", "37% of small businesses adopted digital cards": **no source given** for either | fetched | [weak][vendor] do not use these numbers |

No Canadian-specific business card survey was found (see gaps).

**Reading:** The Ipsos GB data and the Vistaprint US data are not in conflict: a minority of all adults ever use cards, but the people who do (sales, real estate, trades, small business owners) still use them often. Digital/NFC is an add-on for that group (14% NFC in Vistaprint's card-user sample), not a full replacement. The decline is slow, not a collapse.

### 2. Hard sales signal: Vistaprint's business card category

| Period | Business cards & stationery, Vista segment of Cimpress | Source | Access |
|---|---|---|---|
| Q4 FY2025 (Apr-Jun 2025) | -6% constant currency; "legacy categories like business cards declined" | [Motley Fool, 31 Jul 2025](https://www.fool.com/data-news/2025/07/31/cimpress-cmpr-q4-revenue-rises-4/) | fetched [press] |
| Q3 FY2025 | -3%, tied to weaker US organic search order volume | Cimpress IR document ([link](https://ir.cimpress.com/static-files/6ea62fb7-cce3-4afc-bb68-fce3075a0ac4)) | snippet |
| Q2 FY2026 (Oct-Dec 2025) | -1% y/y, "consistent with Q1" and better than prior-year "decay rate" | [Yahoo Finance, 29 Jan 2026](https://finance.yahoo.com/news/cimpress-q2-earnings-call-highlights-171156716.html) | fetched [press] |
| Q4 FY2026 (Apr-Jun 2026) | "flat year over year" | [Nasdaq](https://www.nasdaq.com/articles/cimpress-q4-earnings-call-highlights) | snippet (fetch timed out) |

Vistaprint also **retired its NFC business cards**: "We've retired Near-Field Communication (NFC) business cards" ([Vistaprint help centre, last updated 12 Nov 2026](https://www.vistaprint.com/customer-care/help-center/179388220885), fetched). No reason is given. Existing VistaConnect pages remain editable. A competitor blog put Vistaprint's NFC card at $32.99+ with a VistaConnect page capped at 100 scans/month ([Wave Connect](https://wavecnct.com/blogs/vistaprint-vs-wave-nfc-business-cards), snippet, [vendor]).

Vistaprint's 2026 trend list (Metal-Industrial, Holographic, Window Pane clear/frosted plastic, etc.) mentions metal and clear plastic but **neither NFC nor LED** ([Vistaprint, 20 Oct 2025](https://www.vistaprint.com/hub/business-card-trends), fetched).

**Reading:** The biggest US card printer sees paper cards as a slowly shrinking legacy line (decline easing to about 0% by mid-2026) and dropped NFC cards entirely. That points to premium materials (metal, clear plastic) as the growth area, with NFC as a feature that the biggest printer did not find worth keeping.

### 3. NFC / digital card companies

| Company | Funding / scale | Direction | Source | Access |
|---|---|---|---|---|
| Blinq (Australia, US-heavy) | US$25M Series A, May 2025 (Touring Capital, HubSpot Ventures, Blackbird, Square Peg). 2.5M+ users, about 500,000 companies, **US = 80% of customers**, 67 staff. Revenue not disclosed | Per-seat SaaS for teams; free profile + one-time NFC cards | [TechCrunch, 6 May 2025](https://techcrunch.com/2025/05/06/blinq-grabs-25m-series-a-for-its-digital-business-card-platform) | fetched [press] |
| Popl (US) | 2021: $2.7M total sales, "over 700,000 units", subscription ARR $450k+, Pro at $4.99/mo. Total funding about $2-5M per aggregators | Rebranded May 2025 as an in-person **lead capture** platform (badge scanning, CRM sync); pricing now quote-only, "no per-user, per-seat" fees | [TechCrunch, 19 Apr 2021](https://techcrunch.com/2021/04/19/popl-tops-2-7m-in-sales-for-its-technology-that-replaces-business-cards) (fetched, **2021, old**); [rebrand release, 1 May 2025](https://markets.financialcontent.com/stocks/article/getnews-2025-5-1-popl-rebrands-as-the-all-in-one-platform-for-in-person-lead-capture-and-engagement) (snippet); [Popl pricing](https://popl.co/pages/pricing) (fetched) | mixed |
| Linq (Birmingham, AL) | $2.5M seed 2021; $20M Series A Feb 2026 | Started as a "digital business card that doubled as a lead capture tool", then "pivoted a few times"; now an iMessage/RCS business messaging API. Home page no longer shows cards | [TechCrunch, 2 Feb 2026](https://techcrunch.com/2026/02/02/linq-raises-20m-to-enable-ai-assistants-to-live-within-messaging-apps); [linqapp.com](https://linqapp.com/) | fetched [press] |
| HiHello | $2.5M seed 2019, $7.5M Series A Jul 2021; about $10M total | Team SaaS; no newer funding found | [HiHello Series A release](https://markets.financialcontent.com/stocks/article/newswire-2021-7-29-hihello-raises-75-million-in-series-a-funding-to-scale-its-digital-business-card-platform) | snippet [press], **2021** |
| Mobilo (NY) | $4.1M seed (Deepwork Capital, TMT Investments). Claims "1M+ cards and 25k+ team activations" | Enterprise lead capture | [Mobilo post](https://www.mobilocard.com/post/mobilo-secures-4-1m-in-seed-funding-set-to-revolutionize-business-networking) (page dated 28 Jul 2025; other sources date the round to 2023) | fetched [vendor] |
| V1CE (UK) | Claims 510,000+ members in 43 countries; Trustpilot 4.4 from 1,098 reviews. Latka estimates $2.2M 2025 revenue, no VC | One-time premium cards, free profile, optional $65/mo upsell; offers white-label/reseller | [V1CE page](https://v1ce.co/contactless-business-card) (fetched [vendor]); [Latka](https://getlatka.com/companies/v1ce.co) (snippet [aggregator][weak]) | mixed |
| OVOU (Canada) | Latka: about $1.1M 2025 revenue, 10 staff, bootstrapped | Cards + teams | [Latka](https://getlatka.com/companies/ovou.com) | snippet [aggregator][weak] |
| Wave Connect | Claims 1,830,962 shares, 170+ countries | Free + team SaaS | [Wave pricing](https://wavecnct.com/pages/pricing) | fetched [vendor] |

G2 review counts seen on 11 Dec 2026 (rough proxy for business user base): Blinq 10,411; Popl 6,981; HiHello 1,369 ([G2](https://www.g2.com/products/swft-connect-digital-business-card/pricing), fetched via Apify, [aggregator]).

Paid "market size" reports for "NFC business cards" range from about US$20M to US$1.6B for 2025 with 8-18% CAGR ([marketresearch.com and others](https://marketresearch.com/APO-Research-Inc-v4273/NFC-Business-Card-Research-40163837), snippet, [weak] press-release market research). The spread is too wide to use.

**Reading:** The well-funded players make money from **team software** (per-seat SaaS, lead capture, CRM sync), not from the card. Two early NFC-card companies (Popl, Linq) moved away from the card itself, and Vistaprint dropped NFC cards. A store that only sells NFC hardware is competing in the part of the market that the leaders treat as a low-margin entry product.

### 4. Retail prices of NFC cards and software (US/Canada, Dec 2026)

| Seller | Card prices (one-time) | Software | Source | Access |
|---|---|---|---|---|
| Blinq | Essentials (Blinq design): Classic PVC $24.99, Eco wood $29.99, Metal $49.99. **Custom Classic (your logo, UV-printed PVC) $59.99**, "Made in USA", made in 48 h, US delivery 5-10 business days. Bulk: 10% off 20-49, 15% off 50-99, 20% off 100-199, 25% off 200+. Free US shipping over $30 | Free profile (2 cards); Premium $9.99/mo or $7.33/mo yearly; Pro $22.49/mo or $16.58/mo yearly; Business $6.99/card/mo or $4.99/card/mo yearly (min 5) | [shop.blinq.me](https://shop.blinq.me/products/custom-nfc-card); [blinq.me/pricing](https://blinq.me/pricing) | fetched |
| V1CE | The Original C$114, Bamboo C$158, **Metal C$209** (11 colours), 24K Gold C$630; designer-made, lifetime replacement | Free for life; optional Client Capture OS $65/mo | [V1CE product page](https://v1ce.co/product/original-firm-set) | fetched |
| Mobilo | List prices: branded NFC $19.99, custom classic $39.00, wood $59.00, **metal $139.00**. Running promo at 75% off ($5 / $10 / $15 / $20); a second listing shows $9.50 / $19.50 / $29.50 / $69.50 | Pro $3/mo; Teams $4/mo; Business $5/mo (yearly) | [Mobilo pricing](https://www.mobilocard.com/pricing) | fetched |
| Tapni | Card $29.90 one-time (standard/bamboo/metal) | Business $59.90/user/year incl. a card | [Tapni pricing](https://tapni.com/pricing) | fetched (page shows "$2990"; decimal inferred) |
| Dot | dot.card $30, dot.metal $50 (per a competitor's comparison, "verified Feb 2026") | dot.Profile+ subscription; first year on annual plan $108 per Dot help centre | [Wave vs Dot](https://wavecnct.com/blogs/wave-vs-dot); [Dot help](https://intercom.help/dotcardshelp/en/articles/12795488-dot-profile-and-dot-profile) | snippet [vendor] |
| Wave Connect | Card prices not on pricing page | Free; Pro $7/mo yearly; Teams $5/user/mo (min 3) | [Wave pricing](https://wavecnct.com/pages/pricing) | fetched |
| HiHello | No card price listed; NFC programming only on paid plans | Professional $8/mo ($6 yearly); Business $6/user/mo ($5 yearly) | [HiHello pricing](https://www.hihello.com/pricing) | fetched |
| Swft Connect | Cards from GBP 50 one-time | Personal free; Pro $9.99/mo; Business from $69/mo flat per team band | [G2](https://www.g2.com/products/swft-connect-digital-business-card/pricing) | fetched via Apify |

**Reading:** One-time card prices cluster at **$25-60 for PVC** and **$50-140 for metal** in the US (C$209 at V1CE), and almost every brand now gives the basic profile away free. Price pressure is visible (Mobilo selling cards at 75% off). A new store selling custom NFC cards competes with Blinq's US-made custom card at $59.99, delivered in 7-13 business days (Blinq's stated US timeline). A China drop-ship model would need to match that delivery time to compete.

### 5. Supplier costs: NFC chips and finished cards (China, listing prices)

All are Alibaba listing prices seen on 11 Dec 2026 (USD per piece, FOB/EXW unless stated, excluding shipping, duty, tariffs, design, encoding). Real quotes may differ.

| Item | Price per piece | Quantity basis | Source | Access |
|---|---|---|---|---|
| Printed PVC NFC card, NTAG215 (RZX) | $0.24 / $0.20 / $0.19 / $0.18 | 1,000-4,999 / 5,000-9,999 / 10,000-49,999 / 50,000+; logo customisation MOQ 100 | [Alibaba](https://www.alibaba.com/product-introduction/Custom-Printing-Plastic-PVC-Contactless-NFC_1601255499766.html) | fetched |
| Printed PVC NFC card, 213/215/216 (YTS) | $0.50 / $0.30 / $0.25 / $0.18 | 200-499 / 500-999 / 1,000-4,999 / 5,000+ | [Alibaba](https://www.alibaba.com/product-introduction/YTS-Custom-Logo-Printed-Rfid-13_10000016702095.html) | snippet |
| Black matte PVC NFC card | $0.50 / $0.45 | 200-999 / 1,000-9,999 | [Alibaba](https://www.alibaba.com/product-introduction/Customized-Black-Matte-PVC-RFID-NFC_1600337171476.html) | snippet |
| Blank NTAG215 PVC card, US distributor (made in China) | $0.48 / $0.35 / $0.33 / $0.27 | 10 / 100 / 1,000 / 10,000 | [GoToTags](https://store.gototags.com/nfc-pvc-card-ntag215/) | fetched |
| NTAG216 wet inlay (antenna + chip, no card) | about $0.365 / $0.325 | 50 / 5,000 units | Future Electronics (via search) | snippet |
| NTAG213 labels, low-cost Alibaba range | $0.09-0.40 (some from $0.05); mould fees $50-200 possible | MOQ 100 | [Alibaba price comparison](https://www.alibaba.com/price-comparison/nfc-chip-maker) | snippet [weak] |
| Metal NFC/RFID card (chip options incl. NTAG215) | $4.88 / $3.99 | 100-499 / 500+; custom MOQ 100 | [Alibaba](https://www.alibaba.com/product-introduction/Custom-Luxury-Metal-Business-and-Premium_1601399957070.html) | fetched |
| Stainless steel NFC card blank | $0.30-2.50 range, no tiers; chip model not stated | MOQ 100; custom MOQ 1,000 | [Alibaba](https://www.alibaba.com/product-introduction/NFC-Metal-Business-Card-Blank-Custom_1601005963987.html) | fetched |
| Brushed stainless NFC card (another listing) | $4.80-8.50 | MOQ 500 | Alibaba (search result) | snippet |
| LED acrylic card, no NFC | $1.50 / $1.30 / $0.80 | 100-999 / 1,000-9,999 / 10,000+ | [Alibaba](https://www.alibaba.com/product-introduction/7-NEW-Luxury-Colorful-Printing-LED_1600918389314.html) | fetched |
| LED acrylic card, laser-engraved, touch control, no NFC | $1.20 / $1.00 / $0.80 | 1-99 / 100-499 / 500+; logo MOQ 200 | [Alibaba](https://www.alibaba.com/product-introduction/Business-Card-Custom-Print-LOGO-Acrylic_1600797657957.html) | fetched |

No bare NTAG213/215/216 chip price from NXP or a distributor was found; chips are sold on wafers/inlays. No clear-acrylic NFC card listing with a price was found, and no listing combining LED + NFC was found.

Computed margin room (before shipping, duty, tariff, packaging, payment fees, ads, returns):

| Comparison | Formula | Result | Access |
|---|---|---|---|
| Custom PVC NFC | Blinq Custom Classic $59.99 / Alibaba RZX $0.24 | about 250x | computed |
| Ready-made PVC NFC | Blinq Classic $24.99 / $0.24 | about 104x | computed |
| Metal NFC | Blinq Metal $49.99 / Alibaba metal $4.88 | about 10x | computed |
| Metal NFC, premium brand | V1CE Metal C$209 vs Alibaba $4.88 | gap of roughly 30x after CAD conversion (not converted precisely) | computed |

The card is not the cost problem. Customer acquisition is: RankHero shows cost-per-click estimates of $2.00 for "nfc business card" and $3.88 for "metal business cards" and "digital business card" ([RankHero](https://www.rankhero.com/keywords/nfc-business-card), fetched via Apify, [aggregator][weak], an Etsy-focused SEO tool).

### 6. Does a reseller need its own profile software?

**Technically no.** Apple's developer documentation says background tag reading is supported on "iPhone XS and later", and the system reads only an NDEF **URI record** (`https://`, `tel:`, `mailto:`, `sms:` and a few others). If there are several URI records, "the system uses the first one". Custom URL schemes are not supported ([Apple Developer, Core NFC](https://developer.apple.com/tutorials/data/documentation/corenfc/adding-support-for-background-tag-reading.json), fetched). So:

- A card can store **any URL**: the customer's website, LinkedIn, a Linktree, or a hosted `.vcf` file. A raw vCard record on the chip will not open on iPhone in background mode. Android can handle a `text/vcard` MIME record and offers to add the contact ([Android NFC basics](https://developer.android.com/develop/connectivity/nfc/nfc) via search snippet; Apple Community user report that a URL pointing at a hosted vCard opens Contacts, snippet, 2022).
- Practical design for a store: encode a short redirect URL on a domain the store controls (for example `store-domain/c/12345`) and point it at whatever the customer wants. This keeps cards editable without the store building a profile app. The risk is that the store must keep that domain and redirect running for the life of the cards. (My inference from the Apple rule above; not tested.)
- Blinq, Wave, HiHello, Swft Connect and Mobilo all offer free profiles, so a customer can also link a card to a free third-party profile. Blinq says its cards include "two free Blinq profiles" and "No paid subscription is needed for basic sharing" ([shop.blinq.me](https://shop.blinq.me/products/custom-nfc-card), fetched).

**White-label options and fees:**

| Platform | Fee | What you get | Lock-in note | Source | Access |
|---|---|---|---|---|---|
| Swft Connect White Label | $189/mo monthly, or from $99/mo billed yearly; $499 setup waived; usage fees on wallet passes, CRM, AI above allowance | Platform on your domain and brand, unlimited client companies and end users, reseller rights, "keep 100% of what you bill", wholesale NFC card ordering | Platform-dependent | [G2](https://www.g2.com/products/swft-connect-digital-business-card/pricing) | fetched via Apify |
| QRCodeChimp reseller | Option 1: customers pay a subscription you set; QRCodeChimp takes a "small renewal fee" (amount not stated). Option 2: you bill one-time, but "must keep an active Ultima plan so profiles stay live". Ultima = $49.99/mo or $34.99/mo yearly for 90 cards. White-label domain not included at Ultima level | Profiles under your brand | If the reseller stops paying, customer profiles go dark | [white-label](https://www.qrcodechimp.com/white-label) (updated 25 Aug 2025); [pricing](https://www.qrcodechimp.com/pricing) | fetched |
| V1CE, NFC Tagify | White-label/reseller programmes exist; no public prices | - | - | [V1CE help](https://intercom.help/v1ce/en/articles/13893844-do-you-offer-white-labelling-or-a-reseller-programme); [NFC Tagify](https://nfctagify.com/pages/partners-resellers) | snippet |

Computed software cost per customer:

| Option | Formula | Result | Access |
|---|---|---|---|
| Swft White Label, yearly | $99 x 12 = $1,188/yr; at 100 customers $1,188 / 100 | $11.88 per customer per year (plus usage fees) | computed |
| Swft White Label, monthly | $189 x 12 | $2,268/yr | computed |
| QRCodeChimp Ultima, yearly | $34.99 x 12 = $419.88 / 90 cards | about $4.67 per card-profile per year | computed |
| Blinq Business (for comparison, a direct team plan) | $4.99 x 12 | $59.88 per card per year | computed |
| Own redirect on the store's domain | hosting already paid for the Shopify store | about $0 extra per card | computed (estimate, assumes Shopify URL redirects or a simple redirect service) |

### 7. Problems with NFC cards

| Problem | Evidence | Source | Access |
|---|---|---|---|
| Older iPhones and paused reading | iPhone 7, 8 and X need Control Center "NFC Tag Reader"; iPhone pauses tag reading when the camera is open, Apple Pay is in use, airplane mode is on, or the phone has not been unlocked since restart | [Blinq FAQ](https://shop.blinq.me/products/custom-nfc-card); [Apple Developer](https://developer.apple.com/tutorials/data/documentation/corenfc/adding-support-for-background-tag-reading.json) | fetched |
| Android NFC off, wrong tap spot, thick cases | Android needs NFC switched on and the phone unlocked; reader position differs by model (top of iPhone, middle of most Android); thick cases or metal plates block the tap | [Blinq FAQ](https://shop.blinq.me/products/custom-nfc-card) | fetched [vendor] |
| Recipients don't understand tapping | G2 reviewer (Aug 2026): some clients, "especially older ones", don't understand NFC; "the QR code on the back always saves the day". Another G2 reviewer: the physical card is "quite pricey for what it is" | [G2 Swft Connect reviews](https://www.g2.com/products/swft-connect-digital-business-card/pricing) | fetched |
| Even a NFC-card pioneer argues against NFC | Popl blog (16 Apr 2026): phones may lack NFC or have it off, awkward tapping, one profile per card, no remote use, hardware logistics; recommends QR and software instead | [Popl blog](https://popl.co/blogs/all/why-physical-nfc-tap-to-share-business-cards-are-not-as-seamless-as-they-seem) | fetched [vendor] |
| Metal blocks NFC | Metal is conductive and interferes with the field; antenna, chip placement, spacing and shielding all matter; read range "usually within a couple of inches"; poor designs can be "almost completely blocked". Ferrite/spacer layers are the usual fix | [MyMetalBusinessCard, 12 Jun 2026](https://mymetalbusinesscard.com/blog/metal-nfc-business-cards-design-read/) (fetched [vendor]); [IoT For All on ferrite](https://www.iotforall.com/nfc-metallic-interference-ferrite-solutions) (snippet) | mixed |
| Chips not working / unreliable taps | Trustpilot reviews of Popl include "Product is not functional" and a tap that works "approximately 1/2 the time" | [Trustpilot Popl](https://www.trustpilot.com/review/popl.co?page=8) (4.2/5 from 988 reviews) | snippet for the quotes; page 8 fetched shows 2023 billing complaints. **2023, older** |
| Subscription lock-in | Popl reviewer (Apr 2023): charged "$77 for their yearly subscription 2 weeks later" after discarding the card. V1CE help: free "Subscription-Trial" cards stop working when the trial ends or is cancelled. QRCodeChimp: profiles stay live only while the reseller keeps a paid plan | [Trustpilot](https://www.trustpilot.com/review/popl.co?page=8) (fetched, 2023); V1CE help (snippet, page 404); [QRCodeChimp](https://www.qrcodechimp.com/white-label) (fetched) | mixed |
| Built-in phone alternative | Apple NameDrop (iOS 17.1+) shares contact cards by holding two iPhones together, built in, no card needed | [Apple Support](https://support.apple.com/guide/iphone/namedrop-iphone-share-contact-info-iph1b6c664b7/ios) | snippet |

### 8. LED vs NFC: attention signals

| Signal | NFC / metal | LED / acrylic | Source | Access |
|---|---|---|---|---|
| RankHero monthly search estimate (Etsy-focused SEO tool; basis unclear) | "nfc business card" 14,800 global, US 5,400, stable Nov 2025-Oct 2026, peak 22,200 Feb 2026. "metal business cards" 9,900 global, US 6,600 (67%). "digital business card" 49,500 global, US 27,100 | "led business card(s)" and "acrylic business card(s)": **no page in RankHero's database** (404) | [nfc](https://www.rankhero.com/keywords/nfc-business-card), [metal](https://www.rankhero.com/keywords/metal-business-cards), [digital](https://www.rankhero.com/keywords/digital-business-card) | fetched via Apify [aggregator][weak]. Absence of LED is weak evidence of low volume, not proof |
| Vistaprint 2026 trend list | Metal-Industrial is a named trend; clear/frosted plastic ("Window Pane") too | LED not mentioned | [Vistaprint](https://www.vistaprint.com/hub/business-card-trends) | fetched |
| Vistaprint 2025 survey | 14% NFC adoption among card users | LED not asked | [Vistaprint](https://vistaprint.com/hub/the-importance-of-business-cards) | fetched |
| Coverage of LED cards | - | Mainly TrendHunter items and hobby projects (Hackaday 2014, 2017), no 2025-2026 trend coverage or TikTok trend found | [TrendHunter](https://www.trendhunter.com/trends/led-business-cards); [Hackaday 2014](https://hackaday.com/2014/08/26/laser-engraved-business-cards-with-leds) | snippet, **old** |
| Funded companies | Several (Blinq, Popl, Mobilo, HiHello, Linq) | None found for LED business cards | above | - |

No Google Trends data could be retrieved (see Method). So there is **no direct evidence that LED cards are gaining**, and the indirect signals (keyword databases, trend lists, funded companies) all favour NFC and metal.

---

## What this means for the go/no-go decision (my reading)

1. Physical cards are not dead in the US: card users still hand them out weekly (Vistaprint), and Vistaprint's card category decline eased to about flat by mid-2026. But the overall user base is a minority of adults (Ipsos GB 23% ever), and it is not growing.
2. NFC is now a commodity feature: printed PVC NFC cards cost $0.18-0.50 from China; the leading brands sell them for $25-60 with a free profile, Blinq makes custom cards in the US in 48 hours, Vistaprint dropped NFC, and Popl/Linq moved to software. A newcomer cannot win on "it has NFC".
3. "Premium physical + NFC" (metal or thick acrylic with an NFC inlay and a QR fallback) has better price anchors ($50-140 US metal retail, C$209 V1CE) and supplier costs of about $4-5 for metal NFC. That margin can pay for ads. But metal needs ferrite/spacer engineering and testing, and every card should carry a QR code because a share of taps fail.
4. The store does not need its own app. It can encode a redirect URL it controls (lowest lock-in), or rent a white-label platform ($99-189/month at Swft Connect). Renting creates a monthly cost that must outlive every card sold.
5. LED light-up cards show no measurable demand signal in the sources I could reach, and the LED listings checked contain no NFC. If anything, LED looks like a novelty niche next to a measurable NFC/metal niche.

## Open questions

- Google Trends comparison of "LED business card" vs "NFC business card" vs "metal business card" (US and Canada, 5 years): blocked in this session; needs a manual check in a browser.
- No Canada-specific survey on business card use or NFC adoption was found.
- No US-representative (all-adults) survey from 2023-2026 was found; the US figures come from Vistaprint's card-user sample.
- Real supplier quotes: price of a **clear acrylic card with an NTAG215/216 inlay**, an **LED + NFC** combination card, and a ferrite-backed metal NFC card at 50-100 pcs, with encoding included.
- Field failure rates of NFC chips in metal or acrylic cards (no independent data found; only vendor claims and reviews).
- Revenue of the card-hardware part of Blinq, V1CE, Mobilo, OVOU (only aggregator estimates or nothing).
- Why Vistaprint retired NFC cards, and when.
- Whether Popl still sells individual NFC cards at retail and at what price (pricing page is quote-only).
- Exact current Dot card prices from Dot itself (only competitor-reported $30/$50).
