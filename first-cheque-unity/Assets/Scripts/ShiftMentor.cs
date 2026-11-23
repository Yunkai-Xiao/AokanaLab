using System;
using System.Collections.Generic;
using UnityEngine;

namespace FirstCheque
{
    public sealed partial class BenchPlay
    {
        Transform mentor,invite;
        bool OwnedShift=>visitorLeaves==null;
        string ShiftPerson(int i)
        {
            if(!OwnedShift || product.id=="night")return product.people[i].name;
            if(product.id=="clear")return i==0?"小孟":"老段";
            return i==0?"林老师":"陈助教";
        }
        string ShiftDesk(int i)
        {
            if(!OwnedShift || product.id=="night")return product.people[i].pilotGroup;
            if(product.id=="clear")return i==0?"住户售后":"维修组";
            return i==0?"轮班学员组":"灵活班教务";
        }
        string SkillName(int i)=>product.id=="night"?(i==0?"复点货架":"复点冷柜"):
            product.id=="clear"?(i==0?"查滤芯锁扣":"查出水接口"):(i==0?"核对上课时段":"核对候补名额");
        string Roster()
        {
            int i=shift.learner;
            string future=shift.LaterChecks==0?"后面没有同类单":"后面还有"+shift.LaterChecks+"张同类单，"+(shift.LaterClash?"第3张和另一边的急单同到":"第3张与另一边错开");
            return ShiftPerson(i)+"的头一单要"+SkillName(i)+"，"+future+"。"+ShiftPerson(1-i)+"的首张急单开班后"+(shift.OtherDue/10f).ToString("0.#")+"秒截止。";
        }
        void MakeMentor(){
            mentor=Group(shiftSet,"一起核单的投资人",Vector3.zero);
            Drum(mentor,"肩背",0,.12f,0,.16f,.18f,.13f,Walnut);
            Ball(mentor,"脸",0,.27f,0,.14f,.15f,.14f,Clay);
            Drum(mentor,"便帽",0,.33f,0,.16f,.05f,.14f,Ink);
            Ball(mentor,"递出样件的手",-.11f,.19f,-.03f,.07f,.066f,.065f,Clay);
            mentor.gameObject.SetActive(false);
        }
        void MakeInvitation()
        {
            invite=null;
            if(!shift.trainingAvailable || !shift.CanTeach(shift.learner) || ShiftPhase=="result")return;
            int i=shift.learner;
            invite=Group(shiftControls,"学徒工位",stations[i].localPosition+new Vector3(-.86f,.075f,-.105f));
            Drum(invite,"待带教工位的黄铜脚圈",0,.022f,0,.28f,.032f,.28f,Brass);
            Target(invite,"teach"+i,"陪"+ShiftPerson(i)+SkillName(i)+" · 占用7秒",new Vector3(0,.18f,0),new Vector3(.27f,.39f,.27f),()=>Mentor(i));
        }
        void Mentor(int i)
        {
            if(ShiftPhase=="result" || !shift.Teach(i))return;
            ShiftPhase="running";DrawShiftControls();RefreshGuide();
            shiftNote=ShiftPerson(i)+"动手，你在旁边看。做完这张，再遇到"+SkillName(i)+"就由本人处理。";
            noteUntil=shift.clock+70;PaintShift();
        }
        void ShowMentoring()
        {
            if(!shift.trainingAvailable)return;
            if(invite)invite.gameObject.SetActive(shift.CanTeach(shift.learner));
            bool teaching=shift.learnsAt>shift.clock && ShiftPhase!="result";
            mentor.gameObject.SetActive(teaching);
            if(!teaching)return;
            int i=shift.learner;
            float reach=Mathf.Sin(shift.clock*.22f);
            mentor.localPosition=stations[i].localPosition+new Vector3(-.59f,.093f,-.10f);
            mentor.localRotation=Quaternion.Euler(0,25,reach*5f);
            packets[i].localPosition=stations[i].InverseTransformPoint(mentor.position)+new Vector3(-.1f+reach*.04f,.046f,-.075f);
        }
        string CoachingRecord()
        {
            int i=shift.learner;string name=ShiftPerson(i),other=ShiftPerson(1-i);
            string lesson;
            if(shift.trained){
                var orders=new List<int>();
                for(int n=1;n<ShiftRun.Orders;n++)if(shift.lines[i].outcome[n]==2)orders.Add(n+1);
                lesson=orders.Count>0?name+"学会了"+SkillName(i)+"，独立办完第"+string.Join("、",orders)+"单。":
                    name+"学会了"+SkillName(i)+"，这班还没独立办过同类单。";
            }else if(shift.learnsAt>=0)lesson="收班时，"+name+"的第一张单还没教完。";
            else if(shift.LaterChecks>0 && shift.lines[i].outcome[2]==-1)
                lesson=name+"第3单限时"+SkillName(i)+"，等到截止也没办好。";
            else lesson="这班没有带教"+name+"。";
            int first=shift.lines[1-i].outcome[0];
            string delivery=first>0?other+"第1张急单赶上了。":first==-1?other+"第1张急单错过了截止时间。":"";
            return lesson+delivery;
        }
    }
}
