using System.Linq;

namespace FirstCheque
{
    public static partial class Fund
    {
        public static bool UsesYard(FundState s,string id) => s!=null && s.version>=7 && s.batchSeed!=0 && id=="class";

        public static bool CanVisitYard(FundState s,out string reason)
        {
            reason="";
            if (!UsesYard(s,"class")) reason="这份合同沿用签约时的园区安排。";
            else {
                var d=Deal(s,"class");
                if(d.actions.Any(a=>a.id=="employers")) reason="这季的试岗已经结过账了。";
                else reason=CheckAction(s,"class",d.yardDeparted?0:2,0)?.message ?? "";
            }
            return reason.Length==0;
        }

        public static PlacementRun OpenYard(FundState s,bool withTang)
        {
            if(!CanVisitYard(s,out _))return null;
            var d=Deal(s,"class");
            var roster=SignedSchoolRoster(s);
            if(d.yardDeparted){
                var resumed=PlacementRun.Restore(s.batchSeed,roster,d.yardDraft);
                if(resumed!=null && resumed.AttachCourse(roster))d.yardDraft=resumed.Snapshot();
                return resumed;
            }
            var run=new PlacementRun(s.batchSeed,roster,withTang);
            d.yardDraft=run.Snapshot();
            d.yardDeparted=true;
            s.time-=2;
            Record(s,Company("class"),"yardDeparture",(withTang?"唐蕙和你一起去了物流园。":"你独自带队去了物流园。")+"园区出工位和样箱，你留出两个工作日陪学员试岗。");
            return run;
        }

        public static bool SaveYard(FundState s,PlacementRun run)
        {
            if(!UsesYard(s,"class") || run==null || run.Season!=s.batchSeed)return false;
            var d=Deal(s,"class");
            if(!d.yardDeparted)return false;
            var snapshot=run.Snapshot();
            var prior=d.yardDraft;
            if(prior==null || prior.events==null || snapshot.tang!=prior.tang ||
                snapshot.startedWithCourse!=prior.startedWithCourse || snapshot.events.Length<prior.events.Length ||
                !snapshot.events.Take(prior.events.Length).SequenceEqual(prior.events))return false;
            var restored=PlacementRun.Restore(s.batchSeed,SignedSchoolRoster(s),snapshot);
            if(restored==null)return false;
            d.yardDraft=snapshot;
            return true;
        }

        public static FundResult CloseYard(FundState s,PlacementRun run)
        {
            if(!CanVisitYard(s,out string why))return Fail(why);
            if(!SaveYard(s,run))return Fail("请先核对这趟试岗的工单。");
            var d=Deal(s,"class");
            var validated=PlacementRun.Restore(s.batchSeed,SignedSchoolRoster(s),d.yardDraft);
            validated.Finish();
            var receipt=validated.Result();
            receipt.yardReceipt=validated.Snapshot();
            // The two working days were reserved at departure, including for an empty return.
            receipt.cost=0;receipt.time=0;
            var result=ApplyAction(s,Company("class"),receipt,0,validated.ChannelKept?"channel":null,
                validated.Filled>0 && validated.Tang?4:0);
            receipt.time=2;
            d.yardDeparted=false;d.yardDraft=null;
            return result;
        }
    }

    public partial class FloorGame
    {
        bool CanVisitYard(out string reason) => Fund.CanVisitYard(S,out reason);
        PlacementRun OpenYard(bool withTang)
        {
            var run=Fund.OpenYard(S,withTang);
            if(run!=null)Save();
            return run;
        }
        void SaveYard(PlacementRun run){if(Fund.SaveYard(S,run))Save();}
        string CloseYard(PlacementRun run)
        {
            var result=Fund.CloseYard(S,run);
            if(!result.ok){Notice(result.message);return "";}
            Save();return result.message;
        }
        string YardRecord()=>WorkRecord("employers")?.summary ?? "";
    }
}
