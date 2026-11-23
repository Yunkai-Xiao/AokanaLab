using System;
using System.Collections.Generic;

public static class WreckDiveChecks
{
    public static void Run()
    {
        var layouts=new HashSet<string>();
        for(int seed=0;seed<128;seed++)
        {
            foreach(bool equipped in new[]{ false,true })
            {
                var left=new WreckDive(seed,equipped);
                var right=new WreckDive(seed,equipped);
                Require(left.MaxAir==(equipped?10:8)&&left.Air==left.MaxAir,"gear changes actual air reserve");
                Require(!left.Move(6)&&!left.Gather()&&!left.Surface(),"invalid starting actions");
                ShortRoute(left,1,4);ShortRoute(right,2,3);
                Require(left.Coins>=11&&right.Coins>=13&&left.Bag[0]!=right.Bag[0],"distinct two-deck hauls");

                var vault=new WreckDive(seed,equipped);
                layouts.Add(vault.LockA+"/"+vault.ToolRoom+"/"+vault.TankRoom);
                Require(!vault.Connected(vault.LockA,vault.LockB)&&!vault.OpenGate(),"gate starts blocked");
                Require(vault.Move(vault.ToolRoom)&&vault.PickBar()&&!vault.PickBar(),"bar has to be collected in place");
                if(vault.Room!=vault.LockA)
                {
                    Require(vault.Move(0),"return from tool shelf");
                    if(vault.LockA!=0)Require(vault.Move(vault.LockA),"approach jammed hatch");
                }
                Require(vault.OpenGate()&&!vault.OpenGate()&&vault.Connected(vault.LockB,vault.LockA),"pried hatch stays open both ways");
                Require(vault.Move(vault.LockB),"enter new shortcut");
                if(vault.Room!=6)Require(vault.Move(6),"reach vault");
                Require(vault.Gather()&&vault.Coins>=23,"recover deep prize");
                if(vault.LockB!=6)Require(vault.Move(vault.LockB),"return to hatch");
                Require(vault.Move(vault.LockA),"use hatch on return");
                if(vault.Room!=0)Require(vault.Move(0),"reach diving bell");
                Require(vault.Surface()&&vault.Success,"deep route pays");

                DoubleHaul(seed,equipped,true);
                DoubleHaul(seed,equipped,false);
            }
            var air=new WreckDive(seed,false);
            if(air.TankRoom==5)Route(air,1,4,5);else Route(air,2,3,7);
            int before=air.Air;
            Require(air.Breathe(false)&&air.Air==Math.Min(air.MaxAir,before+4)&&!air.Breathe(false),"found tank is single-use");
            var lost=new WreckDive(seed,false);
            Route(lost,1,4);Require(lost.Gather(),"carrying cargo before running out");
            while(!lost.Ended)Require(lost.Move(lost.Room==4?5:4),"time is spent only on actions");
            Require(lost.Air==0&&lost.Coins==0&&!lost.Success&&!lost.Surface()&&!lost.Move(1),"emergency recovery forfeits the haul");
            var quit=new WreckDive(seed,false);
            Require(quit.Retreat()&&quit.Ended&&!quit.Success&&!quit.Retreat()&&quit.Coins==0,"voluntary withdrawal is final");
        }
        Require(layouts.Count==8,"both shortcuts, tool and fixed tank placements occur");
        UnityEngine.Debug.Log("WreckDiveChecks PASS: 128 seeds, 8 layout/supply combinations, two crew gear levels, five winning paths plus emergency recovery.");
    }

    static void ShortRoute(WreckDive dive,int via,int prize)
    {
        Route(dive,via,prize);
        Require(dive.Gather()&&!dive.Gather()&&dive.Coins>0,"pick each physical object once");
        Require(!dive.Surface(),"loot must be brought back");
        Route(dive,via,0);
        int earned=dive.Coins;
        Require(dive.Surface()&&dive.Ended&&dive.Success&&dive.Coins==earned&&!dive.Surface(),"settle exactly once");
        Require(!dive.SendTank(WreckDive.LeftTube)&&!dive.Retreat(),"settled expeditions stay settled");
    }

    static void DoubleHaul(int seed,bool equipped,bool left)
    {
        var d=new WreckDive(seed,equipped);
        int tube=left?WreckDive.LeftTube:WreckDive.RightTube;
        Require(d.SendTank(tube)&&!d.SendTank(left?WreckDive.RightTube:WreckDive.LeftTube),"deckhand chooses one landing tube");
        Require(!d.Breathe(true),"crew supply has a physical destination");
        if(left){Route(d,1,4);Require(d.Gather(),"left prize");}
        else{Route(d,2,3);Require(d.Gather(),"right prize");Route(d,7);}
        int before=d.Air;
        Require(d.Breathe(true)&&d.Air==Math.Min(d.MaxAir,before+3)&&!d.Breathe(true),"diver collects deckhand supply");
        if(left)Route(d,5,6);else Route(d,6);
        Require(d.Gather()&&d.Bag.Count==2,"two-item carry limit");
        if(left)Route(d,5,4,1,0);else Route(d,7,3,2,0);
        Require(d.Surface()&&d.Success&&d.Coins>=34,"crew-assisted double recovery");
    }

    static void Route(WreckDive d,params int[] rooms)
    {
        foreach(int room in rooms)Require(d.Move(room),"navigable route to "+WreckDive.Names[room]);
    }
    static void Require(bool ok,string message)
    {
        if(!ok)throw new InvalidOperationException("WreckDiveChecks: "+message);
    }
}
