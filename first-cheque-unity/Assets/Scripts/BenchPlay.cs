using System;
using System.Collections;
using UnityEngine;

namespace FirstCheque
{
    // A playable scale model: each control is part of the bench, and each
    // trial moves a visitor and the product through the actual configured steps.
    public sealed partial class BenchPlay
    {
        private static Color Tone(string hex)
        {
            ColorUtility.TryParseHtmlString("#" + hex, out var color);
            return color;
        }

        private static readonly Color Wood = Tone("A27851"), Walnut = Tone("483729"), Paper = Tone("E9DEBA"),
            Olive = Tone("315444"), Amber = Tone("BC843D"), Rust = Tone("9C4634"), Blue = Tone("406C75"),
            Clay = Tone("C78D6D"), Ink = Tone("1C2924"), Mint = Tone("86AB91"), Steel = Tone("87998D"),
            Felt = Tone("35524D"), Brass = Tone("C09657");
        private static readonly Color[] StepColors = { Blue, Amber, Olive };

        private Product product;
        private Draft draft;
        private Result result;
        private Action<string> saveDraft;
        private Action<int, string, bool> onFinish;
        private Action onBack;
        private readonly Transform[] tokens = new Transform[3];
        private readonly Transform[] visitors = new Transform[2];
        private readonly Transform[] indicators = new Transform[2];
        private Transform model, tools, modelMovement, evidence, faultMarker, shape, sample, leverPivot;
        private Coroutine playback;
        private int lifted = -1;
        private bool busy, signed;
        public string Caption { get; private set; }
        public string GuideTarget { get; private set; }
        public string GuideAction { get; private set; }
        public string GuideTitle { get; private set; }

        private void Guide(string title, string target, string action)
        {
            GuideTitle = title;
            GuideTarget = target;
            GuideAction = action;
        }

        private void GuideEdit()
        {
            if(lifted >= 0)
                Guide("要把这一步放在哪儿？", null, "点另一张木牌对调，或点回手里这张放下。");
            else if(!IsOriginal())
                Guide("试试你的改法", "test", "拉红柄让两人试用，看看谁受益。你也可以再改一处。");
            else
                Guide("先看哪儿出了问题", "test", "拉红柄看原样。也可以直接交换两张木牌，或点左边的开关改做法。");
        }

        private bool IsOriginal()
        {
            return draft.mode==0 && draft.guard==0 && draft.component==0 &&
                draft.order[0]==product.baseline[0] && draft.order[1]==product.baseline[1] && draft.order[2]==product.baseline[2];
        }

        public static BenchPlay Open(Transform parent, string id, string serialized, Action<string> saveDraft,
            Action<int, string, bool> finish, Action back, Action<int,string> bookShift=null,int shiftLayout=0)
        {
            if (!Products.TryGetValue(id, out var p)) throw new ArgumentException("未知产品", nameof(id));
            var owner = new GameObject("产品试制台　" + p.company);
            owner.transform.SetParent(parent, false);
            owner.transform.localPosition = new Vector3(0,1.25f,0);
            var bench = owner.AddComponent<BenchPlay>();
            bench.shiftSeed=shiftLayout;
            bench.product = p; bench.draft = Restore(p, serialized);
            bench.saveDraft = saveDraft; bench.onFinish = finish; bench.onBack = back; bench.bookShift=bookShift;
            bench.MakeBase();
            bench.MakeProduct();
            bench.PrepareVisitors();
            if (bench.draft.tested) bench.ShowResults();
            else bench.ShowTools();
            return bench;
        }

        private Transform Group(Transform parent,string name,Vector3 at)
        {
            var group = new GameObject(name).transform;
            group.SetParent(parent,false); group.localPosition=at;
            return group;
        }

        private Transform Piece(Transform parent, PrimitiveType primitive, string name, Vector3 at,Vector3 scale,
            Color color,float tilt=0)
        {
            var t = Physical.Shape(parent,name,primitive,at,scale,color).transform;
            if (tilt!=0) t.localRotation=Quaternion.Euler(0,tilt,0);
            return t;
        }
        private Transform Cube(Transform p,string n,float x,float y,float z,float w,float h,float d,Color c)
            => Piece(p,PrimitiveType.Cube,n,new Vector3(x,y,z),new Vector3(w,h,d),c);
        private Transform Ball(Transform p,string n,float x,float y,float z,float w,float h,float d,Color c)
            => Piece(p,PrimitiveType.Sphere,n,new Vector3(x,y,z),new Vector3(w,h,d),c);
        private Transform Drum(Transform p,string n,float x,float y,float z,float w,float h,float d,Color c)
            => Piece(p,PrimitiveType.Cylinder,n,new Vector3(x,y,z),new Vector3(w,h*.5f,d),c);

        private void Engrave(Transform parent,string title,Vector3 at,float size,Color color)
        {
            Physical.Label(parent,title,at,size,color);
        }

        private void Target(Transform body,string id,string title,Vector3 center,Vector3 size,Action pressed)
        {
            var collider = body.gameObject.AddComponent<BoxCollider>();
            collider.center=center; collider.size=size;
            Physical.Hit(body.gameObject,id,title,pressed);
        }

