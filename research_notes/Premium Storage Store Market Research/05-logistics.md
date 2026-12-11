# Knock-down parcel math, freight, 3PL and duties

## Scope and method
This covers Q7 (knock-down parcel maths), Q9 (logistics) and Q10 (duty), as of 11 Dec 2026. Sources I opened include USTR, the CBP CSMS, the USITC HTS API, USPS Notice 123, the DMM and the Postal Bulletin, the FedEx 2027 Service Guide PDF, CBSA tariff pages and customs notices, and the CRA. Vendor and blog pages are labelled as weak. The shared web-search budget ran out partway through. Because of that I could not check these: customs-broker and ISF fees, the UPS daily Ground rate table (UPS blocks downloads), YunExpress per-kg prices, and the Canadian steel-derivative surtax schedule.

## Q7. Knock-down (KD) design: parcel maths and downsides

**Answer**

*Carrier rules for the first selling season*
- **UPS.** The 2027 general rate increase (GRI) averages 5.9% and takes effect **21 Dec 2026**. The Additional Handling minimum billable weight rises from **40 to 50 lb**. Other changes:
  - Zone 2 Additional Handling (weight): $46.50 to $50.50.
  - Residential surcharge: $6.50 to $7.10.
  - Residential delivery-area surcharge: $6.55 to $7.15.
  - Ground minimum charge: $11.99 to $12.70.
  - Commercial Large Package, Zone 7+: $286 to $330.
  - A new origin-ZIP "surge fee" applies to some Ground shipments.
  - The 2026 GRI was also 5.9%. Since 26 Jan 2026, a cube over 10,368 in³ also triggers Additional Handling.
- **FedEx.** The 2027 GRI averages 5.9% and takes effect **4 Jan 2027**.
  - Dimensional (dim) divisor: **139**.
  - Additional Handling triggers: longest side >48 in, second side >30 in, length + girth >105 in, cube >10,368 in³, or actual weight >50 lb. A **50-lb minimum billable weight** applies.
  - Additional Handling (dimension) fee: $31.75 in Zone 2, $41.25 in Zones 5–6, $43.75 in Zone 7+.
  - Oversize applies above 130 in length + girth: $270 in Zone 2, $345 in Zones 5–6, with a 90-lb minimum.
  - Home Delivery residential surcharge: $6.90.
- **USPS Ground Advantage (commercial).** Since **12 Jul 2026** the dim divisor is **139** (down from 166). It applies only to parcels over 1 ft³ (1,728 in³), and each dimension is rounded up to the next inch.
  - Nonstandard fees: +$4.50 for length >22–30 in, +$10 for length >30 in, +$21 for volume >2 ft³.
  - Cubic pricing: up to 1 ft³, 20 lb and 22 in longest side.
  - The July 2026 change raised commercial Ground Advantage prices by 11.8% on average (Federal Register, snippet).
  - Temporary peak prices run **4 Oct 2026 to 17 Jan 2027**. Examples: +$7.70 for Zones 5–9 at 26–70 lb; +$1.75 for Zones 5–9 at 11–25 lb.

*Worked example.* Carton sizes are illustrative assumptions, not measured products. Prices are FedEx Ground 2027 list rates before fuel, the residential surcharge and any discount. USPS prices are Notice 123 commercial rates, which include the peak surcharge and nonstandard fees.

| Carton | Size (in) / actual weight | Billable (FedEx/UPS → USPS) | FedEx Z2 / Z5 / Z8 | USPS GA Z2 / Z5 / Z8 |
|---|---|---|---|---|
| Countertop cabinet, assembled | 22×14×20 = 6,160 in³; 17 lb | 45 lb → 45 lb, +$21 fee | $29.86 / $52.54 / $87.85 | $67.93 / $111.55 / $166.71 |
| Countertop cabinet, KD | 22×15×6 = 1,980 in³; 17 lb | 17 lb → 17 lb | $19.69 / $25.63 / $39.38 | $17.34 / $24.26 / $37.17 |
| LED perfume display shelf, assembled | 28×13×24 = 8,736 in³; 12 lb | 63 lb → 63 lb, +$25.50 fees | $34.07 / $63.34 / $106.47 | $83.06 / $137.73 / $211.62 |
| LED perfume shelf, KD | 26×11×4 = 1,144 in³; 12 lb | 12 lb → 12 lb, +$4.50 fee (26 in long) | $18.28 / $22.67 / $31.63 | $19.40 / $25.11 / $34.98 |
| Small acrylic riser, assembled | 17×11×9 = 1,683 in³; 4 lb | 13 lb → 4 lb (under 1 ft³) | $18.29 / $23.10 / $33.37 | $9.99 / $13.89 / $19.06 |
| Small acrylic riser, flat/nested | 17×11×3; 4 lb | 5 lb → 4 lb | $14.95 / $19.73 / $23.14 | same as assembled |

