using System;

public enum PortJob { None, Wreck, Tow }

public sealed partial class SalvageRun
{
    public const int GuildGoal=80;
    readonly bool[,] rigged=new bool[LaneCount,LaneCapacity];
    PortJob acceptedJob;
    bool jobTaken,jobCargoAboard;
    public PortJob ActiveJob {get; private set;}
    public bool RewardOnHook {get; private set;}
    public bool HasDiveTank {get; private set;}
    public bool HasTowRig {get; private set;}
    public bool DiveStamp {get; private set;}
    public bool TowStamp {get; private set;}
    public bool GuildContractMet => DiveStamp && TowStamp && Bank>=GuildGoal;
    public bool CanTakeJob => !jobTaken && CanContinue;
    public bool EquippedForJob {get; private set;}
    public string DeliveredThisTide {get; private set;}
    public string JobCargoNote {get; private set;}
    public bool HasKit(PortJob type) => type==PortJob.Wreck?HasDiveTank:type==PortJob.Tow&&HasTowRig;
    public bool RiggedAt(int lane,int layer) => ValidLane(lane)&&layer>=0&&layer<LaneCapacity&&rigged[lane,layer];
    public int SupplyLane(PortJob type)
    {
        int best=-1,least=int.MaxValue;
        for(int lane=0;lane<LaneCount;lane++){
            int layer=Height(lane)-1;
            if(layer<0)continue;
            var item=CargoAt(lane,layer);
            if(type==PortJob.Wreck ? item.Id!="bottle" : type!=PortJob.Tow || item.Kind!="航具")continue;
            int value=CargoValueAt(lane,layer);
            if(value==0)continue;
            int cost=value+(OrderCount==2 && item.Kind==OrderKind?OrderBonus:0);
            if(cost<least){best=lane;least=cost;}
        }
        return best;
    }
    public int SupplyCost(PortJob type){
        int lane=SupplyLane(type);
        if(lane<0)return 0;
        int h=Height(lane)-1;
        return CargoValueAt(lane,h)+(OrderCount==2&&CargoAt(lane,h).Kind==OrderKind?OrderBonus:0);
    }
    public bool AcceptJob(PortJob type,bool convertCargo)
    {
        if(!CanTakeJob || (type!=PortJob.Wreck&&type!=PortJob.Tow))return false;
        bool ready=HasKit(type);
        if(convertCargo&&!ready){
            int lane=SupplyLane(type);if(lane<0)return false;
            rigged[lane,Height(lane)-1]=true;ready=true;
        } else if(ready){
            if(type==PortJob.Wreck)HasDiveTank=false;else HasTowRig=false;
        }
        EquippedForJob=ready;ActiveJob=acceptedJob=type;jobTaken=true;return true;
    }
    public bool ResolveJob(bool success,int coins,string summary)
    {
        if(ActiveJob==PortJob.None)return false;
        ActiveJob=PortJob.None;JobCargoNote=summary;
        if(!success || coins<=0){LastMessage=summary;return true;}
        bool dive=acceptedJob==PortJob.Wreck;
        var cargoReward=new SalvageItem(dive?"relicCase":"towPouch",dive?"沉船回收箱":"救援酬金袋",
            "委托",dive?3:1,coins,"安全运回港口，才能盖章。");
        Offers[0]=Offers[1]=cargoReward;Choice=0;onDeck=false;RewardOnHook=true;return true;
    }
    void RegisterDelivery()
    {
        if(!jobCargoAboard)return;
        if(acceptedJob==PortJob.Wreck){DiveStamp=true;HasTowRig=true;DeliveredThisTide="沉船章入册，领到下一次拖带用的稳缆器。";}
        else {TowStamp=true;HasDiveTank=true;DeliveredThisTide="救援章入册，领到下一次潜水用的气瓶。";}
    }
    void ResetJobWatch()
    {
        Array.Clear(rigged,0,rigged.Length);jobTaken=jobCargoAboard=RewardOnHook=EquippedForJob=false;
        acceptedJob=ActiveJob=PortJob.None;DeliveredThisTide=JobCargoNote="";
    }
}
