using System;
namespace Afterimage {
    public abstract class Canvas {
        public abstract void Image(float x,float y,float w,float h);
        public abstract void Box(float x,float y,float w,float h,int c,float alpha=1);
        public abstract void Line(float x,float y,float u,float v,float width,int c,float alpha=1);
        public abstract void Text(string t,float x,float y,float w,float h,int size,int c,int anchor=0,bool bold=false);
    }
    public sealed partial class Session {
        public enum Mode { Menu, Study, Pass, Plot, Reveal, Report, Final }
        public Mode Page;
        public Heist Game;
        public int Total=4, Humans=1, Seat, Steps;
        public int[] Pick=new int[3];
        public int[][] Orders;
        public string Note="";
        public bool Help;
        public Action<int> Beep;
        readonly Random rand;
        float revealAt, tipUntil;
        public Session(int seed){rand=new Random(seed);}
        public void Start(){
            Game=new Heist(Total,rand.Next());
            Prepare();
        }
        void Prepare(){
            Orders=new int[Total][];
            for(int i=Humans;i<Total;i++)Orders[i]=Game.Plan(i,rand);
            Seat=0;
            BeginSeat();
            if(Humans>1)Page=Mode.Study;
        }
        void BeginSeat(){
            Steps=0;Note="";Pick=new[]{-1,-1,-1};
            Page=Humans>1?Mode.Pass:Mode.Plot;
        }
        public void Next(){
            if(Page!=Mode.Report)return;
            if(Game.Round==Heist.Rounds)Page=Mode.Final;
            else {Game.Next();Prepare();}
        }
        void Sound(int i){if(Beep!=null)Beep(i);}
        public void Tick(float t){
            if(Page!=Mode.Reveal || Help || t<revealAt)return;
            if(Game.Floor==3){Page=Mode.Report;Sound(3);return;}
            Game.Reveal();revealAt=t+1.36f;Sound(2);
        }
        public void Choose(int f,int x,float t){
            if(Page!=Mode.Plot || x<0 || x>=Game.Width || f<0 || f>=3)return;
            if(f>Steps || (f>0 && Math.Abs(x-Pick[f-1])>1)){
                Note=f>Steps?"请先选第 "+(Steps+1)+" 层":"只能直行或向左右移动一格";
                tipUntil=t+2;Sound(0);return;
            }
            Pick[f]=x;Steps=f+1;Note="";Sound(1);
        }
        public void Confirm(float t){
            if(Page!=Mode.Plot || Steps<3 || !Game.Legal(Pick))return;
            Orders[Seat]=(int[])Pick.Clone();Sound(2);
            if(Seat+1<Humans){++Seat;BeginSeat();return;}
            Game.Lock(Orders);
            Page=Mode.Reveal;Seat=0;Steps=0;revealAt=t+.2f;
        }
        public void Key(string k,float t){
            if(k=="H"||k=="Escape"){Help=!Help;return;}
            if(Help)return;
            if(k=="Return"){
                if(Page==Mode.Menu||Page==Mode.Final)Start();
                else if(Page==Mode.Study)Page=Mode.Pass;
                else if(Page==Mode.Pass)Page=Mode.Plot;
                else if(Page==Mode.Plot)Confirm(t);
                else if(Page==Mode.Report)Next();
                return;
            }
            if(Page==Mode.Plot){
                if((k=="Back"||k=="Backspace") && Steps>0)Steps--;
                else if(Steps<3 && k.Length==1 && k[0]>='0' && k[0]<='9')Choose(Steps,k[0]=='0'?9:k[0]-'1',t);
            }
        }
    }
}
