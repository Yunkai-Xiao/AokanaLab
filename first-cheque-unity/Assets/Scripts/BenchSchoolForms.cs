namespace FirstCheque
{
    public sealed partial class BenchPlay
    {
        public SchoolRoster.Registration SignedSchoolForm { get; private set; }

        void CaptureSchoolForm(bool broad, int pilot)
        {
            if (product.id != "class") return;
            SignedSchoolForm = SchoolForm(product,draft,result,broad,pilot);
        }
        static SchoolRoster.Registration SchoolForm(Product product,Draft draft,Result result,bool broad,int pilot)
        {
            var trialXu = ClassifyXu(result.after[0], draft);
            var trialLu = ClassifyLu(result.after[1]);
            return new SchoolRoster.Registration {
                xu = broad || pilot == 0 ? trialXu : SchoolRoster.XuForm.NoRecord,
                lu = broad || pilot == 1 ? trialLu : SchoolRoster.LuForm.NoRecord,
                textWaitlist = (broad || pilot == 0) && draft.component == 1 && trialXu == SchoolRoster.XuForm.Waitlisted,
                appliedMask = broad ? 3 : 1 << pilot, xuTrial = trialXu, luTrial = trialLu
            };
        }
        static SchoolRoster.XuForm ClassifyXu(Observation observation, Draft form)
        {
            if (!observation.error) return SchoolRoster.XuForm.Waitlisted;
            int paid = System.Array.IndexOf(form.order, 2);
            return System.Array.IndexOf(form.order, 0) > paid || System.Array.IndexOf(form.order, 1) > paid
                ? SchoolRoster.XuForm.Refunded : SchoolRoster.XuForm.WrongDay;
        }
        static SchoolRoster.LuForm ClassifyLu(Observation observation) =>
            observation.error ? SchoolRoster.LuForm.MissedReply : SchoolRoster.LuForm.WednesdayBooked;
        static void CheckSchoolForms()
        {
            var p=Products["class"];var d=Baseline(p);
            d.mode=1;d.guard=1;
            var tested=Test(p,d);
            var lu=SchoolForm(p,d,tested,false,1);
            if(lu.appliedMask!=2 || lu.xuTrial!=SchoolRoster.XuForm.Waitlisted || lu.xu!=SchoolRoster.XuForm.NoRecord ||
                lu.lu!=SchoolRoster.LuForm.WednesdayBooked || lu.textWaitlist)
                throw new System.InvalidOperationException("Flexible student pilot replaced a different student's enrollment.");
            d.component=1;tested=Test(p,d);
            var xu=SchoolForm(p,d,tested,false,0);
            if(!tested.CanPilot(0) || xu.xu!=SchoolRoster.XuForm.Waitlisted || !xu.textWaitlist ||
                xu.luTrial!=SchoolRoster.LuForm.MissedReply || xu.lu!=SchoolRoster.LuForm.NoRecord)
                throw new System.InvalidOperationException("Waitlist pilot lost its own invitation or changed the other student's seat.");
        }
    }
}
