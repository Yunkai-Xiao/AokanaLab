using System;
using System.Linq;
using UnityEngine;
using Job=FirstCheque.PlacementRun.Job;
using Presence=FirstCheque.FirstMonday.Presence;

namespace FirstCheque
{
    public partial class FloorGame
    {
        FirstMonday monday;
        Transform mondayVehicle;
        FirstMonday.Shift MondayShift=>monday?.Current;
        string mondayHand="";
        string MondaySite=>MondayShift?.Job==Job.Evening?"退货仓 · 晚班":"日配库 · 早班";
        static string CargoName(FirstMonday.Shift s)=>s.OldBox<0?"今日新箱":s.OldBox==0?"上周甲箱":"上周乙箱";
        void MondayChoice(){
            var done=WorkRecord("firstMonday");
            string name=done!=null?"查看周一的出勤和交货回单":D.mondayStarted?"回周一月台，接着跟岗":"跟学员过周一首班　出发占1天";
            if(done==null && FirstMonday.FromReceipt(S)==null)name="查周一的约岗情况";
            Reply("firstMonday",name,()=>{if(done!=null)OpenReport(done.id);else Goto("firstMonday");});
        }
        void OpenMondayDock(){
            if(!Fund.UsesYard(S,C.id) || D.status!="owned"){Advance();return;}
            if(WorkRecord("firstMonday")!=null){OpenReport("firstMonday");return;}
            monday=null;mondayHand="";
            if(!Fund.CanVisitMonday(S,out string why)){
                Prepare("class","person","class");Say("唐蕙",why);
                if(WorkRecord("employers")!=null)Reply("previous","翻上周的试岗回单",()=>OpenReport("employers"));
                Reply("back","回学校安排其他事",()=>Goto("site"));return;
            }
            if(!D.mondayStarted){
                var coming=FirstMonday.FromReceipt(S);
                Prepare("class","person","class");
                string names=string.Join("，",coming.Shifts.Where(s=>s.Booked).Select(s=>s.Student+"约了"+(s.Job==Job.Day?"日配库早班":"退货仓晚班")));
                Say("唐蕙",names+"。两班合占一个工作日。去看看谁到了、上周扣的货怎样交吧。");
                Reply("monDepart","去园区接班　1天，免差旅费",()=>{
                    monday=Fund.OpenMonday(S);if(monday==null){OpenMondayDock();return;}
                    monday.EnterShift();SaveMondayDock();StartMondayScene();
                });
                Reply("back","今天先留在学校",()=>Goto("site"));return;
            }
            monday=Fund.OpenMonday(S);
            if(monday==null){Goto("site");Notice("周一的草稿和试岗底单对不上。");return;}
            StartMondayScene();
        }
        void StartMondayScene(){
            Prepare("yard","yard",null);mondayHand="";DrawMonday(MondayShift?.Started==true?MondayShift.Notice:"");
        }
        bool SaveMondayDock(){
            if(!Fund.SaveMonday(S,monday)){Notice("这份周一工单和已存进度对不上，请回学校重开。");return false;}
            Save();return true;
        }
        void DrawMonday(string note){
            if(yardScene){yardScene.gameObject.SetActive(false);Destroy(yardScene.gameObject);}
            yardScene=CastShape.Anchor(playerObjects,"周一卸货口",Vector3.zero);
            YardSign("monPark","回学校",new Vector3(1.37f,2.62f,1.72f),.87f,()=>Goto("site"));
            if(monday.Finished){
                YardSign("monFile","签收归档",new Vector3(2.65f,2.62f,1.72f),1.02f,()=>FileMonday());
                DrawMondayReceipts();Say("周一交班",note.Length>0?note+"　点签收归档收好周一回单。":"两班都收工了。点月台回单看出勤和发货，再签收归档。");return;
            }
            var s=MondayShift;
            YardSign("monFinish","收全天工单",new Vector3(2.65f,2.62f,1.72f),1.06f,()=>MondayEndQuestion(true));
            if(!s.Started){
                MondayBayName(s);MondayTruck(s);
                YardSign("monEnter","去"+(s.Job==Job.Day?"早":"晚")+"班点名",new Vector3(.12f,1.16f,-.44f),1.60f,()=>{
                    monday.EnterShift();SaveMondayDock();DrawMonday(MondayShift.Notice);
                });
                Say(MondaySite,note.Length>0?note+"　"+s.Student+"约了这一班，进月台才知道人到了没有。":s.Student+"约了这一班，进月台才知道人到了没有。");return;
            }
            YardSign("monNext","收本班工单",new Vector3(.06f,2.62f,1.72f),1.13f,()=>MondayEndQuestion(false));
            BuildMondayShift(s);
            Say(MondaySite+"　"+(s.Time==0?"第一遍铃前":s.Time==1?"首车最后一格":"首车已走"),note.Length>0?note:s.Manifest);
        }
        void MondayEndQuestion(bool whole){
            Prepare("yard","yard",null);
            var s=MondayShift;
            string state=s.Loaded?"这箱已交接。":"这箱还在月台，收本班工单就会留库。";
            if(whole && !s.Started)state="这班还没点名。";
            Say("园区值班员",state+(whole?" 现在结束今天的走访？":" 现在结束"+(s.Job==Job.Day?"早班":"晚班")+"？"));
            Reply("monEnd",whole?"结束今天，收回工单":"收本班工单",()=>{
                if(whole)monday.FinishDay();else monday.CloseShift();
                SaveMondayDock();StartMondayScene();
            });
            Reply("back","先留在月台",StartMondayScene);
        }
        void FileMonday(){
            var r=Fund.CloseMonday(S,monday);
            if(!r.ok){Notice(r.message);return;}
            Save();OpenReport("firstMonday");Chime();
        }
        void DrawMondayReceipts(){
            var act=monday.Result();
            for(int i=0;i<2;i++){
                int j=i;YardSign("monSlip"+i,i==0?"日配回单":"退货回单",new Vector3(i==0?-.97f:1.0f,1.19f,-.53f),1.62f,()=>Say(j==0?"日配库回单":"退货仓回单",act.changes[j]));
            }
        }
        void MondayReport(FundAction act){
            Say("周一交班回单",act.summary);
            for(int i=0;i<2;i++){
                int j=i;Reply("monSlip"+i,i==0?"翻日配库的出勤和货单":"翻退货仓的出勤和货单",()=>{
                    Prepare("class","meeting","class");Say(j==0?"周一 · 日配库":"周一 · 退货仓",act.changes[j]);
                    Reply("back","合上这张回单",()=>OpenReport("firstMonday"));
                });
            }
            Reply("manage","回学校",()=>Goto("site"));Reply("next",ReturnLabel,Advance);
        }
        GuideStep MondayGuide(){
            if(replies.Count>0 && monday!=null)return new GuideStep("核对收班安排","收单后这个班次就结束了。也可以回月台继续。");
            if(monday==null)return new GuideStep("周一的约岗单","核对上周签名，决定是否去园区。");
            if(monday.Finished)return new GuideStep("周一可以结单了","点两张回单看结果，再签收归档。","monFile");
            var s=MondayShift;
            if(!s.Started)return new GuideStep("下一班还没点名","点月台入口报到，或收全天工单。");
            if(s.Loaded)return new GuideStep("货已交走","可以听师傅点数、处理改约，或收本班工单。");
            if(mondayHand=="monStudent" && s.Status==Presence.Expected)return new GuideStep("带人进门","点门岗刷证，让本人赶上点名。");
            if(mondayHand=="monStudent")return new GuideStep("让学员亲手验货","点箱盖，和"+s.Student+"一起验货。");
            if(mondayHand=="monGun")return new GuideStep("递扫码枪","点学员交货，需要本人到场并验过这箱。");
            if(mondayHand=="monBox")return new GuideStep("你在拿这箱货","点车厢亲自交货，或取工具改货。");
            if(mondayHand=="monBag")return new GuideStep("多装的手套放哪儿？","把这袋放回备料架，时钟走一格。");
            if(mondayHand=="monPhone")return new GuideStep("跟师傅改期","确实请假或误了点名，可点下周约单改期。");
            if(mondayHand!="")return new GuideStep("用手里的工具核货","点目标箱，处理货品占一格。");
            if(s.Status==Presence.Expected)return new GuideStep("定位发到旧门了","点或拖学员去门岗。点名一过，门岗停止放人。");
            return new GuideStep(CargoName(s)+"要赶哪趟车？","点箱自查，或先点学员一起验。第二格结束时首车开走。");
        }
    }
}
