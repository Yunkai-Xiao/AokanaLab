using System;
using System.Collections.Generic;
using UnityEngine;

namespace FirstCheque
{
    // Small looped field sounds: an office clock, the oven fan, a test tap and the night class.
    public sealed class RoomSound : MonoBehaviour
    {
        readonly Dictionary<string,AudioClip> rooms=new Dictionary<string,AudioClip>();
        AudioSource a,b,active;
        bool quiet;
        public void Enter(string room,bool muted)
        {
            if(!a){a=Source();b=Source();}
            quiet=muted;
            if(!rooms.TryGetValue(room,out var clip)){clip=Build(room);rooms.Add(room,clip);}
            if(active&&active.clip==clip)return;
            active=active==a?b:a;active.clip=clip;active.volume=0;active.Play();
        }
        public void Mute(bool value){quiet=value;}
        AudioSource Source(){var s=gameObject.AddComponent<AudioSource>();s.loop=true;s.playOnAwake=false;return s;}
        void Update(){
            if(!active)return;
            Fade(a);Fade(b);
        }
        void Fade(AudioSource s){
            float target=s==active&&!quiet?.28f:0;s.volume=Mathf.MoveTowards(s.volume,target,Time.unscaledDeltaTime*.35f);
            if(s!=active&&s.volume<=0&&s.isPlaying)s.Stop();
        }
        static AudioClip Build(string room){
            const int rate=16000, secs=8;var samples=new float[rate*secs];var rng=new System.Random(249);
            float air=0, slow=0;float tau=2*Mathf.PI;
            for(int i=0;i<samples.Length;i++){
                float t=i/(float)rate,white=(float)rng.NextDouble()*2-1;
                air+=(white-air)*.07f;slow+=(white-slow)*.009f;float sound=slow*.11f;
                if(room=="office"){float beat=t%1;float hz=(int)t%2==0?1180:900;
                    sound+=(Mathf.Sin(tau*hz*beat)*.026f+white*.12f)*Mathf.Exp(-beat*155);}
                else if(room=="night")sound+=air*.19f+Mathf.Sin(t*tau*55)*(.014f+.003f*Mathf.Sin(t*tau/4));
                else if(room=="clear"){float d=(t+.33f)%2;sound+=air*.04f+Mathf.Sin(tau*(690*d+90*d*d))*.09f*Mathf.Exp(-d*24);}
                else{float stroke=Mathf.Max(0,Mathf.Sin(t*tau*2.5f))*Mathf.Max(0,Mathf.Sin(t*tau/2));sound+=air*.13f*stroke;}
                float fade=Mathf.Min(1,Mathf.Min(t,secs-t)*30);samples[i]=sound*fade;
            }
            var clip=AudioClip.Create(room,samples.Length,1,rate,false);clip.SetData(samples,0);return clip;
        }
    }
}
