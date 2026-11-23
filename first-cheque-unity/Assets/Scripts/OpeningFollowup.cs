using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace FirstCheque
{
    // One appointment before Chen Nan returns to her own bakery. Last night's billing
    // is frozen; this morning concerns the kitchen van and tomorrow's handover.
    public sealed class OpeningFollowup
    {
        public const int WorkPeriods=3,Days=1,Cost=0;
        public enum Bin { Unsorted, ForSale, Reserved, Return }
        public enum Device { Till, Scale, Printer, Scanner }
        public enum FinishWith { Clerk, Courier }
        enum Operation { Connect, Clerk, Courier }
        [Serializable] public struct WorkLog { public int operation,device,firstBin,secondBin; }
        [Serializable] public sealed class Draft {
            public string receipt;
            public int visit,call,firstBin,secondBin;
            public bool onSite,finished;
            public WorkLog[] work;
        }
        public sealed class Shop
        {
            public readonly string Name;
            public readonly bool WasPaid, WasIndependent, RenewalAtNoon;
            public readonly int SetupNeeded, PracticeNeeded, LastSetup, LastPractice, Trays, Cutoff, PaperTrays, TrialStores;
            public int Setup {get;internal set;}
            public int Practice {get;internal set;}
            public int Delivered {get;internal set;}
            public bool Ready=>Setup==SetupNeeded && Practice==PracticeNeeded;
            public bool RenewalSecured=>WasPaid && RenewalAtNoon && Ready;
            internal Shop(OpeningRun.Shop s,int trays,int cutoff,int paper,bool renewal,int trialStores){
                Name=s.Name;WasPaid=s.Paid;WasIndependent=s.Independent;
                Setup=LastSetup=s.Setup;Practice=LastPractice=s.Practice;
                SetupNeeded=s.SetupNeeded;PracticeNeeded=s.PracticeNeeded;
                Trays=trays;Cutoff=cutoff;PaperTrays=paper;RenewalAtNoon=renewal;TrialStores=trialStores;
                Delivered=WasIndependent?trays:0;
            }
            public string DaybreakNote=>WasIndependent?(TrialStores>0?
                "店员会自己交清"+Trays+"筐。采购要陈楠在8:"+ (Cutoff*5).ToString("00")+"前当面验货、会签，才给另"+TrialStores+"家分店开三个月的付费试点。":
                "店员能独立交单，厨房照单发车。"):
                (WasPaid?"首月已付。":"昨晚没上线，首月费用不补记。")+
                "设备还差"+(SetupNeeded-LastSetup)+"项，店员还差"+(PracticeNeeded-LastPractice)+"次独立核单。"+
                "头车收"+Trays+"筐，8:"+ (Cutoff*5).ToString("00")+"截单。"+
                (RenewalAtNoon?"店长中午上报下月名单，要店员亲自交出一张正确的单才签续费。":"")+
                (TrialStores>0?"采购要陈楠当面验货。头车全数签收、双方会签，另"+TrialStores+"家分店才付三个月试点费。":"");
        }
        public sealed class Slip
        {
            public readonly string Text;
            public readonly int Pieces;
            internal readonly Bin correct;
            public Bin Placed {get;internal set;}
            internal Slip(string text,int pieces,Bin category){Text=text;Pieces=pieces;correct=category;}
        }
        readonly Shop[] all;
        readonly string receipt;
        readonly List<WorkLog> history=new List<WorkLog>(WorkPeriods);
        Slip[] slips=Array.Empty<Slip>();
        int courierTickets;
        bool trialSigned;
        public IReadOnlyList<Shop> Shops {get;}
        public IReadOnlyList<Slip> Slips=>Array.AsReadOnly(slips);
        public int Visit {get;private set;}=-1;
        public int Call {get;private set;}=-1;
        public int Used {get;private set;}
        public bool OnSite {get;private set;}
        public bool Finished {get;private set;}
        public string Reply {get;private set;}="";
        public string PhoneReply {get;private set;}="";
        public int ExtraReady=>all.Count(s=>s.Ready && !s.WasIndependent);
        public int ExtraTrays=>all.Where(s=>!s.WasIndependent).Sum(s=>s.Delivered);
        public int SavedRenewals=>all.Count(s=>s.RenewalSecured && !s.WasIndependent);
        public int NewTrialStores=>trialSigned?all[Visit].TrialStores:0;
        public int TrialFeesYuan=>NewTrialStores*3*OpeningRun.MonthlyFeeYuan;
        public int Remaining=>WorkPeriods-Used;
        public Device? PendingDevice=>Visit>=0 && all[Visit].Setup<all[Visit].SetupNeeded?(Device?)(all[Visit].Setup%4):null;
        public static string DeviceName(Device d){
            switch(d){
                case Device.Till:return "收银机";
                case Device.Scale:return "电子秤";
                case Device.Printer:return "小票机";
                default:return "扫码枪";
            }
        }
        internal static string EncodeRoster(OpeningRun.Draft draft)=>string.Join(",",
            draft.visits.Select(x=>x.ToString(CultureInfo.InvariantCulture)));
        public static OpeningFollowup FromAdopted(FloorSave book)=>
            book?.fund==null || book.fund.time<Days || book.fund.cash<Cost?null:Restore(book,book.morning);
        internal static OpeningFollowup Restore(FloorSave book,Draft saved){
            var fund=book?.fund;
            if(fund==null || fund.version<5 || (fund.phase!="deal" && fund.phase!="operations"))return null;
            var deal=Fund.Deal(fund,"night");
            if(deal?.status!="owned" || deal.actions.Any(a=>a.id=="openingFollowup"))return null;
            var signed=deal.actions.Find(a=>a.id=="decision" && a.release=="opening");
            if(string.IsNullOrEmpty(signed?.openingRoster) || !Guid.TryParseExact(signed.openingReceiptId,"N",out _))return null;
            var fields=signed.openingRoster.Split(',');
            if(fields.Length!=OpeningRun.Slots*2)return null;
            var visits=new int[fields.Length];
            for(int i=0;i<fields.Length;i++)if(!int.TryParse(fields[i],NumberStyles.None,CultureInfo.InvariantCulture,out visits[i]))return null;
            var board=book.opening;
            if(board!=null && (board.elapsed!=0 || board.visits?.Length>0) &&
                (board.elapsed!=OpeningRun.Slots || board.visits==null || !visits.SequenceEqual(board.visits)))return null;
            var original=OpeningRun.Restore(new OpeningRun.Draft{elapsed=OpeningRun.Slots,visits=visits});
            if(!original.Finished || signed.saleAdjustment!=original.PaidCount ||
                signed.holdingAdjustment!=2*(2*original.IndependentCount-original.PaidCount))return null;
            var run=new OpeningFollowup(original,signed.openingReceiptId+"/"+signed.openingRoster);
            if(saved==null || (string.IsNullOrEmpty(saved.receipt) && (saved.work==null || saved.work.Length==0) && !saved.onSite && !saved.finished))return run;
            return run.Replay(saved)?run:null;
        }
        private OpeningFollowup(OpeningRun run,string receipt){
            this.receipt=receipt;
            // The morning manifest is a second document. It doesn't assert which
            // particular task was learned yesterday: only the saved work totals do that.
            int[] trays={8,5,6,4,7,5,4,3},cutoffs={2,2,1,3,2,3,3,2},paper={3,2,1,3,3,3,2,1};
            all=new Shop[run.Shops.Count];
            for(int i=0;i<all.Length;i++)all[i]=new Shop(run.Shops[i],trays[i],cutoffs[i],paper[i],i==1 || i==7,i==0?3:0);
            Shops=Array.AsReadOnly(all);
        }
        public Draft Snapshot()=>new Draft{receipt=receipt,visit=Visit,call=Call,onSite=OnSite,finished=Finished,
            work=history.ToArray(),firstBin=slips.Length==0?0:(int)slips[0].Placed,secondBin=slips.Length==0?0:(int)slips[1].Placed};
        bool Replay(Draft saved){
            if(saved.receipt!=receipt || saved.work==null || saved.work.Length>WorkPeriods)return false;
            if(saved.visit != -1 && !PlanVisit(saved.visit))return false;
            if(saved.call != -1 && !PlanCall(saved.call))return false;
            if(saved.onSite && !Dispatch())return false;
            foreach(var step in saved.work){
                if((Operation)step.operation==Operation.Connect){
                    if(!Connect((Device)step.device))return false;
                }else{
                    if(step.operation!=(int)Operation.Clerk && step.operation!=(int)Operation.Courier)return false;
                    if(!Place(0,(Bin)step.firstBin) || !Place(1,(Bin)step.secondBin) ||
                        !HandOver((Operation)step.operation==Operation.Clerk?FinishWith.Clerk:FinishWith.Courier))return false;
                }
            }
            if(slips.Length==2 && !Finished){
                if(!Place(0,(Bin)saved.firstBin) || !Place(1,(Bin)saved.secondBin))return false;
            }else if(saved.firstBin!=(slips.Length==0?0:(int)slips[0].Placed) ||
                     saved.secondBin!=(slips.Length==0?0:(int)slips[1].Placed))return false;
            if(saved.finished && !Finished && !Finish())return false;
            return Finished==saved.finished;
        }
        public bool AwaitingInspection=>OnSite && !Finished && Visit>=0 && all[Visit].WasIndependent &&
            all[Visit].TrialStores>0 && !trialSigned && Used<all[Visit].Cutoff;
        public bool CanVisit(int i)=>!OnSite && i>=0 && i<all.Length && (!all[i].WasIndependent || all[i].TrialStores>0);
        public bool CanCall(int i)=>!OnSite && i!=Visit && i>=0 && i<all.Length && !all[i].WasIndependent && all[i].WasPaid;
        public string CallForecast(int shop){
            if(shop<0 || shop>=all.Length)return "";
            var s=all[shop];
            if(!s.WasPaid)return s.Name+"昨晚没上线，厨房没留纸单。";
            string delivery=s.WasIndependent?s.Name+"会自己收齐"+s.Trays+"/"+s.Trays+"筐。":
                s.Name+"接到电话可凭纸单收"+s.PaperTrays+"/"+s.Trays+"筐，余"+(s.Trays-s.PaperTrays)+"筐赶不上头车。";
            if(s.TrialStores>0)return delivery+"陈楠不到场，采购不会签另"+s.TrialStores+"家分店的试点。";
            if(s.RenewalAtNoon && !s.WasIndependent)return delivery+"纸单只能收货，不能替店员做续费要看的独立核单。";
            return delivery;
        }
        string AwayResult(int shop){
            var s=all[shop];bool warned=shop==Call;
            string delivery=s.WasIndependent?s.Name+"店员照常收齐"+s.Delivered+"/"+s.Trays+"筐。":
                warned?s.Name+"按电话约好的纸单收了"+s.Delivered+"/"+s.Trays+"筐，余"+(s.Trays-s.Delivered)+"筐没赶上头车。":
                s.Name+"没人上门，也没约纸单，这趟车送出"+s.Delivered+"/"+s.Trays+"筐。";
            if(s.TrialStores>0)return delivery+"陈楠没到场验货，另"+s.TrialStores+"家分店这次没签试点。";
            if(s.RenewalAtNoon && !s.WasIndependent)return delivery+"店员还差"+(s.PracticeNeeded-s.Practice)+"次独立核单，本次没有新增续费回执。";
            return delivery;
        }
        public string[] OtherStoreResults(){
            if(!OnSite)return Array.Empty<string>();
            var lines=new List<string>();
            if(Call>=0)lines.Add(AwayResult(Call));
            else lines.Add("出发前没给别家打电话。");
            for(int i=0;i<all.Length;i++){
                var s=all[i];
                if(i==Visit || i==Call || !s.WasPaid)continue;
                if(s.TrialStores>0 || (s.RenewalAtNoon && !s.WasIndependent))lines.Add(AwayResult(i));
            }
            return lines.ToArray();
        }
        public bool PlanVisit(int shop){
            if(!CanVisit(shop))return false;
            Visit=shop;if(Call==shop)Call=-1;return true;
        }
        public bool PlanCall(int shop){
            if(OnSite || (shop!= -1 && !CanCall(shop)))return false;
            Call=shop;return true;
        }
        public bool Dispatch(){
            if(!CanVisit(Visit))return false;
            OnSite=true;
            if(Call>=0){
                var other=all[Call];other.Delivered=other.PaperTrays;
                PhoneReply=other.Name+"店长：你先去"+all[Visit].Name+"。我凭纸单收"+other.Delivered+"/"+other.Trays+"筐，余下"+(other.Trays-other.Delivered)+"筐赶不上头车。"+
                    (other.TrialStores>0?"采购要和你当面签，这次分店试点先搁着。":"");
            }
            PrepareTicket();return true;
        }
        void PrepareTicket(){
            var shop=all[Visit];
            if(shop.Setup<shop.SetupNeeded){
                slips=Array.Empty<Slip>();Reply=shop.Name+"自检：还读不到"+DeviceName(PendingDevice.Value)+"。先在收银台接好它。";return;
            }
            if(shop.Ready && !AwaitingInspection){slips=Array.Empty<Slip>();return;}
            int sample=(Visit+shop.Practice+courierTickets)%3;
            var stock=new Slip(sample==0?"冷柜下层：今早可上架的吐司":sample==1?"货架边：已拆箱、可以散卖的小餐包":"烤盘上：放凉后可售的牛角包",2+sample,Bin.ForSale);
            var exception=sample==1?new Slip("有厨房回收签：昨晚撤架，待退库",2,Bin.Return):
                new Slip("有取餐人签名：已付，九点来取",1+sample,Bin.Reserved);
            slips=(Visit+shop.Practice+courierTickets)%2==0?new[]{stock,exception}:new[]{exception,stock};
            Reply=AwaitingInspection?"店员已经交清"+shop.Trays+"筐。采购留下两张验货签，请陈楠核对去向，再和采购会签。":
                shop.Name+"送来两张货签。按实物去向分别放好，再交给店员复做，或直接赶这趟车。";
        }
        public bool Connect(Device cable){
            if(!OnSite || Finished || cable<Device.Till || cable>Device.Scanner || all[Visit].Setup>=all[Visit].SetupNeeded)return false;
            var s=all[Visit];bool correct=cable==PendingDevice;
            history.Add(new WorkLog{operation=(int)Operation.Connect,device=(int)cable});
            if(correct)s.Setup++;
            Used++;
            string note=correct?DeviceName(cable)+"已出测试单。":"插错接口，收银台仍然读不到"+DeviceName(PendingDevice.Value)+"。";
            PrepareTicket();
            if(s.Ready){
                if(Used<=s.Cutoff)s.Delivered=s.Trays;
                Reply=note+"店员之前已经会核单，现在能自己签收。";
            }else Reply=note+(s.Setup<s.SetupNeeded?"还缺"+DeviceName(PendingDevice.Value)+"。":"可以核对首车货签了。");
            if(Used==WorkPeriods || s.Ready)Finish();return true;
        }
        public bool Place(int slip,Bin bin){
            if(!OnSite || Finished || slip<0 || slip>=slips.Length || bin<Bin.Unsorted || bin>Bin.Return)return false;
            slips[slip].Placed=bin;return true;
        }
        public bool HandOver(FinishWith who){
            if(!OnSite || Finished || slips.Length!=2 || (who!=FinishWith.Clerk && who!=FinishWith.Courier))return false;
            if(slips.Any(x=>x.Placed==Bin.Unsorted)){Reply="还有货签没放进账栏。";return false;}
            var shop=all[Visit];
            bool inspection=AwaitingInspection;
            if(!inspection && who==FinishWith.Courier && (Used>=shop.Cutoff || shop.Delivered==shop.Trays)){
                Reply=shop.Delivered==shop.Trays?"首趟货已经交了，剩下时间可以让店员自己核。":"早车已经截单。还可以教店员接下一次交班。";return false;
            }
            history.Add(new WorkLog{operation=(int)(who==FinishWith.Clerk?Operation.Clerk:Operation.Courier),
                firstBin=(int)slips[0].Placed,secondBin=(int)slips[1].Placed});
            Used++;
            var wrong=slips.FirstOrDefault(x=>x.Placed!=x.correct);
            if(wrong!=null){
                Reply="店员把这张单退了回来：“"+wrong.Text+"”，这"+wrong.Pieces+"件的去向和你放的账栏对不上。";
            }else if(inspection){
                trialSigned=true;
                Reply="陈楠和采购核对了两张货签：头车收齐"+shop.Trays+"筐，采购签下另"+shop.TrialStores+"家店的付费试点。";
            }else if(who==FinishWith.Courier){
                shop.Delivered=shop.Trays;courierTickets++;PrepareTicket();
                Reply="陈楠亲自签了"+shop.Name+"的"+shop.Trays+"筐货。换一对货签，请店员动手。";
            }else{
                shop.Practice++;
                if(shop.Ready){
                    if(Used<=shop.Cutoff)shop.Delivered=shop.Trays;
                    Reply=shop.Name+"店员独立核完最后一张交接单。"+
                        (shop.Delivered==shop.Trays?"首车照单发货。":"这趟车已经走了，下次能自己交。");
                }else{PrepareTicket();Reply=shop.Name+"店员独立核对了一次，还差"+(shop.PracticeNeeded-shop.Practice)+"次；换下一对货签。";}
            }
            if(wrong==null && shop.WasPaid && shop.TrialStores>0 && shop.Delivered==shop.Trays && Used<=shop.Cutoff)trialSigned=true;
            if(Used==WorkPeriods || (shop.Ready && (!inspection || trialSigned || Used>=shop.Cutoff)))Finish();
            return true;
        }
        public bool InspectWithBuyer()=>AwaitingInspection && HandOver(FinishWith.Courier);
        public bool Finish(){
            if(!OnSite || Finished)return false;
            Finished=true;return true;
        }
        public string Record(){
            if(!Finished)return "";
            return string.Join("",ReceiptLines());
        }
        string[] ReceiptLines(){
            var s=all[Visit];
            string handover="陈楠去了"+s.Name+"。设备 "+s.LastSetup+"→"+s.Setup+"/"+s.SetupNeeded+
                "，店员独立核单 "+s.LastPractice+"→"+s.Practice+"/"+s.PracticeNeeded+"。"+
                (s.Ready?(s.WasPaid?"店员下次能自己交班。":"设备与店员已就绪，昨晚错过的月费不补收。"):"下次交班仍需协助。");
            string delivery="头车送出"+s.Delivered+"/"+s.Trays+"筐。"+
                (s.RenewalAtNoon && s.WasPaid?(s.RenewalSecured?"店长签了下月续费。":"店长等到店员会独立交单再续费。"):"")+
                (NewTrialStores>0?"采购与陈楠会签，另"+NewTrialStores+"家分店订了三个月的试点，合计"+TrialFeesYuan+"元。":
                 s.TrialStores>0 && s.WasPaid?"采购没能在截单前和陈楠完成验货，分店试点暂缓。":"");
            return new[]{handover,delivery}.Concat(OtherStoreResults()).ToArray();
        }
        public FundAction ProposedAction(){
            if(!Finished || Used==0)return null;
            int payingTeamsTrained=all.Count(s=>s.WasPaid && !s.WasIndependent && s.Ready);
            return new FundAction{id="openingFollowup",release="morning",label="次日交班回访",time=Days,cost=Cost,
                summary=Record(),changes=ReceiptLines(),saleAdjustment=NewTrialStores,holdingAdjustment=payingTeamsTrained+SavedRenewals*2};
        }
    }
}
