using System;
using System.Collections;
using UnityEngine;

namespace FirstCheque
{
    public sealed partial class BenchPlay
    {
        ClearBatch.Sample specimen;
        Action<ClearBatch.Sample> recordReading;
        Transform rig,cartridge,pressureNeedle,pumpArm,leakSpot;
        Transform[] drops;
        bool testing;
        public void StartLeakTest(ClearBatch.Sample kit,Action<ClearBatch.Sample> record)
        {
            specimen=kit;recordReading=record;
            NewTools();model.gameObject.SetActive(false);
            for(int i=0;i<2;i++){visitors[i].gameObject.SetActive(false);indicators[i].gameObject.SetActive(false);}
            shiftHost=UnityEngine.Object.FindAnyObjectByType<FloorGame>();
            rig=Group(transform,"售后试水架",Vector3.zero);
            Cube(rig,"接水盘底",-.15f,.143f,.08f,1.47f,.07f,.83f,Steel);
            for(int i=-1;i<=1;i+=2)Cube(rig,"接水盘边",-.15f,.195f,.08f+i*.395f,1.48f,.07f,.038f,Ink);
            Drum(rig,"滤座",-.15f,.30f,.13f,.65f,.25f,.65f,Blue);
            Drum(rig,"机头套口",-.15f,.445f,.13f,.59f,.10f,.59f,Steel);
            Drum(rig,"接口内腔",-.15f,.505f,.13f,.405f,.03f,.405f,Ink);
            Cube(rig,"壳体金色刻线",-.15f,.465f,-.16f,.045f,.12f,.056f,Amber);
            cartridge=Group(rig,"退回的滤芯",Vector3.zero);
            Drum(cartridge,"可拆滤芯",0,.126f,0,.36f,.25f,.36f,Paper);
            for(int j=0;j<3;j++)Drum(cartridge,"滤芯环",0,.07f+j*.065f,0,.38f,.018f,.38f,Steel);
            Drum(cartridge,"旋盖",0,.29f,0,.51f,.10f,.50f,Blue);
            Cube(cartridge,"滤芯金色刻线",0,.34f,-.16f,.046f,.04f,.22f,Amber);
            Cube(cartridge,"供拧动的腹筋",0,.38f,.023f,.33f,.06f,.08f,Paper);
            Cube(rig,"退件箱",-1.55f,.16f,.18f,.87f,.16f,.85f,Wood);
            for(int i=-1;i<=1;i+=2)Cube(rig,"箱边",-1.55f+i*.42f,.29f,.18f,.06f,.29f,.85f,Walnut);
            Cube(rig,"退件箱板签",-1.55f,.20f,-.34f,.97f,.09f,.29f,Paper);
            Engrave(rig,"售后退件",new Vector3(-1.55f,.25f,-.34f),.157f,Ink);
            var dial=Group(rig,"机械压力表",new Vector3(1.15f,.45f,.19f));
            dial.localRotation=Quaternion.Euler(-33,0,0);
            Drum(dial,"表壳",0,0,0,.83f,.11f,.83f,Walnut);
            Drum(dial,"表盘",0,.069f,0,.76f,.037f,.76f,Paper);
            for(int i=0;i<=2;i++){
                var tick=Group(dial,"刻度"+i,Vector3.zero);
                tick.localRotation=Quaternion.Euler(0,-63f+63f*i,0);
                Cube(tick,"刻度线",0,.094f,.30f,.025f,.014f,.07f,Ink);
                var pos=tick.TransformPoint(new Vector3(0,.1f,.218f));
                Engrave(dial,i.ToString(),dial.InverseTransformPoint(pos),.115f,Ink);
            }
            pressureNeedle=Group(dial,"指针",new Vector3(0,.108f,0));
            Cube(pressureNeedle,"红针",0,0,.133f,.026f,.026f,.27f,Rust);
            Drum(dial,"针轴",0,.133f,0,.072f,.036f,.072f,Brass);
            Cube(rig,"试水管路",.54f,.209f,.035f,.75f,.073f,.073f,Olive);
            var pump=Group(rig,"手压泵",new Vector3(1.21f,.13f,-.50f));
            Cube(pump,"泵座",0,0,0,.77f,.12f,.37f,Blue);
            pumpArm=Group(pump,"压杆",new Vector3(-.19f,.12f,0));
            Cube(pumpArm,"铜杆",.18f,.05f,0,.43f,.068f,.08f,Brass);
            Drum(pumpArm,"压把",.43f,.05f,0,.14f,.12f,.15f,Rust);
            leakSpot=Drum(rig,"盘里的积水",-.17f,.187f,-.16f,.40f,.013f,.195f,Blue);
            drops=new Transform[3];
            for(int j=0;j<3;j++)drops[j]=Ball(rig,"渗出的水珠",0,0,0,.054f,.075f,.05f,Blue);
            SetWater(0,0,false);PositionFilter();LeakControls();
        }
        void PositionFilter()
        {
            cartridge.localPosition=!specimen.taken?new Vector3(-1.56f,.259f,.18f):!specimen.fitted?
                new Vector3(-.78f,.22f,-.32f):new Vector3(-.15f,.474f,.13f);
            cartridge.localRotation=Quaternion.Euler(0,specimen.aligned?0:57,0);
        }
        void RigHit(string key,string title,Vector3 at,Vector3 size,Action use)
        {
            var host=Group(tools,title,at);Target(host,key,title,Vector3.zero,size,use);
        }
        void LeakControls()
        {
            NewTools();
            Physical.Button(tools,"benchBack","回去谈投资",new Vector3(1.80f,.10f,.75f),new Vector3(.80f,.10f,.24f),Paper,()=>onBack?.Invoke());
            if(testing)return;
            if(!specimen.taken){
                RigHit("sample","从退件箱取样",new Vector3(-1.54f,.41f,.16f),new Vector3(.87f,.55f,.82f),()=>{
                    specimen.Take();PositionFilter();LeakControls();
                });
                Guide("先拆一台退件","sample","点左边退件箱里的滤芯。装进中间的机头，再压水看接头。");
                Caption="经销商预留了首批六千台，每台预计贡献三百元。梁屿要弄清漏水究竟出在哪儿。";return;
            }
            if(!specimen.fitted){
                RigHit("seat","把滤芯装进机头",new Vector3(-.16f,.40f,.12f),new Vector3(.78f,.58f,.76f),()=>{
                    specimen.Fit();PositionFilter();LeakControls();
                });
                Guide("把滤芯装回去","seat","点金属接口，压入刚取出来的滤芯。");
                Caption="机头和旋盖各有一条金线。两线对齐，才算锁到位。";return;
            }
            var join=Group(tools,"转动滤芯",new Vector3(-.15f,.73f,.13f));
            void Rotate(bool aligned){
                if(testing || specimen.aligned==aligned)return;
                specimen.Turn();PositionFilter();SetWater(0,0,false);LeakControls();
            }
            Target(join,"twist","转动蓝色旋盖",Vector3.zero,new Vector3(.59f,.43f,.58f),()=>Rotate(!specimen.aligned));
            join.GetComponent<TouchPoint>().turn=delta=>Rotate(delta>0);
            RigHit("water","压下手柄打水",new Vector3(1.23f,.26f,-.50f),new Vector3(.79f,.35f,.44f),()=>StartCoroutine(PressureCycle()));
            if(specimen.observation!=0){
                Physical.Button(tools,"note","记下这次读数",new Vector3(-1.48f,.13f,-.70f),new Vector3(1.12f,.12f,.32f),Olive,()=>recordReading(specimen));
                Guide("看指针和接水盘",null,"可以记下读数，也可以转动旋盖，在同一台退件上重新打水。");
                Caption=ClearBatch.Note(specimen);
            }else{
                Guide("给接头加压",null,"点蓝盖可以转动，点红色泵柄就打水。对照两条金线和右边的压力表。");
                Caption=specimen.aligned?"两条金线已经对齐。":"两条金线还错开着。";
            }
        }
        IEnumerator PressureCycle()
        {
            if(testing || !specimen.fitted)yield break;
            testing=true;LeakControls();specimen.Pressurize();
            Guide("正在保压",null,"等泵柄抬起，看指针能否停在2格，接水盘里有没有水。");Caption="水压升到2格。";
            float time=0;
            while(time<2.4f){
                if(!shiftHost || !shiftHost.Paused)time+=Time.unscaledDeltaTime;
                float pressure=Mathf.Min(2,time*3.2f);
                if(specimen.wet)pressure-=Mathf.Clamp01((time-1.15f)*1.4f);
                SetWater(pressure,time,specimen.wet && time>1.12f);
                yield return null;
            }
            SetWater(specimen.wet?1:2,2.4f,specimen.wet);testing=false;LeakControls();
        }
        void SetWater(float pressure,float t,bool wet)
        {
            pressureNeedle.localRotation=Quaternion.Euler(0,-63f+63f*pressure,0);
            pumpArm.localRotation=Quaternion.Euler(0,0,t<.9f?-22f*Mathf.Sin(t*Mathf.PI/.9f):0);
            leakSpot.gameObject.SetActive(wet);
            for(int i=0;i<drops.Length;i++){
                drops[i].gameObject.SetActive(wet);
                drops[i].localPosition=new Vector3(-.15f+i*.029f,.48f-Mathf.Repeat(t*1.1f+i*.11f,.29f),-.173f);
            }
        }
    }
}
