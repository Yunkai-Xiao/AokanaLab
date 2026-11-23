using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Rendering;

namespace FirstCheque
{
    // A second camera draws type and the objective pointer over the miniature.
    public sealed partial class FilmHud : MonoBehaviour
    {
        public Camera Camera { get; private set; }
        readonly Dictionary<string,TextMesh> type = new Dictionary<string,TextMesh>();
        readonly HashSet<string> visible = new HashSet<string>();
        readonly List<Rect> hits = new List<Rect>();
        Font sans, serif;
        Material ink;
        GameObject bottom, top, shade, guidePaper, hoverPaper, pointer;
        float w = 640;
        static readonly Color Ivory = new Color(1,.966f,.87f), Gold = new Color(1,.80f,.43f), Pale = new Color(.85f,.89f,.82f);
        static readonly Color Dark = new Color(.032f,.074f,.063f,.94f);
        static readonly Color Clear = new Color(.032f,.074f,.063f,0);
        const string Closing = "，。；：！？、）】》〉」』”’…％";
        const string Opening = "（【《〈「『“‘";

        public void Init(Camera main)
        {
            gameObject.layer = 5;
            transform.position = new Vector3(0,0,-500);
            Camera = gameObject.AddComponent<Camera>();
            Camera.depth = main.depth+1;
            Camera.clearFlags = CameraClearFlags.Depth;
            Camera.orthographic = true;
            Camera.orthographicSize = 360;
            Camera.cullingMask = 1<<5;
            Camera.nearClipPlane = .1f;
            Camera.farClipPlane = 10;
            sans = Resources.Load<Font>("Fonts/DeskSans");
            serif = Resources.Load<Font>("Fonts/DeskSerif");
            ink = new Material(Resources.Load<Shader>("FilmInk"));

            var subtitleInk=new Color(.032f,.065f,.054f,.83f);
            bottom = MeshObject("Dialogue shade",
                new[]{new Vector3(0,0),new Vector3(1,0),new Vector3(0,.64f),new Vector3(1,.64f),new Vector3(0,1),new Vector3(1,1)},
                new[]{0,2,1,1,2,3,2,4,3,3,4,5},new[]{Dark,Dark,subtitleInk,subtitleInk,Clear,Clear},0);
            top = Paper("Upper shade",Clear,Clear,new Color(.03f,.05f,.04f,.72f),new Color(.03f,.05f,.04f,.72f),0);
            shade = Paper("Paused",Dark,Dark,Dark,Dark,1);
            guidePaper = Paper("Objective ink",Dark,Dark,Dark,Dark,2);
            hoverPaper = Paper("Object caption",Dark,Dark,Dark,Dark,3);
            pointer = MakePointer();
        }

        GameObject MeshObject(string name,Vector3[] vertices,int[] faces,Color[] colors,int order)
        {
            var obj = new GameObject(name);
            obj.layer = 5;
            obj.transform.SetParent(transform,false);
            var mesh = new Mesh { name=name, vertices=vertices, triangles=faces, colors=colors };
            obj.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = obj.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = ink;
            renderer.sortingOrder = order;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            renderer.receiveShadows = false;
            return obj;
        }

        GameObject Paper(string name,Color bl,Color br,Color tl,Color tr,int order)
        {
            return MeshObject(name,new[]{new Vector3(0,0),new Vector3(1,0),new Vector3(0,1),new Vector3(1,1)},
                new[]{0,2,1,1,2,3},new[]{bl,br,tl,tr},order);
        }

        GameObject MakePointer()
        {
            // The dark rim keeps the brass pointer visible over pale labels.
            var edge = new Color(.075f,.13f,.11f);
            return MeshObject("Point to next action",
                new[]{new Vector3(-10,15),new Vector3(0,0),new Vector3(10,15),new Vector3(0,19),
                      new Vector3(-7,14),new Vector3(0,4),new Vector3(7,14),new Vector3(0,16)},
                new[]{0,1,2,0,2,3,4,5,6,4,6,7},new[]{edge,edge,edge,edge,Gold,Gold,Gold,Ivory},3);
        }

        static void Place(GameObject obj,float left,float bottomY,float width,float height)
        {
            obj.transform.localPosition = new Vector3(left,bottomY,3);
            obj.transform.localScale = new Vector3(width,height,1);
        }

