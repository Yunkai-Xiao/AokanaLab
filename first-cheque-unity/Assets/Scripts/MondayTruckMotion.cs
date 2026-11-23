using System.Collections;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        IEnumerator ChangeTruck(Transform scene,Transform leaving,Transform replacement){
            Vector3 home=leaving.localPosition;
            Vector3 drive=Vector3.right*5.0f;
            if(replacement)replacement.localPosition=drive;
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/.94f){
                if(!scene || !scene.gameObject.activeInHierarchy || !leaving)yield break;
                float outwards=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.61f));
                leaving.localPosition=home+drive*outwards;
                if(replacement){
                    float inbound=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.54f,1,t));
                    replacement.localPosition=drive*(1-inbound);
                }
                yield return null;
            }
            if(replacement)replacement.localPosition=Vector3.zero;
            if(leaving){leaving.gameObject.SetActive(false);Destroy(leaving.gameObject);}
        }
    }
}
