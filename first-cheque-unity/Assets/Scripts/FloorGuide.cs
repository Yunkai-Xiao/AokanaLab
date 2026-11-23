using System.Linq;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        internal struct GuideStep
        {
            public readonly string title, action, target;
            public GuideStep(string title, string action, string target = null)
            {
                this.title = title;
                this.action = action;
                this.target = target;
            }
        }

        GuideStep cachedGuide;
        bool guideChanged = true;
        internal GuideStep CurrentGuide()
        {
            if (bench) return new GuideStep(bench.GuideTitle, bench.GuideAction, bench.GuideTarget);
            if (guideChanged)
            {
                cachedGuide = FindGuide();
                guideChanged = false;
            }
            return cachedGuide;
        }

        GuideStep FindGuide()
        {
            switch (Mode)
            {
                case "title":
                    return FreshShopTitle?new GuideStep("帮阿莲看一眼冷柜","点银色把手，或按空格拉开。","start"):
                        new GuideStep("继续上次的投资","点桌铃或按空格，回到上次离开的地方。","start");
                case "firstShop":
                    if(firstDrawerMoving)return new GuideStep("阿莲在数冷柜里的存货","看看托盘和厨房的备货单。");
                    return new GuideStep("听听沈禾的打算",D.evidence.Any(e=>e.id==VisitClue.id)?"晚班记好了。点沈禾，听听她想怎么用这笔钱。":"点沈禾谈投资，或拿围裙帮阿莲盘货。把这一班记进手记要用两天。");
                case "liquidityLoad":
                    return new GuideStep("把货配给东岭","点料架选滤芯，再点车上对应的货位。也能直接拖过去。发车前可以换货。");
                case "brief":
                    return new GuideStep("见第一位创始人", "点桌上的铃，请沈禾进来。", "first");
                case "pitch":
                    if (S.cash < 1)
                        return new GuideStep("这笔投资先缓一缓", "剩余现金不够开价。点信封，告诉对方这次先不投。", "pass");
                    if (D.conversation == null)
                        return new GuideStep("听听"+C.founder+"的打算", "点桌对面的"+C.founder+"，听听团队眼下面临的问题。", "talk");
                    if (D.evidence.Count == 0 && S.time >= C.investigations[0].cost)
                        return new GuideStep("去现场看看", "点文件夹去调查。已经有数了？也可以直接点钢笔开价。", "visit");
                    return new GuideStep("决定投不投", "想开价就点钢笔；这次不投，就点信封。", "terms");
                case "talk":
                    if (D.conversation != null)
                        return new GuideStep("接下来怎么走", "可以先去现场查证，也可以直接和创始人谈报价。");
                    if (NightMeeting && book.metAtBakery) return new GuideStep("听听沈禾的难处", D.nightAsked?"你可以答应帮她，也可以先看看资料。":"想先弄明白，问问沈禾。答应去帮忙，她才会记下来。");
                    return new GuideStep("说说你的打算", "点一句你想说的话。创始人会记住你答应的事。");
                case "nightCounter":
                    return new GuideStep("沈禾还没签字",D.nightNegotiation==1?"再约一天可以改一次报价。拿不准，也可以现在收起支票。":"明天已留给这次会面。可以继续填写最后一张支票，或离开。");
                case "inspect":
                    if (!C.investigations.Any(e => e.cost <= S.time && !D.evidence.Any(read => read.id == e.id)))
                        return new GuideStep("回办公室谈报价", "点铃回办公室。已经查过的材料可以免费重读。", "back");
                    if (D.evidence.Count>0)
                        return new GuideStep("证据够了吗？", "另一项调查也要占工作日。想把时间留给投后，就敲铃回去谈。");
                    var options=C.investigations;
                    return new GuideStep("你想先弄清哪件事？", (BatchCase?"拆退件试水":options[0].label)+"要"+options[0].cost+"天，"+options[1].label+"要"+options[1].cost+"天。选桌上的一项，或敲铃回去。");
                case "financeCounter":return new GuideStep("创始人退回了报价","拿铅笔改一次，或点信封收回报价。");
                case "terms":
                    if (S.cash < 1)
                        return new GuideStep("收起支票", "现在没有足够的现金报价，收起支票就能回到会面。", "back");
                    if (book.amount > S.cash)
                        return new GuideStep("调整出资额", "点金额旁的减号，把出资额调到可用现金以内。", "amount-down");
                    if (string.IsNullOrEmpty(book.promise))
                    {
                        return new GuideStep("写下你的承诺", "翻看左页的谈话记录，再从右页选一件你愿意做的事。");
                    }
                    return new GuideStep("核对报价", "确认金额、持股比例和承诺，盖章后交给创始人。", "sign");
                case "pass":
                    return new GuideStep("决定是否放弃投资", "点下方答复确认。这次婉拒后，本季就不能再投这家公司。");
                case "fundedOrders":
                    return new GuideStep("看看追加的订单能交多少","可以去现场处理这批订单，也可以先回去。");
                case "receipt":
                case "site":
                case "partners":
                case "ownerDecision":
                case "opening":
                case "morning":
                case "schoolDesk":
                case "ownerReport":
                    return OwnerGuideForStage();
                case "close":
                    return new GuideStep("结束本季经营", "确认忙完了就点印章结账。想回公司，再点工作本。", "confirm");
                case "exit":
                    var sell = Fund.ExitOptions(S,C.id).First(x => x.id == "sell");
                    return new GuideStep("决定"+C.name+"的股份去留", "中间的回执可翻看。点印章收回"+Money(sell.value)+"元，点账本留股。");
                case "final":
                    if(book.leaf==0 && Liquidity.HasOpened(S)){
                        int stage=S.liquidity.stage;
                        return new GuideStep("第一季账本已归档",stage==2?"点右边的文件袋，查次季实际收付和货物去向。":stage==1?"这笔垫款已付，点文件袋回去继续装车。":"东岭采购单还没签，点文件袋回到收货口。","liquidity");
                    }
                    return new GuideStep("这一季结束了",book.leaf>0 && Fund.Report(S).companies[book.leaf-1].status=="owned"?
                        "点左页的回执查本季经营，点右页继续翻。":CanReplaySeason?(Liquidity.CanOpen(S)?"点东岭的采购袋，去看新季补货；点账本页签可翻阅本季结算。":"点右页翻账；想换种投法，敲铃选「同一季，再投一次」。"):"点右页翻看公司的结果。桌铃可以重新开始。","page");
                case "liquidity":return SupplyGuide();
                case "finalRecords":return new GuideStep("本季经营回执","翻页看各店的签收和经营结果，或合上回执回到账本。");
                case "offerRecords":return new GuideStep("核对经营回执","翻看本季实收和后续订单，合上后回到报价桌。");
                case "yardBrief":return new GuideStep("约园区的两位师傅见面","两天的走访在出发时占用。");
                case "yardClose":return new GuideStep("和师傅核对工单","交回工单后，这季的两个岗位就定下来了。");
                case "yard":return YardGuide();
                case "firstMonday":return MondayGuide();
                case "schoolLesson":return new GuideStep("到教室点名","点工位听学员怎么说，也能换到另一堂课看看。");
                default:
                    return new GuideStep("工作台", "点桌上的部件，开始修改。");
            }
        }

        // The guide follows the actual prop while the player orbits or zooms the camera.
        Vector3? GuideAnchor(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            foreach (var p in TouchPoint.Active)
            {
                if (!p || p.key != key || !p.transform.IsChildOf(set)) continue;
                var bounds = p.GetComponent<Collider>().bounds;
                var anchor = bounds.center;
                anchor.y = p.key == "talk" ? bounds.max.y + .10f : bounds.max.y;
                return eye.WorldToViewportPoint(anchor);
            }
            return null;
        }
    }
}
