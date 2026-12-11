# Custom Business Cards in North America: Can an Online Store Sell Them?

*11 December 2026. The question: an Alibaba listing shows a "luxury LED light-up acrylic business card" at $0.2181 per card. Could a person in North America sell cards like it through their own online store (not Etsy) to individuals and small businesses in the US and Canada? This report compares four card types: LED light-up acrylic, plain acrylic, NFC, and metal.*

## How this was researched

Three AI models each researched the same brief independently. The brief had 14 fixed questions, and no model saw another model's results.

| Pass | Model and method |
|---|---|
| Claude | 23-agent workflow: 6 research angles; the 30 most important claims each checked by two adversarial verifiers (one re-read the source, one looked for independent and current evidence); a gap critic; 4 gap-fill agents. All 30 claims survived, most with corrections ([evidence log](../research_notes/Acrylic%20Business%20Card%20Market%20Research/00-evidence.md)). |
| GPT | gpt-6.2-astra via the Codex CLI with live web search, about 320 searches. |
| Gemini | Gemini 4 Neon via the Antigravity CLI with web search and page reading. |

Then came a discussion round. Each model received all three answers and a list of nine disputed points, re-checked the sources, and ruled on each point. A fresh Claude agent took Claude's seat. I ruled on what was still disputed based on the evidence, not on which side had more models, and I re-opened two primary sources myself. All six answers are in [research_notes/.../cross-model](../research_notes/Acrylic%20Business%20Card%20Market%20Research/cross-model/).

| Tag | Meaning |
|---|---|
| **[3]** | All three models agree after the discussion round |
| **[V]** | Confirmed by both Claude verifiers |
| **[S]** | Single model or single source; not cross-checked |
| **[C]** | Computed; the formula is shown |
| **[I]** | My inference |

## Bottom line

1. **The $0.2181 card is not an LED card.** The listing's specifications describe a printed plastic card. The prices are Alibaba's Canadian-dollar display of US$0.50 / $0.35 / $0.15 / $0.05. A real battery-powered LED card costs about US$0.80-1.45 from the factory. [3]
2. **Do not sell LED cards.** No one in North America shows real sales of them. US Reese's Law and Canada's 2026 button-battery rule both apply, and LED cards carry the highest duty (42.8%) and the highest freight cost. [3]
3. **Plain acrylic and ordinary metal cards give a new store no edge.** US shops already sell 100 metal cards for $100-160. Importing finished metal cards from China lands at about $2.45-3.79 per card, against US-made double-sided cards at $2.50-3.20 that ship in 5 days. [3]
4. **Single NFC cards don't work either.** One $25-60 card cannot pay back a $40+ customer acquisition cost, and software companies with venture funding subsidise these cards to sell subscriptions. [3]
5. **The offer worth testing is NFC team cards sold to offices.** Each card carries one person's name and that person's own link, with a QR code as a fallback, and there is no subscription. Sell them in person to real-estate, mortgage, insurance and advisory offices. A US supplier fills the orders, and the store works as the order desk: roster upload, proofs, payment, reorders. At $25 per person for a 25-person order, the gross margin is about 50% before customer acquisition [C]. The catch: My Metal Business Card sells the same metal NFC card directly to anyone at $8.75-9.25. What the store would really sell is service, so it is unproven until offices pay for it. [3 on the type of offer; the price is my ruling]
6. **Test it before importing anything or buying a laser.** The test takes 45 days and about US$600 in cash, with numeric pass and stop thresholds (section 10).
7. **US duties as of December 2026 on Chinese-made cards:**

   | Product | US duty |
   |---|---|
   | Finished metal cards | 37.5% |
   | NFC cards | 37.5% |
   | Printed acrylic | 20% |
   | LED cards | 42.8% |
   | Plain metal blanks | 77.5-77.9% |

   A 3 December 2026 proposal could add up to 7.5-27.5 more percentage points in 2027. [3]

## 1. What the $0.2181 listing really is

