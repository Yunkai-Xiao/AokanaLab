using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Job=FirstCheque.PlacementRun.Job;

namespace FirstCheque
{
    public partial class FloorGame
    {
        RoomCast dockMaster;
        Transform dockLamp;
        void DockStaff(bool atStation){
            if(yardRun.Tang){
                var teacher=RoomCast.Person(yardScene,"class",new Vector3(-2.29f,.05f,1.09f),14);
                teacher.transform.localScale=Vector3.one*.91f;
                StaffHit(teacher,"yardTeacher","唐蕙",()=>{
                    teacher.React(true);
                    Say("唐蕙","我带着签到联。学员得亲手交单，师傅才会给他发试岗证。第一次交错，我会开口请师傅再给他一次机会。");
                });
            }
            bool evening=atStation && yardRun.Station==Job.Evening;
            dockMaster=RoomCast.Student(yardScene,evening?4:3,"当班师傅",new Vector3(2.49f,.12f,1.28f),0);
            dockMaster.transform.localRotation=Quaternion.Euler(0,-13,0);
            RoomCast.EmptySeat(yardScene,dockMaster.transform.localPosition);
            string title=atStation?(evening?"退仓师傅":"日配师傅"):"值班师傅";
            StaffHit(dockMaster,"yardMaster",title,()=>{
                dockMaster.React(true);
                if(atStation)Say(title,yardRun.Order(yardRun.Station));
                else Say(title,"下周一开两席。日配库上午九点到一点收手套，退货仓傍晚六点到九点核退件。先点月台牌听两家的订单，再问学员愿不愿意来。");
            });
            var at=new Vector3(2.88f,1.28f,1.27f);
            var light=CastShape.Anchor(yardScene,"月台放行灯",at);
            Chunk(light,"灯柱",0,-.55f,0,.048f,1.1f,.048f,0x4F675D);
            dockLamp=CastShape.Ball(light,"待过台",Vector3.zero,new Vector3(.15f,.18f,.15f),0xB9A16D);
        }
        void StaffHit(RoomCast actor,string key,string name,Action speak){
            var b=actor.gameObject.AddComponent<BoxCollider>();
            b.center=new Vector3(0,1.44f,.015f);b.size=new Vector3(.68f,1.0f,.49f);
            Physical.Hit(actor.gameObject,key,name,speak);
            YardTag(actor.transform,name,0,1.16f,-.34f,.78f,.21f);
        }
        void ShowHandover(int person,Job job,bool fromStudent){
            var scene=yardScene;var slip=yardRun.Slips[(int)job];
            bool accepted=slip.learnerSigned;
            var pupil=scene.GetComponentsInChildren<RoomCast>().FirstOrDefault(r=>r.name==PlacementRun.Names[person]);
            if(!pupil || !dockMaster)return;
            pupil.React(accepted);dockMaster.React(accepted);
            ShiftSound((int)job,!accepted);
            var receipt=CastShape.Anchor(scene,fromStudent?"学员交给师傅的工单":"投资人代扫的工单",Vector3.zero);
            Chunk(receipt,"单据背板",0,0,0,.56f,.022f,.37f,0x755A3F);
            Chunk(receipt,"交接联",0,.018f,0,.52f,.018f,.34f,0xF1DDB1);
            Chunk(receipt,"单号",-.13f,.030f,.075f,.18f,.004f,.024f,0x5D6860);
            for(int i=0;i<3;i++)Chunk(receipt,"签收行",0,.031f,-.012f-i*.045f,.34f,.004f,.009f,0x968E77);
            var reflected=CastShape.Anchor(scene,accepted?"日期章":"退件章",Vector3.zero);
            Chunk(reflected,"印章铜座",0,0,0,.145f,.043f,.115f,0x8B7350);
            CastShape.Ball(reflected,"木印柄",new Vector3(0,.076f,0),new Vector3(.092f,.12f,.092f),0x6E4333);
            var lightAt=dockLamp.localPosition;var body=dockLamp.parent;
            dockLamp.gameObject.SetActive(false);
            CastShape.Ball(body,accepted?"放行绿灯":"退件红灯",lightAt,new Vector3(.17f,.20f,.17f),accepted?0x5CB979u:0xDC6649u);
            var from=fromStudent?pupil.ToolGrip.position:scene.TransformPoint(new Vector3(2.16f,1.16f,-1.27f));
            StartCoroutine(PassPaper(scene,receipt,reflected,from,dockMaster.ToolGrip.position,accepted));
        }
        IEnumerator PassPaper(Transform scene,Transform paper,Transform stamp,Vector3 start,Vector3 end,bool accepted){
            for(float t=0;t<1;t+=Time.unscaledDeltaTime/1.12f){
                if(!scene || !paper || !stamp || !scene.gameObject.activeInHierarchy)yield break;
                float move=Mathf.SmoothStep(0,1,Mathf.Clamp01(t/.46f));
                if(!accepted && t>.77f)move=1-Mathf.SmoothStep(0,1,(t-.77f)/.23f);
                paper.position=Vector3.Lerp(start,end,move)+Vector3.up*(.06f+.15f*Mathf.Sin(move*Mathf.PI));
                paper.rotation=Quaternion.Euler(-16,0,-5+move*7);
                float press=Mathf.Clamp01(1-Mathf.Abs(t-.63f)/.14f);
                stamp.position=end+new Vector3(0,.31f-press*.21f,0);
                yield return null;
            }
            if(!scene || !scene.gameObject.activeInHierarchy)yield break;
            var ink=CastShape.Anchor(paper,"签收印记",new Vector3(.10f,.039f,-.03f));
            Chunk(ink,"印文",0,0,0,.12f,.006f,.07f,accepted?0x527354u:0x9B4D41u);
            stamp.gameObject.SetActive(false);
        }
    }
}
