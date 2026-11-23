using System;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        const uint SupplySteel=0x54716E, SupplyWood=0x9E7850, SupplyCard=0xD2BC91;
        Transform SupplyTool(string key,string label,float x,float y,float z,float w,float h,float d,Action act){
            var t=YardToolRoot(key,label,new Vector3(x,y,z),new Vector3(w,h,d),act);
            t.GetComponent<BoxCollider>().center=new Vector3(0,h*.36f,-.035f);
            return t;
        }
        void SupplyTable(){
            Chunk(yardScene,"修配台钢架",0,.82f,-.55f,5.92f,.21f,2.71f,0x3E5250);
            for(int i=0;i<8;i++)Chunk(yardScene,"榉木拼板",0,.952f,-1.73f+i*.34f,5.98f,.085f,.335f,i%3==0?0x987A56u:0x9E805Du);
            foreach(float x in new[]{-2.72f,2.72f})foreach(float z in new[]{.51f,-1.68f})
                Chunk(yardScene,"台脚",x,.42f,z,.13f,.84f,.14f,SupplySteel);
        }
        void SupplyEvidence(){
            var q=S.liquidity;
            var po=SupplyTool("liqOrder","翻采购联",-2.04f,1.05f,.30f,1.55f,.85f,1.00f,()=>SupplyRead("order"));
            var board=CastShape.Anchor(po,"翻开的采购夹",new Vector3(0,.28f,0));board.localRotation=Quaternion.Euler(49,-8,0);
            Chunk(board,"纤维夹板",0,0,0,1.33f,.84f,.06f,0x72573Du);
            Chunk(board,"采购单",0,0,-.037f,1.18f,.73f,.02f,0xDDCEAD);
            Chunk(board,"上夹",0,.33f,-.082f,.46f,.07f,.06f,SupplySteel);
            Physical.Label(board,"PO-028",new Vector3(0,.15f,-.071f),.18f,Ink,false);
            if(q.readOrder)Physical.Label(board,"收至 "+Liquidity.Deadline(S),new Vector3(0,-.105f,-.08f),.19f,Ink,false);
            else for(int i=0;i<3;i++)Chunk(board,"复写行",0,-.02f-i*.078f,-.057f,.77f-i*.11f,.014f,.012f,0x978F77);
            YardTag(po,"翻采购联",0,.045f,-.48f,1.30f,.23f);
            var line=SupplyTool("liqBench","核排线时间",-.02f,1.05f,.30f,1.78f,.92f,1.00f,()=>SupplyRead("bench"));
            var rack=CastShape.Anchor(line,"工单挂轨",new Vector3(0,.34f,.09f));
            rack.localRotation=Quaternion.Euler(31,0,0);Chunk(rack,"搪瓷排程板",0,0,0,1.60f,.77f,.09f,0x566F70);
            string[] days={"04","05","06","07"};
            for(int i=0;i<4;i++){
                float x=(i-1.5f)*.376f;
                Chunk(rack,"工票",x,.025f,-.068f,.34f,.52f,.04f,i==2?0x97BB9Du:0xC9A57Fu);
                Chunk(rack,"票钩",x,.275f,-.10f,.10f,.06f,.08f,0x534B42);
                Physical.Label(rack,days[i],new Vector3(x,.105f,-.104f),.16f,Ink,false);
                if(q.readBench)Physical.Label(rack,i==2?"出库":i==3?"待排":"占线",new Vector3(x,-.095f,-.110f),.138f,Ink,false);
            }
            if(q.readOrder && q.readBench){
                int cut=Liquidity.Deadline(S)=="05/05"?1:3;
                float x=(cut-1.5f)*.376f;
                Chunk(rack,"采购联截止夹",x,-.205f,-.139f,.365f,.146f,.035f,0x985638);
                Physical.Label(rack,"截单",new Vector3(x,-.202f,-.163f),.115f,Cream,false);
            }
            YardTag(line,"核排线时间",0,.04f,-.48f,1.40f,.23f);
            var sample=SupplyTool("liqSample","翻看滤芯封样",2.00f,1.04f,.27f,1.42f,1.04f,.94f,()=>SupplyRead("sample"));
            Chunk(sample,"验样台",0,.04f,0,1.20f,.09f,.77f,0x657E7A);
            foreach(float x in new[]{-.38f,.38f})Chunk(sample,"验样架",x,.27f,.08f,.10f,.45f,.21f,SupplySteel);
            var filter=CastShape.Anchor(sample,"封样转轴",new Vector3(0,.50f,.01f));
            filter.localRotation=Quaternion.Euler(q.readSample?-71f:-8f,0,16f);
            SupplyFilter(filter,q.readSample?Liquidity.Sample(S):"");
            YardTag(sample,q.readSample?"封样　"+Liquidity.Sample(S):"翻滤芯封样",0,.03f,-.46f,1.35f,.23f);
        }
        static void SupplyFilter(Transform p,string type){
            CastShape.Turn(p,"滤筒",Vector3.zero,0xD5CEAB,20,new Vector2(.19f,-.40f),new Vector2(.205f,-.32f),new Vector2(.205f,.28f),new Vector2(.17f,.37f));
            for(int i=0;i<16;i++){
                float a=i*Mathf.PI/8;float x=.204f*Mathf.Sin(a),z=.204f*Mathf.Cos(a);
                var rib=CastShape.Box(p,"滤纸折纹",new Vector3(x,-.01f,z),new Vector3(.013f,.52f,.018f),0xABAC8C);
                rib.localRotation=Quaternion.Euler(0,a*Mathf.Rad2Deg,0);
            }
            foreach(float y in new[]{-.36f,.31f})CastShape.Turn(p,"滤筒端盖",new Vector3(0,y,0),0x395956,22,new Vector2(.22f,-.041f),new Vector2(.22f,.041f));
            if(type.Length>0){
                int count=type=="H2"?2:1;
                for(int n=0;n<count;n++)CastShape.Turn(p,"接头定位肋",new Vector3(0,.397f+n*.040f,0),0xB58B58,20,
                    new Vector2(.114f,-.020f),new Vector2(.114f,count==1?.049f:.010f));
            }
        }
        static void SupplyTicket(Transform p,int lots,bool inTray){
            for(int i=0;i<lots;i++){
                float x=lots==1?0:(i==0?-.16f:.16f);
                var stack=CastShape.Anchor(p,"排线批签",new Vector3(x,.11f+i*.039f,.02f));
                stack.localRotation=Quaternion.Euler(0,i==0?-7:8,0);
                Chunk(stack,"厂用批签",0,0,0,.70f,.05f,.46f,SupplyCard);
                Chunk(stack,"黄铜扣",-.24f,.035f,.12f,.074f,.022f,.074f,0xBC9C65);
                Physical.Label(stack,"1,000",new Vector3(.052f,.032f,0),.15f,Ink);
            }
            YardTag(p,inTray?"已排 "+lots+" 批":lots==1?"取一批":"取两批",0,.025f,inTray?-.335f:-.34f,inTray?1.24f:.92f,.22f,inTray?0x425D54u:0x665B49u);
        }
        static void SupplyStamp(Transform p,string caption,uint color){
            Chunk(p,"印台",0,.09f,0,.87f,.14f,.52f,0x3A504C);
            CastShape.Turn(p,"印章柄",new Vector3(0,.15f,0),color,14,new Vector2(.18f,0),new Vector2(.16f,.07f),new Vector2(.074f,.15f),new Vector2(.095f,.25f),new Vector2(.14f,.28f),new Vector2(.13f,.33f));
            YardTag(p,caption,0,.045f,-.34f,1.04f,.22f,0x79563D);
        }
        void SupplyBidWindow(LiquidityPosition position,LiquidityBid terms){
            var clerk=RoomCast.Student(yardScene,position.id=="night"?2:position.id=="clear"?1:4,
                terms.buyer+"的经办人",new Vector3(1.63f,0,1.52f),0,true);
            clerk.transform.localRotation=Quaternion.Euler(0,-14,0);
            var plate=CastShape.Anchor(yardScene,"接手人的现款收购牌",new Vector3(-.30f,1.98f,1.35f));
            plate.localRotation=Quaternion.Euler(17,0,0);
            Chunk(plate,"收购牌橡木框",0,0,0,2.91f,.85f,.09f,0x8C7958);
            Chunk(plate,"收购牌搪瓷面",0,0,-.056f,2.80f,.75f,.035f,0x415550);
            Physical.Label(plate,terms.buyer,new Vector3(0,.235f,-.087f),.169f,Cream,false);
            Physical.Label(plate,"每 0.1%  出 "+terms.unitYuan.ToString("N0")+" 元",new Vector3(0,0,-.089f),.152f,Cream,false);
            Physical.Label(plate,"余 "+Liquidity.Money(terms.remainingBudgetYuan)+"　可接 "+Liquidity.Share(terms.remainingUnits),new Vector3(0,-.219f,-.089f),.146f,Cream,false);
            foreach(float x in new[]{-1.13f,1.13f})CastShape.Seam(plate,"吊牌钢丝",new Vector3(x,.40f,.02f),new Vector3(x,.91f,.16f),.009f,0x66776B);
        }
        static void SupplyCert(Transform p,string name,string fraction,bool selected){
            var cert=CastShape.Anchor(p,"纸面股权凭证",new Vector3(0,.28f,0));cert.localRotation=Quaternion.Euler(42,-5,0);
            Chunk(cert,"证书封皮",0,0,0,1.30f,.70f,.055f,selected?0x7D5D36u:0x5A6658u);
            Chunk(cert,"棉纸内页",0,0,-.036f,1.19f,.60f,.02f,0xCEC5A5);
            Physical.Label(cert,name,new Vector3(0,.12f,-.057f),.15f,Ink,false);
            Physical.Label(cert,fraction,new Vector3(0,-.114f,-.060f),.16f,Ink,false);
            Chunk(cert,"骑缝章",.47f,-.19f,-.063f,.095f,.086f,.012f,0x995F4F);
        }
        static void SupplyLever(Transform p,string caption,uint col){
            Chunk(p,"底座",0,.065f,0,.83f,.13f,.47f,SupplySteel);
            var lever=CastShape.Box(p,"拨杆",new Vector3(0,.21f,.02f),new Vector3(.062f,.27f,.066f),0xA8A797);
            lever.localRotation=Quaternion.Euler(-19,0,0);
            Chunk(p,"胶木握把",0,.331f,-.019f,.24f,.10f,.11f,col);
            YardTag(p,caption,0,.026f,-.319f,1.01f,.22f);
        }
        static void SupplyEnvelope(Transform p,string caption,float scale=1f){
            var pad=CastShape.Anchor(p,"单据封套",new Vector3(0,.09f,.07f));pad.localScale=Vector3.one*scale;
            Chunk(pad,"封套",0,0,0,1.02f,.07f,.68f,SupplyCard);
            foreach(float side in new[]{-.45f,.45f})CastShape.Seam(pad,"信封折口",new Vector3(side,.042f,.25f),new Vector3(0,.043f,-.014f),.009f,0x8B795F);
            YardTag(p,caption,0,.025f,-.32f,scale*1.12f,.23f);
        }
        void SupplyLandedStock(){
            var q=S.liquidity;
            for(int side=0;side<2;side++){
                float x=side==0?-1.36f:1.30f;
                var dock=CastShape.Anchor(yardScene,side==0?"东岭签收区":"备件回收区",new Vector3(x,1.015f,.10f));
                Chunk(dock,"货架底板",0,.045f,0,2.06f,.085f,.98f,side==0?0x54766Du:0x7C6652u);
                foreach(float wx in new[]{-.95f,.95f})foreach(float wz in new[]{-.36f,.36f})Chunk(dock,"货架立柱",wx,.33f,wz,.060f,.59f,.060f,0x586C65);
                Chunk(dock,"后横梁",0,.53f,.36f,1.92f,.065f,.069f,0x6C776A);
                YardTag(dock,side==0?"东岭仓 · 验收":"备件架 · 退货",0,.04f,-.56f,1.79f,.25f);
            }
            int okIndex=0,rejectIndex=0;
            for(int i=0;i<q.receipts.Length;i++){
                int index=i;bool accepted=Liquidity.LotAccepted(S,i);
                int pos=accepted?okIndex++:rejectIndex++;float x=(accepted?-1.36f:1.30f)+(pos==0?-.46f:.46f);
                string part=q.cargo[i];bool empty=String.IsNullOrEmpty(part);
                string title="第"+(i+1)+"批　"+(empty?"空位":part);
                var carton=SupplyTool("liqReceipt"+i,title,x,1.12f,.02f,.85f,.66f,.83f,()=>SupplyDraw(q.receipts[index]));
                carton.name=(accepted?"东岭签收区/第":"备件回收区/第")+(i+1)+"批/"+(empty?"空位":part);
                if(!empty){
                    Chunk(carton,"滤芯装运箱",0,.23f,.04f,.78f,.43f,.62f,accepted?0xAC9368u:0xA48667u);
                    foreach(float strap in new[]{-.237f,.237f}){
                        Chunk(carton,"塑钢带",strap,.447f,.04f,.048f,.013f,.60f,0x47615D);
                        Chunk(carton,"正面捆带",strap,.23f,-.28f,.048f,.43f,.013f,0x47615D);
                    }
                }else Chunk(carton,"空箱登记夹",0,.07f,.02f,.67f,.06f,.45f,0xAB9D7F);
                YardTag(carton,title,0,empty?.067f:.246f,-.304f,.77f,.17f,accepted?0x456758u:0x805C43u);
            }
        }
    }
}
