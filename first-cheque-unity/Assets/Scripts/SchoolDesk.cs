using System;
using System.Linq;
using System.Text;
using UnityEngine;
using Day=FirstCheque.SchoolRoster.Day;

namespace FirstCheque
{
    [DefaultExecutionOrder(82)]
    public sealed partial class SchoolDesk:MonoBehaviour
    {
        Camera eye;
        SchoolRoster run;
        Action save,close,startClass;
        Func<bool,FundResult> sign;
        Func<string> focus;
        Transform room,props,focusLine;
        readonly Transform[] badges=new Transform[6];
        readonly Vector3[] badgeHome=new Vector3[6];
        int selected=-1;
        Day day=Day.Tuesday;
        bool reviewing,signed;
        string note="",lastFocus;

        internal void Open(Camera camera,SchoolRoster roster,Action write,Func<bool,FundResult> commit,Action leave,Func<string> keyboard,Action startClass){
            eye=camera;run=roster;save=write;sign=commit;close=leave;focus=keyboard;this.startClass=startClass;
            room=Node(transform,"见习社实操教室",-500,-330,0);
            BuildRoom();Fit();Draw();
        }
        void Fit(){
            transform.SetPositionAndRotation(eye.transform.position+eye.transform.forward*1.60f,eye.transform.rotation);
            transform.localScale=Vector3.one*Mathf.Min(eye.orthographicSize*2*.985f/660,eye.orthographicSize*2*eye.aspect*.985f/1000);
        }
        void LateUpdate(){
            if(!eye)return;Fit();
            string key=focus?.Invoke();if(lastFocus==key)return;lastFocus=key;
            Clear(focusLine);if(string.IsNullOrEmpty(key))return;
            var target=props.GetComponentsInChildren<TouchPoint>().FirstOrDefault(x=>x.key==key);
            if(!target)return;
            var c=target.GetComponent<BoxCollider>();if(!c)return;
            var local=props.InverseTransformPoint(c.transform.TransformPoint(c.center));
            focusLine=Box(props,"当前选中的物件",local.x,-local.y+c.size.y*.48f,-80,Mathf.Min(c.size.x,143),4,2,Gold);
        }
        static Transform Node(Transform p,string name,float x,float y,float z){
            var node=new GameObject(name).transform;node.SetParent(p,false);node.localPosition=new Vector3(x,-y,z);return node;
        }
        static void Clear(Transform p){if(p){p.gameObject.SetActive(false);Destroy(p.gameObject);}}
        static Color ColorOf(string value){ColorUtility.TryParseHtmlString(value,out var c);return c;}
        static readonly Color Ink=ColorOf("#27342D"),Green=ColorOf("#263E33"),Paper=ColorOf("#CABC99"),
            Gold=ColorOf("#C79A49"),Brick=ColorOf("#743F2F"),Metal=ColorOf("#586359"),Wood=ColorOf("#705638"),Chalk=ColorOf("#F7EED6");
        static Transform Box(Transform p,string s,float x,float y,float z,float w,float h,float d,Color c)=>
            Physical.Shape(p,s,PrimitiveType.Cube,new Vector3(x,-y,z),new Vector3(w,h,d),c).transform;
        static Transform Orb(Transform p,string s,float x,float y,float z,float w,float h,float d,Color c)=>
            Physical.Shape(p,s,PrimitiveType.Sphere,new Vector3(x,-y,z),new Vector3(w,h,d),c).transform;
        static void InkAt(Transform p,string s,float x,float y,float size,Color c,bool center=false,float z=-42){
            var tm=Physical.Label(p,s,new Vector3(x,-y,z),size,c,false);
            tm.anchor=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft;tm.alignment=center?TextAlignment.Center:TextAlignment.Left;
        }
        static string Wrap(string s,int limit){
            var t=new StringBuilder();float units=0;
            foreach(char c in s){
                if(units>=limit && "，。：、！？。”」".IndexOf(c)<0 && c!='\n'){t.Append('\n');units=0;}
                t.Append(c);units=c=='\n'?0:units+(c<128?.60f:1f);
            }
            return t.ToString();
        }
        void Area(Transform p,string key,string label,float x,float y,float z,float w,float h,Action use){
            var target=Node(p,label,x,y,z);var box=target.gameObject.AddComponent<BoxCollider>();box.size=new Vector3(w,h,2);
            Physical.Hit(target.gameObject,key,label,use);
        }
        void Tab(string key,string title,float x,float y,float w,Action act,bool accent=false){
            Box(props,"台签",x,y,-15,w,47,5,accent?Brick:Green);
            InkAt(props,title,x,y,19,Chalk,true);
            Area(props,key,title,x,y,-55,w,47,act);
        }
        static float ChairX(Day d,int desk)=>d==Day.Tuesday?114+desk*133:d==Day.Wednesday?622:849;
        static string DeskKey(Day d,int n)=>"seat"+(int)d+"_"+n;
        static int Student(string key)=> key!=null && key.Length==8 && key.StartsWith("student") && key[7]>='0' && key[7]<='2'?key[7]-'0':-1;
        static int Token(string key)=>key!=null && key.Length==11 && key.StartsWith("schoolCrew") && key[10]>='1' && key[10]<='3'?
            key[10]-'1'+3:Student(key);
        static bool ParseSeat(string key,out Day d,out int spot){
            d=Day.Off;spot=-1;
            if(key==null || key.Length!=7 || !key.StartsWith("seat") || key[5]!='_' || key[4]<'1' || key[4]>'3' || key[6]<'0' || key[6]>'2')return false;
            d=(Day)(key[4]-'0');spot=key[6]-'0';return d==Day.Tuesday || spot==0;
        }

