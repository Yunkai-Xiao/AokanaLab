using System;
using System.Collections.Generic;

namespace Afterimage {
    // The public state of the vault. Secret orders are kept outside of this class.
    public sealed class Heist {
        public const int Floors = 3, Rounds = 5;
        public readonly int Count, Width;
        public int[,] Loot, Upcoming;
        public readonly int[] Points;
        public int Round { get; private set; }
        public int[][] Past { get; private set; }
        public int[][] Current { get; private set; }
        public int[] LiveGain, EchoGain;
        public int Floor { get; private set; }
        readonly Random rand;

        public Heist(int count,int seed) {
            if(count<4 || count>8)throw new ArgumentOutOfRangeException("count");
            Count=count; Width=count+2; rand=new Random(seed);
            Upcoming=Layout();
            Points=new int[count]; LiveGain=new int[count]; EchoGain=new int[count];
            Next();
        }
        public void Next() {
            if(Round>=Rounds || (Round>0 && Floor!=Floors))throw new InvalidOperationException();
            Past=Current; Current=null; ++Round; Floor=0;
            Array.Clear(LiveGain,0,Count); Array.Clear(EchoGain,0,Count);
            Loot=Upcoming;Upcoming=Round<Rounds?Layout():null;
        }
        int[,] Layout(){
            var grid=new int[Floors,Width];
            // A conspicuous jackpot per floor. An exit is not always reachable from the richest entrance.
            for(int f=0;f<Floors;f++){
                int big=rand.Next(Width);
                if(f==2) {
                    int first=0;
                    for(int i=0;i<Width;i++)if(grid[0,i]>grid[0,first])first=i;
                    big=first<Width/2?Width-1:0;
                }
                for(int i=0;i<Width;i++)grid[f,i]=i==big?6+f:rand.Next(1,5);
            }
            return grid;
        }
        public bool Legal(int[] route) {
            if(route==null || route.Length!=Floors)return false;
            for(int f=0;f<Floors;f++)
                if(route[f]<0 || route[f]>=Width || (f>0 && Math.Abs(route[f]-route[f-1])>1))return false;
            return true;
        }
        public void Lock(int[][] choices) {
            if(Current!=null || choices.Length!=Count || !Array.TrueForAll(choices,Legal))
                throw new ArgumentException("Incomplete or illegal routes");
            Current=Array.ConvertAll(choices,r=>(int[])r.Clone());
        }
        public int Occupants(int f,int x,bool reveal) {
            int n=0;
            for(int p=0;p<Count;p++) {
                if(Past!=null && Past[p][f]==x)n++;
                if(reveal && Current!=null && Current[p][f]==x)n++;
            }
            return n;
        }
        public void Reveal() {
            if(Current==null || Floor>=Floors)throw new InvalidOperationException();
            int f=Floor++;
            for(int p=0;p<Count;p++) {
                Award(p,Current[p][f],f,LiveGain);
                if(Past!=null)Award(p,Past[p][f],f,EchoGain);
            }
        }
        void Award(int p,int x,int f,int[] gain) {
            if(Occupants(f,x,true)!=1)return;
            gain[p]+=Loot[f,x]; Points[p]+=Loot[f,x];
        }
        public int Leader() {
            int best=0;
            for(int p=1;p<Count;p++)if(Points[p]>Points[best])best=p;
            return best;
        }
        public IEnumerable<int[]> Routes() {
            for(int b=0;b<Width;b++)
            for(int a=Math.Max(0,b-1);a<=Math.Min(Width-1,b+1);a++)
            for(int c=Math.Max(0,b-1);c<=Math.Min(Width-1,b+1);c++)yield return new[]{a,b,c};
        }

        // Nothing here reads the current choices, even for the last computer to lock.
        public int[] Plan(int p,Random rng) {
            double best=double.NegativeInfinity;
            int[] chosen=null;
            int leader=Leader();
            double[,] interest=new double[Floors,Width];
            for(int f=0;f<Floors;f++)for(int x=0;x<Width;x++) {
                int n=Occupants(f,x,false);
                double value=Loot[f,x];
                if(n>0){
                    value=0;
                    if(Past[p][f]==x && n==1)value=-Loot[f,x];
                    else if(n==1 && Past[leader][f]==x && leader!=p && Points[leader]>Points[p])
                        value=Loot[f,x]*(Round==Rounds?.88:.38);
                }else if(value>=6 && p%3!=1)value*=.48;
                interest[f,x]=value+rng.NextDouble()*(11+Count);
            }
            foreach(int[] r in Routes()){
                double utility=rng.NextDouble();
                for(int f=0;f<Floors;f++)utility+=interest[f,r[f]]+
                    (Upcoming!=null&&Upcoming[f,r[f]]>=6&&p%2==0?1.35:0);
                if(utility>best){best=utility;chosen=r;}
            }
            return chosen;
        }
    }
}
