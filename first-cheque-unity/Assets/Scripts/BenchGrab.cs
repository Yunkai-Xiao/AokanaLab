using UnityEngine;

namespace FirstCheque
{
    public sealed partial class BenchPlay
    {
        Transform carriedOrder;
        ShiftRun.Ticket pickedTicket;
        Renderer[] heldRenderers;
        int pickedLane;
        float grabHeight;
        internal Vector2 OrderScreenPoint(Camera camera,int lane)
        {
            return camera.WorldToScreenPoint(packets[lane].TransformPoint(new Vector3(0,.1f,0)));
        }

        internal bool PickUpOrder(Camera camera,Vector2 pointer)
        {
            if(ShiftPhase!="running")return false;
            float nearest=Mathf.Clamp(Screen.height*.049f,31f,52f);
            int lane=-1;
            for(int i=0;i<packets.Length;i++){
                if(shift.lines[i].waiting.Count==0 || !packets[i].gameObject.activeInHierarchy)continue;
                var center=OrderScreenPoint(camera,i);
                float distance=Vector2.Distance(pointer,center);
                if(distance<nearest){lane=i;nearest=distance;}
            }
            if(lane<0)return false;
            pickedLane=lane;pickedTicket=shift.lines[lane].waiting.Peek();
            carriedOrder=Instantiate(packets[lane],shiftSet,true);
            heldRenderers=packets[lane].GetComponentsInChildren<Renderer>();
            foreach(var part in heldRenderers)part.enabled=false;
            carriedOrder.name="拿在手里的"+JobName;
            carriedOrder.localScale*=1.30f;
            grabHeight=packets[lane].position.y+.19f;
            CarryOrder(camera,pointer,null,false,true);
            return true;
        }

        // Bind the gesture to this particular delivery, even if a new one reaches the same counter.
        internal bool CarryOrder(Camera camera,Vector2 pointer,TouchPoint target,bool released,bool held)
        {
            if(!carriedOrder)return false;
            if(ShiftPhase!="running" || shift.lines[pickedLane].waiting.Count==0 ||
                shift.lines[pickedLane].waiting.Peek()!=pickedTicket){
                PutDownOrder();return true;
            }
            var surface=new Plane(Vector3.up,new Vector3(0,grabHeight,0));
            var ray=camera.ScreenPointToRay(pointer);
            if(surface.Raycast(ray,out float distance))carriedOrder.position=ray.GetPoint(distance);
            bool quick=target && target.key=="rush"+pickedLane;
            bool inspect=target && target.key=="check"+pickedLane;
            string who=ShiftPerson(pickedLane);
            shiftNote=quick || inspect?"松手，替"+who+(quick?Quick:Check)+"。":
                "手里是"+who+"的"+JobName+"。拖到这个工位前的「直接"+Quick+"」或「"+Check+"」再松手。";
            noteUntil=shift.clock+15;
            if(released){
                PutDownOrder();
                if(quick || inspect)Intervene(pickedLane,inspect);
                else {shiftNote="放回原位，这单还在照常办理。";noteUntil=shift.clock+14;}
            } else if(!held)PutDownOrder();
            return true;
        }

        internal void PutDownOrder()
        {
            if(carriedOrder)Destroy(carriedOrder.gameObject);
            if(heldRenderers!=null)foreach(var part in heldRenderers)if(part)part.enabled=true;
            heldRenderers=null;
            carriedOrder=null;pickedTicket=null;
        }
    }
}
