using System;
using System.Collections.Generic;
using System.Linq;

namespace FirstCheque
{
    // Each slot is a half-hour shift handover. Only stepping the clock performs work.
    public sealed class OpeningRun
    {
        public const int Slots = 6, MonthlyFeeYuan = 680;
        public enum Work { Connect, Teach }
        public enum Area { West, East }

        public sealed class Trainer
        {
            public readonly string Name, Title;
            public readonly Work Specialty;
            internal Trainer(string name,string title,Work specialty){
                Name=name;Title=title;Specialty=specialty;
            }
        }
        public static readonly IReadOnlyList<Trainer> Trainers=Array.AsReadOnly(new[]{
            new Trainer("林晗","实施工程师，擅长接旧收银机",Work.Connect),
            new Trainer("陈楠","借调店长，擅长教晚班交接",Work.Teach)
        });

        public sealed class Shop
        {
            public readonly string Name, TradingHours, Brief;
            public readonly Area District;
            public readonly int Start, End, SetupNeeded, PracticeNeeded;
            public readonly bool HasSetupSheet;
            public int Setup {get;private set;}
            public int Practice {get;private set;}
            public int PaidAt {get;private set;}=-1;
            public int IndependentAt {get;private set;}=-1;
            public bool Paid=>PaidAt>=0;
            public bool Independent=>IndependentAt>=0;
            public bool KnowsHandover=>Practice>=PracticeNeeded;
            public bool Available(int slot)=>slot>=Start && slot<End;
            public string Window=>TimeAt(Start)+"–"+TimeAt(End);
            public bool CanOpenAlone(int slot){
                if(Paid)return true;
                int remaining=Math.Max(0,End-Math.Max(Start,slot));
                return (HasSetupSheet || KnowsHandover) && Setup+remaining>=SetupNeeded;
            }
            internal Shop(string name,string hours,Area area,int start,int end,int setup,int setupNeeded,
                int practice,int practiceNeeded,bool sheet,string brief){
                Name=name;TradingHours=hours;District=area;Start=start;End=end;Setup=setup;
                SetupNeeded=setupNeeded;Practice=practice;PracticeNeeded=practiceNeeded;HasSetupSheet=sheet;Brief=brief;
            }
            internal void WorkHalfHour(int slot,int connection,int lesson){
                int selfSetup=HasSetupSheet || KnowsHandover?1:0;
                Setup=Math.Min(SetupNeeded,Setup+selfSetup+connection);
                Practice=Math.Min(PracticeNeeded,Practice+lesson);
                if(!Paid && Setup==SetupNeeded)PaidAt=slot;
                if(!Independent && Paid && KnowsHandover)IndependentAt=slot;
            }
        }

        public readonly struct Visit
        {
            public readonly int Store;
            public readonly Work Task;
            internal Visit(int store,Work task){Store=store;Task=task;}
        }
        public sealed class Change
        {
            public readonly int Store, SetupGained, PracticeGained;
            public readonly bool Opened, Learned, ClosedUnpaid;
            internal Change(int store,int setup,int practice,bool opened,bool learned,bool closedUnpaid){
                Store=store;SetupGained=setup;PracticeGained=practice;Opened=opened;
                Learned=learned;ClosedUnpaid=closedUnpaid;
            }
        }
        public sealed class SlotResult
        {
            public readonly int Slot;
            public readonly IReadOnlyList<Change> Changes;
            internal SlotResult(int slot,List<Change> changes){Slot=slot;Changes=changes.AsReadOnly();}
        }
        [Serializable]
        public sealed class Draft
        {
            public int elapsed;
            // Twelve visits in chronological order, two trainers per slot. Zero is free.
            public int[] visits;
        }

        readonly Visit?[,] plan=new Visit?[Slots,2];
        readonly Area?[] location=new Area?[2];
        public int Slot {get;private set;}
        public bool Finished=>Slot==Slots;
        public IReadOnlyList<Shop> Shops {get;}
        public int PaidCount=>Shops.Count(s=>s.Paid);
        public int IndependentCount=>Shops.Count(s=>s.Independent);
        public int MonthlyFees=>PaidCount*MonthlyFeeYuan;
        public SlotResult Last {get;private set;}

