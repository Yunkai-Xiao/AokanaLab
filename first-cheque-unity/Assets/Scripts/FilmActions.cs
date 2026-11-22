using System.Collections.Generic;
using UnityEngine;

namespace FirstCheque
{
    public sealed partial class FilmHud
    {
        struct PropTag
        {
            public TouchPoint point;
            public Rect box;
        }

        readonly List<PropTag> propHits = new List<PropTag>(12);
        readonly List<GameObject> propPlates = new List<GameObject>();
        readonly List<GameObject> leaders = new List<GameObject>();
        readonly List<GameObject> choicePlates = new List<GameObject>();
        readonly List<GameObject> choiceAccents = new List<GameObject>();
        readonly List<Vector2> pins = new List<Vector2>(12);
        readonly List<TouchPoint> viewProps = new List<TouchPoint>(12);
        readonly Dictionary<GameObject,Color> plateColors = new Dictionary<GameObject,Color>();
        readonly Color[] labelColor = new Color[4];
        Rect guideBounds;

        static readonly Color ChoiceInk = new Color(.065f,.125f,.105f,.96f);
        static readonly Color HoverInk = new Color(.16f,.27f,.205f,.99f);
        static readonly Color TagPaper = new Color(.96f,.91f,.76f,.97f);
        static readonly Color TagActive = new Color(1f,.77f,.35f,1f);
        static readonly Color TagInk = new Color(.1f,.14f,.1f,1f);
        static readonly Color WireInk = new Color(.17f,.23f,.16f,.93f);

        void BeginActions()
        {
            propHits.Clear();
            guideBounds = Rect.zero;
        }

        GameObject Plate(int index,List<GameObject> pool,string name,Color color)
        {
            while (pool.Count<=index) {
                var obj=Paper(name,color,color,color,color,2);
                pool.Add(obj);
                plateColors[obj]=color;
            }
            var plate=pool[index];
            if (!plate.activeSelf) plate.SetActive(true);
            return plate;
        }

        void Tint(GameObject plate,Color color)
        {
            if (plateColors[plate]==color) return;
            plateColors[plate]=color;
            for (int i=0;i<4;i++) labelColor[i]=color;
            plate.GetComponent<MeshFilter>().sharedMesh.colors=labelColor;
        }

        static void HideUnused(List<GameObject> pool,int used)
        {
            for (int i=used;i<pool.Count;i++) if(pool[i].activeSelf) pool[i].SetActive(false);
        }

        void FinishActions()
        {
            HideUnused(propPlates,propHits.Count);
            HideUnused(leaders,propHits.Count);
            HideUnused(choicePlates,hits.Count);
            HideUnused(choiceAccents,hits.Count);
        }

        // Positions are in the overlay camera's 720-unit frame, so text and targets
        // stay readable when the player zooms, changes seats or rotates the room.
        void SceneLabels(Camera main,TouchPoint[] props,string next,TouchPoint focus,float lowerEdge,bool focusOnly=false)
        {
            if (props==null || props.Length==0) return;
            pins.Clear();
            viewProps.Clear();
            foreach(var point in props) {
                if (!point || !point.isActiveAndEnabled) continue;
                var b=point.GetComponent<Collider>().bounds;
                var at=b.center;
                if (point.key=="talk") at.y=b.max.y+.15f;
                var v=main.WorldToViewportPoint(at);
                if (v.z<=0 || v.x<-.03f || v.x>1.03f || v.y<0 || v.y>1) continue;
                pins.Add(new Vector2((v.x*2-1)*w,(v.y-.5f)*720));
                viewProps.Add(point);
            }
            float height=Mathf.Max(42,44*720f/Mathf.Max(1,Screen.height));
            for (int i=0;i<viewProps.Count;i++) {
                var point=viewProps[i];
                string txt=point.ShortCaption;
                bool selected=point.key==next || point==focus;
                if(focusOnly && !selected)continue;
                float width=Mathf.Clamp(Width(txt,16)+27,82,2*w-20);
                Rect box=PositionTag(pins[i],width,height,lowerEdge,point.key=="talk");
                int slot=propHits.Count;
                propHits.Add(new PropTag{point=point,box=box});
                var paperBox=new Rect(box.x,box.y+4,box.width,box.height-8);
                DrawLeader(slot,pins[i],paperBox);
                var plate=Plate(slot,propPlates,"Object tag",TagPaper);
                Tint(plate,selected?TagActive:TagPaper);
                Place(plate,paperBox.x,paperBox.y,paperBox.width,paperBox.height);
                Line("prop"+slot,txt,box.center.x,box.center.y+11,16,TagInk,TextAnchor.UpperCenter);
            }
        }

