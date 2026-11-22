using System.Linq;

namespace FirstCheque
{
    public partial class FloorGame
    {
        OwnerDecisionCase FieldCase => OwnerDecisionCase.For(C.id);
        FundAction WorkRecord(string id) => D.actions.Find(a => a.id == id);
        string ProductJob => C.id == "night" ? "改晚班盘点单" : C.id == "clear" ? "改净水器样机" : "改夜校报名流程";
        string ReturnLabel => S.phase == "deal" ? "回去见下一位创始人" : "回办公室安排剩下的日程";
        static string Expense(int days, int cash) => days+"天，"+cash+"万元";

        internal static string SignedPledge(Company company, DealState deal)
        {
            var promise=company.commitments.FirstOrDefault(p=>p.id==deal.commitment);
            return promise?.label ?? "未记录";
        }
        internal static string PledgeStatus(DealState deal)
        {
            if(deal.fulfilled) return "已兑现";
            if(deal.commitment=="autonomy"){
                if(deal.actions.Any(a=>a.id=="decision" && a.release=="expand"))return "未守约";
                return "团队保有决定权";
            }
            return "待兑现";
        }
        string PledgeLine => "签约承诺："+SignedPledge(C,D)+"（"+PledgeStatus(D)+"）";
        string TiesToPledge(string type) => !D.fulfilled && D.commitment==type ? "，可兑现承诺" : "";

        void ProductChoice()
        {
            bool done=WorkRecord("workshop")!=null;
            string label=done?"查看产品改动和试用结果":"亲手"+ProductJob+"　采用时花"+Expense(Fund.WorkshopTime,Fund.WorkshopCost)+TiesToPledge("pilot");
            Reply("edit",label,()=>{
                if(done) OpenReport("workshop"); else Goto("bench");
            });
        }
        void FieldChoice()
        {
            bool done=WorkRecord("decision")!=null;
            Reply("decision",done?"回看已经定下的方案":"和"+C.founder+"一起"+FieldCase.title,()=>{
                if(done)OpenReport("decision");else Goto("ownerDecision");
            });
        }
        void GrowthChoice(GrowthOption job)
        {
            bool done=WorkRecord(job.id)!=null;
            string label=done?"查看结果："+job.label:job.label+"　"+Expense(job.time,job.cost)+TiesToPledge(job.promise);
            Reply("op-"+job.id,label,()=>{
                if(done){OpenReport(job.id);return;}
                var result=Fund.Operate(S,C.id,job.id);
                if(!result.ok){Notice(result.message);return;}
                OpenReport(job.id);
            });
        }
        void OpenReport(string id)
        {
            book.note=id;
            Goto("ownerReport");
        }
        void OwnerDecision()
        {
            var previous=WorkRecord("decision");
            if(previous!=null){OpenReport(previous.id);return;}
            Prepare(C.id,"person",C.id);
            bool ready=Fund.HasFieldEvidence(D);
            var job=FieldCase;
            string context=ready?(D.evidence.Any(e=>e!=null && e.insight=="product")?"你"+job.clue+"，知道哪一步容易出岔子。":"你改过的那一版已经有人试过了，真要扩大规模，咱们手里也有个底。") :
                C.id=="night"?"我们也可以先改盘点单，让店员试过，再定八家一起开会不会太赶。":
                C.id=="clear"?"要是心里没底，我们可以先去工作台，看看换滤芯到底难在哪儿。":
                "要是拿不准，可以先陪学员报一次名，再看周二的座位能不能让出来。";
            if(D.commitment=="autonomy")context+="签约时说好这事由我们定。接下大单，就算你替团队拍板了。";
            Say(C.founder,job.question+"\n"+context);
            Reply("steady",job.steady+"　"+Expense(job.steadyDays,job.steadyCash),()=>ResolveDecision("steady"));
            Reply("expand",job.expand+"　"+Expense(job.expandDays,job.expandCash),()=>ResolveDecision("expand"));
            Reply("back","先保留两种方案，回现场看看",()=>Goto("site"));
        }
        void ResolveDecision(string choice)
        {
            var result=Fund.Decide(S,C.id,choice);
            if(!result.ok){Notice(result.message);return;}
            OpenReport("decision");
        }
        void OwnerReport()
        {
            var action=WorkRecord(book.note)??D.actions.LastOrDefault();
            if(action==null){Goto("site");return;}
            Prepare(C.id,"meeting",C.id);
            Say(C.name+"　"+action.label,action.summary+"\n这件事花了"+Expense(action.time,action.cost)+"。"+PledgeLine+"。");
            Reply("manage","留在"+C.name+"，安排下一件事",()=>Goto("site"));
            Reply("next",ReturnLabel,Advance);
        }
        GuideStep OwnerGuideForStage()
        {
            switch(Mode)
            {
                case "receipt":
                    if(D.status=="owned")return new GuideStep("签约后的第一件事", "点下方选项开始工作，也可以稍后再来。");
                    return new GuideStep("会面结束", "点下方选项继续本季日程。");
                case "site":return new GuideStep(C.name+"的经营安排","选一件想亲自做的事。做过的可以随时回看。");
                case "partners":return new GuideStep("安排剩下的日程","点公司名称去现场，或选最后一项继续本季日程。");
                case "ownerDecision":return new GuideStep("你准备怎么定？","第一种方案留时间给团队，第二种先争取本季收入。");
                case "ownerReport":return new GuideStep("看这次行动的结果","继续留在公司，或回办公室安排其他事。");
                default:return new GuideStep("安排工作","点下方选项继续。");
            }
        }
    }
}
