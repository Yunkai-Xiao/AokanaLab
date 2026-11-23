using System;
using UnityEngine;

public static class PortJobChecks
{
    public static void Run()
    {
        for(int seed=0;seed<100;seed++){
            var r=new SalvageRun(seed,seed%2==0);
            Check(!r.CanTakeJob&&!r.AcceptJob(PortJob.Wreck,false),"radio requires loaded boat");
            FirstFloat(r,2);
            int original=r.DockValue, moment=r.Moment, cost=r.SupplyCost(PortJob.Wreck);
            Check(cost>=5 && r.CanTakeJob,"tangible supply exists");
            Check(r.AcceptJob(PortJob.Wreck,true)&&r.EquippedForJob,"convert exposed float");
            Check(r.DockValue==original-cost && r.Moment==moment,"lost sale but weight stays aboard");
            Check(!r.Dock()&&!r.Continue()&&!r.Select(0)&&!r.ShiftBallast(1)&&!r.NextTide(),"activity isolates deck actions");
            Check(r.ResolveJob(true,41,"满载返回")&&!r.ResolveJob(true,41,"重复"),"resolve exactly once");
            Check(r.RewardOnHook&&!r.Select(1)&&!r.CanDock,"must land cargo");
            Check(r.Place(2)&&!r.DiveStamp&&!r.CanTakeJob&&r.Bank==0,"stamp pending");
            Check(r.Dock()&&r.DiveStamp&&r.HasTowRig&&r.Bank==41,"cargo and kit bank together");
            Check(r.NextTide()&&r.DiveStamp&&r.HasTowRig&&!r.RiggedAt(2,0),"kit survives tide");
            FirstFloat(r,2);
            int bank=r.Bank;
            Check(r.AcceptJob(PortJob.Tow,false)&&!r.HasTowRig&&r.EquippedForJob,"dive feeds towing");
            Check(r.ResolveJob(true,40,"到港")&&r.Place(2)&&r.Dock(),"tow delivery");
            Check(r.TowStamp&&r.HasDiveTank&&r.GuildContractMet&&r.Bank>bank&&!r.Finished,"both contracts banked");
            Check(r.NextTide(),"third tide");
            FirstFloat(r,2);
            Check(r.AcceptJob(PortJob.Wreck,false)&&!r.HasDiveTank&&r.EquippedForJob,"towing feeds diving");
            Check(r.ResolveJob(false,0,"撤退")&&!r.CanTakeJob&&r.CanDock,"failed job returns to standard controls");
            Check(r.Dock()&&r.Finished&&r.Cleared&&r.Bank<SalvageRun.Goal,"alternate victory works");
        }
        bool sawWreck=false;
        for(int seed=0;seed<50 && !sawWreck;seed++){
            var r=new SalvageRun(seed);
            FirstFloat(r,4);
            r.AcceptJob(PortJob.Wreck,false);r.ResolveJob(true,29,"回收");
            Check(r.Place(4),"load heavy mission cargo at edge");
            if(r.Capsized){
                Check(!r.DiveStamp&&!r.HasTowRig&&r.Bank==0,"wreck loses unbanked mission cargo");
                Check(r.NextTide() && !r.HasTowRig,"no kit from a wreck");sawWreck=true;
            }
        }
        Check(sawWreck,"capsize case covered");
        Debug.Log("PORT JOBS PASS: 100 campaigns, equipment conversion, two-way delivery, alternative victory, wreck loss.");
    }
    static void FirstFloat(SalvageRun r,int lane){
        int i=r.Offers[0].Id=="bottle"?0:1;
        Check(r.Select(i)&&r.Place(lane)&&r.CanDock,"first haul");
    }
    static void Check(bool value,string description){if(!value)throw new InvalidOperationException("PortJobChecks: "+description);}
}
