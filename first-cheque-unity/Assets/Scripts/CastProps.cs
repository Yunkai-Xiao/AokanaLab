using System;
using System.Collections.Generic;
using UnityEngine;
using static FirstCheque.CastShape;

namespace FirstCheque
{
    internal static class CastProps
    {
        const uint Paper=0xF1DBADu, Ivory=0xE6CDA1u, Ink=0x344746u, Brass=0xC69A57u,
            DarkBrass=0x8D673Cu, Walnut=0x694231u, Oxide=0x9E523Du, Black=0x343A35u, Jade=0x447367u;

        static Vector2 Ring(float radius,float y){return new Vector2(radius,y);}
        internal static GameObject Make(Transform parent,string kind,Vector3 pos)
        {
            var p=Anchor(parent,kind,pos);
            Transform moving;
            switch(kind)
            {
                case "phone": moving=Phone(p);break;
                case "folder": moving=Folder(p);break;
                case "pen": moving=Pen(p);break;
                case "stamp": moving=Stamp(p);break;
                case "envelope": moving=Envelope(p);break;
                case "ledger": moving=Ledger(p);break;
                case "ticket": case "printer": moving=Printer(p);break;
                case "bell": moving=Bell(p);break;
                case "typewriter": moving=Typewriter(p);break;
                case "lamp": moving=Lamp(p);break;
                default: moving=Folder(p);break;
            }
            var col=p.gameObject.AddComponent<BoxCollider>();
            bool first=true;var bounds=new Bounds();
            foreach(var f in p.GetComponentsInChildren<MeshFilter>()){
                var b=f.sharedMesh.bounds;
                Matrix4x4 local=p.worldToLocalMatrix*f.transform.localToWorldMatrix;
                for(int ix=-1;ix<=1;ix+=2)for(int iy=-1;iy<=1;iy+=2)for(int iz=-1;iz<=1;iz+=2){
                    var q=local.MultiplyPoint3x4(b.center+Vector3.Scale(b.extents,V(ix,iy,iz)));
                    if(first){bounds=new Bounds(q,Vector3.zero);first=false;}else bounds.Encapsulate(q);
                }
            }
            col.center=bounds.center;
            col.size=Vector3.Max(bounds.size,V(.035f,.035f,.035f));
            var press=p.gameObject.AddComponent<CastPropPress>();
            press.Setup(kind,moving);
            CastBatch.Combine(p,moving);
            if(moving!=null)CastBatch.Combine(moving);
            return p.gameObject;
        }

        static Transform Phone(Transform p)
        {
            const uint body=0x3D665Au, receiver=0x344F46u;
            Box(p,"胶脚",V(0,.015f,0),V(.426f,.029f,.315f),Black);
            Box(p,"铸铁电话座",V(0,.049f,-.004f),V(.448f,.069f,.34f),body);
            var sloping=Anchor(p,"倾斜拨盘面",V(0,.081f,-.049f));
            sloping.localRotation=Quaternion.Euler(-15f,0,0);
            Box(sloping,"拨盘托",V(0,.002f,0),V(.341f,.056f,.208f),body);
            Turn(sloping,"拨号镶圈",V(0,.029f,-.003f),DarkBrass,20,Ring(.115f,0),Ring(.119f,.009f),Ring(.111f,.017f));
            Turn(sloping,"电木指盘",V(0,.043f,-.003f),Ivory,20,Ring(.103f,0),Ring(.101f,.012f));
            for(int i=0;i<10;i++){
                float a=(i*29+39)*Mathf.Deg2Rad;
                Turn(sloping,"指孔",V(.077f*Mathf.Sin(a),.054f,-.003f+.077f*Mathf.Cos(a)),Black,8,Ring(.014f,0),Ring(.013f,.003f));
            }
            Turn(sloping,"圆形号码卡",V(0,.055f,-.003f),Paper,16,Ring(.038f,0),Ring(.036f,.003f));
            Box(sloping,"号码卡墨线",V(0,.060f,-.003f),V(.046f,.002f,.005f),Ink);
            Seam(sloping,"拨号挡杆",V(.102f,.048f,-.045f),V(.063f,.073f,-.071f),.009f,Brass);
            for(int s=-1;s<=1;s+=2){
                Box(p,"听筒承叉",V(s*.154f,.126f,.084f),V(.074f,.114f,.099f),body);
                Box(p,"叉簧",V(s*.154f,.177f,.084f),V(.052f,.024f,.077f),Brass);
            }
            var hand=Anchor(p,"听筒",V(0,.160f,.081f));
            for(int s=-1;s<=1;s+=2){
                var cup=Turn(hand,"受话器",V(s*.188f,-.016f,0),receiver,14,
                    Ring(.079f,0),Ring(.087f,.009f),Ring(.088f,.025f),Ring(.076f,.055f),Ring(.047f,.087f));
                cup.localRotation=Quaternion.Euler(0,0,-s*12);
                Seam(hand,"听筒肩",V(s*.182f,.061f,0),V(s*.104f,.102f,0),.042f,receiver);
            }
            Box(hand,"握柄",V(0,.097f,0),V(.253f,.062f,.070f),receiver);
            var start=V(-.226f,.19f,.090f);var prev=start;
            for(int i=1;i<=35;i++){
                float t=i/35f;
                var point=V(-.251f-.014f*Mathf.Cos(t*7*Mathf.PI),.176f-t*.129f,
                    .080f+.063f*t+.014f*Mathf.Sin(t*7*Mathf.PI));
                Seam(p,"螺旋话筒线",prev,point,.0065f,Black);prev=point;
            }
            Seam(p,"进线",prev,V(-.177f,.044f,.144f),.0065f,Black);
            return hand;
        }

