# Claude (Opus 5.5, 23-agent workflow) — Round 1 answers

Method: 6 research agents, 30 top claims each checked by two adversarial verifiers (source-fidelity lens and independent-evidence lens), 1 gap critic, 4 gap-fill agents. All pages opened 11 Dec 2026 unless noted. "V" = both verifiers confirmed or confirmed-with-correction; "S" = single agent, not adversarially checked; "C" = computed.

## Q1. The trigger listing
- The listing (Alibaba product 1601588270476) belongs to **Henan Shengda Art Printing Import & Export Co., Ltd.** (Zhengzhou, store sd2000, brand SHENGDA). No company called "Henan Grandprint" was found. [V]
- It is **not an LED card**. It has one SKU ("Color: Custom", offerCount 1), material "Plastic", offset/digital printing, category "Plastic Printing", and no battery or LED attributes. The supplier uses the same price ladder on its clear PVC cards. [V]
- The prices in the brief are **Alibaba's CAD display**. In USD they are $0.50 (2-49), $0.35 (50-99), $0.15 (100-9,999), $0.05 (10,000+). [V]
- Confidence: high.

## Q2. Factory price per card (supplier list prices, not quotes; setup fees rarely stated)
| Type | At 100 | At 500 | MOQ / lead time | Sources |
|---|---|---|---|---|
| LED battery acrylic | $0.80-1.40 (Red Shark $1.00 at 100-999 [V]; GLORIOUS $0.80-1.20; Helan $0.95-1.36) | same; $0.75 only at 10,000+ | MOQ 10-100; sample $1-10; 12-16 days | alibaba.com/product-detail/High-end-Luxury-Design-LED-Acrylic_1600998914481.html |
| Plain acrylic (UV printed) | $0.10-0.30 (1.5-2 mm); 3 mm blanks $0.22-0.56 | 3 mm blanks $0.14-0.34 at 1,000 | MOQ 100; 5-7 working days | cqcolorfulcard.en.made-in-china.com |
| NFC PVC (printed, NTAG215) | $0.70-0.75 (Topuwang, MOQ ~130) | $0.50-0.70; $0.24 at 1,000+ (RZX) [V, MOQ 1,000] | 15 working days | wangtop / RZX listings |
| Metal (stainless) | median ~$0.80 (n=3; low $0.38 Congyue) | median ~$0.80 (n=7, range $0.20-2.18) | MOQ 100 per design; 7-15 working days | made-in-china.com stainless business card search |
| Metal + NFC | median $1.00 (range $0.51-3.90); Guangzhou Colourful $4.88 [V] | median $1.50; Colourful $3.99 [V] | MOQ 50-200 | made-in-china.com metal NFC search |
Confidence: medium (list prices; real RFQs needed).

## Q3. US import duty, December 2026
- IEEPA tariffs ended: Supreme Court, Learning Resources v. Trump, 20 Feb 2026; CBP stopped collecting 24 Feb 2026. The 10% Section 122 surcharge ran 24 Feb-24 Jul 2026 and expired. [V]
- New **Section 301 "forced labor" duty of 12.5%** on products of China (HTS 9903.05.31) since 24 Jul 2026 (91 FR 47318); stacks on MFN and the 2018 Section 301 lists; goods paying Section 232 are exempt from it. [V]
- Totals by likely HTS code [S, from CBP HTS file via a third-party tool]:
  - Plain acrylic 3926.90.99: 5.3% + 7.5% (List 4A) + 12.5% = **25.3%**
  - LED card 9405.61.60: 5.3% + 25% + 12.5% = **42.8%** (25.3% if classified 3926)
  - NFC card 8523.52: 0 + 25% + 12.5% = **37.5%**
  - Metal card 8310.00.00: 0 + 25% + 12.5% = **37.5%**. CBP ruling NY N361767 (22 Jun 2026) put printed aluminium business cards in 8310 (Free). If classified 7326.90.86.88 instead: 2.9% + 25% + 50% (Section 232 steel derivative) = **77.9%**.
- De minimis remains suspended (CBP interim final rule of 24 Jun 2026, indefinite). A further Section 301 action on China (reported up to +20%) was proposed on 3 Dec 2026. [S]
- Fees: MPF $2.77 per informal entry; DHL processing $17.50 or 2.5%; FedEx DDP forwarding $15 or 2%. [S]
- Confidence: high for the tariff regime; medium for classification.

## Q4. Canada import cost
- Courier/postal relief only up to CAD 20 for goods not shipped from the US/Mexico. [S]
- MFN for China: 3926 6.5%, 7326 6.5%, 8310 7%, 9405 7%, 8523.52 0%. Steel-derivative surtax 25% on 7326.90.90 (SOR/2025-267); 8310 not listed. GST/HST 5-15% (recoverable for registrants). [S]
- Clearance fees: UPS express CAD 12 or 3.7%; FedEx express CAD 12; DHL CAD 18.50 or 3% (non-account); Canada Post CAD 9.95 handling. [S]
- Confidence: medium-high.