What the table shows:
- **KD roughly halves Zone 5 cost for cabinet-type goods.** On FedEx the cabinet falls from $52.54 to $25.63 and the shelf from $63.34 to $22.67. On USPS the savings are $87 (cabinet) and $113 (shelf).
- **For small items KD matters only on UPS/FedEx.** USPS applies no dim weight below 1 ft³.
- **Design rules for cartons:**
  - Keep the longest side ≤22 in to avoid the USPS fee.
  - Keep the longest side ≤48 in, length + girth ≤105 in, and cube ≤10,368 in³ to avoid UPS/FedEx Additional Handling (and its 50-lb minimum).
  - Keep the volume ≤1,728 in³ where possible, so USPS charges by actual weight.
  - Keep actual weight ≤50 lb.
- **Floor-standing cabinets.** An assembled 66×18×16 in carton has 134 in length + girth. That triggers FedEx Oversize ($270–$345 plus a 90-lb minimum) on top of the base rate. Split into flat panels of 48 in or less, it escapes the surcharge.
- **USPS is no longer the cheap route for big, light boxes.** Since July 2026 its divisor is also 139, and heavy Ground Advantage weights are expensive at peak.
- **KD does not lower US duty.** Under the general classification rules (GRI 2(a)), unassembled goods are classified as the finished article. This is background knowledge I did not re-check. KD does cut ocean and storage cubic volume (see Q9).

*Downsides.* Evidence for premium KD acrylic is mixed:
- Wicked Brick, a flat-packed acrylic case with screws and metal cubes, scores **TrustScore 2.7/5 from 1,252 reviews**. Reviews from June–July 2026 describe misaligned panels ("had to file and cut the case"), pre-drilled holes that didn't line up, cracked corners and missing parts.
- Specialist reviewers rate assembly as "quite simple". One minifigure case took about 10 minutes; a helmet case took over 30 minutes and came without instructions (snippets).
- Other acrylic-case reviews report cracks at screw points from over-tightening, panels of uneven thickness, and protective film that is hard to peel (snippets).
- Some suppliers ship KD specifically "to avoid damages" (FixtureDisplays, vendor claim, snippet).
- Implications for a premium store:
  - Use tool-free or captive-hardware joints and pre-fitted LED connectors.
  - Ship spare screws.
  - Factory QC must check that panels fit (hole alignment, panel thickness).
  - Tempered-glass doors still need heavy protection, even when flat.
- I found no well-evidenced example of a premium KD storage product that reviews strongly.

**Confidence:** High for carrier rules and rates (primary documents). Medium for the carton sizes (assumed). Medium-low for review evidence.

**Sources**
- https://www.logisticsmgmt.com/article/ups_announces_5.9_average_rate_increase_for_2027_effective_december_21 [opened]
- https://www.lojistic.com/blog/ups-rate-increase [opened; consultant]
- https://www.shipscience.com/carrier-updates/ups-2027-general-rate-increase/ [opened; consultant]
- https://www.easyship.com/blog/ups-surcharges [snippet; Jan 26 2026 cube rule; 2026 Additional Handling $30–$40.50]
- https://www.fedex.com/content/dam/fedex/us-united-states/services/Service_Guide_2027_preview.pdf [opened; rates p.119–120, surcharges, divisor 139]
- https://about.usps.com/postal-bulletin/2026/pb22705/html/updt_001.htm [opened]
- https://pe.usps.com/text/dmm300/283.htm [opened]
- https://pe.usps.com/text/dmm300/Notice123.htm [opened; effective 4 Oct 2026]
- https://about.usps.com/newsroom/national-releases/2026/0825-usps-announces-temporary-price-change-for-2026-holiday-shipping-season.pdf [opened]
- https://www.govinfo.gov/content/pkg/FR-2026-05-15/html/2026-09785.htm [snippet; 11.8%]
- https://www.trustpilot.com/review/wickedbrick.com?page=6 [opened]
- https://brickset.com/article/74775/review-wicked-brick-display-case-for-75322-at-st [snippet]
- https://www.brickfanatics.com/lego-star-wars-helmet-display-case-review [snippet]
- https://www.wayfair.com/FixtureDisplays--Clear-Cabinet-Acrylic-Display-Removable-Shelf-Case-Plexiglass-Showcase-with-Lock-and-Key-Transparent-14604-L27-K~FXTU2897.html [snippet; returned HTTP 429 when opened]

