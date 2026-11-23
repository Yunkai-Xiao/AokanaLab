using System;
using System.Collections.Generic;

public sealed class SalvageItem
{
    public readonly string Id, Name, Kind, Trait;
    public readonly int Weight, Value;

    internal SalvageItem(string id, string name, string kind, int weight, int value, string trait = "")
    {
        Id = id; Name = name; Kind = kind; Weight = weight; Value = value; Trait = trait;
    }
}

public sealed partial class SalvageRun
{
    public const int LaneCount = 5, LaneCapacity = 2, TideCount = 3, Limit = 7, Goal = 135;
    public const int MaxLoads = 8, BallastWeight = 2;
    const int Bonus = 7;
    static readonly SalvageItem[] Items = {
        new SalvageItem("bottle","玻璃浮球","器皿",1,5,"上层压上 3 重以上的货就会碎，身价归零。"),
        new SalvageItem("cup","珐琅杯","器皿",1,3),
        new SalvageItem("coin","老银币","珍玩",2,6),
        new SalvageItem("compass","铜罗盘","航具",2,5),
        new SalvageItem("watch","珐琅怀表","珍玩",2,7),
        new SalvageItem("bell","船钟","航具",3,7),
        new SalvageItem("vase","青釉瓶","器皿",3,11),
        new SalvageItem("anchor","铸铁锚","航具",4,13),
        new SalvageItem("chest","密封箱","珍玩",5,14,"靠岸才开封，每箱另得 4～9 币。"),
        new SalvageItem("crab","活蟹笼","鲜货",3,13,"装船后每多捞一件，售价少 2 币，最低 1 币。")
    };
    static readonly int[] Shelf = { 0, 1, 2, 3, 4, 5 };
    static readonly int[] Deep = { 0, 3, 4, 5, 6, 7, 8, 9 };
    static readonly int[] Trench = { 4, 5, 6, 7, 8, 9 };
    static readonly string[] Kinds = { "航具", "珍玩", "器皿" };

    readonly Random random;
    readonly SalvageItem[,] cargo = new SalvageItem[LaneCount, LaneCapacity];
    readonly int[,] loadedAt = new int[LaneCount, LaneCapacity];
    readonly int[] waves = new int[3];
    readonly int orderOffset;
    bool onDeck, ballastUsed;

    public SalvageRun(int seed, bool duo = false)
    {
        random = new Random(seed);
        Duo = duo;
        orderOffset = random.Next(Kinds.Length);
        StartTide();
    }

    public bool Duo { get; }
    public int Tide { get; private set; }
    public int Bank { get; private set; }
    public int Wind { get; private set; }
    public int BallastLane { get; private set; }
    public int LoadCount { get; private set; }
    public int Choice { get; private set; }
    public int LastGain { get; private set; }
    public string LastMessage { get; private set; }
    public string ResultText { get; private set; }
    public bool Capsized { get; private set; }
    public bool Returned { get; private set; }
    public bool Finished => Tide == TideCount && (Capsized || Returned);
    public bool Cleared => Finished && (Bank >= Goal || GuildContractMet);
    public bool HasSelection => Choice >= 0;
    public bool CanDock => onDeck && ActiveJob==PortJob.None && !Capsized && !Returned;
    public bool CanContinue => CanDock && LoadCount < MaxLoads;
    public bool CanShift => ActiveJob==PortJob.None && !ballastUsed && !Capsized && !Returned;
    public SalvageItem[] Offers { get; } = new SalvageItem[2];
    public string OrderKind => Kinds[(orderOffset + Tide - 1) % Kinds.Length];
    public int OrderCount
    {
        get
        {
            int count = 0;
            for (int lane = 0; lane < LaneCount; lane++)
                for (int layer = 0; layer < Height(lane); layer++)
                    if (cargo[lane, layer].Kind == OrderKind && CargoValueAt(lane, layer) > 0) count++;
            return count;
        }
    }
    public string OrderText => OrderKind + " " + Math.Min(OrderCount, 2) + "/2 · 奖 " + Bonus;
    public int OrderBonus => OrderCount >= 2 ? Bonus : 0;
    public int HaulValue
    {
        get
        {
            int sum = 0;
            for (int lane = 0; lane < LaneCount; lane++)
                for (int layer = 0; layer < Height(lane); layer++)
                    sum += CargoValueAt(lane, layer);
            return sum;
        }
    }
    public int DockValue => HaulValue + OrderBonus;
    public int Moment
    {
        get
        {
            int sum = Wind + BallastWeight * (BallastLane - 2);
            for (int lane = 0; lane < LaneCount; lane++)
                for (int layer = 0; layer < Height(lane); layer++)
                    sum += cargo[lane, layer].Weight * (lane - 2);
            return sum;
        }
    }
    public int NextWind => waves[1];
    public int ForecastWind(int strength) => waves[strength];
    public int RiskPercent
    {
        get
        {
            if (!CanContinue) return 0;
            int sinks = 0;
            foreach (int wave in waves)
                if (Math.Abs(Moment - Wind + wave) > Limit) sinks++;
            return (sinks * 100 + 1) / 3;
        }
    }
    public string ForecastText => !CanContinue ? "" :
        (waves[0] < 0 ? "向左" : "向右") + " " + Math.Abs(waves[0]) + " / " + Math.Abs(waves[1]) + " / " + Math.Abs(waves[2]) + "，三档等可能";