## Q5. Landed cost per card (C; formula: (goods + freight + duty + fees) / qty)
US, 100 cards, express (low = forwarder $8.50/kg; high = DHL retail + 18.5% fuel), fees $20.27:
- LED $2.06-2.91 · plain acrylic $0.71-1.21 · NFC PVC $1.32-1.78 · metal (at $0.80, 8310) $1.47-2.03 or (7326) $1.80-2.35 · metal NFC (at $1.00) $1.75-2.30.
US, 500 cards: LED $1.89-2.46 · acrylic $0.52-0.71 · NFC $1.05-1.19 · metal at $0.80 under 8310 about $1.31-1.58.
On an e-commerce DDP line ($5-7/kg, 5-9 days), freight per card at 100 falls to $0.04-0.35, so landed drops by $0.40-1.00 per card.
Canada (excl. GST): NFC $0.83-1.29 at 100; metal 8310 $1.03-1.58; acrylic $0.45-0.95; LED $1.50-2.35.
Confidence: medium (list prices, forwarder rates).

## Q6. Demand (US monthly searches; Google Trends 5-year)
- "metal business cards" ~4,900-6,600/month (SpyFu / RankHero / WordStream). [V]
- "nfc business card(s)" 570-5,400 depending on tool and singular/plural. [V, tools disagree]
- "acrylic business cards" ~210-440 plus "clear acrylic business cards" 190. [V]
- LED / light-up: ~500 in total across 8 variants; "LED business card" on Trends is polluted by credit-card searches. [V]
- "business cards" 258,000-301,000; "digital business card" 27,100.
- Trend: Sep-Nov averages 2024 vs 2026 are flat for metal (2.9 vs 2.8) and NFC (1.2 vs 1.2); a spring-2026 spike in all card terms has unwound; app-based "digital business card" is up ~25%. Canada too small to measure. [C from Trends]
- Segments seen: realtors (discussed most, drifting to digital), beauty/lash techs (clear cards), B2B networkers (NFC), luxury/premium services (metal).
- Confidence: medium.

## Q7. Retail prices and competitors (per card)
- LED: Flashion Statement (Maine): $6.50 at 5+, $3.99 at 100+, $2.99 at 500+ (USB-C rechargeable Li-ion, not coin cell). No custom LED card with any ratings on Amazon. [V]
- Plain acrylic: BKGift (Etsy, ships from NJ) $0.80 at 100 / $1.35 at 50 (40% sale); other Etsy shops $3.5-4.7; Vistaprint clear plastic $1.10 at 100; Amazon frosted PVC ~$0.12. [V]
- NFC: Blinq custom $59.99 per card, ready-made $24.99 / metal $49.99; dot. $29.99; Mobilo custom $39. [V]
- Metal: My Metal Business Card $2.66 (75 for $199.50), $1.90 at 250; its Quick Metal Cards brand $1.50 at 100 ($150, free US shipping, "as low as $0.95"); Metal Kards $2.39 (75 x 0.3 mm) to $3.79 (100 x 0.5 mm black). [S]
- Confidence: high for listed prices.

## Q8. Evidence of sales volume
- NFC strongest: dot. Card 2.3K ratings and "1K+ bought in past month"; dot. Band 1K+; Blinq Classic 400+. [V]
- Metal: My Metal Business Card has run Meta ads continuously for 688 days and 68 Google Search ads in 30 days (indirect evidence of profitable paid acquisition); Amazon DIY aluminium blanks 500-600+ bought/month. [S]
- Plain acrylic: Amazon frosted PVC "100+ bought/month"; BKGift listing 21 reviews. [V]
- LED: no evidence (Flashion 2 reviews; Amazon 0 ratings; YouTube LED card videos 51-1,200 views). [V]

## Q9. Compliance and logistics
- **LED: high risk.** Reese's Law (16 CFR 1263) covers any consumer product with a button/coin cell, including promotional products; only toys under 16 CFR 1250 and zinc-air cells are exempt; sealed/soldered cells must pass a 20 N / 10 s secureness test; warnings on product (if practicable; icon allowed), on packaging and in printed instructions; GCC required, third-party testing not required; CPSC eFiling since 8 Jul 2026. [V] Canada named non-conforming button-cell products a "danger" (Health Canada, Sep 2026), explicitly including greeting cards with sealed cells, bilingual warnings. [V] Shipping: coin cells in equipment UN3091 PI970 Section II, no DG surcharge with FedEx; USPS international max 4 cells per parcel. California embedded-battery fee. A rechargeable Li-ion design avoids Reese's Law but brings lithium-ion shipping rules.
- Plain acrylic: low. NFC: low (passive tag; QR fallback needed). Metal: low regulatory, but tariff classification risk (37.5% vs 77.9%). All: IP liability for printing customer logos.

