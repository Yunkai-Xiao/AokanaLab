# Uptrend Analyzer Report

**Generated:** 2026-11-25 10:06:28
**Data Source:** Monty's Uptrend Ratio Dashboard (GitHub CSV)
**API Key Required:** No

---

## Overall Assessment

| Metric | Value |
|--------|-------|
| **Composite Score** | **19.7/100** |
| **Zone** | 🔴 Bear |
| **Zone Detail** | Bear |
| **Zone Proximity** | **Near boundary: -0.3 points from 20 (below)** |
| **Exposure Guidance** | Capital Preservation (0-30%) |
| **Warning Penalty** | -3 (raw: 22.7/100) |
| **Active Warnings** | 1: SECTOR DIVERGENCE WARNING |
| **Strongest Component** | Sector Rotation (46/100) |
| **Weakest Component** | Market Breadth (Overall) (12/100) |
| **Data Quality** | Complete (5/5 components) |
| **Confidence** | High (moderate, Both regime coverage) |

> **Guidance:** Severe breadth deterioration. Maximum defensive posture.

---

## Active Warnings

### SECTOR DIVERGENCE WARNING
> Significant divergence detected within sector groups. Some sectors within the same group are moving in opposite directions, suggesting hidden risk beneath the averages.

- Verify individual sector trends before entering positions
- Avoid sectors diverging from their group majority
- Monitor for group convergence or further deterioration

---

## Current Market Snapshot

| Metric | Value |
|--------|-------|
| Uptrend Ratio | 13.2% |
| 10-Day MA | 15.8% |
| Trend | down |
| Slope | -0.0112 |
| Distance from 37% (Overbought) | -23.8pp |
| Distance from 9.7% (Oversold) | +3.5pp |
| Date | 2026-11-24 |

---

## Component Scores

| # | Component | Weight | Score | Contribution | Signal |
|---|-----------|--------|-------|--------------|--------|
| 1 | **Market Breadth (Overall)** | 30% | ░░░░ 12 | 3.6 | VERY WEAK: 13.2% uptrend ratio, trend down |
| 2 | **Sector Participation** | 25% | █░░░ 28 | 7.0 | NARROW: 0/11 sectors uptrending, spread 29.9% |
| 3 | **Sector Rotation** | 15% | ██░░ 46 | 6.9 | BALANCED: Cyclical-Defensive gap -2.7pp |
| 4 | **Momentum** | 20% | ░░░░ 18 | 3.6 | NEGATIVE MOMENTUM: slope=-0.0116, strong decelerating |
| 5 | **Historical Context** | 10% | ░░░░ 16 | 1.6 | HISTORICALLY LOW: 13.2% at 15.5th percentile historically |

---

## Component Details

### 1. Market Breadth (Overall)

- **Uptrend Ratio:** 13.2%
- **10-Day MA:** 15.8%
- **Trend:** down
- **Slope:** -0.0112
- **Trend Adjustment:** -5

### 2. Sector Participation

- **Uptrending Sectors:** 0/11
- **Count Score:** 0/100
- **Spread:** 29.9% (score: 70/100)
- **Overbought (>37%):** 0 sectors ()
- **Oversold (<9.7%):** 5 sectors (Financial, Industrials, Basic Materials, Utilities, Energy)

### 3. Sector Rotation

- **Cyclical Avg:** 13.4%
- **Defensive Avg:** 16.1%
- **Commodity Avg:** 0.8%
- **Cyclical-Defensive Gap:** -2.7pp
- **Divergence Warning:** YES (penalty: -5)
  - **Defensive Divergence:** std=0.1106, spread=0.2854

**Cyclical Sectors:**

| Sector | Ratio | Trend | Slope |
|--------|-------|-------|-------|
| Technology | 15.1% | Down | -0.0086 |
| Consumer Cyclical | 14.7% | Down | -0.0101 |
| Communication Services | 21.0% | Down | -0.0104 |
| Financial | 8.0% | Down | -0.0173 |
| Industrials | 8.0% | Down | -0.0111 |


**Defensive Sectors:**

