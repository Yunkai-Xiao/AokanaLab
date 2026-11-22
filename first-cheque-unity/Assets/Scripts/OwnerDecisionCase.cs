namespace FirstCheque
{
    // A signed founder brings one concrete operating decision to the investor each season.
    public sealed class OwnerDecisionCase
    {
        public readonly string title, question, steady, expand, steadyResult, readyResult, rushedResult, clue;
        public readonly int steadyDays, steadyCash, expandDays, expandCash;

        OwnerDecisionCase(string title, string question, string steady, int steadyDays, int steadyCash,
            string expand, int expandDays, int expandCash, string steadyResult, string readyResult,
            string rushedResult, string clue)
        {
            this.title = title; this.question = question;
            this.steady = steady; this.steadyDays = steadyDays; this.steadyCash = steadyCash;
            this.expand = expand; this.expandDays = expandDays; this.expandCash = expandCash;
            this.steadyResult = steadyResult; this.readyResult = readyResult;
            this.rushedResult = rushedResult; this.clue = clue;
        }

        static readonly OwnerDecisionCase Bakery = new OwnerDecisionCase(
            "给八家新店排上线时间", "客户想让八家店同一天开始用软件。只有两个人能教店员。你跟我排一排，第一批开几家？",
            "让店长先选两家试开", 2, 1, "八家同期开通，加派人手值晚班", 1, 2,
            "两家店先用了起来。店长发现冷柜标签容易看错，改好标签才轮到下一批。其余六家当季还没开始付月费。",
            "你带着从晚班摸清的交接办法，让八家店按同一张清单开通。客户付了首月全款，店员也能自己交班了。",
            "八家店的首月月费进了账。不过，两位同事一个晚上跑不完八家，几位店长要求下月上门补课。", "跟过关店晚班");
        static readonly OwnerDecisionCase Filter = new OwnerDecisionCase(
            "敲定首批交货数量", "经销商想一次拿三百台赶上促销。我想先看头一批装进用户家里会怎么样。你准备在交货单上写多少？",
            "先交三十台，余下由工程组放行", 2, 2, "接下三百台，出钱派师傅驻店", 1, 3,
            "前三十户装好后，工程组把锁扣检查写进了出厂清单。首批货款少了些，后续每批都有据可查。",
            "师傅照着你在试装时查明的扣合问题逐台演示。三百台按时交货，经销商留下了下一批的货架位置。",
            "三百台赶上了促销。售后又接到几通滤芯没扣牢的电话，师傅只好留下来返工。", "跟过售后回访");
        static readonly OwnerDecisionCase School = new OwnerDecisionCase(
            "定下夜校的新班表", "仓库想包下周二晚班，款可以先付。可好几个轮班的老学员只剩周二有空。你跟我把这张班表定下来吧。",
            "请老师留出散报学员的席位", 2, 1, "接下整班订单，另开周末补课", 1, 2,
            "老师保住了轮班学员的座位。企业只买了部分席位，老学员却陆续报了下一期。",
            "你按已摸清的排班逐个调课。企业付了包班款，轮班学员也约到了能来的补课时间。",
            "企业付了包班款，但有的轮班学员周末也要值班。班主任只能先给他们留着学费，等下期再约。", "旁听过学员选班");

        public static OwnerDecisionCase For(string id)
        {
            switch(id)
            {
                case "night": return Bakery;
                case "clear": return Filter;
                case "class": return School;
                default: return null;
            }
        }
    }
}
