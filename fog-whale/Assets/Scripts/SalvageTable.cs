using System;
using UnityEngine;

public sealed partial class SalvageTable : ChartInk
{
    static readonly Color Night=C("#193C42"), Cream=C("#F5EACF"), Copper=C("#A64630"), Brass=C("#FFD375"), SeaInk=C("#254A48");
    static readonly string[] Bays={"左外","左内","船心","右内","右外"};
    SalvageRun run;
    SalvageHarbor harbor;
    AudioSource wash, foley;
    AudioClip winch, land, wind, till, splash, glass;
    bool shifting, menu, muted, quitRequested, quitting;
    int inspected=-1, pointed=-1, lastPreview=-3, proposed=-1;
    float releaseAt;
    string outcome="", toast="";
    float toastUntil;
    bool Settled => run!=null && (run.Returned || run.Capsized);
    bool Blocked => Time.unscaledTime<releaseAt || menu;
    void Awake()
    {
        SetupInk(false); Application.targetFrameRate=60;
        harbor=new GameObject("Tidewater miniature").AddComponent<SalvageHarbor>();
        harbor.Show();MoorDemo();
        wash=gameObject.AddComponent<AudioSource>();foley=gameObject.AddComponent<AudioSource>();
        wash.spatialBlend=foley.spatialBlend=0;wash.loop=true;wash.volume=.42f;
        wash.clip=Clip("Tide");wash.Play();winch=Clip("Winch");land=Clip("Land");wind=Clip("Wind");till=Clip("Till");splash=Clip("Wash");glass=Clip("Glass");
        muted=PlayerPrefs.GetInt("salvage.soundOff",0)==1;ApplyMute();Application.wantsToQuit+=RequestQuit;
    }
    static AudioClip Clip(string name)=>Resources.Load<AudioClip>("SlipwaySound/"+name);
    void ApplyMute(){wash.mute=foley.mute=muted;}
    void Chime(AudioClip clip){if(clip!=null)foley.PlayOneShot(clip,.85f);}
    bool RequestQuit(){quitRequested=true;return quitting;}
    void Update(){if(quitRequested&&!quitting){quitting=true;Application.Quit();}}
    void OnDestroy(){Application.wantsToQuit-=RequestQuit;}
    void Begin(bool duo)
    {
        run=new SalvageRun(Guid.NewGuid().GetHashCode(),duo);ResetTide();Chime(winch);
    }
    void ResetTide()
    {
        inspected=pointed=proposed=-1;lastPreview=-3;shifting=menu=false;releaseAt=0;outcome=toast="";
        radioOpen=convertKit=false;
        harbor.ResetBoat();SyncBoat();
    }
    void SyncBoat()
    {
        var stacks=new int[5];for(int i=0;i<5;i++)stacks[i]=run.Height(i);
        harbor.SetCargo(stacks,Mathf.Clamp(run.Moment*2.4f,-26,26));
        harbor.SetBallast(run.BallastLane,run.Wind);
    }
    void MoorDemo()
    {
        harbor.ResetBoat();harbor.Drop(0,"bottle");harbor.Drop(1,"crab");harbor.Drop(3,"chest");
        harbor.SetCargo(new[]{1,1,0,1,0},5);harbor.Preview(4,"anchor");
    }
    void EndRun(){run=null;menu=false;shifting=false;MoorDemo();Chime(land);}
    void Notice(string s){toast=s;toastUntil=Time.unscaledTime+3;}
    void SelectOffer(int i)
    {
        if(Blocked || !run.Select(i))return;
        inspected=-1;lastPreview=-3;shifting=false;Chime(winch);
    }
    void ToggleBallast()
    {
        if(Blocked||!run.CanShift)return;
        shifting=!shifting;lastPreview=-3;inspected=-1;
        harbor.Preview(-1,0);
    }
    void Put(int lane)
    {
        if(Blocked || lane<0 || lane>4)return;
        if(shifting){
            if(!run.ShiftBallast(lane)){Notice(lane==run.BallastLane?"铁块已经在这里。":run.LastMessage);return;}
            shifting=false;lastPreview=-3;SyncBoat();Chime(land);Notice("压舱铁已固定。");return;
        }
        if(!run.HasSelection || Settled)return;
        var item=run.Offers[run.Choice];
        bool crush=run.Height(lane)==1 && run.CargoAt(lane,0).Id=="bottle" && item.Weight>=3;
        bool glassWasValuable=crush&&run.CargoValueAt(lane,0)>0;
        if(!run.Place(lane)){Notice("这个船位已经装满，换一格。");return;}
        lastPreview=-3;inspected=proposed=-1;
        harbor.Drop(lane,item.Id);SyncBoat();Chime(land);toast="";
        if(crush){harbor.BreakGlass(lane);Chime(glass);Notice(glassWasValuable?"咔嚓！下面的玻璃浮球碎了，少卖 5 币。":"下面改装过的浮球碎了。");}
        releaseAt=Time.unscaledTime+.37f;
        if(run.Capsized)Wreck();
        else if(run.LoadCount==1 && run.CanTakeJob){radioOpen=true;Chime(winch);}
    }
    void Wreck()
    {
        harbor.Capsize(run.Moment<0?-1:1);Chime(splash);
        releaseAt=Time.unscaledTime+1.2f;outcome=run.ResultText;
    }
    void Sail()
    {
        if(Blocked || shifting || !run.Continue())return;
        lastPreview=-3;inspected=-1;SyncBoat();Chime(wind);
        if(run.Capsized)Wreck();else Notice("这阵浪过了。再看看网里有什么。");
    }
    void ReturnToQuay()
    {
        if(Blocked || shifting || !run.Dock())return;
        harbor.Dock();Chime(till);outcome=run.ResultText;releaseAt=Time.unscaledTime+.65f;
    }
    void OnGUI()
    {
        BeginSheet();
        if(run==null){Opening();return;}
        if(run.ActiveJob==PortJob.Wreck){DrawWreck();return;}
        if(run.ActiveJob==PortJob.Tow){DrawTow();return;}
        Header();
        if(radioOpen){DrawRadio();if(menu)PauseSheet();return;}
        pointed=HoverBay();
        if(!menu && !Settled)DeckInteraction();
        Dashboard();
        if(menu)PauseSheet();
        else HandleKey();
    }
    void HandleKey()
    {
        var e=Event.current;if(e.type!=EventType.KeyDown || Blocked)return;
        if(e.keyCode==KeyCode.Escape){menu=true;e.Use();}
        else if(!Settled && (shifting||run.HasSelection) && e.keyCode>=KeyCode.Alpha1 && e.keyCode<=KeyCode.Alpha5){
            Put((int)e.keyCode-(int)KeyCode.Alpha1);e.Use();
        }else if(!Settled && !run.CanDock && !run.HasSelection && (e.keyCode==KeyCode.A || e.keyCode==KeyCode.D)){SelectOffer(e.keyCode==KeyCode.A?0:1);e.Use();}
        else if(!Settled && !run.CanDock && !run.HasSelection && e.keyCode>=KeyCode.Alpha1 && e.keyCode<=KeyCode.Alpha5){
            Propose((int)e.keyCode-(int)KeyCode.Alpha1);e.Use();
        }
    }
    void Propose(int lane){
        if(run.Height(lane)>=SalvageRun.LaneCapacity){Notice("这格已经满了，换个船位。");return;}
        proposed=proposed==lane?-1:lane;inspected=proposed;
    }
    float BayX(int lane) => (harbor.GetSlotScreenX(lane)-(Screen.width-W*scale)/2)/scale;
    Rect BayTag(int lane) => R(BayX(lane)-43,470,86,35);
    int HoverBay()
    {
        if(shifting || run.HasSelection){
            for(int i=0;i<5;i++)if(R(44+i*191,642,177,67).Contains(pointer))return i;
        }
        for(int i=0;i<5;i++)if(BayTag(i).Contains(pointer))return i;
        if(pointer.y<96 || pointer.y>474 || pointer.x<0 || pointer.x>W)return -1;
        var offset=new Vector2((Screen.width-W*scale)*.5f,(Screen.height-H*scale)*.5f);
        return harbor.ScreenToSlot(new Vector2(offset.x+pointer.x*scale,Screen.height-(offset.y+pointer.y*scale)));
    }
    void DeckInteraction()
    {
        bool active=run.HasSelection||shifting;
        if(run.HasSelection&&!shifting){
            int lane=pointed>=0?pointed:proposed>=0?proposed:2;
            if(lastPreview!=lane){harbor.Preview(lane,run.Offers[run.Choice].Id);lastPreview=lane;}
        }
        for(int i=0;i<5;i++){
            var tag=BayTag(i);bool hot=pointed==i;
            bool picking=!run.CanDock&&!run.HasSelection&&!shifting;
            if(!active&&!hot&&!picking&&proposed!=i)continue;
            var fill=hot||proposed==i?Brass:Fade(Night,.82f);
            if(active&&hot&&WouldSink(i))fill=Copper;
            Block(tag,fill);Type(tag,(i+1)+"  "+(picking&&run.Height(i)>=2?"已满":Bays[i]),16,(hot||proposed==i)&&!WouldSink(i)?Night:Cream,true,TextAnchor.MiddleCenter);
        }
        if(pointed>=0 && Event.current.type==EventType.MouseUp && Event.current.button==0 && pointer.y<510){
            Event.current.Use();if(active)Put(pointed);else if(!run.CanDock)Propose(pointed);else inspected=inspected==pointed?-1:pointed;
        }
    }
    bool WouldSink(int i)
    {
        if(shifting)return Mathf.Abs(run.PreviewBallast(i))>SalvageRun.Limit;
        return run.HasSelection&&Mathf.Abs(run.Preview(run.Choice,i))>SalvageRun.Limit;
    }
    void Opening()
    {
        Block(R(0,0,W,65),Night);Type(R(42,3,660,59),"潮生港     /     海上打捞队",24,Cream,true);
        SoundSwitch(R(1256,15,139,35));
        Block(R(0,517,W,H-517),Night);Block(R(0,517,W,6),Brass);
        Type(R(47,544,665,107),"再捞一件",79,Cream,true);
        Type(R(56,670,740,63),"装好第一网，听电台去探沉船或救渔船。",26,Brass,true);
        Type(R(56,735,760,38),"三潮内挣够 "+SalvageRun.Goal+" 币，或带回两种委托章和 "+SalvageRun.GuildGoal+" 币。",18,Cream);
        if(ActionTag(R(846,575,517,83),"两人搭船","一人挑货，一人装船",true))Begin(true);
        if(ActionTag(R(846,681,517,71),"独自出海","一个人兼任两职",false))Begin(false);
    }
    void Header()
    {
        Block(R(0,0,W,72),Night);Type(R(38,5,215,57),"再捞一件",34,Cream,true);
        Type(R(263,7,325,55),"第 "+run.Tide+" / 3 潮     "+(run.Duo?"双人搭档":"单人掌舵"),20,Cream);
        Type(R(619,3,321,62),"已入账   "+run.Bank+" 币",25,Brass,true,TextAnchor.MiddleRight);
        Type(R(968,8,254,52),(run.DiveStamp?"◆":"◇")+" 沉船    "+(run.TowStamp?"◆":"◇")+" 救援",17,Cream,true);
        var pause=R(1250,15,146,39);Frame(pause,Fade(Cream,.46f));Type(pause,"船员手册",17,Cream,false,TextAnchor.MiddleCenter);
        if(!menu&&Hit(pause))menu=true;
        var order=R(37,92,285,73);Block(order,Fade(Night,.94f));Block(R(order.x,order.y,5,order.height),Brass);
        Type(R(55,96,247,25),"港口收购单",15,Brass);Type(R(55,123,247,33),run.OrderText+" 币",20,Cream,true);
    }
    void SoundSwitch(Rect r)
    {
        Type(r,muted?"声音   关":"声音   开",16,Cream,false,TextAnchor.MiddleCenter);
        if(Hit(r)){muted=!muted;ApplyMute();PlayerPrefs.SetInt("salvage.soundOff",muted?1:0);PlayerPrefs.Save();}
    }
    bool ActionTag(Rect r,string headline,string note,bool light,bool enabled=true)
    {
        var hot=enabled&&!menu&&r.Contains(pointer);Color bg=light?(hot?Pale:Brass):(hot?Jade:Night);
        Block(r,enabled?bg:Fade(bg,.62f));Frame(r,light?Brass:Fade(Cream,.64f));
        Color fg=light?Night:Cream;
        Type(R(r.x+21,r.y+3,r.width-50,r.height*.56f),headline,26,fg,true);
        Type(R(r.x+22,r.y+r.height*.53f,r.width-46,r.height*.43f),note,17,fg);
        return enabled&&!menu&&Hit(r);
    }
}
