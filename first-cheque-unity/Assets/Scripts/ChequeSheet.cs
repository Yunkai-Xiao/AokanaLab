using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace FirstCheque
{
    // A spread held up to the camera. The ink, paper, stamp, and pick surfaces
    // all share one transform so printed controls stay aligned while resizing.
    [DefaultExecutionOrder(80)]
    public sealed partial class ChequeSheet : MonoBehaviour
    {
        const float PageWidth=1040, PageHeight=632;
        static readonly Color Leather=Tone("#2F5344"), Pine=Tone("#29533F"), Ink=Tone("#302F27"),
            Faded=Tone("#64634F"), Ochre=Tone("#967746"), Brass=Tone("#BE9F57"),
            Rust=Tone("#A54732"), Ivory=Tone("#F7EBD0"), Rule=Tone("#C6B699");

        sealed class Hotspot
        {
            public string key;
            public GameObject outline;
        }

        Camera eye;
        FloorSave draft;
        Company firm;
        DealState deal;
        float cash;
        Func<string> focusKey, getNotice;
        Material paper;
        Font serif,sans;
        readonly List<Mesh> meshes=new List<Mesh>();
        readonly List<Hotspot> zones=new List<Hotspot>();
        readonly Dictionary<string,GameObject> checks=new Dictionary<string,GameObject>();
        readonly Dictionary<string,GameObject> bands=new Dictionary<string,GameObject>();
        TextMesh amountValue,shareValue,written,agreement,warning;
        Transform stamp;
        GameObject seal;
        string oldPromise, oldWarning;
        float oldAmount=float.NaN,oldShare=float.NaN;
        bool firstSync=true;

        static Color Tone(string value){ColorUtility.TryParseHtmlString(value,out var color);return color;}
        static Vector3 Pos(float x,float y,float z)=>new Vector3(x-PageWidth*.5f,PageHeight*.5f-y,z);

        public void Open(Camera camera,Company company,DealState state,FloorSave save,float available,
            Action<bool,int> turn,Action<Commitment> choose,Action sign,Action back,Func<string> focus,Func<string> notice,Action keep=null,Action<string> tell=null)
        {
            eye=camera;firm=company;deal=state;draft=save;cash=available;focusKey=focus;getNotice=notice;
            sans=Resources.Load<Font>("Fonts/DeskSans");serif=Resources.Load<Font>("Fonts/DeskSerif");
            paper=new Material(Resources.Load<Shader>("BookPaper"));
            Spread();
            storeQuote=keep;quoteNotice=tell;
            if(Financing.Active(save.fund)){
                capitalLeft=Section("融资订单底联",CapitalAllocation);
                meetingLeft=Section("会谈手记",()=>{MeetingNotes();Pad("capitalPlan",39,575,348,32,"查看钱花在哪儿",()=>SetCapitalLeaf(0),false);});
                capitalRight=Section("采购附件",Procurement);
                quoteRight=Section("报价正本",()=>OfferPage(company,turn,choose,sign,back));
                SetCapitalLeaf(save.capitalLeaf,false);
            }else{MeetingNotes();OfferPage(company,turn,choose,sign,back);}
            Fit();Synchronize();
        }

        void OfferPage(Company company,Action<bool,int> turn,Action<Commitment> choose,Action sign,Action back){
            Text("title","投资报价单",452,39,34,Ink,true);
            Text("client","收件人　"+firm.name+"　"+firm.founder,453,88,16,Faded);
            Block(452,121,545,2,0,Ink);
            Text("amount heading",Financing.Active(draft.fund)?"你出多少钱":"出资金额",452,141,18,Pine,true);
            Text("share heading","你要多少股份",732,141,18,Pine,true);
            amountValue=Stepper(452,174,"amount","调整出资金额",v=>turn(true,v));
            shareValue=Stepper(732,174,"share","调整持股比例",v=>turn(false,v));
            if(Financing.Active(draft.fund))voteInk=Text("团队表决权","",732,232,13,Faded);
            Text("promise heading","投了钱，你答应做什么？",452,248,23,Ink,true);
            Text("pick caption","勾选一项",995,255,15,Faded,false,TextAnchor.UpperRight);
            for(int i=0;i<company.commitments.Length;i++){
                var term=company.commitments[i];
                Clause(term,286+63*i,()=>choose(term));
            }
            written=Text("written","",452,486,20,Pine,true);
            agreement=Text("alignment","",453,520,15,Faded);
            warning=Text("notice","",453,542,15,Rust);
            Pad("back",452,569,132,43,"收起草稿",back,false);
            Pad("sign",775,560,222,54,"签字，给对方看",sign,true);
            Text("navigation","Tab 选取　回车确认",593,582,13,Faded);

            // The actual turned wooden stamp moves onto the paper when the player signs.
            stamp=RoomCast.Prop(transform,"stamp",Vector3.zero).transform;
            stamp.localScale=Vector3.one*201;
            stamp.localRotation=Quaternion.Euler(-46,15,-12);
            foreach(var col in stamp.GetComponentsInChildren<Collider>())col.enabled=false;
            stamp.localPosition=Pos(748,591,-10);
            seal=new GameObject("朱印");seal.transform.SetParent(transform,false);
            var red=Block(635,559,111,42,-4,Rust,2);red.transform.SetParent(seal.transform,true);
            var inside=Block(638,562,105,36,-5,Ivory,1);inside.transform.SetParent(seal.transform,true);
            var print=Text("seal imprint","报价已递交",690,569,18,Rust,true,TextAnchor.UpperCenter);
            print.transform.SetParent(seal.transform,true);
            seal.SetActive(false);
        }

        void Spread()
        {
            Block(-4,-1,1051,641,19,Tone("#554837"),13);
            Block(-5,-5,1050,639,16,Leather,12);
            Block(3,2,1034,627,15,Brass,8);
            Block(4,3,1032,625,14,Leather,8);
            Block(11,10,1018,612,12,Tone("#B19F7C"),6);
            Block(12,9,1016,610,11,Tone("#D5C8A6"),5);
            Block(13,7,1014,608,10,Tone("#E5D9B9"),4);
            Block(15,5,405,607,9,Tone("#EEE3C6"),4);
            Block(417,5,608,607,9,Ivory,4);
            Block(407,6,6,605,8,Tone("#DBCEAB"));
            Block(413,6,5,605,7,Tone("#BAAB8A"));
            Block(418,6,4,605,7,Tone("#D5C5A6"));
            Block(422,6,5,605,7,Tone("#EADDCA"));
            // Twin ruled lines and a numbered register give each sheet its own purpose.
            Block(38,47,4,35,0,Rust);
            Block(39,104,348,1,0,Rule);
            Block(38,355,348,1,0,Rule);
        }

        void MeetingNotes()
        {
            Text("notebook title","见面时谈了什么",57,43,31,Ink,true);
            Text("folio",firm.name,386,55,19,Pine,true,TextAnchor.UpperRight);
            var spoken=deal.conversation;
            Text("own heading","你说过",39,126,16,Pine);
            Text("player quote",Wrap(spoken==null?"还没和"+firm.founder+"谈过条件。":"“"+spoken.label+"”",17),
                39,155,19,Ink,true);
            Text("founder heading",firm.founder+(spoken==null?"的打算":"当时的回答"),39,217,16,Pine);
            bool night=NightNegotiation.Active(draft.fund,firm.id);
            string heard=spoken!=null?spoken.response:night?NightNegotiation.Voice(draft.fund):firm.voice;
            Text("founder quote",Wrap("“"+heard+"”",19),39,247,17,Ink);
            if(night){
                string slip=deal.nightNegotiation==2?"最后一次报价　原单 "+deal.nightOfferAmount.ToString("0.#")+"万 / "+deal.nightOfferEquity.ToString("0.#")+"%":
                    NightNegotiation.Document(draft.fund)+(deal.nightAsked?(NightNegotiation.BuyerWeek(draft.fund)?"　采购会需要股东引荐":"　店长要看一次晚班试改"):"");
                Text("night slip",Wrap(slip,22),39,310,15,Pine,true);
            }
            if(firm.id=="clear"){
                var observation=ClearBatch.ChequeNote(draft.fund);
                if(!string.IsNullOrEmpty(observation))
                    Text("observed sample",Wrap("退件实测　"+observation,22),39,310,15,Pine,true);
            }
            Text("comparison title","谈到的钱和股份",39,377,21,Ink,true);
            Text("ask label",firm.name+"想筹",39,430,16,Faded);
            Text("rival label",firm.rival.name+"出价",39,478,16,Faded);
            Text("ask",FloorGame.Money(firm.ask.amount)+"元换"+firm.ask.equity+"%",386,426,20,Ink,false,TextAnchor.UpperRight);
            Text("rival",FloorGame.Money(firm.rival.amount)+"元换"+firm.rival.equity+"%",386,474,20,Ink,false,TextAnchor.UpperRight);
            Block(39,467,348,1,0,Rule);Block(39,517,348,1,0,Rule);
            Text("available","手头可用",39,549,16,Pine);
            Text("cash",FloorGame.Money(cash)+"元",386,542,23,Pine,true,TextAnchor.UpperRight);
        }

        TextMesh Stepper(float x,float y,string id,string label,Action<int> change)
        {
            Block(x,y,264,54,1,Tone("#E8DBB9"),3);
            var value=Text(id+" value","",x+132,y+9,25,Ink,true,TextAnchor.UpperCenter);
            foreach(int sign in new[]{-1,1}){
                float at=x+(sign<0?0:211);
                string key=sign<0?id+"-down":id;
                Block(at,y,53,54,-1,Leather,2);
                Block(at+18,y+26,17,2,-3,Ivory);
                if(sign>0)Block(at+25.5f,y+18.5f,2,17,-3,Ivory);
                var target=Hit(key,label+(sign<0?"（减少）":"（增加）"),at,y,53,54,
                    ()=>change(sign*((Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift))?5:1)));
                target.turn=change;
            }
            return value;
        }

        void Clause(Commitment term,float y,Action select)
        {
            string key="promise-"+term.id;
            bands[key]=Block(452,y,545,59,1,Tone("#E0E3C9"),2);
            Block(452,y+60,545,1,0,Rule);
            Block(457,y+15,27,27,-1,Pine,2);Block(459,y+17,23,23,-2,Ivory,1);
            var check=new GameObject("墨勾");check.transform.SetParent(transform,false);
            var a=Stroke(463,y+29,469,y+35,3.5f,-4,Pine);
            var b=Stroke(469,y+35,479,y+22,3.5f,-4,Pine);
            a.transform.SetParent(check.transform,true);b.transform.SetParent(check.transform,true);
            checks[key]=check;
            Text(key+" label",term.label,499,y+1,20,Ink,true);
            var detail=Fund.UsesYard(draft.fund,firm.id) && term.id=="channel"
                ?"本季为两名学员谈妥带薪试岗，班次要本人同意。":term.summary;
            Text(key+" details",detail,499,y+30,15,Faded);
            Hit(key,term.label,452,y,545,60,select);
        }

        void Pad(string id,float x,float y,float w,float h,string text,Action act,bool primary)
        {
            Block(x,y,w,h,0,primary?Rust:Rule,3);
            if(!primary)Block(x+2,y+2,w-4,h-4,-1,Ivory,1);
            Text(id+" title",text,x+w*.5f,y+h*.5f,primary?22:17,primary?Ivory:Ink,true,TextAnchor.MiddleCenter);
            Hit(id,text,x,y,w,h,act);
        }

        TouchPoint Hit(string key,string caption,float x,float y,float width,float height,Action press)
        {
            var g=new GameObject(caption);g.transform.SetParent(transform,false);
            g.transform.localPosition=Pos(x+width/2,y+height/2,-5);
            var box=g.AddComponent<BoxCollider>();box.size=new Vector3(width,height,3);
            var target=Physical.Hit(g,key,caption,press);
            var line=Block(x+3,y+height-4,width-6,3,-5,Brass);
            zones.Add(new Hotspot{key=key,outline=line});
            return target;
        }

        TextMesh Text(string name,string text,float x,float y,float size,Color color,bool display=false,
            TextAnchor anchor=TextAnchor.UpperLeft)
        {
            var g=new GameObject(name);g.transform.SetParent(transform,false);g.transform.localPosition=Pos(x,y,-7);
            var t=g.AddComponent<TextMesh>();t.font=display?serif:sans;t.fontSize=76;t.characterSize=size*10f/76f;
            t.anchor=anchor;t.alignment=anchor==TextAnchor.UpperRight?TextAlignment.Right:TextAlignment.Left;
            t.lineSpacing=.96f;t.richText=false;t.text=text;t.color=color;
            var r=g.GetComponent<MeshRenderer>();r.sharedMaterial=t.font.material;r.shadowCastingMode=ShadowCastingMode.Off;
            r.receiveShadows=false;
            return t;
        }

        // Cut each corner with a short bevel. All ink under the interactable
        // type is opaque geometry, including when the book crosses a bright lamp.
        GameObject Block(float x,float y,float w,float h,float depth,Color color,float bevel=0)
        {
            float b=Mathf.Min(bevel,Mathf.Min(w,h)/2);
            var corners=new[]{new Vector2(x+b,y),new Vector2(x+w-b,y),new Vector2(x+w,y+b),
                new Vector2(x+w,y+h-b),new Vector2(x+w-b,y+h),new Vector2(x+b,y+h),new Vector2(x,y+h-b),new Vector2(x,y+b)};
            var verts=new Vector3[8];var colors=new Color[8];
            for(int i=0;i<8;i++){verts[i]=Pos(corners[i].x,corners[i].y,depth);colors[i]=color;}
            return Polygon(verts,corners,colors,new[]{0,1,2,0,2,3,0,3,4,0,4,5,0,5,6,0,6,7});
        }
        GameObject Stroke(float x0,float y0,float x1,float y1,float thickness,float depth,Color color)
        {
            var start=new Vector2(x0,y0);var end=new Vector2(x1,y1);
            var normal=new Vector2(-(end-start).y,(end-start).x).normalized*(thickness*.5f);
            var corners=new[]{start+normal,end+normal,end-normal,start-normal};
            var v=new Vector3[4];for(int i=0;i<4;i++)v[i]=Pos(corners[i].x,corners[i].y,depth);
            return Polygon(v,corners,new[]{color,color,color,color},new[]{0,1,2,0,2,3});
        }
        GameObject Polygon(Vector3[] vertices,Vector2[] uv,Color[] colors,int[] triangles)
        {
            var g=new GameObject("纸墨");g.transform.SetParent(transform,false);
            var m=new Mesh{vertices=vertices,uv=uv,colors=colors,triangles=triangles};
            m.RecalculateBounds();meshes.Add(m);
            g.AddComponent<MeshFilter>().sharedMesh=m;
            var r=g.AddComponent<MeshRenderer>();r.sharedMaterial=paper;
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            return g;
        }

        static string Wrap(string text,int width)
        {
            var output=new StringBuilder();int n=0;
            foreach(char c in text){
                if(c=='\n'){output.Append(c);n=0;continue;}
                if(n>=width && "，。？！、”」".IndexOf(c)<0){output.Append('\n');n=0;}
                output.Append(c);n++;
            }
            return output.ToString();
        }

        void Fit()
        {
            transform.SetPositionAndRotation(eye.transform.position+eye.transform.forward*1.7f,eye.transform.rotation);
            float visibleHeight=eye.orthographicSize*2;
            float unit=Mathf.Min(visibleHeight*.90f/(PageHeight+12),visibleHeight*eye.aspect*.94f/(PageWidth+12));
            transform.localScale=Vector3.one*unit;
        }
        void Synchronize()
        {
            string selected=draft.promise??"";string key="promise-"+selected;
            if(firstSync || selected!=oldPromise){
                firstSync=false;oldPromise=selected;
                foreach(var row in checks)row.Value.SetActive(row.Key==key);
                foreach(var row in bands)row.Value.SetActive(row.Key==key);
                var picked=Array.Find(firm.commitments,c=>c.id==selected);
                written.text="我答应　"+(picked==null?"尚未勾选":picked.label);
                agreement.color=Faded;
                if(picked==null && Financing.Active(draft.fund) && deal.conversation!=null){
                    var previous=Array.Find(firm.commitments,c=>c.id==deal.conversation.approach);
                    agreement.text=previous==null?"选一条写进合同。":"当面谈过“"+previous.label+"”，请勾选你愿意签的那一条。";
                }else if(picked==null)agreement.text="点上面任意一行，把这条写进报价。";
                else if(NightNegotiation.RequestedChange(draft.fund,deal,selected)){
                    agreement.color=Pine;
                    agreement.text=deal.nightPriceConcern?"已按沈禾的意思改约。她也提出要再谈出资或股比。":"已按沈禾当面提出的要求改约。";
                }
                else if(deal.conversation==null)agreement.text="对方签字后，你就要照这句话做。";
                else if(deal.conversation.approach==selected)agreement.text="和你在会谈中说的一致。";
                else{
                    var spoken=Array.Find(firm.commitments,c=>c.id==deal.conversation.approach);
                    agreement.color=Rust;
                    agreement.text=spoken==null?"这项承诺和你先前说的不同。":"和口头约定不同。你之前谈的是“"+spoken.label+"”。";
                }
            }
            if(oldAmount!=draft.amount){oldAmount=draft.amount;amountValue.text=FloorGame.Money(oldAmount)+"元";}
            if(oldShare!=draft.share){oldShare=draft.share;shareValue.text=oldShare+"%";}
            string note=getNotice();
            if(string.IsNullOrEmpty(note))note=draft.amount>cash?"这笔报价超过了手头的现金。":"";
            if(oldWarning!=note){oldWarning=note;warning.text=note;}
            if(capitalLeft)RefreshCapitalInk();
            string focused=focusKey();
            foreach(var z in zones)if(z.outline.activeSelf!=(z.key==focused))z.outline.SetActive(z.key==focused);
        }
        public void Stamp(float t,bool printed)
        {
            float smooth=t*t*(3-2*t);
            stamp.localPosition=Vector3.Lerp(Pos(748,591,-10),Pos(687,584,-13),smooth)+
                new Vector3(0,Mathf.Sin(t*Mathf.PI)*31,-Mathf.Sin(t*Mathf.PI)*37);
            if(printed){stamp.localPosition+=new Vector3(42,23,-17);seal.SetActive(true);}
        }
        void LateUpdate(){Fit();Synchronize();}
        void OnDestroy()
        {
            foreach(var m in meshes)if(m)Destroy(m);
            if(paper)Destroy(paper);
        }
    }
}
