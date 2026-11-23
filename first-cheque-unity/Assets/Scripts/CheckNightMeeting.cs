using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        IEnumerator NightMeeting()
        {
            var flags=Environment.GetCommandLineArgs();
            bool shop=flags.Contains("--night-shop");
            yield return new WaitForSecondsRealtime(.65f);
            yield return StartCheckedSeason();
            var fund=game.book.fund;
            var deal=Fund.Deal(fund,"night");
            if(flags.Contains("--resume-draft")){
                if(game.Mode!="terms" || deal.nightNegotiation!=2 || fund.time!=9 ||
                    game.book.amount!=50 || game.book.share!=18 || game.book.promise!="channel")
                    throw new Exception("Lost the final-offer draft or charged another day.");
                File.WriteAllText(Path.Combine(output,"resume.txt"),"Recovered the paid revision with the same statement and terms.");
                yield break;
            }
            if(flags.Contains("--resume-counteroffer")){
                if(game.Mode!="nightCounter" || deal.nightNegotiation!=1 || fund.time!=10 || fund.cash!=160)
                    throw new Exception("Lost the pending proposal on reload.");
                Click("leaveNight");yield return new WaitForSecondsRealtime(.55f);
                if(game.Mode!="receipt" || deal.status=="owned" || fund.round!=1 || fund.cash!=160 || fund.time!=10)
                    throw new Exception("Declining a counteroffer spent funds, time or advanced the wrong round.");
                File.WriteAllText(Path.Combine(output,"resume.txt"),"Recovered the unsigned proposal, then left with cash and time intact.");
                yield break;
            }
            Capture("01-founder");Click("askNight");yield return new WaitForSecondsRealtime(.5f);Capture("02-followup");
            Click("buyer");yield return new WaitForSecondsRealtime(.55f);
            Click("terms");yield return new WaitForSecondsRealtime(.75f);
            if(flags.Contains("--night-match")){
                Click("promise-channel");Click("sign");yield return new WaitForSecondsRealtime(1f);
                if(shop?(game.Mode!="nightCounter" || fund.cash!=160 || fund.round!=0):
                    (game.Mode!="receipt" || deal.status!="owned" || deal.invested!=52 || deal.stake!=15 ||
                     deal.commitment!="channel" || fund.cash!=108 || fund.round!=1))
                    throw new Exception("The same first cheque failed to reflect the founder's circumstances.");
                Capture("matched-price");File.WriteAllText(Path.Combine(output,"verified.txt"),
                    shop?"52/15 channel returned in renewal week.":"52/15 channel signed in buyer week.");
                yield break;
            }
            Click("amount",-2);Click("share",3);Click("promise-channel");Click("sign");
            yield return new WaitForSecondsRealtime(1.05f);
            if(game.Mode!="nightCounter" || deal.nightOfferAmount!=50 || deal.nightOfferEquity!=18 ||
                deal.nightOfferPromise!="channel" || deal.nightNegotiation!=1 || fund.round!=0 ||
                fund.cash!=160 || fund.time!=10)
                throw new Exception("The first serious offer did not stay unsigned on the table.");
            game.KeepCheckSave("nightCounter");Capture("03-returned");
            Click("reviseNight");yield return new WaitForSecondsRealtime(.65f);
            if(game.Mode!="terms" || fund.time!=9)throw new Exception("Reopening negotiations must take exactly one day.");
            game.KeepCheckSave("terms");
            Click("sign");yield return new WaitForSecondsRealtime(.6f);
            if(game.Mode!="terms" || fund.time!=9 || fund.cash!=160)throw new Exception("Unchanged draft consumed the final offer.");
            Click("back");yield return new WaitForSecondsRealtime(.65f);
            Click("reviseNight");yield return new WaitForSecondsRealtime(.65f);
            if(fund.time!=9)throw new Exception("Looking at the first proposal charged twice.");
            bool promiseOnly=shop && flags.Contains("--change-promise-only");
            if(promiseOnly){Click("promise-pilot");}
            else if(shop){Click("amount",4);Click("share",-4);Click("promise-pilot");}
            else Click("share",1);
            Capture("04-last-offer");
            Click("sign");yield return new WaitForSecondsRealtime(1f);
            if(game.Mode!="receipt" || fund.round!=1 || fund.time!=9 ||
                (shop && !promiseOnly?(deal.status!="owned" || deal.invested!=54 || deal.stake!=14 || deal.commitment!="pilot" || fund.cash!=106):
                (deal.status!="lost" || fund.cash!=160)))throw new Exception("Final offer did not settle exactly once.");
            Capture("05-response");
            foreach(string key in new[]{"next","pass","confirm","next","pass","confirm","next"}){
                Click(key);yield return new WaitForSecondsRealtime(.48f);
            }
            if(shop && !promiseOnly){
                foreach(string key in new[]{"close","confirm","exit-sell"}){
                    Click(key);yield return new WaitForSecondsRealtime(.52f);
                }
            }
            if(game.Mode!="final")throw new Exception("Night meeting did not reach the season ledger.");
            File.WriteAllText(Path.Combine(output,"verified.txt"),promiseOnly?deal.reason:shop?"50/18 returned; paid one day, revised to 54/14 and signed a pilot. Reached quarter close.":
                "50/18 returned; spent one day, insisted on 50/19 and lost. No investment was booked.");
        }
    }
}
