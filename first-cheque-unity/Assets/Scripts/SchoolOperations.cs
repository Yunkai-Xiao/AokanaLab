using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        SchoolDesk schoolDesk;

        void OpenSchoolDesk()
        {
            if(!Fund.UsesSchoolRoster(S,C.id) || D.status!="owned"){Advance();return;}
            if(WorkRecord("decision")!=null){
                if(Fund.SignedSchoolRoster(S)==null)OpenReport("decision");else Goto("schoolLesson");
                return;
            }
            var signup=Fund.SchoolSignup(S);
            var plan=SchoolRoster.Resume(S.batchSeed,signup,book.schoolSchedule);
            if(plan==null)plan=new SchoolRoster(S.batchSeed,signup);
            Prepare("class","bench",null);
            schoolDesk=new GameObject("见习社实操教室").AddComponent<SchoolDesk>();
            schoolDesk.transform.SetParent(playerObjects,false);
            void SavePlan(){book.schoolSchedule=plan.Snapshot();Save();}
            SavePlan();
            schoolDesk.Open(eye,plan,SavePlan,overrule=>{
                var result=Fund.ApplySchoolRoster(S,plan.Snapshot(),overrule);
                if(result.ok){SavePlan();Chime();}
                return result;
            },()=>Goto("site"),()=>keyboardTarget?keyboardTarget.key:"",()=>{
                book.lessonDay=1;Goto("schoolLesson");
            });
        }
    }
}
