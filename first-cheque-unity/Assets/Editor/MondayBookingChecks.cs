using System;
using System.Linq;
using UnityEngine;

namespace FirstCheque.Editor
{
    internal static class MondayBookingChecks
    {
        static void Require(bool pass,string label){if(!pass)throw new InvalidOperationException("Monday fund booking: "+label);}
        static FundState Reload(FundState s)=>Fund.Normalize(JsonUtility.FromJson<FundState>(JsonUtility.ToJson(s)));
        internal static void Run()
        {
            var s=Fund.Create(101);
            s.version=7; // Exercise a Friday contract signed before financing terms were introduced.
            while(Fund.Current(s).id!="class")Require(Fund.Pass(s).ok,"reach school");
            Require(Fund.Talk(s,"placement").ok && Fund.Offer(s,45,14,"channel").accepted,"sign shares");
            Require(Fund.OpenMonday(s)==null,"no workshop without appointments");
            var yard=Fund.OpenYard(s,false);
            foreach(var job in new[]{PlacementRun.Job.Day,PlacementRun.Job.Evening}){
                int p=job==PlacementRun.Job.Day?0:1;
                Require(yard.Ask(p) && yard.Invite(p,job) && yard.Calibrate(true),"ask before scheduling");
                for(int i=0;i<2;i++){yard.OpenParcel(i);yard.Put(i,yard.Conforms(i)?PlacementRun.Bay.Dispatch:PlacementRun.Bay.Hold);}
                Require(yard.Sign(true),"learner agreed");
            }
            Require(Fund.CloseYard(s,yard).ok && s.version==7,"accept genuine prior version's contract");
            var original=JsonUtility.ToJson(Fund.Deal(s,"class").actions.Last());
            int time=s.time;s.time=0;
            Require(Fund.OpenMonday(s)==null,"opening still needs one day");
            s.time=time;s=Reload(s);
            var deal=Fund.Deal(s,"class");
            float cash=s.cash;
            var visit=Fund.OpenMonday(s);
            var stale=Fund.OpenMonday(s);
            Require(visit!=null && s.time==time-1 && s.cash==cash && visit.EnterShift(),"start exactly one day");
            Require(visit.MeetAtGate(0) && visit.Open(true) && Fund.SaveMonday(s,visit) && !Fund.SaveMonday(s,stale),"stale draft cannot erase escort");
            s=Reload(s);visit=Fund.OpenMonday(s);deal=Fund.Deal(s,"class");
            Require(visit.Current.Opened && visit.Current.StudentChecked && visit.Current.Content==6 && visit.Current.Time==1,"same carton on return");
            Require(visit.BagFromShelf(true) && visit.LoadTruck(true) && Fund.SaveMonday(s,visit),"load second van after training");
            Require(Fund.CloseOperations(s).ok,"close quarter while parked");
            var result=deal.actions.Single(a=>a.id=="firstMonday");
            var confirmed=FirstMonday.Restore(s,result.mondayReceipt);
            Require(confirmed!=null && confirmed.Finished && !confirmed.Shifts[1].Started && !confirmed.Shifts[1].Loaded &&
                confirmed.Shifts[0].Independent && deal.fulfilled && !deal.mondayStarted &&
                JsonUtility.ToJson(deal.actions.Single(a=>a.id=="employers"))==original &&
                s.time==time-1 && s.cash==cash && result.time==1 && result.cost==0 &&
                !Fund.CloseMonday(s,visit).ok && Fund.Exit(s,"class","hold").ok,
                "unseen evening stays unknown; old receipt, cash, and written pledge preserved");
        }
    }
}