        static Transform Folder(Transform p)
        {
            const uint buff=0xB69256u;
            Box(p,"纸夹背板",V(0,.007f,0),V(.555f,.014f,.372f),buff);
            for(int i=0;i<3;i++)
            {
                var leaf=Box(p,"访谈纸",V(.004f+i*.004f,.018f+i*.005f,-.006f),V(.516f,.006f,.337f),i==1?Ivory:Paper);
                leaf.localRotation=Quaternion.Euler(0,i*1.3f-1,0);
            }
            var lid=Anchor(p,"折页",V(0,.033f,0));
            Box(lid,"牛皮纸封面",V(-.004f,.004f,.006f),V(.542f,.009f,.350f),0xC6A76Du);
            Box(lid,"索引耳",V(-.167f,.003f,.182f),V(.172f,.008f,.041f),0xD3B878u);
            Box(lid,"包布脊",V(-.243f,.012f,.005f),V(.033f,.005f,.346f),Walnut);
            Box(lid,"卷宗贴签",V(-.038f,.012f,-.036f),V(.225f,.004f,.103f),Paper);
            Lines(lid,V(-.115f,.0145f,-.040f),new[]{.131f,.069f},.016f);
            Box(lid,"松紧布带",V(.18f,.015f,0),V(.029f,.007f,.355f),0x60746Bu);
            Box(lid,"编号色签",V(.073f,.016f,.138f),V(.066f,.004f,.039f),Oxide);
            return lid;
        }

        static Transform Pen(Transform p)
        {
            Box(p,"墨水台",V(0,.013f,0),V(.393f,.027f,.147f),Walnut);
            Box(p,"墨水台嵌铜",V(0,.028f,0),V(.376f,.006f,.134f),Brass);
            Box(p,"墨水台面",V(0,.034f,0),V(.363f,.009f,.124f),0x76533Eu);
            var bottle=Turn(p,"墨水瓶",V(-.127f,.039f,0),0x334E4Du,8,
                Ring(.052f,0),Ring(.056f,.012f),Ring(.053f,.078f),Ring(.034f,.092f),Ring(.032f,.108f));
            bottle.localRotation=Quaternion.Euler(0,22,0);
            Box(p,"墨水瓶标签",V(-.127f,.094f,-.05f),V(.074f,.032f,.003f),Ivory);
            Turn(p,"瓶盖",V(-.127f,.147f,0),DarkBrass,12,Ring(.037f,0),Ring(.039f,.013f),Ring(.037f,.025f));
            for(int side=-1;side<=1;side+=2)Box(p,"笔架",V(.051f+side*.075f,.053f,0),V(.025f,.042f,.066f),Brass);
            var pen=Anchor(p,"钢笔",V(.106f,.074f,0));
            var body=Turn(pen,"乌木笔身",Vector3.zero,Black,10,Ring(.006f,0),Ring(.014f,.014f),Ring(.016f,.110f),Ring(.018f,.178f),Ring(.015f,.185f));
            body.localRotation=Quaternion.Euler(0,0,90);
            Seam(pen,"笔箍",V(-.013f,0,0),V(-.025f,0,0),.017f,Brass);
            var nib=Turn(pen,"蘸水笔尖",V(0,0,0),Brass,6,Ring(.013f,0),Ring(.012f,.023f),Ring(.001f,.059f));
            nib.localRotation=Quaternion.Euler(0,0,-90);
            return pen;
        }

