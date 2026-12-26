using LastLift;
using UnityEngine;
using System;
using System.Linq;

public partial class LastLiftGame {
    const int Night=0x081321,Gold=0xffbf57,Ice=0x74eff5,White=0xf7f5ef,Red=0xff673e,Soft=0xb4c7d3;
    readonly Rect[] cards=new Rect[8];
    readonly float[] levels={0,-29,29,-58,58,-87,87};
    GUIStyle text;
    Font cn;
    Texture2D shade;
    void SetupUI(){
        cn=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","Microsoft YaHei UI","SimHei","Arial"},26);
        shade=new Texture2D(256,1,TextureFormat.RGBA32,false);
        for(int i=0;i<256;i++)shade.SetPixel(i,0,new Color(.015f,.036f,.062f,.98f-Mathf.SmoothStep(0,.98f,i/255f)));
        shade.Apply();shade.wrapMode=TextureWrapMode.Clamp;
    }
    void Box(float x,float y,float w,float h,int col,float alpha=1){
        Color c=Tailor.Tint(col);c.a=alpha;GUI.color=c;
        GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Line(Vector2 a,Vector2 b,int col,float width=2,float alpha=1){
        var save=GUI.matrix;
        GUIUtility.RotateAroundPivot(Mathf.Atan2(b.y-a.y,b.x-a.x)*Mathf.Rad2Deg,a);
        Box(a.x,a.y-width*.5f,(b-a).magnitude,width,col,alpha);GUI.matrix=save;
    }
    void T(string label,float x,float y,float w,float h,int size,int col=White,int a=0,bool bold=true){
        text.alignment=a==0?TextAnchor.MiddleLeft:a==1?TextAnchor.MiddleCenter:TextAnchor.MiddleRight;
        text.fontSize=size;text.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;text.normal.textColor=Tailor.Tint(col);
        GUI.Label(new Rect(x,y,w,h),label,text);
    }
    bool Btn(string label,float x,float y,float w,float h,bool hot=false){
        Rect r=new Rect(x,y,w,h);bool hover=r.Contains(Event.current.mousePosition);
        Box(x,y,w,h,hot?(hover?0xffdc89:Gold):hover?0x314659:Night,.97f);
        if(!hot)Box(x,y,w,1,White,.33f);
        T(label,x,y,w,h,hot?23:17,hot?Night:White,1);
        if(hover&&Event.current.type==EventType.MouseDown&&Event.current.button==0){
            Sound(0);Event.current.Use();return true;
        }
        return false;
    }
    Vector2 At(V v){
        Vector3 p=office.Lens.WorldToViewportPoint(Tailor.W(v));
        return new Vector2(p.x*1440,(1-p.y)*810);
    }
    void OnGUI(){
        if(office==null||m==null)return;
        Hud();

    }
    void Hud(){
        if(text==null)text=new GUIStyle{font=cn,wordWrap=false,richText=false};
        var mat=GUI.matrix;float s=Mathf.Min(Screen.width/1440f,Screen.height/810f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1440*s)/2,(Screen.height-810*s)/2),Quaternion.identity,new Vector3(s,s,1));
        GUI.BeginGroup(new Rect(0,0,1440,810));
        if(paused||manual)Help();
        else if(mode==ScreenMode.Title)Menu();
        else if(mode==ScreenMode.Between||mode==ScreenMode.Final)Results();
        else PlayHud();
        if(demo){Box(1147,736,280,48,Night,.95f);T("动作演示  ·  按任意键返回",1147,736,280,48,17,Gold,1);}
        GUI.EndGroup();
        GUI.matrix=mat;
    }
    void Menu(){
        GUI.DrawTexture(new Rect(0,0,890,810),shade);
        for(int i=0;i<3;i++)Line(new Vector2(65+i*12,63),new Vector2(77+i*12,41),i==2?Gold:Ice,6);
        T("A F T E R I M A G E    /    上一局的我",124,32,610,42,17);
        Box(72,213,46,3,Gold);T("4 9 F     /     紧 急 疏 散",136,195,435,36,17,Gold);
        T("最后一班电梯",67,238,725,111,78);
        T("抓住同事，挤进电梯。",75,365,730,46,26);
        T("下一轮，昨天的你也来抢门。",75,412,580,38,22,Ice);
        Box(74,495,441,55,Night,.86f);
        if(Btn("−",74,495,61,55))count=Math.Max(Math.Max(seats.Count,4),count-1);
        if(Btn("+",454,495,61,55))count=Math.Min(8,count+1);
        T(count+" 人场    /    "+seats.Count+" 位玩家",139,495,307,55,21,White,1);
        if(Btn("开 始 抢 位       →",74,563,441,68,true))StartMatch();
        T((seats.Contains(-1)?"F2 移除第二键盘位":"F2 加入第二键盘位")+"    ·    手柄按 A 加入",75,653,670,38,17,White);
        if(seats.Count>1)T(string.Join("    ",seats.Select((k,j)=>"P"+(j+1)+" "+(k==0?"WASD":k<0?"方向键":"手柄"+k))),75,740,1000,35,15,Ice);
        T("空位由电脑补齐     /     5 轮     /     每轮 12 秒",75,694,650,30,16,Soft,0,false);
        if(Btn("操作说明    H",1196,40,180,47))manual=true;
        Box(1055,704,315,55,Night,.85f);Box(1055,704,4,55,Gold);
        T("末班电梯     ·     限乘 "+(count/2)+" 人",1059,704,307,55,18,Gold,1);
    }
    void Help(){
        Box(0,0,1440,810,Night,.79f);
        Box(282,102,876,600,Night);Box(282,102,876,4,Gold);
        T("别让昨天的你堵住门",337,143,774,63,35);
        T("关门时头顶有金色 +1 的人得分。超员时，离后壁金色菱形越近越好。",337,224,802,40,19,Gold);
        T("按住抓取拖人，松手释放。抓着人按推，朝移动方向把人扔出去。",337,284,800,34,19);
        T("助跑推人更容易撞倒对手。跳能挣脱抓取，也能越过地上的人。",337,329,790,34,19);
        T("上一轮的残影会重演动作，能绊人、抓人、推人，不占乘位。",337,374,810,33,19,Ice);
        T("P1     WASD 移动     J 抓     K 推     空格跳     也可用鼠标左右键抓推",337,439,800,35,17);
        T("P2     方向键移动     右 Ctrl 抓     右 Shift 推     / 跳     或小键盘 1 / 2 / 3",337,477,800,35,17);
        T("手柄    左摇杆移动     X 抓     B 推     A 跳            M 音效     Esc 暂停",337,515,800,35,17);
        if(Btn("继续",337,596,361,61,true))manual=paused=false;
        if(Btn("返回主菜单",721,596,376,61))Title();
    }
    void Results(){
        bool end=mode==ScreenMode.Final;
        Box(0,0,1440,810,Night,.49f);
        Box(364,85,712,635,Night,.96f);Box(364,85,712,4,Gold);
        T(end?"下 班 了    /    最 终 排 名":"电 梯 关 门    /    第 0"+m.Round+" 轮",409,114,596,36,17,Gold);
        int best=m.A.Max(p=>p.Score);
        var winners=m.A.Where(p=>end?p.Score==best:p.Won).Select(p=>"P"+(p.Id+1)).ToArray();
        string title=winners.Length==0?"空载发车！":end&&best==0?"全员被困":string.Join("  ",winners)+(end?"   胜出":winners.Length==1?"   +1 分":"   各 +1 分");
        T(title,406,148,633,74,winners.Length>5?27:37);
        T("同事",412,235,224,31,16,Soft);
        T("扔人",629,235,53,31,16,Soft,1);
        T("摔倒",699,235,53,31,16,Soft,1);
        T("被自己坑",769,235,70,31,16,Soft,1);
        T(end?"末轮":"本轮",860,235,78,31,16,Soft,1);
        T("总分",951,235,72,31,16,Soft,1);
        int i=0;
        foreach(var p in m.A.OrderByDescending(p=>p.Score)){
            int y=272+i++*39,col=Tailor.Colours[p.Id];
            Box(409,y,620,36,end?p.Score==best?0x293740:0x162331:p.Won?0x28443f:0x17232f);
            Box(409,y,4,36,col);
            T("P"+(p.Id+1)+"   "+names[p.Id]+(p.Id<seats.Count?"  ·  玩家":""),426,y,227,36,17,col);
            T(p.Throws.ToString(),629,y,53,36,18,White,1);T(p.Falls.ToString(),699,y,53,36,18,White,1);
            T(p.Self.ToString(),769,y,70,36,18,Ice,1);
            if(p.Won)Box(874,y+5,50,26,Gold);
            T(p.Won?"+1":p.Inside?"超员":"门外",860,y,78,36,p.Won?19:15,p.Won?Night:Soft,1);
            T(p.Score.ToString(),951,y,72,36,21,White,1);
        }
        if(Btn(end?"再来一局":"下一轮    →",410,613,368,62,true))Advance();
        if(Btn("主菜单",798,613,230,62))Title();
    }
    float textWidth(string tag){
        text.fontSize=15;text.fontStyle=FontStyle.Bold;
        return text.CalcSize(new GUIContent(tag)).x;
    }
    void PlayHud(){
        bool ready=mode==ScreenMode.Ready;
        float left=(Match.End-m.T)*Match.Step;
        Box(453,14,534,62,Night,.94f);
        T("第 "+m.Round+" / 5 轮",463,12,102,66,17,Soft,1);
        T(left.ToString("0.0"),560,9,118,69,38,left<=3?Red:Gold,1);
        T("限乘 "+m.Capacity+" 人",671,12,102,66,17,Soft,1);
        int n=m.InsideCount;
        Box(782,28,1,34,Soft,.45f);
        T(m.T<Match.Arrive?"还有 "+((Match.Arrive-m.T)/60f).ToString("0.0")+" 秒开门":left<1?"正在关门":n>m.Capacity?"已超载   "+n+" / "+m.Capacity:"已进电梯   "+n+" / "+m.Capacity,787,14,195,62,16,n>m.Capacity?Red:Ice,1);
        if(m.Door>.45f){
            var q=At(new V(0,0,-Match.Mark));
            for(int j=-1;j<=1;j+=2){
                Line(q+new Vector2(j*13,0),q+new Vector2(0,-7),Gold,3);
                Line(q+new Vector2(j*13,0),q+new Vector2(0,7),Gold,3);
            }
        }
        Box(26,14,242,34,Night,.95f);
        T("玩家",39,14,88,34,15,Soft);
        T("总分",128,14,50,34,15,Soft,1);
        T("现在关门",178,14,90,34,15,Gold,1);
        for(int i=0;i<m.A.Length;i++){
            Pawn p=m.A[i];
            int c=Tailor.Colours[i],y=49+i*36;
            Box(26,y,242,34,Night,.88f);Box(26,y,4,34,c);
            T("P"+(i+1)+"   "+names[i],39,y,96,34,16,c);
            T(p.Score.ToString(),128,y,50,34,19,White,1);
            if(p.Projected)Box(198,y+5,50,24,Gold);
            T(p.Projected?"+1":p.Inside?"候补":"—",178,y,90,34,p.Projected?18:15,p.Projected?Night:Soft,1);
        }
        if(n>m.Capacity){
            int y=49+m.A.Length*36;
            Box(26,y,242,38,Night,.95f);
            T("离后壁金色菱形最近的 "+m.Capacity+" 人得分",26,y,242,38,15,Gold,1);
        }
        if(m.Round>1){Box(1179,28,234,36,Night,.9f);T("橙色是玩家上一轮的残影",1179,28,234,36,16,Gold,1);}
        foreach(var e in m.FX){
            float age=(m.T-e.T)/48f;
            Vector2 q=At(e.P);
            if(e.Code>=2&&e.Code!=4&&age<.44f)for(int j=0;j<11;j++){
                float a=j*2.4f;
                Vector2 dir=new Vector2(Mathf.Cos(a),Mathf.Sin(a)*.83f);
                Line(q+dir*(14+age*139),q+dir*(31+age*150),j%2==0?Gold:White,3,1-age*2.1f);
            }
            if(age<.89f&&(e.Code==3||e.Code==7||e.Code==6)){
                string label=e.Code==3?"扔出去！":e.Code==7?"绊倒！":"残影冲击";
                Box(q.x-49,q.y-69-age*64,98,29,Night,.8f);
                T(label,q.x-49,q.y-69-age*64,98,29,16,Gold,1);
            }
        }
        for(int i=0;i<m.A.Length;i++){
            var p=m.A[i];int c=Tailor.Colours[i];
            Vector2 at=At(p.Rig.B[2]+V.Up*.34f),feet=At(p.P.Flat);
            float y=Mathf.Max(92,at.y-27);
            string label=p.Down>0?(p.P.y>.2f?"飞了":"倒地"):p.Target>=0?"抓 P"+(p.Target+1):p.Gripped>0?"被抓":"";
            if(i>=seats.Count)label="";
            if(label.Length>0)label="  "+label;
            string tag="P"+(i+1)+(i==0&&seats.Count==1?" 你":"")+label;
            int badge=p.Projected?36:p.Inside?46:0;
            int wide=Mathf.CeilToInt(textWidth(tag))+18+badge;
            float x=Mathf.Clamp(at.x,wide/2+3,1437-wide/2);
            float baseY=y;
            bool free=false;
            for(int slot=0;slot<7&&!free;slot++){
                for(int slotY=0;slotY<levels.Length;slotY++){
                    float testX=Mathf.Clamp(at.x+((slot+1)/2)*(slot%2==1?1:-1)*56,wide/2+3,1437-wide/2);
                    var box=new Rect(testX-wide/2-2,baseY+levels[slotY]-1,wide+4,28);
                    if(box.y<85||box.yMax>734)continue;
                    bool overlap=false;
                    for(int j=0;j<i;j++)if(cards[j].Overlaps(box))overlap=true;
                    if(overlap)continue;
                    cards[i]=box;x=testX;y=box.y+1;free=true;break;
                }
            }
            if(!free)cards[i]=new Rect(x-wide/2,y,wide,26);
            if(Mathf.Abs(x-at.x)>8||Mathf.Abs(y-baseY)>8)Line(new Vector2(x,y+12),at,c,1.35f,.87f);
            at.x=x;
            Box(at.x-wide/2,y,wide-badge,25,i<seats.Count?c:Night,.95f);
            T(tag,at.x-wide/2,y,wide-badge,25,15,i<seats.Count?Night:c,1);
            if(badge>0){
                float bx=at.x+wide/2-badge;
                Box(bx,y,badge,25,p.Projected?Gold:0x293744);
                T(p.Projected?"+1":"候补",bx,y,badge,25,p.Projected?17:14,p.Projected?Night:White,1);
            }
            if(i<seats.Count){
                Line(new Vector2(at.x-6,y+27),new Vector2(at.x,y+33),c,3);
                Line(new Vector2(at.x+6,y+27),new Vector2(at.x,y+33),c,3);
                for(int j=0;j<28;j++){
                    float a=j*Mathf.PI/14,b=a+Mathf.PI/14;
                    Line(feet+new Vector2(43*Mathf.Cos(a),19*Mathf.Sin(a)),feet+new Vector2(43*Mathf.Cos(b),19*Mathf.Sin(b)),c,2,.95f);
                }
                if(p.Down==0){
                    V f=p.Target>=0&&p.Input.Move.Len>.2f?p.Input.Move.Unit:p.Face;
                    Vector2 point=At(p.P.Flat+f*.69f);
                    Line(At(p.P.Flat+f*.50f+f.Side*.113f),point,White,3);
                    Line(At(p.P.Flat+f*.50f-f.Side*.113f),point,White,3);
                }
                if(p.Cool>0)Box(at.x-wide/2,y+24,wide*(1-p.Cool/55f),3,White);
            }
        }
        Box(303,748,834,47,Night,.91f);
        T(seats.Count>1?"P1    WASD   J 抓   K 推   空格跳          H  查看其他玩家操作          Esc  暂停":"WASD 移动       按住 J 拖人       K 推人       抓住再按 K 扔人       空格 跳 / 挣脱       H 玩法",303,748,834,47,17,White,1);
        if(ready){
            Box(408,288,624,132,Night,.92f);
            T("最后 "+m.Capacity+" 个位置     /     "+Mathf.CeilToInt(timer),410,300,620,59,32,Gold,1);
            T(m.Round==1?"冲向后壁金色菱形，守住头顶的 +1 直到关门":"注意上一轮的你，跳起来躲开残影",410,363,620,37,20,White,1);
        }
    }
}
