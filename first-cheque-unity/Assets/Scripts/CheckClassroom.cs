using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using Day=FirstCheque.SchoolRoster.Day;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        IEnumerator MoveBadge(int person,string destination)=>DragClassToken("student"+person,destination);
        IEnumerator DragClassToken(string name,string destination)
        {
            var desk=UnityEngine.Object.FindAnyObjectByType<SchoolDesk>();
            var badge=game.Targets().Single(t=>t.key==name);
            var slot=game.Targets().Single(t=>t.key==destination);
            Physics.SyncTransforms();
            Vector2 start=game.eye.WorldToScreenPoint(badge.GetComponent<Collider>().bounds.center);
            Vector2 end=game.eye.WorldToScreenPoint(slot.GetComponent<Collider>().bounds.center);
            if(game.Pick(start)!=badge)throw new Exception("The student's badge cannot be picked up.");
            float duration=classroomFilm?.85f:.15f,began=Time.unscaledTime;
            while(Time.unscaledTime-began<duration){
                float t=Mathf.SmoothStep(0,1,(Time.unscaledTime-began)/duration);
                desk.CarryBadge(badge.key,Vector2.Lerp(start,end,t),start);yield return null;
            }
            desk.CarryBadge(badge.key,end,start);Physics.SyncTransforms();var target=game.Pick(end);
            desk.ReleaseBadge();
            if(!target || !desk.DropBadge(badge.key,target.key))throw new Exception("The student's badge could not be dropped at "+destination);
            yield return new WaitForSecondsRealtime(.25f);
        }
        IEnumerator PlaceThreeHats(){
            yield return DragClassToken("schoolCrew1","seat1_2");
            Click("schoolCrew2");Click("schoolCrew3");
        }
        IEnumerator CheckClassroom()
        {
            var flags=Environment.GetCommandLineArgs();
            bool keep=flags.Contains("--classroom-keep"),force=flags.Contains("--classroom-override");
            bool earlier=flags.Contains("--classroom-earlier"),later=flags.Contains("--classroom-later");
            bool changesOrder=earlier || later;
            yield return new WaitForSecondsRealtime(.6f);yield return StartCheckedSeason();
            var fund=game.book.fund;
            SchoolRoster Read()=>SchoolRoster.Restore(fund.batchSeed,Fund.SchoolSignup(fund),game.book.schoolSchedule);
            if(flags.Contains("--resume-classroom")){
                var saved=Read();
                if(game.Mode!="schoolDesk" || saved==null || saved.CallsLeft!=1 || !saved.Confirmed(2,Day.Saturday) || saved.SeatOf(2)!=Day.Tuesday)
                    throw new Exception("Lost Song's agreement or moved her seat before the badge was placed.");
                Capture("continued");File.WriteAllText(Path.Combine(output,"resumed.txt"),"Same remaining call, original Tuesday seat and confirmed Saturday after restart.");yield break;
            }
            foreach(var key in new[]{"back","pass","confirm","next","pass","confirm","next","talk","curriculum","terms"}){
                Click(key);yield return new WaitForSecondsRealtime(.45f);
            }
            Click("amount",10);if(Financing.Active(fund))Click("share",-2);
            Click("promise-autonomy");Click("sign");yield return new WaitForSecondsRealtime(1);
            var deal=Fund.Deal(fund,"class");
            if(deal.status!="owned" || deal.commitment!="autonomy")throw new Exception("Missing school investment.");
            if(earlier){
                Click("decision");yield return new WaitForSecondsRealtime(.55f);
                Click("student0");Click("seat1_2");Click("schoolAsk");yield return MoveBadge(0,"seat1_2");
                Click("schoolBack");yield return new WaitForSecondsRealtime(.5f);
            }
            // Only Lu's group goes live. A result observed in Xu's trial cannot book her a seat.
            Click("edit");yield return new WaitForSecondsRealtime(.55f);Click("mode");Click("guard");Click("test");
            float until=Time.unscaledTime+20;
            while(!game.Targets().Any(p=>p.key=="pilot1") && Time.unscaledTime<until)yield return null;
            Click("pilot1");yield return new WaitForSecondsRealtime(.55f);Click("manage");yield return new WaitForSecondsRealtime(.45f);
            var form=Fund.SchoolSignup(fund);
            if(form.xu!=SchoolRoster.XuForm.NoRecord || form.xuTrial!=SchoolRoster.XuForm.Waitlisted || form.appliedMask!=2)
                throw new Exception("The applied group or the separation of Xu's trial from her enrolment was lost.");
            Click("decision");yield return new WaitForSecondsRealtime(.65f);Capture("01-room");
            float beforeCash=fund.cash;int beforeDays=fund.time;
            if(changesOrder){
                if(later){
                    Click("student0");Click("seat1_2");Click("schoolAsk");yield return MoveBadge(0,"seat1_2");
                }
                if(Read().CallsLeft!=1 || Read().SeatOf(0)!=Day.Tuesday || !Read().Confirmed(0,Day.Tuesday))
                    throw new Exception("Switching workshops erased Xu's existing booking or refunded a phone call.");
                yield return MoveBadge(0,"schoolWait");
                Click("student2");Click("seat3_0");Click("schoolAsk");yield return MoveBadge(2,"seat3_0");
                yield return PlaceThreeHats();
            }else if(force){
                yield return MoveBadge(2,"schoolWait");yield return PlaceThreeHats();
            }else if(keep){
                Click("student0");Click("seat3_0");Click("schoolAsk");
                if(Read().Confirmed(0,Day.Saturday))throw new Exception("Xu accepted a lesson she cannot attend.");
                Click("seat1_2");Click("schoolAsk");yield return MoveBadge(0,"seat1_2");Click("schoolCrew1");
            }else{
                Click("student2");Click("seat3_0");Click("schoolAsk");Capture("02-phone");
                game.KeepCheckSave("schoolDesk");
                if(Read().SeatOf(2)!=Day.Tuesday)throw new Exception("A phone call took the badge out of Tuesday's room.");
                yield return MoveBadge(2,"seat3_0");yield return PlaceThreeHats();
            }
            var before=Read();if(before==null || fund.time!=beforeDays || fund.cash!=beforeCash)throw new Exception("Charged before signing.");
            if(!keep && before.CrewDesk(0)!=2)throw new Exception("Chen's helmet was not left at the selected third desk.");
            Click("schoolReview");yield return new WaitForSecondsRealtime(.45f);Capture("03-before-signing");
            bool overrules=force || changesOrder;
            Click(overrules?"schoolOverride":"schoolSign");yield return new WaitForSecondsRealtime(2.8f);Capture("04-class");
            var record=deal.actions.Single(a=>a.id=="decision");
            if(fund.time!=beforeDays-1 || fund.cash!=beforeCash || Fund.OverruledTeam(deal)!=overrules || record.changes==null ||
                !record.changes.Any(l=>l.Contains("许宁")) || before.WarehouseSeats!=(keep?1:3))
                throw new Exception("The actual roll call or teacher's signature was not recorded.");
            if(game.Mode!="schoolLesson" || game.book.lessonDay!=1)throw new Exception("The first practical lesson did not open.");
            string closedBook=JsonUtility.ToJson(fund);
            Click("desk0");yield return new WaitForSecondsRealtime(.45f);
            Click("lessonWed");yield return new WaitForSecondsRealtime(classroomFilm?1.7f:.7f);
            if(game.book.lessonDay!=2)throw new Exception("The Wednesday lesson was not selected.");
            Click("desk0");yield return new WaitForSecondsRealtime(.4f);
            Click("lessonSat");yield return new WaitForSecondsRealtime(classroomFilm?1.7f:.7f);Click("desk0");
            if(game.book.lessonDay!=3 || JsonUtility.ToJson(fund)!=closedBook)throw new Exception("Visiting a classroom changed the signed result.");
            Capture("04-saturday");
            Click("schoolDone");yield return new WaitForSecondsRealtime(.45f);Click("seats");yield return new WaitForSecondsRealtime(.55f);
            if(game.Mode!="schoolLesson" || game.book.lessonDay!=3 || game.Targets().Any(t=>t.key=="schoolSign" || t.key=="schoolReview"))
                throw new Exception("Reopening the signed classroom lost its day or allowed signing again.");
            Click("schoolDone");yield return new WaitForSecondsRealtime(.45f);
            foreach(var key in new[]{"next","close","confirm","exit-hold"}){
                Click(key);yield return new WaitForSecondsRealtime(.55f);
            }
            if(game.Mode!="final" || deal.fulfilled==overrules || deal.exit==null || deal.actions.Count(a=>a.id=="decision")!=1)
                throw new Exception("Quarter close dropped teacher consent or booked the class twice.");
            Capture("05-quarter");
            File.WriteAllText(Path.Combine(output,"verified.txt"),record.summary+"\n"+string.Join("\n",record.changes)+"\nNet asset value "+Fund.Report(fund).nav);
        }
    }
}
