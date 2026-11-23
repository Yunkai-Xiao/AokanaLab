using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        IEnumerator DockPress(params string[] keys)
        {
            foreach(string key in keys){
                Click(key);yield return new WaitForSecondsRealtime(freightFilm?.85f:.47f);
            }
        }

        IEnumerator CarryToTruck(string key,string to)
        {
            var a=game.Targets().Single(x=>x.key==key);
            var b=game.Targets().Single(x=>x.key==to);
            Physics.SyncTransforms();
            Vector2 start=game.eye.WorldToScreenPoint(a.GetComponent<Collider>().bounds.center);
            Vector2 end=game.eye.WorldToScreenPoint(b.GetComponent<Collider>().bounds.center);
            if(game.Pick(start)!=a || game.Pick(end)!=b)throw new Exception("Cargo or truck obstructed "+key+" -> "+to+
                " (hit "+game.Pick(start)?.key+" -> "+game.Pick(end)?.key+")");
            float begin=Time.unscaledTime,duration=freightFilm?.80f:.17f;
            while(Time.unscaledTime-begin<duration){
                game.FreightCarry(key,Vector2.Lerp(start,end,Mathf.Clamp01((Time.unscaledTime-begin)/duration)));yield return null;
            }
            game.FreightRelease();
            if(!game.FreightDrop(key,to))throw new Exception("Rejected cargo drop "+key+" -> "+to);
            yield return new WaitForSecondsRealtime(.55f);
        }

        IEnumerator CheckFreight()
        {
            var args=Environment.GetCommandLineArgs();
            bool sold=args.Contains("--sell-lot"),miss=args.Contains("--miss-dock"),mixed=args.Contains("--mixed-load"),
                pass=args.Contains("--decline-load"),resume=args.Contains("--resume-load");
            yield return new WaitForSecondsRealtime(.7f);
            yield return StartCheckedSeason();
            var s=game.book.fund;
            if(resume){
                if(game.Mode!="liquidityLoad" || s.liquidity?.stage!=1 || s.liquidity.cargo[0]!="H7" || !string.IsNullOrEmpty(s.liquidity.cargo[1]))
                    throw new Exception("The partly loaded truck did not survive closing the game");
                Capture("resumed");File.WriteAllText(Path.Combine(output,"verified.txt"),"Reopened at the half-loaded truck; first lot H7, second lot empty.");yield break;
            }
            if(sold){
                if(s.phase!="exit" || s.cash!=0)throw new Exception("Expected the archived cash-zero pre-exit fund");
                while(game.Mode=="exit"){
                    string company=game.book.firm;
                    var indicative=Liquidity.BuyerTerms(s,company);
                    if(indicative.maxUnits<=0 || indicative.unitYuan<=0)throw new Exception("No visible second-quarter buyer terms for "+company);
                    yield return DockPress("nextBuyer");
                    var spoken=UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None)
                        .FirstOrDefault(t=>t.name=="message" && t.gameObject.activeInHierarchy);
                    if(!spoken || !spoken.text.Replace("\n","").Contains(indicative.unitYuan+"元"))
                        throw new Exception("Earlier sale receipt covered the next buyer's live price");
                    Capture("before-"+company);
                    yield return DockPress("exit-hold");
                }
            }else{
                yield return DockPress("back","pass","confirm","next","pass","confirm","next","pass","confirm","next");
            }
            var old=Fund.Report(s);
            if(game.Mode!="final")throw new Exception("No ordinary first-quarter ledger");
            yield return DockPress("liquidity","liqOrder","liqBench","liqSample");
            var q=s.liquidity;
            if(!q.readOrder || !q.readBench || !q.readSample || q.cashYuan!=q.openingCashYuan)
                throw new Exception("Could not inspect date, factory and original sample before paying");
            Capture("01-order");
            yield return DockPress("liqLot2","liqTray");
            if(pass){
                yield return DockPress("liqPass","liqDecline");
                if(q.stage!=2 || q.lots!=0 || q.cashYuan!=1600000 || q.accepted!=0)throw new Exception("Declined purchase moved inventory or money");
            }else{
                if(sold){
                    yield return DockPress("liqReserve");
                    if(q.stage!=0 || q.cashYuan!=0)throw new Exception("Reserved a truck on credit without cash");
                    yield return DockPress("liqEquity","liqFirm-class","liqBid","liqNeed","liqSell");
                    var p=Liquidity.Position(s,"class");
                    if(q.cashYuan<2*Liquidity.Deposit || p.soldUnits<=0 || p.soldUnits>=p.openingUnits)
                        throw new Exception("Partial sale did not leave both cash and ownership");
                    Capture("02-transfer");
                    yield return DockPress("liqReturn");
                }
                int cash=q.cashYuan;
                yield return DockPress("liqReserve");
                if(q.stage!=1 || q.lots!=2 || game.Mode!="liquidityLoad" || q.cashYuan!=cash-2*Liquidity.Deposit)
                    throw new Exception("Purchase produced the wrong truck or cash balance");
                yield return DockPress("loadSample");
                string right=Liquidity.Sample(s),other=right=="H2"?"H7":"H2";
                yield return CarryToTruck("load"+right,"loadBay1");
                if(!sold && !miss && !mixed)game.KeepCheckSave("liquidityLoad");
                yield return DockPress("loadBack","liquidity");
                if(game.Mode!="liquidityLoad" || q.cargo[0]!=right)throw new Exception("Leaving the dock charged twice or lost the first pallet");
                yield return CarryToTruck("load"+other,"loadBay2");
                if(!mixed){
                    yield return CarryToTruck("loadBay2","load"+other);
                    yield return DockPress("load"+right,"loadBay2");
                }
                Capture("03-packed");
                yield return DockPress("loadDepart");
                yield return new WaitForSecondsRealtime(1.8f);
                if(game.Mode!="liquidity" || q.stage!=2 || q.receipts.Length!=2 || q.accepted!=(miss?0:mixed?1:2))
                    throw new Exception("The receiving gate did not inspect both actual pallets");
                for(int i=0;i<q.lots;i++){
                    var box=game.Targets().Single(t=>t.key=="liqReceipt"+i);
                    bool onAcceptedShelf=box.transform.localPosition.x<0;
                    if(onAcceptedShelf!=(!miss && (!mixed || i==0)))throw new Exception("A signed or rejected carton was put on the wrong shelf: "+i);
                    yield return DockPress("liqReceipt"+i);
                }
                if(q.cashYuan!=cash-2*Liquidity.Deposit+q.principalYuan+q.feeYuan+q.equityYuan)
                    throw new Exception("The signed delivery was booked incorrectly");
                if(!sold && q.cashYuan!=(miss?1460000:mixed?1538000:1616000))throw new Exception("Unexpected cash after a no-equity advance");
            }
            Capture("04-received");
            int finalCash=q.cashYuan;
            yield return DockPress("liqBack","liquidity");
            if(s.liquidity.cashYuan!=finalCash || Fund.Report(s).nav!=old.nav || Fund.Report(s).cash!=old.cash)
                throw new Exception("Reopening a shipment duplicated income or restated last quarter");
            File.WriteAllLines(Path.Combine(output,"verified.txt"),new[] {"Q1 "+old.nav+"; new cash "+Liquidity.Money(finalCash)+
                "; NAV "+Liquidity.Money(Liquidity.NetYuan(s))+"; accepted "+q.accepted+"/"+q.lots}.Concat(q.receipts).ToArray());
        }
    }
}
