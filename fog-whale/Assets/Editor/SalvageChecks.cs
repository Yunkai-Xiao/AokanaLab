using System;
using System.Collections.Generic;
using UnityEngine;

public static class SalvageChecks
{
    enum Plan { BankOne, CentreOnly, ReadSea, AlwaysHaul, FourNets, FiveNets, SixNets }

    public static void Run()
    {
        const int seeds = 200;
        int plans = Enum.GetValues(typeof(Plan)).Length;
        int[] wins = new int[plans], capsizes = new int[plans], total = new int[plans];
        var risks = new HashSet<int>();
        var spots = new HashSet<int>();
        var stops = new HashSet<int>();
        var traits = new HashSet<string>();
        for (int seed = 0; seed < seeds; seed++)
        {
            for (int p = 0; p < plans; p++)
            {
                var game = new SalvageRun(seed, seed % 2 == 0);
                var orders = new HashSet<string>();
                do
                {
                    Require(orders.Add(game.OrderKind), "new request each tide");
                    StartChecks(game);
                    while (!game.Capsized && !game.Returned)
                    {
                        int move = Choose(game, (Plan)p);
                        int lane = move % 5, offer = move / 5;
                        var item = game.Offers[offer];
                        int height = game.Height(lane);
                        int before = game.Moment, cash = game.Bank;
                        int oldCrab = CrabValue(game);
                        int predicted = game.Preview(offer, lane);
                        Require(predicted == before + item.Weight * (lane - 2), "physical load preview");
                        bool fragile = height == 1 && game.CargoAt(lane, 0).Id == "bottle" && item.Weight >= 3;
                        string note = game.PreviewNote(offer, lane);
                        if (fragile && Math.Abs(predicted) <= SalvageRun.Limit) Require(note.Contains("碎"), "glass warning before placement");
                        if (game.LoadCount == 0) Require(Math.Abs(predicted) <= SalvageRun.Limit, "safe first net");
                        Require(game.Select(offer) && game.Place(lane), "choose and stow");
                        Require(game.Moment == predicted && game.Height(lane) == height + 1, "stow matches preview");
                        Require(game.CargoAt(lane, height) == item && game.Bank == cash, "landed cargo is still at risk");
                        if (fragile)
                        {
                            traits.Add("glass");
                            Require(game.CargoValueAt(lane, 0) == 0, "heavy load breaks bottom float");
                        }
                        if (oldCrab > 0 && item.Id != "crab")
                        {
                            Require(CrabValue(game) < oldCrab || note.Length == 0, "fresh catch depreciates");
                            if (CrabValue(game) < oldCrab) traits.Add("crab");
                        }
                        if (game.Capsized) break;
                        Require(!game.Place(lane) && !game.Select(offer), "dock decision cannot double load");
                        AssertRisk(game);
                        risks.Add(game.RiskPercent);
                        if (game.RiskPercent > 0 && game.CanShift)
                            Trim(game);
                        bool dock = !game.CanContinue || p == (int)Plan.BankOne ||
                            (p == (int)Plan.CentreOnly && game.LoadCount == 2) ||
                            (p >= (int)Plan.FourNets && game.LoadCount >= 4 + p - (int)Plan.FourNets) ||
                            (p == (int)Plan.ReadSea && game.RiskPercent > 0 && game.DockValue >= 18);
                        if (dock)
                        {
                            if (p == (int)Plan.ReadSea) stops.Add(game.LoadCount);
                            int quote = game.DockValue;
                            int boxes = Count(game, "chest");
                            Require(game.Dock() && !game.Dock() && !game.Continue(), "return is settled once");
                            int extra = game.LastGain - quote;
                            Require(extra >= 4 * boxes && extra <= 9 * boxes, "each sealed box pays its stated range");
                            if (boxes > 0)
                            {
                                Require(game.ResultText.Contains("箱"), "box opening reported");
                                traits.Add("chest");
                            }
                            Require(game.Bank == cash + quote + extra, "bank receives quote and revealed treasure");
                        }
                        else
                        {
                            int risk = game.RiskPercent;
                            int first = game.ForecastWind(0), middle = game.ForecastWind(1), last = game.ForecastWind(2);
                            Require(game.Continue(), "crew can take the next wave");
                            Require(game.Wind == first || game.Wind == middle || game.Wind == last, "wave belongs to forecast");
                            Require(game.Capsized == (Math.Abs(game.Moment) > SalvageRun.Limit), "wave settles before next draw");
                            if (risk == 0) Require(!game.Capsized, "zero risk cannot sink");
                            if (risk == 100) Require(game.Capsized, "certain capsize");
                            if (p == (int)Plan.ReadSea && game.LoadCount >= 4) spots.Add(lane);
                        }
                    }
                    if (game.Capsized)
                    {
                        capsizes[p]++;
                        Require(game.LastGain == 0 && !game.Dock() && !game.Select(0), "lost cargo cannot be sold or reloaded");
                    }
                } while (game.NextTide());
                Require(game.Tide == 3 && game.Finished && !game.NextTide(), "three tides end the voyage");
                if (game.Cleared) wins[p]++;
                total[p] += game.Bank;
            }
        }
        Require(wins[(int)Plan.BankOne] == 0 && wins[(int)Plan.CentreOnly] == 0, "always returning early or stacking centre cannot win");
        Require(wins[(int)Plan.ReadSea] >= seeds / 2, "reading conditions is a viable way to win");
        Require(capsizes[(int)Plan.AlwaysHaul] > seeds / 2, "unconditional greed has real downside");
        Require(total[(int)Plan.ReadSea] > total[(int)Plan.AlwaysHaul], "forecast-aware strategy out-earns unconditional greed");
        for (int p = (int)Plan.FourNets; p <= (int)Plan.SixNets; p++)
            Require(wins[(int)Plan.ReadSea] > wins[p] && total[(int)Plan.ReadSea] > total[p], "adaptive return beats a fixed depth");
        Require(risks.Count == 4 && stops.Count >= 3 && spots.Count >= 3, "different actual risks, return depths and useful lanes");
        Require(traits.SetEquals(new[] { "glass", "crab", "chest" }), "all cargo traits exercised");
        Debug.Log("SalvageChecks PASS, " + seeds + " seeds per policy. Wins [first dock, centre, forecast, greed, 4 nets, 5 nets, 6 nets] " +
            string.Join("/", wins) + "; mean banks " + string.Join("/", Array.ConvertAll(total, n => n / seeds)) +
            "; capsizes " + string.Join("/", capsizes) + "; varied return depths " + stops.Count + ".");
    }

