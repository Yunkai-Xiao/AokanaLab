using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;
using LastLift;

public partial class LastLiftGame : MonoBehaviour {
    enum ScreenMode { Title, Ready, Play, Between, Final }
    ScreenMode mode;
    Match m;
    Office office;
    float timer,shake,debt;
    int count=4;
    readonly List<int> seats=new List<int>{0};
    readonly Pad[] orders=new Pad[8];
    bool paused,manual,muted,autoTest,demo;
    int frames,stage,lastTick,seed=175;
    float seconds;
    string output;
    AudioSource speaker;
    AudioClip[] sounds=new AudioClip[9];
    static readonly string[] names={"阿程","小夏","阿杰","主任","小高","总监","老吴","夏姐"};
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Load(){
        if(FindAnyObjectByType<LastLiftGame>()!=null)return;
        var go=Camera.main!=null?Camera.main.gameObject:new GameObject("Lobby",typeof(Camera),typeof(AudioListener));
        go.AddComponent<LastLiftGame>();
    }
    void Awake(){
        Application.targetFrameRate=60;QualitySettings.vSyncCount=0;
        Application.runInBackground=true;
        string[] args=Environment.GetCommandLineArgs();
        int at=Array.IndexOf(args,"-liftCheck");
        if(at>=0&&at+1<args.Length){output=args[at+1];autoTest=true;Directory.CreateDirectory(output);}
        demo=autoTest&&Array.IndexOf(args,"-demo")>=0;
        SetupUI();SetupAudio();
        office=new Office(GetComponent<Camera>());
        Title();
    }
    void SetupAudio(){
        speaker=gameObject.AddComponent<AudioSource>();
        var rng=new System.Random(86);
        for(int k=0;k<9;k++){
            int count=k>=5&&k!=6&&k!=7?36000:11400;
            float[] data=new float[count];
            float freq=new[]{420,220,120,94,280,1015,195,86,760}[k];
            for(int j=0;j<count;j++){
                float t=j/44100f;
                bool bell=k==5||k==8;
                float noise=(float)(rng.NextDouble()-.5);
                float f=bell?freq:freq/(1+t*5);
                float amp=Mathf.Exp(-t*(bell?4:22));
                data[j]=(Mathf.Sin(t*f*6.283f)*.28f+(bell?Mathf.Sin(t*f*9.41f)*.115f:noise*.27f))*amp*Mathf.Min(1,t*500);
            }
            sounds[k]=AudioClip.Create("Lift "+k,count,1,44100,false);sounds[k].SetData(data,0);
        }
    }
    void Sound(int k){
        if(k==3||k==2||k==7)shake=1;
        if(!muted&&!autoTest)speaker.PlayOneShot(sounds[k],k==5||k==8?.73f:.41f);
    }
    void Title(){
        paused=manual=false;mode=ScreenMode.Title;
        m=new Match(4,1);
        for(int i=0;i<4;i++){
            var p=m.A[i];
            p.P=new V(new[]{1.93f,3.07f,4.30f,5.22f}[i],0,new[]{2.31f,2.23f,.58f,2.57f}[i]);
            p.Face=new V(i==1?-1:i==0?1:-.56f,0,i<2?.21f:1).Unit;
            if(i==0)p.Target=1;
            if(i==1)p.Input=new Pad(0,0,true);
        }
        foreach(var p in m.A)p.Rig.Pose(p,p.Target<0?null:m.A[p.Target],1);
    }
    void StartMatch(){
        m=new Match(count,autoTest?seed:Environment.TickCount);m.Sound=Sound;
        Ready();
    }
    void Ready(){
        mode=ScreenMode.Ready;timer=autoTest?.45f:2.25f;shake=0;debt=0;manual=paused=false;
        Array.Clear(orders,0,orders.Length);Sound(0);
    }
    void Advance(){
        if(mode==ScreenMode.Title||mode==ScreenMode.Final){StartMatch();return;}
        if(mode==ScreenMode.Between){m.Next();Ready();}
    }
    static float Axis(KeyCode plus,KeyCode minus){return (Input.GetKey(plus)?1:0)-(Input.GetKey(minus)?1:0);}
    static KeyCode Button(int j,int k){return (KeyCode)((int)KeyCode.Joystick1Button0+20*(j-1)+k);}
    static Pad Read(int seat){
        if(seat==0)return new Pad(Axis(KeyCode.D,KeyCode.A),Axis(KeyCode.S,KeyCode.W),
            Input.GetKey(KeyCode.J)||Input.GetMouseButton(0),Input.GetKey(KeyCode.K)||Input.GetMouseButton(1),
            Input.GetKey(KeyCode.Space)||Input.GetKey(KeyCode.L));
        if(seat==-1)return new Pad(Axis(KeyCode.RightArrow,KeyCode.LeftArrow),Axis(KeyCode.DownArrow,KeyCode.UpArrow),
            Input.GetKey(KeyCode.RightControl)||Input.GetKey(KeyCode.Keypad1),Input.GetKey(KeyCode.RightShift)||Input.GetKey(KeyCode.Keypad2),
            Input.GetKey(KeyCode.Slash)||Input.GetKey(KeyCode.Keypad3));
        float x=Input.GetAxisRaw("LiftX"+seat),z=Input.GetAxisRaw("LiftZ"+seat);
        return new Pad(Mathf.Abs(x)<.2f?0:x,Mathf.Abs(z)<.2f?0:z,Input.GetKey(Button(seat,2)),Input.GetKey(Button(seat,1)),Input.GetKey(Button(seat,0)));
    }
    void ToggleSeat(int index){
        if(seats.Contains(index))seats.Remove(index);
        else if(seats.Count<8)seats.Add(index);
        count=Math.Max(count,seats.Count);Sound(0);
    }
    void Update(){
        if(demo&&Input.anyKeyDown){autoTest=demo=false;Title();office.Draw(m,true,0,1);return;}
        if(Input.GetKeyDown(KeyCode.M))muted=!muted;
        if(Input.GetKeyDown(KeyCode.H))manual=!manual;
        if(Input.GetKeyDown(KeyCode.Escape)){
            if(manual)manual=false;
            else if(mode==ScreenMode.Title)Application.Quit();
            else paused=!paused;
        }
        if(autoTest)Automate();
        if(paused||manual)return;
        float dt=Mathf.Min(.12f,Time.unscaledDeltaTime);
        if(autoTest)dt=1f/15;
        if(mode==ScreenMode.Title){
            if(Input.GetKeyDown(KeyCode.F2))ToggleSeat(-1);
            for(int i=1;i<=8;i++)if(Input.GetKeyDown(Button(i,0)))ToggleSeat(i);
            if(Input.GetKeyDown(KeyCode.LeftArrow))count=Math.Max(Math.Max(4,seats.Count),count-1);
            if(Input.GetKeyDown(KeyCode.RightArrow))count=Math.Min(8,count+1);
            foreach(var p in m.A){
                p.Strike=p.Id==2?10:0;
                p.Phase+=dt*2;p.Vel=p.Face*(.21f+.13f*Mathf.Sin(p.Phase));
                p.Rig.Pose(p,p.Target<0?null:m.A[p.Target],.25f);
            }
        }
        if(Input.GetKeyDown(KeyCode.Return))Advance();
        if(mode==ScreenMode.Ready){
            timer-=dt;
            if(timer<=0){mode=ScreenMode.Play;Sound(5);}
        }else if(mode==ScreenMode.Play){
            for(int i=0;i<seats.Count;i++){
                Pad v=Read(seats[i]);
                v.Push|=orders[i].Push;v.Jump|=orders[i].Jump;
                orders[i]=v;
            }
            debt+=!autoTest&&shake>.75f?dt*.51f:dt;
            while(debt>=Match.Step&&m.T<Match.End){
                if(autoTest){
                    var p=m.A[0];
                    if(m.Round==1&&m.T<130){
                        int t=m.T;orders[0]=t<38?new Pad(-1,0):t<65?new Pad(-1,0,true):new Pad(1,0,t<=80,t==66);
                    }
                    else orders[0]=m.Brain(p);
                }
                m.Tick(orders,seats.Count);
                for(int i=0;i<seats.Count;i++){orders[i].Push=false;orders[i].Jump=false;}
                debt-=Match.Step;
            }
            if(m.T>=Match.End){
                mode=m.Round==Match.Rounds?ScreenMode.Final:ScreenMode.Between;
                timer=0;
            }
        }else if(mode==ScreenMode.Between||mode==ScreenMode.Final)timer+=dt;
        shake=Mathf.Max(0,shake-dt*4.8f);
        office.Draw(m,mode==ScreenMode.Title,shake,seats.Count);
    }
    void Snap(string name){
        ScreenCapture.CaptureScreenshot(Path.Combine(output,name+".png"));
        Debug.Log("LIFT SNAP "+name);
    }
    void Automate(){
        frames++;
        if(frames==8)Snap("title");
        if(frames==18){StartMatch();stage=1;}
        if(mode==ScreenMode.Play){
            if(m.Round==1&&m.T>=48&&stage==1){Snap("grab");stage++;}
            if(m.Round==1&&m.T>=89&&stage==2){Snap("throw");stage++;}
            if(m.Round==1&&m.T>=397&&stage==3){Snap("door");stage++;}
            if(m.Round==2&&m.T>=380&&stage==4){Snap("echo");stage++;}
            if(m.Round==4&&m.T>=584&&stage==5){Snap("rush");stage++;}
            seconds+=Time.unscaledDeltaTime;lastTick++;
        }
        if(mode==ScreenMode.Between&&m.Round==1&&timer==0)Snap("round");
        if(mode==ScreenMode.Between&&timer>.24f){if(stage==9)stage=10;Advance();}
        if(mode==ScreenMode.Final&&stage==6){
            Snap("final");stage++;
            Debug.Log("LIFT CHECK score="+m.A[0].Score+" grabs="+m.A[0].Pulls+" throws="+m.A[0].Throws+" falls="+m.A[0].Falls+" fps="+lastTick/seconds);
        }
        if(mode==ScreenMode.Final&&timer>.48f){count=8;StartMatch();stage=8;}
        if(stage==8&&m.T>=377){Snap("eight");stage=9;}
        if(stage==9&&m.T>=Match.End-6){stage=10;}
        if(stage==10&&m.Round==2&&m.T>=416){Snap("full");stage++;}
        if(stage==11&&m.T>=449){
            Debug.Log("LIFT PLAYER PASS");
            if(demo){count=4;autoTest=demo=false;Title();}
            else Application.Quit();
        }
    }
}