        private void Clear(Transform content)
        {
            if (content==null)return;
            content.gameObject.SetActive(false);
            Destroy(content.gameObject);
        }

        private void Persist() => saveDraft?.Invoke(JsonUtility.ToJson(draft));

        private void MakeBase()
        {
            // Two brass channels delimit the process rail; the tabletop itself belongs to the room.
            Cube(transform,"硬木模型底座",0,.043f,.17f,2.38f,.076f,.99f,Walnut);
            Cube(transform,"深绿衬毡",0,.087f,.17f,2.30f,.026f,.94f,Felt);
            for (int end=-1;end<=1;end+=2)
                for(int side=-1;side<=1;side+=2)
                    Drum(transform,"铜定位钉",end*1.10f,.105f,.17f+side*.414f,.052f,.012f,.052f,Brass);
            for (int i=0;i<2;i++) Cube(transform,"工序导轨",-.20f,.024f,-.78f+i*.31f,3.42f,.035f,.025f,Steel);
            for (int i=0;i<6;i++) Cube(transform,"刻度",-.98f+i*.38f,.11f,.60f,.015f,.009f,.064f,Walnut);
        }

        private void MakeProduct()
        {
            Clear(model); model=Group(transform,product.company+"样机",new Vector3(.03f,.107f,.15f));
            shape=Group(model,"工作样机",Vector3.zero);
            modelMovement=null;
            if(product.id=="night") BuildBakery();
            else if(product.id=="clear") BuildFilter();
            else BuildSchool();
            evidence=Group(model,"现场输出",new Vector3(.87f,.025f,-.21f));
            faultMarker=Group(evidence,"异常标记",Vector3.zero);
            Cube(faultMarker,"返工标",0,.085f,0,.15f,.12f,.035f,Rust);
            Cube(faultMarker,"警示线",0,.10f,-.02f,.013f,.035f,.006f,Paper);
            faultMarker.gameObject.SetActive(false);
        }

        private void BuildBakery()
        {
            var shelves=Group(shape,"门店货架",new Vector3(-.24f,0,.11f));
            for(int side=-1;side<=1;side+=2) Cube(shelves,"货架侧墙",side*.56f,.24f,.1f,.055f,.48f,.31f,Walnut);
            for(int tier=0;tier<2;tier++)
            {
                float y=.09f+tier*.23f;
                Cube(shelves,"面包层板",0,y,.08f,1.15f,.045f,.38f,Wood);
                Cube(shelves,"货架标签条",0,y-.008f,-.119f,1.10f,.035f,.015f,Paper);
                for(int i=0;i<(tier==0?3:2);i++)
                {
                    var bread=Ball(shelves,"山形吐司",-.35f+i*.29f,y+.077f,.045f,.21f,.118f,.22f,Amber);
                    bread.localRotation=Quaternion.Euler(0,-13f,0);
                    for(int j=0;j<2;j++) Ball(shelves,"割包纹",-.38f+i*.29f+j*.062f,y+.13f,.06f,.018f,.014f,.075f,Paper);
                }
            }
            var cold=Group(shape,"独立冷藏柜",new Vector3(.63f,.02f,.16f));
            Cube(cold,"柜体",0,.12f,0,.39f,.24f,.34f,Blue);
            Cube(cold,"冷藏窗",0,.145f,-.178f,.31f,.16f,.014f,Mint);
            for(int i=0;i<3;i++) Cube(cold,"冷藏三明治",-.10f+i*.10f,.15f,-.19f,.073f,.048f,.016f,Paper);
            modelMovement=Group(shape,"盘点器",new Vector3(.12f,.02f,-.245f));
            if(draft.component==0)
            {
                Cube(modelMovement,"盘点夹板",0,.025f,0,.34f,.028f,.2f,Walnut);
                Cube(modelMovement,"纸质清单",0,.045f,0,.30f,.015f,.16f,Paper);
                for(int i=0;i<3;i++) Cube(modelMovement,"清单手写线",0,.055f,-.05f+i*.045f,.2f,.007f,.009f,Steel);
            }
            else
            {
                Cube(modelMovement,"接口读头",0,.035f,0,.32f,.07f,.18f,Ink);
                Cube(modelMovement,"扫码灯",0,.08f,-.018f,.22f,.015f,.064f,Mint);
                Cube(modelMovement,"接线",.17f,.038f,.08f,.11f,.025f,.025f,Amber);
            }
        }