## Q9. Logistics

**Answer**

*Container freight, China to the US West Coast.* Rates are high in late 2026:
- Freightos FBX01, Asia to US West Coast: about **$7,100/FEU** (1 Dec 2026). Prices are about $5,000/FEU above pre-peak (May) levels.
- Freightos FBX03, Asia to US East Coast: about $9,000/FEU.
- Freightos, 8 Dec: about $6,824/FEU West Coast (snippet).
- Drewry WCI, Shanghai to Los Angeles: **$6,696/FEU** (3 Dec, via ShipUniverse, snippet).
- Xeneta, Far East to US West Coast: $7,484/FEU (3 Dec, snippet).

*LCL (small shipments by sea)*
- **Gateway Lines** (vendor, weak), Shanghai to Los Angeles, 1 CBM CFS-to-CFS (warehouse to warehouse): **$501.82** (2 Nov 2026), about 18 days.
  - Ocean freight is $208 of that; the rest is surcharges and destination CFS charges.
  - Billing is weight/measure: 1 CBM or 1,000 kg, whichever is greater.
  - Excluded: China pickup, ISF filing, customs entry, duty and US delivery.
- **Sino-Shipping** (vendor, weak), December 2026: LCL about **$180/CBM** base; air (1,000 kg+) $11.30/kg; express $26.12/kg.
- **Per kg.** For light goods at about 150 kg/CBM, $501.82/CBM works out to roughly $3.35/kg (my calculation).

*Per-unit freight for the Q7 cartons (my calculation)*
| Carton | Units per CBM | LCL cost per unit at $501.82/CBM |
|---|---|---|
| KD cabinet | 30.8 | **$16.28** |
| Assembled cabinet | 9.9 | **$50.66** |
| KD LED shelf | 53 | **$9.41** |
| Assembled LED shelf | 7.0 | **$71.84** |

The unit counts assume perfect packing.

*Air freight.* Freightos China to North America: **$10.75/kg** (1 Dec 2026), the highest since May 2022; $10.33/kg on 8 Dec (snippet). For a 7.7 kg KD cabinet that is about $83 airport-to-airport, before customs and delivery. I used the standard 1:6000 volumetric rule here, which is an assumption.

*US 3PLs for small sellers*
- **Simpl Fulfillment** (published rates; page modified 9 Dec 2026):
  - From **$7 per order**, including up to 3 picks, standard packaging and postage, priced by weight.
  - Storage per month: $3 small bin, $5 large bin, $15 shelf, **$40 pallet**.
  - Receiving is free if the shipment meets their rules; otherwise $45 per person-hour.
  - No setup fee. **$750 monthly minimum** (you pay the difference). 3-month terms that renew automatically.
- **ShipBob:** storage $5 per bin, $10 per shelf, $40 per pallet per month. Receiving is a flat fee for the first two hours (amount not stated). Third-party sources cite a $275/month minimum and a $975 setup fee (snippet, weak).
- **ShipMonk:** no public rate card. Monthly minimum = monthly orders × first-pick fee × 0.8.
- **Red Stag** (bulky-goods specialist): explicitly no public rate card.
- **Industry survey** (The Fulfillment Advisor, 2025, 600+ warehouses, reported by Fulfill.com, a 3PL marketplace, so vendor framing):
  - Receiving: $10.52 per pallet; $39.88 per hour.
  - Storage: $20.17 per pallet per month; $3.08 per bin.
  - Pick and pack: $3.20 first item; $0.48 each additional item.
  - Average monthly minimum: $517.
- **KD and storage cost.** Assuming about 1.5 m³ per pallet, a pallet holds about 46 KD cabinets versus about 15 assembled ones. At $40 per pallet, that is about $0.87 versus $2.67 per unit per month (my calculation).
- **Last mile:** see the Q7 table.