    static void StartChecks(SalvageRun game)
    {
        Require(!game.HasSelection && !game.CanDock && !game.CanContinue, "empty ship must cast a net");
        Require(!game.Place(2) && !game.Select(-1) && !game.ShiftBallast(2), "invalid input is harmless");
        Require(game.CanShift && game.BallastLane == 2 && game.HaulValue == 0, "tide restores cargo space and ballast");
        var a = game.Offers[0]; var b = game.Offers[1];
        Require(a.Id != b.Id && a.Kind != b.Kind && a.Weight != b.Weight, "opening has distinct kinds and weights");
        Require((a.Id == "bottle" || b.Id == "bottle") && (a.Kind == game.OrderKind || b.Kind == game.OrderKind), "opening includes fragile and order motives");
        for (int lane = 0; lane < 5; lane++)
            for (int offer = 0; offer < 2; offer++)
                Require(Math.Abs(game.Preview(offer, lane)) <= SalvageRun.Limit, "all opening placements are safe");
    }

    static int Choose(SalvageRun game, Plan plan)
    {
        double bestScore = double.MinValue;
        int bestMove = -1;
        for (int offer = 0; offer < 2; offer++)
            for (int lane = 0; lane < 5; lane++)
            {
                if (!game.CanPlace(lane) || (plan == Plan.CentreOnly && lane != 2)) continue;
                var item = game.Offers[offer];
                int moment = game.Preview(offer, lane);
                double score = item.Value;
                if (item.Kind == game.OrderKind && game.OrderCount < 2) score += 4;
                if (item.Id == "chest") score += 6;
                if (Math.Abs(moment) > SalvageRun.Limit) score -= 1000;
                score -= .8 * Math.Abs(moment - game.Wind) + .2 * Math.Abs(moment);
                if (game.Height(lane) == 1 && game.CargoAt(lane, 0).Id == "bottle" && item.Weight >= 3) score -= 3;
                if (score > bestScore) { bestScore = score; bestMove = offer * 5 + lane; }
            }
        Require(bestMove >= 0, "available storage");
        return bestMove;
    }

    static void Trim(SalvageRun game)
    {
        int bestRisk = game.RiskPercent, bestLane = -1;
        for (int lane = 0; lane < 5; lane++)
        {
            int predicted = game.PreviewBallast(lane);
            if (Math.Abs(predicted) > SalvageRun.Limit || lane == game.BallastLane) continue;
            int risk = Risk(game, predicted);
            if (risk < bestRisk) { bestRisk = risk; bestLane = lane; }
        }
        if (bestLane >= 0)
        {
            Require(game.ShiftBallast(bestLane) && game.RiskPercent == bestRisk, "ballast changes forecast as previewed");
            Require(!game.CanShift && !game.ShiftBallast(2), "only one ballast shift per tide");
        }
    }

    static int Risk(SalvageRun game, int moment)
    {
        int unsafeWaves = 0;
        for (int strength = 0; strength < 3; strength++)
            if (Math.Abs(moment - game.Wind + game.ForecastWind(strength)) > SalvageRun.Limit) unsafeWaves++;
        return new[] { 0, 33, 67, 100 }[unsafeWaves];
    }

    static void AssertRisk(SalvageRun game)
    {
        if (game.CanContinue) Require(game.RiskPercent == Risk(game, game.Moment) && game.ForecastText.Length > 0, "advertised risk agrees with all equiprobable outcomes");
    }

    static int CrabValue(SalvageRun game)
    {
        int value = 0;
        for (int lane = 0; lane < 5; lane++)
            for (int layer = 0; layer < game.Height(lane); layer++)
                if (game.CargoAt(lane, layer).Id == "crab") value += game.CargoValueAt(lane, layer);
        return value;
    }

    static int Count(SalvageRun game, string id)
    {
        int count = 0;
        for (int lane = 0; lane < 5; lane++)
            for (int layer = 0; layer < game.Height(lane); layer++)
                if (game.CargoAt(lane, layer).Id == id) count++;
        return count;
    }

    static void Require(bool yes, string message)
    {
        if (!yes) throw new InvalidOperationException("SalvageChecks: " + message);
    }
}
