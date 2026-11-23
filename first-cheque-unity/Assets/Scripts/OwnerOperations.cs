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
                if(Fund.OverruledTeam(deal))return "未守约";
                return "团队保有决定权";
            }
            return "待兑现";
        }
        string PledgeLine => "签约承诺："+SignedPledge(C,D)+"（"+PledgeStatus(D)+"）";
        string TiesToPledge(string type) => !D.fulfilled && D.commitment==type ? "，可兑现承诺" : "";

        void ProductChoice()
        {
            bool done=WorkRecord("workshop")!=null;
            string label=done?"查看产品改动和试用结果":"亲手"+ProductJob+"　试做免费，试行"+Expense(Fund.WorkshopDays(false),Fund.WorkshopCash(false))+TiesToPledge("pilot");
            Reply("edit",label,()=>{
                if(done) OpenReport("workshop"); else Goto("bench");
            });
        }
        void ShiftChoice()
        {
            var record=WorkRecord("shift");
            string job=C.id=="night"?"和店员一起盘货":C.id=="clear"?"和师傅一起交机":"去报名处接班";
            Reply("counter",record==null?job+"　交班入账占1天":"翻看这班的交接记录",()=>{
                if(record!=null)OpenReport("shift");else Goto("counter");
            });
        }
        void FieldChoice()
        {
            bool done=WorkRecord("decision")!=null;
            string label=Fund.UsesSchoolRoster(S,C.id)?(done?"翻看唐蕙的实操课点名册":"和唐蕙排实操课　签班表占1天"):
                Fund.UsesOpeningBoard(S,C.id)?(done?(S.version>=5?"八店交班记录和次晨回访":"翻看八家店的交班记录"):"和沈禾给八家店排班　试排免费，采用花"+Expense(Fund.OpeningDays,Fund.OpeningCash)):
                done?"回看已经定下的方案":"和"+C.founder+"一起"+FieldCase.title;
            Reply("decision",label,()=>{
                if(done)OpenReport("decision");else Goto("ownerDecision");
            });
        }
        void OpenOpeningOrReport(){
            if(!Fund.UsesOpeningBoard(S,C.id)){Goto("ownerDecision");return;}
            if(WorkRecord("decision")!=null){OpenReport("decision");return;}
            if(D.status!="owned"){Advance();return;}
            OpeningBoard();
        }
        void OpenMorningOrReport(){
            if(C.id!="night" || D.status!="owned"){Advance();return;}
            if(WorkRecord("openingFollowup")!=null){OpenReport("openingFollowup");return;}
            if(WorkRecord("decision")==null){Goto("site");return;}
            if(S.time<OpeningFollowup.Days){
                OpenReport("decision");Notice("本季没有剩余工作日，陈楠排不出这趟回访。");return;
            }
            if(OpeningFollowup.FromAdopted(book)==null){
                OpenReport("decision");Notice("这份回执缺少可核对的原始排班，仍可翻看昨晚的交班记录。");return;
            }
            MorningBoard();
        }
        OpeningRun OpeningDraft()=>OpeningRun.Restore(book.opening);
        void SaveOpening(OpeningRun run){
            if(Mode!="opening" || run==null || WorkRecord("decision")!=null)return;
            book.opening=run.Snapshot();Save();
        }
        void AdoptOpening(OpeningRun run){
            if(Mode!="opening")return;
            var result=Fund.ApplyOpening(S,run);
            if(!result.ok){Notice(result.message);return;}
            book.opening=run.Snapshot();OpenReport("decision");Chime();
        }
        void OpeningDetails(FundAction action,int page){
            Prepare(C.id,"meeting",C.id);
            Say("夜航交班单　"+(page+1)+"/2",string.Join("\n",action.changes.Skip(page*4).Take(4)));
            Reply("turnShops",page==0?"看另外四家":"翻回前四家",()=>OpeningDetails(action,1-page));
            Reply("back","收起交班单",()=>OpenReport("decision"));
        }
        void ReworkChoice(){
            bool done=WorkRecord("rework")!=null;
            Reply("rework",done?"查看这批锁扣的返工单":"给工程组拨款换整批锁扣　2天，9万元",()=>{
                if(!done){
                    var result=Fund.ReworkBatch(S);
                    if(!result.ok){Notice(result.message);return;}
                }
                OpenReport("rework");
            });
        }
        void GrowthChoice(GrowthOption job)
        {
            if(job.id=="employers" && Fund.UsesYard(S,C.id)){YardChoice();return;}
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
            bool ready=Fund.ReadyToExpand(S,D);
            var job=FieldCase;
            string context=ready?(D.evidence.Any(e=>e!=null && e.insight=="product")?"你"+job.clue+"，知道哪一步容易出岔子。":"你改过的那一版已经有人试过了，真要扩大规模，咱们手里也有个底。") :
                C.id=="night"?"我们也可以先改盘点单，让店员试过，再定八家一起开会不会太赶。":
                C.id=="clear"?"要是心里没底，我们可以先去工作台，看看换滤芯到底难在哪儿。":
                "要是拿不准，可以先陪学员报一次名，再看周二的座位能不能让出来。";
            if(BatchCase && S.batchReading>0)context=ClearBatch.ChequeNote(S)+(WorkRecord("rework")!=null?"这批已经换过锁扣，发货前又做了一遍保压。":
                S.batchReading==3?"现在要定的是，要不要先停线换掉这批锁扣，再答应经销商发货。":"经销商还等着我们定发货日期。");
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
            if(action.release=="firstShift"){MondayReport(action);return;}
            if(action.release=="placement"){YardReport(action);return;}
            if(action.id=="openingFollowup" && action.changes?.Length>=3){
                Say("陈楠　次晨交班回执",action.changes[0]+"\n"+action.changes[1]);
                Reply("morningCall","翻看电话和其他门店的回执",()=>OtherMorningReports(action,2));
                Reply("decision","翻回昨晚的八店交班单",()=>OpenReport("decision"));
                Reply("manage","留在夜航，安排下一件事",()=>Goto("site"));
                Reply("next",ReturnLabel,Advance);return;
            }
            string nextPledge="";
            if(action.id=="shift" && D.commitment=="pilot" && !D.fulfilled){
                nextPledge=C.id=="night"?"你已经陪店员盘过货。还差改一版盘点单，交给他们试用。":
                    C.id=="clear"?"交机时的问题看过了。还差改一版样机，请用户试换滤芯。":
                    "报名处的忙你帮过了。还差改一版选班流程，请学员试用。";
                ProductChoice();
            }
            string morningMessage="";
            if(action.release=="opening" && !string.IsNullOrEmpty(action.openingReceiptId)){
                if(WorkRecord("openingFollowup")!=null)Reply("morning","翻到陈楠次晨回访的回执",()=>OpenReport("openingFollowup"));
                else if(S.time<OpeningFollowup.Days)morningMessage="本季没有剩余工作日，明早排不出人回访。";
                else if(OpeningFollowup.FromAdopted(book)!=null)
                    Reply("morning",book.morning?.onSite==true?"接着做陈楠的次晨回访":"安排陈楠明早回访一家店　确认入账占1天",()=>Goto("morning"));
            }
            Say(C.name+"　"+action.label,action.summary+"\n这件事花了"+Expense(action.time,action.cost)+"。"+PledgeLine+"。"+nextPledge+morningMessage);
            if(action.release=="opening" && action.changes?.Length==8)
                Reply("shops","翻看八家店各自的交班记录",()=>OpeningDetails(action,0));
            if(action.release=="schoolRoster" && Fund.UsesSchoolRoster(S,C.id) && action.schoolPlan?.entries!=null)
                Reply("seats","回教室翻点名册，看看大家坐在哪儿",()=>Goto("schoolDesk"));
            Reply("manage","留在"+C.name+"，安排下一件事",()=>Goto("site"));
            Reply("next",ReturnLabel,Advance);
        }
        void OtherMorningReports(FundAction action,int index){
            Prepare(C.id,"meeting",C.id);
            Say("其他门店的回执　"+(index-1)+"/"+(action.changes.Length-2),action.changes[index]);
            if(index+1<action.changes.Length)Reply("nextStore","下一张门店回执",()=>OtherMorningReports(action,index+1));
            if(index>2)Reply("previousStore","上一张门店回执",()=>OtherMorningReports(action,index-1));
            Reply("back","合上门店回执",()=>OpenReport("openingFollowup"));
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
                case "opening":return new GuideStep("轮到哪家店交班？","按交班时段安排林晗和陈楠。试排不收费，全部走完后可采用，或从头换一种排法。");
                case "schoolDesk":return new GuideStep("把周二的实操位留给谁？","看看报名底单，问好能来的时段，再把名牌放到工位。");
                case "morning":
                    if(book.morning?.finished==true)return new GuideStep("回访做完了","核对门店签收和店员交班结果。确认后占一个工作日，不另扣款。");
                    if(book.morning?.onSite==true)return new GuideStep("陈楠只有十五分钟","看设备提示或货签，再决定赶这班车还是留时间给店员亲手做。");
                    return new GuideStep("明早先去哪家？","出发前可以换店，也能通知另一家先用纸单。现场过程会保存，确认结果时占一个工作日。");
                case "ownerReport":return new GuideStep("看这次行动的结果","继续留在公司，或回办公室安排其他事。");
                default:return new GuideStep("安排工作","点下方选项继续。");
            }
        }
    }
}
