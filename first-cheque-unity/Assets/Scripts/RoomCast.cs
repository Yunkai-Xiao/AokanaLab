using System;
using System.Collections.Generic;
using UnityEngine;

namespace FirstCheque
{
    /// <summary>Seated figures face local -Z. Their root sits on the floor, and prop roots sit on the desk.</summary>
    public sealed class RoomCast : MonoBehaviour
    {
        Transform chest, head, eyes, leftArm, rightArm;
        Vector3 chestRest, eyesRest;
        float style, blinkAt, blinkStart = -1f, reactAt = -10f;
        bool approved;
        int classroomJob=-1;
        internal Transform ToolGrip {get;private set;}

        public static RoomCast Person(Transform parent, string companyId, Vector3 localPosition, float facingDegrees,bool standing=false)
        {
            var root = CastShape.Anchor(parent, "会客席 · " + companyId, localPosition);
            root.localRotation = Quaternion.Euler(0, facingDegrees, 0);
            var cast = root.gameObject.AddComponent<RoomCast>();
            cast.Build(companyId,-1,standing);
            return cast;
        }
        internal static RoomCast Student(Transform parent,int badge,string name,Vector3 at,int job,bool standing=false){
            var root=CastShape.Anchor(parent,name,at);
            var cast=root.gameObject.AddComponent<RoomCast>();cast.classroomJob=job;
            cast.Build("student",badge,standing);return cast;
        }
        internal static void EmptySeat(Transform parent,Vector3 at){
            var chair=CastShape.Anchor(parent,"实训椅",at);Chair(chair);
        }

        public static GameObject Prop(Transform parent, string kind, Vector3 pos)
        {
            return CastProps.Make(parent, kind, pos);
        }

        public void React(bool positive)
        {
            approved = positive;
            reactAt = Time.unscaledTime;
            blinkAt = reactAt + .16f;
        }

