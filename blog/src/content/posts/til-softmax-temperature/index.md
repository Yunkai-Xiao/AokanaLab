---
title: Temperature doesn't change which token is most likely
description: Dividing logits by T keeps their ranking, so greedy decoding ignores temperature entirely.
date: 2026-12-06T18:49:00Z
type: note
tags: [llm, til]
---

Temperature scales every logit by the same factor $1/T$. A positive scale never changes the order, so the
arg-max token is the same at every temperature. Greedy decoding gives the same output whether you set $T$ to 0.2 or
to 2.

Temperature only matters once you **sample**. Then it sets how much probability flows from the top token to the
rest. That's also why "temperature = 0" in most APIs is really "use greedy" rather than literally dividing by zero.

Try it in the [temperature playground](/lab/temperature-playground/).
