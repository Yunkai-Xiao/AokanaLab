using System;
using System.Linq;
using UnityEngine;
using Day=FirstCheque.SchoolRoster.Day;

namespace FirstCheque
{
    public partial class FloorGame
    {
        int lessonRegisterLeaf=-1;
        static readonly string[] JobNames={"扫码验货","复秤入库","贴运单"};
        void SchoolLesson(){
            var run=Fund.SignedSchoolRoster(S);
            if(run==null){OpenReport("decision");return;}
            Prepare("class","lesson",null);
            var day=(Day)Mathf.Clamp(book.lessonDay,1,3);
            var rolls=run.RollCall();
            var present=rolls.Where(a=>a.Attends && a.day==day).OrderBy(a=>a.desk).ToArray();
            int capacity=day==Day.Tuesday?SchoolRoster.TuesdayPlaces:1;
            for(int i=0;i<3;i++){
                int desk=i;
                float x=(desk-1)*1.5f;
                bool open=desk<capacity;
                var station=CastShape.Anchor(playerObjects,"实训工位 "+(desk+1),new Vector3(x,0,0));
                RoomCast.EmptySeat(station,new Vector3(0,0,1.26f));
                var learner=Array.FindIndex(present,a=>a.desk==desk);
                bool taken=learner>=0;
                var arrival=taken?present[learner]:default;
                string name=taken?arrival.name:open?"空椅":"本节停用";
                var actor=taken?RoomCast.Student(station,arrival.badge,arrival.name,new Vector3(0,0,1.24f),desk):null;
                var motion=SchoolLessonWork.Install(station,desk,actor,open);
                LessonSign(station,name,new Vector3(0,1.345f,-.30f),.91f,.22f,taken?0x354F45u:0x544C3Fu);
                var hit=CastShape.Anchor(station,JobNames[desk],new Vector3(0,1.52f,.68f));
                var bounds=hit.gameObject.AddComponent<BoxCollider>();bounds.size=new Vector3(1.24f,1.24f,1.47f);
                Physical.Hit(hit.gameObject,"desk"+desk,taken?name+" · "+JobNames[desk]:name+" · "+(desk+1)+"号台",()=>{
                    if(taken){
                        actor.React(true);motion.Demonstrate();
                        string how=desk==0?"把扫描枪对准箱上的条码，听一声再核对货号。":desk==1?"去皮后把货箱放上秤，等指针稳住才记净重。":"先对箱号，把运单贴在封箱带旁，再压平两角。";
                        Say(arrival.name,SchoolRoster.Days[(int)day]+"，我在"+(desk+1)+"号台。"+how+
                            (arrival.isCrew?"我用的是仓库订下的席位。":"这个时间我答应过，按约来上课。"));
                    }else if(!open){
                        Say("唐蕙",SchoolRoster.Days[(int)day]+"只开一个带教工位。这张台今天盖着，转到周二晚能看它开工。");
                    }else{
                        var missing=rolls.Where(a=>!a.isCrew && !a.Attends).ToArray();
                        string who=missing.Length==0?"三位散报学员都已经有了自己的上课日。":
                            string.Join("、",missing.Select(a=>a.name))+"本期没排到座。翻前面的点名册，可以逐人查到原因。";
                        Say("唐蕙",SchoolRoster.Days[(int)day]+"的"+(desk+1)+"号台没有人认领。"+who);
                    }
                });
            }
            string[] keys={"lessonTue","lessonWed","lessonSat"};
            for(int i=0;i<3;i++){
                int date=i+1;
                var tab=LessonSign(playerObjects,SchoolRoster.Days[date],new Vector3(-1.91f+i*.94f,1.37f,-.81f),
                    .86f,.28f,date==(int)day?0x71472Fu:0x30493Eu);
                Physical.Hit(tab.gameObject,keys[i],SchoolRoster.Days[date],()=>{
                    if(date==(int)day){Say("唐蕙","眼前这一节就是"+SchoolRoster.Days[date]+"。点学员或空椅可以问问。");return;}
                    book.lessonDay=date;Goto("schoolLesson");
                });
            }
            var register=LessonSign(playerObjects,"点名册",new Vector3(.98f,1.37f,-.81f),.83f,.28f,0x514C3Du);
            Physical.Hit(register.gameObject,"lessonRegister","翻个人点名册",()=>{
                lessonRegisterLeaf=(lessonRegisterLeaf+1)%SchoolRoster.Names.Length;
                var person=rolls.First(a=>!a.isCrew && a.badge==lessonRegisterLeaf);
                string outcome=person.Attends?"签好的课表是"+SchoolRoster.Days[(int)person.day]+"第"+(person.desk+1)+"席，已按约报到。":
                    "签字时没有为"+person.name+"留下本人确认的席位，本期没报到。";
                Say(person.name+"的点名页",outcome+run.Paper(person.badge));
            });
            var done=LessonSign(playerObjects,"收起记录",new Vector3(1.90f,1.37f,-.81f),.89f,.28f,0x424B40u);
            Physical.Hit(done.gameObject,"schoolDone","收起课堂记录",()=>OpenReport("decision"));
            lessonRegisterLeaf=-1;
            Say("唐蕙 · "+SchoolRoster.Days[(int)day],present.Length==0?"这节课没有人约好到场。看看空椅，也可以翻前沿的点名册查人。":
                string.Join("、",present.Select(a=>a.name))+"到了。点工位看看他们在练什么，或翻桌前的时段牌看另一节课。");
            var lightNode=CastShape.Anchor(playerObjects,"实训室当班灯",new Vector3(-1.2f,2.9f,.5f)).gameObject.AddComponent<Light>();
            lightNode.type=LightType.Point;lightNode.range=4.4f;lightNode.intensity=.52f;
            lightNode.color=day==Day.Tuesday?new Color(1,.74f,.42f):new Color(.77f,.86f,1);
        }
        static Transform LessonSign(Transform p,string title,Vector3 at,float width,float height,uint stock){
            var t=CastShape.Anchor(p,title,at);t.localRotation=Quaternion.Euler(53,0,0);
            CastShape.Box(t,"木制台签",Vector3.zero,new Vector3(width,height,.048f),stock);
            Physical.Label(t,title,new Vector3(0,0,-.028f),height*.55f,new Color(.97f,.93f,.80f),false);
            return t;
        }
    }
}
