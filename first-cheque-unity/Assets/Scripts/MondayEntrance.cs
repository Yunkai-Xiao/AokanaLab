using System.Collections;
using UnityEngine;
using Presence=FirstCheque.FirstMonday.Presence;

namespace FirstCheque
{
    public partial class FloorGame
    {
        RoomCast mondayStudentActor;
        static readonly Vector3 OldEntrance=new Vector3(-2.87f,.03f,.44f), AtWork=new Vector3(-.73f,.07f,1.19f);
        void MondayStudent(FirstMonday.Shift s){
            bool waiting=s.Status==Presence.Expected;
            var actor=RoomCast.Student(yardScene,s.Person,s.Student,waiting?OldEntrance:AtWork,0,true);
            actor.transform.localRotation=Quaternion.Euler(0,waiting?16:-8,0);
            var body=actor.gameObject.AddComponent<BoxCollider>();body.center=new Vector3(0,1.21f,-.01f);body.size=new Vector3(.70f,1.50f,.51f);
            Physical.Hit(actor.gameObject,"monStudent",s.Student+(waiting?" · 旧门外":" · 本人验货"),()=>MondayTap("monStudent"));
            mondayStudentActor=actor;
            if(waiting){
                var phone=CastShape.Anchor(actor.ToolGrip,"手里的定位",new Vector3(0,.046f,-.045f));
                phone.localRotation=Quaternion.Euler(32,5,-6);
                Chunk(phone,"手机壳",0,0,0,.115f,.21f,.033f,0x334D45);
                Chunk(phone,"定位地图",0,0,-.018f,.092f,.171f,.01f,0xAEC1A2);
                Chunk(phone,"定位点",.014f,.017f,-.026f,.025f,.034f,.010f,0xA35742);
            }
            YardTag(actor.transform,s.Student,0,.99f,-.31f,.71f,.19f,0x465D50);
        }
        IEnumerator WalkIn(RoomCast actor){
            var owner=yardScene;
            Vector3 mid=new Vector3(-1.96f,.035f,.18f);
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.70f){
                if(!owner || !owner.gameObject.activeInHierarchy || !actor)yield break;
                float step=t<.42f?t/.42f:(t-.42f)/.58f;
                var pos=t<.42f?Vector3.Lerp(OldEntrance,mid,step):Vector3.Lerp(mid,AtWork,step);
                actor.transform.localPosition=pos+Vector3.up*(Mathf.Abs(Mathf.Sin(t*Mathf.PI*4))*.035f);
                actor.transform.localRotation=Quaternion.Euler(0,Mathf.Lerp(-50,-8,t),0);
                yield return null;
            }
            if(actor){actor.transform.localPosition=AtWork;actor.transform.localRotation=Quaternion.Euler(0,-8,0);}
        }
        void MondayWorkstation(bool day){
            // A pedestrian entry, a waist-high inspection bench and a truck lane share the ground.
            Chunk(yardScene,"旧门外人行道",-3.0f,.026f,.40f,1.37f,.065f,2.45f,0xA6A28C);
            for(int i=0;i<5;i++)Chunk(yardScene,"人行线",-3.0f,.063f,-.44f+i*.28f,.76f,.009f,.075f,0xCFCAAB);
            Chunk(yardScene,"库内地面黄线",-2.33f,.023f,.50f,.046f,.018f,2.45f,0xCAA963);
            for(int i=0;i<2;i++){
                float z=.70f+i*1.1f;
                Chunk(yardScene,"围栏立柱",-2.32f,.67f,z,.067f,1.32f,.067f,0x50665B);
            }
            for(int i=0;i<8;i++)Chunk(yardScene,"铁栅",-2.32f,.64f,.74f+i*.14f,.030f,.98f,.031f,0x798878);
            for(int i=0;i<2;i++)Chunk(yardScene,"栏杆横档",-2.32f,.29f+i*.68f,1.24f,.050f,.055f,1.16f,0x607767);
            Chunk(yardScene,"旧门方向立柱",-2.89f,.60f,-.63f,.07f,1.20f,.07f,0x686F60);
            YardTag(yardScene,"旧门　外街",-2.89f,1.13f,-.63f,.83f,.23f,0x795B3C);
            for(int i=0;i<4;i++){
                float x=i%2==0?-1.68f:.93f,z=i<2?.25f:-1.60f;
                Chunk(yardScene,"检货台脚",x,.47f,z,.090f,.94f,.09f,0x415951);
            }
            Chunk(yardScene,"货检台钢沿",-.37f,.97f,-.68f,2.92f,.103f,2.24f,0x556D64);
            Chunk(yardScene,"货检台木面",-.37f,1.032f,-.68f,2.90f,.046f,2.22f,day?0xA9875Bu:0x8B7E69u);
            for(int i=0;i<4;i++)Chunk(yardScene,"检台拼缝",-.37f,1.058f,-1.49f+i*.47f,2.84f,.005f,.009f,0x826A4F);
            Chunk(yardScene,"门岗电话柜",-2.40f,.50f,-1.44f,.94f,.96f,.64f,0x667C72);
            Chunk(yardScene,"值班柜顶",-2.40f,1.016f,-1.44f,1.0f,.073f,.73f,0xB3A587);
            Chunk(yardScene,"门岗收据夹",-2.40f,.70f,-1.78f,.52f,.085f,.031f,0x93A197);
            for(int i=0;i<5;i++)Chunk(yardScene,"装卸车道",1.13f+i*.36f,.031f,-1.07f,.19f,.013f,.058f,0xC6AB6E);
        }
    }
}
