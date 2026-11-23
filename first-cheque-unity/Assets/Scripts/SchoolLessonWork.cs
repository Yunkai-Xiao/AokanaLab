using UnityEngine;

namespace FirstCheque
{
    internal sealed class SchoolLessonWork : MonoBehaviour
    {
        const uint Steel=0x526661,Black=0x34413D,Kraft=0xB18456,Paper=0xE6D5AA,Gold=0xC5A15B,Teal=0x4E756A;
        int job;
        RoomCast student;
        Transform parcel,indicator,needle,label;
        Vector3 seat,from,boxStart;
        float opened,phase;
        public static SchoolLessonWork Install(Transform bench,int desk,RoomCast person,bool open){
            var work=bench.gameObject.AddComponent<SchoolLessonWork>();
            work.job=desk;work.student=person;work.opened=Time.unscaledTime;work.phase=desk*.87f;
            if(person){
                work.seat=person.transform.localPosition;
                work.from=work.seat+new Vector3((desk-1)*.28f+.5f,.18f,.67f);
                person.transform.localPosition=work.from;
            }
            work.Tools(open);return work;
        }
        public void Demonstrate(){phase=-Time.unscaledTime*2.25f;}
        static Transform Box(Transform p,string name,float x,float y,float z,float w,float h,float d,uint col)=>
            CastShape.Box(p,name,new Vector3(x,y,z),new Vector3(w,h,d),col);
        static void Tube(Transform p,string name,Vector3 a,Vector3 b,float r,uint c)=>CastShape.Seam(p,name,a,b,r,c);
        static Transform Carton(Transform p,Vector3 at,bool shipping){
            var box=CastShape.Anchor(p,"物流园周转货箱",at);
            Box(box,"瓦楞箱",0,.119f,0,.44f,.238f,.34f,Kraft);
            Box(box,"中缝封胶",0,.243f,0,.064f,.01f,.345f,Gold);
            Box(box,"下翻封条",0,.20f,-.173f,.064f,.092f,.007f,Gold);
            Box(box,"侧面货号签",-.089f,.142f,-.176f,.172f,.077f,.007f,Paper);
            for(int i=0;i<8;i++)Box(box,"货号条码",-.156f+.017f*i,.145f,-.181f,i%3==0?.012f:.006f,.042f,.004f,Black);
            if(shipping)Box(box,"收货标记",.13f,.119f,-.175f,.045f,.077f,.006f,0x98664Du);
            return box;
        }
        void Tools(bool open){
            var p=transform;
            float floor=1.251f;
            Box(p,"防滑作业垫",0,floor+.009f,.31f,1.36f,.017f,.97f,job==0?Teal:job==1?0x738378u:0x917A56u);
            for(int i=0;i<3;i++)Box(p,"工位边界条",-.46f+i*.47f,floor+.020f,-.13f,.24f,.005f,.019f,Gold);
            if(!open){
                Box(p,"收工的教具罩",0,1.335f,.39f,.82f,.145f,.50f,0x7A8278u);
                Box(p,"罩布的收口带",0,1.410f,.39f,.06f,.01f,.50f,Steel);
                return;
            }
            boxStart=new Vector3(job==1?-.34f:-.035f,1.27f,.50f);
            parcel=Carton(p,boxStart,job==2);
            if(job==0){
                Box(p,"扫码枪座",.47f,1.293f,.55f,.22f,.05f,.18f,Black);
                var grip=student?student.ToolGrip:CastShape.Anchor(p,"扫码枪停放处",new Vector3(.47f,1.37f,.55f));
                Box(grip,"扫描枪柄",0,-.003f,-.008f,.068f,.147f,.075f,Teal);
                Box(grip,"扫码枪头",0,.067f,-.073f,.126f,.082f,.195f,Black);
                Box(grip,"红色读码窗",0,.065f,-.174f,.097f,.028f,.009f,0xB15745u);
                indicator=Box(parcel,"掠过货签的读码线",-.09f,.14f,-.186f,.168f,.009f,.006f,0xD54F38u);
                indicator.gameObject.SetActive(false);
                var cradle=Box(p,"库存终端",-.47f,1.38f,.31f,.31f,.195f,.05f,Black);
                cradle.localRotation=Quaternion.Euler(21,-9,0);
                Box(cradle,"终端显示面",0,.03f,-.55f,.8f,.66f,.08f,0x9BAD83u);
            }else if(job==1){
                Box(p,"台秤",.17f,1.305f,.48f,.62f,.095f,.43f,Teal);
                Box(p,"不锈钢称盘",.17f,1.382f,.48f,.60f,.04f,.47f,0xA9ACA0u);
                Tube(p,"刻度盘撑架",new Vector3(.41f,1.30f,.64f),new Vector3(.41f,1.68f,.64f),.023f,Steel);
                var dial=CastShape.Anchor(p,"刻度表",new Vector3(.41f,1.67f,.64f));
                CastShape.Ball(dial,"秤表外壳",Vector3.zero,new Vector3(.29f,.29f,.09f),Steel);
                CastShape.Ball(dial,"刻度面",new Vector3(0,0,-.047f),new Vector3(.24f,.24f,.014f),Paper);
                for(int i=0;i<7;i++){
                    float a=Mathf.Lerp(-1.26f,1.26f,i/6f);float dx=Mathf.Sin(a),dy=Mathf.Cos(a);
                    Tube(dial,"刻线",new Vector3(dx*.09f,dy*.09f,-.059f),new Vector3(dx*.105f,dy*.105f,-.059f),.004f,Black);
                }
                needle=CastShape.Anchor(dial,"称重指针",new Vector3(0,-.02f,-.066f));
                Box(needle,"表针",0,.039f,0,.009f,.095f,.004f,0xA34535u);
            }else{
                var roller=CastShape.Anchor(p,"运单纸架",new Vector3(-.43f,1.40f,.48f));
                Box(roller,"纸架底",-0.01f,-.10f,0,.28f,.048f,.29f,Steel);
                var roll=CastShape.Turn(roller,"面单卷",Vector3.zero,Paper,16,new Vector2(.094f,-.108f),new Vector2(.094f,.108f));
                roll.localRotation=Quaternion.Euler(0,0,90);
                Box(p,"待打印面单",-.435f,1.28f,.26f,.182f,.008f,.16f,Paper);
                label=Box(parcel,"新贴的运单",.105f,.244f,.012f,.175f,.01f,.206f,Paper);
                var grip=student?student.ToolGrip:CastShape.Anchor(p,"胶带座",new Vector3(.46f,1.34f,.49f));
                Box(grip,"封箱器手柄",0,.016f,0,.073f,.128f,.09f,Steel);
                var reel=CastShape.Turn(grip,"透明胶卷",new Vector3(0,.079f,-.074f),Gold,12,new Vector2(.078f,-.04f),new Vector2(.078f,.04f));
                reel.localRotation=Quaternion.Euler(0,0,90);
                Box(grip,"压单滚轮",0,.028f,-.163f,.117f,.04f,.05f,Black);
            }
        }
        void Update(){
            if(!student)return;
            float arriving=Mathf.Clamp01((Time.unscaledTime-opened-job*.12f)/.8f);
            student.transform.localPosition=Vector3.Lerp(from,seat,Mathf.SmoothStep(0,1,arriving))+
                Vector3.up*Mathf.Sin(arriving*Mathf.PI*4)*.02f*(1-arriving);
            float progress=Mathf.Repeat((Time.unscaledTime*2.25f+phase)/(2*Mathf.PI),1);
            float pulse=.5f-.5f*Mathf.Cos(progress*2*Mathf.PI);
            if(job==0){
                indicator.gameObject.SetActive(arriving>=1 && progress>.22f && progress<.56f);
                indicator.localPosition=new Vector3(-.09f,.115f+progress*.07f,-.186f);
            }else if(job==1){
                float lift=Mathf.Sin(pulse*Mathf.PI)*.087f;
                parcel.localPosition=Vector3.Lerp(boxStart,new Vector3(.17f,1.404f,.48f),pulse)+Vector3.up*lift;
                needle.localRotation=Quaternion.Euler(0,0,42f-Mathf.SmoothStep(0,80,Mathf.InverseLerp(.70f,.98f,pulse)));
            }else{
                label.localScale=new Vector3(.175f,.01f,Mathf.Lerp(.023f,.206f,pulse));
            }
        }
    }
}
