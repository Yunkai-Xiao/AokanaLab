using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class StudioCheck
    {
        IEnumerator MondayPress(params string[] keys){
            foreach(var key in keys){Click(key);yield return new WaitForSecondsRealtime(mondayFilm?.85f:.48f);}
        }
        IEnumerator CheckMonday(bool freight)
        {
            var s=game.book.fund;var school=Fund.Deal(s,"class");
            var friday=school.actions.Single(a=>a.id=="employers");
            string original=JsonUtility.ToJson(friday);
            float cash=s.cash;int days=s.time;
            FirstMonday Read()=>FirstMonday.Restore(s,school.mondayDraft);
            yield return MondayPress("firstMonday");
            if(s.time!=days || school.mondayStarted)throw new Exception("Reading invitation used a workday");
            yield return MondayPress("monDepart");
            var r=Read();
            if(s.time!=days-1 || s.cash!=cash || r?.Current?.OldContent!=6 || r.Current.Student!="许宁" || r.Current.OldBox!=1)
                throw new Exception("Missing Friday's actual held glove carton");
            Capture("mon-01-gate");
            if(freight){
                yield return MondayPress("monBox","monShelf","monBox","monBox","monTruck");
                yield return new WaitForSecondsRealtime(1.45f);
                var parked=game.Targets().Single(t=>t.key=="monTruck");
                if(parked.GetComponentsInChildren<Transform>().Any(t=>t.name=="已交接货箱"))
                    throw new Exception("The second truck carries the carton that was shipped on the first truck");
                Capture("mon-02-second-truck");yield return MondayPress("monPhone","monRebook");
            }else{
                yield return DragYard("monStudent","monGate");yield return MondayPress("monStudent","monBox");
                if(Read().Current.Status!=FirstMonday.Presence.Arrived || !Read().Current.StudentChecked)
                    throw new Exception("Did not pick up or work with Xu");
                game.KeepCheckSave("firstMonday");Capture("mon-02-xu");
                yield return DragYard("monShelf","monBox");yield return MondayPress("monGun","monStudent");
            }
            if(Read().Shifts[0].Independent==freight || Read().Shifts[0].RanFirstTruck!=freight)
                throw new Exception("Escort and first-van service led to identical handling");
            yield return MondayPress("monEnter");
            if(Read().Current?.OldContent!=71 || Read().Current.Student!="宋敏")
                throw new Exception("The late shift lost its real A71 parcel or trainee");
            yield return MondayPress("monStudent","monBox");yield return DragYard("monOriginal","monBox");
            yield return MondayPress("monGun","monStudent");
            Capture("mon-03-evening");
            if(!Read().Finished)yield return MondayPress("monNext","monEnd");
            yield return MondayPress("monFile");
            var receipt=school.actions.Single(a=>a.id=="firstMonday");
            if(JsonUtility.ToJson(friday)!=original || !school.fulfilled || school.mondayStarted ||
                receipt.cost!=0 || s.cash!=cash || s.time!=days-1 ||
                !receipt.summary.Contains(freight?"到岗1人":"到岗2人") || receipt.changes.Length!=2)
                throw new Exception("Incorrect attendance, duplicated school income, or altered original contract");
            Capture("mon-04-receipt");
            yield return MondayPress("monSlip1","back","next","close","confirm","offerRecords","recordNext","recordBack");
            if(game.Mode!="exit" || school.exit!=null)throw new Exception("Reading the offer attachments signed the sale");
            yield return MondayPress("exit-hold");
            if(game.Mode!="final" || school.exit==null)throw new Exception("Monday receipt did not survive quarter close");
            Capture("mon-05-quarter");
            File.WriteAllText(Path.Combine(output,"verified.txt"),receipt.summary+"\n"+string.Join("\n",receipt.changes)+"\nNAV "+Fund.Report(s).nav);
        }
    }
}
