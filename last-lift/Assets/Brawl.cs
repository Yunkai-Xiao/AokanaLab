using System;
using System.Collections.Generic;

namespace LastLift {
public struct V {
    public float x,y,z;
    public V(float x,float y,float z){this.x=x;this.y=y;this.z=z;}
    public static V operator+(V a,V b){return new V(a.x+b.x,a.y+b.y,a.z+b.z);}
    public static V operator-(V a,V b){return new V(a.x-b.x,a.y-b.y,a.z-b.z);}
    public static V operator*(V a,float s){return new V(a.x*s,a.y*s,a.z*s);}
    public static V operator/(V a,float s){return a*(1/s);}
    public float Dot(V a){return x*a.x+y*a.y+z*a.z;}
    public float Len{get{return (float)Math.Sqrt(Dot(this));}}
    public V Unit{get{return this/Math.Max(.0001f,Len);}}
    public V Flat{get{return new V(x,0,z);}}
    public V Side{get{return new V(z,0,-x);}}
    public static V Cross(V a,V b){return new V(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x);}
    public static readonly V Up=new V(0,1,0);
    public static V Mix(V a,V b,float t){return a+(b-a)*t;}
}
public struct Pad {
    public V Move;
    public bool Grab,Push,Jump;
    public Pad(float x,float z,bool grab=false,bool push=false,bool jump=false){
        Move=new V(x,0,z);if(Move.Len>1)Move=Move.Unit;
        Grab=grab;Push=push;Jump=jump;
    }
}
public class Pawn {
    public int Id,Score,Target=-1,Hold,GripLock,Down,Guard,Cool,Strike,JumpLock,Gripped,AI,Stagger;
    public V P,Vel,Face,Drive,Impact;
    public Pad Input,Old;
    public bool Hit,Won,Projected,Throwing,Low;
    public float Phase,Balance;
    public int Falls,Throws,Pulls,Trips,Self;
    public Body Rig=new Body();
    public Pawn(int i){Id=i;}
    public bool Inside{get{return P.z<-.13f&&Math.Abs(P.x)<Match.HalfCab;}}
    public void LetGo(int lockTicks){Target=-1;GripLock=lockTicks;Hold=0;}
}
public struct Echo {
    public V P,Face;public bool Hit,Grab,Low,Down;
    public V[] Bones;
    public Echo(Pawn p){
        P=p.P;Face=p.Face;Hit=p.Hit;Grab=p.Target>=0;Low=p.Low;Down=p.Down>0;Bones=(V[])p.Rig.B.Clone();
    }
}
public struct Flash {
    public int T,Code,Who;public V P;
    public Flash(int t,int n,V p,int who){T=t;Code=n;P=p;Who=who;}
}
public sealed class Match {
    public const int Hz=60, End=720, Rounds=5, Arrive=258;
    public const float HalfCab=3f,Depth=4.65f,Mark=Depth-.66f;
    public const float HallHalfWidth=5.68f,Front=3.85f;
    public const float Step=1f/Hz;
    public int T,Round,Capacity;
    public Pawn[] A;
    public Echo[,] Past,Record;
    public List<Flash> FX=new List<Flash>();
    public Action<int> Sound;
    public int[] EchoHold,EchoVictim;
    public int[] Finish;
    readonly List<Pawn> riders=new List<Pawn>(8);
    public int InsideCount{get{return riders.Count;}}
    readonly Random rand;
    public float Door{get{return Math.Max(0,Math.Min(1,Math.Min((T-Arrive)/38f,(End-T)/40f)));}}
    public Match(int n,int seed){
        if(n<4||n>8)throw new ArgumentOutOfRangeException();
        A=new Pawn[n];for(int i=0;i<n;i++)A[i]=new Pawn(i);
        Capacity=n/2;rand=new Random(seed);Next();
    }
    public void Next(){
        if(Round>=Rounds)return;
        Round++;T=0;Finish=null;riders.Clear();Past=Record;Record=new Echo[End,A.Length];
        FX.Clear();EchoHold=new int[A.Length];EchoVictim=new int[A.Length];
        for(int i=0;i<A.Length;i++){
            Pawn prev=A[i],p=A[i]=new Pawn(i);
            p.Score=prev.Score;p.Falls=prev.Falls;p.Self=prev.Self;p.Throws=prev.Throws;p.Pulls=prev.Pulls;p.Trips=prev.Trips;
            int s=(i+2*(Round-1))%A.Length;
            float dir=s%2==0?-1:1;
            p.P=new V(dir*(s/2%2==0?2.04f:4.39f),0,s<4?2.73f:1.07f);
            p.Face=new V(-dir,0,-.52f).Unit;p.Phase=i;EchoVictim[i]=-1;
            p.Rig.Pose(p,null,1);
        }
    }
    public Echo Ghost(int i){return Past[Math.Max(0,Math.Min(End-1,T-1)),i];}
    void Spark(int kind,V pos,int id){
        FX.Add(new Flash(T,kind,pos,id));
        if(Sound!=null)Sound(kind);
    }
    // Every effect is resolved in world metres. Door leaves pass through the gap
    // from either side; a body must be on one side of the threshold as they close.
    public static void Bounds(ref V pos,ref V vel,float open,float r){
        float side=HallHalfWidth-r;
        if(Math.Abs(pos.x)>side){pos.x=Math.Sign(pos.x)*side;vel.x*=-.32f;}
        if(pos.z>Front-r){pos.z=Front-r;vel.z=-Math.Abs(vel.z)*.22f;}
        if(pos.z< -Depth+r){pos.z=-Depth+r;vel.z=Math.Abs(vel.z)*.30f;}
        if(pos.z<0&&Math.Abs(pos.x)>HalfCab-r){
            if(pos.z>-.23f){pos.z=r;vel.z=Math.Abs(vel.z)*.22f;}
            else {pos.x=Math.Sign(pos.x)*(HalfCab-r);vel.x*=-.25f;}
        }
        if(Math.Abs(pos.z)<r&&Math.Abs(pos.x)+r>open*HalfCab){
            float sign=pos.z<0?-1:1;
            pos.z=sign*r;
            if(sign*vel.z<0)vel.z*=-.26f;
        }
    }
    public Pad Brain(Pawn p){
        if(--p.AI>0)return p.Input;
        p.AI=6+rand.Next(7);
        Pawn near=null;float min=9;
        foreach(Pawn a in A){
            if(a==p)continue;
            float d=(a.P-p.P).Len;
            if(d<min){min=d;near=a;}
        }
        float lane=((p.Id*7+Round*3)%9-4)*.52f;
        float row=(p.Id+Round)%3;
        float finish=Math.Min(1,Math.Max(0,(T-(End-180))/140f));
        V goal=new V(lane*(1-.64f*finish),0,-Mark+row*.92f*(1-finish));
        // Aim through the opening first, then fan out into the car.
        if(!p.Inside)goal=new V(lane*Math.Max(.35f,Door),0,-.62f);
        bool early=T<Arrive-12;
        if(early)goal=new V(lane,0,1+(p.Id%3)*.73f);
        if(early&&near!=null&&min<2.8f&&p.Id%2==1)goal=near.P;
        if(p.Inside&&min<1.34f&&p.P.z< -1.3f&&finish<.65f)goal=near.P;
        V move=(goal-p.P).Flat;
        if(move.Len<.16f)move=new V();
        else move=move.Unit;
        bool grab=false,push=false,jump=false;
        if(p.Target>=0){
            grab=p.Hold<65;
            move=(p.Inside||p.P.z<1)?new V((p.Id%2==0?1:-1)*.42f,0,1):new V(-Math.Sign(p.P.x),0,-1);
            push=p.Hold>20&&rand.Next(3)>0;
        }else if(min<1.24f&&near!=null){
            if(!p.Inside&&near.Inside)grab=rand.NextDouble()<.38;
            else if(p.Cool<=0&&rand.NextDouble()<.24){move=(near.P-p.P).Flat.Unit;push=true;}
            else grab=rand.NextDouble()<.17;
            if(near.Down>0&&T>Arrive){jump=rand.NextDouble()<.6;grab=false;}
        }
        if(p.Gripped>0&&rand.NextDouble()<.18f)jump=true;
        if(!p.Inside&&T>End-130&&!grab)move=(new V(lane,0,-1)-p.P).Flat.Unit;
        if(p.Input.Push)push=false;
        if(p.Input.Jump)jump=false;
        return new Pad(move.x,move.z,grab,push,jump);
    }
    public void Tick(Pad[] pads,int humans){
        if(T>=End)return;
        if((T==Arrive||T==End-54)&&Sound!=null)Sound(5);
        while(FX.Count>0&&T-FX[0].T>48)FX.RemoveAt(0);
        foreach(var p in A){
            p.Old=p.Input;
            p.Input=p.Id<humans?pads[p.Id]:Brain(p);
            p.Hit=false;
            if(p.Down>0)p.Down--;
            if(p.Guard>0)p.Guard--;
            if(p.Cool>0)p.Cool--;
            if(p.GripLock>0)p.GripLock--;
            if(p.JumpLock>0)p.JumpLock--;
            if(p.Stagger>0)p.Stagger--;
            if(p.Strike>0)p.Strike--;
            p.Balance=Math.Max(0,p.Balance-.008f);
            if(p.Down>0)continue;
            var k=p.Input;
            if(k.Move.Len>.14f&&p.Strike<12)p.Face=k.Move.Unit;
            if(k.Jump&&!p.Old.Jump&&p.P.y<=.02f&&p.JumpLock==0){
                p.Vel.y=5.55f;p.JumpLock=45;
                foreach(var o in A)if(o.Target==p.Id)o.LetGo(24);
                Spark(4,p.P,p.Id);
            }
            if(!k.Grab&&p.Target>=0&&p.Strike<12)p.LetGo(9);
            if(k.Grab&&p.Target<0&&p.GripLock==0&&p.Strike==0)Catch(p);
            if(k.Push&&!p.Old.Push&&p.Cool==0){
                p.Drive=p.Vel.Flat;p.Strike=20;p.Cool=55;p.Throwing=p.Target>=0;
                if(p.Throwing&&k.Move.Len<.1f)p.Face=(A[p.Target].P-p.P).Flat.Unit;
            }
        }
        foreach(Pawn p in A){Move(p);p.Gripped=0;}
        foreach(Pawn p in A)if(p.Target>=0)Pull(p);
        foreach(Pawn p in A)if(p.Strike==14&&p.Down==0)Shove(p);
        if(Past!=null)for(int i=0;i<A.Length;i++)Replay(i);
        foreach(Pawn p in A){
            p.P+=p.Vel*Step;
            if(p.P.y<=0){p.P.y=0;if(p.Vel.y<0)p.Vel.y=0;}
        }
        for(int k=0;k<4;k++){
            for(int i=0;i<A.Length;i++)for(int j=i+1;j<A.Length;j++)Contact(A[i],A[j],k==0);
            foreach(var p in A)Bounds(ref p.P,ref p.Vel,Door,.295f);
        }
        foreach(Pawn p in A){
            if(p.Down==0)p.Rig.Pose(p,p.Target<0?null:A[p.Target],p.Rig.Limp?.17f:.55f);
            else p.Rig.Flail(p,Door);
            Record[T,p.Id]=new Echo(p);
        }
        if(++T==End)Score();
        else RefreshSeats();
    }
    void Move(Pawn p){
        if(p.Down>0){
            float loss=p.P.y>0?.993f:.935f;
            p.Vel=p.Vel.Flat*loss+V.Up*(p.Vel.y-16*Step);return;
        }
        float speed=p.Target>=0?3.4f:p.Gripped>0?2.3f:4.35f;
        if(p.Strike>=10)speed*=.45f;
        V run=p.Input.Move*speed;
        float traction=p.Stagger>0?.023f:p.P.y>.04f?.047f:p.Gripped>0?.095f:.174f;
        p.Vel=V.Mix(p.Vel.Flat,run,traction)+V.Up*(p.Vel.y-16*Step);
        p.Phase+=p.Vel.Flat.Len*Step*4.3f;
    }
    void Catch(Pawn p){
        float best=1.21f;
        foreach(Pawn o in A){
            if(o==p||o.JumpLock>27||o.Guard>0&&o.Down==0||Math.Abs(o.P.y-p.P.y)>.71f)continue;
            V d=(o.P-p.P).Flat;
            if(d.Len>best||d.Unit.Dot(p.Face)<-.12f&&p.Input.Move.Len>.1f)continue;
            p.Target=o.Id;best=d.Len;
        }
        if(p.Target<0)return;
        p.Low=A[p.Target].Down>0;p.Pulls++;p.Hold=0;
        Spark(1,p.P+V.Up,p.Id);
    }
    void Pull(Pawn p){
        var o=A[p.Target];
        V d=(o.P-p.P).Flat;
        if(d.Len>1.58f||p.Down>0||++p.Hold>96||Math.Abs(o.P.y-p.P.y)>.85f){
            p.LetGo(34);return;
        }
        o.Gripped++;p.Low=o.Down>0;
        if(p.Strike<12&&d.Len>.02f)p.Face=d.Unit;
        // Damped two-body grip. A sprinting target can drag its captor.
        float pull=(d.Len-.77f)*198+(o.Vel-p.Vel).Dot(d.Unit)*13;
        V f=d.Unit*(Math.Min(70,Math.Max(-8,pull))*Step);
        p.Vel+=f*.67f;o.Vel-=f;
        if(p.Hold>10&&o.Gripped>=2&&d.Len>.97f&&o.Down==0&&o.Guard==0)
            Fall(o,d.Unit*-2,0);
    }
    void Shove(Pawn p){
        p.Hit=true;
        if(p.Target>=0){
            Pawn o=A[p.Target];V d=(o.P-p.P).Flat.Unit;
            V aim=p.Face;
            // Throw over the shoulder when reversing a hold. Keep the victim
            // airborne until the two bodies have cleared one another.
            bool reverse=aim.Dot(d)<-.2f;
            o.P.y=Math.Max(o.P.y,reverse?.74f:.25f);
            o.Stagger=26;
            p.Throws++;p.LetGo(33);
            Fall(o,aim*8.75f,reverse?4.7f:3.8f);
            p.Vel-=aim*1.8f;
            Spark(3,o.P+V.Up,p.Id);return;
        }
        Pawn hit=Find(p.P,p.Face,p.Id,1.49f);
        if(hit==null){p.Vel+=p.Face*1.85f;p.Balance+=.26f;return;}
        float charge=Math.Max(0,p.Drive.Dot(p.Face));
        Knock(hit,p.Face,5.55f+charge*.72f,p.Id,false);
        p.Vel-=p.Face*1.58f;
    }
    Pawn Find(V at,V dir,int except,float radius){
        Pawn best=null;
        foreach(Pawn o in A){
            if(o.Id==except||Math.Abs(at.y-o.P.y)>.76f)continue;
            V d=(o.P-at).Flat;
            if(d.Len<radius&&d.Unit.Dot(dir)>.22f){radius=d.Len;best=o;}
        }
        return best;
    }
    void Knock(Pawn o,V aim,float power,int id,bool echo){
        if(o.Guard>0||o.Down>0)return;
        if(echo&&o.Id==id)o.Self++;
        Spark(echo?6:2,o.P+V.Up,id);
        float risk=o.Balance+power*.115f+(o.P.y>.08f?.42f:0)+(o.Gripped>0?.32f:0)
            +Math.Max(0,o.Vel.Dot(aim)*.091f)+Math.Max(0,o.Face.Dot(aim)*.22f);
        if(risk>=.92f){Fall(o,aim*power,2.24f);return;}
        o.Balance+=.73f;o.Vel=aim*power+V.Up*1.18f;o.Stagger=16;o.Guard=13;
        if(o.Target>=0)o.LetGo(22);
    }
    void Fall(Pawn o,V force,float lift){
        foreach(var holder in A)if(holder.Target==o.Id)holder.LetGo(26);
        o.Impact=force;o.Down=53;o.Stagger=30;o.Guard=110;
        o.Vel=force+V.Up*lift;o.Balance=0;o.Falls++;o.LetGo(28);o.Strike=0;
        o.Rig.Kick(o);
    }
    void Contact(Pawn a,Pawn b,bool first){
        float dy=Math.Abs(a.P.y-b.P.y);
        if(dy>.68f)return;
        V d=(b.P-a.P).Flat;
        float r=(a.Down>0||b.Down>0?.81f:.697f)-dy*.25f;
        float len=d.Len;
        if(len>=r)return;
        V n=len<.001f?new V(1,0,0):d/len;
        V correction=n*((r-len)*.505f);
        a.P-=correction;b.P+=correction;
        if(!first)return;
        float closing=(a.Vel-b.Vel).Dot(n);
        if(closing>0){a.Vel-=n*(closing*.56f);b.Vel+=n*(closing*.56f);}
        if((a.Down>0)!=(b.Down>0)&&closing>4.32f){
            Pawn up=a.Down>0?b:a;
            if(up.Guard==0&&up.Target<0&&up.P.y<.22f){
                up.Trips++;Fall(up,(a.Down>0?n:n*-1)*3.6f,1.7f);
                Spark(7,up.P+V.Up*.6f,up.Id);
            }
        }
    }
    void Replay(int i){
        Echo e=Past[T,i];
        if(e.Hit){
            Pawn target=Find(e.P,e.Face,-1,1.46f);
            if(target!=null)Knock(target,e.Face,6.25f,i,true);
        }
        if(e.Grab&&!e.Down){
            if(T==0||!Past[T-1,i].Grab){
                Pawn o=Find(e.P,e.Face,-1,1.23f);EchoVictim[i]=o==null?-1:o.Id;
                EchoHold[i]=26;
            }
            int id=EchoVictim[i];
            if(id>=0&&EchoHold[i]-->0){
                Pawn o=A[id];V to=(e.P-o.P).Flat;
                if(to.Len>1.6f||o.P.y>.35f||o.Guard>0)EchoVictim[i]=-1;
                else {o.Vel+=to.Unit*(Math.Max(0,to.Len-.69f)*1.4f);o.Gripped++;}
            }
        }
        foreach(Pawn p in A){
            V d=(p.P-e.P).Flat;
            if(d.Len>=.57f||Math.Abs(p.P.y-e.P.y)>.55f||p.Down>0)continue;
            V n=d.Len<.002f?e.Face:d.Unit;
            p.P+=n*((.57f-d.Len)*.21f);
            if(e.Down&&p.Vel.Flat.Len>4.13f&&p.Guard==0&&p.P.y<.12f){
                p.Trips++;if(i==p.Id)p.Self++;
                Fall(p,p.Vel.Flat*.89f,1.2f);Spark(7,p.P+V.Up*.6f,p.Id);
            }
        }
    }
    void RefreshSeats(){
        riders.Clear();
        foreach(var p in A){
            p.Projected=false;
            if(p.Inside)riders.Add(p);
        }
        riders.Sort((a,b)=>{
            int order=Distance(a).CompareTo(Distance(b));
            return order!=0?order:a.Id.CompareTo(b.Id);
        });
        for(int k=0;k<Math.Min(Capacity,riders.Count);k++)riders[k].Projected=true;
    }
    public void Score(){
        if(Finish!=null)return;
        RefreshSeats();
        Finish=new int[Math.Min(Capacity,riders.Count)];
        for(int k=0;k<Finish.Length;k++){Pawn p=riders[k];p.Won=true;p.Score++;Finish[k]=p.Id;}
        if(Sound!=null)Sound(8);
    }
    static float Distance(Pawn p){return (p.P-new V(0,0,-Mark)).Flat.Len;}
}
}
