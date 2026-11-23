using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        bool FinanceFilmScene() => game.book!=null && game.book.firm=="clear" &&
            (game.Mode=="shadow" || game.Mode=="terms" || game.Mode=="financeCounter" || game.Mode=="receipt" || game.Mode=="fundedOrders");

        IEnumerator FinancePress(params string[] keys)
        {
            foreach(var key in keys){
                Click(key);
                yield return new WaitForSecondsRealtime(key=="sign"?1.1f:financeFilm?.95f:.42f);
            }
        }

        IEnumerator LegacyFinance()
        {
            yield return new WaitForSecondsRealtime(.7f);
            yield return StartCheckedSeason();
            var s=game.book.fund;
            var school=Fund.Deal(s,"class");
            var visit=FirstMonday.Restore(s,school.mondayDraft);
            if(s.version!=7 || s.cash!=118 || s.time!=6 || game.Mode!="firstMonday" ||
                visit?.Current?.Student!="许宁" || visit.Current.Status!=FirstMonday.Presence.Arrived)
                throw new Exception("Archived 0.14 player slot failed to restore its real shift");
            Capture("01-continued");
            yield return FinancePress("monStudent","monBox");
            if(!FirstMonday.Restore(s,school.mondayDraft).Current.StudentChecked || s.cash!=118 || s.time!=6 || Financing.Active(s))
                throw new Exception("Could not continue operating within the original contract");
            File.WriteAllText(Path.Combine(output,"verified.txt"),"Ordinary v7 save restored at the actual gate with Xu; inspected her original box and preserved cash 118, six days.");
        }

        IEnumerator CheckReturnedFinance()
        {
            yield return new WaitForSecondsRealtime(.6f);
            yield return StartCheckedSeason();
            yield return FinancePress("back","pass","confirm","next","terms","promise-autonomy");
            var s=game.book.fund;
            int days=s.time;
            float cash=s.cash;
            Click("amount",65);Click("share",33);
            if(game.book.amount!=123 || game.book.share!=49)throw new Exception("Could not recreate last season's concentrated bid");
            yield return FinancePress("sign");
            if(game.Mode!="financeCounter" || s.cash!=cash || s.time!=days || Fund.Current(s)?.id!="clear")
                throw new Exception("Returned offer advanced time, money, or founder");
            Capture("01-returned");
            yield return FinancePress("reviseFinance","fundBatch1");
            Click("share",-33);
            if(game.book.promise!="autonomy" || s.time!=days-1)throw new Exception("Forgot the pledge or failed to reserve the next meeting");
            yield return FinancePress("sign");
            if(Fund.Deal(s,"clear").status!="owned" || Fund.Deal(s,"clear").stake!=16 || s.cash!=cash-Financing.AmountFor("clear",1))
                throw new Exception("Second meeting did not book the revised cheque exactly once");
            yield return FinancePress("manage","fundedOrders","factoryTest","sample","seat","twist","water");
            yield return new WaitForSecondsRealtime(3.1f);
            yield return FinancePress("note");
            if(game.Mode!="fundedOrders" || s.time!=days-2 || s.batchReading!=2 || !Financing.Order(s,"clear").verified)
                throw new Exception("Buying before testing blocked the owner's factory inspection");
            yield return FinancePress("back","next","pass","confirm","next","close","confirm","exit-sell");
            if(s.phase!="complete")throw new Exception("Revised contract missing from the season's results");
            File.WriteAllText(Path.Combine(output,"verified.txt"),"123/49 returned without charging the fund. Rebooked once and sold one signed batch. Cash "+s.cash);
        }

        IEnumerator CheckFinance(bool reserve)
        {
            yield return new WaitForSecondsRealtime(.6f);
            yield return StartCheckedSeason();
            var s=game.book.fund;
            if(s.version!=8 || s.cash!=160 || s.time!=10)throw new Exception("Expected a new financing season");
            var receipts=new List<string>();
            if(reserve)yield return FinancePress("lateShift","terms","capitalPlan","fundBase","promise-pilot","sign","next");
            else yield return FinancePress("back","pass","confirm","next");
            float before=s.cash;
            if(!reserve){
                yield return FinancePress("visit","inspect-returns","sample","seat","twist","water");
                yield return new WaitForSecondsRealtime(3.3f);
                yield return FinancePress("note","back");
                if(s.batchReading!=2)throw new Exception("A dry, correctly fitted sample was not recorded");
            }
            yield return FinancePress("terms","fundBase","promise-autonomy","pinQuote","capitalOrder");
            Capture("01-purchase-order");
            yield return FinancePress("fundBatch4","capitalQuote");
            float larger=game.book.amount;
            float core=Fund.Company("clear").ask.amount;
            if(larger<=core || s.cash!=before || game.book.promise!="autonomy")throw new Exception("Budget preview spent cash or lost the written pledge");
            Capture("02-larger-offer");
            yield return FinancePress("swapQuote");
            if(game.book.amount!=core)throw new Exception("Could not put the original offer back on the desk");
            if(!reserve)yield return FinancePress("swapQuote");
            if(!reserve && game.book.amount!=larger)throw new Exception("Could not retrieve the second offer");
            yield return FinancePress("sign");
            var clear=Fund.Deal(s,"clear");
            if(game.Mode!="receipt" || clear.status!="owned" || clear.commitment!="autonomy" ||
                clear.invested!=(reserve?core:larger) || s.cash!=before-clear.invested)
                throw new Exception("The cheque on the desk differs from the booked share purchase");
            Capture("03-signed");
            yield return FinancePress("manage");
            if(!reserve){
                yield return FinancePress("fundedOrders");
                Capture("03b-funded-stock");
                var initial=Financing.Order(s,"clear");
                if(game.Mode!="fundedOrders" || initial.booked!=4 || initial.deliverable!=3)throw new Exception("Four prepaid lots need one more factory slot");
            }
            yield return FinancePress("op-supplier");
            if(!reserve){
                yield return FinancePress("manage","fundedOrders");
                var after=Financing.Order(s,"clear");
                if(after.booked!=4 || after.deliverable!=4)throw new Exception("Factory failed to deliver the fourth prepaid lot");
                Capture("03c-restaged");
                yield return FinancePress("back");
            }
            yield return FinancePress("next","terms","capitalOrder","callSchool");
            int afterCall=s.time;
            Capture("04-employer-call");
            yield return FinancePress("capitalQuote","capitalOrder");
            if(s.time!=afterCall)throw new Exception("Rereading employer's reply cost an extra day");
            yield return FinancePress("capitalQuote","fundBase","promise-channel","sign");
            if(Fund.Deal(s,"class").status!="owned" || !clear.actions.Any(a=>a.id=="supplier"))
                throw new Exception("Missing school contract or actual supplier arrangement");
            yield return FinancePress("next","close","confirm");
            while(game.Mode=="exit"){
                string firm=game.book.firm;
                string choice=firm=="clear"?"sell":"hold";
                float cash=s.cash;
                var quote=Fund.ExitOptions(s,firm).Single(q=>q.id==choice);
                yield return FinancePress("offerRecords","recordBack","exit-"+choice);
                var deal=Fund.Deal(s,firm);
                if(deal.exit?.choice!=choice || Math.Abs(s.cash-cash-(choice=="sell"?quote.value:0f))>.11f)
                    throw new Exception("Selling or keeping shares produced an incorrect cash movement");
                receipts.Add(firm+" "+deal.invested+"/"+deal.stake+"% "+choice+" "+deal.exit.value);
            }
            if(game.Mode!="final" || receipts.Count!=(reserve?3:2))throw new Exception("Season did not settle the funded companies");
            var r=Fund.Report(s);
            if(Math.Abs(r.cash+r.holdings-r.nav)>.11f)throw new Exception("Season balance does not reconcile");
            Capture("05-quarter");
            if(reserve){
                Click("again");game.SelectMenu(2);yield return EnterMeetingAfterRestart();
                var replay=game.book.fund;
                if(replay.batchSeed!=s.batchSeed || replay.cash!=160 || replay.time!=10 || !game.book.comparingReplay ||
                    game.book.priorNav!=r.nav || game.book.priorCash!=r.cash || replay.schoolPurchaseRead ||
                    replay.deals.Any(d=>d.status=="owned" || d.evidence.Count>0 || d.actions.Count>0))
                    throw new Exception("Same-season replay failed to restore the market with a clean fund");
                yield return FinancePress("back","pass","confirm","next","pass","confirm","next","pass","confirm","next");
                if(game.Mode!="final" || Fund.Report(replay).nav!=160)throw new Exception("Same-season counterfactual did not reach the second ledger");
                Capture("06-same-season");
            }
            File.WriteAllLines(Path.Combine(output,"verified.txt"),receipts.Concat(new[]{"cash "+r.cash+" + shares "+r.holdings+" = "+r.nav}).ToArray());
        }
    }
}