        void Draw(){
            Clear(props);Clear(focusLine);lastFocus=null;props=Node(room,"这堂课",0,0,0);
            for(int i=0;i<badges.Length;i++)badges[i]=null;
            var people=run.RollCall();
            InkAt(props,"见习社　/　物流实操教室",25,27,26,Chalk);
            InkAt(props,reviewing?"开班前　/　最后核一遍课表":"前台交班前　/　还能打 "+run.CallsLeft+" 通电话",636,27,20,Chalk);
            for(int j=1;j<=3;j++){
                var date=(Day)j;int count=date==Day.Tuesday?3:1;
                float center=date==Day.Tuesday?247:ChairX(date,0);
                InkAt(props,SchoolRoster.Days[j]+"　"+(count-run.PlacesLeft(date))+"/"+count+" 席",center,81,date==Day.Tuesday?22:20,Chalk,true);
                for(int k=0;k<count;k++){
                    int spot=k;float x=ChairX(date,spot);
                    int occupant=Array.FindIndex(people,a=>a.Attends && a.day==date && a.desk==spot);
                    if(occupant<0)InkAt(props,"空位",x,245,17,Ink,true);
                    if(!reviewing && !signed)Area(props,DeskKey(date,spot),SchoolRoster.Days[j]+"第"+(spot+1)+"席",x,205,-33,119,116,()=>ToChair(date,spot));
                }
            }
            foreach(var a in people){
                if(!a.Attends)continue;
                float x=ChairX(a.day,a.desk);
                if(reviewing){
                    SlotTag(a.name,x,246,a.isCrew?Gold:Paper);
                }else if(a.isCrew)CrewHat(a.badge-3,x,232,true);
                else MakeBadge(a.badge,x,246);
            }
            if(!reviewing && !signed)Planning(people);else Closing(people);
        }
        void SlotTag(string name,float x,float y,Color tint){
            Box(props,"工位名牌",x,y,-36,96,34,4,tint);
            InkAt(props,name,x,y,19,Ink,true,-44);
        }
        void MakeBadge(int person,float x,float y){
            var tag=Node(props,SchoolRoster.Names[person]+"的名牌",x,y,-38);
            Box(tag,"压扣卡套",0,0,0,111,45,5,selected==person?Gold:Paper);
            Box(tag,"帆布织带",-48,0,-5,9,42,3,Jacket(person));
            Box(tag,"挂绳搭扣",0,-23,-3,14,7,4,Metal);
            InkAt(tag,SchoolRoster.Names[person],4,0,20,Ink,true,-7);
            var bounds=tag.gameObject.AddComponent<BoxCollider>();bounds.size=new Vector3(118,53,5);
            Physical.Hit(tag.gameObject,"student"+person,SchoolRoster.Names[person]+"的名牌",()=>Select(person));
            badges[person]=tag;badgeHome[person]=tag.localPosition;
        }
        void Planning(SchoolRoster.Arrival[] people){
            Box(props,"前台传话黑板",500,313,-6,977,62,6,Green);
            string message=note!=""?note:"唐蕙：名牌和安全帽都能拖到工位。给学员换日子，先打电话问一声。";
            InkAt(props,Wrap(message,48),27,312,19,Chalk);
            Box(props,"待排挂钩底板",235,398,-4,445,96,7,Wood);
            InkAt(props,"尚未留座　/　名牌挂钩",30,365,18,Chalk);
            Area(props,"schoolWait","把名牌放回待排",235,405,-30,437,75,()=>ToChair(Day.Off,-1));
            for(int i=0;i<3;i++){
                float x=85+i*150;
                Box(props,"黄铜挂钩",x,394,-12,7,10,5,Gold);
                if(!people[i].Attends)MakeBadge(i,x,413);
            }
            InkAt(props,"仓库领班　/　把帽子放到周二空桌",29,468,18,Chalk);
            Area(props,"crewRack","把安全帽放回架上",235,510,-28,442,73,()=>{
                note="要撤回哪个人的位子，就把他的帽子从工位拖回这里。";Draw();
            });
            for(int i=0;i<3;i++){
                float x=83+i*151;
                Box(props,"挂帽短桩",x,505,-9,8,26,5,Metal);
                if(!people[i+3].Attends)CrewHat(i,x,505,false);
                else InkAt(props,people[i+3].name+"　"+(people[i+3].desk+1)+"号台",x,534,15,Chalk,true);
            }
            Area(props,"schoolCrew0","收回仓库名额",406,467,-49,90,34,()=>{
                if(run.BookCrew(0))save();note="仓库的安全帽已放回架上。";Draw();
            });
            InkAt(props,"全撤回",405,466,15,Chalk,true);
            Box(props,"教务夹板",724,454,-2,494,212,6,Metal);
            Box(props,"报名回执底单",724,456,-8,482,198,5,Paper);
            if(selected>=0){
                InkAt(props,SchoolRoster.Names[selected]+"　最初的登记",498,372,21,Ink);
                InkAt(props,Wrap(run.Paper(selected),25),498,417,18,Ink);
                InkAt(props,run.LastCall(selected),498,469,17,Brick);
                string slot=SchoolRoster.Days[(int)day];
                bool sms=selected==0 && run.Signup.xu==SchoolRoster.XuForm.Waitlisted && run.Signup.textWaitlist && day==Day.Tuesday;
                if(run.Confirmed(selected,day)){
                    InkAt(props,"本人已答应"+slot+"，把名牌挂到空位上。",498,513,18,Green);
                }else{
                    Phone(props,531,505);
                    Tab("schoolAsk",(sms?"发空位短信":"致电"+SchoolRoster.Names[selected])+" · "+slot,750,509,350,Ask);
                }
            }else{
                InkAt(props,"物流园送来的培训单",498,377,21,Ink);
                InkAt(props,Wrap(run.CompanyNote,25),498,432,18,Ink);
                InkAt(props,"拿起学员名牌，查看本人留的时间。",498,518,17,Green);
            }
            Footer();
            Tab("schoolBack","先合上课表",111,610,170,close);
            InkAt(props,"仓库签 "+run.WarehouseSeats+" 席　散报学员 "+run.Attending+"/3 人",225,612,18,Chalk);
            Tab("schoolReview","清点名单",850,610,228,()=>{reviewing=true;Draw();},true);
        }
        void Ask(){
            if(signed || reviewing || selected<0)return;
            bool changed=run.Ask(selected,day);note=run.Reply;if(changed)save();Draw();
        }
        void Select(int person){
            if(signed || reviewing)return;
            selected=person;
            if(run.SeatOf(person)!=Day.Off)day=run.SeatOf(person);
            note="拿着"+SchoolRoster.Names[person]+"的名牌。点要安排的工位，或把名牌拖过去。";
            Draw();
        }
        void ToChair(Day target,int seat){
            if(signed || reviewing)return;
            if(target!=Day.Off)day=target;
            if(selected<0){note="先拿一张学员名牌，再选要留的工位。";Draw();return;}
            bool changed=target==Day.Off?run.Seat(selected,target):run.Seat(selected,target,seat);
            if(changed){save();selected=-1;}
            note=run.Reply;Draw();
        }
        void CrewHat(int employee,float x,float y,bool seated){
            var token=Node(props,"实名安全帽",x,y,-39);
            Hat(token,0,0,true);
            string name=SchoolRoster.CrewName(employee);
            Box(token,"领帽签",0,24,-9,81,23,3,Paper);InkAt(token,name,0,24,16,Ink,true,-15);
            var collider=token.gameObject.AddComponent<BoxCollider>();
            collider.center=Vector3.down*7;collider.size=new Vector3(110,60,5);
            Physical.Hit(token.gameObject,"schoolCrew"+(employee+1),name+"的安全帽",()=>{
                int empty=run.EmptyTuesdayDesk;
                if(!seated && empty<0){note="周二已经坐满了。先把一个工位腾出来。";Draw();return;}
                MoveHat(employee,seated?-1:empty);
            });
            badges[employee+3]=token;badgeHome[employee+3]=token.localPosition;
        }
        void MoveHat(int employee,int spot){
            selected=-1;
            if(run.PlaceCrew(employee,spot))save();
            note=run.Reply;Draw();
        }
        void Closing(SchoolRoster.Arrival[] people){
            Footer();
            Box(props,"点名簿封底",500,425,0,974,283,7,Metal);
            Box(props,"点名簿",500,425,-6,960,273,6,Paper);
            InkAt(props,"教务签字前的点名簿",34,316,23,Ink);
            for(int i=0;i<3;i++){
                var a=people[i];string text=a.name+"　"+(a.Attends?SchoolRoster.Days[(int)a.day]+"　"+(a.desk+1)+"号台":"本期没有约好工位");
                InkAt(props,text,36,363+47*i,20,a.Attends?Green:Brick);
            }
            InkAt(props,"仓库领班　"+run.WarehouseSeats+" 名到周二班",36,511,19,Ink);
            Box(props,"账簿中缝",476,424,-12,3,245,2,Wood);
            InkAt(props,Wrap(run.Forecast,24),499,373,18,Ink);
            InkAt(props,Wrap(run.TeacherNote,24),499,470,18,run.TeacherAgrees?Green:Brick);
            Tab("schoolEdit","再调一遍",115,610,176,()=>{reviewing=false;Draw();});
            InkAt(props,"签字占 1 天。签好就去教室点名。",228,610,17,Chalk);
            Tab(run.TeacherAgrees?"schoolSign":"schoolOverride",run.TeacherAgrees?"和唐蕙签课表":"我坚持这样排，自己签",827,610,290,Commit,true);
        }
        void Commit(){
            if(!reviewing || signed)return;
            var result=sign(!run.TeacherAgrees);
            if(result==null || !result.ok){note=result?.message??"这张课表没签下来。";reviewing=false;Draw();return;}
            signed=true;startClass();
        }
        internal void CarryBadge(string key,Vector2 pointer,Vector2? press=null){
            int i=Token(key);if(reviewing || signed || i<0 || !badges[i])return;
            var t=badges[i];t.GetComponent<Collider>().enabled=false;
            float z=eye.WorldToScreenPoint(props.position).z;
            Vector3 Local(Vector2 at)=>props.InverseTransformPoint(eye.ScreenToWorldPoint(new Vector3(at.x,at.y,z)));
            var v=Local(pointer);if(press.HasValue)v+=badgeHome[i]-Local(press.Value);
            t.localPosition=new Vector3(v.x,v.y,-76);
        }
        internal void ReleaseBadge(){
            for(int i=0;i<badges.Length;i++)if(badges[i]){
                badges[i].localPosition=badgeHome[i];badges[i].GetComponent<Collider>().enabled=true;
            }
        }
        internal bool DropBadge(string source,string dest){
            int i=Token(source);if(reviewing || signed || i<0)return false;
            Day target;int spot;
            if(dest=="schoolWait" || (i>=3 && (dest=="crewRack" || dest=="schoolCrew0"))){target=Day.Off;spot=-1;}
            else if(!ParseSeat(dest,out target,out spot)){
                int occupant=Token(dest);if(occupant<0)return false;
                var a=run.RollCall()[occupant];
                if(!a.Attends && i>=3 && a.isCrew){MoveHat(i-3,-1);return true;}
                if(!a.Attends)return false;
                target=a.day;spot=a.desk;
            }
            if(i>=3){
                if(target!=Day.Off && target!=Day.Tuesday){note="仓库领班只订了周二晚班。";Draw();return true;}
                MoveHat(i-3,spot);return true;
            }
            selected=i;ToChair(target,spot);return true;
        }
    }
}


