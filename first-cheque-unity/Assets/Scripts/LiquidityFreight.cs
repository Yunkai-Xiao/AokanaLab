using System;
using System.Collections;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        Transform freightTruck,freightGhost;
        string freightHand="";
        bool confirmShortLoad;
        static readonly string[] FreightParts={"H2","H7"};
        static readonly string[] FreightBays={"loadBay1","loadBay2"};
        string BayName(int n)=>n==0?"头批":"第二批";

        void LiquidityLoad()
        {
            if(S.liquidity==null || S.liquidity.stage!=1){Goto("liquidity");return;}
            freightHand="";confirmShortLoad=false;
            DrawFreight("料架上两种滤芯外壳一样，卡口不同。先看随车封样，再给每一批配货。");
        }

        void DrawFreight(string line)
        {
            Prepare("yard","yard",null);
            var q=S.liquidity;
            freightTruck=CastShape.Anchor(playerObjects,"东岭线路平板车",new Vector3(.40f,0,-.25f));
            FreightChassis(freightTruck);
            for(int i=0;i<q.lots;i++){
                int n=i;
                Transform bay=FreightHotspot(freightTruck,FreightBays[i],BayName(i)+"货位",new Vector3(-.66f+1.09f*i,1.02f,0),
                    new Vector3(.98f,.60f,1.05f),()=>FreightTap(FreightBays[n]));
                Chunk(bay,"地台上的黄线",0,-.22f,0,1.02f,.035f,1.02f,0xD3AE55);
                Chunk(bay,"货位凹槽",0,-.196f,0,.94f,.025f,.95f,0x536260);
                string part=q.cargo[i];
                if(!string.IsNullOrEmpty(part))FreightCarton(bay,part);
                YardTag(bay,BayName(i)+"  "+(string.IsNullOrEmpty(part)?"空位":part),0,-.13f,-.56f,1.03f,.23f,
                    freightHand==FreightBays[i]?0x9F6236u:0x315A55u);
            }
            for(int i=0;i<FreightParts.Length;i++){
                string part=FreightParts[i],key="load"+part;
                var rack=FreightHotspot(playerObjects,key,"备料架 "+part,new Vector3(-2.57f+i*1.13f,.98f,.51f),
                    new Vector3(1.07f,.87f,.88f),()=>FreightTap(key));
                Chunk(rack,"叉车托盘",0,-.33f,0,1.03f,.12f,.86f,0x9B7855);
                FreightCartridges(rack,part);
                YardTag(rack,part+"  料架",0,-.09f,-.47f,1f,.25f,freightHand==key?0xA5612Cu:0x3F5556u);
            }
            FreightSign("loadSample","翻看随车封样",new Vector3(-1.96f,2.03f,1.55f),1.47f,()=>{
                var r=Liquidity.Inspect(S,"sample");Save();DrawFreight(r.message);
            });
            FreightSign("loadDepart",confirmShortLoad?"确认按现状发车":"鸣笛发车",new Vector3(1.72f,2.13f,.98f),1.51f,DepartFreight);
            FreightSign("loadBack","先停在这里",new Vector3(.12f,2.28f,1.66f),1.35f,()=>Goto("final"));
            Say("装车员",line);
        }

        Transform FreightHotspot(Transform parent,string key,string label,Vector3 at,Vector3 size,Action action)
        {
            var t=CastShape.Anchor(parent,label,at);
            t.gameObject.AddComponent<BoxCollider>().size=size;
            Physical.Hit(t.gameObject,key,label,action);return t;
        }
        void FreightSign(string key,string label,Vector3 at,float width,Action action)
        {
            var t=FreightHotspot(playerObjects,key,label,at,new Vector3(width,.42f,.25f),action);
            Chunk(t,"立柱",0,-.76f,.06f,.06f,1.44f,.06f,0x59675D);
            LessonSign(t,label,Vector3.zero,width,.33f,key=="loadDepart"?0xA4603Au:0x435E59u);
        }
        static void FreightCartridges(Transform holder,string part)
        {
            for(int i=0;i<2;i++){
                float x=.47f*i-.235f;
                CastShape.Turn(holder,"滤芯筒身",new Vector3(x,-.28f,0),0xD2D4BD,12,
                    new Vector2(.14f,0),new Vector2(.18f,.08f),new Vector2(.18f,.45f),new Vector2(.15f,.50f));
                CastShape.Turn(holder,"接口圈",new Vector3(x,.20f,0),0x54726C,12,
                    new Vector2(.15f,0),new Vector2(.151f,.075f),new Vector2(.12f,.096f));
                int ribs=part=="H2"?2:1;
                for(int n=0;n<ribs;n++){
                    var rib=CastShape.Anchor(holder,"定位卡爪",new Vector3(x,.27f,0));
                    rib.localRotation=Quaternion.Euler(0,n*360f/ribs,0);
                    Chunk(rib,"卡口",0,.055f,-.095f,part=="H2"?.075f:.15f,.13f,.07f,0xB38852);
                }
            }
        }
        static void FreightCarton(Transform bay,string part)
        {
            Chunk(bay,"打托封箱",0,.048f,0,.80f,.49f,.67f,0xB18B5E);
            Chunk(bay,"打包带",- .18f,.048f,-.005f,.055f,.506f,.685f,0xD3C997);
            Chunk(bay,"打包带",.18f,.048f,-.005f,.055f,.506f,.685f,0xD3C997);
            YardTag(bay,part,0,.13f,-.35f,.39f,.20f,0x465C58);
        }
        static void FreightChassis(Transform t)
        {
            Chunk(t,"纵梁",.48f,.46f,0,3.38f,.20f,1.02f,0x3B484C);
            Chunk(t,"平板货台",0,.71f,0,2.37f,.15f,1.19f,0x70817B);
            Chunk(t,"尾端栏板",-1.14f,.91f,0,.08f,.40f,1.23f,0x44726A);
            Chunk(t,"驾驶室",1.55f,1.06f,0,.79f,.88f,1.17f,0x558A87);
            Chunk(t,"驾驶室顶",1.53f,1.52f,0,.91f,.09f,1.22f,0xDACDA1);
            Chunk(t,"驾驶室侧窗",1.55f,1.24f,-.590f,.59f,.34f,.03f,0x354F59);
            Chunk(t,"车门拉手",1.34f,1f,-.61f,.14f,.043f,.035f,0xDCC795);
            Chunk(t,"前保险杠",1.98f,.64f,0,.11f,.14f,1.19f,0xD6C9A6);
            foreach(float x in new[]{-.74f,1.52f})foreach(float z in new[]{-.55f,.55f}){
                CastShape.Ball(t,"轮胎",new Vector3(x,.38f,z),new Vector3(.66f,.66f,.20f),0x303D3E);
                CastShape.Ball(t,"轮毂",new Vector3(x,.38f,z*1.16f),new Vector3(.33f,.33f,.075f),0x87948C);
            }
        }

        static string RackPart(string key)=>key=="loadH2"?"H2":key=="loadH7"?"H7":null;
        void FreightTap(string key)
        {
            if(freightHand!="" && FreightDrop(freightHand,key))return;
            int bay=Array.IndexOf(FreightBays,key);
            if(bay>=0 && string.IsNullOrEmpty(S.liquidity.cargo[bay])){
                freightHand="";DrawFreight("这个货位还空着。先拿料架上的滤芯，再点货位。");return;
            }
            freightHand=key;confirmShortLoad=false;
            DrawFreight(bay>=0?"要卸这批货，点料架放回。":"手上是 "+RackPart(key)+"。点车上要配货的批位。");
        }
        internal bool FreightDrop(string source,string target)
        {
            if(Mode!="liquidityLoad" || sealing || S.liquidity?.stage!=1 || source==target)return false;
            int dest=Array.IndexOf(FreightBays,target),from=Array.IndexOf(FreightBays,source);
            string part=RackPart(source);
            bool remove=from>=0 && RackPart(target)!=null;
            if(!remove && (part==null || dest<0))return false;
            if(remove && S.liquidity.cargo[from]!=RackPart(target)){
                DrawFreight("把这箱放回同型号的料架，或者直接拿另一种滤芯换上。");return true;
            }
            var r=Liquidity.Load(S,remove?from:dest,remove?"":part);
            if(r.ok){freightHand="";confirmShortLoad=false;Save();}
            DrawFreight(r.message);return true;
        }
        internal void FreightCarry(string key,Vector2 at)
        {
            if(sealing)return;
            string part=RackPart(key);int bay=Array.IndexOf(FreightBays,key);
            if(part==null && bay>=0 && bay<S.liquidity.lots)part=S.liquidity.cargo[bay];
            if(string.IsNullOrEmpty(part))return;
            if(!freightGhost){
                freightGhost=CastShape.Anchor(playerObjects,"正在搬运的滤芯",Vector3.zero);
                FreightCartridges(freightGhost,part);freightGhost.localScale=Vector3.one*.86f;
            }
            var ray=eye.ScreenPointToRay(at);
            var plane=new Plane(eye.transform.forward,playerObjects.position+Vector3.up*1.2f);
            if(plane.Raycast(ray,out float distance))freightGhost.position=ray.GetPoint(distance)-eye.transform.forward*.12f;
        }
        internal void FreightRelease(){
            if(freightGhost){freightGhost.gameObject.SetActive(false);Destroy(freightGhost.gameObject);freightGhost=null;}
        }

        void DepartFreight()
        {
            if(sealing)return;
            var q=S.liquidity;
            bool empty=false;
            for(int i=0;i<q.lots;i++)empty|=string.IsNullOrEmpty(q.cargo[i]);
            if(empty && !confirmShortLoad){
                confirmShortLoad=true;
                DrawFreight("车上还有空位。现在走，没装的批次只能按备料折价。还可以补装，或再按一次发车。");return;
            }
            var result=Liquidity.Deliver(S);
            if(!result.ok){Notice(result.message);return;}
            Save();sealing=true;Chime();StartCoroutine(SendFreight());
        }
        IEnumerator SendFreight()
        {
            var truck=freightTruck;var origin=truck.localPosition;
            float t=0;
            while(t<1.55f){
                t+=Time.unscaledDeltaTime;truck.localPosition=origin+Vector3.right*(t*t*2.8f);
                yield return null;
            }
            sealing=false;Goto("liquidity");
        }
    }
}
