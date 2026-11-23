using System;
using System.Linq;

namespace FirstCheque
{
    public static class ClearBatch
    {
        public static bool Active(FundState s)=>s!=null && s.version>=2 && s.batchSeed!=0;
        static bool Bad(FundState s)=>(s.batchSeed&1)==0;
        static bool Reworked(DealState d)=>d.actions.Any(x=>x.id=="rework");
        public sealed class Sample
        {
            internal readonly int seed;
            readonly bool weakSeat;
            public bool taken, fitted, aligned, wet;
            public int observation {get;private set;}
            internal bool sawLoose {get;private set;}
            internal int alignedReading {get;private set;}
            internal Sample(FundState s){seed=s.batchSeed;weakSeat=Bad(s);}
            public void Take(){taken=true;fitted=false;aligned=false;observation=0;}
            public void Fit(){if(!taken)return;fitted=true;aligned=false;observation=0;}
            public void Turn(){if(!fitted)return;aligned=!aligned;observation=0;}
            public bool Pressurize(){
                if(!fitted)return false;
                wet=!aligned || weakSeat;observation=!aligned?1:wet?3:2;
                if(aligned)alignedReading=observation;else sawLoose=true;
                return true;
            }
        }
        public static Sample TakeKit(FundState s)=>Active(s)?new Sample(s):null;
        static string Reading(int result)=>result==1?"刻线还没对齐，接头渗水。这次分不清是装法还是零件。":
            result==2?"按两条刻线装正后，压力保持在2格，接头没见水。":
            result==3?"按两条刻线装正后，压力仍从2格跌到1格，接头又渗水。":"";
        static string Comparison(bool loose,int aligned){
            string first=loose?"错位：2→1格，接头渗水。":"";
            string second=aligned==2?"对齐：保在2格，接头干燥。":aligned==3?"对齐：2→1格，接头仍渗水。":"";
            return first.Length>0 && second.Length>0?first+"\n"+second:first+second;
        }
        public static string ChequeNote(FundState s)=>Active(s)?Comparison(s.batchLooseObserved || s.batchReading==1,s.batchReading):"";
        internal static void RestoreReadings(FundState s)
        {
            if(!Active(s))return;
            // Earlier saves retained only their best reading, but a prior loose test
            // may still be present in the actual field journal.
            var records=s.log.Where(e=>e!=null && e.id=="clear" && e.type=="fieldVisit");
            if(s.batchReading==1 || records.Any(e=>e.text==Reading(1)))s.batchLooseObserved=true;
            var latest=records.LastOrDefault();
            string combined=ChequeNote(s);
            if(latest!=null && combined.Length>0)latest.text=combined;
        }
        public static string Note(Sample sample)=>sample==null?"":Reading(sample.observation);
        internal static Investigation Evidence(string note)=>new Investigation{id="returns",label="拆退件做保压",cost=1,text=note,insight="product"};
        public static FundResult Record(FundState s,Sample sample){
            bool owned=Financing.Active(s) && (s.phase=="deal" || s.phase=="operations") && Fund.Deal(s,"clear")?.status=="owned";
            if(!Active(s) || (!owned && Fund.Current(s)?.id!="clear") || sample==null || sample.seed!=s.batchSeed || sample.observation==0)
                return new FundResult{message="先把退件装好，打水看完一轮，再记下读数。"};
            var d=Fund.Deal(s,"clear");
            bool loose=s.batchLooseObserved || s.batchReading==1 || sample.sawLoose;
            int reading=sample.alignedReading!=0?sample.alignedReading:s.batchReading>=2?s.batchReading:1;
            string note=Comparison(loose,reading);
            if(!d.evidence.Any(e=>e.id=="returns")){
                if(owned){
                    var item=Evidence(note);
                    if(s.time<item.cost)return new FundResult{message="这次现场抽检需要一个工作日。"};
                    s.time-=item.cost;d.evidence.Add(item);
                    s.log.Add(new LogEntry{id="clear",company=Fund.Company("clear").name,type="fieldVisit",text=note});
                }else{
                    var result=Fund.RecordInvestigation(s,"returns",note,true);
                    if(!result.ok)return result;
                }
            }else if(note!=ChequeNote(s)){
                d.evidence[d.evidence.FindIndex(e=>e.id=="returns")]=Evidence(note);
                var entry=s.log.LastOrDefault(e=>e.id=="clear" && e.type=="fieldVisit");
                if(entry==null)s.log.Add(new LogEntry{id="clear",company=Fund.Company("clear").name,type="fieldVisit",text=note});
                else entry.text=note;
            }
            s.batchReading=reading;s.batchLooseObserved=loose;
            return new FundResult{ok=true,message=note};
        }
        // Adjust the company's value in 万元, then allocate the change to the actual stake.
        // One blocked order is 6,000 units at 300元 contribution plus 30万元 of remediation.
        internal static double Value(FundState s,DealState d,bool hold,bool includeAction=true){
            if(!Active(s) || d.id!="clear")return 0;
            int company;
            if(!Bad(s))company=hold?162:0;
            else if(includeAction && Reworked(d))company=hold?78:-82;
            else company=hold?-90:-210;
            return d.stake*company/100.0;
        }
        internal static string Quarter(FundState s,DealState d){
            if(!Active(s) || d.id!="clear")return "";
            if(!Bad(s))return "经销商接下首批货，把补货排进了下季。";
            return Reworked(d)?"换过锁扣的机器通过了抽检。首批少发了一部分，下季还能补货。":
                "退件接连送回，经销商暂停了首批六千台。买方扣下了订单损失和返工准备金。";
        }
    }
}
