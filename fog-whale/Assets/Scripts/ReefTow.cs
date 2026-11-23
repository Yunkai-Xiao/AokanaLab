using System;
using System.Collections.Generic;

public enum TowLine { Long, Short, Brake }

public readonly struct TowPosition : IEquatable<TowPosition>
{
    public readonly int Tug, Boat, Brakes, Hull;
    public readonly bool Buoy;
    public TowPosition(int tug,int boat,int brakes,int hull,bool buoy)
    {Tug=tug;Boat=boat;Brakes=brakes;Hull=hull;Buoy=buoy;}
    public bool Equals(TowPosition o)=>Tug==o.Tug&&Boat==o.Boat&&Brakes==o.Brakes&&Hull==o.Hull&&Buoy==o.Buoy;
    public override bool Equals(object o)=>o is TowPosition p&&Equals(p);
    public override int GetHashCode()=>((((Tug*43+Boat)*5+Brakes)*3+Hull)*2)+(Buoy?1:0);
}

public readonly struct TowOrder
{
    public readonly bool Allowed,Strike,Drift,Recovered;
    public readonly int BeforeCurrent;
    public readonly TowPosition End;
    public readonly string Note;
    public TowOrder(bool allowed,TowPosition end,string note,int before=-1,bool strike=false,bool drift=false,bool recovered=false)
    {Allowed=allowed;End=end;Note=note;BeforeCurrent=before;Strike=strike;Drift=drift;Recovered=recovered;}
}

public sealed class ReefTow
{
    public const int Width=7,Height=5;
    static readonly string[][] Routes={
        new[]{"...#..H",".#...>.","FT.:#..","..^#..B","#......"},
        new[]{"#..B#.:","..#.#.H","FT>.:..",".#..#..","...^>.."},
        new[]{"...B..#","..#.:.H","FT.#...","..>..#.","#..^..."},
        new[]{"#....B.",".#..#..","FT:>..H","...#.#.","..^...."}
    };
    static readonly string[] Names={"白鹭礁","双桅湾","镜石峡","落星滩"};
    readonly char[] terrain=new char[Width*Height];
    readonly Stack<TowPosition> history=new Stack<TowPosition>();
    public TowPosition State{get;private set;}
    public int Port{get;private set;} public int Marker{get;private set;}
    public string ChartName{get;} public int Steps=>history.Count;
    public bool Won=>State.Boat==Port;
    public bool Lost=>State.Hull==0;
    public int Pay=>Won?10+(State.Buoy?5:0)+(State.Hull==2?2:0):0;
    public ReefTow(int seed,bool equipped)
    {
        uint key=unchecked((uint)seed);int layout=(int)(key%4);bool mx=(key&4)!=0,my=(key&8)!=0;
        ChartName=Names[layout];
        int tug=0,boat=0;
        for(int y=0;y<Height;y++)for(int x=0;x<Width;x++){
            int idx=(my?Height-1-y:y)*Width+(mx?Width-1-x:x);
            char c=Routes[layout][y][x];
            if(mx && (c=='<'||c=='>'))c=c=='<'?'>':'<';
            if(my && (c=='^'||c=='v'))c=c=='^'?'v':'^';
            if(c=='T')tug=idx;if(c=='F')boat=idx;if(c=='H')Port=idx;if(c=='B')Marker=idx;
            terrain[idx]=c=='T'||c=='F'?'.':c;
        }
        State=new TowPosition(tug,boat,equipped?3:1,2,false);
    }
    public char Tile(int cell)=>cell<0||cell>=terrain.Length?'#':terrain[cell];
    public static int Delta(int from,int dx,int dy)
    {
        if(from<0 || from>=Width*Height)return -1;
        int x=from%Width+dx,y=from/Width+dy;
        return x<0||y<0||x>=Width||y>=Height?-1:y*Width+x;
    }
    public static int Distance(int a,int b)=>Math.Abs(a%Width-b%Width)+Math.Abs(a/Width-b/Width);
    public bool CanHelm(TowPosition p,int cell)=>cell>=0&&cell<terrain.Length&&Tile(cell)!='#'&&cell!=p.Boat&&Distance(cell,p.Tug)<=1
        && (cell!=p.Tug || Distance(cell,p.Boat)>1);
    public int DriftTo(int cell)
    {
        switch(Tile(cell)){
            case '>':return Delta(cell,1,0);case '<':return Delta(cell,-1,0);
            case '^':return Delta(cell,0,-1);case 'v':return Delta(cell,0,1);
            default:return cell;
        }
    }
    bool Deep(int cell)=>cell>=0&&Tile(cell)!='#'&&Tile(cell)!=':';
    public TowOrder Preview(TowPosition p,int heading,TowLine line)
    {
        if(p.Hull==0||p.Boat==Port||!CanHelm(p,heading))return new TowOrder(false,p,"舵位须在拖船旁的通航水面。");
        if(heading==p.Tug && line==TowLine.Long)return new TowOrder(false,p,"停船时需要收缆。");
        int boat=p.Boat,limit=line==TowLine.Long?2:1;
        bool pulled=Distance(heading,boat)>limit;
        if(pulled){
            int dx=heading%Width-boat%Width,dy=heading/Width-boat/Width;
            bool across=Math.Abs(dx)>Math.Abs(dy)||(Math.Abs(dx)==Math.Abs(dy)&&p.Tug%Width!=boat%Width);
            boat=across?Delta(boat,Math.Sign(dx),0):Delta(boat,0,Math.Sign(dy));
        }
        int current=DriftTo(boat);
        bool exposed=pulled&&current!=boat;
        if(line==TowLine.Brake && (p.Brakes<=0||!exposed||!Deep(boat)))
            return new TowOrder(false,p,p.Brakes<=0?"稳缆钩已用完。":"渔船进入流箭时才能挂钩。");
        if(pulled&&!Deep(boat))
            return Strike(p,"擦礁：渔船吃水深，无法穿过这里。");
        bool drift=exposed&&line!=TowLine.Brake;int target=drift?current:boat;
        if(drift && (!Deep(target)||target==heading||Distance(heading,target)>2))
            return Strike(p,"横流把渔船推向险处，船壳会受损。",boat);
        int brakes=p.Brakes-(line==TowLine.Brake?1:0);
        bool picked=!p.Buoy&&heading==Marker;
        var result=new TowPosition(heading,target,brakes,p.Hull,p.Buoy||picked);
        string note=target==Port?"渔船会进入泊位。":picked?"拖船会收回航标灯。":line==TowLine.Brake?"钩住缆绳，渔船稳在流箭上。":
            drift?"渔船先被拖近，再随箭漂一格。":pulled?"渔船会跟进一格。":"缆绳留有余量，渔船留在原处。";
        return new TowOrder(true,result,note,boat,false,drift,picked);
    }
    static TowOrder Strike(TowPosition p,string why,int before=-1)
        =>new TowOrder(true,new TowPosition(p.Tug,p.Boat,p.Brakes,p.Hull-1,p.Buoy),why,before,true);
    public TowOrder Move(int heading,TowLine line)
    {
        var order=Preview(State,heading,line);
        if(order.Allowed){history.Push(State);State=order.End;}
        return order;
    }
    public bool Undo()
    {
        if(history.Count==0)return false;
        State=history.Pop();return true;
    }
}