        private void BuildFilter()
        {
            Cube(shape,"检修台",-.03f,.035f,.12f,1.41f,.07f,.60f,Blue);
            var housing=Group(shape,"样机支架",new Vector3(-.31f,.07f,.14f));
            Cube(housing,"后背板",0,.38f,.17f,.60f,.74f,.12f,Steel);
            Cube(housing,"进水歧管",0,.66f,.02f,.74f,.14f,.31f,Olive);
            Drum(housing,"接头",.43f,.60f,.02f,.13f,.22f,.13f,Amber);
            modelMovement=Group(housing,"快拆滤芯",new Vector3(0,.065f,-.04f));
            Drum(modelMovement,"滤筒",0,.215f,0,.38f,.39f,.38f,Paper);
            Ball(modelMovement,"滤筒底盖",0,.044f,0,.38f,.12f,.38f,Blue);
            for(int i=0;i<12;i++)
            {
                float angle=i*2*Mathf.PI/12;
                Cube(modelMovement,"握持棱",Mathf.Sin(angle)*.187f,.18f,Mathf.Cos(angle)*.187f,.025f,.24f,.025f,Steel);
            }
            Drum(modelMovement,"旋扣",0,.45f,0,.43f,.11f,.43f,draft.component==1?Amber:Blue);
            Cube(modelMovement,"锁定位标记",0,.47f,-.219f,.026f,.075f,.012f,Paper);
            if(draft.component==1)
            {
                Cube(modelMovement,"止水销",.03f,.47f,-.12f,.64f,.065f,.07f,Rust);
                Drum(modelMovement,"定位环",0,.53f,0,.45f,.034f,.45f,Amber);
            }
            Drum(shape,"旧款滤座",.55f,.13f,.18f,.37f,.12f,.37f,Ink);
            Drum(shape,"适配孔",.55f,.195f,.18f,.22f,.019f,.22f,Steel);
            if(draft.component==1) Drum(shape,"随附转接环",.52f,.11f,-.13f,.22f,.05f,.22f,Amber);
        }

        private void BuildSchool()
        {
            var room=Group(shape,"实操教室",new Vector3(-.15f,0,.12f));
            Cube(room,"教室地板",0,.021f,0,1.52f,.043f,.63f,Wood);
            Cube(room,"黑板框",0,.33f,.27f,.91f,.42f,.045f,Walnut);
            Cube(room,"黑板",0,.33f,.241f,.84f,.34f,.015f,Olive);
            for(int i=0;i<3;i++) Cube(room,"板书",-0.15f+i*.12f,.35f,.23f,.078f,.014f,.008f,Paper);
            for(int i=0;i<3;i++)
                for(int j=0;j<2;j++)
                {
                    float x=-.45f+i*.43f,z=-.16f+j*.21f;
                    Cube(room,"课桌腿",x,.086f,z,.065f,.13f,.065f,Walnut);
                    Cube(room,"实操桌面",x,.16f,z,.27f,.036f,.13f,Amber);
                    Cube(room,"椅面",x,.093f,z-.09f,.13f,.04f,.09f,Blue);
                }
            modelMovement=Group(shape,"席位分配器",new Vector3(.74f,.03f,-.01f));
            if(draft.component==1)
            {
                Drum(modelMovement,"递补转盘",0,.07f,0,.28f,.105f,.28f,Olive);
                for(int i=0;i<3;i++)
                {
                    float a=i*2*Mathf.PI/3;
                    Ball(modelMovement,"席位珠",Mathf.Cos(a)*.094f,.155f,Mathf.Sin(a)*.094f,.058f,.058f,.058f,Amber);
                }
            }
            else
            {
                Cube(modelMovement,"报名卡盒",0,.08f,0,.26f,.13f,.17f,Walnut);
                for(int i=0;i<3;i++) Cube(modelMovement,"候补卡",0,.16f+i*.015f,-.045f+i*.043f,.20f,.12f,.016f,Paper);
            }
        }

        private static Vector3 Dock(int slot) => new Vector3(-1.30f+slot*1.02f,.066f,-.625f);
        private static Vector3 Waiting(int user) => new Vector3(.99f+user*.34f,.071f,.57f);

        private void PrepareVisitors()
        {
            for(int i=0;i<2;i++)
            {
                var v=Group(transform,product.people[i].name,Waiting(i)); visitors[i]=v;
                Drum(v,"木偶底座",0,.025f,0,.20f,.044f,.20f,Walnut);
                Drum(v,"木偶身体",0,.12f,0,.155f,.16f,.13f,i==0?Blue:Rust);
                Ball(v,"木偶头部",0,.27f,0,.15f,.15f,.15f,i==0?Clay:Paper);
                Ball(v,"头发",0,.316f,.012f,.155f,.074f,.152f,i==0?Walnut:Ink);
                for(int side=-1;side<=1;side+=2)
                    Ball(v,"手",side*.095f,.14f,-.025f,.055f,.07f,.055f,Clay);
                var lamp=Drum(transform,"试用结果灯",Waiting(i).x,.044f,Waiting(i).z-.18f,.106f,.06f,.106f,Steel);
                indicators[i]=lamp;
            }
        }

        private void NewTools()
        {
            Clear(tools); tools=Group(transform,"交互器件",Vector3.zero); lifted=-1;
        }

        private void ShowTools()
        {
            NewTools();
            for(int i=0;i<2;i++) { visitors[i].localPosition=Waiting(i); indicators[i].GetComponent<Renderer>().sharedMaterial=Physical.Paint(Steel); }
            faultMarker.gameObject.SetActive(false);
            MakePartTool(); MakeModeTool(); MakeGuardTool();
            for(int i=0;i<3;i++) MakeToken(i);
            MakeCrank();
            Lever(tools,"test","开始试用",new Vector3(1.82f,.03f,-.58f),BeginTrials);
            BackTool(); ShiftEntrance();
            Caption=product.goal;
            GuideEdit();
        }

