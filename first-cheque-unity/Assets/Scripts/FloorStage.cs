using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

namespace FirstCheque
{
    public partial class FloorGame
    {
        readonly Dictionary<string,Transform> rooms=new Dictionary<string,Transform>();
        Vector3 aim, smoothAim, offset;
        float scale, zoom=1, yaw=0, pitchOffset, angle, smoothPitch;
        FilmHud hud;
        bool paused,restartAsk,showJournal,overview,sealing;
        int journalPage;
        Vector2 dragStart;
        TouchPoint down;
        TouchPoint keyboardTarget;
        TouchPoint recentTool;
        float recentToolUntil;
        bool showHelp;
        AudioSource sounds;
        RoomSound atmosphere;
        AudioClip clickSfx, signSfx;
        Transform hoverRing;
        public bool Paused=>paused;
        static readonly Dictionary<string,Vector3> sites=new Dictionary<string,Vector3>{
            {"office",Vector3.zero},{"night",new Vector3(18,0,0)},{"clear",new Vector3(0,0,18)},{"class",new Vector3(18,0,18)}};
        static Color Hex(string s){ColorUtility.TryParseHtmlString(s,out var c);return c;}
        void SetupStage(){
            Resources.Load<Material>("Enamel");
            QualitySettings.antiAliasing=4;QualitySettings.shadows=ShadowQuality.All;
            QualitySettings.shadowDistance=55;QualitySettings.shadowResolution=ShadowResolution.High;
            RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=Hex("#99A8AC");
            RenderSettings.ambientEquatorColor=Hex("#928878");RenderSettings.ambientGroundColor=Hex("#59544D");
            RenderSettings.ambientIntensity=.88f;RenderSettings.fog=false;
            var key=new GameObject("Late afternoon");var light=key.AddComponent<Light>();light.type=LightType.Directional;
            light.color=Hex("#FFF0D8");light.intensity=.84f;light.shadows=LightShadows.Soft;light.shadowStrength=.67f;
            key.transform.rotation=Quaternion.Euler(50,-33,0);RenderSettings.sun=light;
            eye.orthographic=true;eye.clearFlags=CameraClearFlags.SolidColor;eye.backgroundColor=Hex("#394841");
            eye.nearClipPlane=.035f;eye.farClipPlane=70;eye.cullingMask=~(1<<5);
            hud=new GameObject("Film lettering").AddComponent<FilmHud>();hud.Init(eye);
            sounds=gameObject.AddComponent<AudioSource>();atmosphere=gameObject.AddComponent<RoomSound>();clickSfx=Sound(false);signSfx=Sound(true);
            var ring=new GameObject("Focus glint");hoverRing=ring.transform;
            var lr=ring.AddComponent<LineRenderer>();lr.loop=true;lr.useWorldSpace=false;lr.positionCount=48;lr.widthMultiplier=.015f;
            lr.material=new Material(Shader.Find("Sprites/Default"));lr.startColor=lr.endColor=new Color(1,.79f,.35f,.85f);
            for(int i=0;i<48;i++){float a=i*Mathf.PI/24;lr.SetPosition(i,new Vector3(Mathf.Cos(a),0,Mathf.Sin(a)));}
            ring.SetActive(false);
        }
        static AudioClip Sound(bool seal){
            int n=seal?13000:2700;const int rate=24000;var wave=new float[n];var rng=new System.Random(seal?23:43);
            for(int i=0;i<n;i++){float t=i/(float)rate;
                wave[i]=(float)(rng.NextDouble()-.5)*.18f*Mathf.Exp(-t*120)+
                Mathf.Sin(2*Mathf.PI*(seal?550:142)*t)*.09f*Mathf.Exp(-t*(seal?9:56));
                if(seal)wave[i]+=Mathf.Sin(2*Mathf.PI*824*t)*.035f*Mathf.Exp(-t*10);
            }
            var clip=AudioClip.Create(seal?"Desk bell":"Wood click",n,1,rate,false);clip.SetData(wave,0);return clip;
        }
        void Tick(){if(!muted&&!check)sounds.PlayOneShot(clickSfx);}
        void Chime(){if(!muted&&!check)sounds.PlayOneShot(signSfx);}
        void Prepare(string location,string shot,string person)
        {
            bool start=string.IsNullOrEmpty(sceneId), changed=sceneId!=location;
            replies.Clear();bench=null;hovering=null;down=null;overview=false;keyboardTarget=null;recentTool=null;guideChanged=true;dragged=false;
            if(playerObjects){playerObjects.gameObject.SetActive(false);Destroy(playerObjects.gameObject);}
            if(!rooms.TryGetValue(location,out var room)){
                room=new GameObject(location+" / miniature").transform;room.position=sites[location];
                StudioWorld.Build(room,location);rooms[location]=room;
            }
            foreach(var other in rooms.Values)other.gameObject.SetActive(other==room);
            if(founder&&(person!=personId||changed)){founder.gameObject.SetActive(false);Destroy(founder.gameObject);founder=null;}
            set=room;sceneId=location;personId=person;
            atmosphere.Enter(location,muted||check);
            if(person!=null && !founder)founder=RoomCast.Person(set,person,new Vector3(-.48f,0,1.43f),-16f);
            playerObjects=new GameObject("This moment").transform;playerObjects.SetParent(set,false);
            var localAim=new Vector3(0,1.32f,0);
            switch(shot){
                case "wide":offset=new Vector3(8f,6.65f,-10f);scale=4.52f;localAim.y=1.45f;break;
                case "person":offset=new Vector3(1.6f,1.4f,-5.4f);scale=1.82f;localAim=new Vector3(-.35f,1.65f,.85f);break;
                case "bench":offset=new Vector3(1.35f,5.6f,-5.8f);scale=2.03f;localAim=new Vector3(0,1.35f,.0f);break;
                case "cheque":offset=new Vector3(.70f,5.3f,-3.9f);scale=1.96f;localAim.y=1.28f;break;
                default:offset=new Vector3(3.8f,3.7f,-6.9f);scale=2.60f;localAim.y=1.45f;break;
            }
            aim=set.position+localAim;zoom=1;yaw=0;pitchOffset=0;
            if(start || changed){smoothAim=aim+(changed?new Vector3(.45f,.18f,-.24f):Vector3.zero);eye.transform.position=smoothAim+(changed?new Vector3(7,6,-9):offset);eye.orthographicSize=changed?4.58f:scale;eye.transform.LookAt(smoothAim);}
        }
        void CharacterAction(string id,string label,Action a){
            if(founder)Physical.Hit(founder.gameObject,id,label,a);
        }
        GameObject Item(string id,string kind,string label,float x,float z,Action action,float size=1)
        {
            var prop=RoomCast.Prop(playerObjects,kind,new Vector3(x,1.26f,z));prop.transform.localScale*=size;
            Physical.Hit(prop,id,label,action);
            return prop;
        }
        Transform Paper(string name,Vector3 position,float w,float d,string text){
            var group=new GameObject(name.Length==0?"Paper slip":name).transform;group.SetParent(playerObjects,false);group.localPosition=position;
            Physical.Shape(group,"Stock",PrimitiveType.Cube,Vector3.zero,new Vector3(w,.018f,d),Cream);
            if(text.Length>0){
                var ink=Print(group,text,0,0,Mathf.Clamp(d/(text.Split('\n').Length+1)*.85f,.09f,.23f));
                // Use the font's actual advances, including full-width punctuation and digits.
                float textWidth=ink.GetComponent<MeshRenderer>().localBounds.size.x;
                if(textWidth>w*.89f)ink.characterSize*=w*.89f/textWidth;
            }
            return group;
        }
        TextMesh Print(Transform parent,string text,float x,float z,float h)=>Physical.Label(parent,text,new Vector3(x,.014f,z),h,Ink);
        void MakeDial(string id,string label,float x,float z,Action<int> turn){
            var root=new GameObject(id);root.transform.SetParent(playerObjects,false);
            root.transform.localPosition=new Vector3(x,1.38f,z);
            Physical.Shape(root.transform,"Brass dial",PrimitiveType.Cylinder,Vector3.zero,new Vector3(.4f,.10f,.4f),Hex("#BA934C"));
            for(int i=0;i<12;i++){float a=i*Mathf.PI/6f;
                var tooth=Physical.Shape(root.transform,"Grip",PrimitiveType.Cube,new Vector3(Mathf.Sin(a)*.187f,0,Mathf.Cos(a)*.187f),
                    new Vector3(.025f,.17f,.033f),Hex("#88612F"));tooth.transform.localRotation=Quaternion.Euler(0,i*30f,0);}
            Physical.Shape(root.transform,"Index",PrimitiveType.Cube,new Vector3(0,.11f,.086f),new Vector3(.028f,.01f,.12f),Ink);
            void Rotate(int delta){root.transform.Rotate(0,delta*16,0);turn(delta);}
            Physical.Hit(root,id,label,()=>Rotate(1)).turn=Rotate;
        }
        internal TouchPoint[] Targets()=>TouchPoint.Active.Where(x=>x&&x.isActiveAndEnabled&&x.transform.IsChildOf(set)&&
            (x.transform.IsChildOf(playerObjects)||(Mode=="pitch"&&founder&&x.gameObject==founder.gameObject))).OrderBy(x=>x.serial).ToArray();
        internal bool TryActionScreenPoint(string key,out Vector2 screen)=>hud.TryPropCenter(key,out screen);
        internal bool TryReplyScreenPoint(string id,out Vector2 screen)=>hud.TryChoiceCenter(replies.FindIndex(r=>r.Item1==id),out screen);
        internal string ReplyAt(Vector2 screen)
        {
            int ix=hud.ChoiceAt(screen);
            return !paused && ix>=0 && ix<replies.Count ? replies[ix].Item1 : null;
        }
        internal bool UseReply(Vector2 screen)
        {
            int ix=hud.ChoiceAt(screen);
            if(paused || ix<0 || ix>=replies.Count)return false;
            Tick();replies[ix].Item3();return true;
        }
        internal TouchPoint Pick(Vector2 screen)
        {
            if (Mode!="terms" && replies.Count==0 && !paused) {
                var tag=hud.PropAt(screen);
                if (tag && (tag.transform.IsChildOf(playerObjects)||(Mode=="pitch"&&founder&&tag.gameObject==founder.gameObject)))return tag;
            }
            var hits=Physics.RaycastAll(eye.ScreenPointToRay(screen),60);
            foreach(var h in hits.OrderBy(v=>v.distance)){
                var a=h.collider.GetComponentInParent<TouchPoint>();
                if(a&&a.isActiveAndEnabled&&set && a.transform.IsChildOf(set) &&
                    (a.transform.IsChildOf(playerObjects)||(Mode=="pitch"&&founder&&a.gameObject==founder.gameObject)))return a;
            }
            if(Mode!="bench" || replies.Count>0 || paused)return null;
            return NearbyTool(screen);
        }
        TouchPoint NearbyTool(Vector2 screen)
        {
            float margin=Mathf.Max(12f,Screen.height*.018f);
            TouchPoint nearest=null;
            float best=float.PositiveInfinity;
            var right=eye.transform.right;
            var up=eye.transform.up;
            var absRight=new Vector3(Mathf.Abs(right.x),Mathf.Abs(right.y),Mathf.Abs(right.z));
            var absUp=new Vector3(Mathf.Abs(up.x),Mathf.Abs(up.y),Mathf.Abs(up.z));
            float pixelsPerUnit=Screen.height/(2*eye.orthographicSize);
            // An angled board may be only a few pixels tall. Keep a 44-pixel target
            // around its projected footprint. Exact collider hits always take precedence.
            foreach(var tool in TouchPoint.Active){
                if(!tool || !tool.isActiveAndEnabled || !tool.transform.IsChildOf(playerObjects))continue;
                var bounds=tool.GetComponent<Collider>().bounds;
                var center=eye.WorldToScreenPoint(bounds.center);
                if(center.z<=0)continue;
                var ext=bounds.extents;
                Vector2 size=new Vector2(Vector3.Dot(absRight,ext),Vector3.Dot(absUp,ext))*pixelsPerUnit;
                Vector2 delta=screen-(Vector2)center;
                var half=Vector2.Max(size+new Vector2(margin,margin),new Vector2(22f,22f));
                if(Mathf.Abs(delta.x)>half.x||Mathf.Abs(delta.y)>half.y)continue;
                float score=delta.x*delta.x/(half.x*half.x)+delta.y*delta.y/(half.y*half.y);
                if(score<best){best=score;nearest=tool;}
            }
            return nearest;
        }
        internal void Use(TouchPoint p){if(!p)return;Tick();p.press?.Invoke();}
        void Update()
        {
            if(!eye||!hud||sealing)return;
            if(Input.GetKeyDown(KeyCode.Escape)){showJournal=false;showHelp=false;restartAsk=false;paused=!paused;return;}
            if (!check && Input.GetKeyDown(KeyCode.F1)) {
                if (showHelp) { showHelp=paused=false; }
                else { showHelp=paused=true; showJournal=restartAsk=false; }
                return;
            }
            var pointer=(Vector2)Input.mousePosition;
            if(paused){
                if(!check)MenuKeys(pointer);
                return;
            }
            if(!check && Input.GetKeyDown(KeyCode.J)&&book!=null){paused=showJournal=true;journalPage=0;return;}
            if(Mode!="terms" && Input.GetMouseButton(1)){yaw+=Input.GetAxisRaw("Mouse X")*4f;pitchOffset=Mathf.Clamp(pitchOffset-Input.GetAxisRaw("Mouse Y")*1.3f,-12,15);}
            if(Mode!="terms")yaw=Mathf.Clamp(yaw+((Input.GetKey(KeyCode.D)?1:0)-(Input.GetKey(KeyCode.A)?1:0))*Time.unscaledDeltaTime*60,-42,42);
            angle=Mathf.LerpAngle(angle,yaw,1-Mathf.Exp(-Time.unscaledDeltaTime*9));
            smoothPitch=Mathf.Lerp(smoothPitch,pitchOffset,1-Mathf.Exp(-Time.unscaledDeltaTime*9));
            if(!check&&Mode!="terms"&&Input.GetKeyDown(KeyCode.F))overview=!overview;
            var rotated=Quaternion.AngleAxis(angle,Vector3.up)*(Quaternion.AngleAxis(smoothPitch,Vector3.right)*(overview?new Vector3(8,6,-10):offset));
            float ease=1-Mathf.Exp(-Time.unscaledDeltaTime*6.8f);
            smoothAim=Vector3.Lerp(smoothAim,aim,ease);eye.transform.position=Vector3.Lerp(eye.transform.position,aim+rotated,ease);
            eye.transform.LookAt(smoothAim);eye.orthographicSize=Mathf.Lerp(eye.orthographicSize,(overview?4.55f:scale)*zoom,ease);
            hovering=replies.Count>0?null:Pick(pointer);
            if(Mode=="bench" && hovering){recentTool=hovering;recentToolUntil=Time.unscaledTime+.35f;}
            float wheel=Input.mouseScrollDelta.y;
            if(wheel!=0 && !check){if(hovering&&hovering.turn!=null)hovering.turn(Math.Sign(wheel));else if(Mode!="terms")zoom=Mathf.Clamp(zoom-wheel*.07f,.76f,1.4f);}
            if(check)return;
            if(Input.GetMouseButtonDown(0)||Input.GetMouseButtonDown(1))keyboardTarget=null;
            if(replies.Count>0){
                if (Input.GetMouseButtonDown(0) && UseReply(pointer))return;
                for(int i=0;i<replies.Count;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){
                    Tick();replies[i].Item3();return;
                }
                return;
            }
            if(Mode=="title"&&(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.Return))){StartSeason();return;}
            var points=Targets();
            if (Input.GetKeyDown(KeyCode.Tab) && points.Length>0) {
                int ix=Array.IndexOf(points,keyboardTarget);
                bool reverse=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
                int next=ix<0?(reverse?points.Length-1:0):(ix+(reverse?-1:1)+points.Length)%points.Length;
                keyboardTarget=points[next]; return;
            }
            if (keyboardTarget && keyboardTarget.isActiveAndEnabled && Input.GetKeyDown(KeyCode.Return)) {
                var focused=keyboardTarget;keyboardTarget=null;Use(focused);return;
            }
            for(int i=0;i<Mathf.Min(9,points.Length);i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))){Use(points[i]);return;}
            if(Input.GetMouseButtonDown(0)){down=hovering;dragStart=pointer;}
            if(down&&down.turn!=null&&Input.GetMouseButton(0)){
                float diff=(pointer.y-dragStart.y)+(pointer.x-dragStart.x);
                int moves=(int)(diff/16f);if(moves!=0){down.turn(moves);dragStart=pointer;dragged=true;}
            }
            if(Input.GetMouseButtonUp(0)){var p=down;down=null;if(p&&p==hovering&&!dragged)Use(p);dragged=false;}
        }
        bool dragged;
        void LateUpdate()
        {
            if(!hud||set==null)return;
            bool glow=hovering&&!paused && replies.Count==0 && hovering.gameObject.activeInHierarchy;
            hoverRing.gameObject.SetActive(glow);
            if(glow){var b=hovering.GetComponent<Collider>().bounds;
                hoverRing.position=new Vector3(b.center.x,Mathf.Max(1.28f,b.min.y+.018f),b.center.z);
                hoverRing.localScale=new Vector3(Mathf.Clamp(b.extents.x*1.25f,.15f,1.15f),1,Mathf.Clamp(b.extents.z*1.25f,.13f,.75f));}
            var notes=Time.unscaledTime<noteUntil?notice:"";
            string text=bench?bench.Caption:speech;
            string hover=glow?hovering.caption:"";
            if(paused){
                var menuTitle=showHelp?"怎么玩":showJournal?"投资手记":restartAsk?"重新开始这一季？":"暂停";
                hud.ShowMenu(menuTitle, MenuText(), MenuOptions());return;
            }
            if(Mode=="terms"){
                hoverRing.gameObject.SetActive(false);
                hud.ShowDocument();return;
            }
            var step=CurrentGuide();
            if(keyboardTarget && keyboardTarget.isActiveAndEnabled && replies.Count==0)
                step=new GuideStep("已选中："+keyboardTarget.caption.Split('·')[0].Trim(),"按回车操作，或按 Tab 选下一个物件。",keyboardTarget.key);
            string chapter=Mode=="title"?"":sceneId=="office"?"旧街合伙人事务所":C.name+"　"+C.industry;
            if(Mode=="pitch")chapter+="　会面 "+(S.round+1)+"/"+Fund.Companies.Length;
            string resources=book==null||Mode=="title"?"":"可用资金 "+Money(S.cash)+"元　剩余 "+S.time+" 天";
            var focus=keyboardTarget?keyboardTarget:hovering;
            if(!focus && recentTool && recentTool.isActiveAndEnabled && Time.unscaledTime<recentToolUntil)focus=recentTool;
            hud.Draw(Mode=="title",chapter,resources,speaker,notes.Length>0?notes:text,
                hover,step.action,replies.Select(x=>x.Item2).ToArray(),book!=null,eye,step.title,GuideAnchor(step.target),
                replies.Count==0&&!sealing?Targets():null,step.target,focus,Mode=="bench");
        }
        string[] MenuOptions()=>showHelp?new[]{"回到游戏"}:showJournal?new[]{"上一条","下一条","合上手记"}:restartAsk?new[]{"返回","重新开始"}:
            new[]{"继续游戏","投资手记",muted?"打开声音":"关闭声音","重新开始","退出游戏","玩法说明"};
        string MenuText(){
            if(showHelp)return "点物件旁的大字名签就能操作，整张名签都能点。金色的是当前建议。\n先和创始人聊聊。写支票时，对照会谈记录，勾选愿意兑现的承诺，再盖章报价。\n签约后，直接选想做的事：亲手改产品、协助经营，或和创始人商量下一步。\n季末结账时，逐家决定卖出还是继续持有股份。\n\n工作台上按住 Alt 可以看全部工具名签。\nTab 切换物件，回车操作。右键拖动环看，滚轮缩放。\nF 切换远近视角，J 看手记，Esc 暂停。";
            if(restartAsk)return "重新开始会覆盖这一季的存档。";
            if(!showJournal)return "";
            if(book==null||S.log.Count==0)return "还没有会面记录。";
            var row=S.log[Mathf.Clamp(S.log.Count-1-journalPage,0,S.log.Count-1)];return row.company+"："+row.text;
        }
        void MenuKeys(Vector2 pointer){
            var opts=MenuOptions();for(int i=0;i<opts.Length;i++){
                if(!Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))&&!(Input.GetMouseButtonDown(0)&&hud.ChoiceAt(pointer)==i))continue;
                SelectMenu(i);
                break;
            }
        }
        internal void SelectMenu(int i){
            if(showHelp){showHelp=paused=false;}
            else if(showJournal){if(i==2){showJournal=paused=false;}else journalPage=Mathf.Clamp(journalPage+(i==0?1:-1),0,Math.Max(0,(book?.fund.log.Count??0)-1));}
            else if(restartAsk){restartAsk=paused=false;if(i==1){book=null;StartSeason();}}
            else switch(i){case 0:paused=false;break;case 1:showJournal=true;journalPage=0;break;
                case 2:muted=!muted;atmosphere.Mute(muted);PlayerPrefs.SetInt("mute",muted?1:0);break;case 3:restartAsk=true;break;case 4:Save();Application.Quit();break;case 5:paused=showHelp=true;break;}
        }
    }
}