        void Build(string id,int student=-1,bool standing=false)
        {
            bool baker = id == "night", engineer = id == "clear", teacher = id == "class";
            style = baker ? .7f : engineer ? 2.2f : teacher ? 3.7f : 5f;
            uint skin = baker ? 0xD99C75u : engineer ? 0xC88F69u : teacher ? 0xBB8466u : 0xCA9272u;
            uint hair = baker ? 0x453029u : engineer ? 0x302F2Cu : teacher ? 0x635A51u : 0x49392Du;
            uint jacket = baker ? 0xA24B36u : engineer ? 0x356B68u : teacher ? 0xA87636u : 0x364D63u;
            uint shirt = baker ? 0xF2D9ABu : engineer ? 0xDBD7C5u : teacher ? 0x49605Bu : 0xEEE2CBu;
            uint trousers = baker ? 0x3E4949u : engineer ? 0x434A4Cu : teacher ? 0x4D4145u : 0x3F474Eu;
            if(student<0){if(!standing)Chair(transform);}
            else{
                uint[] coats={0x4E787Bu,0x9D7154u,0x805E73u,0x8D713Cu,0x4D697Du,0x57684Du};
                jacket=coats[student];style=.5f+student*.85f;
                skin=student%2==0?0xC0835Cu:0xD19B74u;
                baker=student==0 || student==2;engineer=student==1 || student==4;
                hair=student==3?0x695A4Bu:student==5?0x554A42u:0x39302Du;
            }
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * .158f;
                var hip = new Vector3(x,.82f,.01f);
                var knee = new Vector3(x + side*.035f,standing?.47f:.72f,standing?-.06f:-.38f);
                var ankle = new Vector3(x + side*.055f,.19f,(standing?.02f:-.33f) - (side > 0 ? .07f : 0));
                CastShape.Limb(transform,"裤腿",hip,knee,.148f,.12f,trousers);
                CastShape.Limb(transform,"裤脚",knee,ankle,.122f,.083f,trousers);
                CastShape.Box(transform,"鞋底",ankle + new Vector3(0,-.132f,-.058f),new Vector3(.192f,.049f,.32f),0x36332Fu);
                CastShape.Ball(transform,"皮鞋",ankle + new Vector3(0,-.080f,-.062f),new Vector3(.19f,.15f,.31f),0x5C4335u);
            }
            chest = CastShape.Anchor(transform,"呼吸",new Vector3(0,.84f,.015f));
            chest.localScale = engineer ? new Vector3(1.08f,1.035f,1.02f) : teacher ? new Vector3(.94f,.98f,1f) : Vector3.one;
            chestRest = chest.localPosition;
            CastShape.Loft(chest,"外套",Vector3.zero, jacket, 12,
                new Vector4(.23f,.19f,.00f,.015f), new Vector4(.275f,.18f,.15f,.023f),
                new Vector4(.25f,.16f,.37f,.015f), new Vector4(.33f,.176f,.56f,0),
                new Vector4(.294f,.161f,.64f,0), new Vector4(.135f,.112f,.70f,0));
            // Panels follow the slope from collar to waist; a narrow visible shirt separates the lapels.
            CastShape.Patch(chest,"衬衣",shirt,new Vector3(-.111f,.679f,-.151f),new Vector3(.111f,.679f,-.151f),
                new Vector3(.091f,.58f,-.188f),new Vector3(.056f,.47f,-.184f),new Vector3(-.033f,.368f,-.181f),
                new Vector3(-.113f,.576f,-.188f));
            CastShape.Loft(chest,"衬衣领座",Vector3.zero,shirt,12,new Vector4(.125f,.104f,.653f,-.01f),
                new Vector4(.115f,.093f,.705f,-.012f));
            if (!teacher)
            {
                CastShape.Patch(chest,"左领尖",shirt,new Vector3(-.094f,.702f,-.102f),new Vector3(-.011f,.674f,-.158f),
                    new Vector3(-.041f,.611f,-.189f),new Vector3(-.125f,.653f,-.156f));
                CastShape.Patch(chest,"右领尖",shirt,new Vector3(.094f,.702f,-.102f),new Vector3(.011f,.674f,-.158f),
                    new Vector3(.045f,.613f,-.189f),new Vector3(.125f,.653f,-.156f));
            }
            CastShape.Patch(chest,"左翻领",CastShape.Light(jacket,1.16f),new Vector3(-.12f,.668f,-.112f),
                new Vector3(-.228f,.603f,-.142f),new Vector3(-.17f,.543f,-.166f),new Vector3(-.203f,.520f,-.165f),new Vector3(.008f,.312f,-.173f));
            CastShape.Patch(chest,"右翻领",CastShape.Light(jacket,.90f),new Vector3(.115f,.665f,-.109f),
                new Vector3(.214f,.60f,-.147f),new Vector3(.156f,.524f,-.168f),new Vector3(.187f,.51f,-.166f),new Vector3(-.03f,.325f,-.175f));
            CastShape.Seam(chest,"口袋嵌条",new Vector3(.115f,.471f,-.165f),new Vector3(.219f,.483f,-.129f),.008f,CastShape.Light(jacket,.76f));
            for (int i=0;i<2;i++) CastShape.Ball(chest,"衣扣",new Vector3(-.018f,.315f-i*.084f,-.168f),new Vector3(.023f,.022f,.013f),0x604A37u);
            if (teacher)
            {
                CastShape.Ball(chest,"围巾结",new Vector3(.06f,.62f,-.16f),new Vector3(.12f,.091f,.084f),0x526F68u);
                CastShape.Patch(chest,"围巾尾",0x55776Eu,new Vector3(.04f,.62f,-.183f),new Vector3(.10f,.60f,-.18f),
                    new Vector3(.12f,.39f,-.18f),new Vector3(.076f,.42f,-.184f));
            }
            if (engineer)
            {
                CastShape.Seam(chest,"胸袋铅笔",new Vector3(.148f,.46f,-.16f),new Vector3(.149f,.55f,-.159f),.009f,0xDAB465u);
                CastShape.Seam(chest,"胸袋钢笔",new Vector3(.177f,.468f,-.151f),new Vector3(.18f,.529f,-.152f),.01f,0x313B3Cu);
            }
            CastShape.Limb(chest,"颈部",new Vector3(0,.64f,0),new Vector3(0,.794f,0),.084f,.078f,skin);
            head = CastShape.Anchor(chest,"转头",new Vector3(0,.716f,-.006f));
            Head(head,skin,hair,baker,engineer,teacher);
            if(student>=0){
                CastShape.Seam(chest,"挂绳",new Vector3(-.078f,.66f,-.12f),new Vector3(.006f,.39f,-.19f),.009f,0x365A61u);
                CastShape.Seam(chest,"挂绳",new Vector3(.078f,.66f,-.12f),new Vector3(.006f,.39f,-.19f),.009f,0x365A61u);
                CastShape.Box(chest,"实训胸牌",new Vector3(.006f,.37f,-.185f),new Vector3(.108f,.078f,.011f),0xE4D5AEu);
                if(student>=3){
                    uint shell=student==3?0xAD853Du:student==4?0xD3B872u:0xB0773Fu;
                    CastShape.Ball(head,"安全帽壳",new Vector3(0,.407f,-.006f),new Vector3(.418f,.204f,.405f),shell);
                    CastShape.Ball(head,"硬帽檐",new Vector3(0,.362f,-.056f),new Vector3(.449f,.033f,.464f),shell);
                    CastShape.Box(chest,"工装反光条",new Vector3(0,.26f,-.165f),new Vector3(.438f,.031f,.016f),0xBDBB9Du);
                }
            }
            leftArm = Arm(-1,jacket,skin,shirt,baker);
            rightArm = Arm(1,jacket,skin,shirt,baker);
            if(student>=0)ToolGrip=CastShape.Anchor(rightArm,"手中工具",new Vector3(baker?-.060f:-.088f,-.105f,-.464f));
            CastBatch.Combine(transform,chest);
            CastBatch.Combine(chest,head,leftArm,rightArm);
            CastBatch.Combine(head,eyes);
            CastBatch.Combine(eyes);
            CastBatch.Combine(leftArm);
            CastBatch.Combine(rightArm);
            blinkAt = Time.unscaledTime + 1.1f + style*.32f;
        }

