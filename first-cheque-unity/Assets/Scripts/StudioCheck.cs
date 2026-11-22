using System;
using System.IO;
using System.Linq;
using System.Collections;
using UnityEngine;

namespace FirstCheque
{
    public partial class FloorGame
    {
        internal void KeepCheckSave(string stage){
            if(!check || Mode!=stage)throw new InvalidOperationException("Unexpected checkpoint: "+Mode);
            File.Copy(SavePath,Path.ChangeExtension(SavePath,stage+".json"),true);
        }
        internal Camera Overlay=>hud.Camera;
    }
    // The check launches the real game in a separate save slot and picks modeled objects with camera rays.
    public class StudioCheck : MonoBehaviour
    {
        FloorGame game; string output; RenderTexture frame;
        RenderTexture take; Texture2D takePixels; int frameCount;float nextFrame;
        public void Begin(FloorGame g){
            game=g;output=Path.Combine(Application.temporaryCachePath,"studio-proof");
            var args=Environment.GetCommandLineArgs();int n=Array.IndexOf(args,"--evidence-dir");
            if(n>=0&&n+1<args.Length)output=Path.GetFullPath(args[n+1]);Directory.CreateDirectory(output);
            frame=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);frame.antiAliasing=4;frame.Create();
            if(args.Contains("--film")){
                Directory.CreateDirectory(Path.Combine(output,"take"));
                take=new RenderTexture(960,540,24,RenderTextureFormat.ARGB32);take.antiAliasing=4;take.Create();
                takePixels=new Texture2D(960,540,TextureFormat.RGB24,false);
            }
            StartCoroutine(Drive());
        }
        void LateUpdate(){
            if(take==null||game.Mode!="bench"||game.book.firm!="night"||Time.unscaledTime<nextFrame)return;
            nextFrame=Time.unscaledTime+.09f;DrawFrame(take);
            var prev=RenderTexture.active;RenderTexture.active=take;
            takePixels.ReadPixels(new Rect(0,0,960,540),0,0);takePixels.Apply();RenderTexture.active=prev;
            File.WriteAllBytes(Path.Combine(output,"take",(frameCount++).ToString("D4")+".jpg"),takePixels.EncodeToJPG(82));
        }
        void DrawFrame(RenderTexture dst){
            foreach(var c in new[]{game.eye,game.Overlay}){var previous=c.targetTexture;c.targetTexture=dst;c.Render();c.targetTexture=previous;}
        }
        void Capture(string id){
            DrawFrame(frame);
            var prev=RenderTexture.active;RenderTexture.active=frame;
            var image=new Texture2D(frame.width,frame.height,TextureFormat.RGB24,false);
            image.ReadPixels(new Rect(0,0,frame.width,frame.height),0,0);image.Apply();
            File.WriteAllBytes(Path.Combine(output,id+".png"),image.EncodeToPNG());Destroy(image);RenderTexture.active=prev;
        }
        void Click(string id,int wheel=0){
            if(game.TryReplyScreenPoint(id,out var reply)){
                if(game.ReplyAt(reply)!=id || game.ReplyAt(reply+Vector2.up*12)!=id || !game.UseReply(reply))
                    throw new Exception("Reply target too small or inactive: "+id);
                return;
            }
            Physics.SyncTransforms();var p=game.Targets().FirstOrDefault(o=>o.key==id);
            if(!p)throw new InvalidOperationException(game.Mode+" has no "+id+"; active: "+string.Join(",",game.Targets().Select(x=>x.key)));
            if(game.Mode!="terms" && game.TryActionScreenPoint(id,out var label)){
                if(game.Pick(label)!=p)throw new Exception("Nameplate miss: "+id);
                if(wheel==0)game.Use(p);else p.turn(wheel);
                return;
            }
            var b=p.GetComponent<Collider>().bounds;
            foreach(float y in new[]{.5f,.75f,.95f,.25f})foreach(float x in new[]{.5f,.25f,.75f})foreach(float z in new[]{.5f,.25f,.75f}){
                var point=b.min+Vector3.Scale(b.size,new Vector3(x,y,z));var screen=game.eye.WorldToScreenPoint(point);
                if(screen.z>0 && screen.x>=0 && screen.y>=0 && screen.x<Screen.width && screen.y<Screen.height && game.Pick(screen)==p){
                    if(wheel==0)game.Use(p);else p.turn(wheel);return;
                }
            }
            throw new InvalidOperationException("No playable camera ray for "+game.Mode+"/"+id+" world "+b+" screen "+game.eye.WorldToScreenPoint(b.center));
        }
        void ExpectGuide(string key)
        {
            var step=game.CurrentGuide();
            if(string.IsNullOrWhiteSpace(step.title)||string.IsNullOrWhiteSpace(step.action)||step.target!=key)
                throw new Exception("Guide in "+game.Mode+": expected "+key+", got "+step.target+" ("+step.title+")");
            if(key!=null&&!game.Targets().Any(p=>p.key==key))
                throw new Exception("Guide points at missing prop "+key);
        }
        IEnumerator Route(){
            yield return new WaitForSecondsRealtime(.6f);ExpectGuide("start");Capture("01-street");
            var args=Environment.GetCommandLineArgs();
            string checkpoint=args.Contains("--resume-draft")?"terms":args.Contains("--resume-owner")?"ownerReport":null;
            Click("start");yield return new WaitForSecondsRealtime(.8f);
            if(checkpoint!=null){
                if(game.Mode!=checkpoint)throw new Exception("Wrong resume mode: "+game.Mode);
                var deal=Fund.Deal(game.book.fund,game.book.firm);
                if(checkpoint=="terms" && (deal.conversation?.id!="lateShift" || game.book.promise!="pilot"))
                    throw new Exception("Lost spoken or written commitment");
                if(checkpoint=="ownerReport" && deal.actions.Single(a=>a.id=="decision").release!="expand")
                    throw new Exception("Lost owner decision");
                Capture("resumed-"+checkpoint);
                File.WriteAllText(Path.Combine(output,"resume.txt"),"Restored "+checkpoint+" with its commitment or operating decision.");yield break;
            }
            if(Environment.GetCommandLineArgs().Contains("--resume-check")){
                if(game.Mode!="final")throw new Exception("New process did not restore ledger");
                File.WriteAllText(Path.Combine(output,"resume.txt"),"Restored completed season in Windows player.");yield break;
            }
            ExpectGuide("first");Capture("01-brief");
            Click("first");yield return new WaitForSecondsRealtime(.6f);
            ExpectGuide("talk");Capture("02-meeting");
            game.SelectMenu(5);yield return null;
            if(!game.Paused)throw new Exception("Help did not open");
            Capture("02-help");game.SelectMenu(0);yield return null;
            var path=new[]{"talk","lateShift","back","visit","inspect-customers","back","terms","promise-channel","promise-pilot","sign",
               "edit","mode","guard","test","advance","pilot","next","terms","promise-autonomy","sign","manage","edit",
               "part","mode","guard","guard","order","test","advance","rollout","next","terms","promise-channel","sign",
               "manage","edit","mode","guard","test","advance","pilot","next","close","confirm","exit-hold","exit-sell","exit-hold"};
            bool followGuide=Environment.GetCommandLineArgs().Contains("--follow-guide");
            int trials=0;
            foreach(var id in path){
                if(followGuide && game.Mode=="bench" && (id=="mode"||id=="part"||id=="guard"||id=="order"))continue;
                if(followGuide && game.Mode=="bench" && id=="test"){
                    if(trials==0){
                        Click("test");yield return new WaitForSecondsRealtime(.5f);Click("advance");yield return new WaitForSecondsRealtime(.45f);
                        ExpectGuide("revise");Click("revise");yield return new WaitForSecondsRealtime(.45f);
                    }
                    for(int turn=0;turn<4;turn++){
                        string next=game.CurrentGuide().target;
                        if(next==null||!next.StartsWith("order"))throw new Exception("No guided card to pick on move "+turn+": "+next);
                        Click(next);yield return new WaitForSecondsRealtime(.52f);
                    }
                    ExpectGuide("test");
                }
                if(followGuide && (id=="pilot"||id=="rollout"))ExpectGuide("rollout");
                var guide=game.CurrentGuide();
                if(string.IsNullOrWhiteSpace(guide.action))throw new Exception("Missing guide for "+game.Mode);
                if(!string.IsNullOrEmpty(guide.target)&&!game.Targets().Any(p=>p.key==guide.target))
                    throw new Exception("Unavailable guide target "+guide.target+" in "+game.Mode);
                if(id=="advance" && (followGuide||trials==0)){
                    float until=Time.unscaledTime+16;
                    while(!game.Targets().Any(p=>p.key=="pilot") && Time.unscaledTime<until)yield return null;
                    if(!game.Targets().Any(p=>p.key=="pilot"))throw new Exception("Trial animation did not finish.");
                    Capture("trial-"+trials++);continue;
                }
                Click(id);yield return new WaitForSecondsRealtime(id=="sign"?.85f:id=="edit"||id=="terms"||id=="visit"||id=="manage"||id=="order"?.7f:.25f);
                if(id=="talk"){ExpectGuide(null);Capture("02-dialogue");}
                if(id=="lateShift")ExpectGuide(null);
                if(id=="inspect-customers")ExpectGuide("back");
                if(id=="terms" && trials==0){
                    ExpectGuide("promise-pilot");
                    Click("sign");yield return null;
                    if(game.Mode!="terms" || game.book.fund.cash!=Fund.StartCash)throw new Exception("Unsigned cheque spent funds");
                    Click("amount-down");Click("share");yield return null;
                    if(game.book.amount!=51||game.book.share!=16)throw new Exception("Cheque stepper");
                    Click("amount");Click("share-down");yield return null;
                }
                if(id=="promise-channel" && trials==0)Capture("04-mismatch");
                if(id=="promise-pilot"){
                    Click("back");yield return new WaitForSecondsRealtime(.5f);Click("terms");yield return new WaitForSecondsRealtime(.65f);
                    if(game.book.promise!="pilot" || game.book.amount!=52 || game.book.share!=15)throw new Exception("Lost cheque draft");
                    game.KeepCheckSave("terms");Capture("05-selected");
                }
                if(id=="sign"&&trials==0)Capture("06-invested");
                if(id=="pilot"&&trials==1)Capture("07-workshop-result");
                if(id=="test")Capture("during-trial-"+trials);
                if(id=="edit")Capture("bench-"+trials);if(id=="terms"&&trials==0)Capture("03-cheque");
                if(id=="visit")Capture("site-night");
                if(id=="advance"){Capture("trial-"+trials);trials++;}
            }
            if(game.Mode!="final"||game.book.fund.deals.Any(d=>!d.actions.Any(a=>a.id=="workshop")))throw new Exception("Incomplete season");
            var report=Fund.Report(game.book.fund);if(Math.Abs(report.cash+report.holdings-report.nav)>.12f)throw new Exception("NAV");
            yield return new WaitForSecondsRealtime(.7f);Capture("09-ledger");Click("page");
            Click("again");game.SelectMenu(1);yield return new WaitForSecondsRealtime(.5f);ExpectGuide("first");Click("first");yield return new WaitForSecondsRealtime(.5f);
            var mix=new[]{"terms","underbid","promise-autonomy","sign","next","terms","promise-autonomy","sign","decision","expand","manage","op-supplier","next","pass","confirm","next","close","confirm","exit-sell"};
            foreach(var step in mix){
                if(step=="underbid")Click("amount",-47);else Click(step);
                yield return new WaitForSecondsRealtime(step=="sign"?.85f:.36f);
                if(step=="decision")Capture("10-owner-decision");
                if(step=="expand"){game.KeepCheckSave("ownerReport");Capture("11-owner-result");}
                if(step=="manage")Capture("12-owner-site");
                if(step=="confirm"&&game.Mode=="exit")Capture("13-impact");
            }
            if(game.Mode!="final"||game.book.fund.deals[0].status!="lost"||
                game.book.fund.deals[1].actions.Single(a=>a.id=="decision").release!="expand" || game.book.fund.deals[1].fulfilled ||
                !game.book.fund.deals[1].actions.Any(a=>a.id=="supplier")||game.book.fund.deals[2].status!="passed")
                throw new Exception("Mixed-season branches");
            Click("again");game.SelectMenu(1);yield return new WaitForSecondsRealtime(.4f);Click("first");yield return new WaitForSecondsRealtime(.4f);
            for(int i=0;i<3;i++){
                Click("pass");yield return new WaitForSecondsRealtime(.3f);Click("confirm");yield return new WaitForSecondsRealtime(.3f);
                Click("next");yield return new WaitForSecondsRealtime(.3f);
            }
            if(game.Mode!="final"||Fund.Report(game.book.fund).nav!=160f)throw new Exception("All-pass settlement");
            File.WriteAllText(Path.Combine(output,"verified.txt"),"Three signed, three on-site releases, physical trials and mixed exits. Cash "+report.cash+" + equity "+report.holdings+" = "+report.nav+". Rejected low offer, negotiated supply, skipped third deal; all-pass replay 160.");
        }
        IEnumerator Drive(){
            var route=Route();while(true){
                object step;try{if(!route.MoveNext())break;step=route.Current;}
                catch(Exception e){Debug.LogError(e);Capture("failure");File.WriteAllText(Path.Combine(output,"failed.txt"),e.ToString());Application.Quit(1);yield break;}
                yield return step;
            }Debug.Log("OLD STREET PLAYER OK");Application.Quit(0);
        }
    }
}

