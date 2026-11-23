using System;
using System.Collections.Generic;

public sealed class WreckDive
{
    public const int RoomCount = 8, Entry = 0, LeftTube = 4, RightTube = 7;
    public static readonly string[] Names = { "潜水钟", "船员舱", "修理间", "报务室", "餐具库", "锅炉房", "保险库", "船艉舱" };
    // The intact corridors form a loop around two decks. One extra flooded hatch
    // can be unjammed from either side, opening a different return route.
    static readonly int[,] Passages = { {0,1},{0,2},{1,4},{2,3},{3,7},{7,6},{6,5},{5,4} };
    readonly bool[] taken = new bool[RoomCount];
    readonly string[] finds = new string[RoomCount];
    readonly int[] prices = new int[RoomCount];
    readonly List<string> bag = new List<string>();
    public int Room { get; private set; }
    public int Air { get; private set; }
    public int MaxAir { get; }
    public int LockA { get; }
    public int LockB { get; }
    public int ToolRoom { get; }
    public int TankRoom { get; }
    public bool GateOpen { get; private set; }
    public bool HasBar { get; private set; }
    public bool UsedTank { get; private set; }
    public bool DropUsed { get; private set; }
    public int DroppedAt { get; private set; } = -1;
    public int Coins { get; private set; }
    public IReadOnlyList<string> Bag { get; }
    public string Message { get; private set; }
    public bool Ended { get; private set; }
    public bool Success { get; private set; }
    public string Summary => Success ? "带回" + string.Join("、", bag) + "，共 " + Coins + " 币。" : Message;

    public WreckDive(int seed, bool equipped)
    {
        var random = new Random(seed);
        bool midships = random.Next(2) == 0;
        LockA = midships ? 0 : 2;
        LockB = midships ? 5 : 6;
        ToolRoom = random.Next(2) == 0 ? 1 : 2;
        TankRoom = random.Next(2) == 0 ? 5 : 7;
        finds[3] = random.Next(2) == 0 ? "黄铜电键" : "报务员怀表"; prices[3] = random.Next(13, 19);
        finds[4] = random.Next(2) == 0 ? "青花汤盅" : "银餐勺"; prices[4] = random.Next(11, 17);
        finds[6] = random.Next(2) == 0 ? "金壳航海钟" : "珠母镜盒"; prices[6] = random.Next(23, 30);
        MaxAir = equipped ? 10 : 8;
        Air = MaxAir; Bag = bag.AsReadOnly();
        Message = "点亮着门灯的相邻舱。每次穿舱或取货耗一格气。";
    }

    public bool IsGate(int a, int b) => (a == LockA && b == LockB) || (a == LockB && b == LockA);
    public bool Connected(int a, int b)
    {
        if (IsGate(a, b)) return GateOpen;
        for (int i = 0; i < Passages.GetLength(0); i++)
            if ((Passages[i,0] == a && Passages[i,1] == b) || (Passages[i,1] == a && Passages[i,0] == b)) return true;
        return false;
    }
    public string FindAt(int room) => room >= 0 && room < RoomCount && !taken[room] ? finds[room] : null;
    public int ValueAt(int room) => FindAt(room) != null ? prices[room] : 0;
    public bool HasTank(int room) => room == TankRoom && !UsedTank;
    public bool Move(int to)
    {
        if (Ended || Air == 0 || !Connected(Room, to)) return false;
        Room = to;
        Spend("已进入" + Names[to] + "。");
        return true;
    }
    public bool Gather()
    {
        if (Ended || Air == 0 || FindAt(Room) == null || bag.Count >= 2) return false;
        bag.Add(finds[Room]); Coins += prices[Room]; taken[Room] = true;
        Spend("网袋里多了一件" + finds[Room] + "。");
        return true;
    }
    public bool PickBar()
    {
        if (Ended || HasBar || Room != ToolRoom) return false;
        HasBar = true; Message = "拿到撬棍。走到红色舱门旁，可以花一格气撬开。"; return true;
    }
    public bool OpenGate()
    {
        if (Ended || !HasBar || GateOpen || (Room != LockA && Room != LockB) || Air == 0) return false;
        GateOpen = true;
        Spend("卡死的舱门打开了，往返都能走。");
        return true;
    }
    public bool SendTank(int tube)
    {
        if (Ended || DropUsed || (tube != LeftTube && tube != RightTube)) return false;
        DropUsed = true; DroppedAt = tube;
        Message = "甲板员把备用气瓶送进了" + Names[tube] + "，经过时可补三格气。";
        return true;
    }
    public bool Breathe(bool fromDrop)
    {
        if (Ended || Air >= MaxAir) return false;
        if (fromDrop)
        {
            if (DroppedAt != Room) return false;
            DroppedAt = -1;
        }
        else
        {
            if (!HasTank(Room)) return false;
            UsedTank = true;
        }
        int before = Air; Air = Math.Min(MaxAir, Air + (fromDrop ? 3 : 4));
        Message = "换好气瓶，补回 " + (Air - before) + " 格气。"; return true;
    }
    public bool Surface()
    {
        if (Ended || Room != Entry || bag.Count == 0) return false;
        Success = true; Ended = true; Message = "潜水钟出水了。"; return true;
    }
    public bool Retreat()
    {
        if (Ended) return false;
        Ended = true; Coins = 0;
        Message = "抛下网袋，沿安全绳浮回了船边。"; return true;
    }
    void Spend(string note)
    {
        Air--;
        Message = note;
        if (Air == 0 && Room != Entry)
        {
            Ended = true; Coins = 0;
            Message = "最后一格气耗尽，安全绳把你拉回了甲板。货留在船底。";
        }
    }
}
