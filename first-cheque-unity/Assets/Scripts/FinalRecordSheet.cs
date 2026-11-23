using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace FirstCheque
{
    [DefaultExecutionOrder(80)]
    public sealed class FinalRecordSheet : MonoBehaviour
    {
        const int LineWidth=34, LinesPerPage=7;
        readonly List<KeyValuePair<string,string>> pages=new List<KeyValuePair<string,string>>();
        readonly Dictionary<string,Transform> tabs=new Dictionary<string,Transform>();
        Camera eye;
        ReportRow company;
        Transform sheet,content;
        int page;
        Action<int> savePage;
        Action close;
        Func<string> focus;
        string previousFocus;
        bool offer;
        static Color Tone(string value){ColorUtility.TryParseHtmlString(value,out var tint);return tint;}
        static readonly Color Cover=Tone("#315347"),Paper=Tone("#DACDAF"),Ink=Tone("#303B34"),
            Rust=Tone("#915739"),Rule=Tone("#AA9B7F"),Ivory=Tone("#EDDFC0");

        internal void Open(Camera cam,ReportRow row,int start,Action<int> save,Action back,Func<string> keyboard,bool withOffer=false,string orderReceipt=null){
            offer=withOffer;
            eye=cam;company=row;savePage=save;close=back;focus=keyboard;
            string news=row.news??"";
            if(!string.IsNullOrEmpty(orderReceipt))AddSection("追加订单回款",new[]{orderReceipt});
            foreach(var a in row.actions??new List<FundAction>()){
                if(a==null)continue;
                string condition=a.time+"个工作日　／　"+(a.cost==0?"无额外支出":"支出"+a.cost+"万元");
                bool fullDetails=a.changes?.Length>0 && a.summary==string.Join("",a.changes);
                var lines=new List<string>{condition};
                if(!fullDetails && !string.IsNullOrEmpty(a.summary))lines.Add(a.summary);
                if(a.changes!=null)lines.AddRange(a.changes);
                AddSection(a.label??"经营记录",lines);
                string repeated=a.id=="workshop" && a.changes?.Length>0?
                    "本季改动包括"+string.Join("、",a.changes)+"。"+a.summary:a.summary;
                if(!string.IsNullOrEmpty(repeated) && news.StartsWith(repeated,StringComparison.Ordinal))
                    news=news.Substring(repeated.Length).TrimStart();
            }
            AddSection(offer?"继续持有要看什么":"季度回访和股份去向",offer?new[]{news,Fund.Company(row.id).market.risk}:new[]{news,row.exit?.reason});
            if(pages.Count==0)AddSection("经营记录",new[]{"这家公司本季没有留下经营回执。"});
            page=Mathf.Clamp(start,0,pages.Count-1);
            sheet=new GameObject("归档卷宗").transform;sheet.SetParent(transform,false);
            Box(sheet,"布面档案夹",0,0,6,988,618,8,Cover);
            Box(sheet,"叠放的收据",2,-2,0,948,580,5,Rule);
            Box(sheet,"本页原件",0,2,-5,938,574,5,Paper);
            for(int i=0;i<3;i++)Box(sheet,"装订夹",-453,151-i*150,-13,39,9,4,Cover);
            Box(sheet,"印刷红线",-402,0,-10,2,540,2,Rust);
            Fit();Draw();
        }

        void AddSection(string title,IEnumerable<string> original){
            var lines=new List<string>();
            void FilePage(){
                if(lines.Count==0)return;
                pages.Add(new KeyValuePair<string,string>(title,string.Join("\n",lines)));
                lines.Clear();
            }
            foreach(string source in original){
                if(string.IsNullOrWhiteSpace(source))continue;
                foreach(string paragraph in source.Replace("\r","").Split('\n')){
                    if(paragraph.Length==0)continue;
                    var paragraphLines=new List<string>();
                    var text=new StringBuilder();float units=0;
                    foreach(char c in paragraph){
                        float advance=c<128?.62f:1f;
                        bool mark="。，；！？：、”」）》）".IndexOf(c)>=0;
                        if(units+advance>LineWidth && !mark && text.Length>0){paragraphLines.Add(text.ToString());text.Clear();units=0;}
                        text.Append(c);units+=advance;
                    }
                    if(text.Length>0)paragraphLines.Add(text.ToString());
                    if(lines.Count+paragraphLines.Count>LinesPerPage)FilePage();
                    foreach(var line in paragraphLines){
                        if(lines.Count==LinesPerPage)FilePage();
                        lines.Add(line);
                    }
                }
            }
            FilePage();
        }
        void Fit(){
            transform.SetPositionAndRotation(eye.transform.position+eye.transform.forward*1.57f,eye.transform.rotation);
            transform.localScale=Vector3.one*Mathf.Min(eye.orthographicSize*2*.97f/620,eye.orthographicSize*2*eye.aspect*.97f/990);
        }
        void LateUpdate(){
            if(!eye)return;Fit();
            string active=focus();if(active==previousFocus)return;previousFocus=active;
            foreach(var tab in tabs)tab.Value.gameObject.SetActive(active==tab.Key);
        }
        static Transform Box(Transform p,string name,float x,float y,float z,float w,float h,float d,Color tint)=>
            Physical.Shape(p,name,PrimitiveType.Cube,new Vector3(x,y,z),new Vector3(w,h,d),tint).transform;
        static void Words(Transform p,string text,float x,float y,float size,Color color,TextAnchor anchor=TextAnchor.MiddleLeft){
            var label=Physical.Label(p,text,new Vector3(x,y,-22),size,color,false);
            label.anchor=anchor;label.alignment=anchor==TextAnchor.MiddleCenter?TextAlignment.Center:TextAlignment.Left;
            label.lineSpacing=1.28f;
        }
        void Draw(){
            if(content){content.gameObject.SetActive(false);Destroy(content.gameObject);}
            content=new GameObject("翻开的回执").transform;content.SetParent(sheet,false);
            tabs.Clear();previousFocus=null;
            Words(content,company.name+(offer?"    ／    收购报价附件":"    ／    季末归档"), -368,249,20,Cover);
            Words(content,(page+1)+" / "+pages.Count,351,248,19,Ink,TextAnchor.MiddleCenter);
            Words(content,pages[page].Key,-368,187,32,Ink);
            Box(content,"账页横线",7,151,-12,750,2,2,Rule);
            Words(content,pages[page].Value,-367,113,22,Ink,TextAnchor.UpperLeft);
            if(page>0)Tab("recordPrev","上一页",-274,()=>Turn(page-1));
            if(page+1<pages.Count)Tab("recordNext","下一页",-76,()=>Turn(page+1));
            Tab("recordBack","合上回执",299,close);
        }
        void Turn(int next){page=next;savePage(page);Draw();}
        void Tab(string key,string label,float x,Action action){
            var button=Box(content,label,x,-231,-13,170,43,5,Cover);
            Words(content,label,x,-231,20,Ivory,TextAnchor.MiddleCenter);
            tabs[key]=Box(content,"选中页签",x,-252,-17,158,3,2,Rust);
            tabs[key].gameObject.SetActive(false);
            Physical.Hit(button.gameObject,key,label,action);
        }
    }
}
