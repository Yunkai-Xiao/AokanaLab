using UnityEngine;

public sealed partial class WhaleExpedition
{
    readonly string[] silverNames={"气泡之环","深潜之前","呼吸之间"};
    readonly string[] silverNotes={"气泡围成圆环，座头鲸从中央张开大口。","尾鳍立出水面。下一瞬，它将潜入深海。","蓝鲸浮出水面，头顶的双喷气孔清晰可见。"};
    string SeatName(){
        bool first=(game.Duty==WhaleTool.Bearing)==(game.Stage%2==0);
        return first?"一号船员":"二号船员";
    }
    void Instruments()
    {
        const int l=758;
        Type(R(l,121,380,27),"航段  0"+(game.Stage+1)+"  /  03     ·     "+waters[game.Stage],18,Red);
        Type(R(l-3,151,345,69),game.Species,51,Ink,true);
        Type(R(l,224,330,26),latin[game.Stage],19,Muted,true);
        Picture(R(1082,142,300,101),"Specimen"+game.Stage);
        Stroke(l,264,1392,264,Rule);
        var rules=R(1284,275,106,34);Type(rules,"操作指南  ?",16,Jade,false,TextAnchor.MiddleRight);
        if(!overlay&&!confirmReturn&&Hit(rules))overlay=true;
        Type(R(l,280,520,34),game.Duo?SeatName()+"值班  /  "+(game.Duty==WhaleTool.Bearing?"负责测向":"负责测距"):"船上的仪器",23,Ink,true);
        var instRect=R(l,320,634,141);
        for(int j=0;j<3;j++){
            var which=(WhaleTool)j;
            var r=R(instRect.x+j*210,instRect.y,200,instRect.height);
            bool active=which==tool, available=game.CanUse(which);
            if(active)Block(r,Fade(Jade,.075f));else if(available&&r.Contains(pointer))Block(r,Fade(Pale,.72f));
            Picture(R(r.x+32,r.y+5,r.width-64,94),pictures[j],ScaleMode.ScaleToFit,available?1:.42f);
            Type(R(r.x,r.y+99,r.width,35),tools[j]+"   "+(j+1),20,available?Ink:Muted,true,TextAnchor.MiddleCenter);
            Block(R(r.x,r.yMax-2,r.width,active?4:1),active?Red:Rule);
            if(!overlay&&!confirmReturn&&Hit(r))SelectTool(which);
        }
        string instruction;
        if(status.Length>0)instruction=status;
        else if(tool==WhaleTool.Camera)instruction="点你认为鲸会出现的那一格，按下快门。";
        else if(game.Clues.Count==0)instruction="先点左边任意海格，从那里听鲸在哪个方向。";
        else if(tool==WhaleTool.Bearing)instruction="点一个海格测向，读数以你选的位置为起点。";
        else instruction="点一个海格测距，横走加竖走就是相隔的格数。";
        Type(R(l,470,632,40),instruction,20,status.Length>0?Red:Ink,true);
        Type(R(l,513,636,31),game.SurveyNote,15,Muted);
        Stroke(l,555,1392,555,Ink,2);
        Type(R(l,563,310,43),"听音记录",25,Ink,true);
        Type(R(1100,563,292,43),"测听 "+game.Listens+" 次     /     快门 "+game.Shots+" 次",16,Muted,false,TextAnchor.MiddleRight);
        if(game.Clues.Count==0){
            Type(R(l,611,618,40),"第一条读数会记在这里。",19,Muted,true);
            Stroke(l,659,1392,659,Rule);Stroke(l,707,1392,707,Rule);
        } else {
            int start=game.Clues.Count-1-logOffset;
            for(int j=0;j<3 && start-j>=0;j++){
                var c=game.Clues[start-j];float y=610+j*39;
                Type(R(l,y,62,34),WhaleGame.CellName(c.X,c.Y),21,Red,true);
                Type(R(l+66,y,76,34),c.Tool==WhaleTool.Camera?"快门":c.Tool==WhaleTool.Range?"测距":"测向",16,Muted);
                Type(R(l+151,y,475,34),c.Text,20,Ink,true);
                Stroke(l,y+36,1392,y+36,Rule);
            }
        }
        if(game.Clues.Count>3){
            var back=R(l,735,110,32);var fwd=R(l+113,735,110,32);
            Type(back,"‹  旧记录",15,logOffset<game.Clues.Count-3?Jade:Muted);Type(fwd,"新记录  ›",15,logOffset>0?Jade:Muted);
            if(!overlay&&!confirmReturn&&Hit(back))logOffset=Mathf.Min(game.Clues.Count-3,logOffset+3);
            if(!overlay&&!confirmReturn&&Hit(fwd))logOffset=Mathf.Max(0,logOffset-3);
        }
        Type(R(l,768,637,29),"两件仪器各听一次，首拍命中可洗出特别底片。",16,Jade);
    }
    void Dialog()
    {
        Block(R(0,0,W,H),Fade(Ink,.72f));var sheet=R(382,174,676,440);
        Block(R(sheet.x+8,sheet.y+8,sheet.width,sheet.height),Fade(Ink,.32f));Block(sheet,Paper);Frame(sheet,Ink,2);
        Type(R(426,205,575,55),confirmReturn?"收起这张海图？":"船员操作指南",36,Ink,true);
        Stroke(427,284,1013,284,Red,2);
        if(confirmReturn){
            Type(R(427,310,566,97),"冲洗好的照片已放进底片册。本次航程的听音记录会收起。",22,Ink,true,TextAnchor.UpperLeft,true);
            if(PaperButton(R(427,498,257,58),"继续听鲸"))confirmReturn=false;
            if(PaperButton(R(710,498,250,58),"回到封面",false)){confirmReturn=false;Go(Page.Cover);}
        } else {
            string body="一  选仪器，再点海格。在任何海格都可以听音。\n二  方位从选点看出去。距离只算横、竖格数。\n三  选相机，点鲸所在的格子。拍空会留下水花方向。\n四  右键圈出疑点。「叠加可能海域」会划掉排除格。";
            Type(R(427,307,595,154),body,18,Ink,false,TextAnchor.UpperLeft,true);
            Type(R(427,455,573,34),"键盘  /  1、2、3 换工具，方向键选格，空格操作。",16,Muted);
            if(PaperButton(R(427,511,250,55),"回到海图"))overlay=false;
            MuteButton(R(816,515,173,44),false);
        }
        if(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Escape){confirmReturn=false;overlay=false;Event.current.Use();}
    }
    void Print(){
        bool silver=EarnedSilver();int k=game.Stage;
        DarkTable();
        Type(R(54,29,720,43),"闻潮号  /  船上暗房",24,Paper,true);
        Type(R(1031,32,353,35),"冲印完成     •     底片  0"+(k+1),18,Gold,false,TextAnchor.MiddleRight);
        Stroke(52,88,1386,88,Fade(Paper,.5f));
        var photo=R(68,131,775,580);
        var saved=GUI.matrix;Vector3 pivot=photo.center;
        GUI.matrix=saved*Matrix4x4.TRS(pivot,Quaternion.Euler(0,0,-1.5f),Vector3.one)*Matrix4x4.Translate(-pivot);
        PhotoMount(photo,k,silver,Mathf.Clamp01(.15f+(Time.unscaledTime-pageTime)*1.4f));
        GUI.matrix=saved;
        Type(R(899,157,485,33),silver?"特别底片     /     SILVER PRINT":"航海底片     /     FIELD PRINT",18,Gold);
        Type(R(892,201,514,101),silver?silverNames[k]:names[k],57,Paper,true);
        Type(R(900,313,467,88),silver?silverNotes[k]:fieldNotes[k],23,Paper,true,TextAnchor.UpperLeft,true);
        Stroke(902,429,1357,429,Fade(Paper,.5f));
        Type(R(900,452,458,44),game.PhotoTitle+"   ·   "+WhaleGame.CellName(game.FoundX,game.FoundY),26,Gold,true);
        Type(R(900,511,480,36),"测听 "+game.Listens+" 次     /     快门 "+game.Shots+" 次",20,Paper);
        if(game.Finished){
            Type(R(899,573,477,50),"三张照片已归档，闻潮号返航。",21,Paper,true);
            if(PaperButton(R(900,646,360,62),"翻开底片册",false))OpenAlbum(Page.Print);
        } else {
            Type(R(899,573,491,50),"下一站   "+waters[k+1]+"   /   "+names[k+1],20,Paper,true);
            if(PaperButton(R(900,646,360,62),"驶向下一片海",false)){game.NextWhale();PrepareChart();}
        }
    }
    void DarkTable(){
        Block(R(0,0,W,H),Ink);
        Frame(R(18,18,W-36,H-36),Fade(Paper,.22f));
    }
    void PhotoMount(Rect r,int index,bool silver,float alpha){
        Block(R(r.x+7,r.y+9,r.width,r.height),Fade(Color.black,.29f));
        Block(r,Pale);var aperture=R(r.x+18,r.y+18,r.width-36,r.height-91);
        Block(aperture,C("#1B2628"));Picture(aperture,(silver?"Rare":"Plate")+index,ScaleMode.ScaleAndCrop,alpha);
        Type(R(r.x+22,r.yMax-65,r.width-225,46),names[index]+"   /   "+latin[index],22,Ink,true);
        Type(R(r.xMax-163,r.yMax-61,138,39),silver?"特别底片":"航海底片",18,Red,true,TextAnchor.MiddleRight);
    }
    void OpenAlbum(Page from){
        fromAlbum=from;albumStage=0;
        for(int i=0;i<3;i++)if(negatives[i]!=0){albumStage=i;break;}
        albumRare=(negatives[albumStage]&1)==0 && (negatives[albumStage]&2)!=0;
        Go(Page.Album);
    }
    void Album(){
        PaperSheet();Type(R(54,33,590,76),"闻潮号底片册",48,Ink,true);
        int count=0;foreach(var n in negatives){if((n&1)!=0)count++;if((n&2)!=0)count++;}
        Type(R(993,53,391,36),"永久收藏   /   已冲洗 "+count+" 张，共 6 张",19,Jade,false,TextAnchor.MiddleRight);
        Stroke(52,126,1387,126,Ink,2);
        bool has=(negatives[albumStage]&(albumRare?2:1))!=0;
        if(has)PhotoMount(R(61,163,789,568),albumStage,albumRare,1);
        else {
            var blank=R(61,163,789,568);Block(blank,Fade(Jade,.09f));Frame(blank,Rule,2);
            Picture(R(169,267,587,207),"Specimen"+albumStage,ScaleMode.ScaleToFit,.43f);
            Type(R(79,500,754,49),"这张底片还等着你带回来",25,Muted,true,TextAnchor.MiddleCenter);
        }
        const int x=909;
        Type(R(x,157,468,41),"按鲸种检索",24,Ink,true);
        for(int i=0;i<3;i++){
            var tab=R(x,215+i*63,441,52);bool chosen=albumStage==i;
            if(chosen)Block(tab,Ink);else Stroke(tab.x,tab.yMax,tab.xMax,tab.yMax,Rule);
            Type(R(tab.x+16,tab.y,390,52),"0"+(i+1)+"     "+names[i],22,chosen?Pale:Ink,true);
            if(Hit(tab)){albumStage=i;albumRare=(negatives[i]&1)==0&&(negatives[i]&2)!=0;sound.Paper();}
        }
        var normal=R(x,435,201,47);var rare=R(x+220,435,221,47);
        if(!albumRare)Block(normal,Fade(Jade,.12f));else Block(rare,Fade(Jade,.12f));
        Frame(normal,albumRare?Rule:Jade);Frame(rare,albumRare?Jade:Rule);
        Type(normal,"航海底片",20,Ink,true,TextAnchor.MiddleCenter);Type(rare,"特别底片",20,Ink,true,TextAnchor.MiddleCenter);
        if(Hit(normal)){albumRare=false;sound.Paper();}if(Hit(rare)){albumRare=true;sound.Paper();}
        Type(R(x,512,463,112),has?(albumRare?silverNotes[albumStage]:fieldNotes[albumStage]):(albumRare?"测向、测距各一次，第一张就拍中。":"找到这头鲸，冲洗一张航海底片。"),22,Ink,true,TextAnchor.UpperLeft,true);
        if(PaperButton(R(x,655,341,59),fromAlbum==Page.Print?"完成航程，回封面":"回到封面"))Go(Page.Cover);
    }
}