        static Transform Stamp(Transform p)
        {
            Box(p,"印泥盒脚",V(0,.009f,0),V(.253f,.017f,.190f),Black);
            Box(p,"铜边印泥盒",V(0,.031f,0),V(.25f,.034f,.186f),Brass);
            Box(p,"墨红印泥",V(0,.049f,0),V(.223f,.010f,.158f),0x8F463Fu);
            var grip=Anchor(p,"签约印章",V(0,.054f,0));
            Box(grip,"印面",V(0,.010f,0),V(.172f,.021f,.106f),Black);
            Box(grip,"印章底托",V(0,.036f,0),V(.178f,.041f,.113f),Walnut);
            Turn(grip,"铜颈圈",V(0,.056f,0),Brass,12,Ring(.044f,0),Ring(.044f,.019f),Ring(.033f,.023f));
            Turn(grip,"车木握柄",V(0,.077f,0),Walnut,14,Ring(.034f,0),Ring(.026f,.027f),Ring(.029f,.056f),
                Ring(.043f,.075f),Ring(.052f,.103f),Ring(.051f,.124f),Ring(.040f,.143f),Ring(.017f,.15f));
            Box(grip,"印章朝向牌",V(0,.038f,-.057f),V(.071f,.019f,.003f),Brass);
            return grip;
        }

        static Transform Envelope(Transform p)
        {
            Box(p,"退件信封",V(0,.009f,0),V(.47f,.017f,.271f),0xD6B282u);
            var flap=Anchor(p,"封舌",V(0,.018f,0));
            Patch(flap,"信封压口",0xE9C99Cu,V(-.225f,.002f,.126f),V(.225f,.002f,.126f),V(0,.002f,-.049f));
            Seam(flap,"左折迹",V(-.224f,.005f,.125f),V(0,.005f,-.050f),.0026f,0xB68F66u);
            Seam(flap,"右折迹",V(.224f,.005f,.125f),V(0,.005f,-.050f),.0026f,0xB68F66u);
            Turn(flap,"封蜡",V(0,.005f,-.030f),Oxide,11,Ring(.031f,0),Ring(.034f,.005f),Ring(.029f,.010f));
            Turn(flap,"封蜡浅印",V(0,.016f,-.03f),0xB4684Fu,12,Ring(.020f,0),Ring(.017f,.002f));
            Box(flap,"邮票齿边",V(.164f,.004f,.088f),V(.067f,.004f,.057f),Paper);
            Box(flap,"邮票框",V(.164f,.008f,.088f),V(.052f,.003f,.043f),Jade);
            return flap;
        }

        static Transform Ledger(Transform p)
        {
            Box(p,"账簿底",V(0,.014f,0),V(.424f,.027f,.335f),0x3B554Eu);
            for(int i=0;i<3;i++)Box(p,"账页叠",V(.004f,.029f+i*.011f,-.001f),V(.398f,.011f,.310f),i==1?0xCFB98Eu:Paper);
            for(int i=0;i<3;i++)Box(p,"侧页标签",V(.205f,.036f+i*.004f,.09f-i*.067f),V(.040f,.007f,.044f),i==0?Oxide:i==1?Brass:Jade);
            var cover=Anchor(p,"登记簿封面",V(0,.062f,0));
            Box(cover,"皮面",V(0,.008f,0),V(.426f,.016f,.337f),0x456456u);
            Box(cover,"书脊",V(-.187f,.016f,0),V(.043f,.018f,.340f),0x705144u);
            for(int z=-1;z<=1;z+=2)Box(cover,"书脊金环",V(-.185f,.027f,z*.114f),V(.045f,.003f,.008f),Brass);
            Box(cover,"封面框",V(.012f,.017f,.019f),V(.192f,.003f,.099f),Brass);
            Box(cover,"账簿铭牌",V(.012f,.021f,.019f),V(.181f,.003f,.088f),0x3D5A50u);
            Box(cover,"账簿金线",V(.012f,.024f,.021f),V(.095f,.002f,.008f),Ivory);
            Box(cover,"书签带",V(.102f,-.019f,-.169f),V(.023f,.008f,.055f),Oxide);
            return cover;
        }

