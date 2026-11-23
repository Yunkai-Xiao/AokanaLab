using System;
using System.Linq;
using Day = FirstCheque.SchoolRoster.Day;

namespace FirstCheque.Editor
{
    internal static class SchoolEconomyChecks
    {
        static void Check(bool yes,string detail)
        {
            if(!yes)throw new InvalidOperationException("School roster: "+detail);
        }
        static FundState Offer(int season,string promise)
        {
            var s=Fund.Create(season);
            while(Fund.Current(s).id!="class")Check(Fund.Pass(s).ok,"skip other companies");
            Check(Fund.Talk(s,promise=="autonomy"?"curriculum":"placement").ok,"meet Tang");
            Check(Fund.Offer(s,promise=="autonomy"?70:45,promise=="autonomy"?12:14,promise).accepted,"school cheque");
            return s;
        }
        static float Quarter(int seed,int plan,string promise)
        {
            var s=Offer(seed,promise);var d=Fund.Deal(s,"class");
            Check(Fund.Workshop(s,"class",78,"陆齐这组用四分钟报上了周三的班。").ok,"adopt Lu's pilot");
            d.actions.Last().schoolForm=new SchoolRoster.Registration{appliedMask=2,
                xuTrial=SchoolRoster.XuForm.Waitlisted,luTrial=SchoolRoster.LuForm.WednesdayBooked,lu=SchoolRoster.LuForm.WednesdayBooked};
            var r=new SchoolRoster(seed,Fund.SchoolSignup(s));
            Check(!Fund.ReadyToExpand(s,d) && !Fund.Decide(s,"class","expand").ok,"a pilot cannot consent on a person's behalf");
            if(plan==0){
                Check(r.Ask(0,Day.Tuesday) && r.Seat(0,Day.Tuesday,2) && r.BookCrew(1),"hold a particular desk for Xu");
                Check(r.DeskOf(0)==2 && r.CrewDesk(0)==1,"warehouse uses the real empty desk");
            }else{
                if(plan==1)Check(r.Seat(2,Day.Off),"displace original student");
                else Check(r.Ask(2,Day.Saturday) && r.Seat(2,Day.Saturday),"rebook with personal consent");
                Check(r.BookCrew(3),"book entire class");
            }
            Check(r.TeacherAgrees==(plan!=1),"Tang's authority follows the outstanding seat");
            var copy=UnityEngine.JsonUtility.FromJson<SchoolRoster.Draft>(UnityEngine.JsonUtility.ToJson(r.Snapshot()));
            var restored=SchoolRoster.Restore(seed,r.Signup,copy);
            Check(restored!=null && restored.RollCall().Select(p=>p.desk).SequenceEqual(r.RollCall().Select(p=>p.desk)) &&
                restored.CallsLeft==r.CallsLeft,"individual desk and phone restoration");
            int time=s.time;float cash=s.cash;
            if(plan==1)Check(!Fund.ApplySchoolRoster(s,copy).ok && s.time==time && cash==s.cash,"require explicit signature over dissent");
            Check(Fund.ApplySchoolRoster(s,copy,plan==1).ok && !Fund.ApplySchoolRoster(s,copy,true).ok &&
                s.time==time-1 && s.cash==cash,"one operating day");
            var stored=d.actions.Last();
            Check(stored.schoolOverrideTeacher==(plan==1) && stored.changes.Last().Contains(plan==1?"保留异议":"唐蕙签字"),"records the signer");
            Check(Fund.SignedSchoolRoster(s).RollCall().Count(p=>p.Attends)==r.Attending+r.WarehouseSeats,"retain signed attendance");
            Check(Fund.CloseOperations(s).ok,"season close");
            if(promise=="autonomy")Check(d.fulfilled==(plan!=1),"quarter preserves the signed decision");
            Check(Fund.Exit(s,"class","hold").ok,"hold shares");
            return Fund.Report(s).nav;
        }
        public static void Run()
        {
            foreach(int seed in new[]{100,101}){
                float held=Quarter(seed,0,"channel"),forced=Quarter(seed,1,"channel"),agreed=Quarter(seed,2,"channel");
                Check(held>forced && (seed==101?agreed>held:agreed<held),"same-exit return depends on actual attendance and next class");
            }
            Quarter(101,1,"autonomy");Quarter(101,2,"autonomy");
            var form=new SchoolRoster.Registration{xu=SchoolRoster.XuForm.Waitlisted,textWaitlist=true,appliedMask=1};
            var r=new SchoolRoster(101,form);
            Check(!r.Seat(0,Day.Tuesday),"waitlist does not reserve");
            Check(r.PlaceCrew(2,2) && !r.PlaceCrew(1,2) && !r.PlaceCrew(2,0),"named helmet cannot displace another learner");
            var hats=SchoolRoster.Restore(101,form,r.Snapshot());
            Check(hats.CrewDesk(2)==2 && hats.WarehouseSeats==1 && hats.RollCall().Single(a=>a.badge==5).Attends &&
                !hats.RollCall().Single(a=>a.badge==3).Attends,"same named crew and desk after restore");
            Check(r.PlaceCrew(2,-1) && r.WarehouseSeats==0,"returning a single helmet removes just that person");
            Check(r.Seat(2,Day.Off) && r.BookCrew(3),"fill class");
            int events=r.Snapshot().entries.Length;
            Check(!r.Ask(0,Day.Tuesday) && !r.Confirmed(0,Day.Tuesday) && r.CallsLeft==2 &&
                r.Snapshot().entries.Length==events,"do not send an empty-seat notice for a full class");
            Check(r.BookCrew(2) && r.Ask(0,Day.Tuesday) && r.CallsLeft==2 && r.Seat(0,Day.Tuesday,2),"real opening and returned text");
            Check(r.Ask(0,Day.Saturday) && !r.Seat(0,Day.Saturday),"Xu cannot attend Saturday");
            var pencil=new SchoolRoster(101,default(SchoolRoster.Registration));
            Check(pencil.Ask(0,Day.Tuesday) && pencil.Seat(0,Day.Tuesday,2),"promise a desk before product work");
            var luForm=new SchoolRoster.Registration{appliedMask=2,lu=SchoolRoster.LuForm.WednesdayBooked};
            var resumed=SchoolRoster.Resume(101,luForm,pencil.Snapshot());
            Check(resumed!=null && resumed.CallsLeft==1 && resumed.DeskOf(0)==2 && resumed.SeatOf(1)==Day.Wednesday,
                "an unrelated pilot preserves the already promised physical desk and spent call");
            resumed=SchoolRoster.Restore(101,luForm,resumed.Snapshot());
            Check(resumed!=null && resumed.CallsLeft==1 && resumed.Seat(0,Day.Off) && !resumed.TeacherAgrees,
                "campus transfer still remembers the broken promise after save and reload");
            pencil=new SchoolRoster(101,default(SchoolRoster.Registration));
            Check(pencil.Ask(2,Day.Wednesday) && pencil.Seat(2,Day.Wednesday),"rebook original student first");
            resumed=SchoolRoster.Resume(101,luForm,pencil.Snapshot());
            Check(resumed.SeatOf(2)==Day.Wednesday && resumed.SeatOf(1)==Day.Off && resumed.Confirmed(1,Day.Wednesday) &&
                !resumed.TeacherAgrees && resumed.CallsLeft==1,"incoming paperwork cannot evict an existing student");
            pencil=new SchoolRoster(101,default(SchoolRoster.Registration));
            Check(pencil.Ask(1,Day.Saturday),"ask Lu without seating him");
            resumed=SchoolRoster.Resume(101,luForm,pencil.Snapshot());
            Check(resumed.SeatOf(1)==Day.Wednesday && resumed.Confirmed(1,Day.Saturday) && resumed.CallsLeft==1,
                "a new written reservation with a free desk takes effect despite an earlier phone inquiry");
            var noForm=Offer(101,"channel");Check(Fund.FieldShift(noForm,"class",99,"这一班大半学员及时排上。").ok,"book shift");
            var blank=new SchoolRoster(101,Fund.SchoolSignup(noForm));
            Check(blank.SeatOf(0)==Day.Off && blank.SeatOf(1)==Day.Off && !Fund.ReadyToExpand(noForm,Fund.Deal(noForm,"class")),
                "a shift score cannot enroll either person");
            noForm.version=5;
            Check(!Fund.UsesSchoolRoster(noForm,"class") && Fund.Decide(noForm,"class","steady").ok,"preserve old season choices");
        }
    }
}