*Shipping direct from China to the customer*
- Air DDP lines (seller pays duty) take about 6–12 business days (SFC, vendor, June 2026; YunExpress page, snippet). Sea DDP takes 25–40 days. Express courier takes 3–7 days.
- YunExpress lines use a volumetric divisor of **8,000** (cm³/kg). Its opened US cosmetic line caps parcels at 5 kg and gives no prices.
- I found **no 2026 YunExpress or other per-kg DDP price list for the US**. A generic vendor estimate is $4–10/kg for air DDP and $1.9–3.9/kg for sea DDP (weak, snippet).
- Since de minimis ended, every China-direct parcel pays the full duty stack (Q10). Two postal rules:
  - Duty must be prepaid (DDP) for postal shipments ≤$2,500 (since 24 Jul 2026).
  - From **20 Jan 2027**, postal shipments that owe Chapter 99 duties, including the forced-labour tariff, need a Type 13 or formal customs entry.
- Bulky cabinets are a poor fit for direct shipping from China. An assembled cabinet carton weighs 12.6 kg at the 8,000 divisor, versus 7.7 kg actual for the KD version.

**Confidence:** Medium for ocean and air indexes (several sources agree). Low–medium for LCL (vendor pages). Medium for 3PL fees. Low for China-direct prices (not found).

**Sources**
- https://www.freightos.com/freight-resources/new-tariffs-could-spur-more-frontloading-december-1-2026-update/ [opened]
- https://www.shipuniverse.com/news/drewry-world-container-index-jumps-7-as-asia-europe-freight-rates-surge-up-to-16/ [snippet]
- https://www.ajot.com/news/xeneta-weekly-ocean-container-shipping-market-update-december-4-2026 [snippet; returned 403 when opened]
- https://gatewaylines.com/news/november-2026-lcl-rates-us-subtitle [opened; vendor]
- https://www.sino-shipping.com/country-guides/shipping-from-China-to-usa/ [opened; vendor]
- https://www.sino-shipping.com/zh/lane-tracker/2026-12/ [opened; vendor]
- https://www.simplfulfillment.com/pricing [opened]
- https://www.shipbob.com/ecommerce-fulfillment/fulfillment-costs/ [opened]
- https://fitsmallbusiness.com/shipbob-review/ [snippet]
- https://www.shipmonk.com/pricing [opened]
- https://redstagfulfillment.com/pricing/ [opened]
- https://fulfill.com/3pl-pricing [opened; vendor]
- https://www.yunexpress.com/our-solutions/b2c/35 [opened]
- https://www.sendfromchina.com/NewsCenter/china-to-us-ddp-shipping-guide.html [opened; vendor]
- https://welltrans-logistics.com/?p=5451 [snippet; weak]
- https://zonos.com/us-tariff-updates [opened]

## Q10. US import duty as of 11 Dec 2026 (China origin)

**Answer**