    public int Height(int lane)
    {
        if (!ValidLane(lane) || cargo[lane, 0] == null) return 0;
        return cargo[lane, 1] == null ? 1 : 2;
    }

    public SalvageItem CargoAt(int lane, int layer) => ValidLane(lane) && layer >= 0 && layer < LaneCapacity ? cargo[lane, layer] : null;

    public int CargoValueAt(int lane, int layer)
    {
        var item = CargoAt(lane, layer);
        if (item == null || rigged[lane,layer]) return 0;
        if (item.Id == "bottle" && layer == 0 && cargo[lane, 1] != null && cargo[lane, 1].Weight >= 3) return 0;
        if (item.Id == "crab") return Math.Max(1, item.Value - 2 * (LoadCount - loadedAt[lane, layer]));
        return item.Value;
    }

    public bool Select(int offer)
    {
        if (!Picking || RewardOnHook || !ValidOffer(offer)) return false;
        Choice = offer;
        LastMessage = "给" + Offers[offer].Name + "选个船位。";
        return true;
    }

    public bool CanPlace(int lane) => Picking && ValidLane(lane) && Height(lane) < LaneCapacity;
    public int Preview(int offer, int lane) => ValidLane(lane) && ValidOffer(offer) ? Moment + Offers[offer].Weight * (lane - 2) : Moment;
    public int PreviewBallast(int lane) => ValidLane(lane) ? Moment + (lane - BallastLane) * BallastWeight : Moment;

    public string PreviewNote(int offer, int lane)
    {
        if (!ValidOffer(offer) || !ValidLane(lane)) return "";
        if (Height(lane) >= LaneCapacity) return "这格已装满。";
        if (Math.Abs(Preview(offer, lane)) > Limit) return "放下就会翻船。";
        var notes = new List<string>();
        if (Height(lane) == 1 && cargo[lane, 0].Id == "bottle" && !rigged[lane,0] && Offers[offer].Weight >= 3)
        {
            notes.Add("下层浮球会碎，少收 " + cargo[lane, 0].Value + " 币");
            if (OrderKind == cargo[lane, 0].Kind && OrderCount == 2 && Offers[offer].Kind != OrderKind)
                notes.Add("订单会缺一件，暂失 " + Bonus + " 币奖金");
        }
        int decay = 0;
        for (int l = 0; l < LaneCount; l++)
            for (int h = 0; h < Height(l); h++)
                if (cargo[l, h].Id == "crab") decay += Math.Min(2, CargoValueAt(l, h) - 1);
        if (decay > 0) notes.Add("船上的活蟹少卖 " + decay + " 币");
        if (Offers[offer].Id == "chest") notes.Add("靠岸开箱另得 4～9 币");
        return string.Join(" · ", notes);
    }