        static void Chair(Transform p)
        {
            const uint wood=0x654637, leather=0x374D49;
            for (int x=-1;x<=1;x+=2)
            {
                for (int z=-1;z<=1;z+=2)
                    CastShape.Limb(p,"椅脚",new Vector3(x*.32f,.02f,z*.31f),new Vector3(x*.276f,.70f,z*.256f),.031f,.044f,wood);
                CastShape.Limb(p,"椅背支柱",new Vector3(x*.276f,.67f,.22f),new Vector3(x*.288f,1.405f,.331f),.036f,.040f,wood);
                CastShape.Limb(p,"扶手架",new Vector3(x*.33f,.69f,-.095f),new Vector3(x*.338f,1.02f,-.095f),.021f,.025f,wood);
                CastShape.Box(p,"木扶手",new Vector3(x*.338f,1.038f,.011f),new Vector3(.078f,.056f,.48f),wood);
            }
            CastShape.Box(p,"椅架",new Vector3(0,.68f,-.012f),new Vector3(.69f,.104f,.69f),wood);
            CastShape.Box(p,"皮面椅坐",new Vector3(0,.747f,-.025f),new Vector3(.646f,.10f,.659f),leather);
            var back=CastShape.Box(p,"缝边椅背",new Vector3(0,1.24f,.30f),new Vector3(.615f,.385f,.11f),leather);
            back.localRotation=Quaternion.Euler(8,0,0);
        }