- **The seller.** The listing is product 1601588270476 from Henan Shengda Art Printing Import & Export Co., Ltd. That is the Alibaba trading arm of **Henan Grandprint (Shengda)**, a large web-to-print company in Henan. Komori and Heidelberg both name it in 2026 press releases. Claude's first pass said no "Grandprint" existed, which was wrong; GPT and Gemini corrected it. [3]
- **The product.** The title says "LED". The specifications say Material "Plastic", offset/digital printing, and category "Plastic Printing". There is one SKU and no battery or LED attribute. The supplier uses the same price ladder for its clear PVC cards. [3]
- **The prices.** The listing data has USD tiers of $0.50 (2-49), $0.35 (50-99), $0.15 (100-9,999) and $0.05 (10,000+). The app showed CA$0.727 / 0.5089 / 0.2181, which is the USD price × 1.454. A custom logo needs at least 200 cards and costs at least $0.20 more per card. [3]
- **What a real LED card costs.** A battery LED acrylic card costs about $0.80-1.45 per card at 100-500 from Shenzhen Red Shark, Glorious Promo and WisdomTimes. Red Shark is $1.00 at 100-999 [V]. Only at 10,000+ does the price fall to $0.75.

## 2. Demand: who searches and who buys

| Term (US Google, per month) | Best estimate | Trend 2024 → 2026 |
|---|---|---|
| "metal business cards" | 4,900-6,600 (SpyFu, RankHero, WordStream) [3] | Flat. Sep-Nov Trends average was 2.9 in 2024 and 2.8 in 2026 [V] |
| "nfc business card(s)" | 570-5,400; the tools disagree [3] | Flat to slightly up. A spring-2026 spike in all card terms unwound by autumn [3] |
| "acrylic business cards" | 200-440, plus 190 for "clear acrylic business cards" [V] | Too small to trend |
| LED / light-up variants | about 500 across 8 phrasings; no advertisers [V] | Trends for "LED business card" is polluted by credit-card searches [V] |
| "business cards" | 258,000-301,000 | Spring-2026 spike, then back to the 2024 level |
| "digital business card" | about 27,100 | The only lasting rise, about +25% [S] |

- **Canada.** The niche terms are too small for Google Trends to measure. [V]
- **Buyers seen in the evidence:**
  - Realtors are the most discussed group, though many are moving to digital cards.
  - Beauty and lash techs buy clear cards.
  - B2B sales and event teams buy NFC.
  - Luxury and professional services buy metal.
  - LED is marketed only to promoters and exhibitors. [3]
- **Sales evidence by type:**
  - **NFC:** strongest. The dot. Card has 2.3K Amazon ratings and "1K+ bought in past month"; Blinq Classic shows "400+" [V].
  - **Metal:** My Metal Business Card has run Meta ads for 688 days without a break [S]. That suggests the ads pay back for an established seller.
  - **LED:** none. The one US maker has 2 reviews; Amazon listings have 0 ratings; LED-card videos get 51-1,200 views. [V]

## 3. Retail prices and competitors

| Type | US / Canada price per card | Main sellers |
|---|---|---|
| **LED** | $3.99 at 100 and $2.99 at 500 (Flashion Statement, Maine; rechargeable). $3.65 at 100 including setup (IdeaStage). C$5.80-6.00 (Neontology) | Novelty and promo shops only. No scaled brand, no Amazon seller with sales [3] |
| **Plain acrylic / clear** | $0.80-1.35 for 3 mm acrylic (BKGift on Etsy, ships from NJ, sale price) [V]. $2.08-2.18 (ClearEdge). Clear PVC $0.84-1.10 (PrintRunner, UPrinting, Vistaprint) | Online printers and Etsy makers [3] |
| **Metal, basic** | 100 cards: $100 one side / $150 both sides aluminium (Dockside). $150 delivered, front-etched black stainless (Quick Metal Cards). $140-160 (InkPavo, made in Shanghai). Canada: C$2.00 at 100 (Calgary Grafix aluminium) | My Metal Business Card (MMBC) and its Quick Metal Cards brand, Metal Kards, InkPavo, local engravers [3] |
| **Metal, double-sided US-made** | $2.50-3.20 (MMBC Quick, 5-day), $2.65-4.60 (Metal Kards), $5.50 (Print Peppermint) | Same [3] |
| **NFC, single card** | Blinq $24.99 ready-made, $59.99 custom; dot. $29.99; metal $49.99-79.99 | Blinq, Popl, Mobilo, dot., V1CE, Tapni [3] |
| **NFC, team / bulk** | Pocket Factory $399 for 50 with one shared link. PrintAWorld $16 per named card. Abutic $200 for 10 named metal cards with profiles. **MMBC Quick Metal NFC $9.25 at 25, $8.75 at 50, $8.45 at 100, with a per-card name and per-card link at no extra charge** | Same, plus MMBC [3; MMBC page re-opened by me] |

