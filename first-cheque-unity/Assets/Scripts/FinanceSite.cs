using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        void PlaceFundedOrders()
        {
            if(!Financing.Active(S))return;
            var order=Financing.Order(S,C.id);
            if(order==null || order.booked<=0)return;
            var props=ShowFundedGoods(order,.84f);
            Physical.Hit(props,"fundedOrders","查看追加的"+OrderGoodsName+"（"+order.booked+OrderUnit+"）",()=>Goto("fundedOrders"));
        }

        string OrderGoodsName=>C.id=="clear"?"经销商备货":C.id=="class"?"实训工位":"门店接入套件";
        string OrderUnit=>C.id=="clear"?"批":"组";

        string OrderReceiptText(string id)
        {
            if(!Financing.Active(S))return null;
            var deal=Fund.Deal(S,id);
            var order=Financing.Order(S,id,deal.exit?.choice=="hold");
            if(order==null || order.booked==0)return null;
            if(deal.exit!=null)return (deal.exit.choice=="sell"?"已计入卖股实收。":"已计入所持股份的估值。")+"\n"+order.summary;
            var held=Financing.Order(S,id,true);
            return "现在卖出，追加订单可收"+Money(order.value)+"元；留下股份，这部分估值"+Money(held.value)+"元。\n"+order.summary;
        }

        void OpenFundedOrders()
        {
            if(!Financing.Active(S) || D.status!="owned"){Goto("site");return;}
            var order=Financing.Order(S,C.id);
            if(order==null || order.booked==0){Goto("site");return;}
            Prepare(C.id,"counter",null);
            ShowFundedGoods(order,1f);
            string delivery=order.minDeliverable==order.maxDeliverable?"眼下能交"+order.minDeliverable+OrderUnit+"。":
                "眼下能交"+order.minDeliverable+"到"+order.maxDeliverable+OrderUnit+"。";
            Say(OrderGoodsName,"签下"+order.booked+OrderUnit+"，预付"+Money(order.advance)+"元。"+(order.verified?delivery:"")+"\n"+order.reason);
            if(C.id=="clear"){
                Reply("factoryTest",S.batchReading==0?"去试水台测原批留样　1天":"用原批留样再测一次　不另占工作日",()=>Goto("factoryTest"));
                GrowthChoice(C.growth.First(job=>job.id=="supplier"));
                ReworkChoice();
            }else if(C.id=="class"){
                YardChoice();
            }else if(NightNegotiation.BuyerWeek(S)){
                GrowthChoice(C.growth.First(job=>job.id=="intro"));
            }else ProductChoice();
            Reply("back","回公司现场",()=>Goto("site"));
        }

        void TestFactorySample()
        {
            if(C.id!="clear" || !Financing.Active(S) || D.status!="owned"){Goto("site");return;}
            Prepare(C.id,"bench",null);
            bench=BenchPlay.Open(playerObjects,C.id,null,null,null,()=>Goto("fundedOrders"),null,ShiftLayout(false));
            bench.StartLeakTest(ClearBatch.TakeKit(S),sample=>{
                var result=ClearBatch.Record(S,sample);
                if(!result.ok){Notice(result.message);return;}
                Goto("fundedOrders");Notice(result.message);
            });
            Say("澄芯 · 首批锁扣留样","");
        }

        GameObject ShowFundedGoods(FinanceOrder order,float size)
        {
            var goods=new GameObject(OrderGoodsName);
            var t=goods.transform;t.SetParent(playerObjects,false);
            t.localPosition=new Vector3(0,1.28f,.28f);t.localScale=Vector3.one*size;
            int columns=Mathf.Min(4,order.booked);
            for(int i=0;i<order.booked;i++){
                var piece=new GameObject(OrderGoodsName+" "+(i+1)).transform;piece.SetParent(t,false);
                piece.localPosition=new Vector3((i%columns-(columns-1)*.5f)*.79f,0,(i/columns-.35f)*.69f);
                bool ready=i<order.minDeliverable,waiting=i>=order.maxDeliverable;
                if(C.id=="clear"){
                    Block(piece,"瓦楞外箱",0,.24f,0,.71f,.48f,.54f,"#AD8154");
                    Block(piece,"封箱带",0,.485f,0,.11f,.012f,.54f,"#E1BC86");
                    Block(piece,"经销商提货签",.18f,.21f,-.274f,.20f,.15f,.012f,"#E7E1CC");
                }else if(C.id=="class"){
                    Block(piece,"器材托盘",0,.06f,0,.70f,.11f,.50f,"#405C61");
                    Block(piece,"扫码枪底座",.04f,.14f,0,.25f,.1f,.25f,"#354045");
                    var handle=Block(piece,"握柄",.04f,.24f,0,.10f,.23f,.12f,"#45666B");
                    handle.transform.localRotation=Quaternion.Euler(-16,0,0);
                    Block(piece,"枪头",.04f,.36f,-.04f,.19f,.14f,.32f,"#9DBDB4");
                    Block(piece,"扫描窗",.04f,.36f,-.207f,.15f,.07f,.012f,"#343F41");
                }else{
                    Block(piece,"门店终端底座",0,.07f,0,.66f,.13f,.47f,"#37514E");
                    var terminal=Block(piece,"接入终端",0,.23f,.02f,.57f,.34f,.12f,"#C5BB9C");
                    terminal.transform.localRotation=Quaternion.Euler(-13,0,0);
                    var screen=Block(piece,"液晶屏",0,.245f,-.049f,.46f,.23f,.012f,"#304F52");
                    screen.transform.localRotation=terminal.transform.localRotation;
                }
                float y=C.id=="clear"?.54f:.48f;
                var tag=Block(piece,ready?"放行签":waiting?"待排签":"待核签",0,y,-.01f,.59f,.235f,.028f,
                    ready?"#2C6655":waiting?"#944A32":"#706754");
                tag.transform.localRotation=Quaternion.Euler(0,6,0);
                Physical.Label(piece,ready?"可交":waiting?"待排":"待核",new Vector3(0,y,-.038f),.14f,Cream,false);
            }
            return goods;
        }

        static GameObject Block(Transform p,string name,float x,float y,float z,float w,float h,float d,string color)=>
            Physical.Shape(p,name,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),Hex(color));
    }
}
