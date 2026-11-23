using System.Linq;

namespace FirstCheque
{
    public static class NightNegotiation
    {
        public static bool Active(FundState s,string id)=>s!=null && s.version>=3 && s.batchSeed!=0 && id=="night";
        public static bool BuyerWeek(FundState s)=>(s.batchSeed&128)!=0;
        public static string Priority(FundState s)=>BuyerWeek(s)?"channel":"pilot";
        public static string Document(FundState s)=>BuyerWeek(s)?"采购会入场证":"续约验收单";
        public static string Voice(FundState s)=>BuyerWeek(s)?"周三只有一次机会见另一家连锁的采购。":"老店长还没签续约，冷柜的差额得先查清楚。";
        public static string Opening(FundState s)=>BuyerWeek(s)?
            "我把入场证带来了。三十家店里二十四家都是同一集团的，他们只肯签独家。另一家采购周三来看，以后就排不上了。今晚先去见谁？":
            "店长把这张续约单退回来了。昨天又多送六份面包，冷柜的余货到底谁点过，没人说得清。采购也约了今晚。你会先去哪边？";
        public static string AskLabel(FundState s)=>BuyerWeek(s)?"问问入场证上怎么少了个名字":"问问验收单上为什么没人签字";
        public static string Answer(FundState s)=>BuyerWeek(s)?
            "名单上只有我自己。对方要见能牵线的股东，好从另外三家店开始试。要是周三见不着采购，我只好回去谈那份独家。":
            "店长要的是一次真正的晚班。股东得和店员一起改那张单，第二天厨房才知道该送几份。光派人来讲一遍，他不肯续。";
        internal static ConversationOption InvestmentOffer(FundState s,ConversationOption original)
        {
            bool pilot=original.approach=="pilot";
            string answer;
            if(pilot)answer=BuyerWeek(s)?"你愿意陪店员改，我记住了。另一家连锁只在周三见我，我也得想想谁能帮忙牵线。":"要是你真来当股东，小田就有人一起试新单子了。给不给钱，你看明白再定。";
            else answer=BuyerWeek(s)?"这正是我缺的人。要是你决定投，再介绍我跟那家连锁谈试用。":"有人介绍新客户挺好。只是店长还在等我们改那张单子，这件事我也得有人帮。";
            return new ConversationOption{id=original.id,approach=original.approach,ifInvested=true,response=answer,
                label=pilot?"要是我投，我愿意陪店员改补货单。":"要是我投，我可以带你见另一家连锁。"};
        }
        internal static ConversationOption Reply(FundState s,ConversationOption original)
        {
            string answer;
            if(original.approach=="pilot")answer=BuyerWeek(s)?"去店里我当然愿意。可周三的采购会，谁能替我们把门推开？":"九点交班。小田留着那只冷柜，我把新旧两天的单都带上。";
            else answer=BuyerWeek(s)?"那我去留个座，三家门店的试点清单也带上。":"采购能等一晚。可要是老店长还是不签，明早的货我该按哪张单备？";
            return new ConversationOption{id=original.id,label=original.label,approach=original.approach,response=answer};
        }
        internal static int Fit(FundState s,string promise)=>promise==Priority(s)?15:promise=="autonomy"?4:1;
        internal static bool RequestedChange(FundState s,DealState d,string selected)=>
            Active(s,d.id) && d.nightNegotiation==2 && d.nightOfferPromise!=Priority(s) && selected==Priority(s);
        internal static string Feedback(FundState s,float amount,float equity,bool pledgeNeeded,bool priceNeeded,bool last)
        {
            string pledge;
            if(pledgeNeeded)pledge=BuyerWeek(s)?"周三得有人领我去见另一家的采购。":"冷柜那一栏，得有人陪小田改。";
            else pledge=BuyerWeek(s)?"你肯帮我牵线，这件事我认。":"你肯跟小田上晚班，这件事我认。";
            string price=priceNeeded?amount.ToString("0.#")+"万要"+equity.ToString("0.#")+"%，留给团队的股份太少。":"";
            if(last)return pledge+price+"时间到了，我去签迅流。";
            return pledge+price+(priceNeeded?"出资或股比也请重想。":"出资和股份可以照这张谈。")+"我等你到明天。";
        }
        internal static string Signed(FundState s,string promise)=>promise==Priority(s)?
            (BuyerWeek(s)?"沈禾把采购会入场证推给你。“周三十点，门口见。你来介绍我们。”":"沈禾在支票存根上写下门店地址。“九点交班，小田等你一起改那张单。”"):
            "沈禾看了看留下的股份，在你选的承诺旁边签了字。";
        static bool Delivered(FundState s,DealState d)=>BuyerWeek(s)?d.actions.Any(a=>a.id=="intro"):
            d.actions.Any(a=>a.id=="workshop" && a.score>=60);
        internal static double Value(FundState s,DealState d,bool hold,bool withActions=true)
        {
            if(!Active(s,d.id))return 0;
            bool kept=withActions && Delivered(s,d);
            double change=BuyerWeek(s)?(kept?18:-12):(kept?15:-15);
            return d.stake/100.0*change*(hold?1.3:1.0);
        }
        internal static string Quarter(FundState s,DealState d){
            if(!Active(s,d.id))return "";
            if(BuyerWeek(s))return Delivered(s,d)?"你带沈禾见到了新采购，三家试店付了款，她推掉了独家条款。":"采购会过了，三家试店的空位给了别人，第一家集团仍然要求独家。";
            return Delivered(s,d)?"店员用改过的单子交了班，店长把续约验收单签了。":"冷柜那栏仍没人能交代清楚，店长把续约押到了下季。";
        }
    }
}
