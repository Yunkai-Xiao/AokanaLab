using System;
using System.Collections.Generic;

public enum WhaleTool { Bearing, Range, Camera }

public sealed class WhaleClue
{
    public WhaleTool Tool { get; }
    public int X { get; }
    public int Y { get; }
    public string Text { get; }

    internal WhaleClue(WhaleTool tool, int x, int y, string text)
    {
        Tool = tool;
        X = x;
        Y = y;
        Text = text;
    }
}

public sealed class WhaleGame
{
    public const int Size = 5;
    public const int VoyageLength = 3;
    static readonly string[] SpeciesNames = { "座头鲸", "抹香鲸", "蓝鲸" };
    static readonly string[] SurveyNotes = {
        "可测八个方向，距离按横、竖格相加。",
        "深水回声成对报距，如 1～2 格、3～4 格。",
        "测向报偏移较大的一侧，等距时取东西。"
    };
    static readonly string[] Directions = { "西北", "正北", "东北", "正西", "正下方", "正东", "西南", "正南", "东南" };

    readonly Random random;
    readonly bool[,] possible = new bool[Size, Size];
    readonly List<WhaleClue> clues = new List<WhaleClue>();
    readonly List<string> photos = new List<string>();
    int whaleCell;

    public WhaleGame(int seed, bool duo = false)
    {
        random = new Random(seed);
        Duo = duo;
        Clues = clues.AsReadOnly();
        Photos = photos.AsReadOnly();
        StartEncounter(random.Next(Size * Size));
    }

    public bool Duo { get; }
    public bool Found { get; private set; }
    public bool Finished => Found && Stage == VoyageLength - 1;
    public int Stage { get; private set; }
    public int Shots { get; private set; }
    public int Listens { get; private set; }
    public int CandidateCount { get; private set; }
    public WhaleTool Duty { get; private set; }
    public string Species => SpeciesNames[Stage];
    public string SurveyNote => SurveyNotes[Stage];
    public string LastMessage { get; private set; }
    public string PhotoTitle => Found ? photos[Stage] : "";
    public int FoundX => Found ? whaleCell % Size : -1;
    public int FoundY => Found ? whaleCell / Size : -1;
    public IReadOnlyList<WhaleClue> Clues { get; }
    public IReadOnlyList<string> Photos { get; }

    public static string CellName(int x, int y) => ((char)('A' + x)).ToString() + (y + 1);

    public bool IsPossible(int x, int y) => InBounds(x, y) && possible[x, y];

    public bool CanUse(WhaleTool tool)
    {
        if (Found) return false;
        if (tool == WhaleTool.Camera) return true;
        return (tool == WhaleTool.Bearing || tool == WhaleTool.Range) && (!Duo || tool == Duty);
    }

    public bool Act(WhaleTool tool, int x, int y)
    {
        if (!InBounds(x, y) || !CanUse(tool)) return false;
        if (tool == WhaleTool.Camera) return Photograph(x, y);
        if (clues.Exists(c => c.Tool == tool && c.X == x && c.Y == y))
        {
            LastMessage = "这里的读数已记下，换个海格听听。";
            return false;
        }

        int dx = whaleCell % Size - x;
        int dy = whaleCell / Size - y;
        string reading;
        if (tool == WhaleTool.Bearing)
        {
            int direction = Direction(dx, dy);
            reading = Directions[direction];
            if (Stage == 2 && direction != 4) reading = "偏" + reading.Substring(1);
            Narrow((cx, cy) => Direction(cx - x, cy - y) == direction);
        }
        else
        {
            int distance = Math.Abs(dx) + Math.Abs(dy);
            int low = distance, high = distance;
            if (Stage == 1 && distance > 0)
            {
                low = distance % 2 == 0 ? distance - 1 : distance;
                high = low + 1;
            }
            reading = low == high ? low + " 格" : low + "～" + high + " 格";
            Narrow((cx, cy) =>
            {
                int steps = Math.Abs(cx - x) + Math.Abs(cy - y);
                return steps >= low && steps <= high;
            });
        }
        Listens++;
        Duty = tool == WhaleTool.Bearing ? WhaleTool.Range : WhaleTool.Bearing;
        Record(tool, x, y, reading);
        return true;
    }

    public bool NextWhale()
    {
        if (!Found || Finished) return false;
        // An adjacent photograph in the album always comes from a different cell.
        int nextCell = random.Next(Size * Size - 1);
        if (nextCell >= whaleCell) nextCell++;
        Stage++;
        StartEncounter(nextCell);
        return true;
    }

    bool Photograph(int x, int y)
    {
        if (!possible[x, y])
        {
            LastMessage = "线索已排除这格，试试有鲸迹的海面。";
            return false;
        }
        Shots++;
        int dx = whaleCell % Size - x;
        int dy = whaleCell / Size - y;
        if (dx == 0 && dy == 0)
        {
            Found = true;
            string title = Shots > 1 ? "浪间重逢" : Listens <= 2 ? "一镜锁定" : "循声而至";
            photos.Add(title);
            Narrow((cx, cy) => cx == x && cy == y);
            Record(WhaleTool.Camera, x, y, title);
            return true;
        }
        // A missed shot reveals a half-plane. The dominant axis chooses a believable
        // direction for the wake, but seeing it does not disclose the other axis.
        bool horizontal = Math.Abs(dx) >= Math.Abs(dy);
        int sign = Math.Sign(horizontal ? dx : dy);
        string wake = horizontal ? (sign > 0 ? "东" : "西") : (sign > 0 ? "南" : "北");
        Narrow((cx, cy) => Math.Sign(horizontal ? cx - x : cy - y) == sign);
        Record(WhaleTool.Camera, x, y, "只拍到水花，鲸在" + wake + "侧");
        return true;
    }

    void Record(WhaleTool tool, int x, int y, string text)
    {
        clues.Add(new WhaleClue(tool, x, y, text));
        LastMessage = CellName(x, y) + " · " + text;
    }

    void StartEncounter(int cell)
    {
        whaleCell = cell;
        Found = false;
        Shots = 0;
        Listens = 0;
        Duty = WhaleTool.Bearing;
        clues.Clear();
        CandidateCount = Size * Size;
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                possible[x, y] = true;
        LastMessage = "选一块海面，放下水听器。";
    }

    void Narrow(Func<int, int, bool> matches)
    {
        for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
                if (possible[x, y] && !matches(x, y))
                {
                    possible[x, y] = false;
                    CandidateCount--;
                }
    }

    static bool InBounds(int x, int y) => x >= 0 && y >= 0 && x < Size && y < Size;
    int Direction(int dx, int dy)
    {
        if (Stage == 2)
        {
            if (Math.Abs(dx) >= Math.Abs(dy)) dy = 0;
            else dx = 0;
        }
        return (Math.Sign(dy) + 1) * 3 + Math.Sign(dx) + 1;
    }
}
