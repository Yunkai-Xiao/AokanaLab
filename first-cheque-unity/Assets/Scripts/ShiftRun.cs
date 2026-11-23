using System;
using System.Collections.Generic;

namespace FirstCheque
{
    // Tenths of a second keep simultaneous arrivals and retries reproducible.
    internal sealed class ShiftRun
    {
        internal const int Orders = 4;
        internal sealed class Ticket
        {
            internal int due, work, total, number;
            internal bool fault, express, reviewed, returned, taught, solo, fixedDeadline;
        }
        internal sealed class Line
        {
            internal readonly Queue<Ticket> waiting = new Queue<Ticket>();
            internal int issued, good, wrong, late;
            internal readonly int[] outcome=new int[Orders];
            internal int Resolved => good + wrong + late;
        }
        internal readonly Line[] lines = { new Line(), new Line() };
        readonly int[] pace;
        readonly bool[] faultProne;
        readonly int[,] schedule = new int[2,Orders], demands=new int[2,Orders];
        internal int clock, freeAt, assisted = -1;
        internal bool finished, trainingAvailable;
        internal int learner=-1, learnsAt=-1;
        internal bool trained;
        readonly int[,] limits=new int[2,Orders];
        internal ShiftRun(int[] minutes, int[] deadlines, bool[] faults,int industry=0,int seed=1,bool coachedShift=false)
        {
            pace = new int[2];
            faultProne = (bool[])faults.Clone();
            for(int i=0;i<2;i++) pace[i]=Math.Max(32,Math.Min(87,51+(minutes[i]-deadlines[i])*4));
            var rng=new Random(seed);
            // Bakery closing time brings late pickups, filter service has more doubtful fittings,
            // and the school has two enrollment cutoffs. The busy station can be either person.
            int[] waves=industry==0?new[]{0,72,127,182}:industry==1?new[]{0,80,145,215}:new[]{0,67,141,201};
            int[] primary=industry==0?new[]{1,2,1,2}:industry==1?new[]{2,1,2,2}:new[]{1,2,2,1};
            for(int n=0;n<Orders;n++){
                int lane=rng.Next(2);
                schedule[lane,n]=waves[n]+(n==0?0:rng.Next(8));
                schedule[1-lane,n]=waves[n]+(n==0?0:10+rng.Next(12));
                demands[lane,n]=primary[n];
                demands[1-lane,n]=n==1 || n==3 || rng.Next(3)==0?3-primary[n]:0;
            }
            if(coachedShift)PlanTraining(seed,waves[2]);
            Arrivals();
        }
        // The roster is shared by the sign, arrivals and retry. A scheduled check is a
        // real service obligation even when the prototype is relatively quick or safe.
        void PlanTraining(int seed,int pair)
        {
            trainingAvailable=true;
            learner=(seed>>1)&1;
            int other=1-learner;
            bool repeats=(seed&1)==0;
            bool earlyPickup=(seed&4)==0?!repeats:repeats;
            schedule[learner,0]=0;demands[learner,0]=2;
            limits[learner,0]=130;
            schedule[other,0]=earlyPickup?8:47;demands[other,0]=1;
            for(int n=1;n<Orders;n++)demands[learner,n]=4;
            if(!repeats)return;
            bool clash=(seed&8)==0;
            schedule[learner,2]=pair;schedule[other,2]=clash?pair:pair+24;
            demands[learner,2]=clash?3:2;
            if(clash)limits[learner,2]=54;
            demands[other,2]=clash?1:4;
            if(clash)limits[other,2]=32;
            demands[learner,3]=2;
        }
        internal int OtherDue => schedule[1-learner,0]+43;
        internal bool LaterClash=>trainingAvailable && demands[learner,2]==3;
        internal int LaterChecks {
            get {
                int count=0;
                for(int n=1;n<Orders;n++)if(demands[learner,n]==2 || demands[learner,n]==3)count++;
                return count;
            }
        }
        void Arrivals()
        {
            for(int i=0;i<2;i++){
                var line=lines[i];
                if(line.issued>=Orders || clock!=schedule[i,line.issued])continue;
                int n=line.issued++;
                int demand=demands[i,n];
                int work=pace[i]+(n==2?8:0);
                line.waiting.Enqueue(new Ticket { number=n,due=clock+(limits[i,n]>0?limits[i,n]:demand==1?43:demand==2?85:96), work=work, total=work,
                    express=demand==1,fixedDeadline=demand==3,
                    fault=demand==2 || demand==3 || demand==0 && faultProne[i] && n!=1 });
            }
        }
        internal void Tick()
        {
            if(finished)return;
            clock++; Arrivals();
            if(learnsAt==clock)trained=true;
            foreach(var line in lines){
                if(line.waiting.Count==0)continue;
                var job=line.waiting.Peek();
                if(trained && line==lines[learner] && job.fault && !job.reviewed && !job.taught){
                    job.reviewed=job.solo=true;job.work=Math.Min(job.work,29);
                }
                if(--job.work<=0){
                    if(job.fault && !job.reviewed && !job.returned){
                        job.returned=true;job.work=34;job.total=34;
                        if(!job.fixedDeadline)job.due=clock+34;
                        continue;
                    }
                    if(job.fault && !job.reviewed){line.wrong++;line.outcome[job.number]=-2;}else{line.good++;line.outcome[job.number]=job.solo?2:1;}
                    line.waiting.Dequeue();
                }else if(clock>=job.due){
                    line.late++;line.outcome[job.number]=-1;line.waiting.Dequeue();
                }
            }
            finished=lines[0].Resolved+lines[1].Resolved==Orders*2;
        }
        internal bool Help(int i,bool review)
        {
            if(finished || i<0 || i>1 || clock<freeAt || lines[i].waiting.Count==0)return false;
            var job=lines[i].waiting.Peek();
            if(job.reviewed || !review && job.returned)return false;
            assisted=i;
            if(review){
                // A checked item still needs to finish. Near the deadline it may be too late.
                job.reviewed=true;
                job.work=job.returned?1:job.fault?Math.Max(16,job.work-19):job.work+32;
                if(job.fixedDeadline)job.work=Math.Max(job.work,40);
                freeAt=clock+40;
            }else{
                job.work=1;freeAt=clock+24;
            }
            return true;
        }
        internal bool CanTeach(int lane){
            if(!trainingAvailable || finished || lane!=learner || assisted>=0 || lines[lane].waiting.Count==0)return false;
            var job=lines[lane].waiting.Peek();
            return job.number==0 && !job.reviewed && !job.returned && job.due-clock>=70;
        }
        internal bool Teach(int lane){
            if(!CanTeach(lane))return false;
            var job=lines[lane].waiting.Peek();
            job.taught=job.reviewed=true;job.work=70; job.total=Math.Max(job.total,70);
            freeAt=learnsAt=clock+70;assisted=lane;
            return true;
        }
        internal int Score {
            get {
                int good=lines[0].good+lines[1].good, wrong=lines[0].wrong+lines[1].wrong;
                return Math.Max(0,Math.Min(100, good*12+(good==8?4:0)-wrong*9));
            }
        }
        internal static void SelfTest()
        {
            var run=new ShiftRun(new[]{16,17},new[]{14,16},new[]{false,true});
            int inspect=run.lines[0].waiting.Peek().express?1:0;
            if(!run.Help(inspect,true)||run.Help(1-inspect,false))throw new Exception("两线不应同时占用人手");
            for(int i=0;i<40;i++)run.Tick();
            if(!run.Help(1-inspect,false))throw new Exception("赶工没有解锁");
            for(int i=0;i<350;i++)run.Tick();
            if(!run.finished || run.lines[0].Resolved!=4 || run.lines[1].Resolved!=4 ||
                run.lines[1].good==0)throw new Exception("排班收尾或复核失败");
            var bad=new ShiftRun(new[]{16,17},new[]{14,16},new[]{true,true},1);
            int flagged=bad.lines[0].waiting.Peek().fault?0:1;
            bad.Help(flagged,false);bad.Tick();
            if(!bad.lines[flagged].waiting.Peek().returned)throw new Exception("带疑问的单据应被退回");
            for(int i=0;i<23;i++)bad.Tick();
            if(!bad.Help(flagged,true))throw new Exception("退单后应能救回");
            bad.Tick();
            if(bad.lines[flagged].good!=1)throw new Exception("补核没有挽回退单");
            var clean=new ShiftRun(new[]{8,6},new[]{14,16},new[]{false,false});
            var slow=new ShiftRun(new[]{21,23},new[]{14,16},new[]{true,true});
            if(clean.lines[0].waiting.Peek().work>=slow.lines[0].waiting.Peek().work)
                throw new Exception("样机工时没有带进现场");
            var coached=new ShiftRun(new[]{16,17},new[]{14,16},new[]{false,true},0,2,true);
            if(clean.CanTeach(0) || coached.LaterChecks!=2 || !coached.LaterClash || coached.OtherDue!=90 ||
                coached.Teach(0) || !coached.Teach(1))throw new Exception("班表或带教对象不符");
            for(int i=0;i<69;i++)coached.Tick();
            if(coached.trained || coached.Help(0,false))throw new Exception("带教尚未结束");
            coached.Tick();
            if(!coached.trained || coached.Teach(1))throw new Exception("同一个工位只能完成一次带教");
            for(int i=0;i<370;i++)coached.Tick();
            if(coached.lines[1].outcome[2]!=2)throw new Exception("员工没有独立完成重复工序");
        }
    }
}
