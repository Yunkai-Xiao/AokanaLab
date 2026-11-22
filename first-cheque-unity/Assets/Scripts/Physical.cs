using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FirstCheque
{
    public class TouchPoint : MonoBehaviour
    {
        public string key, caption;
        public string ShortCaption { get; private set; }

        internal void NameAction(string id,string label)
        {
            key = id;
            caption = label;
            string title = label.Split('·')[0].Trim();
            switch (id)
            {
                case "order": title = "轮换步骤"; break;
                case "pilot": title = "小范围试行"; break;
                case "rollout": title = "全面采用"; break;
                case "order0": case "order1": case "order2":
                    var words = label.Split('　');
                    if (words.Length>1) title = words[1];
                    break;
                case "guard": case "mode":
                    int start = label.IndexOf('「'), end = label.LastIndexOf('」');
                    if (start>=0 && end>start) title = label.Substring(start+1,end-start-1);
                    break;
            }
            if ((id=="pilot" || id=="rollout") && label.Contains("暂不可用")) title+="（未获批）";
            ShortCaption = title;
        }
        public Action press;
        public Action<int> turn;
        public int serial;
        public static readonly List<TouchPoint> Active = new List<TouchPoint>();
        void OnEnable(){Active.Add(this);}
        void OnDisable(){Active.Remove(this);}
    }

    public static class Physical
    {
        static readonly Dictionary<Color, Material> palette = new Dictionary<Color, Material>();
        static int serial;
        public static Material Paint(Color tint)
        {
            if (!palette.TryGetValue(tint,out var mat)) {
                mat=new Material(Shader.Find("Standard")); mat.color=tint;
                mat.SetFloat("_Glossiness",.20f); palette[tint]=mat;
            }
            return mat;
        }
        public static GameObject Shape(Transform p,string name,PrimitiveType kind,Vector3 pos,Vector3 scale,Color color)
        {
            var o=GameObject.CreatePrimitive(kind);o.name=name;o.transform.SetParent(p,false);
            o.transform.localPosition=pos;o.transform.localScale=scale;o.GetComponent<Renderer>().sharedMaterial=Paint(color);
            var collider=o.GetComponent<Collider>();if(collider)collider.enabled=false;
            return o;
        }
        public static TextMesh Label(Transform p,string value,Vector3 pos,float charSize,Color ink,bool flat=true)
        {
            var o=new GameObject("Lettering");o.transform.SetParent(p,false);o.transform.localPosition=pos;
            o.transform.localRotation=flat?Quaternion.Euler(90,0,0):Quaternion.identity;
            var tm=o.AddComponent<TextMesh>();tm.font=Resources.Load<Font>("Fonts/DeskSans");
            tm.fontSize=64;tm.characterSize=charSize*.157f;tm.anchor=TextAnchor.MiddleCenter;
            tm.alignment=TextAlignment.Center;tm.text=value.Replace('·', '　');tm.color=ink;
            var r=tm.GetComponent<MeshRenderer>();r.sharedMaterial=tm.font.material;
            r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;
            return tm;
        }
        public static TouchPoint Hit(GameObject host,string id,string label,Action pressed)
        {
            var touch=host.GetComponent<TouchPoint>()??host.AddComponent<TouchPoint>();
            touch.NameAction(id,label);touch.press=pressed;touch.serial=++serial;
            var col=host.GetComponent<Collider>();
            if(col)col.enabled=true;
            else {
                var box=host.AddComponent<BoxCollider>();Bounds local=new Bounds();bool first=true;
                foreach(var r in host.GetComponentsInChildren<MeshRenderer>()){
                    if(r.GetComponent<TextMesh>())continue;
                    Bounds b=r.localBounds;
                    for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2){
                        var q=b.center+Vector3.Scale(b.extents,new Vector3(x,y,z));
                        var point=host.transform.InverseTransformPoint(r.transform.TransformPoint(q));
                        if(first){local=new Bounds(point,Vector3.zero);first=false;}else local.Encapsulate(point);
                    }
                }
                box.center=local.center;box.size=Vector3.Max(local.size,new Vector3(.12f,.1f,.13f));
            }
            return touch;
        }
        public static GameObject Button(Transform p,string id,string label,Vector3 pos,Vector3 size,Color color,Action pressed)
        {
            var holder=new GameObject(label);holder.transform.SetParent(p,false);holder.transform.localPosition=pos;
            Shape(holder.transform,"Switch",PrimitiveType.Cube,Vector3.zero,size,color);
            float height=Mathf.Min(size.z*.45f,size.x/Mathf.Max(2,label.Length)*.86f);
            var ink=color.grayscale>.56f?new Color(.12f,.14f,.12f):new Color(1f,.93f,.72f);
            Label(holder.transform,label,new Vector3(0,size.y*.51f+.003f,0),height,ink);
            Hit(holder,id,label,pressed);return holder;
        }
    }
}