        void Head(Transform p,uint skin,uint hair,bool baker,bool engineer,bool teacher)
        {
            float width=engineer?.193f:teacher?.182f:.179f;
            CastShape.Loft(p,"面部",Vector3.zero,skin,16,
                new Vector4(engineer?.085f:.060f,.084f,0,-.013f),new Vector4(width*(engineer?.89f:.73f),.128f,.055f,-.008f),
                new Vector4(width,.156f,.18f,-.009f),new Vector4(width*1.02f,.165f,.301f,.002f),
                new Vector4(width*.94f,.154f,.392f,.01f),new Vector4(.115f,.10f,.452f,.01f));
            for (int side=-1;side<=1;side+=2)
            {
                CastShape.Ball(p,"耳廓",new Vector3(side*(width-.001f),.205f,0),new Vector3(.070f,.113f,.066f),skin);
                CastShape.Ball(p,"耳垂",new Vector3(side*(width+.023f),.188f,-.022f),new Vector3(.018f,.044f,.017f),CastShape.Light(skin,.83f));
                if(baker||teacher) CastShape.Ball(p,"耳钉",new Vector3(side*(width+.012f),.163f,-.017f),Vector3.one*.024f,0xE3BD7Du);
            }
            // The scalp, nape and side pieces are separate shapes, leaving the face plane clear.
            CastShape.Loft(p,"发顶",new Vector3(0,0,.012f),hair,16,
                new Vector4(width*.97f,.160f,.305f,.009f),new Vector4(width*1.04f,.169f,.353f,.005f),
                new Vector4(width*.98f,.164f,.412f,.015f),new Vector4(width*.69f,.12f,.469f,.012f),new Vector4(.043f,.05f,.496f,0));
            CastShape.Ball(p,"后发",new Vector3(0,.282f,.09f),new Vector3(width*2,.324f,.204f),hair);
            var fringe=CastShape.Ball(p,"斜刘海",new Vector3(baker?-.064f:.036f,.366f,-.124f),new Vector3(baker?.270f:.262f,.109f,.084f),hair);
            fringe.localRotation=Quaternion.Euler(-8,0,baker?-19f:13f);
            for(int side=-1;side<=1;side+=2)
            {
                CastShape.Ball(p,"鬓发",new Vector3(side*(width-.010f),baker?.224f:.287f,baker?-.015f:.023f),
                    new Vector3(baker?.084f:.053f,baker?.235f:.12f,.13f),hair);
                if(teacher) CastShape.Seam(p,"鬓白",new Vector3(side*(width+.006f),.27f,-.013f),new Vector3(side*width,.332f,-.052f),.012f,0xA99D89u);
            }
            if(baker)
            {
                var lockPiece=CastShape.Ball(p,"鬓角长卷",new Vector3(-.155f,.210f,-.090f),new Vector3(.088f,.230f,.089f),hair);
                lockPiece.localRotation=Quaternion.Euler(-8,0,-13);
                CastShape.Ball(p,"低髻",new Vector3(.071f,.161f,.149f),new Vector3(.232f,.210f,.185f),hair);
                CastShape.Seam(p,"发簪",new Vector3(-.122f,.168f,.178f),new Vector3(.132f,.226f,.191f),.011f,0xCFAD76u);
            }
            if(teacher)
            {
                CastShape.Ball(p,"盘发",new Vector3(.024f,.435f,.106f),new Vector3(.206f,.176f,.174f),hair);
                CastShape.Seam(p,"银发绺",new Vector3(-.115f,.419f,-.106f),new Vector3(-.053f,.449f,-.073f),.013f,0xAEA391u);
                var silver=CastShape.Ball(p,"银色鬓卷",new Vector3(.142f,.305f,-.062f),new Vector3(.088f,.113f,.077f),0x8A7E6Du);
                silver.localRotation=Quaternion.Euler(-7,0,17);
            }
            CastShape.Ball(p,"鼻梁",new Vector3(0,.214f,-.148f),new Vector3(.049f,.092f,.073f),skin);
            CastShape.Ball(p,"鼻尖",new Vector3(0,.19f,-.178f),new Vector3(.068f,.045f,.049f),skin);
            CastShape.Seam(p,"嘴线",new Vector3(-.048f,.118f,-.143f),new Vector3(.047f,.120f,-.146f),.006f,0x8D5849u);
            eyes=CastShape.Anchor(p,"眼睑",new Vector3(0,.255f,0)); eyesRest=eyes.localScale;
            for(int side=-1;side<=1;side+=2)
            {
                var socket=CastShape.Anchor(eyes,"眼",new Vector3(side*.079f,0,-.145f));
                socket.localRotation=Quaternion.Euler(0,side*-18f,0);
                CastShape.Ball(socket,"眼白",Vector3.zero,new Vector3(.059f,.027f,.019f),0xF0DAB6u);
                CastShape.Ball(socket,"瞳孔",new Vector3(.002f,0,-.010f),new Vector3(.024f,.028f,.012f),0x342D29u);
                var brow=CastShape.Ball(p,"眉",new Vector3(side*.080f,.291f,-.149f),new Vector3(.074f,.017f,.018f),hair);
                brow.localRotation=Quaternion.Euler(0,side*-16f,side*(baker?5:-6));
            }
            if(engineer)
            {
                const uint brass=0x5A5446u;
                for(int side=-1;side<=1;side+=2)
                {
                    float x=side*.079f;
                    Vector3[] frame={ new Vector3(x-.060f,.282f,-.171f),new Vector3(x+.058f,.282f,-.171f),
                        new Vector3(x+.054f,.230f,-.171f),new Vector3(x-.046f,.224f,-.171f),new Vector3(x-.060f,.238f,-.171f) };
                    for(int i=0;i<frame.Length;i++) CastShape.Seam(p,"眼镜框",frame[i],frame[(i+1)%frame.Length],.005f,brass);
                    CastShape.Seam(p,"镜腿",new Vector3(side*.134f,.272f,-.171f),new Vector3(side*.192f,.263f,.005f),.005f,brass);
                }
                CastShape.Seam(p,"镜桥",new Vector3(-.025f,.266f,-.174f),new Vector3(.025f,.266f,-.174f),.005f,brass);
            }
        }

