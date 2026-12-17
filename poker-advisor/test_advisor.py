import unittest

from advisor import analyze, card, hand_range, strength


def score(text):
    return strength(tuple(map(card, text.split())))


class AdvisorTests(unittest.TestCase):
    def test_ranking(self):
        ordered = [
            "As Jd 9c 8h 5d 4s 2s", "As Ad Qc 8h 5d 4s 2s",
            "As Ad Qc Qh 5d 4s 2s", "As Ad Ac Qh 5d 4s 2s",
            "As 2d 3c 4h 5d 9s Js", "As Js 9s 8s 5s 4d 2c",
            "As Ad Ac Kh Kd Kc 2s", "As Ad Ac Ah Kd 4s 2s",
            "As 2s 3s 4s 5s 9h Jh",
        ]
        evaluated = list(map(score, ordered))
        self.assertEqual(evaluated, sorted(set(evaluated)))
        self.assertGreater(score("As 2d 3c 4h 5d 6s Js"), evaluated[4])
        self.assertEqual(evaluated[6], (6, 12, 11))
        self.assertEqual(score("As Ad Qc Qh Kd Ks 2s"), (2, 12, 11, 10))

    def test_ranges(self):
        self.assertEqual(len(hand_range("QQ+,AKs,AQo+")), 18 + 4 + 24)
        self.assertEqual(len(hand_range("any")), 1326)

    def spot(self):
        return dict(hand=["Ah","Ad"], board=["Ac","As","Kc","7d","2d"],
                    pot=150, invested=10, stack=200,
                    opponents=[dict(invested=50, stack=200)],
                    min_raise_to=90, raises=[dict(to=100, calls_with=["any"])])

    def test_value_raise_incremental_cost(self):
        result = analyze(self.spot())
        self.assertEqual(result["action"], "raise to 100")
        self.assertEqual(result["estimated_chip_ev"], {"fold":0, "call 40":150, "raise to 100":200})
        self.assertEqual(result["deals"], 990)

    def test_pure_bluff_and_fold(self):
        s = self.spot()
        s.update(hand=["3c","2c"], board=["5s","8d","Jh","Qc","Ks"])
        s["opponents"][0]["range"] = "AA"
        self.assertEqual(analyze(s)["action"], "fold")
        s["raises"][0]["calls_with"] = ["none"]
        self.assertEqual(analyze(s)["estimated_chip_ev"]["raise to 100"], 150)

    def test_split_three_way_and_card_removal(self):
        s = self.spot()
        s.update(hand=["2h","3h"], board=["Ts","Js","Qs","Ks","As"],
                 pot=90, invested=0, opponents=[dict(invested=0, stack=200, range="AA"),
                                                dict(invested=0, stack=200, range="KK")],
                 raises=[])
        result = analyze(s, samples=32)
        self.assertEqual(result["estimated_chip_ev"]["check"], 30)
        self.assertEqual(result["tie_pct"], 100)
        s["opponents"][0]["range"] = "AsAd"
        with self.assertRaises(ValueError):
            analyze(s)

    def test_illegal_raise_and_side_pot(self):
        s = self.spot()
        s["raises"][0]["to"] = 80
        with self.assertRaises(ValueError):
            analyze(s)
        s["stack"] = 15
        with self.assertRaises(ValueError):
            analyze(s)

    def test_preflop_unrestricted_heads_up(self):
        s = self.spot()
        s["board"] = []
        result = analyze(s, samples=1000)
        self.assertTrue(78 < result["equity_pct"] < 92)


if __name__ == "__main__":
    unittest.main()
