using System;
using UnityEngine;

public sealed partial class SalvageTable
{
    bool radioOpen,convertKit;

    void DrawRadio()
    {
        Block(R(0,495,W,315),Cream);Block(R(0,495,W,6),Copper);
        Type(R(42,515,800,54),"电台响了。要把船开去哪儿？",32,Night,true);
        var later=R(1117,524,278,42);
        Frame(later,Rule);Type(later,"留在这里继续打捞  ›",18,Jade,true,TextAnchor.MiddleCenter);
        if(!Blocked&&Hit(later)){radioOpen=false;convertKit=false;return;}
        RadioOffer(PortJob.Wreck,43,"沉船潜水","进舱找宝，留够回钟的空气。","回港领稳缆器，下潮可用于拖船。","chest");
        RadioOffer(PortJob.Tow,737,"礁湾拖救","带渔船穿过横流，让后船进港。","回港领备用气瓶，下潮可用于潜水。","anchor");
        bool canConvert=(run.SupplyLane(PortJob.Wreck)>=0&&!run.HasDiveTank)||(run.SupplyLane(PortJob.Tow)>=0&&!run.HasTowRig);
        if(canConvert){
            var toggle=R(45,753,745,41);
            Frame(R(48,761,24,24),Jade,2);
            if(convertKit)Block(R(54,767,12,12),Jade);
            Type(R(83,753,707,41),"改装甲板货作装备（从售价中扣除，金额见上方）",17,Ink);
            if(!Blocked&&Hit(toggle))convertKit=!convertKit;
        } else Type(R(46,752,766,42),"每潮可接一单，成功运回委托货物才能领章。",17,Muted);
        Type(R(797,751,600,45),"齐集沉船章、救援章和 "+SalvageRun.GuildGoal+" 币也能交货。",18,SeaInk,true,TextAnchor.MiddleRight);
    }
    void RadioOffer(PortJob job,float x,string title,string move,string next,string portraitId)
    {
        var r=R(x,586,657,147);bool hot=r.Contains(pointer)&&!menu;
        Block(R(x+4,591,657,147),Fade(Ink,.16f));Block(r,hot?Pale:C("#E9DDC0"));Frame(r,hot?Copper:Rule,hot?2:1);
        var portrait=harbor.CargoPortrait(portraitId);if(portrait!=null)GUI.DrawTexture(R(x+9,607,119,89),portrait,ScaleMode.ScaleToFit,true);
        Type(R(x+132,591,508,40),title+"  ›",26,Ink,true);
        Type(R(x+133,630,508,27),move,18,Ink);
        Type(R(x+133,658,508,25),next,16,Muted);
        string supply=job==PortJob.Wreck?"上层玻璃浮球":"上层航具";
        bool carried=run.HasKit(job);
        int lane=run.SupplyLane(job);
        string kit=carried?"随船装备就绪，接单即用。":lane<0?"基础装备出发。":(convertKit?"将使用":"可选用")+supply+"，货款少 "+run.SupplyCost(job)+" 币。";
        Type(R(x+133,693,510,26),kit,16,carried||convertKit&&lane>=0?Copper:Jade);
        if(!Blocked&&Hit(r)){
            bool convert=convertKit&&lane>=0&&!carried;
            if(!run.AcceptJob(job,convert))return;
            radioOpen=convertKit=shifting=false;proposed=inspected=-1;harbor.Preview(-1,0);
            int seed=Guid.NewGuid().GetHashCode();Chime(winch);
            if(job==PortJob.Wreck)StartWreck(seed,run.EquippedForJob);
            else StartTow(seed,run.EquippedForJob);
        }
    }
    void CompleteJob(bool success,int coins,string summary)
    {
        if(!run.ResolveJob(success,coins,summary))return;
        releaseAt=Time.unscaledTime+.25f;lastPreview=-3;
        if(success){Chime(till);}else {Chime(wind);Notice(summary);}
    }
}
