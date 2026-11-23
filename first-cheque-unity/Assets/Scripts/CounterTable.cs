using System;
using System.Collections;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        void CounterTable()
        {
            Prepare("office","counter",C.id);
            var first=Array.Find(C.commitments,p=>p.id==D.nightOfferPromise);
            var slip=Paper("退回的报价",new Vector3(.02f,1.293f,.10f),2.08f,1.14f,"");
            Physical.Shape(slip,"复写纸边",PrimitiveType.Cube,new Vector3(.017f,-.015f,-.016f),
                new Vector3(2.08f,.015f,1.14f),Hex("#AD9974"));
            Physical.Shape(slip,"票据横线",PrimitiveType.Cube,new Vector3(0,.013f,.18f),
                new Vector3(1.83f,.006f,.014f),Moss);
            Print(slip,"夜航　投资报价存根",0,.36f,.158f);
            Print(slip,Money(D.nightOfferAmount)+"元　换 "+D.nightOfferEquity+"%",0,.01f,.206f);
            Print(slip,first?.label??"",0,-.29f,.157f);
            var pencil=Item("reviseNight","pen",D.nightNegotiation==2?"继续改最后一张报价":"拿笔再谈（1天）",
                1.55f,-.30f,ReviseNight,1.72f);
            pencil.transform.localRotation=Quaternion.Euler(0,-18,0);
            Item("leaveNight","envelope","收回报价", -1.63f,-.18f,LeaveNight,1.48f);
            Say(C.founder,D.reason);
            StartCoroutine(ReturnOffer(slip));
        }

        IEnumerator ReturnOffer(Transform slip)
        {
            var rest=slip.localPosition;
            var from=rest+new Vector3(-.13f,0,.51f);
            for(float time=0;time<.48f;time+=Time.unscaledDeltaTime){
                if(!slip)yield break;
                float progress=Mathf.SmoothStep(0,1,time/.48f);
                slip.localPosition=Vector3.Lerp(from,rest,progress);
                slip.localRotation=Quaternion.Euler(0,Mathf.Lerp(-7,2,progress),0);
                yield return null;
            }
            if(slip)slip.localPosition=rest;
        }
    }
}
