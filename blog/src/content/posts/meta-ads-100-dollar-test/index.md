---
title: What $100 of Meta ads can and can't tell you
description: Benchmarks and sample-size arithmetic show that $100 on Meta ads can separate weak creatives and catch broken funnel steps, but cannot prove whether a product is profitable.
date: 2026-12-06T22:27:00Z
tags: [ecommerce, ads, statistics]
---

I spent a day talking with friends about starting an independent online store, wrote down seven things I heard, and researched each one. The full set is in [the overview post](/posts/dtc-store-seven-notes/). This note checks one claim a friend made: "once you've spent about \$100 on Meta ads, you have enough data to see what to improve."

I think in sample sizes, so I checked the claim against published benchmarks and did the arithmetic.

Verdict: half right. \$100 is enough to judge the ad creative and to catch a broken step in the funnel. It is not enough to judge whether the product is profitable.

I have not launched a store, run Meta ads, or bought any of the products mentioned here. This post is arithmetic on other people's benchmarks.

## What \$100 buys

Ad space on Meta is priced by CPM, the cost per thousand impressions. Applying published benchmarks to \$100 shows how small the resulting sample is.

| Basis | Impressions | Link clicks | Purchases |
| --- | --- | --- | --- |
| [Lebesgue](https://lebesgue.io/facebook-ads/meta-ads-benchmarks-by-industry-and-aov) medians: food, beverage and pet stores with orders under \$50 | 12,600 | 150 | 5 |
| Triple Whale ecommerce medians, as reported by [Coupler](https://blog.coupler.io/facebook-ads-statistics/) | 6,600 | 160 | 2 to 3 |
| New store, assumed \$15 CPM, 1% click rate, 1% conversion | 6,700 | 67 | 0 to 1 |

Row 1 uses Lebesgue's medians for food, beverage, and pet stores (a category I looked at separately in [the custom pet products note](/posts/pet-customization-market-map/)) with orders under \$50. The inputs are a \$7.95 CPM, a \$0.67 cost per click, a 12.5% add-to-cart rate, and a 3.23% conversion rate.

Row 2 uses Coupler's report of Triple Whale ecommerce medians: a \$15.06 CPM, a 2.39% click rate, a 1.53% conversion rate, and a \$38.99 cost per purchase.

Rows 1 and 2 are medians across established stores with tested ads and months of tracking data. Neither source states its sample size or period, and both are vendors of ad or analytics software.

Row 3 is my assumption, not a measurement: a \$15 CPM, 1% click rate, and 1% conversion rate. My read is that it is the safer baseline to plan on for a first campaign.

Seasonality also shifts what \$100 buys. [Madgicx](https://madgicx.com/blog/facebook-ads-benchmarks) reports CPMs 25% to 66% higher and click costs 30% to 35% higher from October to December. A December test buys less than a January one.

## Which numbers are readable at this size

At \$100, the top of the funnel has thousands of observations and the bottom has single digits. That determines what you can read and what is mostly noise.

| Metric | Readable at \$100? | Why |
| --- | --- | --- |
| CPM | Yes | Thousands of impressions |
| Link click rate per ad | Roughly | With three ads at about 50 clicks each, a measured 1.5% could be anywhere from 1.1% to 2.0%. A 1% ad and a 2.5% ad separate; a 1.4% ad and a 1.7% ad do not |
| Cost per click | Yes | Follows from the two above |
| Add-to-cart rate | Directionally | About 19 add-to-carts expected at the median rate |
| Conversion rate, cost per purchase, return on ad spend | No | Three purchases from 150 clicks is consistent with a true conversion rate anywhere from 0.4% to 5.8% |

I computed these ranges as 95% intervals from a Poisson count: 3 events span 0.6 to 8.8, and 50 events span about 37 to 66.

Large gaps in click rate separate; small ones do not. Profitability metrics sit at the wrong end of the funnel. Three purchases from 150 clicks leaves the true conversion rate spanning more than an order of magnitude, which makes cost per purchase and return on ad spend unreadable at this budget.

### Zeros carry more information than small counts

Small positive counts are noisy, but an outright zero can still tell you something useful depending on where it happens.

At the 12.5% median add-to-cart rate, 150 clicks should bring about 19 add-to-carts. Zero add-to-carts is not bad luck; the page, price, or offer is failing.

Zero purchases is weaker evidence. A store converting at 1.5% expects about 2.25 purchases from 150 clicks and would see zero about one time in ten (e^-2.25 is about 10.5%).

## Meta's own system is also short of data

My arithmetic is not the only thing short of events. Meta's delivery system runs into the same wall.

Meta's delivery system needs about 50 optimisation events per ad set within 7 days to finish its "learning phase." I could not read Meta's own help page directly; this comes from Meta's help text as quoted by [Lebesgue](https://lebesgue.io/blog/facebook-ads-learning-phase/) and [Madgicx](https://madgicx.com/blog/facebook-campaign-testing), and the 50-event figure is consistent across three secondary sources that quote it.

At \$17 to \$39 per purchase, 50 purchases is \$850 to \$1,950 per ad set per week. A \$100 test therefore runs entirely in the "Learning Limited" state.

Lebesgue describes that label as "a forecast, not a penalty": ads still deliver, but delivery is less stable. Certain edits also restart learning. Per Lebesgue, attributed to Meta, those include any creative change, adding a new ad, or a budget increase above 20%.

## How I would set the test up

Since I have not run this test, what follows is what I would do based on the sources, not proven practice.

1. Write the pass/fail rule before launch—for example, "link click rate above 1.5% and at least 10 add-to-carts." Madgicx's point is to decide the rule in advance; it also notes that a great cost per purchase on three purchases is weak evidence.
2. Run one sales campaign optimised for purchases with broad US targeting. The sources disagree here: Lebesgue advises against switching to add-to-cart optimisation on small budgets, while Madgicx suggests it as an option when purchases are too few. My read is that I would keep purchase optimisation and treat the upstream numbers as my actual readout, though I have no firsthand experience to settle the disagreement.
3. Use three ads with three different angles—for example, a problem, a demonstration, and a testimonial. Three versions of one idea test nothing.
4. Put each ad in its own ad set at about \$7 a day for 5 days. Separate ad sets force even spend. My reasoning is that inside one ad set, Meta tends to send most of the budget to one ad quickly, which leaves the other two short of clicks.
5. Change nothing while it runs. Mid-test edits restart learning on an already tiny sample.

## Reading the result

For context, Lebesgue reports medians across eight industries for stores with orders under \$50: a 1.2% to 1.9% click rate, a 9% to 14% add-to-cart rate, a 2.2% to 3.2% conversion rate, and \$15 to \$20 to acquire a customer. Those are established-store medians, so I would treat them as reference points rather than expectations for a first test.

At \$100, I would read the output as a funnel diagnostic rather than a profit verdict:

| What you see | What it points to | What to change |
| --- | --- | --- |
| Link click rate under 1% on every ad | Creative does not stop the scroll, or the angle is wrong | New angles, not new versions |
| One ad well ahead on click rate | A usable angle | More ads on that angle |
| Clicks but few page views | Slow or broken landing page | Page speed, mobile layout |
| Page views but no add-to-carts | Page does not deliver what the ad promised, or price is wrong | Offer, price, first screen |
| Add-to-carts but no purchases | Shipping cost, delivery time or trust at checkout | Shipping terms, guarantee, payment options |
| Purchases at a cost below margin | Promising, not proven | Repeat at 3 to 5 times the budget before believing it |

I think the last row is the easiest one to misread. Profitable purchases on \$100 are a reason to run a larger test, not proof that the unit economics work.

## Beyond the first \$100

Even a clean first test rarely finds a winning ad.

[Motion's 2026 creative study](https://runneth.com/library/research/creative-benchmarks-2026/) tracked 578,750 creatives across 6,015 advertiser accounts and \$1.29 billion of Meta spend from September 2025 to January 2026. About 5% of creatives became "winners." Among accounts spending under \$10,000 a month, the rate was 4.0%, and those small accounts tested 2.8 new creatives a week.

Motion defines a winner as a creative whose spend is at least 10 times the account's median creative spend and at least \$500. That is a definition about scaling, not about profit.

Using that 4% to 5% hit rate, I worked out a rough range—this is derived arithmetic, not a sourced figure. Three ads have roughly a 1 in 8 chance of containing a winner. Finding one takes about 20 ads on average. At \$35 to \$100 of spend per ad, that comes to \$700 to \$2,000.

So \$100 buys one round of learning, not an answer.

## Why this explains bundle pricing

The acquisition numbers also explain why low-priced stores push multi-packs so hard.

Stores with orders under \$50 pay a median \$15 to \$20 to acquire a customer. The insole store [Stepprs](https://stepprs.com/) sells one pair for \$27 and pushes a five-pack at about \$81.

A single pair leaves about \$10 or less for product, shipping, duty, and fees. The five-pack leaves about \$60. At these acquisition costs, single-unit orders barely leave room to operate. The full teardown is in [the overview post](/posts/dtc-store-seven-notes/).

## Caveats

- All of the benchmarks here come from companies that sell ad or analytics software, and the cost, click, and conversion figures are medians with no stated sample size or period.
- I have not run this test.
- Meta's own documentation could not be read; the 50-event learning-phase figure is consistent across three secondary sources that quote it.
