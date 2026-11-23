using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        IEnumerator CarryBasket(int index,int bin){
            if(!morningFilm){DragTicket(index,bin);yield break;}
            var desk=UnityEngine.Object.FindFirstObjectByType<MorningCounter>();
            var card=game.Targets().Single(x=>x.key=="ticket"+index);
            var tray=game.Targets().Single(x=>x.key=="bin"+bin);
            Physics.SyncTransforms();
            Vector2 start=game.eye.WorldToScreenPoint(card.GetComponent<Collider>().bounds.center);
            Vector2 end=game.eye.WorldToScreenPoint(tray.GetComponent<Collider>().bounds.center);
            float began=Time.unscaledTime;
            while(Time.unscaledTime-began<.82f){
                float t=Mathf.SmoothStep(0,1,(Time.unscaledTime-began)/.82f);
                var hand=Vector2.Lerp(start,end,t)+Vector2.up*(28*Mathf.Sin(t*Mathf.PI));
                desk.CarrySlip(card.key,hand,start);yield return null;
            }
            desk.ReleaseSlip();DragTicket(index,bin);
            yield return new WaitForSecondsRealtime(.5f);
        }
        void DragTicket(int i,int bin){
            var desk=UnityEngine.Object.FindFirstObjectByType<MorningCounter>();
            var card=game.Targets().Single(x=>x.key=="ticket"+i);
            var tray=game.Targets().Single(x=>x.key=="bin"+bin);
            Physics.SyncTransforms();
            Vector2 start=game.eye.WorldToScreenPoint(card.GetComponent<Collider>().bounds.center);
            Vector2 end=game.eye.WorldToScreenPoint(tray.GetComponent<Collider>().bounds.center);
            if(game.Pick(start)!=card)throw new Exception("Cannot pick morning ticket "+i);
            desk.CarrySlip(card.key,end);Physics.SyncTransforms();
            var target=game.Pick(end);desk.ReleaseSlip();
            if(target==null || !desk.DropSlip(card.key,target.key))throw new Exception("No accepting bin for morning ticket "+i);
        }
        IEnumerator CheckMorning(){
            var flags=Environment.GetCommandLineArgs();
            bool device=flags.Contains("--morning-device"),clerk=flags.Contains("--morning-clerk"),inspection=flags.Contains("--morning-inspect");
            bool south=flags.Contains("--morning-south");
            yield return new WaitForSecondsRealtime(.6f);yield return StartCheckedSeason();
            var fund=game.book.fund;var deal=Fund.Deal(fund,"night");
            if(flags.Contains("--resume-morning")){
                var visit=OpeningFollowup.FromAdopted(game.book);
                if(game.Mode!="morning" || visit==null || visit.Used!=1 || visit.Visit!=0 || visit.Call!=1 || visit.Slips[0].Placed!=(OpeningFollowup.Bin)1)
                    throw new Exception("Lost the half-filed visit, wrong sort or phone arrangement.");
                Capture("restored");File.WriteAllText(Path.Combine(output,"resume.txt"),"Reloaded the partially sorted 08:05 morning from the signed evening shift.");yield break;
            }
            foreach(var key in new[]{"lateShift","terms","promise-pilot","sign","decision"}){
                Click(key);yield return new WaitForSecondsRealtime(key=="sign"?1f:.55f);
            }
            if(inspection){Click("staff1");Click("store0");}
            for(int i=0;i<6;i++){
                if(south && i>=4){Click("staff0");Click(i==4?"connect":"teach");Click("store7");}
                Click("step");yield return new WaitForSecondsRealtime(1.16f);
            }
            Click("mapAdopt");yield return new WaitForSecondsRealtime(.65f);Click("morning");yield return new WaitForSecondsRealtime(.65f);
            Capture("01-appointment");Click(south?"morningShop0":"morningShop1");Click("bookCall");
            Click("morningGo");
            var beforeVisit=UnityEngine.Object.FindFirstObjectByType<MorningCounter>().GetComponentsInChildren<TextMesh>();
            if(game.book.morning.onSite || !beforeVisit.Any(t=>t.text.Contains("还没拿钥匙")))
                throw new Exception("Trying to depart with only a phone call did not explain the missing shop key.");
            Click(device?"morningShop2":south?"morningShop7":"morningShop0");Click("bookVisit");
            if(south){
                var visit=OpeningFollowup.FromAdopted(game.book);
                var screen=string.Join("",UnityEngine.Object.FindFirstObjectByType<MorningCounter>().GetComponentsInChildren<TextMesh>().Select(t=>t.text)).Replace("\n","");
                if(!screen.Contains(visit.CallForecast(0)))throw new Exception("The prior phone arrangement is hidden after selecting South.");
            }
            Capture("02-route");Click("morningGo");yield return new WaitForSecondsRealtime(.65f);Capture("03-dock");
            if(device){
                foreach(var plug in new[]{"device0","cable1","device2"}){Click(plug);yield return new WaitForSecondsRealtime(.35f);}
            }else if(south){
                var v=OpeningFollowup.FromAdopted(game.book);
                for(int i=0;i<2;i++)DragTicket(i,(int)v.Slips[i].correct);
                Click("clerk");yield return new WaitForSecondsRealtime(.45f);
            }else if(inspection){
                DragTicket(0,1);DragTicket(1,2);Click("morningInspect");yield return new WaitForSecondsRealtime(.45f);
            }else{
                yield return CarryBasket(0,1);yield return CarryBasket(1,clerk?2:3);Click("clerk");yield return new WaitForSecondsRealtime(morningFilm?1.4f:.4f);
                if(!clerk){
                    var live=OpeningFollowup.FromAdopted(game.book);
                    if(live.Used!=1 || live.Shops[0].Practice!=0)throw new Exception("Wrong sort did not use a period.");
                    game.KeepCheckSave("morning");Capture("04-return");yield return CarryBasket(1,2);Click("courier");yield return new WaitForSecondsRealtime(morningFilm?1.4f:.45f);
                }
                yield return CarryBasket(0,3);yield return CarryBasket(1,1);Capture("05-correct");Click("clerk");yield return new WaitForSecondsRealtime(morningFilm?2f:.5f);
            }
            var done=OpeningFollowup.FromAdopted(game.book);
            if(done==null || !done.Finished || fund.time!=9 || fund.cash!=107 ||
                (south?(done.Shops[0].Delivered!=3 || !done.Shops[7].Ready || done.SavedRenewals!=1 || done.NewTrialStores!=0):
                (!device && (done.Shops[0].Delivered!=8 || done.Shops[0].Ready!=(clerk||inspection) || done.NewTrialStores!=3))))throw new Exception("Morning outcome did not match delivered work.");
            Capture("06-morning");Click("recordMorning");yield return new WaitForSecondsRealtime(.65f);
            var action=deal.actions.Single(a=>a.id=="openingFollowup");
            if(game.Mode!="ownerReport" || fund.time!=8 || fund.cash!=107 || action.time!=1 || action.cost!=0)
                throw new Exception("The completed visit did not charge exactly one day.");
            foreach(var key in new[]{"next","pass","confirm","next","pass","confirm","next","close","confirm","exit-sell"}){
                Click(key);yield return new WaitForSecondsRealtime(.5f);
            }
            if(game.Mode!="final" || deal.exit==null)throw new Exception("Missing quarter result after morning visit.");
            Capture("07-quarter");Click("page");yield return new WaitForSecondsRealtime(.55f);
            if(game.book.leaf!=1 || game.Mode!="final")throw new Exception("Night's closing account did not open.");
            Capture("08-night-account");
            float cash=fund.cash;int days=fund.time,count=deal.actions.Count;
            var filed=JsonUtility.ToJson(fund);
            Click("finalRecords");yield return new WaitForSecondsRealtime(.25f);
            bool foundOther=false;int pages=0;string archiveText="";
            do{
                if(game.Mode!="finalRecords" || ++pages>60)throw new Exception("The closing receipts are inaccessible.");
                var printed=UnityEngine.Object.FindFirstObjectByType<FinalRecordSheet>().GetComponentsInChildren<TextMesh>().Single(t=>t.anchor==TextAnchor.UpperLeft).text.Replace("\n","");
                archiveText+=printed;
                if(archiveText.Contains(action.changes[2])){
                    if(!foundOther)Capture("09-shop-receipt");
                    foundOther=true;
                }
                if(!game.TryReplyScreenPoint("recordNext",out _) && !game.Targets().Any(t=>t.key=="recordNext"))break;
                Click("recordNext");yield return new WaitForSecondsRealtime(.12f);
            }while(true);
            if(!foundOther || !action.changes.All(archiveText.Contains))throw new Exception("One or more completed shop receipts are missing from the closed account.");
            Click("recordPrev");yield return new WaitForSecondsRealtime(.15f);
            Click("recordBack");yield return new WaitForSecondsRealtime(.18f);
            if(game.Mode!="final" || game.book.leaf!=1 || cash!=fund.cash || days!=fund.time || count!=deal.actions.Count || filed!=JsonUtility.ToJson(fund))
                throw new Exception("Reading the closing receipts changed this season.");
            File.WriteAllText(Path.Combine(output,"verified.txt"),action.summary+"\n"+Fund.Report(fund).nav+"\nRead-only company receipts: "+pages);
        }
    }
}