        Transform Arm(int side,uint jacket,uint skin,uint shirt,bool baker)
        {
            var shoulder=CastShape.Anchor(chest,"肩",new Vector3(side*.27f,.568f,-.010f));
            var elbow=new Vector3(side*.088f,-.298f,-.089f);
            var wrist=new Vector3(side*(baker?-.027f:-.056f),-.115f,side<0?-.345f:-.385f);
            CastShape.Limb(shoulder,"上袖",Vector3.zero,elbow,.112f,.085f,jacket);
            CastShape.Ball(shoulder,"袖肘",elbow,new Vector3(.175f,.157f,.158f),jacket);
            CastShape.Limb(shoulder,"前袖",elbow,wrist,.081f,.060f,jacket);
            var hand=wrist+new Vector3(-side*.032f,.013f,-.075f);
            CastShape.Limb(shoulder,"袖口",Vector3.Lerp(elbow,wrist,.91f),wrist+new Vector3(0,.003f,-.019f),.063f,.061f,shirt);
            CastShape.Ball(shoulder,"掌",hand,new Vector3(.129f,.065f,.150f),skin);
            CastShape.Ball(shoulder,"拇指",hand+new Vector3(-side*.049f,.014f,-.005f),new Vector3(.052f,.049f,.085f),skin);
            return shoulder;
        }