## Q10. Customer acquisition cost
- US CPC: metal $2.62-6.10 (median $3.88), NFC $1.52-3.16, acrylic ~$2.72-3.47 (WordStream, SpyFu, Ubersuggest, RankHero). [S]
- Search CAC = CPC / CVR (1.4-3.0%): metal $129-277, NFC $67-143, acrylic $116-248. [C]
- Meta: ~$42 per purchase at Triple Whale medians (CPM $15.93, CTR 2.51%, CVR 1.52%); ~$60-75 at US CPM; worse for a new store. [V]
- Competition: only My Metal Business Card and dot. have long-running Meta ads; no acrylic or LED seller advertises on Meta; Canada has almost no card advertisers on Meta. [S]
- Wave Connect called paid ads "a disaster" and grew to 12,000 customers organically via LinkedIn; MOO: 32% of 2025 business-card orders were reorders. [S]

## Q11. Digital substitution
- Slow decline, not collapse: Vistaprint business cards and stationery -6% Q4 FY2025, -1% Q1-Q2 FY2026, -2% for FY2026. Vistaprint retired its NFC cards (help page Nov 2026). [V]
- Vistaprint survey of 800 US card users: 78% still hand cards out, 14% use NFC, 36% of cards carry QR. [V, vendor survey]
- NFC leaders moved to software: Popl to event lead capture (May 2025), Linq to messaging (Feb 2026), Blinq raised $25M (May 2025). [S]

## Q12. Fulfilment model
- China drop-ship: 100-per-design minimum; 5-16 working days production plus 2-10 days transit (2-4 weeks total) vs competitors' 24 h-5 days (MMBC Quick, Blinq 48 h).
- US white-label: My Metal Business Card reseller programme up to 41% off retail, blind shipping, Quick cards in 5 business days (trade ~$2.36/card at 50, ~$1.48 at 100); requires a print-business licence. Tap Tag NFC white-label 30% off, next-day, $200 deposit.
- Local finishing: fiber laser for metal $1,299-2,299; UV printer $2,409; clear acrylic engraving needs a UV laser $3,299-3,599; US NTAG215 PVC blanks $0.25-0.35. A $2,299 laser pays back after ~22-36 metal orders of 50 cards; local full-colour acrylic is not cheaper than China per card.

## Q13. Verdict
- **LED: no-go.** No measurable demand or sales, heaviest compliance (US and Canada), highest duty (42.8%) and freight, and a US maker already sells at $3.99/card at 100.
- **Plain acrylic: small test at most.** Tiny search demand (~400-600/month), cheap competitors ($0.80-1.35/card from a US-shipping Etsy shop), no advertisers. Possible niche for beauty/creative trades.
- **NFC as a standalone single card: no-go.** CAC exceeds order value, and funded software companies own the category. **Use NFC as an add-on** to a premium card.
- **Metal (with optional NFC): test.** Largest demand and the only category where a small seller shows long-running profitable ads. But the price floor is $1.50/card at 100 (US-etched, free shipping), so a China-sourced commodity card has thin margins. Compete on premium designs (black/gold, colour fill, NFC) at $2.50-4/card and on team/B2B orders.
- Expected gross margin on a $250-300, 100-card premium metal order: ~32-50% before ads and payment fees (C, landed $1.47-2.03/card under 8310).
- Channel: organic short video + direct B2B outreach first; paid search only for high-intent long-tail terms. Canada looks less contested on paid social and has lower duty on 8310/8523.52.

## Q14. Validation test
- 4-6 weeks, about US$1,000-1,500: samples from 3 metal suppliers and 1 metal-NFC supplier (~$150); Shopify store with a design preview and real checkout (~$100); $500-700 Meta/TikTok ads split US vs Canada; 15-20 organic short videos; 50 direct B2B pitches.
- Pass: ≥10 paid orders at ≥$150 average, blended CAC ≤ $60, sample quality acceptable (NFC reads on iPhone and Android, clean etching), supplier turnaround ≤ 15 days door to door.
- Kill: CAC > $100 after $500 of ads, or fewer than 5 orders.

## Biggest uncertainties
1. Real RFQ prices including setup/colour-fill fees per design at 100 cards.
2. CBP classification of stainless cards (8310 vs 7326 = 37.5% vs 77.9%).
3. Conversion rate and CAC for a brand-new store.
4. Whether the proposed extra Section 301 duty on China is adopted in 2027.
