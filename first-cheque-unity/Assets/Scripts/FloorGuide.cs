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
                    return new GuideStep(book == null ? "开门迎客" : "回到事务所",
                        book == null ? "左键点桌铃，或按空格开门。" : "点桌铃或按空格，回到上次停下的地方。", "start");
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
                        return new GuideStep("回到谈判桌", "点下方的答复，结束这段交谈。");
                    return new GuideStep("说说你的打算", "点一句你想说的话。创始人会记住你答应的事。");
                case "inspect":
                    var clue = C.investigations[0];
                    if (D.evidence.Count == 0 && S.time >= clue.cost)
                        return new GuideStep("查一条线索", "点文件夹，"+clue.label+"。这项调查要花"+clue.cost+"天。", "inspect-"+clue.id);
                    if (!C.investigations.Any(e => e.cost <= S.time && !D.evidence.Any(read => read.id == e.id)))
                        return new GuideStep("回办公室谈报价", "点铃回办公室。已经查过的材料可以免费重读。", "back");
                    return new GuideStep("带着线索回去谈", "点铃回办公室。想多了解一些，也可以看看另一项调查。", "back");
                case "terms":
                    if (S.cash < 1)
                        return new GuideStep("收起支票", "现在没有足够的现金报价，收起支票就能回到会面。", "back");
                    if (book.amount > S.cash)
                        return new GuideStep("调整出资额", "点金额旁的减号，把出资额调到可用现金以内。", "amount-down");
                    if (string.IsNullOrEmpty(book.promise))
                    {
                        var discussed=C.commitments.FirstOrDefault(p=>p.id==D.conversation?.approach);
                        var pick=discussed??C.commitments[0];
                        return new GuideStep("写下你的承诺", "翻看左页的谈话记录，再从右页选一件你愿意做的事。", "promise-"+pick.id);
                    }
                    return new GuideStep("核对报价", "确认金额、持股比例和承诺，盖章后交给创始人。", "sign");
                case "pass":
                    return new GuideStep("决定是否放弃投资", "点下方答复确认。这次婉拒后，本季就不能再投这家公司。");
                case "receipt":
                case "site":
                case "partners":
                case "ownerDecision":
                case "ownerReport":
                    return OwnerGuideForStage();
                case "close":
                    return new GuideStep("结束本季经营", "确认忙完了就点印章结账。想回公司，再点工作本。", "confirm");
                case "exit":
                    var sell = Fund.ExitOptions(S,C.id).First(x => x.id == "sell");
                    return new GuideStep("决定"+C.name+"的股份去留", "点印章卖出，可收回"+Money(sell.value)+"元；点账本继续持有，按后续估值结算。");
                case "final":
                    return new GuideStep("这一季结束了", "点账本右页翻页，看三家公司后来怎么样了。点桌铃可以重新开始。", "page");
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
