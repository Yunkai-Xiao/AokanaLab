using UnityEngine;
using Job=FirstCheque.PlacementRun.Job;
using Presence=FirstCheque.FirstMonday.Presence;

namespace FirstCheque
{
    public partial class FloorGame
    {
        static bool LiftMonday(string key)=>key=="monStudent" || key=="monBox" || key=="monShelf" || key=="monGun" ||
            key=="monOriginal" || key=="monTransfer" || key=="monBag" || key=="monPhone";

        void MondayTap(string key){
            var s=MondayShift;if(s==null || !s.Started)return;
            if(mondayHand!="" && MondayDrop(mondayHand,key))return;
            if(key=="monBox" && !s.Loaded){
                mondayHand="monBox";monday.Open(false);SaveMondayDock();
                DrawMonday("你掀开"+CargoName(s)+"。"+monday.Reply);return;
            }
            if(key=="monStudent"){
                mondayHand=key;
                DrawMonday(s.Status==Presence.Expected?s.Student+"发来定位：“我在旧门这边。能带我去点名吗？”":
                    s.Student+"：“我来验吧。请把要查的箱子指给我。”");return;
            }
            if(key=="monPhone"){mondayHand=key;DrawMonday(s.Status==Presence.Rebooked?"门岗复核过：今天记缺席，下周的试岗已重新约好。":s.Notice);return;}
            if(key=="monManifest"){mondayHand="";DrawMonday(s.Manifest);return;}
            if(key=="monNextTruck"){mondayHand="";DrawMonday("头车收货到第二格。错过以后，司机还会回来接第二趟。本人交清，两趟都认独立交班。");return;}
            if(key=="monGate"){mondayHand="";DrawMonday(s.Status==Presence.Expected?"证件要和本人对上。先点旧门那边的学员，再点这里。":s.Notice);return;}
            if(key=="monRebook" && (s.Status==Presence.Absent || s.Status==Presence.MissedBriefing)){
                MondayDrop("monPhone",key);return;
            }
            if(LiftMonday(key)){
                mondayHand=key;
                string line=key=="monGun"?"把枪交给在场的学员，他要用本人核过的工单装车。":
                    key=="monShelf"?"备料架上还剩"+s.ShelfBags+"袋，每袋六副。点箱补一袋。":key=="monBag"?"箱中取出一袋，点备料架放回。":
                    key=="monOriginal"?"拿好箱内原联，点要重贴的箱子。":"中转底纸的号码是 A71。点箱可照底纸重印。";
                DrawMonday(line);return;
            }
            if(key=="monTruck")DrawMonday(s.Loaded?"交接联已跟车走了。":"自己交货，把验过的箱子拖进车厢。学员交货，把枪递给他。");
        }
        internal bool MondayDrop(string source,string target){
            if(Mode!="firstMonday" || source==target || MondayShift==null || !MondayShift.Started)return false;
            var s=MondayShift;int before=s.Time;bool ok;bool load=false;string why;
            if(source=="monStudent" && target=="monGate"){
                why="门岗已停止点名。";ok=monday.MeetAtGate(s.Person);
            }else if(source=="monStudent" && target=="monBox"){
                why="学员本人到工位才能核箱。";ok=monday.Open(true);
            }else if(source=="monPhone" && target=="monRebook"){
                why="只有请假或错过点名的学员需要重新约岗。";ok=monday.Rebook();
            }else if(source=="monShelf" && target=="monBox" || source=="monBag" && target=="monShelf"){
                why=!s.Opened?"先验箱里的袋数。":"没有可搬的手套袋。";
                ok=source=="monShelf"?monday.BagFromShelf(s.StudentChecked):monday.BagToShelf(s.StudentChecked);
            }else if((source=="monOriginal" || source=="monTransfer") && target=="monBox"){
                why="先开箱找到原联，再决定照哪张重印。";ok=monday.PrintLabel(source=="monOriginal",s.StudentChecked);
            }else if(source=="monGun" && target=="monStudent" || source=="monBox" && target=="monTruck"){
                bool personal=source=="monGun";
                why=!s.Opened?"先开箱核过实货，师傅才能收工单。":"学员要亲自验过，再用扫码枪交货。";
                ok=monday.LoadTruck(personal);load=true;
            }else return false;
            if(!ok){Say(MondaySite,why);return true;}
            mondayHand="";SaveMondayDock();
            if(load)ShiftSound((int)s.Job,!s.Loaded);
            string detail=monday.Reply;
            if(MondayShift!=s)detail+="　本班已收。";
            else if(!s.Loaded && s.Time==2)detail+="　头车已经离站，第二趟还有一格。";
            bool departure=before<2 && s.Time>=2;
            bool changeShift=MondayShift!=s;
            var departing=(departure || changeShift && load && s.Loaded)?mondayVehicle:null;
            if(departing){
                departing.SetParent(playerObjects,true);
                if(load && s.Loaded){
                    var parcel=CastShape.Anchor(departing,"刚签走的原箱",new Vector3(-.20f,.73f,0));
                    parcel.localScale=Vector3.one*.80f;MondayBoxArt(parcel,s,false);
                }
            }
            mondayVehicle=null;
            DrawMonday(detail);
            if(source=="monStudent" && target=="monGate" && mondayStudentActor)StartCoroutine(WalkIn(mondayStudentActor));
            if(departing){
                departing.SetParent(yardScene,true);
                StartCoroutine(ChangeTruck(yardScene,departing,changeShift?null:mondayVehicle));
            }
            return true;
        }
        internal void MondayCarry(string key,Vector2 at){
            var s=MondayShift;if(s==null || !LiftMonday(key))return;
            if(!yardGhost){
                yardGhost=CastShape.Anchor(yardScene,"正在搬动",Vector3.zero);
                if(key=="monStudent"){
                    Chunk(yardGhost,"学员工牌",0,0,0,.49f,.20f,.035f,0x8A6E4B);
                    Physical.Label(yardGhost,s.Student,new Vector3(0,0,-.02f),.13f,Cream,false);
                }else if(key=="monBox")MondayBoxArt(yardGhost,s,false);
                else if(key=="monShelf" || key=="monBag")GloveBag(yardGhost,0,.06f,0);
                else if(key=="monPhone")PhoneArt(yardGhost);
                else ToolArt(yardGhost,key=="monGun"?"yardGun":key=="monOriginal"?"yardOriginal":"yardTransfer");
                yardGhost.localScale=Vector3.one*.85f;
            }
            var ray=eye.ScreenPointToRay(at);var plane=new Plane(eye.transform.forward,yardScene.position+Vector3.up*1.55f);
            if(plane.Raycast(ray,out float t))yardGhost.position=ray.GetPoint(t)-eye.transform.forward*.11f;
        }
    }
}
