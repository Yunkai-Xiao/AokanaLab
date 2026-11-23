using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    [Serializable] public class FloorSave
    {
        public int version=2;
        public FundState fund;
        public string stage="pitch", firm="night", reply="", note="", promise="";
        public float amount=52, share=15;
        public int leaf,recordPage;
        public int seasonSeed;
        public bool comparingReplay,metAtBakery,firstShiftVisit;
        public float priorNav,priorCash;
        public string night, clear, school;
        public OpeningRun.Draft opening;
        public OpeningFollowup.Draft morning;
        public SchoolRoster.Draft schoolSchedule;
        public int lessonDay=1;
        public int capitalLeaf;
        public int supplyDesk,supplyLots=1,supplyUnits;
        public string supplyFirm="";
        public string savedQuoteFirm="",savedQuotePromise="";
        public float savedQuoteAmount,savedQuoteShare;
    }
    public partial class FloorGame : MonoBehaviour
    {
        internal FloorSave book;
        internal string Mode;
        public Camera eye;
        Transform set, playerObjects;
        RoomCast founder;
        BenchPlay bench;
        bool check, muted;
        string personId="", sceneId="", speaker="", speech="", notice="";
        List<Tuple<string,string,Action>> replies=new List<Tuple<string,string,Action>>();
        TouchPoint hovering;
        float noteUntil;
        FundState S=>book.fund;
        Company C=>Fund.Company(book.firm);
        DealState D=>Fund.Deal(S,book.firm);
        Company[] Owned=>Fund.Companies.Where(c=>Fund.Deal(S,c.id).status=="owned").ToArray();
        string saveFile;
        string SavePath=>Path.Combine(Application.persistentDataPath,saveFile);
        internal static string Money(float value)=>value.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture)+"万";
        static readonly Color Cream=new Color(.96f,.87f,.66f), Ink=new Color(.14f,.14f,.10f);
        static readonly Color Moss=new Color(.23f,.36f,.28f), Rust=new Color(.62f,.27f,.16f);
        void Start()
        {
            Application.targetFrameRate=60;
            var flags=Environment.GetCommandLineArgs();
            check=flags.Contains("--studio-check");
            saveFile=!check?"studio-season.json":flags.Contains("--follow-guide")?"studio-guide-check.json":"studio-check.json";
            if(check && flags.Contains("--finance-check"))saveFile=flags.Contains("--reserve")?"studio-finance-reserve.json":"studio-finance-orders.json";
            if(check && flags.Contains("--finance-counter-check"))saveFile="studio-finance-counter.json";
            if(check && flags.Contains("--freight-check"))saveFile=flags.Contains("--sell-lot")?"studio-freight-transfer.json":
                flags.Contains("--miss-dock")?"studio-freight-expired.json":flags.Contains("--mixed-load")?"studio-freight-mixed.json":
                flags.Contains("--decline-load")?"studio-freight-pass.json":"studio-freight-delivery.json";
            if(check && flags.Contains("--legacy-finance-check"))saveFile="studio-legacy-finance-check.json";
            if(check && flags.Contains("--shift-check"))saveFile="studio-shift-check.json";
            if(check && flags.Contains("--filter-shift"))saveFile="studio-filter-check.json";
            if(check && flags.Contains("--school-shift"))saveFile="studio-school-check.json";
            if(check && flags.Contains("--yard-check"))saveFile=flags.Contains("--yard-empty")?"studio-yard-empty.json":flags.Contains("--yard-pair")?"studio-yard-pair.json":"studio-yard-check.json";
            if(check && flags.Contains("--monday-check"))saveFile=flags.Contains("--monday-freight")?"studio-monday-freight.json":"studio-monday-escort.json";
            if(check && flags.Contains("--classroom-check")){
                string route=flags.Contains("--classroom-earlier")?"earlier":flags.Contains("--classroom-later")?"later":
                    flags.Contains("--classroom-override")?"override":flags.Contains("--classroom-keep")?"keep":"rebook";
                saveFile="studio-classroom-"+route+".json";
            }
            if(check && flags.Contains("--lot-normal"))saveFile="studio-lot-normal-check.json";
            if(check && flags.Contains("--lot-recall"))saveFile="studio-lot-recall-check.json";
            if(check && flags.Contains("--verify-rework"))saveFile="studio-lot-repair-check.json";
            if(check && flags.Contains("--night-shop"))saveFile="studio-night-shop-check.json";
            if(check && flags.Contains("--opening-check"))saveFile="studio-stores-check.json";
            if(check && flags.Contains("--morning-check"))saveFile=flags.Contains("--morning-device")?"studio-morning-device-check.json":flags.Contains("--morning-clerk")?"studio-morning-clerk-check.json":flags.Contains("--morning-inspect")?"studio-morning-inspect-check.json":"studio-morning-check.json";
            if(check && flags.Contains("--morning-south"))saveFile="studio-morning-south-check.json";
            if(check && flags.Contains("--night-buyer"))saveFile="studio-night-buyer-check.json";
            if(check && flags.Contains("--change-promise-only"))saveFile="studio-night-promise-check.json";
            if(check && flags.Contains("--night-match"))saveFile=saveFile.Replace("-check","-match-check");
            int slotFlag=Array.IndexOf(flags,"--playtest-slot");
            if(!check && slotFlag>=0){
                string slot=slotFlag+1<flags.Length?flags[slotFlag+1]:"";
                if(slot.Length==0 || slot.Length>40 || slot.Any(c=>!char.IsLetterOrDigit(c)&&c!='-'))slot="guest";
                saveFile="studio-playtest-"+slot+".json";
            }
            if(check && flags.Contains("--bakery-check"))saveFile=flags.Contains("--resume-bakery")?"studio-bakery-check.firstShop.json":"studio-bakery-check.json";
            if(check && flags.Contains("--resume-load"))saveFile=Path.ChangeExtension(saveFile,"liquidityLoad.json");
            if(check && flags.Contains("--resume-draft"))saveFile=Path.ChangeExtension(saveFile,"terms.json");
            if(check && flags.Contains("--resume-opening"))saveFile=Path.ChangeExtension(saveFile,"opening.json");
            if(check && flags.Contains("--resume-morning"))saveFile=Path.ChangeExtension(saveFile,"morning.json");
            if(check && flags.Contains("--resume-classroom"))saveFile=Path.ChangeExtension(saveFile,"schoolDesk.json");
            if(check && flags.Contains("--resume-yard"))saveFile=Path.ChangeExtension(saveFile,"yard.json");
            if(check && flags.Contains("--resume-monday"))saveFile=Path.ChangeExtension(saveFile,"firstMonday.json");
            if(check && flags.Contains("--resume-owner"))saveFile=Path.ChangeExtension(saveFile,"ownerReport.json");
            if(check && flags.Contains("--resume-counter"))saveFile=Path.ChangeExtension(saveFile,"counter.json");
            if(check && flags.Contains("--resume-counteroffer"))saveFile=Path.ChangeExtension(saveFile,"nightCounter.json");
            muted=PlayerPrefs.GetInt("mute",0)!=0;eye=GetComponent<Camera>();
            SetupStage();
            if(!check||flags.Contains("--resume-check")||flags.Contains("--resume-draft")||flags.Contains("--resume-owner")||flags.Contains("--resume-counter")||flags.Contains("--resume-counteroffer")||flags.Contains("--resume-opening")||flags.Contains("--resume-morning")||flags.Contains("--resume-classroom")||flags.Contains("--resume-yard")||flags.Contains("--resume-monday"))Load(SavePath);
            if(check && (flags.Contains("--legacy-finance-check") || flags.Contains("--resume-bakery")))Load(SavePath);
            if(check && flags.Contains("--freight-check") && (flags.Contains("--sell-lot") || flags.Contains("--resume-load")))Load(SavePath);
            OpenTitle();
            if(check)gameObject.AddComponent<StudioCheck>().Begin(this);
        }
        void Load(string path)
        {
            try {if(File.Exists(path)){var s=JsonUtility.FromJson<FloorSave>(File.ReadAllText(path));
                if(s!=null && s.version==2 && Fund.Normalize(s.fund)!=null && Fund.Company(s.firm)!=null) book=s;}}
            catch(Exception e){Debug.LogWarning(e.Message);}
        }
        void Save()
        {
            guideChanged=true;
            if(book==null)return;
            try {Directory.CreateDirectory(Application.persistentDataPath);var temp=SavePath+".tmp";
                File.WriteAllText(temp,JsonUtility.ToJson(book));if(File.Exists(SavePath))File.Replace(temp,SavePath,null);else File.Move(temp,SavePath);}
            catch(Exception e){Notice("保存失败。请检查磁盘空间和文件夹权限。");Debug.LogWarning(e.Message);}
        }
        void OnApplicationQuit(){if(book!=null)Save();}
        void Notice(string msg){notice=msg;noteUntil=Time.unscaledTime+4;}
        void Say(string name,string line){speaker=name;speech=line;}
        void OpenTitle(){
            Mode="title";
            if(FreshShopTitle){FirstShopCounter(false,false);return;}
            Prepare("office","wide",null);
            Item("start","bell",book==null?"敲铃开门":"继续游戏",0,-.32f,StartSeason,1.8f);
            Say("","");
        }
        void StartSeason(){
            Chime();
            if(FreshShopTitle){
                if(book==null){
                    int seed=CheckSeasonSeed();
                    book=new FloorSave{fund=Fund.Create(seed),seasonSeed=seed};
                }
                book.metAtBakery=true;
                animateFirstDrawer=true;
                Goto("firstShop","night");return;
            }
            Goto(book.stage);
        }
        void Goto(string mode,string id=null)
        {
            // The last declined offer has a read-only farewell before the empty portfolio closes.
            if(S.phase=="complete" && mode!="liquidity" && mode!="liquidityLoad" && mode!="finalRecords" && !(mode=="receipt" && !Owned.Any()))mode="final";
            if(S.phase!="complete" && (mode=="final" || mode=="finalRecords" || mode=="liquidity" || mode=="liquidityLoad")){Advance();return;}
            if(mode=="ownerDecision" && Fund.UsesOpeningBoard(S,id??book.firm))mode="opening";
            if(mode=="ownerDecision" && Fund.UsesSchoolRoster(S,id??book.firm))mode="schoolDesk";
            var active=Fund.Current(S);
            if(active!=null && NightNegotiation.Active(S,active.id)){
                int negotiation=Fund.Deal(S,active.id).nightNegotiation;
                if((negotiation==1 || negotiation==2) && (negotiation!=2 || mode!="terms")){
                    mode="nightCounter";id=active.id;
                }
            }
            if(active!=null && Financing.Active(S)){
                int returned=Fund.Deal(S,active.id).financingCounter;
                if(returned==1 || returned==2 && mode!="terms"){mode="financeCounter";id=active.id;}
            }
            if(id!=null)book.firm=id; book.stage=mode;Mode=mode;notice="";Save();
            switch(mode){
                case "firstShop": FirstShopCounter(true,animateFirstDrawer);animateFirstDrawer=false;break;
                case "brief": Brief();break;
                case "pitch": Pitch();break;
                case "talk": Talk();break;
                case "inspect": Inspect();break;
                case "shadow": FieldVisit();break;
                case "nightCounter": CounterTable();break;
                case "financeCounter": ReturnedFinancing();break;
                case "terms": Terms();break;
                case "pass": Pass();break;
                case "receipt": Receipt();break;
                case "partners": Partners();break;
                case "site": Site();break;
                case "fundedOrders": OpenFundedOrders();break;
                case "factoryTest": TestFactorySample();break;
                case "ownerDecision": OwnerDecision();break;
                case "opening": OpenOpeningOrReport();break;
                case "morning": OpenMorningOrReport();break;
                case "schoolDesk": OpenSchoolDesk();break;
                case "schoolLesson": SchoolLesson();break;
                case "yardBrief": YardBrief();break;
                case "yard": EnterYard();break;
                case "firstMonday": OpenMondayDock();break;
                case "yardClose": YardClose();break;
                case "ownerReport": OwnerReport();break;
                case "bench": Work();break;
                case "counter": Work();bench.StartShift(null,true);break;
                case "exit": ExitDesk();break;
                case "offerRecords": OfferRecords();break;
                case "final": Final();break;
                case "liquidity": OpenSupplyDock();break;
                case "liquidityLoad": LiquidityLoad();break;
                case "finalRecords": FinalRecords();break;
                case "close": CloseQuarter();break;
                default: Advance();break;
            }
        }
        void Advance()
        {
            if(S.phase=="deal"){Goto("pitch",Fund.Current(S).id);return;}
            if(S.phase=="operations"){Goto("partners");return;}
            if(S.phase=="exit"){Goto("exit",Owned.First(c=>Fund.Deal(S,c.id).exit==null).id);return;}
            book.leaf=0;Goto("final");
        }
        void Brief()
        {
            Prepare("office","meeting",null);
            Paper("Appointment book", new Vector3(-.55f,1.28f,.05f),1.90f,1.12f,
                "本季来客\n\n沈禾　梁屿　唐蕙");
            Item("first","bell","请第一位来客",1.18f,-.16f,()=>Goto("pitch"),1.8f);
            Say("开张第一天","你手里有160万元，这一季有10个工作日。三位创始人会来谈融资。投谁由你定，投完也能亲自帮忙改产品。季末算总账，看现金和股份加起来值多少。");
        }
        void Pitch()
        {
            Prepare("office","meeting",C.id);
            Say(C.founder,NightMeeting?NightNegotiation.Opening(S):C.pitch);
            CharacterAction("talk","和"+C.founder+"谈谈",()=>Goto("talk"));
            Item("visit","folder","去现场调查",-1.55f,-.28f,()=>Goto("inspect"),1.45f);
            Item("terms","pen","写报价",.13f,-.54f,StartTerms,1.8f);
            Item("pass","envelope","这次不投",1.48f,.28f,()=>Goto("pass"),1.45f);
            if(Owned.Length>0)Item("partners","ledger","看已投的公司",-1.65f,.65f,()=>Goto("partners"),1.15f);
            Paper("ask",new Vector3(.26f,1.265f,.45f),1.16f,.53f,C.name+"融资意向\n"+Money(C.ask.amount)+"元换"+C.ask.equity+"%股份");
        }
        void Talk()
        {
            Prepare("office","person",C.id);
            if(NightMeeting)NightDocument();
            if(D.conversation!=null) {
                Say(FieldNote==null?C.founder:BatchCase?"你的试水记录":"你的跟班记录",FieldNote??D.conversation.response);
                if(BatchCase || !D.evidence.Any(x=>x.id==VisitClue.id))Reply("shadow",VisitOffer,BeginVisit);
                Reply("visit","再查查这家公司的情况。",()=>Goto("inspect"));
                if(NightMeeting && !D.nightAsked)NightQuestion();
                Reply("terms",book.metAtBakery && NightMeeting?"谈谈这笔投资。":"谈谈出资条件吧。",StartTerms);
                Reply("back","我再想想。",()=>Goto("pitch"));return;
            }
            string intro=C.id=="night"?"我叫沈禾。我们帮面包店算明早的补货量。":"";
            string firstQuestion=book.metAtBakery && NightMeeting?
                (NightNegotiation.BuyerWeek(S)?"刚才那样的店，我们在帮三十家。二十四家都归同一家连锁，人家要我们只做他们的生意。另一家连锁买软件的人周三肯见我。要是你投，愿意帮我做点什么？":
                "你刚帮阿莲改了今天的单。昨天那六份已经多送了，店长说不弄清楚就不续费。我也想认识另一家连锁负责买软件的人。要是你投，愿意帮我做点什么？"):
                NightMeeting?NightNegotiation.Opening(S):intro+C.conversation.question;
            Say(C.founder,firstQuestion);
            if(NightMeeting && !D.nightAsked)NightQuestion();
            bool ifInvested=book.metAtBakery && NightMeeting;
            foreach(var opt in C.conversation.options){
                string label=ifInvested?NightNegotiation.InvestmentOffer(S,opt).label:opt.label;
                Reply(opt.id,label,()=>{
                    var result=Fund.Talk(S,opt.id,ifInvested);Save();Goto("talk");founder?.React(result.ok);
                });
            }
            Reply("back","我再看看资料。",()=>Goto("pitch"));
        }
        void Inspect()
        {
            Prepare(C.id,"meeting",C.id);
            Say(C.founder,NightMeeting?NightNegotiation.Voice(S):C.voice);
            int n=0;
            foreach(var ev in C.investigations) {
                var read=D.evidence.Any(x=>x.id==ev.id);
                bool batch=BatchCase && ev.id=="returns";
                string label=(batch?"拆一台退件试水":ev.label)+(read?(batch?"（可复测）":"（已查）"):" · "+ev.cost+"天");
                Item("inspect-"+ev.id,n++==0?"folder":"phone",label,n==1?-1.25f:.32f,-.15f,()=>{
                    if(batch){BeginVisit();return;}
                    if(read){Say("现场笔记",ev.insight=="product"?FieldNote??ev.text:ev.text);return;}
                    if(ev.insight=="product"){BeginVisit();return;}
                    var result=Fund.Investigate(S,ev.id);Save();Goto("inspect");Say(result.ok?"现场笔记":"行程",result.message);
                },1.55f);
            }
            Item("back","bell","回办公室",1.65f,.32f,()=>Goto("pitch"),1.45f);
        }
        Investigation VisitClue=>C.investigations.First(x=>x.insight=="product");
        string FieldNote=>BatchCase && S.batchReading>0?ClearBatch.ChequeNote(S):S.log.LastOrDefault(x=>x.id==C.id && x.type=="fieldVisit")?.text;
        int ShiftLayout(bool beforeSigning)
        {
            if(book.seasonSeed==0){
                book.seasonSeed=UnityEngine.Random.Range(1,int.MaxValue);
                Save();
            }
            int company=Array.IndexOf(Fund.Companies,C);
            return new System.Random(unchecked(book.seasonSeed+company*97+(beforeSigning?11:37))).Next(1,int.MaxValue);
        }
        bool BatchCase=>C.id=="clear" && ClearBatch.Active(S);
        string VisitOffer=>BatchCase?(S.batchReading>0?"再到试水架复测　不另占工作日":"我想拆一台退件，装回去试水　记入尽调占1天"):
            book.metAtBakery && NightMeeting?"签字前，我想先跟一班（记进手记要用两天）。":
            (C.id=="night"?"今晚我跟店员一起盘货":C.id=="clear"?"我想跟师傅去装两台机器":"我去报名处搭把手")+"　记入尽调占"+VisitClue.cost+"天";
        void BeginVisit()
        {
            bool read=D.evidence.Any(x=>x.id==VisitClue.id);
            if(read && !BatchCase){Say("现场笔记",FieldNote??VisitClue.text);return;}
            if(!read && S.time<VisitClue.cost){Notice("本季只剩"+S.time+"天，这趟跟班要"+VisitClue.cost+"天。");return;}
            Goto("shadow");
        }
        void FieldVisit()
        {
            Prepare(C.id,"bench",null);
            void ReturnToMeeting(){
                if(book.firstShiftVisit){book.firstShiftVisit=false;Goto("firstShop");}
                else Goto(D.conversation==null?"inspect":"talk");
            }
            bench=BenchPlay.Open(playerObjects,C.id,null,null,null,ReturnToMeeting,null,ShiftLayout(true));
            if(BatchCase){
                bench.StartLeakTest(ClearBatch.TakeKit(S),sample=>{
                    var result=ClearBatch.Record(S,sample);
                    if(!result.ok){Notice(result.message);return;}
                    ReturnToMeeting();Say("你的试水记录",result.message);
                });
                Say("澄芯 · 退件试水架","");return;
            }
            bench.StartShift(summary=>{
                var result=Fund.Investigate(S,VisitClue.id,summary);
                ReturnToMeeting();
                if(!result.ok)Notice(result.message);
                else if(Mode=="inspect")Say("你的跟班记录",summary);
            });
            Say("跟班尽调","");
        }
        void StartTerms()
        {
            if(book.reply!=C.id){
                book.reply=C.id;book.amount=C.ask.amount;book.share=C.ask.equity;book.promise="";book.capitalLeaf=C.id=="night" && Financing.Active(S)?1:0;
            }
            Goto("terms");
        }

        void Terms()
        {
            Prepare("office","cheque",C.id);
            var sheet = new GameObject("摊开的投资手册").AddComponent<ChequeSheet>();
            sheet.transform.SetParent(playerObjects,false);
            void Turn(bool money, int step)
            {
                if(money) book.amount=Mathf.Clamp(book.amount+step,1,200);
                else book.share=Mathf.Clamp(book.share+step,1,49);
                notice=""; Save();
            }
            void Select(Commitment promise){book.promise=promise.id;notice="";Save();}
            void Sign()
            {
                if(sealing)return;
                if(string.IsNullOrEmpty(book.promise)){Notice("先在右页勾选一项承诺，再递交报价。");return;}
                string id=C.id;
                var result=Fund.Offer(S,book.amount,book.share,book.promise);
                if(!result.ok){Notice(result.message);return;}
                if(result.counter){Goto(D.financingCounter==1?"financeCounter":"nightCounter",id);return;}
                sealing=true;
                book.note=result.message;book.reply="";book.stage="receipt";Save();
                StartCoroutine(PressSeal(sheet,id,result.accepted));
            }
            sheet.Open(eye,C,D,book,S.cash,Turn,Select,Sign,()=>Goto(D.financingCounter==2?"financeCounter":NightMeeting && D.nightNegotiation==2?"nightCounter":"pitch"),
                ()=>keyboardTarget ? keyboardTarget.key : hovering ? hovering.key : null,
                ()=>Time.unscaledTime<noteUntil ? notice : "",Save,Notice);
        }

        System.Collections.IEnumerator PressSeal(ChequeSheet sheet,string id,bool accepted)
        {
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.34f){sheet.Stamp(t,false);yield return null;}
            sheet.Stamp(1,true);Tick();founder?.React(accepted);Chime();
            yield return new WaitForSecondsRealtime(.29f);
            sealing=false;Goto("receipt",id);
        }
        void Pass()
        {
            Prepare("office","person",C.id);Say(C.founder,"我们今天就得给另一家答复。你决定了吗？");
            Reply("confirm","这次不投。祝你们顺利。",()=>{var id=C.id;var r=Fund.Pass(S);book.note=r.message;book.reply="";Goto("receipt",id);});
            Reply("back","我想再考虑一下。",()=>Goto("pitch"));
        }
        void Receipt()
        {
            bool won=D.status=="owned";
            Prepare("office","meeting",C.id);
            bool funded=won && Financing.Active(S);
            string signed=won?Money(D.invested)+"元换"+D.stake+"%股份":"本次没有投资";
            if(funded)signed=Financing.Terms(C.id).core+"万元认股，持有"+D.stake+"%";
            Paper("Signed copy",new Vector3(0,1.28f,-.06f),2.1f,1.05f,C.name+"\n"+signed);
            if(!won){
                Say("会面结束",D.reason);
                Reply("next",S.phase=="deal"?"请下一位创始人进来":"结束本季会面",Advance);
                return;
            }
            string uses=funded && D.financingLots>0?"其中"+(D.financingLots*Financing.Terms(C.id).lotCost)+"万元垫给"+D.financingLots+(C.id=="clear"?"批排产":"组追加业务")+"。":"";
            string terms=funded?"本次付款"+Money(D.invested)+"元。"+uses+"基金还剩"+Money(S.cash)+"元。":
                "已出资"+Money(D.invested)+"元，持股"+D.stake+"%。";
            Say("你成了"+C.name+"的股东",terms+PledgeLine+"。\n"+D.reason);
            ShiftChoice();
            ProductChoice();
            FieldChoice();
            var promisedJob=C.growth.FirstOrDefault(a=>a.promise==D.commitment);
            if(promisedJob!=null) GrowthChoice(promisedJob);
            Reply("manage","到"+C.name+"现场，看全部经营安排",()=>Goto("site"));
            Reply("next",ReturnLabel,Advance);
        }
        void Partners()
        {
            Prepare("office","meeting",null);
            Say("投后走访","选一家已投的公司看看。去现场不花工作日，采用产品改动和安排经营事项才计入日程。");
            foreach(var company in Owned){
                var c=company;
                var deal=Fund.Deal(S,c.id);
                Reply("firm-"+c.id,c.name+"　持股"+deal.stake+"%　"+SignedPledge(c,deal)+"（"+PledgeStatus(deal)+"）",()=>Goto("site",c.id));
            }
            if(S.phase=="deal")Reply("next","继续会见创始人",Advance);
            else Reply("close","结束经营，查看本季收购报价",()=>Goto("close"));
        }
        void Site()
        {
            Prepare(C.id,"meeting",C.id);
            Say(C.founder,"你持有"+C.name+D.stake+"%的股份。"+PledgeLine+"。\n"+
                (C.id=="night"?"想改盘点单，门店那边有晚班可以跟。新店怎么开，我也想听听你的意见。":
                 C.id=="clear"?"售后刚送来一台漏水的样机。经销商的交货单也等着填，你想先看哪件？":
                 "报名时总有人选错班，仓库又来问能不能包班。今天我们先办哪件？"));
            ShiftChoice();
            ProductChoice();
            FieldChoice();
            PlaceFundedOrders();
            if(BatchCase)ReworkChoice();
            foreach(var job in C.growth) GrowthChoice(job);
            Reply("next",ReturnLabel,Advance);
        }
        void Work()
        {
            Prepare(C.id,"bench",null);var id=C.id;
            string draft=id=="night"?book.night:id=="clear"?book.clear:book.school;
            bench=BenchPlay.Open(playerObjects,id,draft,j=>{
                if(id=="night")book.night=j;else if(id=="clear")book.clear=j;else book.school=j;Save();
            },(score,summary,wide)=>{
                var result=Fund.Workshop(S,id,score,summary,wide?"rollout":"pilot");
                if(!result.ok){
                    Goto("bench",id);Notice(result.message+" 草稿已保存。");return;
                }
                if(Fund.UsesSchoolRoster(S,id))Fund.Deal(S,id).actions.Last().schoolForm=bench.SignedSchoolForm;
                OpenReport("workshop");Chime();
            },()=>Goto("site",id),WorkRecord("shift")==null ? (Action<int,string>)((score,summary)=>{
                var result=Fund.FieldShift(S,id,score,summary);
                if(!result.ok){Notice(result.message);return;}
                OpenReport("shift");Chime();
            }) : null,ShiftLayout(false));Say("工作台","");
        }
        void CloseQuarter(){
            Prepare("office","cheque",null);
            var outstanding = Owned.Select(c => {
                var d = Fund.Deal(S,c.id);
                var promise = c.commitments.FirstOrDefault(p => p.id == d.commitment);
                return d.fulfilled || d.commitment == "autonomy" || promise == null ? null : c.name+"的“"+promise.label+"”";
            }).Where(line => line != null).ToArray();
            var overridden=Owned.Where(c=>{
                var d=Fund.Deal(S,c.id);
                return d.commitment=="autonomy" && Fund.OverruledTeam(d);
            }).Select(c=>c.name).ToArray();
            string reminder=outstanding.Length>0
                ? "还有约定没办完："+string.Join("、",outstanding)+"。想再跑一趟就翻开工作本；现在结账，这些约定就来不及兑现了。"
                : "现在结账，就要逐家决定手里的股份是卖还是留。";
            if(overridden.Length>0)reminder="你替"+string.Join("、",overridden)+"定了扩张计划，原先让团队做主的约定没能兑现。"+reminder;
            if(Fund.UsesYard(S,"class") && Fund.Deal(S,"class").yardDeparted)
                reminder="园区工位还留着。现在结账，已签的试岗生效，其余名额还给园区。"+reminder;
            if(Fund.UsesYard(S,"class") && Fund.Deal(S,"class").mondayStarted)
                reminder="周一的跟岗单还摊着。现在结账，已见到的人和已发的货照记，没跟的班留空。"+reminder;
            Say("季末结账",reminder);
            Item("confirm","stamp","确认结账",.7f,-.15f,()=>{
                var result=Fund.CloseOperations(S);
                if(result.ok)Advance();else Notice(result.message);
            },1.8f);
            Item("back","ledger","继续经营",-1f,.12f,()=>Goto("partners"),1.5f);
        }
        void ExitDesk(){
            Prepare("office","meeting",C.id);
            var offers=Fund.ExitOptions(S,C.id);
            float price=offers.First(o=>o.id=="sell").value;
            float difference=price-Fund.UnmanagedSaleValue(S,C,D);
            string change=Mathf.Abs(difference)<.05f?"和未干预时的参考价持平。":
                "比未干预时的参考价"+(difference>0?"高":"低")+Money(Mathf.Abs(difference))+"元。";
            var recent=D.actions.LastOrDefault();
            string evidence=recent==null?C.market.risk:recent.summary;
            string quote="买方出"+Money(price)+"元收你手里的股份，"+change;
            if(Financing.Active(S)){
                var nextBid=Liquidity.BuyerTerms(S,C.id);
                quote="今天整笔卖出，到账"+Money(price)+"元。留下股份，下季"+nextBid.buyer+"最多接"+
                    Liquidity.Share(nextBid.maxUnits)+"，每0.1个百分点出"+nextBid.unitYuan+"元。";
            }
            Say(C.name+"的收购报价",quote+"\n"+evidence);
            foreach(var x in offers) {
                bool sell=x.id=="sell";
                Item("exit-"+x.id,sell?"stamp":"ledger",sell?"卖出 · "+Money(x.value)+"元":"继续持有",sell?1.3f:-1.3f,-.25f,()=>{
                    var r=Fund.Exit(S,C.id,x.id);Advance();Notice(r.message);
                },1.65f);
            }
            var folder=Paper("报价附件",new Vector3(0,1.29f,.2f),1.6f,.84f,C.name+" · 经营回执\n"+D.stake+"%   /   出资 "+Money(D.invested)+"元");
            Physical.Hit(folder.gameObject,"offerRecords","翻回执，再决定股份去留",()=>{book.recordPage=0;Goto("offerRecords");});
            if(Financing.Active(S)){
                Item("nextBuyer","phone","问下季接手人",1.89f,.80f,()=>{
                    var b=Liquidity.BuyerTerms(S,C.id);
                    notice="";noteUntil=0;
                    Say(b.buyer,b.summary+" 今天的整单报价到结账为止。东岭下季想补货，每批得备"+Liquidity.Money(Liquidity.Deposit)+"元现款。");
                },1.4f);
            }
        }
        void OfferRecords(){
            if(S.phase!="exit" || D.status!="owned" || D.exit!=null){Advance();return;}
            Prepare("office","cheque",null);
            var folder=new GameObject("收购报价附件").transform;folder.SetParent(playerObjects,false);
            var row=Fund.Report(S).companies.Single(x=>x.id==C.id);
            folder.gameObject.AddComponent<FinalRecordSheet>().Open(eye,row,book.recordPage,page=>{book.recordPage=page;Save();},
                ()=>Goto("exit"),()=>keyboardTarget?keyboardTarget.key:null,true,OrderReceiptText(C.id));
        }
        void Final(){
            Prepare("office","cheque",null);var report=Fund.Report(S);
            book.leaf=Mathf.Clamp(book.leaf,0,report.companies.Length);
            string line;string print;
            if(book.leaf==0){
                line=report.summary;
                if(book.comparingReplay)line+=" 上一次同样行情，你留下现金"+Money(book.priorCash)+"元，季末净值"+Money(book.priorNav)+"元。";
                print=(Liquidity.HasOpened(S)?"第一季归档":"本季结算")+"\n\n现金    "+Money(report.cash)+"\n持股估值    "+Money(report.holdings)+"\n净值    "+Money(report.nav)+"\n收益率    "+report.rate+"%";
                if(Liquidity.HasOpened(S)){
                    line="第一季结账时，现金"+Money(report.cash)+"元，净值"+Money(report.nav)+"元。";
                    if(S.liquidity.stage==2)line+=" 次季回单已经归档，眼下可用"+Liquidity.Money(S.liquidity.cashYuan)+"元。";
                    if(book.comparingReplay)line+=" 上一次同样行情的季末净值为"+Money(book.priorNav)+"元。";
                }
            }
            else{var row=report.companies[book.leaf-1];line=row.status=="owned"?row.exit?.reason:row.news;
              print=row.name+"\n\n"+(row.status=="owned"?"出资    "+Money(row.invested)+"\n现值    "+Money(row.value)+"\n盈亏    "+Money(row.profit):row.status=="passed"?"当时婉拒了这笔交易":"创始人选择了别家");}
            var binding=Physical.Shape(playerObjects,"Cloth binding",PrimitiveType.Cube,new Vector3(0,1.282f,.06f),new Vector3(3.48f,.065f,1.58f),Moss);
            Physical.Shape(playerObjects,"Cut page edges",PrimitiveType.Cube,new Vector3(0,1.324f,.06f),new Vector3(3.34f,.055f,1.48f),new Color(.69f,.61f,.46f));
            var leftPage=Paper("Accounts",new Vector3(-.83f,1.36f,.06f),1.60f,1.47f,"");
            Print(leftPage,print,0,0,.137f);
            var rightPage=Paper("Season register",new Vector3(.83f,1.36f,.06f),1.60f,1.47f,"");
            Print(rightPage,book.leaf==0?"本季会面":"签约时的约定",0,.44f,.17f);
            string entry;
            if(book.leaf==0)entry=string.Join("\n",report.companies.Select(row=>row.name+"   "+(row.status=="owned"?"已签":"未投")));
            else{
                var row=report.companies[book.leaf-1];
                var agreed=Fund.Company(row.id).commitments.FirstOrDefault(p=>p.id==Fund.Deal(S,row.id).commitment);
                entry=agreed!=null?agreed.label+"\n"+(row.fulfilled?"已经兑现":"本季未兑现"):"本季未投资";
                if(agreed!=null)line="你答应“"+agreed.label+"”，"+(row.fulfilled?"这季办到了。":"这季没办成。")+line;
                if(row.status=="owned"){
                    var archive=Paper("经营回执索引",new Vector3(-.83f,1.384f,-.49f),1.16f,.26f,"翻阅经营回执");
                    Physical.Hit(archive.gameObject,"finalRecords","翻阅经营回执",()=>{book.recordPage=0;Goto("finalRecords");});
                }
            }
            Print(rightPage,entry,0,-.04f,.138f);
            var next=Paper("账本页签",new Vector3(1.13f,1.384f,-.49f),.79f,.26f,"翻页  →");
            Physical.Hit(next.gameObject,"page","翻到下一页",()=>{book.leaf=(book.leaf+1)%(report.companies.Length+1);Goto("final");});
            if(Liquidity.CanOpen(S)){
                var nextOrder=Item("liquidity","folder",S.liquidity?.stage==2?"查看次季交割回单":S.liquidity?.stage==1?"回去装上已订的货":"去东岭看新季补货单",2.22f,.06f,()=>Goto("liquidity"),1.45f);
                nextOrder.transform.localRotation=Quaternion.Euler(0,-18,0);
            }
            Say((Liquidity.HasOpened(S)?"第一季归档":"季末账本")+"　第"+(book.leaf+1)+"页",line);
            Item("again","bell","重新开始",-2.02f,-.22f,()=>{paused=true;restartAsk=true;},1.4f);
        }
        void FinalRecords(){
            var rows=Fund.Report(S).companies;
            if(book.leaf<1 || book.leaf>rows.Length || rows[book.leaf-1].status!="owned"){Goto("final");return;}
            Prepare("office","cheque",null);
            var holder=new GameObject("本季已归档回执").transform;holder.SetParent(playerObjects,false);
            var archive=holder.gameObject.AddComponent<FinalRecordSheet>();
            archive.Open(eye,rows[book.leaf-1],book.recordPage,i=>{book.recordPage=i;Save();},
                ()=>Goto("final"),()=>keyboardTarget?keyboardTarget.key:null,false,OrderReceiptText(rows[book.leaf-1].id));
        }
        void Reply(string id,string line,Action doIt){replies.Add(Tuple.Create(id,line,doIt));}
    }
}