*Measures in force*
- **IEEPA tariffs: ended.** The Supreme Court ruled 6–3 on 20 Feb 2026 that IEEPA does not authorise tariffs. IEEPA duties stopped at 12:00 a.m. on 24 Feb 2026. Refunds go through CBP's administrative process; one source says $128.4bn had been certified as of 5 Nov (weak).
- **Section 122 surcharge: expired.** The 10% surcharge ran from 24 Feb to **24 Jul 2026**. A proposed class action seeking refunds was filed on 2 Dec 2026 (weak).
- **Section 301 forced-labour tariff (new): 12.5%** on China under heading **9903.05.31**, from **24 Jul 2026** (USTR final action of 23 Jul; CSMS #69326983).
  - It applies **on top of** the existing China Section 301 duties.
  - Goods covered by Section 232 (metals, wood products, vehicles) are exempt under 9903.05.90.
- **Original China Section 301 lists remain:** Lists 1–3 at +25% (for example 9903.88.03); List 4A at +7.5% (9903.88.15). The 178 product exclusions are extended to 9 Jan 2027.
- **Section 232 metals.** Proclamation 11021 took effect 6 Apr 2026 and charges duty on the **full customs value**, not just metal content.
  - Annex I-A: 50%. Annex I-B: 25%.
  - Goods outside HTS chapters 72/73/74/76 are excluded if metal is under 15% of their weight.
- **Section 232 wood.** Kitchen cabinets and vanities: 25%. Upholstered wood seating: 25%. Under Proclamation 11000, these rise to **50% and 30% on 1 Jan 2027**. I found no further delay.
  - China-wide anti-dumping/countervailing rates: wooden cabinets and vanities **251.64%**; wooden bedroom furniture 216.01% (secondary source).
  - Classification risk: avoid marketing or designing a wooden "cabinet" as a fitted kitchen or bath cabinet.
- **Proposed, not in force.** USTR's Section 301 "excess capacity" action of 25 Nov 2026 would put **up to 20%** on Chinese goods, net of the forced-labour duty, so about +7.5 points for most goods.
  - Annex A goods: up to 10%. Annex B goods: exempt.
  - The rate could go up to 40%.
  - Comments are due 5 Jan 2027; hearings start 25 Jan 2027; final action expected early 2027.
  - The separate Phase One investigation (opened Oct 2025) has no determination yet.
- **De minimis: suspended for all countries.** Suspended since 29 Aug 2025 under EO 14324 and continued by EO 14388. The Court of International Trade upheld the suspension on 13 Aug 2026. The exemption is repealed by statute from **1 Jul 2027**.
- **Fees** (fiscal year 2027, from 1 Oct 2026):
  - Merchandise processing fee (MPF): 0.3464%, minimum **$34.58**, maximum $670.86. Informal-entry MPF: $2.77.
  - Harbor maintenance fee (ocean shipments): 0.125%.
  - Broker and ISF fees: not verified (search budget exhausted).
- **CPSC certificate eFiling** has applied since 8 Jul 2026 (secondary source).

*Duty stack by product.* Base rates are from the USITC HTS API. The stacks come from the CBP HTS reference file of 9 Nov 2026, via the Wove tariff site.

| Product | Likely HTSUS | Base | Additions | Total |
|---|---|---|---|---|
| Steel-frame countertop cabinet | 9403.20.00 (.86/.90) | Free | +25% (List 3) +12.5% (forced labour); no Section 232 shown | **37.5%** |
| Mainly-MDF countertop cabinet | 9403.60.80.93 | Free | +25% +12.5% | **37.5%** (not a kitchen cabinet) |
| Acrylic display case or riser (household article) | 3924.90.56 / 3926.90.99 | 3.4% / 5.3% | +7.5% (List 4A) +12.5% | **23.4% / 25.3%** |
| Acrylic display cabinet classed as plastic furniture | 9403.70.80 | Free | +25% +12.5% | **37.5%** |
| Wooden watch box, textile-lined / unlined | 4420.90.65 / 4420.90.45 | Free / 4.3% | +25% +12.5% | **37.5% / 41.8%** |
| LED display or luminaire | 9405.21.80 (or 9403 if lighting is secondary to the cabinet) | 3.9% | +25% +12.5% | **41.4%** |
| Steel organizer (household article) | 7323.99.90 | 3.4% | +25% (Section 232 Annex I-B, full value) +25% (List 3); forced-labour exempt | **53.4%** |

Practical points:
- Classification decides between roughly 23% and 41%.
- Steel household articles are the worst case, at 53.4%.
- If the excess-capacity proposal is finalised at 20%, most rows rise by about 7.5 points.

*Canada note*
- **MFN duty.** China-origin goods pay MFN rates (China is not in Canada's preferential GPT scheme; background knowledge).
  - 9403.20.00 metal furniture, including cabinets and showcases: **8%**.
  - 9403.60.10 domestic wooden furniture: 9.5%.
  - 9403.70.10 domestic plastic furniture: 9.5%.
  - 3924.90.00 plastic household articles: **6.5%**.
  - 4420.90.00 wooden caskets and cases: 7%.
  - 9405.21.00 LED table luminaires: 7%.
- **Surtaxes.** The China EV surtax was repealed from 1 Mar 2026.
  - The China Surtax Order (2024) steel/aluminium surtax is still referenced as in force in CBSA notice CN25-33 (updated 22 Jul 2026).
  - A 25% surtax on listed steel derivative goods from all countries has applied since 26 Dec 2025. Only one steel surtax applies per good.
  - I could not check whether furniture or 7323 goods are on these schedules.
- **Sales tax.** GST 5%. HST 13% in Ontario; 14% in Nova Scotia (since 1 Apr 2025).
- **Low-value thresholds.** By mail or courier from non-CUSMA countries, duty and tax apply above **CA$20**. Shipments from the US or Mexico by courier are duty- and tax-free up to CA$40 and duty-free up to CA$150. Whether that CA$150 duty relief covers China-origin goods shipped from a US 3PL is not confirmed; check CBSA Customs Notice CN20-18.

**Confidence:** High for the forced-labour 301, IEEPA/Section 122 status, de minimis and fees (primary sources). Medium-high for the per-code stacks (secondary tool built on the CBP file). Medium for the Section 232 wood status after November 2026 and for the excess-capacity outcome.

**Sources**
- https://ustr.gov/about/policy-offices/press-office/press-releases/2026/july/ustr-takes-action-forced-labor-section-301-investigations [opened]
- https://content.govdelivery.com/accounts/usdhscbp/bulletins/421d887 [opened; CSMS #69326983]
- https://globaltradealert.org/blog/forced-labour-section-301-final-action [opened]
- https://www.hklaw.com/en/insights/publications/2026/07/and-the-tariff-beat-goes-on [opened]
- https://zonos.com/us-tariff-updates [opened]
- https://www.troutman.com/insights/supreme-court-strikes-down-ieepa-tariffs-trump-responds-with-section-122-global-surcharge/ [snippet]
- https://unbiasedheadlines.com/fact-finders/tariff-refunds [snippet; weak]
- https://hts.usitc.gov/reststop/search?keyword=9403.20 [opened; also 9903.88.03 and other codes]
- https://tariffs.wove.com/us/tariff/9403.20.00 [opened; also pages for 7323.99.90, 3924.90.56, 4420.90.65.00, 9405.21.80]
- https://www.afslaw.com/perspectives/customs-import-compliance-blog/the-president-signs-proclamation-overhauling-section [opened]
- https://strixsmart.com/resources/blog/section-232-derivatives-50-percent [opened]
- https://www.federalregister.gov/documents/full_text/html/2026/01/09/2026-00327.html [snippet; Proclamation 11000]
- https://gingercontrol.com/industries/furniture-home [opened; secondary]
- https://ustr.gov/about/policy-offices/press-office/press-releases/2026/november/ustr-makes-determinations-and-proposes-actions-14-section-301-investigations-relating-structural [opened]
- https://www.cov.com/news-and-insights/insights/2026/12/ustr-announces-findings-and-calls-for-comments-on-new-tariffs-in-section-301-investigation-on-excess-capacity [opened]
- https://www.bdo.com/insights/tax/ustr-extends-china-section-301-product-exclusions-and-vietnam-ip-investigation-timeline [snippet]
- https://www.livingstonintl.com/cbp-to-increase-user-fees-for-fiscal-year-2027-effective-october-1-2026/ [opened]
- https://www.cbsa-asfc.gc.ca/trade-commerce/tariff-tarif/2026/html/00/ch94-eng.html [opened; also ch39 and ch44]
- https://www.cbsa-asfc.gc.ca/publications/cn-ad/cn25-33-eng.html [opened]
- https://www.cbsa-asfc.gc.ca/publications/cn-ad/cn24-32-eng.html [opened]
- https://www.cbsa-asfc.gc.ca/services/cusma-aceum/lvs-efv-eng.html [opened]
- https://www.canada.ca/en/revenue-agency/services/tax/businesses/topics/gst-hst-businesses/charge-collect-which-rate.html [opened]

## Biggest uncertainties in this angle
- **Product classification.** Furniture, plastic article or luminaire moves the total duty between 23% and 41%. Get a CBP binding ruling or a broker's opinion on the hero SKUs.
- **Early-2027 tariff changes.** The excess-capacity 301 outcome (+7.5 to +27.5 points) and the 1 Jan 2027 Section 232 wood step-up are both pending.
- **Real carton sizes and weights** of the chosen SKUs. Parcel costs are very sensitive to the 22-in, 1-ft³, 48-in and 50-lb thresholds.
- **Gaps from the exhausted search budget:**
  - Discounted carrier rates (Shopify Shipping, ShipStation) and fuel surcharges (about 29% reported, snippet).
  - LCL all-in costs, including entry, ISF and delivery to the warehouse.
  - China-direct DDP per-kg prices.
  - Customs-broker fees.