        private void MakeCrank()
        {
            var crank=Group(tools,"工序移位轮",new Vector3(1.66f,.035f,.13f));
            Cube(crank,"铸铁底座",.02f,.038f,0,.61f,.075f,.29f,Felt);
            Drum(crank,"铜轮",-.14f,.10f,.008f,.23f,.065f,.23f,Brass);
            var handle=Cube(crank,"摇轮横柄",-.14f,.15f,.009f,.22f,.038f,.043f,Walnut);
            handle.localRotation=Quaternion.Euler(0,-30f,0);
            Ball(crank,"轮柄",-.23f,.192f,-.034f,.074f,.084f,.074f,Amber);
            Cube(crank,"搪瓷铭牌",.15f,.085f,-.015f,.21f,.018f,.16f,Paper);
            Engrave(crank,"换顺序",new Vector3(.15f,.097f,-.015f),.069f,Ink);
            Target(crank,"order","转动铜轮，把第一张牌移到最后",new Vector3(0,.103f,0),
                new Vector3(.63f,.235f,.30f),()=>{ if(!busy) StartCoroutine(Shuffle()); });
        }

        private void BackTool() => Physical.Button(tools,"back","离开工作台",new Vector3(2.05f,.08f,.56f),
            new Vector3(.42f,.08f,.24f),Paper,()=>{ if(!busy)onBack?.Invoke(); });

        private string ShortStep(int op)
        {
            if(product.id=="night") return new[]{"查冷柜","记库存","交补货单"}[op];
            if(product.id=="clear") return new[]{"对刻线","装滤芯","开水阀"}[op];
            return new[]{"看班次","选时段","付学费"}[op];
        }

        private void MakeToken(int index)
        {
            int op=draft.order[index];
            var token=Group(tools,product.steps[op],Dock(index)); tokens[index]=token;
            Cube(token,"工序木牌",0,.043f,0,.90f,.074f,.28f,StepColors[op]);
            Cube(token,"工序签",.105f,.084f,0,.61f,.014f,.21f,Paper);
            Drum(token,"铜编号铆钉",-.322f,.088f,0,.143f,.022f,.143f,Brass);
            Engrave(token,(index+1).ToString(),new Vector3(-.322f,.104f,0),.082f,Ink);
            Engrave(token,ShortStep(op),new Vector3(.105f,.095f,0),.107f,Ink);
            Target(token,"order"+index,"第"+(index+1)+"步　"+ShortStep(op),new Vector3(0,.05f,0),
                new Vector3(.9f,.115f,.29f),()=>SelectToken(index));
        }

        private void SelectToken(int slot)
        {
            if(busy)return;
            if(lifted==slot) { tokens[slot].localPosition=Dock(slot); lifted=-1; Caption="木牌放回原位了。"; GuideEdit(); return; }
            if(lifted<0)
            {
                lifted=slot; tokens[slot].localPosition=Dock(slot)+Vector3.up*.14f;
                Caption="拿起了「"+ShortStep(draft.order[slot])+"」。再点这张牌可以放回原位。"; GuideEdit(); return;
            }
            int first=lifted;
            StartCoroutine(Swap(first,slot));
        }

        private IEnumerator Swap(int a,int b)
        {
            busy=true; lifted=-1;
            Vector3 startA=tokens[a].localPosition,startB=tokens[b].localPosition;
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.32f)
            {
                float k=Mathf.SmoothStep(0,1,t);
                tokens[a].localPosition=Vector3.Lerp(startA,Dock(b),k)+Vector3.up*Mathf.Sin(k*Mathf.PI)*.21f;
                tokens[b].localPosition=Vector3.Lerp(startB,Dock(a),k)+Vector3.up*Mathf.Sin(k*Mathf.PI)*.07f;
                yield return null;
            }
            int old=draft.order[a]; draft.order[a]=draft.order[b]; draft.order[b]=old;
            Changed("现在的顺序是："+ShortStep(draft.order[0])+"、"+ShortStep(draft.order[1])+"、"+ShortStep(draft.order[2])+"。");
        }