        void Layout(bool menu=false)
        {
            w = Camera.aspect*360;
            top.SetActive(true);
            bottom.SetActive(true);
            Place(top,-w,279,2*w,81);
            Place(bottom,-w,-360,2*w,180);
            shade.SetActive(menu);
            if(menu) Place(shade,-w,-360,2*w,720);
            pointer.SetActive(false);
            guidePaper.SetActive(false);
            hoverPaper.SetActive(false);
            visible.Clear();
            hits.Clear();
            BeginActions();
        }

        void Line(string id,string str,float x,float y,float size,Color color,TextAnchor anchor=TextAnchor.UpperLeft,bool display=false)
        {
            if(string.IsNullOrEmpty(str)) return;
            if(str.IndexOf('·')>=0) str=str.Replace('·','　');
            visible.Add(id);
            if(!type.TryGetValue(id,out var t)){
                var obj = new GameObject(id);
                obj.layer = 5;
                obj.transform.SetParent(transform,false);
                t = obj.AddComponent<TextMesh>();
                t.font = display?serif:sans;
                t.fontSize = 76;
                t.lineSpacing = 1f;
                t.richText = false;
                var r = obj.GetComponent<MeshRenderer>();
                r.sharedMaterial = t.font.material;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.sortingOrder = 4;
                type[id] = t;
            }
            t.gameObject.SetActive(true);
            t.anchor = anchor;
            t.alignment = anchor==TextAnchor.UpperRight?TextAlignment.Right:TextAlignment.Left;
            t.characterSize = size*(10f/76);
            t.color = color;
            if(t.text!=str) t.text = str;
            t.transform.localPosition = new Vector3(x,y,2);
        }

        static float Units(char c) => c<128 ? .57f : 1f;
        static bool Word(char c) => c<128 && (char.IsLetterOrDigit(c)||c=='.'||c=='%');
        static string Wrap(string text,float units)
        {
            if(string.IsNullOrEmpty(text)) return "";
            var result = new StringBuilder(text.Length+8);
            float line = 0, unitsAtPause=0;
            int pause=-1;
            for(int i=0;i<text.Length;i++){
                char ch = text[i];
                if(ch=='\n'){ result.Append(ch); line=0; pause=-1; continue; }
                int end = i+1;
                // Keep short Latin words, amounts and Chinese punctuation on the same line.
                if(Word(ch)) while(end<text.Length&&Word(text[end])) end++;
                if(Opening.IndexOf(ch)>=0 && end<text.Length && text[end]!='\n') end++;
                while(end<text.Length && Closing.IndexOf(text[end])>=0) end++;
                float count=0;
                for(int j=i;j<end;j++) count+=Units(text[j]);
                if(line>0 && line+count>units){
                    if(pause>=0 && unitsAtPause>=units*.4f){
                        result.Insert(pause,'\n');
                        line-=unitsAtPause;
                    }else {result.Append('\n'); line=0;}
                    pause=-1;
                }
                if(line==0 && ch==' ' && end==i+1) continue;
                result.Append(text,i,end-i);
                line+=count;
                if("。！？，、；：".IndexOf(text[end-1])>=0){pause=result.Length;unitsAtPause=line;}
                i=end-1;
            }
            return result.ToString();
        }
        static float Width(string s,float size)
        {
            float max=0, current=0;
            foreach(char c in s){if(c=='\n'){max=Mathf.Max(max,current);current=0;}else current+=Units(c)*size;}
            return Mathf.Max(current,max);
        }
        static int Lines(string s)
        {
            int n=1;
            foreach(char c in s) if(c=='\n') n++;
            return n;
        }

        float Margin => Mathf.Clamp(w*.055f,18,38);

        void Objective(string title,string action,float x,float headerY)
        {
            if(string.IsNullOrEmpty(title)&&string.IsNullOrEmpty(action)) return;
            if(string.IsNullOrEmpty(title)) title="行动提示";
            const float actionSize=17;
            float cap=Mathf.Min(2*w-2*Margin, Mathf.Clamp(w*.87f,355,540));
            string heading=Wrap(title,(cap-86)/20);
            string body=Wrap(action,(cap-30)/actionSize);
            float bodyY=headerY-9-Lines(heading)*25;
            float low=bodyY-(body.Length>0?Lines(body)*22:0)-8;
            float width=Mathf.Clamp(Mathf.Max(Width(heading,20)+84,Width(body,actionSize)+30),120,cap);
            guidePaper.SetActive(true);
            guideBounds = new Rect(x-10,low,width,headerY+8-low);
            Place(guidePaper,guideBounds.x,guideBounds.y,guideBounds.width,guideBounds.height);
            Line("instruction label","指引",x,headerY-3,15,Gold);
            Line("instruction title",heading,x+48,headerY,20,Ivory,TextAnchor.UpperLeft,true);
            Line("instruction text",body,x,bodyY,actionSize,Pale);
        }