    public bool ShiftBallast(int lane)
    {
        if (!CanShift || !ValidLane(lane) || lane == BallastLane) return false;
        if (Math.Abs(PreviewBallast(lane)) > Limit)
        {
            LastMessage = "铁块移过去会翻船，换个位置。";
            return false;
        }
        ballastUsed = true;
        BallastLane = lane;
        LastMessage = "压舱铁已固定，本潮不能再移。";
        return true;
    }

    public bool Place(int lane)
    {
        if (!HasSelection || !CanPlace(lane)) return false;
        var item = Offers[Choice];
        int layer = Height(lane);
        cargo[lane, layer] = item;
        if(RewardOnHook){RewardOnHook=false;jobCargoAboard=true;}
        loadedAt[lane, layer] = ++LoadCount;
        Choice = -1;
        if (Math.Abs(Moment) > Limit) Sink("落货后船身失衡");
        else
        {
            onDeck = true;
            Forecast();
            LastMessage = item.Name + "已入舱。";
        }
        return true;
    }

    public bool Continue()
    {
        if (!CanContinue) return false;
        onDeck = false;
        Wind = waves[random.Next(waves.Length)];
        if (Math.Abs(Moment) > Limit) Sink("续航遇浪，船身失衡");
        else
        {
            DrawOffers();
            LastMessage = "扛过了浪，下一网已出水。";
        }
        return true;
    }

    public bool Dock()
    {
        if (!CanDock) return false;
        int extra = 0, boxes = 0;
        for (int lane = 0; lane < LaneCount; lane++)
            for (int layer = 0; layer < Height(lane); layer++)
                if (cargo[lane, layer].Id == "chest")
                {
                    boxes++;
                    extra += random.Next(4, 10);
                }
        LastGain = DockValue + extra;
        Bank += LastGain;
        RegisterDelivery();
        Returned = true;
        ResultText = "货款 " + HaulValue + " 币" + (OrderBonus > 0 ? "，订单另付 " + OrderBonus + " 币" : "") +
            (boxes > 0 ? "，开 " + boxes + " 箱得 " + extra + " 币" : "") + "。本潮入账 " + LastGain + " 币。";
        LastMessage = ResultText;
        return true;
    }

    public bool NextTide()
    {
        if (Finished || (!Returned && !Capsized)) return false;
        StartTide();
        return true;
    }

    void StartTide()
    {
        Tide++;
        Array.Clear(cargo, 0, cargo.Length);
        LoadCount = 0; LastGain = 0; BallastLane = 2; Choice = -1;
        ResetJobWatch();
        onDeck = false; ballastUsed = false; Capsized = false; Returned = false;
        ResultText = ""; LastMessage = "两件东西浮了上来，挑一件。";
        Wind = random.Next(-1, 2);
        DrawOffers();
    }

    void DrawOffers()
    {
        if (LoadCount == 0)
        {
            // A small fragile float competes with a heavier, durable order item.
            // When the float itself fills the order, silver pays more up front.
            int floatIndex = random.Next(2);
            Offers[floatIndex] = Items[0];
            Offers[1 - floatIndex] = Items[OrderKind == "航具" ? 3 : 2];
            return;
        }
        int[] deck = LoadCount == 1 ? Shelf : LoadCount < 4 ? Deep : Trench;
        int first = random.Next(deck.Length);
        int second = random.Next(deck.Length - 1);
        if (second >= first) second++;
        Offers[0] = Items[deck[first]];
        Offers[1] = Items[deck[second]];
    }

    void Forecast()
    {
        int direction = random.Next(2) == 0 ? -1 : 1;
        int light = Math.Max(1, Math.Min(7, LoadCount - 1 + random.Next(-1, 2)));
        int spread = LoadCount < 3 ? 1 : 2;
        for (int i = 0; i < waves.Length; i++) waves[i] = direction * (light + i * spread);
    }

    void Sink(string cause)
    {
        Capsized = true;
        LastGain = 0;
        ResultText = cause + "。这船 " + DockValue + " 币落海，岸上仍存 " + Bank + " 币。";
        LastMessage = ResultText;
    }

    bool Picking => ActiveJob==PortJob.None && !onDeck && !Capsized && !Returned;
    static bool ValidLane(int lane) => lane >= 0 && lane < LaneCount;
    static bool ValidOffer(int offer) => offer == 0 || offer == 1;
}
