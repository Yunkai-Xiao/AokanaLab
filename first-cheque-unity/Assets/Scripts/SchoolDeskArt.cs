using UnityEngine;

namespace FirstCheque
{
    public sealed partial class SchoolDesk
    {
        static Color Jacket(int id){
            switch(id){
                case 0:return ColorOf("#517B79");case 1:return ColorOf("#9B6947");case 2:return ColorOf("#78596A");
                case 3:return ColorOf("#7F7244");case 4:return ColorOf("#596E80");default:return ColorOf("#626D52");
            }
        }
        void BuildRoom(){
            var floor=ColorOf("#918975");var wall=ColorOf("#BAAC91");var shadow=ColorOf("#414F4B");
            Box(room,"旧厂房内墙",500,153,89,991,297,6,wall);
            Box(room,"下半截油漆墙裙",500,212,82,990,111,6,ColorOf("#829186"));
            Box(room,"地坪",500,256,72,990,86,7,floor);
            Box(room,"墙裙踢脚线",500,219,65,989,7,5,shadow);
            for(int i=0;i<7;i++)Box(room,"地坪伸缩缝",56+i*149,266,65,2,53,2,ColorOf("#776F61"));
            Box(room,"上课时间吊梁",500,27,49,989,57,10,Green);
            foreach(float x in new[]{243f,622f,849f}){
                float w=x<300?420:192;
                Box(room,"铁链",x-w*.37f,55,49,3,29,4,Metal);
                Box(room,"铁链",x+w*.37f,55,49,3,29,4,Metal);
                Box(room,"挂在梁上的班牌",x,82,35,w,36,6,shadow);
                Box(room,"旧班牌粉笔槽",x,101,32,w-5,4,4,Wood);
            }
            Window(room,190,142,180);Window(room,824,142,205);
            Box(room,"教具货架立柱",337,155,67,5,91,6,Metal);
            Box(room,"教具货架立柱",410,155,67,5,91,6,Metal);
            for(int k=0;k<2;k++){
                Box(room,"旧钢架层板",373,147+k*34,62,81,4,7,Metal);
                for(int j=0;j<2;j++)Carton(room,352+j*35,137+k*34,57,28,17);
            }
            Box(room,"办公室门框",511,174,61,85,142,7,shadow);
            Box(room,"半开的门",507,173,54,65,128,6,ColorOf("#637A6D"));
            Box(room,"铁门磨砂窗",506,150,48,47,49,5,ColorOf("#BAC1A8"));
            Box(room,"门把手",531,190,43,10,4,3,Gold);
            // The Tuesday row shares three packing benches. The two additional shifts
            // have one vacant supervised bench apiece, as stated by the signed roster.
            for(int i=0;i<3;i++)Station(ChairX(SchoolRoster.Day.Tuesday,i),i);
            Station(ChairX(SchoolRoster.Day.Wednesday,0),3);
            Station(ChairX(SchoolRoster.Day.Saturday,0),4);
            Box(room,"教务前台",500,497,32,990,313,15,Wood);
            Box(room,"前台台沿",500,351,21,990,10,9,ColorOf("#A18562"));
            Box(room,"桌面接缝",468,461,20,3,204,3,ColorOf("#6E5745"));
            for(int i=0;i<3;i++)Box(room,"木台板纹路",161+289*i,559,16,73+i*13,2,2,ColorOf("#735E46"));
        }
        void Window(Transform p,float x,float y,float w){
            var frame=ColorOf("#5E726E");
            Box(p,"金属窗框",x,y,67,w,64,6,frame);
            for(int i=0;i<3;i++){
                float cx=x+(i-1)*w*.31f;
                Box(p,"厂房窗玻璃",cx,y,61,w*.285f,52,3,ColorOf(i==1?"#9CAEA8":"#8F9F96"));
                Box(p,"窗外屋脊",cx,y+16,58,w*.275f,8+i*3,3,ColorOf("#7B8883"));
            }
            Box(p,"窗台",x,y+34,54,w+9,5,10,ColorOf("#8C8B77"));
        }
        void Carton(Transform p,float x,float y,float z,float w,float h){
            Box(p,"封箱纸盒",x,y,z,w,h,9,ColorOf("#AB865F"));
            Box(p,"封箱带",x+2,y,z-5,w*.19f,h,2,ColorOf("#C2A374"));
            Box(p,"码单",x-w*.23f,y+2,z-6,w*.23f,h*.37f,2,ColorOf("#CFC4A3"));
        }
        void Station(float x,int type){
            var steel=ColorOf("#5D706C");var top=ColorOf("#A78C66");
            var p=Node(room,"实操工位",x,194,29);
            Box(p,"操作台左脚",-48,33,3,6,52,7,steel);
            Box(p,"操作台右脚",48,33,3,6,52,7,steel);
            Box(p,"底部联梁",0,47,2,97,4,6,steel);
            Box(p,"台面",0,4,-1,116,10,14,top);
            Box(p,"前边防撞条",0,11,-8,116,5,4,ColorOf("#665744"));
            var stool=Node(p,"实操椅",0,30,-14);
            Box(stool,"椅脚",-14,19,5,4,24,7,steel);Box(stool,"椅脚",14,19,5,4,24,7,steel);
            Box(stool,"椅座",0,5,0,43,9,11,ColorOf("#986B48"));
            Box(stool,"椅背支架",-15,-8,5,4,22,5,steel);Box(stool,"椅背支架",15,-8,5,4,22,5,steel);
            Box(stool,"木椅背",0,-15,1,42,13,5,ColorOf("#A98157"));
            if(type==0 || type==3){
                Box(p,"计量秤",-28,-7,-4,37,8,12,steel);
                Box(p,"秤头立杆",-41,-23,-1,4,26,6,Metal);
                Box(p,"秤头",-40,-37,-3,24,12,5,ColorOf("#374E49"));
                Box(p,"秤盘",-26,-13,-6,30,4,10,ColorOf("#B4B4A1"));
            }else if(type==1 || type==4){
                Carton(p,-26,-12,-5,35,21);
                Box(p,"扫码器底座",38,-5,-2,18,6,8,steel);
                Box(p,"手持扫码柄",38,-16,-5,6,17,7,Ink).localRotation=Quaternion.Euler(0,0,-20);
                Box(p,"扫码头",42,-24,-5,19,9,7,Ink);
            }else{
                Box(p,"分拣筐",-30,-12,-5,41,20,11,ColorOf("#667F73"));
                for(int j=0;j<3;j++)Box(p,"透气格",-42+j*12,-11,-12,6,4,2,shadowColor);
                Orb(p,"标签纸卷",36,-10,-4,18,15,9,Paper);
            }
            Box(p,"工位台前名牌底座",0,53,-7,106,27,5,Paper);
        }
        static readonly Color shadowColor=ColorOf("#455B53");
        void Footer(){Box(props,"前台下沿",500,611,-2,991,80,8,Green);}
        void Hat(Transform p,float x,float y,bool booked){
            var h=Node(p,"仓库领班的安全帽",x,y,-14);
            var tint=booked?Gold:ColorOf("#9B8C6A");
            Orb(h,"帽壳",0,-2,0,48,26,14,tint);
            Box(h,"帽檐",2,8,-4,57,6,8,tint);
            Box(h,"加强筋",0,-7,-7,4,12,4,ColorOf("#C3A66D"));
            if(booked)Box(h,"已领的位号夹",18,6,-10,11,11,2,Paper);
        }
        void Phone(Transform p,float x,float y){
            var g=Node(p,"前台电话",x,y,-12);
            Box(g,"电话机身",0,3,0,65,38,8,Metal);
            Box(g,"听筒",0,-12,-6,59,8,8,Ink);
            Orb(g,"听筒两端",-24,-10,-9,14,15,10,Ink);Orb(g,"听筒两端",24,-10,-9,14,15,10,Ink);
            for(int i=0;i<6;i++)Box(g,"拨号键",-10+(i%3)*10,4+(i/3)*7,-7,6,4,2,Paper);
        }
    }
}