        static Transform Printer(Transform p)
        {
            Box(p,"收据机底座",V(0,.019f,0),V(.390f,.038f,.319f),Black);
            Box(p,"收据机铸壳",V(0,.073f,.019f),V(.383f,.096f,.277f),0xAAA88Eu);
            Box(p,"上盖",V(0,.127f,.033f),V(.361f,.021f,.248f),0xC1BDA0u);
            Box(p,"墨带罩",V(0,.149f,-.007f),V(.281f,.034f,.067f),Ink);
            for(int i=-1;i<=1;i+=2){
                Box(p,"纸卷架",V(i*.154f,.180f,.086f),V(.021f,.127f,.063f),Ink);
                Seam(p,"轴帽",V(i*.153f,.217f,.083f),V(i*.178f,.217f,.083f),.022f,Brass);
            }
            Seam(p,"凭条纸卷",V(-.139f,.217f,.083f),V(.139f,.217f,.083f),.060f,Paper);
            Seam(p,"压纸滚筒",V(-.144f,.151f,-.046f),V(.144f,.151f,-.046f),.016f,Black);
            var slip=Anchor(p,"走纸",V(0,.151f,-.050f));
            var bent=Anchor(slip,"热敏纸舌",Vector3.zero);
            bent.localRotation=Quaternion.Euler(-15f,0,0);
            Box(bent,"新打凭条",V(0,0,-.09f),V(.221f,.005f,.18f),Paper);
            Lines(bent,V(-.077f,.004f,-.051f),new[]{.132f,.084f,.103f,.142f,.068f},.018f);
            for(int i=0;i<9;i++)Box(bent,"断纸孔",V(-.090f+i*.023f,.004f,-.162f),V(.010f,.0018f,.0028f),0xAE9D79u);
            Box(p,"铭牌",V(0,.076f,-.121f),V(.105f,.033f,.004f),Brass);
            Ball(p,"送纸开关",V(.148f,.144f,-.031f),V(.035f,.019f,.032f),Oxide);
            return slip;
        }

        static Transform Bell(Transform p)
        {
            Turn(p,"响铃底座",Vector3.zero,Walnut,18,Ring(.091f,0),Ring(.105f,.012f),Ring(.105f,.024f),Ring(.095f,.037f));
            Turn(p,"响铃铜壳",V(0,.035f,0),Brass,20,Ring(.092f,0),Ring(.094f,.012f),Ring(.088f,.033f),
                Ring(.075f,.059f),Ring(.053f,.079f),Ring(.023f,.091f));
            var button=Anchor(p,"铃钮",V(0,.122f,0));
            Turn(button,"敲击推杆",Vector3.zero,DarkBrass,12,Ring(.010f,0),Ring(.010f,.035f));
            Turn(button,"呼叫钮",V(0,.032f,0),Brass,14,Ring(.027f,0),Ring(.031f,.008f),Ring(.027f,.016f));
            return button;
        }

        static Transform Typewriter(Transform p)
        {
            Box(p,"打字机械底座",V(0,.024f,0),V(.64f,.047f,.431f),Black);
            Box(p,"搪瓷机壳",V(0,.082f,.057f),V(.59f,.105f,.275f),Jade);
            var board=Anchor(p,"键盘床",V(0,.071f,-.098f));
            board.localRotation=Quaternion.Euler(-13,0,0);
            Box(board,"键床",Vector3.zero,V(.554f,.031f,.206f),Ink);
            for(int row=0;row<3;row++)for(int i=0;i<9;i++)
            {
                var at=V((i-4)*.049f+(row%2)*.014f,.019f,.065f-row*.053f);
                Turn(board,"键帽铜圈",at,Brass,10,Ring(.019f,0),Ring(.020f,.017f));
                Turn(board,"圆键帽",at+Vector3.up*.017f,Black,10,Ring(.016f,0),Ring(.016f,.005f));
            }
            Box(board,"空格键",V(0,.022f,-.100f),V(.230f,.026f,.027f),Black);
            for(int s=-1;s<=1;s+=2){
                Box(p,"字辊支架",V(s*.235f,.162f,.119f),V(.040f,.110f,.080f),Jade);
                Seam(p,"字辊钮",V(s*.228f,.197f,.121f),V(s*.299f,.197f,.121f),.036f,Black);
            }
            var carriage=Anchor(p,"横移字车",V(0,.195f,.120f));
            Seam(carriage,"字辊",V(-.231f,0,0),V(.231f,0,0),.034f,Black);
            var paper=Anchor(carriage,"稿纸",V(0,0,.015f));paper.localRotation=Quaternion.Euler(-10,0,0);
            Box(paper,"打字纸",V(0,.115f,0),V(.341f,.230f,.005f),Paper);
            for(int i=0;i<4;i++)Box(paper,"打字稿行",V(-.021f,.167f-i*.019f,-.004f),V(.20f-i*.022f,.004f,.002f),Ink);
            Seam(carriage,"回车杆",V(-.220f,.037f,0),V(-.287f,.055f,-.075f),.009f,Brass);
            return carriage;
        }

