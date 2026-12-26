using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
namespace Afterimage {
 sealed class Desk : Canvas, IDisposable {
    public Graphics g;
    readonly Image art;
    readonly Dictionary<int,Font> fonts=new Dictionary<int,Font>();
    readonly StringFormat[] formats=new StringFormat[3];
    public Desk(){
        art=System.Drawing.Image.FromStream(Assembly.GetExecutingAssembly().GetManifestResourceStream("Vault"));
        for(int i=0;i<3;i++)formats[i]=new StringFormat{Alignment=(StringAlignment)i,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap};
    }
    public void Dispose(){art.Dispose();foreach(Font f in fonts.Values)f.Dispose();foreach(StringFormat f in formats)f.Dispose();}
    Color Col(int c,float alpha){return Color.FromArgb((int)(255*alpha),Color.FromArgb(c));}
    public override void Image(float x,float y,float w,float h){g.DrawImage(art,x,y,w,h);}
    public override void Box(float x,float y,float w,float h,int c,float alpha){using(var brush=new SolidBrush(Col(c,alpha)))g.FillRectangle(brush,x,y,w,h);}
    public override void Line(float x,float y,float u,float v,float width,int c,float alpha){using(var pen=new Pen(Col(c,alpha),width))g.DrawLine(pen,x,y,u,v);}
    public override void Text(string t,float x,float y,float w,float h,int size,int c,int a,bool bold){
        int key=size*2+(bold?1:0);
        if(!fonts.ContainsKey(key))fonts[key]=new Font("Microsoft YaHei",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel);
        using(var brush=new SolidBrush(Col(c,1)))g.DrawString(t,fonts[key],brush,new RectangleF(x,y,w,h),formats[a]);
    }
    public void Paint(Session s,Graphics target,Size size,float time,float x,float y,bool click){
        g=target;g.Clear(Color.Black);
        float scale=Math.Min(size.Width/1440f,size.Height/810f);
        if(scale<=0)return;
        float ox=(size.Width-1440*scale)/2,oy=(size.Height-810*scale)/2;
        g.TranslateTransform(ox,oy);g.ScaleTransform(scale,scale);
        g.SetClip(new RectangleF(0,0,1440,810));
        g.SmoothingMode=SmoothingMode.AntiAlias;g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        s.Draw(this,time,(x-ox)/scale,(y-oy)/scale,click);
    }
 }
 sealed class Window : Form {
    readonly Desk desk=new Desk();
    readonly Timer timer=new Timer{Interval=33};
    readonly Stopwatch clock=Stopwatch.StartNew();
    readonly Session state=new Session(Environment.TickCount);
    Point mouse=new Point(-1,-1);
    bool click;
    Window(){
        Text="上一局的我    /    AFTERIMAGE    ·    C# 玩法试玩";
        AutoScaleMode=AutoScaleMode.None;
        int w=Math.Min(1440,Math.Min(Screen.PrimaryScreen.WorkingArea.Width-60,(Screen.PrimaryScreen.WorkingArea.Height-80)*16/9));
        ClientSize=new Size(w,w*9/16);MinimumSize=new Size(800,480);
        DoubleBuffered=true;StartPosition=FormStartPosition.CenterScreen;
        MouseMove+=(o,e)=>mouse=e.Location;
        MouseDown+=(o,e)=>{if(e.Button==MouseButtons.Left){click=true;mouse=e.Location;Refresh();}};
        KeyDown+=(o,e)=>{string k=e.KeyCode.ToString();state.Key(k.StartsWith("D")&&k.Length==2?k.Substring(1):k,(float)clock.Elapsed.TotalSeconds);};
        timer.Tick+=(o,e)=>{if(WindowState!=FormWindowState.Minimized)Invalidate();};timer.Start();
        FormClosed+=(o,e)=>{timer.Dispose();desk.Dispose();};
    }
    protected override void OnPaint(PaintEventArgs e){
        float t=(float)clock.Elapsed.TotalSeconds;
        state.Tick(t);desk.Paint(state,e.Graphics,ClientSize,t,mouse.X,mouse.Y,click);click=false;
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [STAThread] static void Main(string[] args){
        SetProcessDPIAware();Application.EnableVisualStyles();
        if(args.Length==1 && args[0]=="--check"){Smoke();return;}
        Application.Run(new Window());
    }
    static void Smoke(){
        using(var desk=new Desk())using(var b=new Bitmap(1440,810)){
            Session s=new Session(817);
            float t=0;
            Action<int,int,string> draw=(x,y,file)=>{
                s.Tick(t);
                using(var g=Graphics.FromImage(b))desk.Paint(s,g,b.Size,t,x,y,x>=0);
                if(file!=null)b.Save("Logs/"+file+".png",System.Drawing.Imaging.ImageFormat.Png);
                t+=.1f;
            };
            draw(-1,-1,"Title");draw(210,640,null);
            for(int i=1;i<=5;i++){
                int x=i%2==0?195:350;
                draw(x,194,null);draw(x+155,378,null);
                draw(-1,-1,"Plot"+i);
                draw(x,562,null);draw(1220,720,null);
                for(int f=0;f<4;f++){t+=2;draw(-1,-1,null);}
                if(s.Page!=Session.Mode.Report)throw new Exception("No reveal");
                draw(-1,-1,"Report"+i);draw(1195,720,null);
            }
            if(s.Page!=Session.Mode.Final)throw new Exception("No end");
            draw(-1,-1,"Final");draw(555,712,null);
            if(s.Page!=Session.Mode.Plot||s.Game.Round!=1)throw new Exception("Cannot restart");
            s.Total=8;s.Humans=3;s.Start();
            draw(-1,-1,"Shared");draw(1200,720,null);
            for(int i=0;i<3;i++){
                if(s.Page!=Session.Mode.Pass)throw new Exception("Pass missing");
                draw(-1,-1,"Pass");draw(654,540,null);
                draw(169,194,null);draw(169,378,null);draw(169,562,null);draw(1200,720,null);
            }
            for(int f=0;f<4;f++){t+=2;draw(-1,-1,null);}
            if(s.Page!=Session.Mode.Report)throw new Exception("Multiplayer failed");
            draw(-1,-1,"Eight");
            File.WriteAllText("Logs/Preview.txt","PASS 5 rounds / rematch / 3 humans + 5 bots");
        }
    }
 }
}
