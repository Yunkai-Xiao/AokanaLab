using System;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        Transform supplyGhost;
        string supplyHint="";

        void OpenSupplyDock(){
            if(!Liquidity.CanOpen(S)){Goto("final");return;}
            var opened=Liquidity.Open(S);
            if(!opened.ok){Goto("final");return;}
            if(S.liquidity.stage==1){Goto("liquidityLoad");return;}
            book.supplyLots=Mathf.Clamp(book.supplyLots,1,2);
            if(S.liquidity.stage==2)book.supplyDesk=0;
            SupplyDraw("");
        }
        void SupplyDraw(string hint){
            Prepare("yard","yard",null);
            yardScene=CastShape.Anchor(playerObjects,"东岭收货口",Vector3.zero);
            supplyHint=hint;
            if(S.liquidity.stage==2)SupplyReceipt();
            else if(book.supplyDesk==1)SupplyBroker();
            else if(book.supplyDesk==2)SupplyDecline();
            else SupplyMarket();
            Save();
        }
        GuideStep SupplyGuide(){
            if(S?.liquidity==null)return new GuideStep("跟东岭核单","点收货处的采购联。");
            if(S.liquidity.stage==2)return new GuideStep("交割已记账","点签收联看每批的去向。看完可以回季末账本。");
            if(book.supplyDesk==2)return new GuideStep("退回采购联","还可以把采购联拿回来继续试排。");
            if(book.supplyDesk==1)return new GuideStep("和买家拆一笔股份","选一家持股，拨出比例、看现款，最后盖章过户。");
            return new GuideStep("东岭要一批还是两批？","先对采购期限、排线日期和封样。点批次或拖进托盘试算。");
        }
        string SupplyBalance(){
            int cost=book.supplyLots*Liquidity.Deposit,cash=S.liquidity.cashYuan;
            return "试排"+book.supplyLots+"批 · 垫"+Liquidity.Money(cost)+"。现款"+Liquidity.Money(cash)+"，"+
                (cash>=cost?"付完余"+Liquidity.Money(cash-cost):"还缺"+Liquidity.Money(cost-cash))+"。";
        }
        string SupplyDates(){
            string due=Liquidity.Deadline(S),arrival=Liquidity.Arrival(S);
            if(due.Length==0 || arrival.Length==0)return "";
            return arrival+"到仓，"+due+"收单。"+(String.CompareOrdinal(arrival,due)>0?"车到时收货章已经过期。":"还有一天余量。");
        }
        void SupplyRead(string item){
            var r=Liquidity.Inspect(S,item);
            string detail=r.message;
            if(item=="order") detail="PO-028 · 东岭最晚"+Liquidity.Deadline(S)+"下午六点收货，每批一千台。按封样验货，每批单独结账，收货31万，退货改卖备件2万。";
            if(item=="bench" && S.liquidity.readOrder)detail="旧工单占了4日和5日，最早6日出货。采购联对上排程："+SupplyDates();
            if(item=="bid" && SupplyPosition()!=null){
                var p=SupplyPosition();
                detail=Liquidity.BuyerTerms(S,p.id).summary;
            }
            SupplyDraw(detail);
        }
        void SupplyLots(int lots){
            book.supplyLots=lots;
            SupplyDraw(SupplyBalance()+" 每批单独结账。签收先还9万，再付你8千履约费，余款按澄芯持股分。");
        }
        void SupplyPay(){
            var r=Liquidity.Reserve(S,book.supplyLots);
            if(!r.ok){SupplyDraw(r.message+" "+SupplyBalance());return;}
            book.supplyDesk=0;Save();Chime();Goto("liquidityLoad");
        }
        void SupplyMarket(){
            SupplyTable();
            var receiver=RoomCast.Student(yardScene,3,"东岭验货员",new Vector3(1.21f,0,1.36f),0,true);
            receiver.transform.localRotation=Quaternion.Euler(0,-10,0);
            SupplyEvidence();
            var one=SupplyTool("liqLot1","试排一批",-2.36f,.99f,-1.40f,1.00f,.53f,.75f,()=>SupplyLots(1));
            SupplyTicket(one,1,false);
            var two=SupplyTool("liqLot2","试排两批",-1.15f,.99f,-1.40f,1.02f,.53f,.75f,()=>SupplyLots(2));
            SupplyTicket(two,2,false);
            var tray=SupplyTool("liqTray","试排托盘",.31f,.98f,-1.37f,1.50f,.62f,.88f,()=>SupplyDraw(SupplyBalance()+" 可以换一张批签，再决定要不要垫款。"));
            Chunk(tray,"托盘",0,.04f,0,1.40f,.08f,.67f,0x4C6763);
            foreach(float x in new[]{-.68f,.68f})Chunk(tray,"翻边",x,.12f,0,.05f,.14f,.67f,0x66817C);
            SupplyTicket(tray,book.supplyLots,true);
            var stamp=SupplyTool("liqReserve","垫款排线",2.10f,.99f,-1.4f,1.39f,.62f,.78f,SupplyPay);
            SupplyStamp(stamp,"垫"+Liquidity.Money(book.supplyLots*Liquidity.Deposit),0x975537);
            YardSign("liqBack","季末账本",new Vector3(-2.65f,2.13f,1.24f),1.06f,()=>Goto("final"));
            YardSign("liqEquity","去谈转股",new Vector3(.02f,2.24f,1.55f),1.20f,()=>{book.supplyDesk=1;SupplyDraw("");});
            YardSign("liqPass","退回采购联",new Vector3(2.64f,2.17f,1.31f),1.24f,()=>{book.supplyDesk=2;SupplyDraw("");});
            Say("东岭仓 · 采购员",supplyHint.Length>0?supplyHint:"我最多收两千台，每批垫9万。你先核下能不能赶到，再定接几批。"+SupplyBalance());
        }
        void SupplyDecline(){
            SupplyTable();
            var tray=SupplyTool("liqDecline","退回原单",-.88f,1.03f,-.23f,1.87f,.65f,1.1f,()=>{
                var result=Liquidity.Pass(S);book.supplyDesk=0;Chime();SupplyDraw(result.message);
            });
            SupplyEnvelope(tray,"退回东岭");
            var take=SupplyTool("liqReturn","拿回采购联",1.12f,1.03f,-.23f,1.70f,.65f,1.1f,()=>{book.supplyDesk=0;SupplyDraw("");});
            SupplyEnvelope(take,"再想一想");
            Say("东岭仓 · 采购员","把采购联退给我，这季就撤单。已经过户的股份和到账的现款仍按成交数记。");
        }
        LiquidityPosition SupplyPosition()=>Liquidity.Position(S,book.supplyFirm);
        void SupplyChoose(string id){
            book.supplyFirm=id;book.supplyUnits=0;
            var p=SupplyPosition();
            SupplyDraw(p==null?"没有这家公司的余股。":Liquidity.BuyerTerms(S,id).purpose);
        }
        void SupplyAdjust(int delta){
            var p=SupplyPosition();
            if(p==null){SupplyDraw("先拿一张持股凭证。");return;}
            var terms=Liquidity.BuyerTerms(S,p.id);
            int wanted=book.supplyUnits+delta;
            book.supplyUnits=Mathf.Clamp(wanted,0,terms.remainingUnits);
            SupplyDraw(wanted>terms.remainingUnits?"买方这次最多还能接"+Liquidity.Share(terms.remainingUnits)+"，按上限重算了。":"");
        }
        void SupplyCover(){
            var p=SupplyPosition();
            if(p==null){SupplyDraw("没有可以转让的持股。");return;}
            int need=Liquidity.Need(S,p.id,book.supplyLots);
            if(need<0){
                var terms=Liquidity.BuyerTerms(S,p.id);
                book.supplyUnits=terms.remainingUnits;
                int most=Liquidity.Quote(S,p.id,book.supplyUnits);
                int missing=book.supplyLots*Liquidity.Deposit-S.liquidity.cashYuan-most;
                SupplyDraw(terms.buyer+"这张单最多再付"+Liquidity.Money(most)+"。即使卖足，垫"+book.supplyLots+"批还缺"+Liquidity.Money(missing)+"。");
            }
            else {book.supplyUnits=need;SupplyDraw(need==0?"手里的现款已经够付这张排线单。":"已按这笔采购的缺口拨好，核价后再盖章。");}
        }
        void SupplySell(){
            var p=SupplyPosition();
            if(p==null){SupplyDraw("这次没有持股可交割。");return;}
            var r=Liquidity.Sell(S,p.id,book.supplyUnits);
            if(r.ok){book.supplyUnits=0;Chime();}
            SupplyDraw(r.message);
        }
        void SupplyBroker(){
            SupplyTable();
            var positions=S.liquidity.positions;
            if(SupplyPosition()==null && positions.Count>0)book.supplyFirm=positions[0].id;
            var active=SupplyPosition();
            for(int i=0;i<positions.Count;i++){
                var p=positions[i];string id=p.id;
                var cert=SupplyTool("liqFirm-"+id,Fund.Company(id).name, -2.14f+1.7f*i,1.10f,.18f,1.47f,.72f,.64f,()=>SupplyChoose(id));
                SupplyCert(cert,Fund.Company(id).name,Liquidity.Share(p.openingUnits-p.soldUnits),p==active);
            }
            if(active!=null){
                var terms=Liquidity.BuyerTerms(S,active.id);
                book.supplyUnits=Mathf.Clamp(book.supplyUnits,0,terms.remainingUnits);
                SupplyBidWindow(active,terms);
            }
            int quote=active==null?0:Liquidity.Quote(S,active.id,book.supplyUnits);
            var bid=SupplyTool("liqBid","看买方报价",2.42f,1.05f,.05f,1.05f,.62f,.75f,()=>SupplyRead("bid"));
            SupplyEnvelope(bid,"买方来函",.92f);
            string[] keys={"liqLess","liqMore","liqTen","liqNeed","liqSell"};
            string[] titles={"退 0.1%","加 0.1%","加 1%","刚好够款","盖章过户"};
            Action[] actions={()=>SupplyAdjust(-1),()=>SupplyAdjust(1),()=>SupplyAdjust(10),SupplyCover,SupplySell};
            for(int i=0;i<keys.Length;i++){
                var tool=SupplyTool(keys[i],titles[i],-2.46f+i*1.21f,1.00f,-1.41f,1.05f,.56f,.71f,actions[i]);
                if(i==4)SupplyStamp(tool,titles[i],0x965637);
                else SupplyLever(tool,titles[i],i==3?0xA87840u:0x467678u);
            }
            YardSign("liqReturn","回采购台",new Vector3(-2.59f,2.20f,1.22f),1.18f,()=>{book.supplyDesk=0;SupplyDraw("");});
            YardSign("liqBack","季末账本",new Vector3(2.62f,2.20f,1.32f),1.15f,()=>Goto("final"));
            if(active==null){Say("股权交割处","上季没有留下可转的股份。可以用现款接单。");return;}
            int holding=Liquidity.HoldingYuan(S,active.id)-active.claimYuan;
            string title=Fund.Company(active.id).name+" · 余股账面"+Liquidity.Money(holding)+"　旧单债权"+Liquidity.Money(active.claimYuan);
            string preview=book.supplyUnits==0?"拨杆试价，或点「刚好够款」按采购缺口试算。":
                "拟转"+Liquidity.Share(book.supplyUnits)+"，这份账面"+Liquidity.Money(Liquidity.MarkReleased(S,active.id,book.supplyUnits))+"，对方付"+Liquidity.Money(quote)+"。成交后手上有"+Liquidity.Money(S.liquidity.cashYuan+quote)+"。";
            Say(title,supplyHint.Length==0?preview:supplyHint+(book.supplyUnits>0?" "+preview:""));
        }
        void SupplyReceipt(){
            SupplyTable();
            var q=S.liquidity;
            bool cancelled=q.lots==0;
            string accounting=cancelled?"采购联已退回，未垫款。":"东岭验收"+q.accepted+"/"+q.lots+"批。收回垫款"+Liquidity.Money(q.principalYuan)+"，履约费"+Liquidity.Money(q.feeYuan)+"，澄芯分红"+Liquidity.Money(q.equityYuan)+"。";
            if(!cancelled)RoomCast.Student(yardScene,3,"东岭验货员",new Vector3(-.66f,0,1.61f),0,true);
            SupplyLandedStock();
            if(cancelled){
                var ret=SupplyTool("liqArchive","已退采购联",0,1.05f,-1.44f,1.76f,.70f,1.09f,()=>SupplyDraw("这张单没发车。仓库已撤单，先前已办的股权交割仍在账上。"));
                SupplyEnvelope(ret,"采购联已退");
            }
            YardSign("liqBack","季末账本",new Vector3(-2.29f,2.15f,1.32f),1.30f,()=>Goto("final"));
            var acct=SupplyTool("liqLedger","次季对账",2.30f,1.05f,-1.45f,1.10f,.62f,.80f,()=>SupplyDraw(accounting));
            SupplyEnvelope(acct,"对账",.9f);
            Say("次季回单 · 现款"+Liquidity.Money(q.cashYuan)+" / 净资产"+Liquidity.Money(Liquidity.NetYuan(S)),supplyHint.Length>0?supplyHint:accounting);
        }
        internal bool LiquidityDrop(string key,string destination){
            if(Mode!="liquidity" || S.liquidity.stage!=0)return false;
            if(book.supplyDesk==0 && key=="liqOrder" && destination=="liqBench"){
                Liquidity.Inspect(S,"order");Liquidity.Inspect(S,"bench");
                SupplyDraw("把东岭采购联夹在出货工单旁，两张日期对上了。"+SupplyDates());return true;
            }
            if(book.supplyDesk==0 && destination=="liqTray" && (key=="liqLot1"||key=="liqLot2")){SupplyLots(key=="liqLot1"?1:2);return true;}
            if(book.supplyDesk==1 && key.StartsWith("liqFirm-") && (destination=="liqBid"||destination=="liqNeed")){
                SupplyChoose(key.Substring(8));if(destination=="liqNeed")SupplyCover();else SupplyRead("bid");return true;}
            return false;
        }
        internal void LiquidityCarry(string key,Vector2 at){
            if(key!="liqOrder" && key!="liqLot1" && key!="liqLot2" && !key.StartsWith("liqFirm-"))return;
            if(!supplyGhost){
                supplyGhost=CastShape.Anchor(yardScene,"拿在手上的纸联",Vector3.zero);
                if(key.StartsWith("liqFirm-"))SupplyCert(supplyGhost,Fund.Company(key.Substring(8)).name,"持股凭证",true);
                else if(key=="liqOrder")SupplyEnvelope(supplyGhost,"东岭采购联");
                else SupplyTicket(supplyGhost,key=="liqLot1"?1:2,false);
            }
            var ray=eye.ScreenPointToRay(at);
            var plane=new Plane(eye.transform.forward,yardScene.position+Vector3.up*1.6f);
            if(plane.Raycast(ray,out float t))supplyGhost.position=ray.GetPoint(t);
        }
        internal void LiquidityRelease(){if(supplyGhost)Destroy(supplyGhost.gameObject);supplyGhost=null;}
    }
}
