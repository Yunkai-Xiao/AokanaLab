using System;
using System.Linq;
using Afterimage;
class Checks {
    static void Check(bool yes,string message){if(!yes)throw new Exception(message);}
    static int[] Repeat(int col){return new[]{col,col,col};}
    static void Rules(){
        var h=new Heist(4,991);
        int[,] forecast=h.Upcoming;
        Check(!h.Legal(new[]{-1,0,0})&&!h.Legal(new[]{1,3,4})&&h.Legal(new[]{4,3,3}),"route legality");
        int[][] play={Repeat(0),Repeat(0),Repeat(2),Repeat(3)};
        h.Lock(play);
        play[0][0]=4;
        Check(h.Current[0][0]==0,"mutable orders");
        h.Reveal();
        Check(h.Points[0]==0&&h.Points[1]==0&&h.Points[2]==h.Loot[0,2],"collision");
        h.Reveal();h.Reveal();h.Next();
        Check(forecast==h.Loot,"forecast");
        int[][] second={Repeat(4),Repeat(1),Repeat(2),Repeat(0)};
        h.Lock(second);h.Reveal();
        Check(h.LiveGain[0]==h.Loot[0,4]&&h.EchoGain[3]==h.Loot[0,3],"echo credit");
        Check(h.EchoGain[2]==0&&h.LiveGain[2]==0,"self collision");
        h.Reveal();h.Reveal();h.Next();
        Check(h.Occupants(0,3,false)==0&&h.Occupants(0,0,false)==1,"expired echo");
        var t=new Session(86){Total=8,Humans=8};t.Start();
        Check(t.Page==Session.Mode.Study,"shared map");t.Key("Return",0);
        for(int i=0;i<8;i++){
            Check(t.Page==Session.Mode.Pass&&t.Game.Current==null&&t.Steps==0,"hidden route");
            t.Key("Return",0);t.Key("1",0);t.Key("9",0);
            Check(t.Steps==1,"skip lanes");
            t.Key("2",0);t.Key("2",0);t.Key("Return",0);
        }
        Check(t.Page==Session.Mode.Reveal,"lock");
        for(int n=4;n<=8;n++)for(int seed=0;seed<100;seed++){
            var g=new Heist(n,seed);var rng=new Random(seed+77);
            for(int r=1;r<=5;r++){
                int[][] routes=new int[n][];
                for(int p=0;p<n;p++)routes[p]=g.Plan(p,rng);
                g.Lock(routes);
                int sum=g.Points.Sum();
                for(int f=0;f<3;f++){
                    for(int x=0;x<g.Width;x++)if(g.Occupants(f,x,true)==1)sum+=g.Loot[f,x];
                    g.Reveal();
                    Check(sum==g.Points.Sum(),"scores");
                }
                if(r<5)g.Next();
            }
        }
        Console.WriteLine("PASS 500 full matches, legality, locking, collision, echo credit + expiry, hotseat");
    }
    static void Compare(int n,int kind){
        int total=0,blank=0,wins=0,all=0,sample=800;
        for(int seed=0;seed<sample;seed++){
            var g=new Heist(n,seed);
            var rand=new Random(seed*17+55);
            var chooser=new Random(seed*9+17);
            var routes=g.Routes().ToArray();
            for(int r=1;r<=5;r++){
                int[][] act=new int[n][];
                for(int i=1;i<n;i++)act[i]=g.Plan(i,rand);
                int[] best=null;double high=-100;
                foreach(var route in routes){
                    double v=chooser.NextDouble();
                    if(kind!=0)for(int f=0;f<3;f++){
                        int x=route[f],value=g.Loot[f,x],past=g.Occupants(f,x,false);
                        if(kind==1||past==0)v+=value;
                        else if(past==1&&g.Past[0][f]==x)v-=value;
                        if(kind==3&&g.Upcoming!=null&&g.Upcoming[f,x]>=6)v+=3;
                    }
                    if(v>high){high=v;best=route;}
                }
                act[0]=best;g.Lock(act);
                for(int j=0;j<3;j++)g.Reveal();
                for(int i=1;i<n;i++){
                    if(g.LiveGain[i]+g.EchoGain[i]==0)blank++;
                    all++;
                }
                if(r<5)g.Next();
            }
            total+=g.Points[0];
            if(g.Points[0]==g.Points.Max())wins++;
        }
        Console.WriteLine("{0} seats | {1} | mean {2:0.00} | first incl ties {3:P1} | bots zero rounds {4:P1}",n,new[]{"random","greedy","echo-aware","forecast"}[kind],(double)total/sample,(double)wins/sample,(double)blank/all);
    }
    static void Main(){
        Rules();
        foreach(int count in new[]{4,8})for(int i=0;i<4;i++)Compare(count,i);
    }
}
