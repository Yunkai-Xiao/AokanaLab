using System;
using System.Linq;
using Bay=FirstCheque.PlacementRun.Bay;
using Job=FirstCheque.PlacementRun.Job;

namespace FirstCheque.Editor
{
    public static class PlacementWorkChecks
    {
        static void Expect(bool condition,string label)
        {
            if(!condition)throw new InvalidOperationException("Placement floor: "+label);
        }
        static FundState Position(int seed)
        {
            var s=Fund.Create(seed);
            while(Fund.Current(s).id!="class")Expect(Fund.Pass(s).ok,"reach school");
            Expect(Fund.Talk(s,"placement").ok && Fund.Offer(s,45,14,"channel").accepted,"fixed cheque");
            var classPlan=new SchoolRoster(seed,Fund.SchoolSignup(s));
            Expect(classPlan.Ask(1,SchoolRoster.Day.Wednesday) && classPlan.Seat(1,SchoolRoster.Day.Wednesday) &&
                Fund.ApplySchoolRoster(s,classPlan.Snapshot()).ok,"signed class register");
            return s;
        }
        static void Dispatch(PlacementRun r,int student,Job job,bool repair)
        {
            Expect(r.Ask(student) && r.Invite(student,job),"agree job and seat");
            r.OpenParcel(0);r.OpenParcel(1);
            int bad=Enumerable.Range(0,2).Single(i=>!r.Conforms(i));
            if(repair)Expect(job==Job.Day?r.MoveBag(-1,bad):r.Relabel(bad,true),"physically fix box");
            for(int i=0;i<2;i++)Expect(r.Put(i,r.Conforms(i)?Bay.Dispatch:Bay.Hold),"physical bay");
            Expect(r.Sign(true),"worker scans for foreman");
        }
        static float Quarter(int seed,bool repairDay,string exit)
        {
            var s=Position(seed);int days=s.time;float money=s.cash;var r=Fund.OpenYard(s,true);
            Dispatch(r,1,Job.Day,repairDay);Dispatch(r,2,Job.Evening,!repairDay);
            Expect(r.Finished && r.ChannelKept && r.Left==0 && r.Filled==2 && r.CompanyFee==2700 &&
                r.RepeatFee==(r.HighDemand(repairDay?Job.Day:Job.Evening)?3600:900),"actual school fee, next order and two personal signatures");
            Expect(Fund.CloseYard(s,r).ok && s.time==days-2 && s.cash==money,"one charge and actual posting");
            Expect(Fund.CloseOperations(s).ok && Fund.Deal(s,"class").fulfilled && Fund.Exit(s,"class",exit).ok,"full quarter and promise");
            return Fund.Report(s).nav;
        }
        public static void Run()
        {
            foreach(int seed in new[]{101,100}){
                float day=Quarter(seed,true,"hold"),night=Quarter(seed,false,"hold");
                Expect(seed==101?day>night:night>day,"opportunity cost at same investment and exit");
                Expect(Quarter(seed,true,"sell")==Quarter(seed,false,"sell"),"same amount collected this term");
            }
            var s=Position(101);var signed=Fund.SignedSchoolRoster(s);var r=Fund.OpenYard(s,true);
            r.Ask(1);r.Invite(1,Job.Day);r.OpenParcel(0);r.OpenParcel(1);
            Expect(r.MoveBag(-1,0)&&r.Pieces(0)==18 && r.Pieces(1)==6,"overfill is real");
            Expect(r.LeaveStation() && r.Invite(1,Job.Day) && r.Pieces(0)==18 && r.SpareBags==0,"leaving cannot replace a real carton");
            r=PlacementRun.Restore(101,signed,r.Snapshot());
            Expect(r!=null && r.Examined(0) && r.Pieces(0)==18 && r.Left==2,"restore open carton");
            Expect(r.MoveBag(0,1) && r.Conforms(0)&&r.Conforms(1),"move excess six across crates");
            r.Put(0,Bay.Dispatch);r.Put(1,Bay.Dispatch);r.Sign(true);
            Expect(r.Finished && r.Filled==1 && !r.ChannelKept && r.Result().summary.Contains("还差一个名额"),"repair used last window, one actual offer");
            r=new PlacementRun(101,null,true);r.Ask(0);
            Expect(!r.Invite(0,Job.Evening)&&r.Invite(0,Job.Day)&&!r.Ready(0),"employment hours are personal");
            Expect(!r.Calibrate(false)&&r.Calibrate(true),"unassessed needs a test carton");
            r.OpenParcel(0);r.OpenParcel(1);r.Put(0,Bay.Dispatch);r.Put(1,Bay.Hold);
            Expect(r.Sign(false)&&r.Filled==0 && !r.Finished && r.Sign(true)&&r.Filled==1,"one actual appeal");
            r=new PlacementRun(101,signed,false);r.Ask(2);r.Invite(2,Job.Evening);
            Expect(r.Top(0)!=r.Top(1)&&!r.Relabel(0,true),"different visible transfer labels and closed original");
            r.Put(0,Bay.Dispatch);r.Put(1,Bay.Dispatch);r.Sign(true);r.Finish();
            Expect(r.Filled==0 && !r.ChannelKept && r.Slips[(int)Job.Evening].outcome==PlacementRun.Outcome.Rejected,"blind form filling fails");
            r=new PlacementRun(101,null,false);
            r.Ask(0);r.Invite(0,Job.Day);Expect(r.GateAvailable && r.Calibrate(true) && !r.GateAvailable && r.Left==3,"one real induction at gate");
            r.LeaveStation();r.Ask(2);r.Invite(2,Job.Evening);
            Expect(r.Calibrate(true)&&r.Left==2,"second induction occupies dock");
            r=PlacementRun.Restore(101,null,r.Snapshot());
            Expect(r!=null && !r.GateAvailable && r.Left==2,"reloading cannot lend a second gate station");
            r=new PlacementRun(101,null,false);
            r.Ask(0);r.Invite(0,Job.Day);r.Calibrate(true);r.OpenParcel(0);r.OpenParcel(1);
            r.Put(0,Bay.Dispatch);r.Put(1,Bay.Hold);r.Sign(true);
            r.Ask(2);r.Invite(2,Job.Evening);r.Calibrate(true);r.OpenParcel(0);r.OpenParcel(1);
            r.Put(0,Bay.Hold);r.Put(1,Bay.Dispatch);r.Sign(true);
            Expect(r.Finished && r.ChannelKept && r.Left==0,"two unassessed entrants can train and sign if Tang arranges the gate");
            r=new PlacementRun(101,null,true);r.Ask(1);r.Invite(1,Job.Day);
            Expect(!r.Ready(1) && r.AttachCourse(signed) && r.Person==1 && r.Ready(1) && r.Left==3,"new attendance recognized in active work bay");
            r=PlacementRun.Restore(101,signed,r.Snapshot());
            Expect(r!=null && r.Person==1 && r.Ready(1) && !r.AttachCourse(signed),"resume enrolled worker with current order");
            r=new PlacementRun(101,null,true);r.Ask(1);r.Invite(1,Job.Day);r.Calibrate(true);
            Expect(r.AttachCourse(signed) && r.Left==2,"later signed class cannot refund completed induction");
        }
    }
}
