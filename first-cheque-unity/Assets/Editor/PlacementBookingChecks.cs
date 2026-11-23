using System;
using System.Linq;
using UnityEngine;

namespace FirstCheque.Editor
{
    internal static class PlacementBookingChecks
    {
        static void Require(bool yes,string why)
        {
            if(!yes)throw new InvalidOperationException("Yard booking: "+why);
        }
        static FundState Invest()
        {
            var s=Fund.Create(101);
            while(Fund.Current(s).id!="class")Require(Fund.Pass(s).ok,"reach school");
            Require(Fund.Talk(s,"placement").ok && Fund.Offer(s,45,14,"channel").accepted,"sign with Tang");
            return s;
        }
        static FundState Reload(FundState s)=>Fund.Normalize(JsonUtility.FromJson<FundState>(JsonUtility.ToJson(s)));
        internal static void Run()
        {
            var s=Invest();int days=s.time;float cash=s.cash;
            Require(!Fund.Operate(s,"class","employers").ok,"old instant-reward route closed");
            var run=Fund.OpenYard(s,true);
            Require(run!=null && s.time==days-2 && s.cash==cash,"departure reserves two days");
            var stale=Fund.OpenYard(s,false);
            Require(stale.Tang && s.time==days-2,"return cannot change companion");
            Require(run.Ask(0) && run.Invite(0,PlacementRun.Job.Day) && run.Calibrate(true) && Fund.SaveYard(s,run),"actual unschooled apprentice");
            Require(!Fund.SaveYard(s,stale),"an older visit cannot reverse time");
            s=Reload(s);run=Fund.OpenYard(s,false);
            Require(run.Tang && run.Person==0 && run.Ready(0) && run.Left==2,"same apprentice and time after reload");
            run.OpenParcel(0);run.OpenParcel(1);
            for(int i=0;i<2;i++)run.Put(i,run.Conforms(i)?PlacementRun.Bay.Dispatch:PlacementRun.Bay.Hold);
            Require(run.Sign(true) && Fund.SaveYard(s,run),"Xu demonstrated safe partial shipment");
            Require(Fund.CloseOperations(s).ok,"closing while visit is parked records both shifts");
            var deal=Fund.Deal(s,"class");var receipt=deal.actions.Single(a=>a.id=="employers");
            Require(!deal.fulfilled && !deal.yardDeparted && receipt.yardReceipt!=null && receipt.time==2 && receipt.cost==0 &&
                receipt.changes.Any(a=>a.Contains("许宁")) && s.cash==cash && s.time==days-2,"one paid trial, no double charge or blanket promise");
            Require(!Fund.CloseYard(s,run).ok && Fund.Exit(s,"class","hold").ok,"duplicate receipt blocked, quarter closes");

            s=Invest();run=Fund.OpenYard(s,false);
            var plan=new SchoolRoster(101,Fund.SchoolSignup(s));
            Require(plan.Ask(0,SchoolRoster.Day.Tuesday) && plan.Seat(0,SchoolRoster.Day.Tuesday,2) &&
                Fund.ApplySchoolRoster(s,plan.Snapshot()).ok,"school class signed after departure");
            s=Reload(s);run=Fund.OpenYard(s,true);
            Require(!run.Tang && run.Ready(0) && run.Left==3,"take newly signed roll call back to site");
            Require(run.Ask(0) && run.Invite(0,PlacementRun.Job.Day),"Xu at day workbench");
            run.OpenParcel(0);run.OpenParcel(1);run.MoveBag(-1,1);
            run.Put(0,PlacementRun.Bay.Dispatch);run.Put(1,PlacementRun.Bay.Dispatch);
            run.LeaveStation();run.Ask(1);run.Invite(1,PlacementRun.Job.Day);run.Calibrate(true);
            Require(!run.CheckedByLearner(0) && run.Examined(0) && Fund.SaveYard(s,run),"open lids and a different person's inspection are distinct");
            s=Reload(s);run=Fund.OpenYard(s,true);
            Require(run.Sign(true) && run.Filled==0 && Fund.CloseYard(s,run).ok,"Lu cannot claim Xu's demonstration after restart");

            s=Invest();s.version=6;
            Require(Fund.OpenYard(s,true)==null && Fund.Operate(s,"class","employers").ok,"existing school contract still plays");
            s=Invest();s.time=1;cash=s.cash;
            Require(Fund.OpenYard(s,true)==null && s.time==1 && s.cash==cash,"one day cannot fund departure");
        }
    }
}
