using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        IEnumerator DragYard(string from,string to,bool useFrontOfBox=false)
        {
            var source=game.Targets().Single(t=>t.key==from);
            var dest=game.Targets().Single(t=>t.key==to);
            Physics.SyncTransforms();
            Vector2 a=game.eye.WorldToScreenPoint(source.GetComponent<Collider>().bounds.center);
            if(useFrontOfBox){
                foreach(var x in new[]{-.23f,0f,.23f}){
                    var mark=source.transform.TransformPoint(new Vector3(x,.15f,-.327f));
                    a=game.eye.WorldToScreenPoint(mark);
                    if(game.Pick(a)!=source)throw new Exception("Front paper label obscured: "+from+" by "+game.Pick(a)?.key);
                }
            }
            Vector2 b=game.eye.WorldToScreenPoint(dest.GetComponent<Collider>().bounds.center);
            if(game.Pick(a)!=source || game.Pick(b)!=dest)throw new Exception("Blocked yard drag "+from+" to "+to);
            bool monday=game.Mode=="firstMonday";
            void Carry(Vector2 at){if(monday)game.MondayCarry(from,at);else game.YardCarry(from,at);}
            float start=Time.unscaledTime,duration=yardFilm || mondayFilm?.7f:.16f;
            while(Time.unscaledTime-start<duration){
                float t=Mathf.SmoothStep(0,1,(Time.unscaledTime-start)/duration);
                Carry(Vector2.Lerp(a,b,t));yield return null;
            }
            Carry(b);var found=game.Pick(b);game.YardRelease();
            if(!found || found!=dest || !(monday?game.MondayDrop(from,found.key):game.YardDrop(from,found.key)))
                throw new Exception("Unusable yard drop "+to);
            yield return new WaitForSecondsRealtime(.35f);
        }
        IEnumerator YardPress(params string[] keys)
        {
            foreach(var key in keys){Click(key);yield return new WaitForSecondsRealtime(key=="sign"?1.1f:yardFilm?.68f:.42f);}
        }
        void CheckYardTool(string key)
        {
            var tool=game.Targets().Single(t=>t.key==key);
            Physics.SyncTransforms();
            foreach(float x in new[]{-.14f,0f,.14f}){
                var at=game.eye.WorldToScreenPoint(tool.transform.TransformPoint(new Vector3(x,.065f,.035f)));
                if(game.Pick(at)!=tool)throw new Exception(key+" is obscured by "+game.Pick(at)?.key+" at "+at);
            }
        }
        IEnumerator CheckYard()
        {
            var args=Environment.GetCommandLineArgs();
            bool monday=args.Contains("--monday-check");
            bool empty=args.Contains("--yard-empty"),pair=monday || args.Contains("--yard-pair"),resume=args.Contains("--resume-yard");
            yield return new WaitForSecondsRealtime(.65f);
            yield return StartCheckedSeason();
            var s=game.book.fund;var deal=Fund.Deal(s,"class");
            if(args.Contains("--resume-monday")){
                var saved=FirstMonday.Restore(s,deal.mondayDraft);
                if(game.Mode!="firstMonday" || saved?.Current?.Person!=0 || saved.Current.Status!=FirstMonday.Presence.Arrived ||
                    saved.Current.Time!=1 || !saved.Current.StudentChecked || saved.Current.Loaded)
                    throw new Exception("Xu or her partially inspected carton missing on reload");
                Capture("mid-shift");File.WriteAllText(Path.Combine(output,"resumed.txt"),"Restored Xu at the bench, first bell, before adding six gloves to her held carton.");yield break;
            }
            PlacementRun Read()=>PlacementRun.Restore(s.batchSeed,Fund.SignedSchoolRoster(s),deal.yardDraft);
            if(resume){
                var saved=Read();
                if(game.Mode!="yard" || saved?.Person!=0 || saved.Left!=2 || !saved.Tang || !saved.Examined(0) || saved.Examined(1))
                    throw new Exception("Mid-examination save did not restore the real carton or the apprentice.");
                Capture("mid-examination");File.WriteAllText(Path.Combine(output,"resumed.txt"),"Xu, day shift, two windows left, first box examined; restored in the yard.");yield break;
            }
            yield return YardPress("back","pass","confirm","next","pass","confirm","next","talk","placement","terms","promise-channel","sign");
            if(deal.status!="owned")throw new Exception("School contract not signed.");
            int before=s.time;float cash=s.cash;
            yield return YardPress("op-employers");
            if(game.Mode!="yardBrief" || s.time!=before)throw new Exception("Charged for reading visit invitation.");
            yield return YardPress(empty || pair?"yardSolo":"yardTang");
            if(game.Mode!="yard" || s.time!=before-2 || s.cash!=cash)throw new Exception("Unexpected time or cash at departure.");
            Capture("01-yard");
            if(!empty){
                yield return YardPress("yardPerson0","yardEvening");
                if(Read().Person>=0 || Read().Left!=3)throw new Exception("Xu was sent to a shift she refused.");
                yield return YardPress("yardDay");yield return DragYard("yardGun","yardTest");yield return YardPress("yardBox0");
                var run=Read();if(run.Person!=0 || !run.Ready(0) || run.Left!=(pair?3:2) || !run.Examined(0))throw new Exception("No real induction or parcel inspection.");
                game.KeepCheckSave("yard");Capture("02-open");
                CheckYardTool("yardBag0");CheckYardTool("yardGun");
                yield return DragYard("yardBox0","yardDispatch",true);yield return YardPress("yardBox1");yield return DragYard("yardBox1","yardHold",true);
                if(!pair){
                    yield return DragYard("yardSpare","yardBox1");yield return YardPress("yardBox1","yardDispatch");
                    run=Read();
                    if(!run.Conforms(1) || !run.Examined(1) || run.At(1)!=PlacementRun.Bay.Dispatch)
                        throw new Exception("Adding a bag and resubmitting the carton did not alter its actual contents and lane.");
                }
                Capture("03-cargo");yield return YardPress("yardGun","yardLearner");
                if(pair){
                    yield return YardPress("yardPerson2","yardEvening","yardGun","yardTest","yardBox0","yardHold","yardBox1","yardDispatch","yardGun","yardLearner");
                    if(Read().Filled!=2 || Read().Left!=0)throw new Exception("The evening demonstration did not create a second personal appointment.");
                }
            }
            if(game.Mode=="yard")yield return YardPress("yardFinish");
            if(game.Mode=="yardClose")yield return YardPress("yardConfirm");
            var receipt=deal.actions.Single(a=>a.id=="employers");
            if(deal.fulfilled!=pair || receipt.changes==null || s.time!=before-2 || s.cash!=cash || deal.yardDeparted ||
                !empty && (!receipt.changes[0].Contains("许宁") || !receipt.changes[0].Contains(pair?"1箱":"2箱") || !receipt.changes[1].Contains("许宁因工时冲突")))
                throw new Exception("Incorrect personal trial or fund receipt.");
            Capture("04-receipt");
            if(monday){yield return CheckMonday(args.Contains("--monday-freight"));yield break;}
            yield return YardPress("next","close","confirm","exit-hold");
            if(game.Mode!="final" || deal.exit==null || deal.actions.Count(a=>a.id=="employers")!=1)
                throw new Exception("Season ended without the unique placement receipt.");
            Capture("05-quarter");File.WriteAllText(Path.Combine(output,"verified.txt"),receipt.summary+"\n"+string.Join("\n",receipt.changes)+"\nNAV "+Fund.Report(s).nav);
        }
    }
}
