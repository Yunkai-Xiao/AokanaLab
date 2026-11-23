using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        bool NightMeeting=>NightNegotiation.Active(S,C.id);
        void NightDocument(){
            bool buyer=NightNegotiation.BuyerWeek(S);
            var paper=Paper(NightNegotiation.Document(S),new Vector3(1.03f,2.48f,.36f),1.26f,.84f,
                buyer?"采购会入场证\n周三十点　沈禾\n同行股东　＿＿":"续约验收单\n冷柜差额　六份\n店长签字　＿＿");
            paper.localRotation=Quaternion.Euler(-51,-9,0);
            var tint=buyer?new Color(.14f,.38f,.42f):new Color(.58f,.27f,.17f);
            Physical.Shape(paper,"票据边带",PrimitiveType.Cube,new Vector3(-.58f,.012f,0),new Vector3(.065f,.013f,.80f),tint);
            Physical.Shape(paper,buyer?"挂绳扣":"铜夹",PrimitiveType.Cube,new Vector3(0,.02f,.40f),new Vector3(.28f,.035f,.064f),tint);
            Physical.Shape(playerObjects,"桌签底座",PrimitiveType.Cube,new Vector3(1.03f,1.28f,.63f),new Vector3(.80f,.08f,.22f),new Color(.27f,.19f,.13f));
            Physical.Shape(playerObjects,"票夹立杆",PrimitiveType.Cylinder,new Vector3(1.03f,1.85f,.63f),new Vector3(.052f,.56f,.052f),new Color(.37f,.29f,.17f));
        }
        void NightQuestion(){
            Reply("askNight",NightNegotiation.AskLabel(S),()=>{
                var result=Fund.AskNight(S);
                if(!result.ok){Notice(result.message);return;}
                Goto("talk");Say(C.founder,result.message);
            });
        }
        void ReviseNight(){
            bool first=D.nightNegotiation==1;
            var result=Fund.ReviseNight(S);
            if(!result.ok){Notice(result.message);return;}
            if(first){
                book.reply=C.id;book.amount=D.nightOfferAmount;
                book.share=D.nightOfferEquity;book.promise=D.nightOfferPromise;
            }
            Goto("terms");
        }
        void LeaveNight(){
            string id=C.id;
            var result=Fund.Pass(S);
            if(!result.ok){Notice(result.message);return;}
            book.note=result.message;book.reply="";Goto("receipt",id);
        }
    }
}