        private IEnumerator Shuffle()
        {
            busy=true; lifted=-1;
            var starts=new[]{tokens[0].localPosition,tokens[1].localPosition,tokens[2].localPosition};
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.36f)
            {
                float k=Mathf.SmoothStep(0,1,t);
                for(int i=0;i<3;i++)tokens[i].localPosition=Vector3.Lerp(starts[i],Dock((i+2)%3),k)+
                    Vector3.up*Mathf.Sin(k*Mathf.PI)*(i==0?.23f:.06f);
                yield return null;
            }
            int first=draft.order[0]; draft.order[0]=draft.order[1];draft.order[1]=draft.order[2];draft.order[2]=first;
            Changed("现在的顺序是："+ShortStep(draft.order[0])+"、"+ShortStep(draft.order[1])+"、"+ShortStep(draft.order[2])+"。");
        }

        private void Changed(string note)
        {
            draft.tested=false; Persist(); busy=false;
            MakeProduct(); ShowTools(); Caption=note;
        }

        private void MakePartTool()
        {
            var tray=Group(tools,"备用部件",new Vector3(-1.78f,.04f,.62f));
            Cube(tray,"零件托",0,.034f,0,.79f,.068f,.33f,Walnut);
            Cube(tray,"内衬",-.20f,.074f,0,.23f,.025f,.22f,Paper);
            if(product.id=="clear")
            {
                Drum(tray,"替换旋扣",-.20f,.117f,0,.19f,.08f,.19f,draft.component==0?Amber:Blue);
                if(draft.component==0) Cube(tray,"备用止水销",-.20f,.145f,0,.24f,.037f,.044f,Rust);
            }
            else if(product.id=="night") Cube(tray,"备用输入器",-.20f,.109f,0,.19f,.06f,.13f,draft.component==0?Ink:Paper);
            else Drum(tray,"备用分配器",-.20f,.124f,0,.18f,.085f,.18f,draft.component==0?Olive:Paper);
            Cube(tray,"零件挂牌",.13f,.079f,0,.43f,.019f,.19f,Paper);
            string spare=product.id=="clear"?(draft.component==0?"装止水锁":"换回旋扣"):
                product.id=="night"?(draft.component==0?"接收银机":"换手写单"):(draft.component==0?"自动候补":"人工候补");
            Engrave(tray,spare,new Vector3(.13f,.092f,0),.081f,Ink);
            Target(tray,"part","改用"+product.parts[1-draft.component],new Vector3(0,.09f,0),new Vector3(.82f,.20f,.34f),()=>
            {
                if(busy)return;
                draft.component=1-draft.component;
                Changed("已换成"+product.parts[draft.component]+"。"+(draft.component==1?product.partDescription+product.partCost+"。":""));
                StartCoroutine(SeatPart(modelMovement));
            });
            // Both the spare and the installed component act as the same affordance.
            // Parenting the second collider under the tray shares the keyboard slot.
            Vector3 installed = modelMovement.TransformPoint(product.id=="clear" ?
                new Vector3(0,.45f,0) : new Vector3(0,.07f,0));
            var socket=Group(tray,"可拔插组件",tray.InverseTransformPoint(installed));
            socket.gameObject.AddComponent<BoxCollider>().size=product.id=="clear" ?
                new Vector3(.44f,.16f,.44f) : new Vector3(.32f,.16f,.21f);
        }

        private IEnumerator SeatPart(Transform part)
        {
            if(!part) yield break;
            Vector3 at=part.localPosition;
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.25f)
            {
                if(!part)yield break;
                part.localPosition=at+Vector3.up*(1-Mathf.SmoothStep(0,1,t))*.26f;
                yield return null;
            }
            if(part)part.localPosition=at;
        }

        private void MakeModeTool()
        {
            var dial=Group(tools,"操作方式开关",new Vector3(-1.78f,.04f,.18f));
            Cube(dial,"开关底板",0,.035f,0,.78f,.07f,.27f,Olive);
            Cube(dial,"滑轨",-.20f,.079f,0,.23f,.021f,.077f,Ink);
            Cube(dial,"开关帽",-.20f+(draft.mode==0?-.059f:.059f),.105f,0,.115f,.061f,.13f,Amber);
            Cube(dial,"档位标签",.133f,.083f,0,.42f,.018f,.18f,Paper);
            string mode = product.id=="clear"?(draft.mode==0?"读说明":"看刻线图"):
                product.id=="night"?(draft.mode==0?"逐项填数":"整架归零"):(draft.mode==0?"手选班次":"推荐班次");
            Engrave(dial,mode,new Vector3(.133f,.095f,0),.082f,Ink);
            Target(dial,"mode","切换为「"+product.modes[1-draft.mode]+"」",new Vector3(0,.077f,0),
                new Vector3(.80f,.16f,.28f),()=>{ if(busy)return; draft.mode=1-draft.mode; Changed("现在用的是「"+product.modes[draft.mode]+"」。"); });
        }

        private void MakeGuardTool()
        {
            var gate=Group(tools,"确认挡位",new Vector3(-1.78f,.041f,-.18f));
            Cube(gate,"拨盘底座",0,.035f,0,.78f,.07f,.26f,Blue);
            Drum(gate,"三档旋钮",-.22f,.085f,0,.18f,.065f,.18f,Paper);
            var mark=Cube(gate,"转盘指针",-.22f,.125f,0,.019f,.014f,.13f,Ink);
            mark.localRotation=Quaternion.Euler(0,-55+draft.guard*55,0);
            Cube(gate,"复核标签",.13f,.083f,0,.43f,.018f,.18f,Paper);
            string[] guard = product.id=="clear"?new[]{"直接通水","新手检查","每次检查"}:
                product.id=="night"?new[]{"直接交单","复查冷柜","逐架复查"}:new[]{"直接收款","按需核对","逐人核对"};
            Engrave(gate,guard[draft.guard],new Vector3(.13f,.095f,0),.082f,Ink);
            Target(gate,"guard","转到「"+product.guards[(draft.guard+1)%3]+"」",new Vector3(0,.075f,0),
                new Vector3(.79f,.16f,.27f),()=>{ if(busy)return; draft.guard=(draft.guard+1)%3; Changed("现在是「"+product.guards[draft.guard]+"」。"+(draft.guard==0?"":product.guardNote)); });
        }

        private void Lever(Transform parent,string id,string label,Vector3 position,Action pressed)
        {
            var lever=Group(parent,label,position);
            Cube(lever,"铸铁杆座",0,.055f,0,.56f,.11f,.38f,Ink);
            leverPivot=Group(lever,"摇臂枢轴",new Vector3(0,.095f,.07f));
            var arm=Cube(leverPivot,"双节摇臂",0,.12f,.035f,.066f,.27f,.055f,Steel);
            arm.localRotation=Quaternion.Euler(14f,0,0);
            var grip=Drum(leverPivot,"朱红木柄",0,.263f,.071f,.11f,.244f,.11f,Rust);
            grip.localRotation=Quaternion.Euler(0,0,90);
            Cube(lever,"搪瓷铭牌",0,.118f,-.097f,.44f,.017f,.137f,Paper);
            Engrave(lever,label,new Vector3(0,.13f,-.10f),.084f,Ink);
            Target(lever,id,label,new Vector3(0,.20f,0),new Vector3(.56f,.42f,.39f),pressed);
        }

        private void BeginTrials()
        {
            if(busy || signed)return;
            if(draft.tested) ShowTools();
            busy=true; result=Test(product,draft);
            foreach(var affordance in tools.GetComponentsInChildren<TouchPoint>())affordance.enabled=false;
            Physical.Button(tools,"advance","看结果",new Vector3(1.82f,.08f,.27f),new Vector3(.64f,.085f,.21f),Paper,FastForward);
            Guide("观察试用", "", "留意两个人各在哪一步遇到麻烦。点「看结果」可跳过演示。");
            playback=StartCoroutine(Watch());
        }

        private void FastForward()
        {
            if(playback!=null) StopCoroutine(playback);
            playback=null; CompletePlayback();
        }

        private IEnumerator Watch()
        {
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.24f)
            {
                leverPivot.localRotation=Quaternion.Euler(-52f*Mathf.SmoothStep(0,1,t),0,0);
                yield return null;
            }
            for(int i=0;i<2;i++)
            {
                var viewed=result.after[i];
                var user=visitors[i];
                var home=Waiting(i);
                var station=new Vector3(-.41f+i*.43f,.115f,-.26f);
                Caption=viewed.user.name+"："+viewed.user.scene;
                yield return Walk(user,home,station,.55f);
                for(int op=0;op<3;op++)
                {
                    int step=draft.order[op];
                    Caption=viewed.user.name+"　"+product.steps[step]+"　"+
                        (step==0?viewed.user.inspectNote:step==1?(draft.mode==1?viewed.user.fastNote:viewed.user.manualNote):viewed.detail);
                    yield return ShowStep(step,viewed,station,user);
                }
                Caption=viewed.user.name+"用了"+viewed.minutes+"分钟。"+viewed.detail;
                indicators[i].GetComponent<Renderer>().sharedMaterial=Physical.Paint(viewed.error?Rust:viewed.delayed?Amber:Mint);
                faultMarker.gameObject.SetActive(viewed.error);
                yield return Walk(user,station,home,.52f);
                faultMarker.gameObject.SetActive(false);
            }
            playback=null; CompletePlayback();
        }

        private IEnumerator Walk(Transform visitor,Vector3 from,Vector3 to,float duration)
        {
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/duration)
            {
                visitor.localPosition=Vector3.Lerp(from,to,Mathf.SmoothStep(0,1,t))+
                    Vector3.up*Mathf.Abs(Mathf.Sin(t*Mathf.PI*3))*.043f;
                yield return null;
            }
            visitor.localPosition=to;
        }

        private IEnumerator ShowStep(int op,Observation observation,Vector3 station,Transform user)
        {
            Vector3 init=modelMovement.localPosition;
            Quaternion initialRotation=modelMovement.localRotation;
            int slot=Array.IndexOf(draft.order,op);
            var token=tokens[slot];
            float angle=product.id=="clear"?78:product.id=="class"?105:18;
            if(op==2) DisplayOutcome(observation);
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/1.6f)
            {
                float pulse=Mathf.Sin(t*Mathf.PI);
                token.localPosition=Dock(slot)+Vector3.up*(.036f+.081f*pulse);
                user.localRotation=Quaternion.Euler(pulse*(op==0?20:10),0,0);
                if(op==1)
                {
                    modelMovement.localRotation=initialRotation*Quaternion.Euler(0,pulse*angle,0);
                    modelMovement.localPosition=init+Vector3.up*pulse*.06f;
                }
                if(op==2 && observation.error) user.localPosition=station+Vector3.right*Mathf.Sin(t*18)*.03f;
                if(op==2 && sample) sample.localScale = Vector3.one * Mathf.Lerp(.30f,1f,Mathf.SmoothStep(0,1,t));
                yield return null;
            }
            user.localRotation=Quaternion.identity; user.localPosition=station;
            token.localPosition=Dock(slot);
            modelMovement.localRotation=initialRotation; modelMovement.localPosition=init;
            if(op==2 && sample) sample.localScale=Vector3.one;
        }

        private void DisplayOutcome(Observation observation)
        {
            Clear(sample);
            sample=Group(shape,"试用取样　"+observation.user.name,Vector3.zero);
            faultMarker.gameObject.SetActive(observation.error);
            if(product.id=="night")
            {
                // The morning delivery physically grows when zero stock was reported in error.
                var crate=Group(sample,"次日配送箱",new Vector3(-.76f,.015f,-.23f));
                Cube(crate,"箱底",0,.015f,0,.33f,.03f,.26f,Walnut);
                for(int side=-1;side<=1;side+=2)Cube(crate,"箱壁",side*.159f,.075f,0,.025f,.12f,.26f,Wood);
                int count=observation.error?6:2;
                for(int i=0;i<count;i++) Ball(crate,"配送面包",-.077f+i%2*.151f,.084f+i/2*.083f,0,.13f,.105f,.15f,Amber);
            }
            else if(product.id=="clear")
            {
                if(observation.error && draft.component==1)
                {
                    Cube(sample,"尚未打开的止水销",.38f,.20f,.04f,.27f,.05f,.075f,Rust);
                }
                else if(observation.error)
                {
                    Ball(sample,"漏水积液",-.46f,.105f,-.12f,.45f,.027f,.17f,Blue);
                    for(int i=0;i<3;i++)Ball(sample,"渗水水滴",-.49f+i*.037f,.16f+i*.095f,-.06f,.036f,.066f,.036f,Blue);
                }
                else
                {
                    var vial=Group(sample,"测试量杯",new Vector3(.17f,.068f,.11f));
                    Drum(vial,"杯底",0,.025f,0,.19f,.045f,.19f,Steel);
                    Drum(vial,"量杯水位",0,.092f,0,.165f,.103f,.165f,Blue);
                    for(int i=0;i<3;i++)Ball(vial,"出水水滴",0,.21f+i*.115f,0,.038f,.069f,.038f,Mint);
                }
            }
            else
            {
                bool waitlisted=observation.user.risk&&!observation.error;
                var person=Group(sample,observation.error?"缺席登记":waitlisted?"候补队列":"到课学员",
                    new Vector3(observation.error?.80f:waitlisted?.66f:-.17f,observation.error||waitlisted?.08f:.13f,-.18f));
                if(observation.error)
                {
                    Cube(person,"退回的报名凭条",0,.035f,0,.28f,.028f,.16f,Paper);
                    Cube(person,"退回红戳",0,.059f,0,.10f,.014f,.06f,Rust);
                }
                else
                {
                    Drum(person,"学员身体",0,.063f,0,.10f,.105f,.09f,waitlisted?Amber:Olive);
                    Ball(person,"学员头部",0,.15f,0,.087f,.087f,.087f,Clay);
                }
            }
        }

        private void CompletePlayback()
        {
            busy=false; draft.tested=true; Persist(); MakeProduct(); ShowResults();
        }

        private static string Status(int state) => state==2?"出错":state==1?"超时":"准时";

        private int PriorMinutes(int index) => HasComparison ? draft.previousMinutes[index] : result.before[index].minutes;
        private int PriorState(int index) => HasComparison ? draft.previousStates[index] : result.before[index].State;
        private bool HasComparison => draft.previousMinutes?.Length==2 && draft.previousStates?.Length==2;

        private string ChangeLine(int index)
        {
            var current=result.after[index];
            return current.user.name+"（"+current.user.pilotGroup+"）："+PriorMinutes(index)+"→"+current.minutes+"分钟，"+
                (PriorState(index)==current.State?"仍"+Status(current.State):Status(PriorState(index))+"→"+Status(current.State));
        }

        private void ShowResults()
        {
            result=Test(product,draft);
            NewTools();
            DisplayOutcome(result.after[1]);
            for(int i=0;i<2;i++)
            {
                visitors[i].localPosition=Waiting(i);visitors[i].localRotation=Quaternion.identity;
                var observation=result.after[i];
                var color=observation.error?Rust:observation.delayed?Amber:Olive;
                indicators[i].GetComponent<Renderer>().sharedMaterial=Physical.Paint(color);
                int index=i, replay=-1;
                var ticket=Group(tools,"试用票　"+observation.user.name,new Vector3(-1.02f+1.56f*i,.09f,-.65f));
                Cube(ticket,"试用记录",0,0,0,1.45f,.08f,.34f,Paper);
                Cube(ticket,"结果标记",-.68f,.044f,0,.035f,.01f,.27f,color);
                string title=observation.user.name+"　"+observation.user.pilotGroup;
                Engrave(ticket,title,new Vector3(0,.049f,.073f),.106f,Ink);
                Engrave(ticket,Status(observation.State)+"　"+PriorMinutes(i)+"→"+observation.minutes+"分",new Vector3(0,.049f,-.080f),.104f,Ink);
                Target(ticket,"trace"+i,title+" · 查看试用记录",new Vector3(0,.03f,0),new Vector3(1.45f,.10f,.34f),()=>
                {
                    DisplayOutcome(observation);
                    Caption=replay<0?ChangeLine(index)+"。"+observation.detail:
                        observation.user.name+"　第"+(replay+1)+"条记录："+observation.trail[replay];
                    replay=replay+1==observation.trail.Count?-1:replay+1;
                });
            }
            Physical.Button(tools,"revise","再改改",new Vector3(-1.77f,.08f,-.19f),new Vector3(.76f,.11f,.27f),Amber,()=>
            {
                draft.previousMinutes=Array.ConvertAll(result.after, row=>row.minutes);
                draft.previousStates=Array.ConvertAll(result.after, row=>row.State);
                draft.tested=false;Persist();MakeProduct();ShowTools();
                Caption="刚才的两张试用记录留好了。再改一处，就能比出这一改帮了谁。";
            });
            Lever(tools,"test","重看试用",new Vector3(1.85f,.02f,-.52f),BeginTrials);
            for(int i=0;i<2;i++)
            {
                int index=i;
                MakeStamp(i==0?"pilot":"pilot1","先试"+product.people[i].pilotGroup,
                    new Vector3(i==0?-1.73f:1.80f,.05f,i==0?.29f:.10f),Olive,result.CanPilot(i),()=>Sign(false,index));
            }
            MakeStamp("rollout","全面采用",new Vector3(-1.73f,.05f,.76f),Rust,result.canRollout,()=>Sign(true,0));
            BackTool(); ShiftEntrance();
            string reference=HasComparison?"上次和这次":"原样和这次";
            Caption=reference+"相比　"+ChangeLine(0)+"；"+ChangeLine(1)+"。点姓名牌看具体经过。";
            if(!result.changed)
                Guide("原样试完了", "revise", "点「再改改」动手改一处，然后看看两个人的结果怎么变。");
            else if(result.errors==result.after.Length)
                Guide("两边都出了错", "revise", "点姓名牌看他们分别卡在哪一步，再点「再改改」。");
            else
                Guide("这次改动给谁用？", null, "可让顺利办完的一类人先试（"+Fund.WorkshopDays(false)+"天、"+Fund.WorkshopCash(false)+"万元），也能再改。"+
                    (result.canRollout?"也可全面采用（"+Fund.WorkshopDays(true)+"天、"+Fund.WorkshopCash(true)+"万元）。":"这次试用还不适合全面采用。"));
        }

        private void MakeStamp(string id,string label,Vector3 position,Color color,bool active,Action press)
        {
            var stamp=Group(tools,label,position);
            Cube(stamp,"印台",0,.045f,0,.66f,.08f,.30f,active?color:Steel);
            Drum(stamp,"印柄",-.18f,.135f,.02f,.08f,.13f,.08f,Walnut);
            Ball(stamp,"印钮",-.18f,.215f,.02f,.145f,.095f,.14f,active?Amber:Steel);
            bool broad=id=="rollout";
            var person=product.people[id=="pilot1"?1:0];
            string top=broad?label:person.name+"这组";
            string bottom=broad?(active?"":"待改"):(active?"试":"待改：")+person.pilotGroup;
            Engrave(stamp,top,new Vector3(.09f,.09f,bottom.Length==0?0:.060f),.081f,active?Paper:Ink);
            Engrave(stamp,bottom,new Vector3(.09f,.09f,-.066f),Mathf.Min(.081f,.50f/Math.Max(1,bottom.Length)),active?Paper:Ink);
            if(!broad)label="先试"+person.pilotGroup+"（"+person.name+"）";
            Target(stamp,id,label+" · "+(active?Fund.WorkshopDays(broad)+"天、"+Fund.WorkshopCash(broad)+"万元":"暂不可用"),
                new Vector3(0,.12f,0),new Vector3(.67f,.25f,.31f),()=>
            {
                if(active)press();
                else if (!result.changed) Caption="这次试的是原方案。点「再改改」，至少改一处再请他们试。";
                else if(!broad){
                    var user=result.after[id=="pilot"?0:1];
                    Caption=user.user.name+"这次没办成。"+user.detail+"先改一处，再请这组人试。";
                }
                else Caption=result.errors>0?product.founder+"：“"+product.reason+"”":"两个人都超时了。再试试更省时间的办法，或者先小范围试行。";
            });
        }

        private void Sign(bool broad,int index)
        {
            if(signed || busy || (broad ? !result.canRollout : !result.CanPilot(index)))return;
            signed=true;
            string time=result.saved==0?"总用时和原来一样":(result.saved>0?"合计比原来快":"合计比原来慢")+Math.Abs(result.saved)+"分钟";
            string part=draft.component==1?"改用"+product.parts[1]+"，"+product.partCost+"。":"";
            var served=result.after[index];
            string summary=broad?product.artifact+"："+product.full+"。"+part+"两人都完成了试用，"+time+"。":
                product.artifact+"先给"+served.user.pilotGroup+"试用。"+part+served.user.name+"用了"+served.minutes+"分钟。"+served.detail;
            CaptureSchoolForm(broad,index);
            onFinish?.Invoke(broad?result.score:result.pilotScores[index],summary,broad);
        }
    }
}
