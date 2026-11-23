using System.Linq;

namespace FirstCheque
{
    public static partial class Fund
    {
        public static bool UsesSchoolRoster(FundState s,string company) =>
            s != null && s.version >= 6 && s.batchSeed != 0 && company == "class";
        public static SchoolRoster.Registration SchoolSignup(FundState s)
        {
            var workshop = Deal(s,"class").actions.FirstOrDefault(a=>a.id=="workshop");
            return workshop == null ? default(SchoolRoster.Registration) : workshop.schoolForm;
        }
        public static bool OverruledTeam(DealState deal) => deal.actions.Any(a=>a.id=="decision" &&
            (a.release=="schoolRoster" ? a.schoolOverrideTeacher : a.release=="expand"));
        public static SchoolRoster SignedSchoolRoster(FundState s)
        {
            var plan=Deal(s,"class").actions.FirstOrDefault(a=>a.id=="decision" && a.release=="schoolRoster")?.schoolPlan;
            return plan==null ? null : SchoolRoster.Restore(s.batchSeed,plan.signup,plan);
        }
        public static FundResult ApplySchoolRoster(FundState s,SchoolRoster.Draft draft,bool overrideTeacher = false)
        {
            if (!UsesSchoolRoster(s,"class")) return Fail("本季沿用原来的班表。");
            var denied = CheckAction(s,"class",1,0);
            if (denied != null) return denied;
            var deal = Deal(s,"class");
            if (deal.actions.Any(a=>a.id=="decision")) return Fail("这季的周二班表已经入账了。");
            var run = SchoolRoster.Restore(s.batchSeed,SchoolSignup(s),draft);
            if (run == null) return Fail("请按前台现存的底单重新排班。");
            if (!run.TeacherAgrees && !overrideTeacher) return Fail(run.TeacherNote);
            var result = run.Result();
            result.schoolPlan=run.Snapshot();
            var receipt = ApplyAction(s,Company("class"),result,0,run.TeacherAgrees ? "autonomy" : null,
                run.TeacherAgrees ? 4 : 0);
            if (!run.TeacherAgrees && deal.commitment == "autonomy")
            {
                deal.fulfilled = false;
                deal.trust = System.Math.Max(0,deal.trust-10);
            }
            return receipt;
        }
    }
}