## 4. What it costs to make and land a card

### 4.1 Factory prices in China (list prices, not quotes)

| Type | Per card at 100 | Per card at 500 | Notes |
|---|---|---|---|
| LED battery acrylic | $0.80-1.45 | $0.80-1.20 | MOQ 10-100; sample $1-10 [3] |
| Plain acrylic, UV-printed | $0.10-0.30 (1.5-2 mm); 3 mm blanks $0.22-0.56 | $0.10-0.30 | MOQ 50-100 [S] |
| NFC PVC, printed | $0.70-1.49 (genuine NXP chip $2.01) | $0.50-1.09 | $20 plate and $20 sample at XbrandKit [S] |
| Stainless, both sides engraved, one colour | **$1.30-2.00** (Pinsfun $1.86 engraved / $2.66 with printed colour; JustMetalCard $1.28-1.48) | **$0.70-1.40** | Ruling after discussion. Claude's first-pass $0.80 median left out the second side and the colour [3] |

### 4.2 US import duty, December 2026

- **What applies now:**
  - IEEPA tariffs ended. The Supreme Court ruled on 20 Feb 2026, and CBP stopped collecting them on 24 Feb.
  - The 10% Section 122 surcharge expired on 24 Jul 2026.
  - A **12.5% Section 301 "forced labor" duty** on Chinese goods applies since 24 Jul 2026 (9903.05.31). It stacks on the 2018 Section 301 lists, but goods that pay Section 232 are exempt from it.
  - De minimis stays suspended. [3]

| Card | HTSUS | Base + Section 301 lists + 12.5% (+ Section 232) | Total |
|---|---|---|---|
| Finished metal card (aluminium or stainless) | 8310.00.00 | 0 + 25% + 12.5%. CBP ruling NY N361767 (22 Jun 2026) covers aluminium; stainless follows by analogy | **37.5%** [3] |
| Unprinted metal blank for local engraving | 7326.90.86.88 / 7616.99.51.90 | 2.9% or 2.5% + 25% + 50% Section 232 | **77.9% / 77.5%** [3] |
| Printed acrylic card | 4911.99.80 (CBP HQ H101588, printed plastic business cards; HTSUS Section VII Note 2) | 0 + 7.5% + 12.5% | **20%**, or 7.5% if the 9903.05.92 informational-materials exclusion applies (no ruling found) [3] |
| Engraved-only acrylic | 3926.90.99 | 5.3% + 7.5% + 12.5% | **25.3%** [I] |
| NFC card | 8523.52.00 | 0 + 25% + 12.5% | **37.5%** [3] |
| LED card | 9405.61.60 | 5.3% + 25% + 12.5% | **42.8%** [3] |

- **Proposed increase.** USTR's 3 December 2026 proposal (91 FR 78284) would set duties "up to 20%" on Chinese goods, "up to 10%" for Annex A, and exempt Annex B. If talks fail, the alternative is "up to 40%". All are stated "net", which most likely means net of the existing 12.5%, so +7.5 or +27.5 points. Comments are due 5 Jan 2027, with a hearing on 25 Jan 2027. [3]

### 4.3 Canada

- Goods shipped from China are duty-free only up to CAD 20.
- MFN duty on finished cards: 7% for 8310 and 9405, 0% for NFC (8523.52), free for printed acrylic under 4911 (6.5% under 3926).
- Stainless blanks (7326.90.90) pay the 25% steel-derivative surtax, for 31.5% in total. Aluminium blanks pay 6.5%.
- GST/HST is 5-15% and can be recovered by registrants.
- Clearance fees: CAD 12-18.50 by courier, CAD 9.95 by Canada Post. [3]

