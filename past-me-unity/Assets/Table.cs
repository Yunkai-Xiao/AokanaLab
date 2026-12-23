using System;
namespace Afterimage {
 public sealed partial class Session {
    const int Ink=0x071419,Ice=0x75E8F2,Gold=0xFFC16C,Red=0xFF866F,Paper=0xF0F7F6,Quiet=0x96B0B9;
    static readonly int[] Hues={0x6FF2F0,0xFFAE67,0xB5A2FF,0xFE83AB,0xB8EA89,0x6DADFF,0xF2DE7C,0xCDE4DD};
    Canvas d;float mx,my,time;bool pressed;
    bool Hit(float x,float y,float w,float h){return mx>=x&&mx<x+w&&my>=y&&my<y+h;}
    void B(float x,float y,float w,float h,int c,float a=1){d.Box(x,y,w,h,c,a);}
    void L(float x,float y,float u,float v,float size,int c,float a=1){d.Line(x,y,u,v,size,c,a);}
    void T(string t,float x,float y,float w,float h,int size,int col=Paper,int align=0,bool bold=false){d.Text(t,x,y,w,h,size,col,align,bold);}
    void Edge(float x,float y,float w,float h,int col,float a=1) {
        B(x,y,w,1,col,a);B(x,y+h-1,w,1,col,a);B(x,y,1,h,col,a);B(x+w-1,y,1,h,col,a);
    }
    bool Button(string label,float x,float y,float w,float h,bool hot=false,bool enabled=true){
        bool over=enabled&&Hit(x,y,w,h);
        B(x,y,w,h,hot&&enabled?(over?0xFFDB9A:Gold):over?0x28444C:0x11262F,.98f);
        Edge(x,y,w,h,hot&&enabled?Gold:over?Ice:0x47616C,.85f);
        T(label,x,y,w,h,hot?21:17,enabled?(hot?Ink:Paper):0x6F8891,1,true);
        if(over&&pressed){pressed=false;return true;}
        return false;
    }
    void Logo(){
        for(int i=0;i<3;i++)L(54+i*10,54,64+i*10,33,5,i==0?Gold:Ice);
        T("A F T E R I M A G E",102,24,235,40,17,Paper,0,true);
    }
    public void Draw(Canvas canvas,float t,float x,float y,bool click){
        d=canvas;time=t;mx=x;my=y;pressed=click&&!Help;
        d.Image(-5+(float)Math.Sin(t*.18)*5,-3,1450,816);
        B(0,0,1440,810,0x010912,Page==Mode.Menu?.08f:.82f);
        for(int i=0;i<76;i++){
            float rx=(float)((i*199+t*(16+i%3*8))%1450),ry=(float)((i*i*31+t*(150+i%9*24))%860)-35;
            L(rx,ry,rx+2,ry+16,1,Ice,.12f);
        }
        if(Page!=Mode.Menu)Logo();
        if(Page==Mode.Menu)Menu();
        else if(Page==Mode.Pass)Pass();
        else if(Page==Mode.Final)Final();
        else Board();
        if(Help){
            pressed=click;
            B(0,0,1440,810,Ink,.86f);B(324,144,792,522,0x102831);B(324,144,792,4,Gold);
            T("如何潜入金库",372,182,640,56,35,Paper,0,true);
            T("01    从上往下点三格。第一层任选，之后直走或斜走一格。",372,260,715,46,20);
            T("02    每层单独算分。独占得分，两人以上撞车，这一格全空。",372,318,710,46,20);
            T("03    上一轮的路线会自动再走一次，独占照样替你拿分。",372,376,710,46,20,Ice);
            T("         你也会撞到自己的残影。故意挡住第一名有时很值。",372,422,710,46,20,Gold);
            T("蓝色标签预告下轮的高分格，可以让自己的残影去拿。",372,464,710,36,17,Ice);
            T("数字键选列   /   退格撤销   /   回车确认   /   H 打开或关闭帮助",372,502,704,36,16,Quiet);
            if(Button("明白了",370,566,326,56,true))Help=false;
            if(Button("返回主菜单",718,566,345,56)){Page=Mode.Menu;Help=false;}
        }else if(Button("玩法   H",1274,25,112,40))Help=true;
    }
    void Setting(string title,string value,int y,ref int n,int low,int high){
        B(91,y,460,54,Ink,.81f);
        T(title,109,y,170,54,18,Quiet);
        T(value,287,y,214,54,18,Paper,1,true);
        if(Button("−",237,y,50,54,false,n>low))n--;
        if(Button("+",501,y,50,54,false,n<high))n++;
    }
    void Menu(){
        for(int i=0;i<90;i++)B(i*10,0,10,810,0x041016,.77f*(1-i/90f));
        Logo();B(93,176,44,3,Gold);T("夜 盗 计 划    /    0 1",153,156,340,40,16,Gold,0,true);
        T("上一局的我",85,196,630,125,92,Paper,0,true);
        T("选好三步，所有人同时出发。",93,342,558,40,24,Paper,0,true);
        T("下一局，过去的你会再偷一次。",93,386,580,36,22,Ice);
        Setting("参赛人数",Total+" 人",472,ref Total,4,8);
        Humans=Math.Min(Humans,Total);
        Setting("同机玩家",Humans==1?"1 人 + 电脑":Humans+" 人轮流选",534,ref Humans,1,Total);
        if(Button("开 始 潜 入                 →",91,610,460,68,true))Start();
        T("5 轮   /   缺位由电脑补齐   /   鼠标操作",93,694,590,34,16,Quiet);
        T("时间金库     /     夜班入口",990,731,385,32,16,Paper,2,true);
    }
    void Pass(){
        T("下 一 位    /    第 "+Game.Round+" 轮",0,185,1440,50,19,Gold,1,true);
        T("请交给  P"+(Seat+1),0,258,1440,110,68,Hues[Seat],1,true);
        T("其他人暂时移开目光。路线锁定后，一起看结果。",0,386,1440,55,23,Paper,1);
        if(Button("我准备好了",524,507,392,66,true))Page=Mode.Plot;
    }
    void Final(){
        int lead=Game.Leader();string winners="";
        for(int i=0;i<Total;i++)if(Game.Points[i]==Game.Points[lead])winners+=(winners==""?"":" / ")+"P"+(i+1);
        T("终 局    /    0 5",0,92,1440,40,19,Gold,1);
        T(winners+"   赢得比赛",0,140,1440,92,51,Paper,1,true);
        int[] rank=new int[Total];for(int i=0;i<Total;i++)rank[i]=i;
        Array.Sort(rank,(a,b)=>Game.Points[b].CompareTo(Game.Points[a]));
        for(int i=0;i<Total;i++){
            int p=rank[i],y=260+i*47;
            B(412,y,616,43,0x0C222B,.93f);B(412,y,5,43,Hues[p]);
            T("0"+(i+1)+"       P"+(p+1)+"   "+Name(p),443,y,380,43,18,Hues[p],0,true);
            T(Game.Points[p]+"  分",842,y,155,43,22,Gold,2,true);
        }
        if(Button("再来一局",412,685,298,60,true))Start();
        if(Button("返回主菜单",730,685,298,60))Page=Mode.Menu;
    }
    string Name(int p){return p>=Humans?"电脑":Humans==1?"你":"玩家";}
    float Pitch{get{return 927f/Game.Width;}}
    float X(int i){return 119+Pitch*(i+.5f);}
    float Y(int f){return 194+184*f;}
    void Board(){
        bool planning=Page==Mode.Plot;
        T("第  0"+Game.Round+"  /  05  轮",344,24,265,42,21,Paper,0,true);
        T(Page==Mode.Study?"全员查看地图":planning?"P"+(Seat+1)+"   规划路线":Page==Mode.Reveal?"同步潜入":"本轮结算",739,24,290,42,20,Ice,2,true);
        B(51,84,996,1,Ice,.25f);
        B(1073,86,316,553,0x071820,.89f);
        T("实时积分",1098,105,184,36,21,Paper,0,true);
        T("总分",1271,105,92,36,16,Quiet,2);
        for(int i=0;i<Total;i++){
            float y=156+49*i;
            B(1096,y,268,43,planning&&i==Seat?0x25414B:0x102730);
            B(1096,y,3,43,Hues[i]);
            T("P"+(i+1),1110,y,46,43,19,Hues[i],0,true);
            T(Name(i),1157,y,80,43,15,Quiet);
            if(Game.Current!=null)T("+"+(Game.LiveGain[i]+Game.EchoGain[i]),1221,y,60,43,17,Gold,2,true);
            T(Game.Points[i].ToString(),1290,y,62,43,22,Paper,2,true);
        }
        T(Game.Round==1?"蓝标预告下轮高分格":"空心框是上一轮的残影",1097,562,285,29,17,Ice,0,true);
        T(Game.Round==1?"独占得分，撞车都拿不到。":"残影独占也能替原主得分。",1097,594,285,30,16,Quiet);
        for(int i=0;i<Game.Width;i++)T(((char)('A'+i)).ToString()+"  /  "+((i+1)%10),X(i)-46,87,92,27,14,Quiet,1,true);
        for(int f=0;f<2;f++)for(int x=0;x<Game.Width;x++)for(int j=x-1;j<=x+1;j++){
            if(j<0||j>=Game.Width)continue;
            bool picked=planning&&f+1<Steps&&Pick[f]==x&&Pick[f+1]==j;
            bool future=planning&&f+1==Steps&&Pick[f]==x;
            L(X(x),Y(f)+55,X(j),Y(f+1)-55,picked?5:future?3:1.5f,picked?Gold:Ice,picked?1:future?.68f:.19f);
        }
        for(int f=0;f<3;f++){
            T("0"+(f+1),47,Y(f)-29,55,39,24,planning&&Steps==f?Gold:Paper,1,true);
            T(new[]{"入口","中层","深库"}[f],47,Y(f)+10,55,31,15,Quiet,1);
            for(int x=0;x<Game.Width;x++)Cell(f,x);
        }
        B(51,667,1338,1,Ice,.25f);
        if(Page==Mode.Study){
            T("先一起看图，想好三步",54,686,760,44,25,Paper,0,true);
            T("每层选一格。之后只能直走或斜走一格。蓝标是下轮的高分格。",55,732,950,34,18,Quiet);
            if(Button("轮流秘密选路    →",1073,699,316,62,true))Page=Mode.Pass;
        }else if(planning){
            string tip=Steps==0?"入口任选一格":Steps==3?"路线已就绪":"下一层选直行或左右相邻格";
            int risky=0,free=0,own=0,denied=0;
            for(int f=0;f<Steps;f++){
                int x=Pick[f];
                if(Game.Occupants(f,x,false)>0){risky++;if(Game.Past[Seat][f]==x)own++;
                    else if(Game.Occupants(f,x,false)==1)denied+=Game.Loot[f,x];}
                else free+=Game.Loot[f,x];
            }
            T(time<tipUntil&&Note!=""?Note:tip,54,686,760,44,25,Paper,0,true);
            string forecast=Steps==0?"数字是分值。所有人选完再一起揭晓。":"已选格最多 +"+free+" 分"+(risky>0?"    ·    "+risky+" 格撞上残影"+(own>0?"，含自己":""):"    ·    对手也选这格就丢分");
            if(denied>0)forecast+="，堵掉对手最多 "+denied+" 分";
            int future=0;
            if(Game.Upcoming!=null)for(int i=0;i<Steps;i++)if(Game.Upcoming[i,Pick[i]]>=6)future++;
            if(future>0)forecast+="   ·   路过下轮高分格 ×"+future;
            T(forecast,55,732,790,34,17,risky>0?Red:Quiet);
            if(Button("撤销一步",864,699,174,62,false,Steps>0)){Steps--;Note="";}
            if(Button(Humans>1?"秘密锁定":"锁定路线    →",1073,699,316,62,true,Steps==3))Confirm(time);
        }else{
            string tally=Humans==1?"本体  +"+Game.LiveGain[0]+"    /    残影  +"+Game.EchoGain[0]:"实心是本体，空心是上一轮的残影";
            T(tally,52,683,850,49,25,Paper,0,true);
            T("红色格发生撞车，金色格由一人独占。",53,732,812,40,17,Quiet);
            if(Page==Mode.Report){if(Button(Game.Round==5?"查看最终排名":"下一轮    →",1073,699,316,62,true))Next();}
            else T("正在揭晓   "+Game.Floor+" / 3",1073,699,316,62,22,Ice,1,true);
        }
    }
    void Cell(int f,int x){
        float cx=X(x),cy=Y(f),w=Math.Min(Pitch-13,157),left=cx-w/2,top=cy-56;
        bool planning=Page==Mode.Plot,opened=f<Game.Floor;
        bool can=planning&&f<=Steps&&(f==0||Math.Abs(Pick[f-1]-x)<=1);
        bool hovered=can&&Hit(left,top,w,112);
        bool pick=planning&&f<Steps&&Pick[f]==x;
        int n=Game.Occupants(f,x,opened);
        bool bust=(opened&&n>1)||(pick&&n>0);
        int loot=Game.Loot[f,x];
        int col=bust?Red:opened&&n==1?Gold:pick?Gold:hovered||can&&f==Steps?Ice:0x4E6873;
        float impact=opened&&Game.Floor==f+1&&Page==Mode.Reveal?Math.Max(0,(revealAt-time-1f)/.36f):0;
        if(impact>0&&n>0){
            float spread=(1-impact)*19;
            Edge(left-spread,top-spread,w+2*spread,112+2*spread,col,impact);
        }
        bool shining=pick||hovered||opened&&n>0;
        if(shining)for(int i=1;i<5;i++)Edge(left-i,top-i,w+2*i,112+2*i,col,.16f/i);
        B(left,top+5,w,113,0x02070B);
        B(left,top,w,112,bust?0x412427:shining?0x243641:0x10232D);
        B(left+1,top+1,w-2,47,col,shining?.12f:.04f);
        Edge(left,top,w,112,col,shining||can?1:.65f);
        B(left,top,17,3,col);B(left+w-17,top+109,17,3,col);
        if(loot>=6)for(int j=0;j<3;j++)L(cx-11+8*j,top+14,cx-6+8*j,top+7,3,Gold);
        T(opened&&n==1?"+"+loot:loot.ToString(),left,top+11,w,53,34,bust?Red:loot>=6||opened&&n==1?Gold:Paper,1,true);
        if(bust)L(cx-17,cy-17,cx+17,cy-17,3,Red);
        if(pick)B(left+4,top+4,4,104,Gold);
        int count=0;
        int rows=n==0?0:(int)Math.Ceiling(n/(float)Math.Max(1,(int)(w/32)));
        if(n>0){
            int perRow=(int)Math.Ceiling((float)n/rows);
            if(n>=7){perRow=(n+2)/3;rows=(n+perRow-1)/perRow;}
            float tw=Math.Min(37,(w-7)/perRow),th=Math.Min(28,45f/rows);
            for(int k=0;k<2;k++)for(int p=0;p<Total;p++){
                int[][] path=k==0?Game.Past:Game.Current;
                if(path==null || (k==1&&!opened) || path[p][f]!=x)continue;
                int row=count/perRow,cols=Math.Min(n-row*perRow,perRow);
                float a=cx-tw*cols/2+(count%perRow)*tw,b=top+85-rows*th/2+row*th;
                if(k==1)b-=impact*impact*49;
                if(k==1)B(a+1,b,tw-2,th-1,Hues[p]);
                else Edge(a+1,b,tw-2,th-1,Hues[p]);
                T((tw<21?"":"P")+(p+1),a,b,tw,th,Math.Max(8,(int)Math.Min(15,th*.69f)),k==0?Hues[p]:Ink,1,true);
                count++;
            }
        }else if(pick||hovered)T(pick?"已选":"选择",left,top+64,w,36,16,col,1,true);
        else if(opened)T("无人",left,top+64,w,36,14,Quiet,1);
        else B(cx-10,top+83,20,2,col,.72f);
        if((planning||Page==Mode.Study)&&Game.Upcoming!=null&&Game.Upcoming[f,x]>=6){
            B(cx-35,top-23,70,23,Ice);
            T("下轮 "+Game.Upcoming[f,x],cx-35,top-23,70,22,14,Ink,1,true);
        }
        if(hovered&&pressed){pressed=false;Choose(f,x,time);}
    }
 }
}
