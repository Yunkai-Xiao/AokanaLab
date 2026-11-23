using UnityEngine;
using Job=FirstCheque.PlacementRun.Job;
using Presence=FirstCheque.FirstMonday.Presence;

namespace FirstCheque
{
    public partial class FloorGame
    {
        void BuildMondayShift(FirstMonday.Shift s){
            MondayBayName(s);MondayGate(s);MondayWorkstation(s.Job==Job.Day);
            var supervisor=RoomCast.Student(yardScene,s.Job==Job.Day?3:4,"当班库管",new Vector3(1.49f,.02f,1.40f),1);
            RoomCast.EmptySeat(yardScene,supervisor.transform.localPosition);
            StaffHit(supervisor,"monManifest","当班库管",()=>MondayTap("monManifest"));
            if(s.Status==Presence.Arrived || s.Status==Presence.Expected){
                MondayStudent(s);
            }
            MondayTruck(s);
            if(!s.Loaded){
                var p=YardToolRoot("monBox",CargoName(s),new Vector3(.02f,1.055f,-.22f),new Vector3(1.08f,.50f,.88f),()=>MondayTap("monBox"));
                var b=p.GetComponent<BoxCollider>();b.center=new Vector3(0,.20f,-.02f);
                MondayBoxArt(p,s,true);
            }
            if(s.Job==Job.Day){
                var shelf=MondayItem("monShelf","备料架",new Vector3(-1.31f,1.06f,-.28f),1.0f);
                Chunk(shelf,"蓝周转盒",0,.035f,0,.90f,.07f,.54f,0x66877D);
                for(int i=0;i<Mathf.Min(s.ShelfBags,4);i++)GloveBag(shelf,-.19f+(i%2)*.35f,.10f+(i/2)*.10f,.03f);
                YardTag(shelf,"备料 "+s.ShelfBags+"袋",0,.11f,-.27f,.87f,.20f);
                if(s.Opened && !s.Loaded && s.Content>=6){
                    var clip=MondayItem("monBag","取箱里一袋",new Vector3(-.61f,1.06f,-1.01f),.72f);
                    ToolArt(clip,"yardBag0");YardTag(clip,"取出一袋",0,.04f,-.21f,.68f,.17f);
                }
            }else if(!s.Loaded){
                MondayTool("monOriginal","箱内原联","yardOriginal",new Vector3(-1.30f,1.06f,-.28f));
                MondayTool("monTransfer","中转底纸","yardTransfer",new Vector3(-1.32f,1.06f,-1.26f));
            }
            MondayTool("monGun","交扫码枪","yardGun",new Vector3(.49f,1.06f,-1.54f));
            var phone=MondayItem("monPhone","门岗来电",new Vector3(-2.39f,1.06f,-1.42f),.85f);
            PhoneArt(phone);YardTag(phone,"门岗电话",0,.04f,-.26f,.80f,.19f);
            if(s.Status==Presence.Absent || s.Status==Presence.MissedBriefing || s.Status==Presence.Rebooked){
                var slip=MondayItem("monRebook","下周约单",new Vector3(-1.39f,1.06f,-1.62f),.83f);
                ToolArt(slip,"yardSelf");YardTag(slip,s.Status==Presence.Rebooked?"已另约":"下周约单",0,.04f,-.25f,.8f,.18f);
            }
        }
        Transform MondayItem(string key,string label,Vector3 at,float width){
            var t=YardToolRoot(key,label,at,new Vector3(width,.29f,.71f),()=>MondayTap(key));
            var b=t.GetComponent<BoxCollider>();b.center=new Vector3(0,.075f,-.045f);return t;
        }
        void MondayTool(string key,string label,string shape,Vector3 at){
            var p=MondayItem(key,label,at,.87f);ToolArt(p,shape);
            YardTag(p,label,0,.045f,-.29f,.84f,.18f,mondayHand==key?0x9B632Du:0x354A42u);
        }
        void MondayBayName(FirstMonday.Shift s){
            bool day=s.Job==Job.Day;
            var t=CastShape.Anchor(yardScene,"当班时钟",new Vector3(-1.14f,2.09f,1.72f));
            Chunk(t,"深色灯箱",0,0,0,1.66f,.42f,.12f,day?0x35564Bu:0x424E6Au);
            Physical.Label(t,day?"09:00  日配库":"18:00  退货仓",new Vector3(0,.035f,-.067f),.17f,Cream,false);
            for(int i=0;i<3;i++)Chunk(t,"第"+(i+1)+"格",-.43f+i*.43f,-.124f,-.071f,.34f,.033f,.013f,
                i<s.Time?0x657367u:i==s.Time?0xDDB46Bu:0x95A397u);
            var light=CastShape.Anchor(yardScene,"月台值班灯",new Vector3(.2f,3.75f,1.0f)).gameObject.AddComponent<Light>();
            light.type=LightType.Point;light.range=6;light.intensity=day?.33f:.75f;light.color=day?new Color(1,.85f,.65f):new Color(.50f,.64f,1);
        }
        void MondayGate(FirstMonday.Shift s){
            var root=YardToolRoot("monGate","门岗刷证",new Vector3(-2.04f,.68f,-.10f),new Vector3(.84f,.66f,.66f),()=>MondayTap("monGate"));
            Chunk(root,"闸机立柱",0,-.32f,.01f,.46f,.67f,.39f,0x556D62);
            Chunk(root,"闸机钢座",0,.07f,0,.68f,.12f,.53f,0x45564E);
            Chunk(root,"闸机头",0,.27f,.03f,.32f,.43f,.32f,0x8D9C8E);
            Chunk(root,"感应面",0,.49f,.02f,.26f,.025f,.23f,0x263B3A);
            var arm=CastShape.Anchor(root,"点名道闸",new Vector3(-.05f,.32f,.15f));
            if(s.Status==Presence.Arrived)arm.localRotation=Quaternion.Euler(0,0,63);
            Chunk(arm,"抬杆",.32f,0,0,.74f,.072f,.084f,0xD6C28B);
            for(int i=0;i<3;i++)Chunk(arm,"反光条",.13f+i*.20f,0,-.044f,.078f,.071f,.011f,0xA96341);
            YardTag(root,"刷证入场",0,.09f,-.28f,.83f,.20f);
        }
        static void PhoneArt(Transform p){
            Chunk(p,"台式电话",0,.07f,0,.47f,.13f,.30f,0x526154);
            Chunk(p,"号码窗",0,.144f,.038f,.19f,.013f,.075f,0xB3BC9C);
            for(int i=0;i<3;i++)Chunk(p,"拨号",-.071f+i*.070f,.144f,-.062f,.041f,.015f,.038f,0xD7C9A6);
            Chunk(p,"听筒",0,.20f,.12f,.49f,.09f,.094f,0x313F38);
            foreach(int q in new[]{-1,1})Chunk(p,"听筒端",q*.19f,.17f,.09f,.10f,.11f,.15f,0x39483E);
        }
        void MondayBoxArt(Transform p,FirstMonday.Shift s,bool interact){
            bool day=s.Job==Job.Day;uint paint=day?0x547A70u:0xAC855Fu;
            Chunk(p,"加厚箱底",0,.055f,0,.97f,.11f,.72f,paint);
            for(int k=-1;k<=1;k+=2){
                Chunk(p,"箱侧",k*.455f,.19f,0,.062f,.34f,.67f,paint);
                Chunk(p,"加强筋",k*.39f,.17f,-.34f,.054f,.27f,.045f,0x667B70);
            }
            Chunk(p,"前沿",0,.14f,-.32f,.93f,.25f,.06f,paint);Chunk(p,"后沿",0,.20f,.32f,.93f,.33f,.06f,paint);
            var hinge=CastShape.Anchor(p,"铰链盖",new Vector3(0,.34f,.315f));
            if(s.Opened)hinge.localRotation=Quaternion.Euler(104,0,0);
            Chunk(hinge,"翻盖",0,.018f,-.34f,.98f,.045f,.72f,paint);
            if(interact && s.Opened){
                var cover=hinge.gameObject.AddComponent<BoxCollider>();cover.center=new Vector3(0,.018f,-.34f);cover.size=new Vector3(.98f,.06f,.72f);
            }
            if(s.Opened && day)for(int i=0;i<Mathf.Min(8,s.Content/6);i++)GloveBag(p,i%2==0?-.19f:.19f,.24f+.10f*(i/2),-.05f);
            if(s.Opened && !day)YardTag(p,"原联 B17",0,.30f,-.010f,.70f,.19f,0x3E5C4Eu);
            YardTag(p,day?CargoName(s):CargoName(s)+(s.Content==17?" B17":" A71"),0,.14f,-.375f,.90f,.21f,0x604D39u);
        }
        void MondayTruck(FirstMonday.Shift s){
            var truck=YardToolRoot("monTruck","送上货车",new Vector3(2.05f,.42f,-.18f),new Vector3(1.61f,1.16f,1.24f),()=>MondayTap("monTruck"));
            var hit=truck.GetComponent<BoxCollider>();hit.center=new Vector3(0,.96f,-.02f);
            var vehicle=CastShape.Anchor(truck,"当班车辆",Vector3.zero);mondayVehicle=vehicle;
            bool late=s.Time>=2;
            uint cab=late?0xA76F48u:0x537D72u;
            Chunk(vehicle,"车身底梁",0,.43f,0,1.67f,.19f,1.09f,0x384B47);
            Chunk(vehicle,"装车地台",0,.65f,0,1.66f,.12f,1.12f,0x79897D);
            Chunk(vehicle,"尾栏",0,.82f,.55f,1.64f,.34f,.05f,0x5B7369);
            Chunk(vehicle,"驾驶室",.66f,1.06f,.06f,.52f,.76f,1.01f,cab);
            Chunk(vehicle,"挡风玻璃",.66f,1.20f,-.46f,.40f,.24f,.025f,0x384F52);
            for(int i=0;i<2;i++){
                float x=i==0?-.53f:.58f;
                CastShape.Ball(vehicle,"车胎",new Vector3(x,.30f,-.49f),new Vector3(.43f,.43f,.18f),0x323D3A);
                CastShape.Ball(vehicle,"轮毂",new Vector3(x,.30f,-.59f),new Vector3(.19f,.19f,.035f),0x758379);
            }
            if(s.Loaded && (!late || !s.RanFirstTruck)){
                var box=CastShape.Anchor(vehicle,"已交接货箱",new Vector3(-.20f,.73f,0));box.localScale=Vector3.one*.80f;
                MondayBoxArt(box,s,false);
            }else{
                for(int i=0;i<5;i++)Chunk(vehicle,"装车辊",-.60f+i*.20f,.73f,0,.09f,.042f,.87f,0x9A9F8B);
            }
            YardTag(vehicle,late?"二趟装车":"首车装车",-.14f,.69f,-.56f,.97f,.21f,0x3D594Au);
            var timetable=YardSign("monNextTruck",late?"首车已开":"二铃发车",new Vector3(2.48f,2.22f,1.25f),1.08f,()=>MondayTap("monNextTruck"));
            // The yard bell swings toward the loading lane while the truck is accepting freight.
            var bell=CastShape.Anchor(timetable,"发车铃",new Vector3(.65f,-.02f,.012f));
            CastShape.Ball(bell,"铜铃",Vector3.zero,new Vector3(.18f,.16f,.14f),late?0x737A6Fu:0xCA9D57u);
            if(!s.Loaded)bell.gameObject.AddComponent<MondayBell>();
        }
    }
    internal sealed class MondayBell:MonoBehaviour{
        float start;
        void OnEnable(){start=Time.unscaledTime;}
        void Update(){
            float age=Time.unscaledTime-start;
            transform.localRotation=Quaternion.Euler(0,0,Mathf.Sin(age*5.5f)*Mathf.Exp(-age*.95f)*14f);
        }
    }
}