        void Target(Vector3? viewport)
        {
            if(!viewport.HasValue) return;
            Vector3 p = viewport.Value;
            if(p.z<=0 || p.x<0 || p.x>1 || p.y<0 || p.y>1) return;
            pointer.SetActive(true);
            float lift=10+1.8f*Mathf.Sin(Time.unscaledTime*3.2f);
            pointer.transform.localPosition=new Vector3((p.x*2-1)*w,(p.y-.5f)*720+lift,2.5f);
        }

        public void Draw(bool title,string place,string resources,string who,string text,string hover,string hint,
            string[] options,bool saved,Camera main,string guideTitle=null,Vector3? targetScreen=null,
            TouchPoint[] props=null,string nextProp=null,TouchPoint focus=null,bool workbench=false,bool liveShift=false)
        {
            Layout();
            float x=-w+Margin;
            if (props==null || props.Length==0) Target(targetScreen);
            if(title){
                if(!saved){
                    Place(bottom,-w,-360,2*w,139);
                    Line("name","第一张支票",w-Margin,340,23,Ivory,TextAnchor.UpperRight,true);
                    Line("subtitle","旧街面包店　晚上九点",x,342,16,Ivory);
                    Objective(guideTitle,hint,x,298);
                    Line("speaker","你是投资人。沈禾想请你投钱做补货软件，今天带你来听听店员怎么说。",x,-241,17,Gold);
                    string opening=Wrap("阿莲喊你搭把手：“明早要留十份三明治。帮我拉开冷柜，看看还剩多少？”",(2*w-2*Margin)/21);
                    Line("message",opening,x,-278,21,Ivory);
                    SceneLabels(main,props,nextProp,focus,-202);
                    Finish();return;
                }
                Place(bottom,-w,-360,2*w,285);
                Line("name","第一张支票",x,-174,52,Ivory,TextAnchor.UpperLeft,true);
                Line("subtitle","旧街合伙人",x,-144,17,Gold);
                float titleWidth=2*w-2*Margin;
                string premise=saved?"敲铃就能回到上次离开的地方。":$"三位创始人，{Fund.StartCash}万元，{Fund.StartTime}个工作日。季末算算你手里的现金和股份值多少。";
                Line("premise",Wrap(premise,titleWidth/17),x,-248,17,Ivory);
                Line("move",Wrap("右键拖动可环看，滚轮可缩放。按 F1 查看玩法。",titleWidth/15),x,-314,15,Pale);
                Objective(guideTitle??(saved?"继续上次的投资":"请第一位客人进来"),
                    string.IsNullOrEmpty(hint)?"点击桌铃，或按空格键。":hint,x,323);
                SceneLabels(main,props,nextProp,focus,-104);
                Finish();return;
            }

            Line("location",place,x,342,16,Ivory,TextAnchor.UpperLeft,true);
            bool stack=Width(place,16)+Width(resources,15)+26>2*w-2*Margin;
            if(stack) Line("fund",resources,x,317,15,Ivory);
            else Line("fund",resources,w-Margin,342,15,Ivory,TextAnchor.UpperRight);
            Objective(guideTitle,hint,x,stack?280:300);
            float contentWidth=Mathf.Min(2*w-2*Margin,1130);
            string spoken=Wrap(text,contentWidth/19);
            const float choiceGap=51;
            float choiceWidth=330;
            foreach (var option in options) choiceWidth=Mathf.Max(choiceWidth,Width(option,18)+72);
            choiceWidth=Mathf.Min(contentWidth,choiceWidth);
            float optionHeight=0;
            for(int i=0;i<options.Length;i++) optionHeight+=ChoiceHeight(options[i],choiceWidth,choiceGap);
            float talkY=-332+optionHeight+(spoken.Length>0?Lines(spoken)*24:0);
            float shadeHeight=Mathf.Max(120,talkY+360+80);
            Place(bottom,-w,-360,2*w,shadeHeight);
            Line("speaker",who,x,talkY+25,16,Gold);
            Line("message",spoken,x,talkY,19,Ivory);
            ChoiceLines(options,x,-332+optionHeight,choiceWidth,choiceGap);
            bool revealTools = Input.GetKey(KeyCode.LeftAlt)||Input.GetKey(KeyCode.RightAlt);
            // The shift handles already carry large labels. A second tag at the pointer hides
            // the crew's remaining time precisely where a delivered item is released.
            var tagFocus=liveShift && !revealTools?null:focus;
            SceneLabels(main,props,nextProp,tagFocus,talkY+48,workbench&&!revealTools);
            if(workbench)
                Line("show tools",liveShift?"左边 Q / W　右边 O / P　空格开班或暂停":revealTools?"松开 Alt 收起名签":"按住 Alt 查看全部工具",w-Margin,stack?254:316,15,Ivory,TextAnchor.UpperRight);

            if(!string.IsNullOrEmpty(hover) && (!workbench || hover.Contains("万元")) && (focus==null || hover!=focus.ShortCaption)){
                float mx=(Input.mousePosition.x/Mathf.Max(1,Screen.width)-.5f)*2*w;
                float my=(Input.mousePosition.y/Mathf.Max(1,Screen.height)-.5f)*720;
                float tw=Mathf.Min(2*w-2*Margin,335);
                string caption=Wrap(hover,(tw-18)/16);
                float labelW=Mathf.Min(tw,Width(caption,16)+18);
                float labelH=Lines(caption)*21+10;
                float left=Mathf.Clamp(mx+12,-w+5,w-labelW-5);
                float high=Mathf.Clamp(my+labelH+22,-330+labelH,220);
                hoverPaper.SetActive(true);
                Place(hoverPaper,left,high-labelH,labelW,labelH);
                Line("point",caption,left+8,high-4,16,Ivory);
            }
            Finish();
        }