        static Transform Lamp(Transform p)
        {
            Turn(p,"台灯台座",Vector3.zero,DarkBrass,20,Ring(.129f,0),Ring(.142f,.016f),Ring(.13f,.040f),Ring(.073f,.055f));
            Seam(p,"灯柱",V(0,.045f,0),V(0,.462f,0),.014f,Brass);
            Seam(p,"灯臂",V(0,.460f,0),V(0,.506f,-.121f),.012f,Brass);
            var shade=Anchor(p,"翠绿灯罩",V(0,.474f,-.124f));
            Ball(shade,"乳白灯芯",V(0,-.037f,0),V(.274f,.079f,.129f),0xF4D69Bu);
            Box(shade,"珐琅外罩",V(0,.008f,0),V(.367f,.094f,.169f),Jade);
            Seam(p,"拉绳",V(.125f,.441f,-.08f),V(.125f,.315f,-.08f),.0035f,Brass);
            Ball(p,"拉绳珠",V(.125f,.303f,-.08f),Vector3.one*.025f,DarkBrass);
            return null;
        }
        static void Lines(Transform p,Vector3 start,float[] widths,float spacing)
        {
            for(int i=0;i<widths.Length;i++)Box(p,"印刷细线",start+V(widths[i]*.5f,0,-spacing*i),V(widths[i],.0016f,.003f),Ink);
        }
    }

    internal sealed class CastPropPress : MonoBehaviour
    {
        Transform motion;
        Vector3 rest;Quaternion rotation;
        string kind;float start=-10;
        internal void Setup(string name,Transform target)
        {
            motion=target;kind=name;
            if(target!=null){rest=target.localPosition;rotation=target.localRotation;}
        }
        public void Pulse(){start=Time.unscaledTime;}
        void OnMouseDown(){Pulse();}
        void Update()
        {
            if(motion==null||start<0)return;
            float t=Mathf.Clamp01((Time.unscaledTime-start)/.46f);
            float impulse=Mathf.Sin(t*Mathf.PI);
            Vector3 offset=Vector3.zero;float roll=0;
            switch(kind)
            {
                case "bell":offset.y=-.022f*impulse;break;
                case "stamp":offset.y=.062f*impulse;break;
                case "phone":offset.y=.042f*impulse;roll=impulse*4f;break;
                case "ticket":case "printer":offset.z=-.026f*impulse;offset.y=-.006f*impulse;break;
                case "typewriter":offset.x=.020f*impulse;break;
                default:offset.y=.013f*impulse;roll=impulse*1.4f;break;
            }
            motion.localPosition=rest+offset;motion.localRotation=rotation*Quaternion.Euler(0,0,roll);
            if(t==1){start=-10;motion.localPosition=rest;motion.localRotation=rotation;}
        }
    }

    /// <summary>One render pass per palette material for every rigid assembly.</summary>
    internal sealed class CastBatch : MonoBehaviour
    {
        readonly List<Mesh> generated=new List<Mesh>();
        internal static void Combine(Transform root,params Transform[] moving)
        {
            var groups=new Dictionary<Material,List<CombineInstance>>();
            var filters=root.GetComponentsInChildren<MeshFilter>(true);
            foreach(var f in filters)
            {
                bool skip=Array.Exists(moving,t=>t!=null&&(f.transform==t||f.transform.IsChildOf(t)));
                if(skip)continue;
                var render=f.GetComponent<MeshRenderer>();
                if(render==null||!render.enabled)continue;
                var material=render.sharedMaterial;
                if(!groups.TryGetValue(material,out var group)){group=new List<CombineInstance>();groups[material]=group;}
                group.Add(new CombineInstance{mesh=f.sharedMesh,transform=root.worldToLocalMatrix*f.transform.localToWorldMatrix});
                render.enabled=false;
            }
            var owner=root.gameObject.AddComponent<CastBatch>();
            foreach(var pair in groups)
            {
                var t=Anchor(root,pair.Key.name,Vector3.zero);
                var mesh=new Mesh{name="合并 · "+pair.Key.name};
                int count=0;foreach(var c in pair.Value)count+=c.mesh.vertexCount;
                if(count>65535)mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
                mesh.CombineMeshes(pair.Value.ToArray(),true,true);
                t.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
                t.gameObject.AddComponent<MeshRenderer>().sharedMaterial=pair.Key;
                owner.generated.Add(mesh);
            }
        }
        void OnDestroy()
        {
            foreach(var mesh in generated)if(mesh!=null)Destroy(mesh);
        }
    }
}