        static float Overlap(Rect a,Rect b)
        {
            float x=Mathf.Min(a.xMax,b.xMax)-Mathf.Max(a.xMin,b.xMin);
            float y=Mathf.Min(a.yMax,b.yMax)-Mathf.Max(a.yMin,b.yMin);
            return Mathf.Max(0,x)*Mathf.Max(0,y);
        }

        Rect PositionTag(Vector2 pin,float width,float height,float low,bool above)
        {
            Rect best=default;
            float bestScore=float.MaxValue;
            float preferred=above ? 1 : -1;
            // Start next to the prop. If another action or the instructions occupy
            // that patch of screen, use the closest clear space in a few short rows.
            for (int rank=0;rank<24;rank++) {
                int row=rank/3;
                int col=rank%3;
                float side=col==0?0:col==1?-1:1;
                float sign=row%2==0 ? preferred : -preferred;
                float distance=height*.5f+12+(row/2)*(height+7);
                float x=pin.x-width*.5f+side*(width*.58f+10);
                float y=pin.y+sign*distance-height*.5f;
                Rect rect=new Rect(Mathf.Clamp(x,-w+8,w-width-8),Mathf.Clamp(y,Mathf.Min(low,284-height),284-height),width,height);
                Rect pad=new Rect(rect.x-3,rect.y-3,width+6,height+6);
                float score=(rect.center-pin).sqrMagnitude+rank*60;
                foreach(var other in propHits)score+=Overlap(pad,other.box)*2000;
                score+=Overlap(pad,guideBounds)*2000;
                foreach(var anchor in pins)
                    score+=Overlap(pad,new Rect(anchor.x-8,anchor.y-8,16,16))*120;
                if(score<bestScore){bestScore=score;best=rect;}
                if(rank==0 && score<distance*distance+1)break;
            }
            return best;
        }

        void DrawLeader(int index,Vector2 at,Rect rect)
        {
            Vector2 end=new Vector2(Mathf.Clamp(at.x,rect.xMin+3,rect.xMax-3),
                Mathf.Clamp(at.y,rect.yMin,rect.yMax));
            Vector2 delta=end-at;
            var wire=Plate(index,leaders,"Object tag thread",WireInk);
            wire.transform.localPosition=new Vector3(at.x,at.y,3.2f);
            wire.transform.localRotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
            wire.transform.localScale=new Vector3(delta.magnitude,1.7f,1);
        }

        Vector2 HudPoint(Vector2 pixels)
        {
            return new Vector2((2*pixels.x/Mathf.Max(1,Screen.width)-1)*w,
                (pixels.y/Mathf.Max(1,Screen.height)-.5f)*720);
        }

        public TouchPoint PropAt(Vector2 pixels)
        {
            Vector2 at=HudPoint(pixels);
            for(int i=propHits.Count-1;i>=0;i--) {
                var tag=propHits[i];
                if(tag.point && tag.point.isActiveAndEnabled && tag.box.Contains(at))return tag.point;
            }
            return null;
        }

        public bool TryPropCenter(string key,out Vector2 screen)
        {
            foreach(var tag in propHits)if(tag.point&&tag.point.isActiveAndEnabled&&tag.point.key==key){
                screen=new Vector2((tag.box.center.x+w)/(2*w)*Screen.width,
                    (tag.box.center.y+360)/720*Screen.height);return true;
            }
            screen=default;return false;
        }

        public bool TryChoiceCenter(int index,out Vector2 screen)
        {
            if(index<0||index>=hits.Count){screen=default;return false;}
            screen=Vector2.Scale(hits[index].center,new Vector2(Screen.width,Screen.height));
            return true;
        }
    }
}