        public void ShowDocument()
        {
            Layout();
            top.SetActive(false);
            bottom.SetActive(false);
            Finish();
        }

        void Finish()
        {
            FinishActions();
            foreach(var entry in type) if(!visible.Contains(entry.Key)&&entry.Value.gameObject.activeSelf) entry.Value.gameObject.SetActive(false);
        }

        float ChoiceHeight(string option,float width,float baseHeight)
        {
            string wrapped=Wrap(option,(width-56)/18);
            return baseHeight+(Lines(wrapped)-1)*23;
        }

        void ChoiceLines(string[] options,float x,float y,float width,float gap)
        {
            var mouse = new Vector2(Input.mousePosition.x/Mathf.Max(1,Screen.width),Input.mousePosition.y/Mathf.Max(1,Screen.height));
            foreach(string option in options){
                int index=hits.Count;
                float h=ChoiceHeight(option,width,gap);
                var box=new Rect(x,y-h+4,width,h-5);
                var rect=new Rect((box.x+w)/(2*w),(box.y+360)/720,box.width/(2*w),box.height/720);
                hits.Add(rect);
                bool hot=rect.Contains(mouse);
                var panel=Plate(index,choicePlates,"Reply",ChoiceInk);
                Tint(panel,hot?HoverInk:ChoiceInk);
                Place(panel,box.x,box.y,box.width,box.height);
                var accent=Plate(index,choiceAccents,"Index mark",Gold);
                Place(accent,box.x,box.y,hot?6:3,box.height);
                float ty=y-7;
                Line("number"+index,(index+1).ToString(),x+15,ty,17,Gold);
                Line("choice"+index,Wrap(option,(width-56)/18),x+47,ty,18,hot?Gold:Ivory);
                y-=h;
            }
        }

        public int ChoiceAt(Vector2 pointerPosition)
        {
            var v=new Vector2(pointerPosition.x/Mathf.Max(1,Screen.width),pointerPosition.y/Mathf.Max(1,Screen.height));
            return hits.FindIndex(r=>r.Contains(v));
        }

        public void ShowMenu(string title,string sub,string[] options)
        {
            Layout(true);
            float x=-w+Margin*1.5f;
            float width=Mathf.Min(w*2-3*Margin,800);
            Line("pause",title,x,260,41,Ivory,TextAnchor.UpperLeft,true);
            string intro=Wrap(sub,width/19);
            Line("journal",intro,x,192,19,Pale);
            float startY=string.IsNullOrEmpty(intro)?163:Mathf.Min(137,176-Lines(intro)*24);
            ChoiceLines(options,x,startY,Mathf.Min(width,360),50);
            Finish();
        }

        void OnDestroy()
        {
            foreach(var meshFilter in GetComponentsInChildren<MeshFilter>(true)){
                if(meshFilter.sharedMesh && meshFilter.GetComponent<TextMesh>()==null) Destroy(meshFilter.sharedMesh);
            }
            if(ink) Destroy(ink);
        }
    }
}
