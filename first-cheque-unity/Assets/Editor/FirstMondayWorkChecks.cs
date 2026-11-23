using System;
using System.Linq;
using Job=FirstCheque.PlacementRun.Job;
using Bay=FirstCheque.PlacementRun.Bay;
using Presence=FirstCheque.FirstMonday.Presence;

namespace FirstCheque.Editor
{
    public static class FirstMondayWorkChecks
    {
        static void Check(bool ok,string step)
        {
            if(!ok)throw new InvalidOperationException("First Monday: "+step);
        }

        static FundState Friday(int seed,bool day=true,bool night=true,bool full=false)
        {
            var s=Fund.Create(seed);
            s.version=7; // The shipping 0.13 format already contained the signed onsite tickets.
            while(Fund.Current(s).id!="class")Check(Fund.Pass(s).ok,"reach the school");
            Check(Fund.Talk(s,"placement").ok&&Fund.Offer(s,45,14,"channel").accepted,"same cheque");
            var r=Fund.OpenYard(s,false);
            foreach(var job in new[]{Job.Day,Job.Evening}){
                if(job==Job.Day?!day:!night)continue;
                int person=job==Job.Day?0:1;
                Check(r.Ask(person)&&r.Invite(person,job)&&r.Calibrate(true),"actual shift agreement");
                r.OpenParcel(0);r.OpenParcel(1);
                Check(r.CheckedByLearner(0)&&r.CheckedByLearner(1),"both boxes personally opened");
                if(full){
                    int b=Enumerable.Range(0,2).Single(i=>!r.Conforms(i));
                    Check(job==Job.Day?r.MoveBag(-1,b):r.Relabel(b,true),"correct the designated box");
                }
                for(int b=0;b<2;b++)Check(r.Put(b,r.Conforms(b)?Bay.Dispatch:Bay.Hold),"place original shipment");
                Check(r.Sign(true),"both sides sign");
            }
            Check(Fund.CloseYard(s,r).ok,"actual saved Friday receipt");
            return s;
        }

        static FirstMonday Continue(FundState s,FirstMonday run)
        {
            var snap=run.Snapshot();
#if UNITY_EDITOR
            snap=UnityEngine.JsonUtility.FromJson<FirstMonday.Draft>(UnityEngine.JsonUtility.ToJson(snap));
#endif
            var next=FirstMonday.Restore(s,snap);
            Check(next!=null&&next.Snapshot().events.SequenceEqual(snap.events)&&next.Reply==run.Reply,"resume exact command history and message");
            return next;
        }

        static float Quarter(bool escort,string exit)
        {
            var s=Friday(101);
            var d=Fund.Deal(s,"class");
            var prior=d.actions.Single(a=>a.id=="employers");
            int days=s.time;
            float cash=s.cash;
            string friday=prior.summary;
            var m=Fund.OpenMonday(s);
            Check(s.time==days-1&&m.Current.Job==Job.Day&&!m.Current.Started&&m.Current.Status==Presence.Unverified,"reserve one day without inventing attendance");
            Check(m.EnterShift(),"visit the day shift");
            var am=m.Current;
            Check(am.Person==0&&am.Status==Presence.Expected&&am.OldBox==1&&am.OldContent==6&&am.InitialSpare==1&&(am.PriorCheckers&1)!=0,"Xu's actual held box");
            Check(m.Shifts[1].Status==Presence.Unverified,"unvisited Lu is unverified");
            Check(!m.MeetAtGate(1),"Lu cannot sign for Xu");
            if(escort)Check(m.MeetAtGate(0)&&am.Notice.Contains("本人工牌已刷"),"Xu enters and the gate reports her current location");
            Check(m.Open(escort)&&m.BagFromShelf(escort),"correct the six-pair shortage");
            var stale=Fund.OpenMonday(s);
            Check(Fund.SaveMonday(s,m)&&!Fund.SaveMonday(s,stale),"old in-memory position cannot overwrite the actual work");
            m=Continue(s,Fund.OpenMonday(s));
            Check(m.Current.Time==(escort?2:1)&&m.Current.Content==12&&m.Current.ShelfBags==0,"resume corrected cargo without refunding time");
            Check(m.LoadTruck(escort),"day shipment loaded");
            if(!escort){
                Check(m.Current.Status==Presence.MissedBriefing&&m.Current.Notice.Contains("点完名"),"gate updates after roll call");
                Check(m.Rebook()&&m.Shifts[0].Notice.Contains("约好下周"),"missed day shift rebooked");
            }
            Check(m.Current.Person==1&&!m.Current.Started&&m.Current.Status==Presence.Unverified,"evening must be observed separately");
            Check(m.EnterShift()&&m.Current.Status==Presence.Arrived&&m.Current.OldBox==0&&m.Current.Content==71&&(m.Current.PriorCheckers&2)!=0,"Lu attends with his own original transfer ticket");
            Check(m.Open(true)&&m.PrintLabel(true,true)&&m.LoadTruck(true)&&m.CloseShift(),"Lu personally verifies, labels and loads the return");
            var action=m.Result();
            Check(action.summary.Contains(escort?"到岗2人":"到岗1人")&&action.summary.Contains(escort?"服务费900元":"服务费1800元")&&action.summary.Contains(escort?"带教3000元":"带教1500元"),"record operational outcomes separately");
            Check(Fund.CloseMonday(s,m).ok&&!Fund.CloseMonday(s,m).ok&&s.time==days-1&&s.cash==cash,"one day charged once, no extra cash or duplicate receipt");
            Check(prior.summary==friday&&prior.time==2&&d.fulfilled&&FirstMonday.FromReceipt(s).Shifts[0].OldContent==6,"Monday cannot rewrite Friday or its fulfilled pledge");
            Check(Fund.CloseOperations(s).ok&&Fund.Exit(s,"class",exit).ok,"quarter close");
            return Fund.Report(s).nav;
        }

