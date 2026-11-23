using System;
using System.Collections.Generic;
using UnityEngine;

public static class ReefTowChecks
{
    public static void Run()
    {
        int best=99,worst=0;bool varied=false,drift=false,braked=false,scar=false,shoalTug=false;
        for(int seed=0;seed<16;seed++)for(int eq=0;eq<2;eq++){
            var game=new ReefTow(seed,eq==1);var initial=game.State;
            var q=new Queue<TowPosition>();var distance=new Dictionary<TowPosition,int>{{initial,0}};
            var from=new Dictionary<TowPosition,(TowPosition,int,TowLine)>();
            q.Enqueue(initial);TowPosition ending=initial;bool full=false,ordinary=false;
            while(q.Count>0){
                var p=q.Dequeue();
                if(p.Boat==game.Port){
                    if(p.Buoy&&!full){ending=p;full=true;int n=distance[p];best=Math.Min(n,best);worst=Math.Max(n,worst);}
                    if(!p.Buoy)ordinary=true;
                    continue;
                }
                for(int i=0;i<5;i++){
                    int next=i==0?p.Tug:i==1?ReefTow.Delta(p.Tug,1,0):i==2?ReefTow.Delta(p.Tug,-1,0):i==3?ReefTow.Delta(p.Tug,0,1):ReefTow.Delta(p.Tug,0,-1);
                    var a=game.Preview(p,next,TowLine.Long);var b=game.Preview(p,next,TowLine.Short);
                    varied|=a.Allowed&&b.Allowed&&!a.Strike&&!b.Strike&&a.End.Boat!=b.End.Boat;
                    for(int j=0;j<3;j++){
                        var mode=(TowLine)j;var o=game.Preview(p,next,mode);if(!o.Allowed)continue;
                        if(o.Strike){scar=true;Check(o.End.Hull==p.Hull-1,"damage");continue;}
                        drift|=o.Drift; braked|=mode==TowLine.Brake&&o.End.Brakes==p.Brakes-1;shoalTug|=game.Tile(o.End.Tug)==':';
                        Check(o.End.Hull==p.Hull && ReefTow.Distance(o.End.Tug,o.End.Boat)<=2 && o.End.Tug!=o.End.Boat,"tether geometry");
                        Check(game.Tile(o.End.Boat)!='#'&&game.Tile(o.End.Boat)!=':',"safe keel depth");
                        if(distance.ContainsKey(o.End))continue;
                        distance[o.End]=distance[p]+1;from[o.End]=(p,next,mode);q.Enqueue(o.End);
                    }
                }
            }
            Check(ordinary&&full,"safe routes with and without optional buoy, layout "+seed);
            var path=new Stack<(int,TowLine)>();var s=ending;
            while(!s.Equals(initial)){var f=from[s];path.Push((f.Item2,f.Item3));s=f.Item1;}
            while(path.Count>0){var step=path.Pop();Check(game.Move(step.Item1,step.Item2).Allowed,"replay");}
            Check(game.Won&&game.Pay==17&&!game.Lost,"full rescue");
            while(game.Undo()){}
            Check(game.State.Equals(initial)&&game.Steps==0,"undo restores both boats, brakes and buoy");
        }
        Check(varied&&drift&&braked&&scar&&shoalTug,"mechanics reachable");
        Check(!CanRescueWithout(new ReefTow(1,false),TowLine.Long),"Twin Mast Bay needs a slack-rope turn");
        Debug.Log("REEF_TOW_CHECKS PASS: 32 layouts/equipment pairs; complete safe routes "+best+"–"+worst+" moves");
    }
    static bool CanRescueWithout(ReefTow g,TowLine missing)
    {
        var q=new Queue<TowPosition>();var seen=new HashSet<TowPosition>{g.State};q.Enqueue(g.State);
        while(q.Count>0){
            var p=q.Dequeue();if(p.Boat==g.Port)return true;
            var headings=new[]{p.Tug,ReefTow.Delta(p.Tug,1,0),ReefTow.Delta(p.Tug,-1,0),ReefTow.Delta(p.Tug,0,1),ReefTow.Delta(p.Tug,0,-1)};
            foreach(int h in headings)for(int mode=0;mode<3;mode++){
                if((TowLine)mode==missing)continue;
                var result=g.Preview(p,h,(TowLine)mode);
                if(result.Allowed&&!result.Strike&&seen.Add(result.End))q.Enqueue(result.End);
            }
        }
        return false;
    }
    static void Check(bool ok,string name){if(!ok)throw new InvalidOperationException("ReefTow: "+name);}
}