        public OpeningRun(){
            // Opening and next-day self-reliance are separate. A preconfigured till can go
            // live today even if the evening crew will need help with tomorrow's close.
            Shops=Array.AsReadOnly(new[]{
                new Shop("西桥店","06:30–19:00",Area.West,0,1,2,3,0,2,true,"收银机已预装，店长会照单开机；晚班还没独立交过单。"),
                new Shop("东巷店","07:00–20:00",Area.East,0,1,2,3,0,2,true,"新终端已配好。交接的两个人只在五点同时在店。"),
                new Shop("车站店","06:00–22:00",Area.West,0,1,0,3,0,3,false,"五点半车站开始晚高峰，旧收银机必须在这之前接好。"),
                new Shop("学院路店","07:00–20:00",Area.East,1,3,1,3,2,2,false,"店长做过两次演练，交接时她能带队上线。"),
                new Shop("菜场口店","06:00–19:00",Area.West,1,3,0,4,0,3,false,"旧机要接两个秤台，收档前留了两段时间。"),
                new Shop("钟楼店","08:00–22:00",Area.East,2,5,1,4,1,3,false,"副店长学过点货，还没自己做完过整张交接单。"),
                new Shop("滨河店","08:00–21:00",Area.West,3,5,0,3,0,3,true,"店里有开机清单，没做完的连接可以留给下一班继续。"),
                new Shop("南门店","08:00–22:00",Area.East,4,6,1,4,0,3,false,"七点店长接班，两个时段都能跟着做。")
            });
        }
        public static string TimeAt(int slot){
            if(slot<0 || slot>Slots)throw new ArgumentOutOfRangeException(nameof(slot));
            return (17+slot/2).ToString("00")+(slot%2==0?":00":":30");
        }
        public Visit? Planned(int trainer,int slot)=>plan[slot,trainer];
        public bool Assign(int trainer,int slot,int store,Work task){
            if(trainer<0 || trainer>=Trainers.Count || slot<Slot || slot>=Slots || store<0 || store>=Shops.Count ||
                (task!=Work.Connect && task!=Work.Teach) || !Shops[store].Available(slot))return false;
            var other=Planned(1-trainer,slot);
            if(other.HasValue && other.Value.Store==store && other.Value.Task==task)return false;
            plan[slot,trainer]=new Visit(store,task);return true;
        }
        public bool Unassign(int trainer,int slot){
            if(trainer<0 || trainer>=Trainers.Count || slot<Slot || slot>=Slots)return false;
            plan[slot,trainer]=null;return true;
        }
        public bool CrossesRiver(int trainer,int slot,int store){
            Area? previous=location[trainer];
            for(int i=Slot;i<slot;i++){
                var assignment=plan[i,trainer];
                if(assignment.HasValue)previous=Shops[assignment.Value.Store].District;
            }
            return previous.HasValue && previous.Value!=Shops[store].District;
        }
        public int WorkUnits(int trainer,int slot,int store,Work task){
            int units=Trainers[trainer].Specialty==task?3:2;
            return units-(CrossesRiver(trainer,slot,store)?1:0);
        }
        public SlotResult Step(){
            if(Finished)return null;
            int[] connection=new int[Shops.Count],practice=new int[Shops.Count];
            for(int t=0;t<Trainers.Count;t++){
                var visit=plan[Slot,t];
                if(!visit.HasValue)continue;
                int shop=visit.Value.Store;
                var task=visit.Value.Task;
                int units=WorkUnits(t,Slot,shop,task);
                if(task==Work.Connect)connection[shop]+=units;
                else{
                    practice[shop]+=units;
                    // The trainee performs one real setup step during a supervised rehearsal.
                    connection[shop]++;
                }
                location[t]=Shops[shop].District;
            }
            var changes=new List<Change>();
            for(int i=0;i<Shops.Count;i++){
                var s=Shops[i];
                if(!s.Available(Slot))continue;
                int oldSetup=s.Setup,oldPractice=s.Practice;
                s.WorkHalfHour(Slot,connection[i],practice[i]);
                changes.Add(new Change(i,s.Setup-oldSetup,s.Practice-oldPractice,s.PaidAt==Slot,
                    s.IndependentAt==Slot,s.End==Slot+1 && !s.Paid));
            }
            Last=new SlotResult(Slot,changes);Slot++;return Last;
        }
        public OpeningRun Restart(bool keepPlan=true){
            var next=new OpeningRun();
            if(keepPlan)Array.Copy(plan,next.plan,plan.Length);
            return next;
        }
        public Draft Snapshot(){
            var saved=new Draft{elapsed=Slot,visits=new int[Slots*Trainers.Count]};
            for(int slot=0;slot<Slots;slot++)for(int trainer=0;trainer<Trainers.Count;trainer++){
                var v=plan[slot,trainer];
                if(v.HasValue)saved.visits[slot*Trainers.Count+trainer]=1+2*v.Value.Store+(int)v.Value.Task;
            }
            return saved;
        }
        public static OpeningRun Restore(Draft saved){
            var run=new OpeningRun();
            if(saved?.visits==null || saved.visits.Length!=Slots*Trainers.Count ||
                saved.elapsed<0 || saved.elapsed>Slots)return run;
            for(int i=0;i<saved.visits.Length;i++){
                int code=saved.visits[i];
                if(code==0)continue;
                if(code<1 || code>run.Shops.Count*2 ||
                    !run.Assign(i%Trainers.Count,i/Trainers.Count,(code-1)/2,(Work)((code-1)%2)))return new OpeningRun();
            }
            // Replaying the completed slots restores travel, paid stores and the actual event
            // history together. A partial write cannot produce a separately invented score.
            for(int slot=0;slot<saved.elapsed;slot++)run.Step();
            return run;
        }
    }
}