| Sector | Ratio | Trend | Slope |
|--------|-------|-------|-------|
| Utilities | 1.3% | Down | -0.0013 |
| Consumer Defensive | 22.9% | Down | -0.0038 |
| Healthcare | 29.9% | Down | -0.0121 |
| Real Estate | 10.2% | Down | -0.0147 |


**Commodity Sectors:**

| Sector | Ratio | Trend | Slope |
|--------|-------|-------|-------|
| Energy | 0.0% | Down | -0.0020 |
| Basic Materials | 1.5% | Down | -0.0103 |


### 4. Momentum

- **Raw Slope:** -0.0112 
- **Smoothed Slope (EMA(3)):** -0.0116 (score: 30/100)
- **Acceleration (10v10):** -0.010394 (strong_decelerating, score: 10/100)
- **Sector Slope Breadth:** 0/11 positive (score: 0/100)

### 5. Historical Context

- **Current Ratio:** 13.2%
- **Percentile Rank:** 15.5th
- **Historical Range:** 1.1% - 44.3%
- **Historical Median:** 23.2%
- **30-Day Avg:** 20.3%
- **90-Day Avg:** 20.5%
- **Data Points:** 847 (2023-08-11 to 2026-11-24)
- **Confidence:** High (sample: moderate, regime: Both, recency: balanced)

---

## Sector Heatmap

| Rank | Sector | Ratio | Count/Total | 10MA | Trend | Slope | Status |
|------|--------|-------|-------------|------|-------|-------|--------|
| 1 | Healthcare | 29.9% | 118/395 | 28.5% | Down | -0.0121 | Normal |
| 2 | Consumer Defensive | 22.9% | 27/118 | 21.4% | Down | -0.0038 | Normal |
| 3 | Communication Services | 21.0% | 21/100 | 24.3% | Down | -0.0104 | Normal |
| 4 | Technology | 15.1% | 56/370 | 17.7% | Down | -0.0086 | Normal |
| 5 | Consumer Cyclical | 14.7% | 41/278 | 16.3% | Down | -0.0101 | Normal |
| 6 | Real Estate | 10.2% | 13/128 | 15.1% | Down | -0.0147 | Normal |
| 7 | Financial | 8.0% | 47/588 | 13.3% | Down | -0.0173 | Oversold |
| 8 | Industrials | 8.0% | 29/364 | 12.7% | Down | -0.0111 | Oversold |
| 9 | Basic Materials | 1.5% | 2/130 | 4.0% | Down | -0.0103 | Oversold |
| 10 | Utilities | 1.3% | 1/75 | 1.8% | Down | -0.0013 | Oversold |
| 11 | Energy | 0.0% | 0/152 | 2.2% | Down | -0.0020 | Oversold |

---

## Recommended Actions

**Zone:** Bear (Bear)
**Exposure Guidance:** Capital Preservation (0-30%)

- Maximum cash (70-100%)
- Exit most equity positions
- Only ultra-high-conviction holdings
- Consider hedges (inverse ETFs, puts)
- Wait for breadth recovery before re-entry

---

## Methodology

This analysis uses Monty's Uptrend Ratio Dashboard data to assess market breadth health.
The dashboard tracks ~2,800 US stocks across 11 sectors, measuring the percentage in uptrends.

**5-Component Scoring System (0-100, higher = healthier):**

1. **Market Breadth (30%):** Overall uptrend ratio level and trend direction
2. **Sector Participation (25%):** Number of uptrending sectors and spread uniformity
3. **Sector Rotation (15%):** Cyclical vs Defensive vs Commodity balance
4. **Momentum (20%):** Slope direction, acceleration, and sector slope breadth
5. **Historical Context (10%):** Percentile rank in historical distribution

**Key Thresholds (Monty's Dashboard):** Overbought = 37%, Oversold = 9.7%

For detailed methodology, see `references/uptrend_methodology.md`.

---

**Disclaimer:** This analysis is for educational and informational purposes only. Not investment advice. Past patterns may not predict future outcomes. Conduct your own research and consult a financial advisor before making investment decisions.