        static void Interruptions()
        {
            var s=Friday(101);
            var m=FirstMonday.FromReceipt(s);
            Check(m.EnterShift()&&m.MeetAtGate(0)&&m.FinishDay(),"stop after seeing Xu");
            m=Continue(s,m);
            Check(m.Finished&&m.Shifts[0].Status==Presence.Arrived&&!m.Shifts[1].Started&&m.Shifts[1].Status==Presence.Unverified&&m.Result().changes[1].Contains("本班未跟进"),"unvisited evening stays unknown after finishing and reloading");
            var wrong=m.Snapshot();
            wrong.events[0].site=1;
            Check(FirstMonday.Restore(s,wrong)==null&&FirstMonday.Restore(Friday(101,true,false,true),m.Snapshot())==null,"reject forged stage and different signed source in same season");
            m=FirstMonday.FromReceipt(s);
            Check(m.EnterShift()&&m.FinishDay()&&m.Shifts[0].Status==Presence.Unverified&&!m.Shifts[1].Started,"leaving before roll call certifies neither absence nor arrival");
            m=FirstMonday.FromReceipt(s);
            Check(m.EnterShift()&&m.MeetAtGate(0)&&m.Open(true)&&m.BagFromShelf(false)&&!m.LoadTruck(true)&&m.Open(true)&&m.LoadTruck(true),"student rechecks a box changed in their absence");
            m=FirstMonday.FromReceipt(s);
            Check(m.EnterShift()&&m.Open(false)&&m.LoadTruck(false)&&!m.Current.Loaded&&m.Current.Time==1,"wrong goods physically rejected and clock advanced");
            m=Continue(s,m);
            Check(!m.Current.Loaded&&m.Current.Content==6&&m.Current.Time==1,"rejected shipment persists");
        }

        public static void Run()
        {
            Check(Quarter(false,"sell")>Quarter(true,"sell")&&Quarter(true,"hold")>Quarter(false,"hold"),"same 14 percent position favors different strategies at different exits");
            Interruptions();
            Check(FirstMonday.FromReceipt(Friday(101,false,false))==null,"empty receipt creates no visit");
            var single=FirstMonday.FromReceipt(Friday(101,true,false,true));
            Check(single.Current.OldBox==-1&&single.Current.PriorOrder==3600&&!single.Shifts[1].Booked,"fully dispatched orders produce fresh cargo, no fictitious second shift");
            Check(single.EnterShift()&&single.MeetAtGate(0)&&single.Open(true)&&single.LoadTruck(true)&&single.CloseShift()&&single.Shifts[0].RanFirstTruck&&single.Shifts[0].Independent,"a previously corrected shipment leaves time to escort and load early");
            var absent=FirstMonday.FromReceipt(Friday(102,true,false));
            Check(absent.EnterShift()&&absent.Current.Status==Presence.Absent&&!absent.MeetAtGate(0)&&!absent.Open(true)&&absent.Rebook(),"a genuine absence can become a future appointment");
            Check(absent.CloseShift()&&absent.Result().summary.Contains("到岗0人"),"a new appointment is not actual attendance");
            var night=FirstMonday.FromReceipt(Friday(101,false,true));
            Check(night.Stage==1&&night.Current.Person==1&&!night.Current.Started,"single evening appointment only");
        }
    }
}
