using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace FirstCheque
{
    public sealed partial class BenchPlay : MonoBehaviour
    {
        // A step is always observe, act or commit. What each means (and what goes
        // wrong when it happens late) is supplied by the business and its users.
        [Serializable]
        private sealed class Draft
        {
            public string company;
            public int[] order;
            public int mode, guard, component;
            public bool tested;
            // Two observations from the last trial the player chose to revise.
            public int[] previousMinutes, previousStates;
        }

        private sealed class Customer
        {
            public string name, role, pilotGroup, scene, good, slow, missed, badMode;
            public string inspectNote, manualNote, fastNote, partNote, partFault, partRepair;
            public int time, fast, deadline, partTime;
            public bool risk, orderRisk, modeRisk, partPrevents, partCauses;
        }

        private sealed class Product
        {
            public string id, company, artifact, document, brief, goal, guardNote, full;
            public string founder, reason, measure, schedule, guardResult, modeLabel, guardLabel;
            public string slot, partCost, partDescription;
            public string[] steps, notes, modes, guards, parts;
            public int[] baseline;
            public int checkTime, lateTime, marginPenalty;
            public Customer[] people;
        }

        private static readonly Dictionary<string, Product> Products = MakeCatalog();

        private static Dictionary<string, Product> MakeCatalog()
        {
            var products = new Dictionary<string, Product>();
            products.Add("night", new Product
            {
                id = "night",
                company = "夜航",
                artifact = "晚班盘点单",
                document = "门店交接联",
                brief = "晚班店员要逐项填完 40 种面包。关店时多数已经卖光，冷柜却容易漏盘。",
                goal = "社区店的阿莲想早点交班，空架填零太慢。商场店的小田多了一个冷柜，漏记一格，明早就要多送六份。你想先帮谁？",
                guardNote = "再数一遍要花时间，也能把漏记的货补上。",
                full = "所有门店都改用新盘点单",
                founder = "沈禾",
                reason = "单子上少记六份，厨房明早就会多送六份。我想先在两家店试一周。",
                measure = "交班用时",
                schedule = "晚班交班",
                guardResult = "复点时把漏记的余量补回了单子。",
                modeLabel = "填写方式",
                guardLabel = "提交前复点",
                slot = "库存输入模块",
                partCost = "每家店每月多付90元接口费",
                partDescription = "能直接读出库存，但老收银机上的冷藏品还得手记。",
                checkTime = 3,
                lateTime = 2,
                marginPenalty = 2,
                steps = new[] { "清点冷柜", "登记货架库存", "交补货单" },
                notes = new[] { "核对冷藏品当天的实物余量。", "记录本架剩下的品种和数量。", "中央厨房按这份数字准备明早的货。" },
                modes = new[] { "逐项填数量", "整架一键清零" },
                guards = new[] { "直接交单", "只复查冷柜", "每个货架都复查" },
                parts = new[] { "手写盘点单", "收银机接口" },
                baseline = new[] { 1, 2, 0 },
                people = new[]
                {
                    new Customer
                    {
                        name = "阿莲", pilotGroup = "社区店",
                        role = "社区店　常温货架",
                        scene = "快打烊了，只剩三条吐司，别的架子都空了。",
                        time = 16,
                        fast = 9,
                        deadline = 14,
                        risk = false,
                        orderRisk = false,
                        modeRisk = false,
                        good = "厨房收到了单子，三条吐司一条没漏。",
                        slow = "账是对上了，来接班的同事多等了一会儿。",
                        missed = "货还没点完，厨房已经照单备货了。",
                        badMode = "批量归零覆盖了还在售的面包。",
                        inspectNote = "扫过货架，山形吐司还剩三条。",
                        manualNote = "从第一格填起。卖光的也得一个个填零。",
                        fastNote = "空架一键清零，三条吐司单独记。",
                        partNote = "收银机已经填好了库存，她照着数一遍就行。",
                        partFault = "",
                        partRepair = "",
                        partTime = -5,
                        partPrevents = false,
                        partCauses = false,
                    },
                    new Customer
                    {
                        name = "小田", pilotGroup = "商场店",
                        role = "商场店　独立冷柜",
                        scene = "面包架已空，冷柜里还有六份三明治。",
                        time = 15,
                        fast = 7,
                        deadline = 16,
                        risk = true,
                        orderRisk = true,
                        modeRisk = true,
                        good = "六份三明治都记上了，厨房明早少做六份。",
                        slow = "冷柜没漏记，就是交单时已经过了点。",
                        missed = "单子都交了，才看见冷柜里的六份三明治。厨房明早要多送六份。",
                        badMode = "点了整架清零，冷柜里的六份三明治也成了零。",
                        inspectNote = "打开冷柜，里面还有六份三明治。",
                        manualNote = "从常温柜开始清点，逐格抄数量。",
                        fastNote = "给整架点了归零，冷藏品也被一起选中。",
                        partNote = "老收银机用的是门店自己的货号，新接口读不出来。",
                        partFault = "接口没认出老收银机的货号，六份三明治一份都没记上。",
                        partRepair = "复查冷柜时发现少记了，手工补上六份三明治。",
                        partTime = 2,
                        partPrevents = false,
                        partCauses = true,
                    },
                }
            });
            products.Add("clear", new Product
            {
                id = "clear",
                company = "澄芯",
                artifact = "滤芯更换套件",
                document = "滤座样件与安装折页",
                brief = "新用户常把半扣合的滤芯当成装好了。熟练用户又抱怨每次换芯都要重复一长串确认。",
                goal = "周女士第一次换滤芯，怕卡扣没锁牢。老段一天要跑好几户，手上这台还是旧滤座。你想先让谁用顺手？",
                guardNote = "轻轻回拉滤芯，能试出卡扣有没有锁紧。",
                full = "推广到全部授权维修站",
                founder = "梁屿",
                reason = "住户要能自己换好，老师傅也得能用。先在维修站试，等这两边都放心了再推。",
                measure = "换芯用时",
                schedule = "换芯现场",
                guardResult = "回拉检查发现了松动，重新锁紧后才开阀。",
                modeLabel = "安装说明",
                guardLabel = "通水前确认",
                slot = "滤座锁定组件",
                partCost = "每台多花8元材料费",
                partDescription = "卡扣锁紧才出水。老款滤座得另装一个转接环。",
                checkTime = 3,
                lateTime = 2,
                marginPenalty = 2,
                steps = new[] { "认准锁定刻线", "旋入新滤芯", "打开进水阀" },
                notes = new[] { "对照滤座上的两条刻线，辨认锁定位置。", "将滤芯旋到安装位置。", "通水后检查接口，完成换芯。" },
                modes = new[] { "完整文字说明", "刻线对齐图" },
                guards = new[] { "直接通水", "第一次换芯时检查", "每次换芯都检查" },
                parts = new[] { "普通旋扣", "止水锁扣" },
                baseline = new[] { 1, 2, 0 },
                people = new[]
                {
                    new Customer
                    {
                        name = "周女士", pilotGroup = "新手住户",
                        role = "住户　首次换芯",
                        scene = "第一次自己换芯，旋到第一个阻力点就想松手。",
                        time = 13,
                        fast = 5,
                        deadline = 13,
                        risk = true,
                        orderRisk = true,
                        modeRisk = true,
                        good = "两条刻线对齐了。她打开水阀，接口一滴水也没漏。",
                        slow = "滤芯锁牢了，她仍旧来回拉了几次才敢开水。",
                        missed = "她以为已经拧紧了，一开水阀，接口就往外渗水。",
                        badMode = "图里两条线对齐了，她以为装好了。卡扣还没扣到底，一开水就漏。",
                        inspectNote = "找到滤座上的刻线，知道卡扣要旋到哪里。",
                        manualNote = "读了两遍说明，在第一个阻力点停下来。",
                        fastNote = "照着图找到两条刻线，她没再多拧半圈听锁扣声。",
                        partNote = "没拧到底，水就出不来。她再拧半圈，听见咔哒一声才出了水。",
                        partFault = "",
                        partRepair = "",
                        partTime = -3,
                        partPrevents = true,
                        partCauses = false,
                    },
                    new Customer
                    {
                        name = "老段", pilotGroup = "维修师傅",
                        role = "物业师傅　熟练换芯",
                        scene = "这户是早期滤座，他已换过七次，今天还要跑下一户。",
                        time = 10,
                        fast = 4,
                        deadline = 8,
                        risk = false,
                        orderRisk = false,
                        modeRisk = false,
                        good = "一开阀就出了水，还赶得上去下一家。",
                        slow = "水是通了，给下一家约的时间却赶不上了。",
                        missed = "换芯工单被退回。",
                        badMode = "图例没有说明到位标记。",
                        inspectNote = "凭经验很快找出滤座上的锁定线。",
                        manualNote = "手已经就位，仍停下来逐句读完说明。",
                        fastNote = "对照刻线，直接把滤芯旋到位。",
                        partNote = "早期滤座缺少定位槽，随附的转接环必须先扣进去。",
                        partFault = "老滤座少装了转接环，水阀怎么拧都不出水。",
                        partRepair = "开阀前发现少了转接环。师傅补上，水就通了。",
                        partTime = 2,
                        partPrevents = false,
                        partCauses = true,
                    },
                }
            });
            products.Add("class", new Product
            {
                id = "class",
                company = "见习社",
                artifact = "第一堂课报名页",
                document = "招生站点预览",
                brief = "不少学员付款后才发现晚班满了。招生说报名很热，老师却看到第一堂课有空椅子。",
                goal = "轮班学员许宁只能等周二晚的空位。陆齐能灵活选班，希望赶紧报名。你想先照顾哪一种人？",
                guardNote = "交钱前和学员再核对一次，看看这个时间能不能来。",
                full = "所有校区都改用新报名办法",
                founder = "唐蕙",
                reason = "钱交了，人却来不了，到时还得找前台退费。我想先在两个校区试试。",
                measure = "报名用时",
                schedule = "招生开放日",
                guardResult = "核对时发现时段冲突，改登候补，费用暂缓收取。",
                modeLabel = "登记方式",
                guardLabel = "支付前核对",
                slot = "席位分配模块",
                partCost = "每次发通知花一毛二",
                partDescription = "满班先排队，有人退课就通知下一位。临时空位要本人回信才算数。",
                checkTime = 2,
                lateTime = 2,
                marginPenalty = 1,
                steps = new[] { "查看可选班次", "登记上课时段", "支付报名费" },
                notes = new[] { "显示当周各班的开课时间和余位。", "为学员登记一个上课时段。", "锁定报名记录，并向学员收费。" },
                modes = new[] { "自己选上课时间", "默认选最早的班" },
                guards = new[] { "直接付款", "只问时间不自由的学员", "跟每位学员核对" },
                parts = new[] { "手写候补名单", "自动候补名单" },
                baseline = new[] { 2, 0, 1 },
                people = new[]
                {
                    new Customer
                    {
                        name = "许宁", pilotGroup = "轮班学员",
                        role = "轮班护士　仅周二晚有空",
                        scene = "周二晚班刚满，她愿意候补，但不能去白天的班。",
                        time = 8,
                        fast = 3,
                        deadline = 10,
                        risk = true,
                        orderRisk = true,
                        modeRisk = true,
                        good = "她排上了周二晚班的候补，有了空位再交钱。",
                        slow = "总算排上候补了，得请前台再解释一遍才弄明白。",
                        missed = "钱交完才知道晚班已经满了，她只好找前台退款。",
                        badMode = "默认日班与排班冲突，她无法出席第一堂课。",
                        inspectNote = "看到周二晚班已满，下一个时段是白天。",
                        manualNote = "写下只能参加周二晚班，接受候补。",
                        fastNote = "自动选了周三白天的班，可她那天得上班。",
                        partNote = "她排进周二晚班的候补名单，有空位前不用交钱。",
                        partFault = "",
                        partRepair = "",
                        partTime = -3,
                        partPrevents = true,
                        partCauses = false,
                    },
                    new Customer
                    {
                        name = "陆齐", pilotGroup = "灵活班学员",
                        role = "应届生　时间灵活",
                        scene = "这周都有空，希望尽快报上最早开课的班。",
                        time = 8,
                        fast = 4,
                        deadline = 7,
                        risk = false,
                        orderRisk = false,
                        modeRisk = false,
                        good = "报上了最早的班，前台发来了上课通知。",
                        slow = "班是报上了，就是来回确认花了点时间。",
                        missed = "付款后没有对应的班次。",
                        badMode = "所选班次时间冲突。",
                        inspectNote = "周三的空位正合适，其他时段也能参加。",
                        manualNote = "逐项查看各班开课时间，手选周三。",
                        fastNote = "保留系统推荐的最早空位。",
                        partNote = "刚有人退课。他得及时回复通知，才能补上这个空位。",
                        partFault = "他没回候补通知，座位给了下一个人。",
                        partRepair = "前台多问了一句，他当场回复，座位留住了。",
                        partTime = 2,
                        partPrevents = false,
                        partCauses = true,
                    },
                }
            });
            return products;
        }

        private sealed class Observation
        {
            public Customer user;
            public int minutes;
            public int State => error ? 2 : delayed ? 1 : 0;
            public bool error, delayed;
            public string detail, partNote;
            public List<string> trail = new List<string>();
        }

        private sealed class Result
        {
            public Observation[] before, after;
            public int errors, saved, score;
            public int[] pilotScores;
            public bool changed, canRollout;
            public bool CanPilot(int group) => changed && !after[group].error;
        }

        private static Draft Baseline(Product p)
        {
            return new Draft { company = p.id, order = (int[])p.baseline.Clone() };
        }

        private static Draft Restore(Product p, string serialized)
        {
            if (string.IsNullOrWhiteSpace(serialized)) return Baseline(p);
            Draft d;
            try { d = JsonUtility.FromJson<Draft>(serialized); }
            catch (ArgumentException) { return Baseline(p); }
            if (d == null || d.company != p.id || d.order == null || d.order.Length != 3 ||
                !d.order.OrderBy(i => i).SequenceEqual(new[] { 0, 1, 2 }) ||
                d.mode < 0 || d.mode > 1 || d.guard < 0 || d.guard > 2 ||
                d.component < 0 || d.component > 1) return Baseline(p);
            return d;
        }

        private static Observation TryProduct(Product p, Draft d, Customer u)
        {
            int commit = Array.IndexOf(d.order, 2);
            bool late = u.orderRisk && (Array.IndexOf(d.order, 0) > commit || Array.IndexOf(d.order, 1) > commit);
            bool shortcut = u.modeRisk && d.mode == 1;
            bool replacement = d.component == 1;
            bool protectedByPart = replacement && u.partPrevents;
            bool partFault = replacement && u.partCauses;
            bool needsRepair = ((late || shortcut) && !protectedByPart) || partFault;
            bool checkedAtCommit = d.guard == 2 || (d.guard == 1 && u.risk);
            int minutes = Math.Max(1, u.time - (d.mode == 1 ? u.fast : 0) +
                (checkedAtCommit ? p.checkTime : 0) + (late && !protectedByPart ? p.lateTime : 0) +
                (replacement ? u.partTime : 0));
            var result = new Observation
            {
                user = u, minutes = minutes, error = needsRepair && !checkedAtCommit,
                delayed = minutes > u.deadline, partNote = replacement ? u.partNote : null
            };
            string repair = partFault ? u.partRepair : p.guardResult;
            if (result.error) result.detail = partFault ? u.partFault : late ? u.missed : u.badMode;
            else if (needsRepair) result.detail = repair;
            else result.detail = result.delayed ? u.slow : u.good;
            foreach (int op in d.order)
            {
                if (op == 2 && checkedAtCommit)
                    result.trail.Add(p.guards[d.guard] + "　" + (needsRepair ? repair : "已核对，记录与实际情况相符。"));
                string action = op == 0 ? u.inspectNote : op == 1 ? (d.mode == 1 ? u.fastNote : u.manualNote) : result.detail;
                result.trail.Add(p.steps[op] + "　" + action);
                if (op == 1 && replacement) result.trail.Add(p.parts[1] + "　" + u.partNote);
            }
            return result;
        }

        private static Result Test(Product p, Draft d)
        {
            var baseline = Baseline(p);
            var r = new Result
            {
                before = p.people.Select(u => TryProduct(p, baseline, u)).ToArray(),
                after = p.people.Select(u => TryProduct(p, d, u)).ToArray(),
                changed = d.mode != 0 || d.guard != 0 || d.component != 0 || !d.order.SequenceEqual(p.baseline)
            };
            r.errors = r.after.Count(a => a.error);
            r.saved = r.before.Sum(a => a.minutes) - r.after.Sum(a => a.minutes);
            int delayed = r.after.Count(a => a.delayed);
            r.score = Mathf.Clamp(Mathf.RoundToInt(76 - r.errors * 26 - delayed * 4 + r.saved * .95f -
                d.component * p.marginPenalty), 0, 100);
            r.pilotScores = new int[r.after.Length];
            for (int i=0;i<r.after.Length;i++)
            {
                var now=r.after[i];
                var before=r.before[i];
                int saved=before.minutes-now.minutes;
                r.pilotScores[i]=Mathf.Clamp(70 + saved*2 + (before.error && !now.error ? 8:0)
                    - (now.error ? 40:0) - (now.delayed ? 10:0) - d.component*p.marginPenalty, 0,100);
            }
            r.canRollout = r.changed && r.errors == 0 && delayed < p.people.Length;
            return r;
        }

        public static int SelfTest()
        {
            CheckSchoolForms();
            foreach (var p in Products.Values)
            {
                var d = Baseline(p);
                var baseline = Test(p, d);
                if (baseline.changed || baseline.canRollout || baseline.errors == 0)
                    throw new InvalidOperationException(p.id + " baseline");
                d.component = 1;
                var swapped = Test(p, d);
                if (!swapped.changed || swapped.canRollout || !swapped.after[1].error)
                    throw new InvalidOperationException(p.id + " compatibility");
                if(!swapped.CanPilot(0) || swapped.CanPilot(1) || swapped.pilotScores[0]<=swapped.pilotScores[1])
                    throw new InvalidOperationException(p.id + " targeted part trial");
                var fast=Baseline(p);
                fast.mode=1;
                var fastResult=Test(p,fast);
                int preferred=p.id=="night"?0:1;
                if(fastResult.pilotScores[preferred]<=fastResult.pilotScores[1-preferred])
                    throw new InvalidOperationException(p.id + " targeted shortcut trial");
                var lean=Baseline(p);
                lean.order=new[]{0,1,2}; lean.mode=1; lean.guard=1;
                var simple=Test(p,lean);
                lean.component=1; lean.guard=p.id=="night"?1:2;
                var equipped=Test(p,lean);
                if(!simple.canRollout || !equipped.canRollout ||
                    equipped.pilotScores[0]<=simple.pilotScores[0] || simple.pilotScores[1]<=equipped.pilotScores[1])
                    throw new InvalidOperationException(p.id + " hardware tradeoff across both trial groups");
                d.order = new[] { 0,1,2 }; d.mode = 1; d.guard = 2; d.tested = true;
                d.previousMinutes=Array.ConvertAll(swapped.after,a=>a.minutes);
                d.previousStates=Array.ConvertAll(swapped.after,a=>a.State);
                var recovered = Restore(p, JsonUtility.ToJson(d));
                var corrected = Test(p, recovered);
                if (corrected.errors > 0 || !corrected.canRollout || corrected.score <= swapped.score || !recovered.tested ||
                    !recovered.previousMinutes.SequenceEqual(d.previousMinutes) || !recovered.previousStates.SequenceEqual(d.previousStates))
                    throw new InvalidOperationException(p.id + " revision");
            }
            return Products.Count;
        }
    }
}
