using System;
using System.Linq;
using UnityEngine;
using Job=FirstCheque.PlacementRun.Job;
using Bay=FirstCheque.PlacementRun.Bay;

namespace FirstCheque
{
    public partial class FloorGame
    {
        PlacementRun yardRun;
        Transform yardScene, yardGhost;
        int yardCandidate=-1;
        string yardHand="";
        bool yardHandIsBox=>yardHand=="yardBox0" || yardHand=="yardBox1";
        string YardTitle=>yardRun.Person<0?"园区收货口":PlacementRun.Jobs[(int)yardRun.Station];
        void YardChoice(){
            bool filed=WorkRecord("employers")!=null;
            if(filed && Mode=="site")MondayChoice();
            Reply("op-employers",filed?"翻看物流园两份用工回单":D.yardDeparted?"接着走访园区　已留好两天":"去物流园谈试岗　2天",()=>{
                if(filed){OpenReport("employers");return;}
                if(!CanVisitYard(out var why)){Notice(why);return;}
                Goto(D.yardDeparted?"yard":"yardBrief");
            });
        }
        bool YardAllowed(){
            if(!Fund.UsesYard(S,C.id) || D.status!="owned"){Advance();return false;}
            if(WorkRecord("employers")!=null){OpenReport("employers");return false;}
            if(CanVisitYard(out var why))return true;
            Goto("site");Notice(why);return false;
        }
        void YardBrief(){
            if(!YardAllowed())return;
            if(D.yardDeparted){Goto("yard");return;}
            Prepare("class","person","class");
            Say("唐蕙","全年想谈六席，今天两位师傅各开一席。学员要自己答应、自己交单。园区只留三个过台时段。我同行，退单能争取一次重交。我留校，就能请门岗留个测试箱，让一个没上过课的人先练扫码。");
            void Depart(bool tang){
                if(OpenYard(tang)==null){Goto("site");return;}
                Goto("yard");
            }
            Reply("yardTang","一起去，退单时请唐蕙争取重交　2天",()=>Depart(true));
            Reply("yardSolo","请唐蕙留校约门岗，我带队　2天",()=>Depart(false));
            Reply("back","今天先不去",()=>Goto("site"));
        }
        void EnterYard(){
            if(!YardAllowed())return;
            if(!D.yardDeparted){Goto("yardBrief");return;}
            yardRun=OpenYard(false);if(yardRun==null){Goto("site");return;}
            Prepare("yard","yard",null);yardCandidate=-1;yardHand="";
            DrawDock(yardRun.Reply.Length>0?yardRun.Reply:"先问学员愿意接哪个班，再带他去见师傅。两块月台牌背后各有一份工单，可先点开问价。");
        }
        void DrawDock(string message){
            if(yardScene){yardScene.gameObject.SetActive(false);Destroy(yardScene.gameObject);}
            yardScene=CastShape.Anchor(playerObjects,"园区当班",Vector3.zero);
            bool active=yardRun.Person>=0 && !yardRun.Finished;
            DockStaff(active);
            YardSign("yardPark","回学校",new Vector3(1.34f,2.62f,1.72f),.87f,()=>Goto("site"));
            YardSign("yardFinish","交回工单",new Vector3(2.67f,2.62f,1.72f),1.02f,()=>Goto("yardClose"));
            if(active)DockWork();else DockGather();
            Say(YardTitle+"　过台时段 "+yardRun.Left+"/3",message);
        }
        void DockGather(){
            for(int i=0;i<3;i++){
                int p=i;float x=(i-1)*1.55f;bool hired=yardRun.Slips.Any(s=>s.learnerSigned&&s.person==p);
                DockActor(p,PlacementRun.Names[p],new Vector3(x,0,.31f),"yardPerson"+p,()=>{
                    if(yardRun.Finished){Say("试岗收班",yardRun.Slips.FirstOrDefault(s=>s.person==p)?.note??"这趟没有为这位学员落实试岗。");return;}
                    yardRun.Ask(p);SaveYard(yardRun);yardCandidate=p;
                    DrawDock(yardRun.Reply+" "+yardRun.CourseRecord(p));
                },hired?"已签试岗":yardCandidate==p?"一起去见师傅":"问班次");
            }
            for(int i=0;i<2;i++){
                int j=i;Job job=(Job)i;var slip=yardRun.Slips[j];
                string name=(job==Job.Day?"日配库":"退货仓")+(slip.learnerSigned?"　已签":slip.outcome!=PlacementRun.Outcome.Open?"　收摊":"");
                YardSign(job==Job.Day?"yardDay":"yardEvening",name,new Vector3(job==Job.Day?-1.60f:1.60f,.95f,-1.45f),1.87f,()=>{
                    if(slip.outcome!=PlacementRun.Outcome.Open){Say(PlacementRun.Jobs[j],slip.note);return;}
                    if(yardCandidate<0){Say(PlacementRun.Jobs[j],yardRun.Order(job));return;}
                    if(!yardRun.Invite(yardCandidate,job)){SaveYard(yardRun);Say(PlacementRun.Jobs[j],yardRun.Reply);return;}
                    SaveYard(yardRun);yardHand="";DrawDock(yardRun.Reply);
                });
            }
        }
        void DockWork(){
            int p=yardRun.Person;bool day=yardRun.Station==Job.Day;
            string name=PlacementRun.Names[p];
            DockActor(p,name,new Vector3(.37f,0,1.15f),"yardLearner",()=>YardTap("yardLearner"),"本人交单");
            YardSign("yardLeave","离开此工位",new Vector3(.01f,2.62f,1.72f),1.12f,()=>{
                yardRun.LeaveStation();SaveYard(yardRun);yardCandidate=-1;yardHand="";DrawDock(yardRun.Reply);
            });
            WorkSurface(day);
            DockTool("yardGun","扫码枪",new Vector3(-2.49f,1.05f,-1.67f));
            if(!yardRun.Ready(p)){
                DockTool("yardTest",yardRun.GateAvailable?"门岗测试码":"师傅测试码",new Vector3(.13f,1.04f,-.30f));
                return;
            }
            DockBay(Bay.Dispatch,-2.35f);DockBay(Bay.Hold,2.35f);
            for(int i=0;i<2;i++)DockParcel(i);
            if(day){
                for(int i=0;i<2;i++)if(yardRun.Examined(i) && yardRun.Pieces(i)>=6)
                    DockTool("yardBag"+i,i==0?"甲箱取一袋":"乙箱取一袋",new Vector3(i==0?-1.52f:1.52f,1.058f,-.96f));
                if(yardRun.SpareBags>0)DockTool("yardSpare","备料 · 六副",new Vector3(.05f,1.05f,-1.59f));
            }else{
                DockTool("yardOriginal","箱内原联",new Vector3(-.05f,1.05f,-1.59f));
                DockTool("yardTransfer","中转底纸",new Vector3(1.02f,1.05f,-1.59f));
            }
            DockTool("yardSelf","我来代签",new Vector3(2.24f,1.05f,-1.59f));
        }
        GuideStep YardGuide(){
            if(yardRun==null)return new GuideStep("到园区","问学员想上哪个班。");
            if(yardRun.Finished)return new GuideStep("师傅们收班了","点两个月台牌查各自的结果，再交回工单。","yardFinish");
            if(yardRun.Person<0)return new GuideStep(yardCandidate<0?"问问学员想接哪一班":"带"+PlacementRun.Names[yardCandidate]+"去见师傅",
                yardCandidate<0?"点人问时间，或先点月台牌听师傅的条件。":"点日配库或退货仓。");
            if(!yardRun.Ready(yardRun.Person))return new GuideStep(yardRun.GateAvailable?"门岗留了一个练习位　不用考核台":"补做入门扫码　占1个时段","把扫码枪拖到测试码，或先点枪、再点码。");
            if(yardHand=="yardGun")return new GuideStep("谁来交单？　占1个时段","把枪递给学员，或拿到自己的签收本。");
            if(yardHandIsBox)return new GuideStep("把这箱送到哪儿？","拖箱到放行道或扣检位，也可直接点货道。");
            if(yardHand!="")return new GuideStep("把手里的工具用在哪箱？","点目标箱。修正货品或换签都会占1个时段。");
            string pending=string.Join("、",Enumerable.Range(0,2).Where(i=>!yardRun.CheckedByLearner(i)).Select(i=>i==0?"甲箱":"乙箱"));
            return new GuideStep(pending.Length>0?PlacementRun.Names[yardRun.Person]+"还要亲验"+pending:"两箱已由本人核验",
                pending.Length>0?"点箱让这位学员核里面的货；只搬箱不会留下他的验货签名。":"把货分到两道，再递枪交单。调货或交单各占1个时段。");
        }
        void YardClose(){
            if(!YardAllowed())return;
            if(!D.yardDeparted){Goto("yardBrief");return;}
            yardRun=OpenYard(false);if(yardRun==null){Goto("site");return;}
            Prepare("yard","yard",null);
            string open=yardRun.Finished?"两个班的结果都已确定。":"剩下的岗位会退回园区。";
            Say("园区值班员","两位师傅确认了 "+yardRun.Filled+"/2 个带薪岗位。"+open+"出发时已留两天，现在交回这季的工单吗？");
            Reply("yardConfirm","交回两张工单，结束走访",()=>{if(CloseYard(yardRun).Length>0){OpenReport("employers");Chime();}});
            Reply("back","先不交，回月台看看",()=>Goto("yard"));
        }
        void YardReport(FundAction action){
            Say("园区回单",action.summary+" "+PledgeLine+"。");
            MondayChoice();
            for(int i=0;i<action.changes.Length && i<2;i++){
                int j=i;
                Reply("yardSlip"+i,"查看"+(i==0?"日配库":"退货仓")+"的回单",()=>{
                    Prepare(C.id,"meeting",C.id);Say(PlacementRun.Jobs[j],action.changes[j]);
                    Reply("back","合上这张回单",()=>OpenReport("employers"));
                });
            }
            Reply("manage","回见习社安排下一件事",()=>Goto("site"));Reply("next",ReturnLabel,Advance);
        }
    }
}