        void Update()
        {
            if (chest == null) return;
            float t=Time.unscaledTime, breathing=Mathf.Sin(t*1.75f+style);
            chest.localPosition=chestRest+Vector3.up*(.006f*breathing);
            chest.localRotation=Quaternion.Euler(-2f+.7f*breathing,0,0);
            if(t>=blinkAt){blinkStart=t;blinkAt=t+3.2f+Mathf.Repeat(style+t*.37f,2.3f);}
            float blink=Mathf.Clamp01(1f-Mathf.Abs(t-blinkStart-.077f)/.077f);
            eyes.localScale=new Vector3(eyesRest.x,Mathf.Lerp(eyesRest.y,.06f,blink),eyesRest.z);
            float elapsed=t-reactAt;
            float pulse=elapsed>=0&&elapsed<1.25f?Mathf.Sin(Mathf.PI*elapsed/1.25f):0;
            float turn=2.2f*Mathf.Sin(.67f*t+style)+1.3f*Mathf.Sin(1.19f*t+style);
            float nod=approved?pulse*Mathf.Sin(elapsed*8.6f)*8f:pulse*1.5f;
            head.localRotation=Quaternion.Euler(2f+nod+.8f*breathing,turn+(!approved?pulse*Mathf.Sin(elapsed*8.5f)*10f:0f),1.7f*Mathf.Sin(.47f*t+style));
            rightArm.localRotation=Quaternion.Euler(approved?-18f*pulse:6f*pulse,approved?8f*pulse:0,-4f*pulse);
            leftArm.localRotation=Quaternion.Euler(!approved?-9f*pulse:0,0,Mathf.Sin(.75f*t+style)*.7f);
            if(classroomJob>=0){
                float stroke=(Mathf.Sin(t*2.7f+style)+1)*.5f;
                head.localRotation*=Quaternion.Euler(8+stroke*4,0,0);
                rightArm.localRotation=Quaternion.Euler(10+stroke*(classroomJob==2?24:13),Mathf.Sin(t*2.7f+style)*(classroomJob==0?18:6),0);
                leftArm.localRotation=Quaternion.Euler(-4-stroke*8,-6,0);
            }
        }
    }

    // All visual parts share flat-shaded meshes and palette materials. No imported assets are needed.
    internal static class CastShape
    {
        static readonly Dictionary<uint,Material> materials = new Dictionary<uint,Material>();
        static readonly Dictionary<string,Mesh> meshes = new Dictionary<string,Mesh>();
        static Mesh box, ball, cylinder;
        internal static Vector3 V(float x,float y,float z){return new Vector3(x,y,z);}
        internal static uint Light(uint color,float k)
        {
            uint r=(uint)Mathf.Min(255,((color>>16)&255)*k),g=(uint)Mathf.Min(255,((color>>8)&255)*k),b=(uint)Mathf.Min(255,(color&255)*k);
            return (r<<16)|(g<<8)|b;
        }
        internal static Transform Anchor(Transform parent,string name,Vector3 p)
        {
            var t=new GameObject(name).transform;t.SetParent(parent,false);t.localPosition=p;return t;
        }
        static Material Material(uint rgb)
        {
            if(materials.TryGetValue(rgb,out var m)&&m!=null)return m;
            var shader=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline!=null?Shader.Find("Universal Render Pipeline/Lit"):Shader.Find("Standard");
            if(shader==null)shader=Shader.Find("Standard");
            m=new Material(shader){name="事务所 · "+rgb.ToString("X6")};
            Color color=new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
            m.color=color;
            if(m.HasProperty("_BaseColor"))m.SetColor("_BaseColor",color);
            if(m.HasProperty("_Glossiness"))m.SetFloat("_Glossiness",.24f);
            if(m.HasProperty("_Smoothness"))m.SetFloat("_Smoothness",.24f);
            materials[rgb]=m;return m;
        }
        static Transform Part(Transform parent,string name,Vector3 p,Mesh mesh,uint color)
        {
            var t=Anchor(parent,name,p);
            t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=Material(color);return t;
        }
        internal static Transform Loft(Transform parent,string name,Vector3 p,uint color,int sides,params Vector4[] rings)
        {
            // Named profiles repeat across interactions and successive office visits.
            string key=name+sides;
            foreach(var r in rings)key+="/"+r.ToString("F4");
            if(!meshes.TryGetValue(key,out var m)){m=RingMesh(name,sides,rings,null);meshes[key]=m;}
            return Part(parent,name,p,m,color);
        }
        internal static Transform Turn(Transform p,string name,Vector3 pos,uint color,int sides,params Vector2[] profile)
        {
            var rings=new Vector4[profile.Length];
            for(int i=0;i<rings.Length;i++)rings[i]=new Vector4(profile[i].x,profile[i].x,profile[i].y,0);
            return Loft(p,name,pos,color,sides,rings);
        }
        internal static Transform Box(Transform p,string name,Vector3 pos,Vector3 size,uint c)
        {
            if(box==null){
                Vector2[] path={new Vector2(1,.84f),new Vector2(.84f,1),new Vector2(-.84f,1),new Vector2(-1,.84f),
                    new Vector2(-1,-.84f),new Vector2(-.84f,-1),new Vector2(.84f,-1),new Vector2(1,-.84f)};
                box=RingMesh("刨边木模",8,new[]{new Vector4(.466f,.466f,-.5f,0),new Vector4(.5f,.5f,-.449f,0),new Vector4(.5f,.5f,.449f,0),new Vector4(.466f,.466f,.5f,0)},path);
            }
            var t=Part(p,name,pos,box,c);t.localScale=size;return t;
        }
        internal static Transform Ball(Transform p,string name,Vector3 pos,Vector3 size,uint c)
        {
            if(ball==null){
                var rings=new Vector4[9];
                for(int i=0;i<rings.Length;i++){float a=Mathf.Lerp(-1.54f,1.54f,i/8f);float r=.5f*Mathf.Cos(a);rings[i]=new Vector4(r,r,.5f*Mathf.Sin(a),0);}
                ball=RingMesh("手雕椭球",14,rings,null);
            }
            var t=Part(p,name,pos,ball,c);t.localScale=size;return t;
        }
        internal static Transform Seam(Transform p,string name,Vector3 from,Vector3 to,float radius,uint c)
        {
            if(cylinder==null)cylinder=RingMesh("线条",8,new[]{new Vector4(1,1,0,0),new Vector4(1,1,1,0)},null);
            var t=Part(p,name,from,cylinder,c);Vector3 dir=to-from;
            t.localScale=new Vector3(radius,dir.magnitude,radius);t.localRotation=Quaternion.FromToRotation(Vector3.up,dir.normalized);return t;
        }
        internal static Transform Limb(Transform p,string name,Vector3 from,Vector3 to,float r1,float r2,uint c)
        {
            float ratio=r2/r1;
            var t=Loft(p,name,from,c,10,new Vector4(.88f,.9f,0,0),new Vector4(1,1,.105f,0),
                new Vector4(ratio,ratio,.9f,0),new Vector4(ratio*.9f,ratio*.9f,1,0));
            Vector3 dir=to-from;t.localScale=new Vector3(r1,dir.magnitude,r1);t.localRotation=Quaternion.FromToRotation(Vector3.up,dir.normalized);return t;
        }
        internal static Transform Patch(Transform p,string name,uint c,params Vector3[] points)
        {
            string key=name;foreach(var v in points)key+="/"+v.ToString("F4");
            if(!meshes.TryGetValue(key,out var mesh)){
                var v=new List<Vector3>();var tri=new List<int>();
                for(int i=1;i<points.Length-1;i++){Triangle(v,tri,points[0],points[i],points[i+1]);Triangle(v,tri,points[0],points[i+1],points[i]);}
                mesh=Finish(name,v,tri);meshes[key]=mesh;
            }
            return Part(p,name,Vector3.zero,mesh,c);
        }
        static Mesh RingMesh(string name,int sides,Vector4[] rings,Vector2[] path)
        {
            var v=new List<Vector3>();var tris=new List<int>();var pts=new Vector3[rings.Length,sides];
            for(int level=0;level<rings.Length;level++)for(int i=0;i<sides;i++){
                var r=rings[level];float a=i*Mathf.PI*2/sides;
                Vector2 xy=path==null?new Vector2(Mathf.Cos(a),Mathf.Sin(a)):path[i];
                pts[level,i]=new Vector3(xy.x*r.x,r.z,xy.y*r.y+r.w);
            }
            int last=rings.Length-1;
            for(int i=0;i<sides;i++){
                int j=(i+1)%sides;
                Triangle(v,tris,new Vector3(0,rings[0].z,rings[0].w),pts[0,i],pts[0,j]);
                Triangle(v,tris,new Vector3(0,rings[last].z,rings[last].w),pts[last,j],pts[last,i]);
                for(int k=0;k<last;k++){Triangle(v,tris,pts[k,i],pts[k+1,i],pts[k+1,j]);Triangle(v,tris,pts[k,i],pts[k+1,j],pts[k,j]);}
            }
            var mesh=Finish(name,v,tris);
            float soften = name=="面部" ? .89f : name=="手雕椭球" ? .73f : name=="发顶" ? .52f : name=="外套" ? .42f : 0;
            if(soften>0){
                // Preserve the hand-cut silhouette while letting light wrap around the cheeks, sleeves and scalp.
                var normals=mesh.normals;
                var sum=new Dictionary<Vector3,Vector3>();
                for(int i=0;i<v.Count;i++){
                    sum.TryGetValue(v[i],out Vector3 n);sum[v[i]]=n+normals[i];
                }
                for(int i=0;i<v.Count;i++)normals[i]=Vector3.Slerp(normals[i],sum[v[i]].normalized,soften).normalized;
                mesh.normals=normals;
            }
            return mesh;
        }
        static void Triangle(List<Vector3> v,List<int> tri,Vector3 a,Vector3 b,Vector3 c)
        {
            tri.Add(v.Count);v.Add(a);tri.Add(v.Count);v.Add(b);tri.Add(v.Count);v.Add(c);
        }
        static Mesh Finish(string name,List<Vector3> v,List<int> tri)
        {
            var m=new Mesh{name=name};m.SetVertices(v);m.SetTriangles(tri,0);m.RecalculateNormals();m.RecalculateBounds();return m;
        }
    }
}