### 4.4 Freight and customs entry

- **What a small store really pays.** A 1-3 kg parcel sent on a supplier's or forwarder's express account costs about **$28-62 for 1 kg and $38-82 for 2 kg**. Duty-paid parcel lines charge about $27 / $47 / $67 to the US and $17 / $30 / $43 to Canada for 1 / 2 / 3 kg. Fishgoo's 7 December sheet lists $44.51-58.98 for 2 kg to the US. [3 on the range; the line rates are S]
- **Two first-round figures were wrong.**
  - GPT's $274-426 per parcel is DHL's *import-account* list price, which factories do not pay.
  - Claude's $5-7/kg is bulk-carton pricing and does not apply to a single parcel. [3]
- **Entry type.** A Type 11 informal entry covers shipments up to $2,500, with a $2.77 processing fee plus a $1.38 express fee. CBP has temporarily suspended the rule that required formal entry for Chapter 99 goods over $250 ([CSMS 64861116](https://content.govdelivery.com/accounts/USDHSCBP/bulletins/3ddb3bc), re-opened by me). An October 2026 proposed rule would change this area, so the suspension may not last. DHL adds at least $17.50 for duty processing.

### 4.5 Landed cost: the comparisons that matter

| Comparison | Imported from China, landed in the US, per card | US alternative |
|---|---|---|
| Double-sided stainless, 100 cards | $2.45-3.79 (factory $1.30-2.00, 2 kg express, 37.5% duty, about $22 in fees) [C] | $2.50-3.20 from MMBC, made in the US, 5 days |
| LED, 100 cards | about $2.06-3.15 before any Reese's Law testing [C] | Sells at $3.65-3.99 |
| Printed acrylic, 100 cards | about $0.70-1.30 [C] | Sells at $0.80-2.18 |

**Conclusion:** importing finished cards order by order gives no cost or speed edge over US makers, and it takes 2-4 weeks. [3]

## 5. Compliance: why LED cards are out

| Rule | What it means for an LED card |
|---|---|
| **US Reese's Law (16 CFR 1263, UL 4200A)** | Covers any consumer product with a button/coin cell, including promotional items handed to consumers. Only compliant toys and zinc-air cells are exempt. Sealed or soldered cells are still covered and must pass a 20 N / 10 s secureness test. Warnings must go on the product where practicable, on the packaging and in printed instructions. A GCC is required; third-party testing is not, but certificate data must be filed electronically at import since 8 July 2026. [V] |
| **Testing cost** | CPSC estimated $150-460 per sample (2023) [V]. Commercial lab packages per model may cost more [S] |
| **Canada** | Since September 2026, Health Canada treats non-conforming button-cell products as a "danger" that cannot be imported or sold. The notice explicitly covers greeting cards with sealed cells and requires bilingual warnings. [V] |
| **Shipping** | Coin cells in equipment ship as UN3091 PI970 Section II. USPS International and Canada Post air limit parcels to 4 cells, so packs of 50-100 cards need a courier. [3] |
| **California** | Battery-embedded fee of 1.5%, capped at $15 in 2026 and $1 from 2027, plus retailer registration. [3] |
| **FCC** | A simple LED card has a low FCC risk. A USB-rechargeable design may need FCC/ISED testing. [S] |

**Other card types.**
- Plain acrylic, metal and passive NFC cards are low risk. The main issues are edge finish and IP liability for printing customers' logos. [3]
- Do not laser-engrave PVC: it releases chlorine compounds. [S]

## 6. Customer acquisition

| Channel | Cost per click | Conversion | Cost per customer [C] |
|---|---|---|---|
| Google search, metal | $2.62-6.10 (median $3.88) | 1.4-3.0% | $129-277 |
| Google search, NFC | $1.52-3.16 | 1.4-3.0% | $67-143 |
| Meta ads (Triple Whale median) | CPM $15.93, CTR 2.51% | 1.52% | about $42; $60-75 at US CPMs |
| TikTok ads (Triple Whale) | CPM $4.08 | 1.35% | $16 reported, about $48 computed |

- **Who already advertises.** Only MMBC and dot. run card ads on Meta for more than 60 days. No acrylic or LED seller advertises. Canada has almost no card advertisers. [S]
- **How small sellers grew.** Wave Connect called its paid ads "a disaster" and grew to 12,000 customers through LinkedIn. MMBC grows with free samples and a 15% referral discount. [S]
- **Reorders exist.** At MOO, 32% of 2025 business-card orders were reorders. [S]
- **Conclusion.** A new store cannot buy its first customers with search ads. Its first 20 customers have to come from in-person and referral selling. [3]

## 7. Are digital cards replacing physical ones?

- **Physical cards are declining slowly.** Vistaprint's business cards and stationery category fell 6% in FY2025 and 2% in FY2026. [V]
- **Most card users still hand them out.** In a vendor survey of 800 US card users, 78% still hand out cards, 14% use NFC and 36% of cards carry a QR code. [V]
- **NFC hardware is a commodity, and the leaders moved to software:**
  - Vistaprint retired its NFC cards in November 2026.
  - Popl moved to event lead capture and reports $20M ARR.
  - Linq dropped cards for messaging.
  - Blinq ($25M raised) uses cards as an entry point to subscriptions. [3]
- **What this means for the store.** An NFC card can simply store a URL, so the store needs no profile software of its own. Every card needs a QR fallback for older or locked phones. [3]

## 8. Verdict by product

| Product | Verdict | Why |
|---|---|---|
| LED light-up acrylic | **No-go** | No sales evidence; Reese's Law and the Health Canada rule; 42.8% duty; courier-only shipping [3] |
| Plain acrylic | **No-go as a lead; possible add-on later** | Tiny demand; clear PVC and US makers at $0.80-2.18 [3] |
| Single NFC cards | **No-go** | Customer acquisition costs more than the order; subsidised competitors [3] |
| Commodity metal packs (50-100 cards) | **No-go as a lead** | $100-160 per 100 floor; imported cards land at $2.45-3.79 [3] |
| **NFC team cards for offices (metal, PVC as a budget option)** | **Test** | The only offer where a store can add service value; unproven willingness to pay [3 on the offer; the material and price are my ruling] |

## 9. The offer worth testing

**The store.** Build a small Shopify-type site that works as an *order desk*. It takes a roster upload, shows a proof, takes payment, and handles new-hire reorders. It should not be a traffic-driven card shop.

**The product.** Metal NFC cards for a whole team. Each card is engraved with one person's name and encoded with that person's own link (vCard, profile or listing page), with a printed QR fallback. No subscription. Offer PVC NFC as a budget option.
- **Why metal leads.** MMBC sells named metal NFC cards at $8.75-9.25 retail, almost the same as GPT's PVC offer at $7.98 per card. A metal pack also earns more per order at 25 cards than a PVC pack earns at 50. And most brokerages are small, so a 50-card minimum shrinks the market (Gemini, from NAR data [S]).

**The buyers.** Independent real-estate brokerages and teams, mortgage branches, insurance agencies and advisory offices needing **25 or more cards** per order. Start in your own city, in the US first. Canada needs its own supply and price check.

**The channel.** Office visits with an engraved sample and a live tap demo, referrals from broker-owners, and local associations. No paid search. Test paid social only after 5 or more paid orders show the close rate.

**The price.** About $25 per person for 25-49 cards and $22 per person for 50 or more. New-hire cards are batched monthly.

**Fulfilment.** Order from MMBC Quick Metal NFC:

| Spec | Detail |
|---|---|
| Card | 1 mm black stainless, NTAG213 chip |
| Price | $9.25 at 25, $8.75 at 50, $8.45 at 100 |
| Personalisation | Per-card name and per-card URL from an Excel file, free encoding |
| Production | 24 hours to 5 days |
| Shipping | FedEx Ground |

Tap-test every card on an iPhone and an Android phone before delivery. The budget PVC option can be filled by GoToTags at $2.70 per card at 50, including variable printing and matched encoding (one-sided; double-sided adds $3.30). Nothing is imported, so no duty is due.

**Gross margin per order**

Formula: GM = P − n·c − S − L·h − R − (0.029·P + $0.30)

| Symbol | Meaning |
|---|---|
| P | Order price |
| n·c | Number of cards × cost per card |
| S | Shipping and packing |
| L·h | Labour rate × hours, at $25/h |
| R | 5% remake reserve on card cost |
| Last term | Payment fee |

| Case | Revenue | Cards | Shipping | Labour | Remakes | Fees | **Gross margin** |
|---|---|---|---|---|---|---|---|
| Metal, 25 people × $25 | $625 | $231.25 | $15 | $37.50 | $11.56 | $18.43 | **$311 (49.8%)** |
| Metal, 50 people × $22 | $1,100 | $437.50 | $20 | $50.00 | $21.88 | $32.20 | **$538 (48.9%)** |
| Metal, 25 people × $19 (price pressure) | $475 | $231.25 | $15 | $37.50 | $11.56 | $14.08 | **$166 (34.9%)** |
| PVC, 50 people × $7.98 (GPT's offer) | $399 | $135.00 | $20 | $37.50 | $6.75 | $11.87 | **$188 (47.1%)** |

Shipping, labour hours and remakes are assumptions [C]. All figures are before customer acquisition and overhead.

**Risks to check before selling**

1. **Direct price.** MMBC sells the same card to anyone at $8.75-9.25, and Abutic sells 10 named metal cards with profiles for $200. A buyer who searches will find them. The store must win on service: rosters, design, hand delivery, new-hire handling. [3]
2. **Split fee.** MMBC charges no split fee "if each person orders 50 pieces or more". Confirm that a one-card-per-person variable-data run counts as one order, not as a split. (MMBC product page, re-opened by me.)
3. **Small teams.** MMBC's 5-card price is $29 each, so teams under about 15 people are expensive to serve.
4. **Vendor rules.** Franchise brokerages may require brand-approved card vendors. Not checked.
5. **Trade discount.** The MMBC trade programme (up to 41% off) requires a print-business licence. [S]

## 10. Validation test (45 days, about US$600 cash)

| Item | Plan |
|---|---|
| Spend | 5 demo cards from MMBC ($29 each, $145); one month of a store with roster upload, proof and checkout; printing and postage; the rest held back for remakes |
| Activity | List 100 qualifying offices and run at least 30 live demos. Log approaches, demos, proof requests, paid orders, hours spent and source |
| **Pass (all must hold)** | At least 5 paid orders of 25+ cards; average order ≥ $500; realized gross margin ≥ 45% after your own time at $25/h; cash acquisition cost ≤ $100 per order and ≤ 6 selling hours per closed order; zero mis-encoded cards delivered; remakes ≤ 5%; at least 1 reorder or referral |
| Iterate | 2-4 orders: run one more 30-day round testing $19 per person or the PVC option |
| **Stop** | At most 1 order after 30 demos, or gross margin below 35%, or more than 1 card in 20 defective |
| Only after a pass | Consider a fiber laser plus imported NFC blanks. First get a CBP binding ruling: plain metal blanks pay 77.5-77.9%, while NFC blanks may count as smart cards at 37.5% |

## 11. Cross-model check

### 11.1 Agreed from the start

All three models independently reached these conclusions:
- LED is a no-go.
- Plain acrylic should not be the lead product.
- Single NFC cards cannot pay back paid acquisition.
- IEEPA tariffs have ended and the 12.5% Section 301 duty is in force.
- De minimis remains suspended.
- Meta acquisition costs about $40 per purchase.
- Reese's Law applies to LED cards, even with sealed cells.

### 11.2 Disputes and rulings

| # | Dispute | Round 1 positions | Ruling | Decided by |
|---|---|---|---|---|
| D1 | What the listing price buys; who the seller is | Claude: plastic card, USD tiers, "no Grandprint". GPT: LED title, currency unknown. Gemini: could not open it | Plastic card; USD $0.15 at 100 (shown as CA$0.2181); Grandprint (Shengda) is real | Listing data plus Komori/Heidelberg press; all three agreed in round 2 |
| D2 | Duty on metal cards | Claude and GPT: 8310 at 37.5%. Gemini: 7326/7616 at 77.5-77.9% | Finished cards 8310 at 37.5% (Canada 7%); blanks 77.5-77.9% (Canada stainless 31.5%) | CBP NY N361767; Gemini conceded for finished cards; Claude and GPT accepted Gemini's rates for blanks |
| D3 | Duty on printed acrylic | Claude and Gemini: 3926 at 25.3%. GPT: 4911 at 20% (7.5% with the exclusion) | 4911 at 20%; 7.5% is possible upside | CBP HQ H101588 and Section VII Note 2; all three agreed |
| D4 | Freight and entry type | GPT: $274-426 per parcel. Claude: $5-7/kg. Gemini: $35-65. Gemini (round 2): formal entry required over $250 | $28-82 per 1-2 kg parcel; informal entry up to $2,500 while CBP's suspension lasts | DHL rate guide (import-account prices); forwarder sheets; CSMS 64861116, re-opened by me |
| D5 | Factory price of a stainless card | Claude $0.80; GPT $1.46; Gemini $0.60-1.50 | $1.30-2.00 at 100 for both sides plus one colour | Pinsfun per-side pricing; all three converged |
| D6 | US demand | Claude: metal 4,900-6,600, NFC flat. Gemini: 10,000-20,000 and an NFC uptrend. GPT: mostly not found | Claude's figures | Gemini withdrew its figures; GPT re-computed the same Trends series |
| D7 | Retail floor for metal | Claude: $1.50 (Quick Metal Cards). GPT: $1.40 (InkPavo). Gemini: $2.65-4.48, selling at $249 per 100 | $100-160 per 100 for basic cards; $2.50-3.20 for double-sided US-made | Live pages, including Dockside $100/100 found by GPT; Gemini withdrew its 70-89% margin |
| D8 | Lead offer | Claude: premium metal from China or white-label. Gemini: own laser plus aluminium blanks. GPT: 50 named PVC NFC cards for $399 to brokerages | NFC team cards for offices, metal first, PVC as the budget option, US white-label, in-person sales | All three moved to team NFC cards. Metal first because MMBC sells named metal NFC at about the PVC price (re-opened by me) |
| D9 | Test cost; the 2027 proposal | Gemini: $1,000-2,500 per model. Claude: "up to 20%" | CPSC $150-460 per sample; "up to 20% / 10% / exempt / 40%, net" | The Federal Register notices |

### 11.3 What each model added and got wrong

| Model | Unique contributions | Errors corrected in discussion |
|---|---|---|
| Claude | Read the listing's attributes and USD tiers; CBP ruling N361767; the Quick Metal Cards price floor; Meta Ad Library and Trends analysis; adversarially verified compliance facts | "Grandprint does not exist"; metal factory price too low; bulk $/kg applied to single parcels; acrylic under 3926 |
| GPT | The 4911 classification for printed cards; GoToTags variable-print and encoding costs; the team-pack idea; Dockside, Abutic, PrintAWorld and Pocket Factory prices | DHL import-account list prices used as landed freight; "currency unknown"; one-sided metal price |
| Gemini | Supplier identity from trade press; Section VII Note 2; finished cards vs blanks; GoToTags double-sided surcharge; Canada Post cell limits; FCC/ISED exemptions; the PVC laser hazard | Metal duty of 77.9% applied to finished cards; US metal demand of 10,000-20,000; NFC "uptrend"; $249 aluminium pricing and 70-89% margins; formal entry over $250 |

## 12. Open questions

1. **Price acceptance.** Will offices pay $22-25 per person when MMBC sells a similar card at $8.75-9.25? Only the test can answer this.
2. **Classification.** CBP has not ruled on stainless cards under 8310, NFC metal blanks under 8523.52, or 9903.05.92 for printed acrylic. Get a binding ruling before importing anything.
3. **Customs.** How long CBP keeps the $250 Chapter 99 suspension in place, and the final form of the proposed Section 301 duty after the January 2027 hearing.
4. **Canada.** Supply, shipping and price acceptance for the team offer were not tested. MMBC ships worldwide; whether its cards are US-origin under CUSMA was not checked.
5. **Fulfilment terms.** MMBC's split-fee treatment of variable-data team runs, and whether franchise brokerages restrict card vendors.

## Key sources

- **Listing and supplier:** [Alibaba listing 1601588270476](https://www.alibaba.com/product-detail/_1601588270476.html) · [Komori, Aug 2026](https://www.komori.com/en/global/information/news/2026/0807_426.html) · [Heidelberg, Mar 2026](https://www.heidelberg.com/global/en/about_heidelberg/press_relations/press_release/press_release_details/press_release_261952.jsp)
- **Duty and customs:** [CBP NY N361767](https://rulings.cbp.gov/ruling/N361767) · [CBP HQ H101588 (printed plastic business cards)](https://www.cbp.gov/bulletins/Vol_45_No_32_Title.pdf#page=23) · [USITC HTS Chapter 99](https://hts.usitc.gov/reststop/file?release=currentRelease&filename=Chapter%2099) · [Section 301 forced-labor action, 91 FR 47318](https://www.federalregister.gov/documents/2026/07/28/2026-15181/notice-of-actions-in-section-301-investigations-of-acts-policies-and-practices-of-various-economies) · [Proposed Section 301 action, 3 Dec 2026](https://www.govinfo.gov/content/pkg/FR-2026-12-03/html/2026-24549.htm) · [De minimis suspension, 91 FR 37789](https://www.federalregister.gov/documents/2026/06/24/2026-12670/indefinite-suspension-of-the-de-minimis-exemption-for-merchandise-arriving-through-all-modes-other) · [CSMS 64861116](https://content.govdelivery.com/accounts/USDHSCBP/bulletins/3ddb3bc) · [Canada SOR/2025-267](https://laws-lois.justice.gc.ca/eng/regulations/SOR-2025-267/FullText.html)
- **Compliance:** [CPSC button-cell FAQ](https://www.cpsc.gov/FAQ/Button-Cell-and-Coin-Battery-FAQs) · [Reese's Law final rule, 88 FR 65274](https://www.federalregister.gov/documents/2023/09/21/2023-20333/safety-standard-for-button-cell-or-coin-batteries-and-consumer-products-containing-such-batteries) · [Health Canada button-battery notice](https://www.canada.ca/en/health-canada/services/consumer-product-safety/legislation-guidelines/guidelines-policies/information-regulated-parties-enforcement-approach-general-prohibitions/notice-danger-human-health-safety-risk-mitigation-products-containing-button-coin-batteries-packaging.html)
- **Prices:** [MMBC Quick Metal NFC](https://mymetalbusinesscard.com/product/quick-metal-nfc-business-cards/) · [Quick Metal Cards](https://quickmetalcards.com/product/black-quick-metal-cards---classic) · [Dockside](https://store.docksidebranding.com/shop/custom-business-cards) · [InkPavo](https://www.inkpavo.com/blog/metal-business-card-prices) · [GoToTags printed NFC](https://store.gototags.com/printed-pvc-nfc-card-ntag213-nfc-tag/) · [Pinsfun](https://www.pinsfun.com/custom-metal-cards/) · [Flashion Statement LED](https://www.flashionstatement.com/product/custom-led-business-cards/) · [Blinq custom NFC](https://shop.blinq.me/products/custom-nfc-card)
- **Demand and acquisition:** [RankHero metal](https://www.rankhero.com/keywords/metal-business-cards) · [SpyFu metal](https://www.spyfu.com/keyword/overview?query=metal%20business%20cards) · [Triple Whale Meta benchmarks](https://www.triplewhale.com/blog/facebook-ads-benchmarks) · [Cimpress FY2026 10-K](https://www.sec.gov/Archives/edgar/data/1262976/000126297626000027/cmpr-20260630.htm)
- **Full notes:** [research_notes/Acrylic Business Card Market Research](../research_notes/Acrylic%20Business%20Card%20Market%20Research/), with notes 01-10, the evidence log and all six cross-model answers.
