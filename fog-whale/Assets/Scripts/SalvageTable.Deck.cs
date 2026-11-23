using UnityEngine;

public sealed partial class SalvageTable
{
    void Dashboard()
    {
        Block(R(0,518,W,H-518),Cream);Block(R(0,518,W,6),Night);
        if(Settled){Receipt();return;}
        Stroke(1029,543,1029,785,Rule);
        if(shifting)ChooseBay(true);
        else if(run.CanDock)DockChoice();
        else if(run.HasSelection)ChooseBay(false);
        else PickCargo();
        Instruments();
    }
    void PickCargo()
    {
        string who=run.Duo?(run.Tide==2?"二号潜水员":"一号潜水员"):"潜水员";
        Type(R(43,535,852,44),who+"，这网带走哪件？",30,Ink,true);
        for(int i=0;i<2;i++){
            var item=run.Offers[i];var tag=R(43+i*483,598,461,158);
            bool hot=tag.Contains(pointer)&&!menu;
            Block(R(tag.x+3,tag.y+4,tag.width,tag.height),Fade(Ink,.16f));
            Block(tag,hot?Pale:C("#E9DDC0"));Frame(tag,hot?Copper:Rule,hot?2:1);
            Block(R(tag.x,tag.y,5,tag.height),item.Kind==run.OrderKind?Copper:Jade);
            var portrait=harbor.CargoPortrait(item.Id);
            if(portrait!=null)GUI.DrawTexture(R(tag.x+6,tag.y+22,121,111),portrait,ScaleMode.ScaleToFit,true);
            Type(R(tag.x+134,tag.y+8,244,46),item.Name,29,Ink,true);
            Type(R(tag.x+135,tag.y+54,309,30),item.Weight+" 重    /    "+item.Value+" 币    /    "+item.Kind,18,Ink);
            string trait=item.Trait.Length>0?item.Trait:(item.Kind==run.OrderKind?"港口正在收，凑两件加钱。":"稳妥货，靠岸按标价结算。");
            Type(R(tag.x+134,tag.y+87,310,64),trait,16,Muted,false,TextAnchor.UpperLeft,true);
            if(!menu&&Hit(tag))SelectOffer(i);
        }
        string hint=proposed>=0?"船长提议放"+Bays[proposed]+"。两件货落在这里，分别会"+Lean(run.Preview(0,proposed))+"、"+Lean(run.Preview(1,proposed))+"。":
            run.Duo?"潜水员点货或按 A / D。船长可先点船位，或用 1 至 5 提议落点。":"点一件带走。也可先点船位，比较两件货放上去会倾向哪边。";
        Type(R(46,767,945,33),Time.unscaledTime<toastUntil&&toast.StartsWith("这格")?toast:hint,17,Muted);
    }
    void ChooseBay(bool ballast)
    {
        string who=run.Duo?(run.Tide==2?"一号船长":"二号船长"):"船长";
        var item=run.HasSelection?run.Offers[run.Choice]:null;
        string title=ballast?"把压舱铁挪到哪边？":run.RewardOnHook?item.Name+" · "+item.Value+" 币，放在哪一舱？":who+"，把"+item.Name+"放在哪儿？";
        Type(R(43,534,946,50),title,30,Ink,true);
        Type(R(45,589,959,38),ballast?"铁块能抵消倾斜，每潮只能挪一次。":run.RewardOnHook?run.JobCargoNote+"  ·  货物 "+item.Weight+" 重，运回港口盖章。":"点船位放货。同一格只容两件，越靠外侧，船倾得越厉害。",18,Muted);
        for(int i=0;i<5;i++){
            Rect pad=R(44+i*191,642,177,67);
            bool full=!ballast&&run.Height(i)>=2, fixedHere=ballast&&run.BallastLane==i;
            int m=ballast?run.PreviewBallast(i):run.Preview(run.Choice,i);
            bool risky=Mathf.Abs(m)>SalvageRun.Limit, hot=pad.Contains(pointer);
            Block(pad,full||fixedHere?Fade(Rule,.35f):hot?Brass:Pale);
            Frame(pad,risky?Copper:Rule,hot?2:1);
            Type(R(pad.x+8,pad.y+1,pad.width-16,32),(i+1)+"  "+Bays[i],20,Ink,true,TextAnchor.MiddleCenter);
            string reading=full?"已满":fixedHere?"铁块在此":risky?"会翻船":Lean(m);
            Type(R(pad.x+5,pad.y+32,pad.width-10,29),reading,16,risky?Copper:Muted,false,TextAnchor.MiddleCenter);
            if(!menu&&hot && !full){
                inspected=i;
                if(!ballast&&lastPreview!=i){harbor.Preview(i,item.Id);lastPreview=i;}
            }
            if(!menu&&Hit(pad))Put(i);
        }
        int target=pointed>=0?pointed:inspected;
        string note=ballast?"选远端能产生更大的配重效果。":target>=0?run.PreviewNote(run.Choice,target):"鼠标停在船位上，可以先看落点和倾向。";
        if(string.IsNullOrEmpty(note))note="该位置可以稳稳接货。";
        if(Time.unscaledTime<toastUntil)note=toast;
        Type(R(45,727,740,58),note,17,Ink,false,TextAnchor.MiddleLeft,true);
        var back=R(780,735,203,41);
        if(run.RewardOnHook&&!ballast)return;
        Frame(back,Rule);Type(back,ballast?"收起压舱铁":"改捞另一件",17,Jade,false,TextAnchor.MiddleCenter);
        if(!menu&&Hit(back)){if(ballast)ToggleBallast();else SelectOffer(1-run.Choice);}
    }
    static string Lean(int m)=>m==0?"平衡":(m<0?"左倾 ":"右倾 ")+Mathf.Abs(m);
    void DockChoice()
    {
        Type(R(43,536,966,47),"这船值 "+run.DockValue+" 币。靠岸，还是再捞一件？",30,Ink,true);
        string forecast=run.CanContinue?"下一阵浪  "+run.ForecastText:"网绳已放尽，船上的货可以结算了。";
        Type(R(45,597,959,36),forecast,20,Ink);
        if(ActionTag(R(44,650,447,87),"靠岸收钱","把 "+run.DockValue+" 币带回港口",false,!Blocked))ReturnToQuay();
        string odds=run.RiskPercent==0?"这阵浪能扛住":"翻船可能 "+run.RiskPercent+"%，船上货会落海";
        if(ActionTag(R(513,650,473,87),"再捞一件",run.CanContinue?odds:"本潮网绳已放尽",true,run.CanContinue&&!Blocked))Sail();
        Type(R(46,750,944,44),Time.unscaledTime<toastUntil&&toast.Length>0?toast:run.OrderBonus>0?"收购单已凑齐，货款包含 "+run.OrderBonus+" 币订单奖金。":"靠岸会用掉本次出海机会。岸上的钱一直安全。",18,Muted);
    }
    void Instruments()
    {
        const int x=1056;
        Type(R(x,536,343,32),"横倾仪    /    超过 7 会翻船",18,Ink,true);
        float y=606, start=x+10, width=318;
        Block(R(start,y-5,width,10),Fade(Jade,.36f));
        Block(R(start,y-5,width*.14f,10),Copper);Block(R(start+width*.86f,y-5,width*.14f,10),Copper);
        for(int i=0;i<=4;i++)Block(R(start+width*i/4,y-10,1,20),Ink);
        int m=run.Moment;
        float arrow=start+width*Mathf.InverseLerp(-10,10,m);
        Stroke(arrow,y-15,arrow,y+14,Night,3);
        Type(R(x,628,348,31),"现状  "+Lean(m)+"      船上  "+run.DockValue+" 币",19,Ink);
        string status=run.CanShift?(shifting?"取消移动":"移动压舱铁"):"压舱铁已固定";
        var key=R(x,680,328,49);
        Block(key,shifting?Brass:Fade(Jade,.10f));Frame(key,run.CanShift?Jade:Rule);
        Type(key,status+(run.CanShift&&!shifting?"   ×1":""),18,run.CanShift?Ink:Muted,true,TextAnchor.MiddleCenter);
        if(!menu&&Hit(key))ToggleBallast();
        if(inspected>=0 && !shifting && !run.HasSelection && run.Height(inspected)>0){
            var a=run.CargoAt(inspected,0);var b=run.CargoAt(inspected,1);
            Type(R(x,741,346,51),Bays[inspected]+"  "+a.Name+(b==null?"":"、"+b.Name),16,Muted,false,TextAnchor.MiddleLeft,true);
        } else if(run.CanTakeJob&&!shifting){
            var radio=R(x,743,328,42);Block(radio,Night);Type(radio,"收听电台  ·  两条来讯",17,Cream,true,TextAnchor.MiddleCenter);
            if(!menu&&Hit(radio)){radioOpen=true;convertKit=false;Chime(winch);}
        } else Type(R(x,741,345,51),"船有五个位置，每格可叠两层。",16,Muted);
    }
    void Receipt()
    {
        bool good=!run.Capsized;
        string title=run.Finished?(run.GuildContractMet?"两枚章齐了，工会验收！":run.Cleared?"商港交货完成":"收工，清点货款"):good?"缆绳系好了":"货落海了";
        Type(R(44,542,915,74),title,44,good?Ink:Copper,true);
        Type(R(47,617,952,65),outcome+(run.DeliveredThisTide.Length>0?"\n"+run.DeliveredThisTide:""),19,Ink,false,TextAnchor.UpperLeft,true);
        Type(R(47,701,940,75),"本潮 +"+run.LastGain+" 币     存款 "+run.Bank+" 币     "+(run.DiveStamp?"◆":"◇")+" 沉船  "+(run.TowStamp?"◆":"◇")+" 救援",24,SeaInk,true);
        var next=R(1037,621,345,87);
        if(ActionTag(next,run.Finished?"再开一局":"下一潮出海",run.Finished?"换一批订单与打捞物":"换海况，接新订单",true,!Blocked)){
            if(run.Finished)Begin(run.Duo);else if(run.NextTide()){ResetTide();Chime(winch);}
        }
        if(run.Finished){
            var end=R(1050,724,323,48);Type(end,"回到船坞",18,Jade,true,TextAnchor.MiddleCenter);
            if(!menu&&Hit(end))EndRun();
        }
    }
    void PauseSheet()
    {
        Block(R(0,0,W,H),Fade(Night,.72f));var paper=R(346,128,748,560);
        Block(paper,Cream);Frame(paper,Night,3);
        Type(R(395,164,620,60),"打捞队船员手册",39,Night,true);
        Stroke(397,247,1043,247,Copper,2);
        string body="潜水员从两件东西中挑一件，船长决定放哪一格。\n\n船心最稳，外侧最能配重。左倾或右倾一旦超过 7，这潮的货就会落海。岸上存款保留。\n\n第一网后，可接沉船潜水或礁湾拖救，每潮限一单。委托货须运回港才能领章和下潮的装备。三潮内挣够 "+SalvageRun.Goal+" 币，或两种章和 "+SalvageRun.GuildGoal+" 币，即可交货。";
        Type(R(399,267,641,257),body,20,Ink,false,TextAnchor.UpperLeft,true);
        var a=R(398,540,279,65);var b=R(710,540,284,65);
        Block(a,Night);Type(a,"回到甲板",23,Cream,true,TextAnchor.MiddleCenter);Frame(b,Copper);Type(b,"结束本局",20,Copper,true,TextAnchor.MiddleCenter);
        if(Hit(a)){menu=false;return;}if(Hit(b)){EndRun();return;}
        var s=R(397,622,596,37);Type(s,(muted?"开启声音":"关闭声音")+"       ·       A / D 挑货，数字键 1 至 5 装船",16,Muted);
        if(Hit(s)){muted=!muted;ApplyMute();PlayerPrefs.SetInt("salvage.soundOff",muted?1:0);PlayerPrefs.Save();}
        if(Event.current.type==EventType.KeyDown&&Event.current.keyCode==KeyCode.Escape){menu=false;Event.current.Use();}
    }
}
