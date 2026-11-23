using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        void MoveMiniature(OpeningTable map,int trainer,int shop){
            var pawn=game.Targets().Single(t=>t.key=="pawn"+trainer);
            var target=game.Targets().Single(t=>t.key=="store"+shop);
            Physics.SyncTransforms();
            Vector2 start=game.eye.WorldToScreenPoint(pawn.GetComponent<Collider>().bounds.center);
            Vector2 end=game.eye.WorldToScreenPoint(target.GetComponent<Collider>().bounds.center);
            if(game.Pick(start)!=pawn)throw new Exception("The employee miniature cannot be picked up.");
            map.CarryStaff(pawn.key,end);Physics.SyncTransforms();
            var drop=game.Pick(end);map.ReleaseStaff();
            if(drop!=target || !map.DropStaff(pawn.key,drop.key))throw new Exception("The carried employee obscured the destination shop.");
        }
        IEnumerator CheckOpening(){
            yield return new WaitForSecondsRealtime(.6f);yield return StartCheckedSeason();
            var s=game.book.fund;var d=Fund.Deal(s,"night");
            if(Environment.GetCommandLineArgs().Contains("--resume-opening")){
                var resumed=OpeningRun.Restore(game.book.opening);
                if(game.Mode!="opening" || resumed.Slot!=1 || resumed.PaidCount!=3 || resumed.IndependentCount!=1 || s.time!=10)
                    throw new Exception("The new process did not restore the evening shift at 17:30.");
                Capture("01-resumed");File.WriteAllText(Path.Combine(output,"resume.txt"),"Resumed at 17:30 with three paying shops and one trained shop.");yield break;
            }
            foreach(var key in new[]{"lateShift","terms","promise-pilot","sign","decision"}){
                Click(key);yield return new WaitForSecondsRealtime(key=="sign"?1f:.56f);
            }
            if(game.Mode!="opening" || s.cash!=108 || s.time!=10)throw new Exception("Unexpected first shift entry or fee");
            var map=UnityEngine.Object.FindFirstObjectByType<OpeningTable>();
            Capture("01-town");Click("store2");MoveMiniature(map,0,2);MoveMiniature(map,1,2);
            yield return new WaitForSecondsRealtime(.15f);
            if(!map.GetComponentsInChildren<TextMesh>().Any(t=>t.text=="这一趟结束，店员能独立交班。"))
                throw new Exception("The station forecast ignored the two staff already assigned.");
            Capture("01-joint-forecast");Click("staff1");Click("store0");
            yield return new WaitForSecondsRealtime(.2f);Capture("02-dispatch");Click("step");
            yield return new WaitForSecondsRealtime(1.2f);
            var draft=OpeningRun.Restore(game.book.opening);
            if(draft.Slot!=1||draft.PaidCount!=3||draft.IndependentCount!=1)throw new Exception("Dispatch did not open the station and train the west shop.");
            game.KeepCheckSave("opening");Capture("03-first-close");
            Click("mapBack");yield return new WaitForSecondsRealtime(.5f);Click("decision");yield return new WaitForSecondsRealtime(.5f);
            int[,] visits={{6,9},{-1,8},{10,13},{-1,11},{14,15}};
            for(int slot=1;slot<6;slot++){
                for(int t=0;t<2;t++){
                    int v=visits[slot-1,t];if(v<0)continue;
                    Click("staff"+t);Click(v%2==0?"connect":"teach");Click("store"+v/2);
                    yield return new WaitForSecondsRealtime(.15f);
                }
                Click("step");yield return new WaitForSecondsRealtime(1.12f);
            }
            var first=OpeningRun.Restore(game.book.opening);
            if(first.PaidCount!=8 || first.IndependentCount!=6)throw new Exception("The booked routes failed to open eight shops.");
            Capture("04-first-run");Click("mapRetry");yield return new WaitForSecondsRealtime(.3f);
            Click("staff0");Click("teach");Click("store1");
            for(int slot=0;slot<6;slot++){Click("step");yield return new WaitForSecondsRealtime(1.1f);}
            var second=OpeningRun.Restore(game.book.opening);
            if(second.PaidCount!=7 || second.IndependentCount!=7 || s.cash!=108 || s.time!=10)throw new Exception("A different first dispatch must change shop results with no cost for rehearsal.");
            Capture("05-second-run");Click("mapAdopt");yield return new WaitForSecondsRealtime(.6f);
            var decision=d.actions.Single(a=>a.id=="decision");
            if(game.Mode!="ownerReport" || decision.changes.Length!=8 || decision.release!="opening" || s.cash!=107 || s.time!=9)
                throw new Exception("Adoption failed to book the eight actual shop results exactly once.");
            foreach(var key in new[]{"next","pass","confirm","next","pass","confirm","next","close","confirm","exit-hold"}){
                Click(key);yield return new WaitForSecondsRealtime(.55f);
            }
            if(game.Mode!="final" || d.exit==null)throw new Exception("The opening trial did not reach quarter close.");
            Capture("06-quarter");File.WriteAllText(Path.Combine(output,"verified.txt"),decision.summary+"\n"+d.exit.value);
        }
    }
}
