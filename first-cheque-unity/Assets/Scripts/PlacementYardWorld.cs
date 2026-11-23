using UnityEngine;

namespace FirstCheque
{
    internal sealed partial class RoomModel
    {
        internal void FreightYard(){
            Slab(0,-.27f,.15f,9.30f,.46f,7.10f,"#344643",.17f);
            Slab(0,-.035f,.15f,9.17f,.085f,7.0f,"#787e72",.13f);
            for(int i=0;i<7;i++){
                Box(-3.20f+i*1.08f,.014f,-2.20f,.65f,.013f,.075f,"#d3bb79");
                Box(-3.20f+i*1.08f,.014f,1.17f,.65f,.013f,.07f,"#c9be9d");
            }
            // The truck backs onto a raised dock beside a second, shuttered warehouse door.
            Slab(0,.24f,2.59f,8.28f,.48f,1.66f,"#969580");
            Box(0,.39f,1.75f,8.26f,.12f,.12f,"#4c5550");
            for(int i=0;i<12;i++)Box(-3.79f+i*.68f,.4f,1.67f,.28f,.12f,.04f,i%2==0?"#c4a561":"#333d3b");
            Box(.12f,1.85f,3.52f,8.37f,3.64f,.17f,"#798b84");
            for(int i=0;i<36;i++)Box(-3.93f+i*.23f,1.90f,3.42f,.032f,3.58f,.045f,"#647b74");
            for(int n=0;n<2;n++){
                float x=n==0?-1.35f:1.40f;
                Box(x,1.80f,3.37f,2.40f,2.64f,.14f,"#344d49");
                Box(x,1.79f,3.27f,2.21f,2.45f,.10f,n==0?"#81988c":"#797f76");
                for(int h=0;h<17;h++)Box(x,.61f+h*.142f,3.20f,2.20f,.024f,.055f,n==0?"#627970":"#616c63");
                Box(x,3.17f,3.27f,2.47f,.13f,.18f,"#bdad86");
                Box(x,.58f,3.09f,1.95f,.12f,.16f,"#495551");
                for(int side=-1;side<=1;side+=2){
                    Spool(x+side*1.14f,.47f,2.70f,.065f,.58f,"#c8a356");
                    Spool(x+side*1.14f,.82f,2.70f,.068f,.13f,"#4a5450");
                }
            }
            Slab(.15f,3.65f,2.96f,8.58f,.16f,1.33f,"#50645d");
            for(int i=0;i<3;i++){
                float x=-3.5f+i*3.45f;
                Beam(V(x,3.0f,3.38f),V(x,3.52f,2.26f),.075f,.09f,"#455c53");
                Box(x,3.53f,2.64f,.52f,.06f,.17f,"#e7c67b");
            }
            At(-4.03f,0,.55f,0,DeliveryVan);
            At(3.60f,0,1.44f,0,SparePallets);
            for(int i=0;i<3;i++){
                float x=-1.52f+i*1.52f;Box(x,.015f,.20f,.70f,.018f,1.42f,"#8c9080");
            }
        }
        void DeliveryVan(){
            Slab(0,.82f,.05f,1.12f,1.16f,2.0f,"#c2c5aa",.06f);
            Box(0,.46f,-1.22f,1.07f,.48f,.68f,"#4b7268");
            Slab(0,.93f,-1.05f,1.04f,.62f,.67f,"#657f72",.08f);
            Box(0,1.02f,-1.401f,.84f,.31f,.035f,"#425d60");
            Box(0,.58f,-1.574f,.47f,.10f,.03f,"#354945");
            for(int side=-1;side<=1;side+=2){
                Box(side*.39f,.64f,-1.57f,.15f,.095f,.045f,"#d7c494");
                for(int i=0;i<2;i++){
                    var center=V(side*.52f,.29f,i==0?-1.16f:.66f);
                    Lathe(center,Quaternion.Euler(0,0,90),new[]{-.090f,.09f},new[]{.235f,.235f},1,"#35403c",12);
                    Lathe(center+V(side*.105f,0,0),Quaternion.Euler(0,0,90),new[]{-.021f,.021f},new[]{.108f,.108f},1,"#899387",10);
                }
                for(int k=0;k<6;k++)Box(side*.563f,.88f,-.69f+k*.28f,.025f,1.01f,.025f,"#9da798");
                Box(side*.575f,.52f,.06f,.026f,.12f,1.91f,"#a9784a");
            }
        }
        void SparePallets(){
            for(int i=0;i<2;i++){
                float z=i*.99f;
                for(int x=-1;x<=1;x++)Box(x*.36f,.08f,z,.17f,.12f,.82f,"#836847");
                for(int j=0;j<5;j++)Box(0,.17f,z-.35f+j*.17f,.99f,.07f,.13f,"#a98a62");
                for(int k=0;k<3;k++){
                    float x=k==2?0:(k==0?-.23f:.23f),y=k<2?.40f:.77f;
                    Slab(x,y,z,.46f,.37f,.57f,k==1?"#9a7958":"#b29870");
                    Box(x,y+.191f,z,.064f,.012f,.55f,"#ceb68a");
                    Box(x,y,z-.29f,.16f,.11f,.015f,"#d9cfac");
                }
            }
        }
    }
}
