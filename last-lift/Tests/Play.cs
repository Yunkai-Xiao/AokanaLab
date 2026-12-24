using LastLift;
using System;
using System.Linq;
public static class Play {
    static void Check(bool v,string name){if(!v)throw new Exception(name);}
    static Match Pair(out Pad[] k){
       Match m=new Match(4,42);k=new Pad[4];
       m.A[0].P=new V(-1,0,2);m.A[0].Face=new V(1,0,0);m.A[1].P=new V(0,0,2);m.A[1].Face=new V(-1,0,0);
       return m;
    }
    static void Run(Match m,Pad[] k,int n){for(int i=0;i<n;i++)m.Tick(k,4);}
    public static void Main(){try{Tests();}catch(Exception e){Console.WriteLine(e.Message);Environment.ExitCode=1;}}
    static void Tests(){
        Pad[] k;Match m=Pair(out k);
        k[0]=new Pad(0,0,true);Run(m,k,1);
        Check(m.A[0].Target==1,"attach");
        k[0]=new Pad(-1,0,true);Run(m,k,26);
        Console.WriteLine("Drag displacement "+m.A[1].P.x);
        Check(m.A[1].P.x<-.44f,"drag");
        k[0]=new Pad(-1,0,true,true);Run(m,k,7);
        Check(m.A[0].Target<0&&m.A[1].Down>0&&m.A[1].Vel.x< -4,"throw");
        Run(m,k,38);Check(m.A[1].Rig.Limp,"fall");
        Run(m,k,48);Check(!m.A[1].Rig.Limp,"recover");
        m=Pair(out k);k[0]=new Pad(1,0,true);Run(m,k,6);
        k[1]=new Pad(0,0,false,false,true);Run(m,k,1);Check(m.A[0].Target<0,"escape");
        m=Pair(out k);k[0]=new Pad(0,0,false,true);Run(m,k,7);
        Check(m.A[1].Vel.x>3,"shove");
        Run(m,k,713);m.Next();
        m.A[0].P=new V(-.47f,0,2);Run(m,new Pad[4],7);
        Check(m.A[0].Self==1,"own echo");
        m=Pair(out k);k[0]=new Pad(-1,0,false,true);Run(m,k,7);
        Check(m.A[1].Vel.Len<.01f,"rear miss");
        m=Pair(out k);m.A[0].P=new V(0,0,.4f);k[0]=new Pad(0,-1);Run(m,k,180);
        Check(!m.A[0].Inside,"door closed");Run(m,k,200);Check(m.A[0].Inside,"open");
        Check(m.A[0].P.z < -4&&m.A[0].P.z>=-Match.Depth+.294f,"reach back wall");
        k[0]=new Pad(1,0);Run(m,k,60);
        Check(m.A[0].P.x>2.5f&&m.A[0].P.x<Match.HalfCab,"rear corner");
        k[0]=new Pad(0,1);Run(m,k,98);
        Check(!m.A[0].Inside,"return to lobby");
        m=Pair(out k);
        m.A[0].P=new V(0,0,-.65f);m.A[1].P=new V(0,0,-2.1f);m.A[2].P=new V(0,0,-Match.Mark);
        m.Score();Check(!m.A[0].Won&&m.A[1].Won&&m.A[2].Won,"front middle back rows");
        m=Pair(out k);k[0]=new Pad(0,0,true);Run(m,k,5);k[0]=new Pad();Run(m,k,1);
        Check(m.A[0].Target==-1,"release");
        m=Pair(out k);k[1]=new Pad(-1,0,true);Run(m,k,2);k[0]=new Pad(0,0,false,false,true);Run(m,k,2);
        Check(m.A[1].Target<0,"escape earlier seat");
        m=Pair(out k);m.A[0].P=new V(-1.8f,0,2);m.A[0].Vel=new V(4.2f,0,0);
        k[0]=new Pad(1,0,false,true);Run(m,k,7);Check(m.A[1].Down>0,"running push");
        m=Pair(out k);m.A[0].P=new V(0,0,-.8f);m.A[1].P=new V(.81f,0,-.8f);m.A[2].P=new V(-1.5f,0,-.81f);m.Score();
        Check(m.A[0].Won&&m.A[1].Won&&!m.A[2].Won,"overload tie-break");
        m=Pair(out k);m.T=Match.Arrive+80;
        m.A[0].P=new V(-1,0,-Match.Mark);m.A[1].P=new V(1,0,-Match.Mark);m.A[2].P=new V(0,0,-1);
        m.Tick(k,4);
        Check(m.InsideCount==3&&m.A[0].Projected&&m.A[1].Projected&&!m.A[2].Projected,"live overload");
        m.A[2].P=new V(0,0,-Match.Mark);m.Tick(k,4);
        Check(m.A[2].Projected&&m.A[0].Projected&&!m.A[1].Projected,"live swap and equal distance");
        m.A[0].P=new V(-1,0,1);m.Tick(k,4);
        Check(m.InsideCount==2&&!m.A[0].Projected&&m.A[1].Projected&&m.A[2].Projected,"seat opens up");
        Check(m.A.All(p=>p.Score==0&&!p.Won),"no early credit");
        m.T=Match.End-1;m.Tick(k,4);m.Score();
        Check(m.A[1].Score==1&&m.A[2].Score==1&&m.A.Sum(p=>p.Score)==2,"credit just once");
        m.Next();
        Check(m.InsideCount==0&&m.Finish==null&&m.A.All(p=>!p.Projected&&!p.Won)&&m.A.Sum(p=>p.Score)==2,"clear preview and keep scores");
        foreach(int n in new[]{4,5,6,7,8}){
            int wins=0,empty=0,pulls=0,throws=0,falls=0,self=0,trips=0;
            for(int j=0;j<8;j++){
                m=new Match(n,600+j);
                for(int r=1;r<=5;r++){
                    for(int i=0;i<Match.End;i++){
                        m.Tick(null,0);
                        if(i%60==0){
                            var expected=m.A.Where(p=>p.Inside).OrderBy(p=>(p.P.Flat-new V(0,0,-Match.Mark)).Len).Take(n/2).ToArray();
                            Check(m.A.All(p=>p.Projected==expected.Contains(p)),"live seats match distance");
                        }
                        foreach(var p in m.A)foreach(var v in p.Rig.B)
                            if(float.IsNaN(v.Len)||v.Len>14||v.y<-.015f)throw new Exception("invalid pose");
                    }
                    Check(m.Finish.Length<=n/2,"capacity");wins+=m.Finish.Length;
                    Check(m.A.All(p=>p.Projected==p.Won&&p.Won==m.Finish.Contains(p.Id)),"closing preview");
                    if(m.Finish.Length==0)empty++;
                    if(r<5)m.Next();
                }
                foreach(var p in m.A){pulls+=p.Pulls;throws+=p.Throws;falls+=p.Falls;self+=p.Self;trips+=p.Trips;}
            }
            Console.WriteLine("{0}p 40 rounds wins={1} empty={2} grabs={3} throws={4} falls={5} self={6} trips={7}",n,wins,empty,pulls,throws,falls,self,trips);
        }
        Console.WriteLine("PASS");
    }
}
