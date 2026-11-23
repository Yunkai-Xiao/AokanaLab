using System;
using UnityEngine;

[RequireComponent(typeof(ExpeditionAudio))]
public sealed partial class WhaleExpedition : ChartInk
{
    enum Page { Cover, Chart, Print, Album }
    Page page, fromAlbum;
    WhaleGame game;
    WhaleTool tool;
    ExpeditionAudio sound;
    bool overlay, aid, keyboard, confirmReturn, albumRare;
    int cursorX=2,cursorY=2,albumStage, logOffset;
    float actionTime=-10, pageTime;
    Vector2 lastStation;
    Vector2 previousStation;
    string status="";
    readonly bool[,] notes=new bool[5,5];
    readonly int[] negatives=new int[3]; // bit 0 field print, bit 1 silver print
    readonly string[] names={"座头鲸","抹香鲸","蓝鲸"};
    readonly string[] latin={"Megaptera novaeangliae","Physeter macrocephalus","Balaenoptera musculus"};
    readonly string[] waters={"雾岬海湾","深槽外缘","远洋蓝脊"};
    readonly string[] fieldNotes={"长长的胸鳍先露出海面，浪花随后落回去。","一群宽额的抹香鲸聚在一起，停在深潜之间。","水面下的蓝灰色身影，像一座缓缓移动的小岛。"};
    const float GX=109,GY=178,Cell=107;
    static readonly string[] tools={"测向仪","测距仪","相机"};
    static readonly string[] pictures={"Compass","Sounder","Camera"};
    string SavePrefix="fog-whale.v1.";
    bool quitRequested, quitting;
    void Awake()
    {
        if(Array.IndexOf(Environment.GetCommandLineArgs(),"-test-logbook")>=0)SavePrefix="fog-whale.playtest.v1.";
        SetupInk();sound=GetComponent<ExpeditionAudio>();sound.Muted=PlayerPrefs.GetInt(SavePrefix+"mute",0)==1;
        for(int i=0;i<3;i++)negatives[i]=PlayerPrefs.GetInt(SavePrefix+"plate"+i,0)&3;
        Application.targetFrameRate=60;
        Application.wantsToQuit+=RequestQuit;
    }
    // Let the Windows caption's mouse event unwind before tearing down the player.
    bool RequestQuit(){quitRequested=true;return quitting;}
    void Update()
    {
        if(!quitRequested || quitting)return;
        quitting=true;Application.Quit();
    }
    void OnDestroy(){Application.wantsToQuit-=RequestQuit;}
    void StartVoyage(bool duo)
    {
        game=new WhaleGame(Guid.NewGuid().GetHashCode(),duo);confirmReturn=false;
        PrepareChart();
    }
    void PrepareChart()
    {
        tool=WhaleTool.Bearing;aid=false;keyboard=false;overlay=false;status="";logOffset=0;
        cursorX=2;cursorY=2;Array.Clear(notes,0,notes.Length);actionTime=-10;
        previousStation=lastStation=new Vector2(GX-16,GY+Cell*.62f);
        Go(Page.Chart);
    }
    void Go(Page next)
    {
        page=next;pageTime=Time.unscaledTime;sound.Paper();
    }
    void OnGUI()
    {
        BeginSheet();
        switch(page){
            case Page.Cover: Cover();break;
            case Page.Chart: Chart();break;
            case Page.Print: Print();break;
            case Page.Album: Album();break;
        }
    }
    void Cover()
    {
        Picture(R(0,0,W,H),"Cover",ScaleMode.ScaleAndCrop);
        Frame(R(19,19,W-38,H-38),Fade(Paper,.55f),1);
        Block(R(77,86,44,5),Red);Type(R(78,104,500,28),"北太平洋  /  鲸类观察手记",18,Ink);
        Type(R(68,153,655,155),"雾海听鲸",115,Ink,true);
        Type(R(82,310,590,38),"T H E   W H A L E   L I S T E N E R S",21,Ink,true);
        Stroke(81,375,421,375,Fade(Ink,.65f)); 
        Type(R(80,395,590,39),"循着鲸声，在起雾的海上拍下三张照片。",23,Ink,true);
        if(PaperButton(R(80,473,204,57),"单人出航")) StartVoyage(false);
        if(PaperButton(R(302,473,224,57),"双人同桌",false))StartVoyage(true);
        Type(R(83,542,505,32),"共用一张海图，轮流选择听音的位置",17,Ink);
        var album=R(77,697,220,54);Block(album,Ink);Type(album,"打开底片册   ›",19,Pale,true,TextAnchor.MiddleCenter);
        if(Hit(album))OpenAlbum(Page.Cover);
        MuteButton(R(1198,722,170,39),true);
    }
    void MuteButton(Rect r,bool dark)
    {
        Block(r,dark?Fade(Ink,.9f):Fade(Paper,.8f));Type(r,sound.Muted?"声音  /  关":"声音  /  开",16,dark?Pale:Ink,false,TextAnchor.MiddleCenter);
        if(Hit(r)){sound.Muted=!sound.Muted;PlayerPrefs.SetInt(SavePrefix+"mute",sound.Muted?1:0);PlayerPrefs.Save();}
    }
    void Chart()
    {
        PaperSheet();
        // A modal consumes pointer and keyboard events before the chart can act.
        if(confirmReturn || overlay)GUI.enabled=false;
        Block(R(0,0,W,8),Ink);
        Type(R(46,23,390,62),"雾海听鲸",43,Ink,true);
        Stroke(250,32,250,78,Rule);
        Type(R(274,30,440,26),"闻潮号  /  现场观测",18,Ink);
        Type(R(275,60,540,18),"NORTH PACIFIC     •     FIELD SURVEY",12,Muted);
        Type(R(919,33,269,38),game.Duo?"双人同桌   /   联合航次":"单人出航   /   独立航次",18,Jade,false,TextAnchor.MiddleRight);
        var ret=R(1234,33,157,40);Frame(ret,Rule);
        Type(ret,"收起海图   ›",17,Ink,false,TextAnchor.MiddleCenter);
        if(!overlay&&!confirmReturn&&Hit(ret))confirmReturn=true;
        Stroke(46,97,1394,97,Ink,2);
        Map(); Instruments();
        if(overlay||confirmReturn){ GUI.enabled=true; Dialog(); }
        else HandleKeys();
    }
    void Map()
    {
        var mount=R(46,121,664,635);
        Block(R(51,127,664,635),Fade(Ink,.19f));Block(mount,Pale);
        Picture(R(53,128,650,621),"Chart",ScaleMode.ScaleAndCrop);
        Frame(mount,Muted);Frame(R(55,130,646,617),Fade(Ink,.5f));
        for(int i=0;i<5;i++){
            Type(R(GX+i*Cell,GY-35,Cell,30),((char)('A'+i)).ToString(),18,Ink,true,TextAnchor.MiddleCenter);
            Type(R(GX-39,GY+i*Cell,30,Cell),(i+1).ToString(),18,Ink,true,TextAnchor.MiddleCenter);
        }
        for(int y=0;y<5;y++)for(int x=0;x<5;x++)DrawCell(x,y);
        for(int i=0;i<=5;i++){
            Stroke(GX+i*Cell,GY,GX+i*Cell,GY+5*Cell,Fade(Ink,.42f));
            Stroke(GX,GY+i*Cell,GX+5*Cell,GY+i*Cell,Fade(Ink,.42f));
        }
        Frame(R(GX,GY,5*Cell,5*Cell),Fade(Ink,.7f),2);
        Type(R(648,135,46,36),"N ↑",16,Ink,true,TextAnchor.MiddleCenter);
        foreach(var c in game.Clues){
            int index=(int)c.Tool;
            float px=GX+c.X*Cell+5,py=GY+c.Y*Cell+(index==0?5:index==1?77:51);
            string reading=index==0?"向 · "+c.Text:index==1?"距 · "+c.Text:"泡痕 · "+c.Text.Substring(c.Text.Length-2);
            var flag=R(px,py,Cell-10,21);
            Block(flag,index==2?Red:Fade(Ink,.87f));
            Type(flag,reading,13,Pale,false,TextAnchor.MiddleCenter);
        }
        float age=Time.unscaledTime-actionTime;
        if(age<1.2f)Ring(lastStation,9+age*47,Fade(Red,1-age/1.2f),2);
        var ship=BoatPosition();
        float bob=Mathf.Sin(Time.unscaledTime*1.5f)*1.5f;
        Picture(R(ship.x-33,ship.y-26+bob,66,41),"SurveyBoat");
        var help=R(47,767,660,32);
        Type(help,"右键标记疑点   ·   方向键移格，空格使用仪器",15,Muted);
        var layer=R(476,765,234,34);
        Type(layer,aid?"剩 "+game.CandidateCount+" 格   收起叠图":"叠加可能海域   ＋",16,aid?Red:Jade,false,TextAnchor.MiddleRight);
        if(!overlay&&!confirmReturn&&Hit(layer)) {aid=!aid;sound.Paper();}
    }
    void DrawCell(int x,int y)
    {
        Rect r=R(GX+x*Cell,GY+y*Cell,Cell,Cell);
        bool hot=(!keyboard&&r.Contains(pointer))||(keyboard&&x==cursorX&&y==cursorY);
        if(aid && !game.IsPossible(x,y)){
            Block(r,Fade(Ink,.21f));
            for(int i=12;i<105;i+=18) {
                Stroke(r.x+i,r.y,r.x,r.y+i,Fade(Ink,.18f));
                Stroke(r.xMax,r.y+i,r.x+i,r.yMax,Fade(Ink,.18f));
            }
        }
        if(notes[x,y]){
            Ring(r.center,18,Red,2,24);Type(R(r.center.x-16,r.center.y-17,32,34),"?",22,Red,true,TextAnchor.MiddleCenter);
        }
        if(hot && !confirmReturn && !overlay){
            Block(r,Fade(Pale,.27f));Frame(R(r.x+3,r.y+3,r.width-6,r.height-6),Red,2);
            Type(R(r.x+5,r.yMax-31,r.width-13,24),WhaleGame.CellName(x,y),17,Red,true,TextAnchor.MiddleRight);
            if(tool==WhaleTool.Camera){Ring(r.center,20,Red,1.6f);Stroke(r.center.x-29,r.center.y,r.center.x-13,r.center.y,Red,2);Stroke(r.center.x+13,r.center.y,r.center.x+29,r.center.y,Red,2);}
        }
        if(overlay||confirmReturn)return;
        if(Hit(r,1)){notes[x,y]=!notes[x,y];sound.Paper();}
        else if(Hit(r)) {keyboard=false; UseAt(x,y);}
    }
    void UseAt(int x,int y)
    {
        var used=tool;
        if(!game.Act(used,x,y)){status=game.LastMessage;return;}
        logOffset=0;previousStation=BoatPosition();
        lastStation=new Vector2(GX+(x+.5f)*Cell,GY+(y+.5f)*Cell);
        actionTime=Time.unscaledTime;status="";
        if(used==WhaleTool.Camera){
            sound.Shutter(game.Found);
            if(game.Found){
                bool silver=EarnedSilver();negatives[game.Stage]|=silver?3:1;
                PlayerPrefs.SetInt(SavePrefix+"plate"+game.Stage,negatives[game.Stage]);PlayerPrefs.Save();
                page=Page.Print;pageTime=Time.unscaledTime;return;
            }
        } else {
            sound.Ping(used==WhaleTool.Range,game.Stage);
            if(game.Duo)tool=game.Duty;
            else if(game.Listens==1)tool=used==WhaleTool.Bearing?WhaleTool.Range:WhaleTool.Bearing;
        }
    }
    Vector2 BoatPosition()
    {
        return Vector2.Lerp(previousStation,lastStation,Mathf.SmoothStep(0,1,(Time.unscaledTime-actionTime)/.85f));
    }
    bool EarnedSilver()
    {
        if(game.Shots!=1 || game.Listens!=2)return false;
        return game.Clues[0].Tool!=game.Clues[1].Tool;
    }
    void HandleKeys()
    {
        Event e=Event.current;
        if(e.type==EventType.MouseMove||e.type==EventType.MouseDown) keyboard=false;
        if(e.type!=EventType.KeyDown)return;
        switch(e.keyCode){
            case KeyCode.LeftArrow:cursorX=Mathf.Max(0,cursorX-1);break;
            case KeyCode.RightArrow:cursorX=Mathf.Min(4,cursorX+1);break;
            case KeyCode.UpArrow:cursorY=Mathf.Max(0,cursorY-1);break;
            case KeyCode.DownArrow:cursorY=Mathf.Min(4,cursorY+1);break;
            case KeyCode.Space:case KeyCode.Return:UseAt(cursorX,cursorY);break;
            case KeyCode.Alpha1:SelectTool(WhaleTool.Bearing);break;
            case KeyCode.Alpha2:SelectTool(WhaleTool.Range);break;
            case KeyCode.Alpha3:SelectTool(WhaleTool.Camera);break;
            case KeyCode.Escape:confirmReturn=true;break;
            default:return;
        }
        keyboard=true;e.Use();
    }
    void SelectTool(WhaleTool choice)
    {
        if(!game.CanUse(choice)){status="轮到伙伴选站，下一次听音再交换。";return;}
        tool=choice;status="";sound.Paper();
    }
}
