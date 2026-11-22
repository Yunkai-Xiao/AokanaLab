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
        public int leaf;
        public string night, clear, school;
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
            if(check && flags.Contains("--resume-draft"))saveFile=Path.ChangeExtension(saveFile,"terms.json");
            if(check && flags.Contains("--resume-owner"))saveFile=Path.ChangeExtension(saveFile,"ownerReport.json");
            muted=PlayerPrefs.GetInt("mute",0)!=0;eye=GetComponent<Camera>();
            SetupStage();
            if(!check||flags.Contains("--resume-check")||flags.Contains("--resume-draft")||flags.Contains("--resume-owner"))Load(SavePath);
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
            Mode="title";Prepare("office","wide",null);
            Item("start","bell",book==null?"敲铃开门":"继续游戏",0,-.32f,StartSeason,1.8f);
            Say("","");
        }
        void StartSeason(){
            Chime();
            if(book==null)book=new FloorSave{fund=Fund.Create(),stage="brief"};
            Goto(book.stage);
        }
        void Goto(string mode,string id=null)
        {
            if(id!=null)book.firm=id; book.stage=mode;Mode=mode;notice="";Save();
            switch(mode){
                case "brief": Brief();break;
                case "pitch": Pitch();break;
                case "talk": Talk();break;
                case "inspect": Inspect();break;
                case "terms": Terms();break;
                case "pass": Pass();break;
                case "receipt": Receipt();break;
                case "partners": Partners();break;
                case "site": Site();break;
                case "ownerDecision": OwnerDecision();break;
                case "ownerReport": OwnerReport();break;
                case "bench": Work();break;
                case "exit": ExitDesk();break;
                case "final": Final();break;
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
            Say(C.founder,C.pitch);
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
            if(D.conversation!=null) {
                Say(C.founder,D.conversation.response);
                Reply("back","我记下了。",()=>Goto("pitch"));return;
            }
            Say(C.founder,C.conversation.question);
            foreach(var opt in C.conversation.options) Reply(opt.id,opt.label,()=>{
                var result=Fund.Talk(S,opt.id);Save();Goto("talk");founder?.React(result.ok);
            });
            Reply("back","我再看看资料。",()=>Goto("pitch"));
        }
        void Inspect()
        {
            Prepare(C.id,"meeting",C.id);
            Say(C.founder,C.voice);
            int n=0;
            foreach(var ev in C.investigations) {
                var read=D.evidence.Any(x=>x.id==ev.id);
                string label=ev.label+(read?"（已查）":" · "+ev.cost+"天");
                Item("inspect-"+ev.id,n++==0?"folder":"phone",label,n==1?-1.25f:.32f,-.15f,()=>{
                    if(read){Say("现场笔记",ev.text);return;}
                    var result=Fund.Investigate(S,ev.id);Save();Goto("inspect");Say(result.ok?"现场笔记":"行程",result.message);
                },1.55f);
            }
            Item("back","bell","回办公室",1.65f,.32f,()=>Goto("pitch"),1.45f);
        }
        void StartTerms()
        {
            if(book.reply!=C.id){
                book.reply=C.id;book.amount=C.ask.amount;book.share=C.ask.equity;book.promise="";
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
                sealing=true;
                book.note=result.message;book.reply="";book.stage="receipt";Save();
                StartCoroutine(PressSeal(sheet,id,result.accepted));
            }
            sheet.Open(eye,C,D,book,S.cash,Turn,Select,Sign,()=>Goto("pitch"),
                ()=>keyboardTarget ? keyboardTarget.key : hovering ? hovering.key : null,
                ()=>Time.unscaledTime<noteUntil ? notice : "");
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
            Paper("Signed copy",new Vector3(0,1.28f,-.06f),2.1f,1.05f,
                C.name+"\n"+(won?Money(D.invested)+"元换"+D.stake+"%股份":"本次没有投资"));
            if(!won){
                Say("会面结束",D.reason);
                Reply("next",S.phase=="deal"?"请下一位创始人进来":"结束本季会面",Advance);
                return;
            }
            Say("你成了"+C.name+"的股东","已出资"+Money(D.invested)+"元，持股"+D.stake+"%。"+PledgeLine+"。\n"+D.reason);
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
            ProductChoice();
            FieldChoice();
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
                OpenReport("workshop");Chime();
            },()=>Goto("site",id));Say("工作台","");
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
                return d.commitment=="autonomy" && d.actions.Any(a=>a.id=="decision" && a.release=="expand");
            }).Select(c=>c.name).ToArray();
            string reminder=outstanding.Length>0
                ? "还有约定没办完："+string.Join("、",outstanding)+"。想再跑一趟就翻开工作本；现在结账，这些约定就来不及兑现了。"
                : "现在结账，就要逐家决定手里的股份是卖还是留。";
            if(overridden.Length>0)reminder="你替"+string.Join("、",overridden)+"定了扩张计划，原先让团队做主的约定没能兑现。"+reminder;
            Say("季末结账",reminder);
            Item("confirm","stamp","确认结账",.7f,-.15f,()=>{Fund.CloseOperations(S);Advance();},1.8f);
            Item("back","ledger","继续经营",-1f,.12f,()=>Goto("partners"),1.5f);
        }
        void ExitDesk(){
            Prepare("office","meeting",C.id);
            var offers=Fund.ExitOptions(S,C.id);
            float price=offers.First(o=>o.id=="sell").value;
            float difference=price-Fund.UnmanagedSaleValue(C,D);
            string change=Mathf.Abs(difference)<.05f?"和未干预时的参考价持平。":
                "比未干预时的参考价"+(difference>0?"高":"低")+Money(Mathf.Abs(difference))+"元。";
            Say(C.name+"的收购报价","有人愿意出"+Money(price)+"元买下你手里的股份，"+change+"\n"+D.news);
            foreach(var x in offers) {
                bool sell=x.id=="sell";
                Item("exit-"+x.id,sell?"stamp":"ledger",sell?"卖出 · "+Money(x.value)+"元":"继续持有",sell?1.3f:-1.3f,-.25f,()=>{
                    var r=Fund.Exit(S,C.id,x.id);Advance();Notice(r.message);
                },1.65f);
            }
            Paper("opening",new Vector3(0,1.27f,.2f),1.6f,.8f,C.name+"\n"+D.stake+"%   /   出资 "+Money(D.invested)+"元");
        }
        void Final(){
            Prepare("office","cheque",null);var report=Fund.Report(S);
            string line;string print;
            if(book.leaf==0){line=report.summary;print="第一季结算\n\n现金    "+Money(report.cash)+"\n持股估值    "+Money(report.holdings)+"\n净值    "+Money(report.nav)+"\n收益率    "+report.rate+"%";}
            else{var row=report.companies[book.leaf-1];line=row.news+" "+row.exit?.reason;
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
            }
            Print(rightPage,entry,0,-.04f,.138f);
            Print(rightPage,"翻页  →",.34f,-.55f,.12f);
            Physical.Hit(rightPage.gameObject,"page","翻到下一页",()=>{book.leaf=(book.leaf+1)%4;Goto("final");});
            Say("季末账本　第"+(book.leaf+1)+"页",line);
            Item("again","bell","重新开始",-2.02f,-.22f,()=>{paused=true;restartAsk=true;},1.4f);
        }
        void Reply(string id,string line,Action doIt){replies.Add(Tuple.Create(id,line,doIt));}
    }
}
