using System;
namespace LastLift {
// World-space joint positions. The same bones drive the procedural mesh and the replay.
public sealed class Body {
    public readonly V[] B=new V[14];
    readonly V[] prev=new V[14],goal=new V[14];
    public bool Limp;
    int rise;
    static V Bend(V a,V b,V pole,float len){
        V axis=(b-a).Unit;
        V bend=(pole-axis*pole.Dot(axis)).Unit;
        return (a+b)*.5f+bend*(float)Math.Sqrt(Math.Max(.0009f,len*len-(a-b).Dot(a-b)*.25f));
    }
    public void Pose(Pawn p,Pawn target,float tune){
        if(Limp){rise=18;Limp=false;}
        if(rise>0){tune=.105f+(18-rise)*.017f;rise--;}
        V f=p.Face.Unit,s=f.Side,y=V.Up;
        if(f.Len<.2f){f=new V(0,0,1);s=f.Side;}
        float run=Math.Min(1,p.Vel.Flat.Len/4);
        float walk=(float)Math.Sin(p.Phase),lift=(float)Math.Cos(p.Phase);
        float reach=p.Strike>14?-.25f:p.Strike>4?1:0;
        float squat=target!=null&&p.Low?.32f:0;
        float stagger=p.Stagger/16f;
        V hip=p.P+y*(.91f-.065f*run*Math.Abs(walk)-squat);
        V chest=hip+y*(.545f-.075f*stagger)+p.Vel.Flat*.019f+f*(.055f+.1f*reach+.23f*squat);
        if(stagger>0)chest-=p.Vel.Flat*.064f*stagger;
        goal[0]=hip;goal[1]=chest;goal[2]=chest+y*.269f+f*.052f;
        for(int k=0;k<2;k++){
            float side=k*2-1;
            V foot=p.P+s*(.174f*side)+y*.082f;
            foot+=p.Vel.Flat.Unit*(walk*side*.38f*run)+y*(Math.Max(0,lift*side)*.26f*run);
            if(p.P.y>.03f)foot+=f*(side*.25f)+y*(.24f+.08f*side);
            goal[11+k]=foot;
            goal[9+k]=Bend(hip+s*(.116f*side),foot,f+s*(side*.2f),.44f);
            V shoulder=chest+s*(.215f*side)-y*.012f;
            V hand=shoulder+s*(.114f*side)+f*(.205f-walk*side*.28f*run)-y*(.52f-.23f*run);
            if(p.Input.Grab)hand=shoulder+f*.57f-y*.11f;
            if(p.Strike>0)hand=shoulder+f*(.22f+.46f*reach)-y*.046f;
            if(p.P.y>.06f&&target==null&&p.Strike==0)hand=shoulder+s*(side*.44f)+y*.28f;
            if(target!=null){
                V aim=target.P+y*1.36f+s*(side*.14f)-f*.13f;
                if(p.Low){
                    float closest=10;
                    foreach(int j in new[]{11+k,9+k,0,3+k}){
                        float distance=(target.Rig.B[j]-shoulder).Len;
                        if(distance<closest){aim=target.Rig.B[j];closest=distance;}
                    }
                }
                V delta=aim-shoulder;
                hand=shoulder+delta.Unit*Math.Min(.875f,delta.Len);
            }
            goal[3+k]=shoulder;goal[7+k]=hand;
            goal[5+k]=Bend(shoulder,hand,s*(side*.76f)-y*.64f-f*.28f,.337f);
        }
        goal[13]=chest+f*.22f-y*.384f-p.Vel.Flat*.024f+s*(walk*.08f);
        for(int i=0;i<B.Length;i++)B[i]=V.Mix(B[i],goal[i],tune);
    }
    public void Kick(Pawn p){
        Limp=true;
        for(int i=0;i<B.Length;i++){
            V v=p.Vel+p.Impact*((B[i].y-p.P.y-1)*.74f)+V.Up*(i==7||i==8?2:0);
            prev[i]=B[i]-v*Match.Step;
        }
    }
    void Link(int i,int j,float rest,float strength=1){
        V d=B[j]-B[i];
        V push=d*((1-rest/Math.Max(.0001f,d.Len))*.5f*strength);
        B[i]+=push;B[j]-=push;
    }
    public void Flail(Pawn p,float open){
        for(int i=0;i<B.Length;i++){
            V v=(B[i]-prev[i])*.986f;prev[i]=B[i];
            B[i]+=v-V.Up*(17*Match.Step*Match.Step);
        }
        // Distance constraints retain limb lengths. The pelvis follows the physical body,
        // leaving the head, tie and extremities free to swing, skid and hit the floor.
        for(int k=0;k<7;k++){
            B[0]=V.Mix(B[0],p.P+V.Up*.19f,.19f);
            Link(0,1,.548f);Link(1,2,.278f);Link(0,2,.81f,.5f);Link(3,4,.431f);
            Link(1,13,.42f);
            for(int j=0;j<2;j++){
                Link(1,3+j,.216f);Link(0,3+j,.59f);Link(2,3+j,.35f);
                Link(3+j,5+j,.33f);Link(5+j,7+j,.32f);
                Link(0,9+j,.451f);Link(9+j,11+j,.431f);
                if((B[11+j]-B[0]).Len<.50f)Link(0,11+j,.50f);
                if((B[11+j]-B[1]).Len<.79f)Link(1,11+j,.79f);
            }
            if((B[9]-B[10]).Len<.21f)Link(9,10,.21f);
            for(int i=0;i<B.Length;i++){
                float floor=i<3?.178f:.077f;
                if(B[i].y<floor){
                    B[i].y=floor;
                    prev[i]=V.Mix(prev[i],B[i],.16f);
                }
                V v0=new V();
                Match.Bounds(ref B[i],ref v0,open,.055f);
            }
        }
    }
}
}
