using System;
using System.IO;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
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
        internal int CheckSeasonSeed()
        {
            if(check){
                var args=Environment.GetCommandLineArgs();
                if(args.Contains("--freight-check"))return args.Contains("--miss-dock")?17:33;
                if(args.Contains("--finance-check") || args.Contains("--finance-counter-check"))return 101;
                if(args.Contains("--lot-normal"))return 101;
                if(args.Contains("--classroom-check"))return 101;
                if(args.Contains("--yard-check") || args.Contains("--monday-check"))return 101;
                if(args.Contains("--lot-recall"))return 102;
                if(args.Contains("--night-buyer"))return 229;
                if(args.Contains("--night-shop") || args.Contains("--follow-guide") || args.Contains("--shift-check") || args.Contains("--opening-check") || args.Contains("--morning-check"))return 101;
            }
            return UnityEngine.Random.Range(1,int.MaxValue);
        }
        internal string ActiveShiftPhase=>bench?bench.ShiftPhase:"";
        internal string ShiftBriefing=>bench?bench.Caption:"";
        internal void StartCheckDrag(int lane)
        {
            var start=bench.OrderScreenPoint(eye,lane);
            if(!GrabAt(start))throw new Exception("Cannot grab order in lane "+lane+" at "+start+"; hit "+Pick(start)?.key);
        }
        internal void MoveCheckDrag(int lane,string destination,float progress)
        {
            var handle=Targets().First(p=>p.key==destination);
            var end=(Vector2)eye.WorldToScreenPoint(handle.GetComponent<Collider>().bounds.center);
            if(Pick(end)!=handle)throw new Exception("Drop handle obscured: "+destination);
            var at=Vector2.Lerp(bench.OrderScreenPoint(eye,lane),end,progress);
            if(!bench.CarryOrder(eye,at,Pick(at),progress>=1,progress<1))throw new Exception("Dropped order disappeared.");
        }
    }
    // The check launches the real game in a separate save slot and picks modeled objects with camera rays.
    public partial class StudioCheck : MonoBehaviour
    {
        FloorGame game; string output; RenderTexture frame;
        RenderTexture take; Texture2D takePixels; int frameCount;float nextFrame;
        bool shiftFilm,lotFilm,openingFilm,morningFilm,classroomFilm,yardFilm,mondayFilm,financeFilm,freightFilm,finishedFilm;
        public void Begin(FloorGame g){
            game=g;output=Path.Combine(Application.temporaryCachePath,"studio-proof");
            var args=Environment.GetCommandLineArgs();int n=Array.IndexOf(args,"--evidence-dir");
            if(n>=0&&n+1<args.Length)output=Path.GetFullPath(args[n+1]);Directory.CreateDirectory(output);
            frame=new RenderTexture(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32);frame.antiAliasing=4;frame.Create();
            if(args.Contains("--film")){
                freightFilm=args.Contains("--freight-check");
                financeFilm=args.Contains("--finance-check");
                shiftFilm=args.Contains("--shift-check");
                openingFilm=args.Contains("--opening-check");
                morningFilm=args.Contains("--morning-check");
                classroomFilm=args.Contains("--classroom-check");
                yardFilm=args.Contains("--yard-check");
                mondayFilm=args.Contains("--monday-check");
                lotFilm=args.Contains("--lot-normal") || args.Contains("--lot-recall");
                Directory.CreateDirectory(Path.Combine(output,"take"));
                take=new RenderTexture(960,540,24,RenderTextureFormat.ARGB32);take.antiAliasing=4;take.Create();
                takePixels=new Texture2D(960,540,TextureFormat.RGB24,false);
            }
            StartCoroutine(Drive());
        }
        void LateUpdate(){
            if(take==null || finishedFilm)return;
            if(freightFilm){
                if(game.Mode!="liquidity" && game.Mode!="liquidityLoad")return;
            }else if(financeFilm){
                if(!FinanceFilmScene())return;
            }else if(mondayFilm){
                if(game.Mode!="firstMonday")return;
            }else if(yardFilm){
                if(game.Mode!="yard")return;
            }else if(classroomFilm){
                if(game.Mode!="schoolDesk" && game.Mode!="schoolLesson")return;
            }else if(morningFilm){
                if(game.Mode!="morning" || game.book.morning?.onSite!=true)return;
            }else if(openingFilm){
                if(game.Mode!="opening")return;
                if(game.book.opening!=null && game.book.opening.elapsed==OpeningRun.Slots){finishedFilm=true;return;}
            }else if(lotFilm){
                if(game.Mode!="shadow" || game.book.firm!="clear")return;
            }else if(shiftFilm){
                if(game.Mode!="shadow")return;
                if(game.ActiveShiftPhase=="result"){finishedFilm=true;return;}
                if(game.ActiveShiftPhase!="running")return;
            }else if(game.Mode!="bench" || game.book.firm!="night")return;
            if(Time.unscaledTime<nextFrame)return;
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
        IEnumerator CheckBakery(){
            yield return new WaitForSecondsRealtime(.8f);
            bool resume=Environment.GetCommandLineArgs().Contains("--resume-bakery");
            if(!resume && (game.book!=null || game.Targets().Length!=1 || game.Targets()[0].key!="start"))
                throw new Exception("Fresh arrival should present one usable object.");
            Capture("01-arrival");
            Click("start");yield return new WaitForSecondsRealtime(1.45f);
            var s=game.book.fund;var deal=Fund.Deal(s,"night");
            if(game.Mode!="firstShop" || deal.conversation!=null || deal.evidence.Count!=0 || s.cash!=160 || s.time!=10)
                throw new Exception("Opening the cooler spent resources or agreed to a deal.");
            var sceneText=UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None).Select(t=>t.text).ToArray();
            if(!sceneText.Contains("冷柜有 6 份") || !sceneText.Contains("厨房做 4 份") ||
                game.Targets().Count(t=>t.key=="firstMeeting")!=1 || game.Targets().Count(t=>t.key=="firstShift")!=1)
                throw new Exception("The open drawer and the kitchen ticket disagree or a next action is missing.");
            Capture("02-counted");
            if(!resume)game.KeepCheckSave("firstShop");
            Click("firstShift");yield return new WaitForSecondsRealtime(.65f);
            if(game.Mode!="shadow" || game.ActiveShiftPhase!="ready")throw new Exception("The shop visit failed to open a real shift.");
            Click("shiftBack");yield return new WaitForSecondsRealtime(.65f);
            if(game.Mode!="firstShop" || s.cash!=160 || s.time!=10 || deal.evidence.Count!=0)
                throw new Exception("Leaving the optional shift lost the shop or spent resources.");
            Click("firstMeeting");yield return new WaitForSecondsRealtime(.65f);
            if(game.Mode!="talk" || deal.conversation!=null)throw new Exception("Meeting the founder recorded a pledge.");
            Capture("03-first-conversation");
            Click("askNight");yield return new WaitForSecondsRealtime(.55f);
            if(!deal.nightAsked || deal.conversation!=null || s.time!=10)throw new Exception("A question was recorded as a promise.");
            Click("lateShift");yield return new WaitForSecondsRealtime(.5f);
            Click("terms");yield return new WaitForSecondsRealtime(.7f);
            if(game.book.capitalLeaf!=1 || !string.IsNullOrEmpty(game.book.promise) || s.cash!=160)
                throw new Exception("First cheque hid the previous conversation or committed funds.");
            string said=deal.conversation.label;
            var loaded=Fund.Normalize(JsonUtility.FromJson<FundState>(JsonUtility.ToJson(s)));
            if(string.IsNullOrEmpty(said) || Fund.Deal(loaded,"night").conversation.label!=said ||
                !UnityEngine.Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None)
                    .Any(t=>t.gameObject.name=="player quote" && t.text.Replace("\n","").Contains(said)))
                throw new Exception("The draft or restored season rewrote the player's words.");
            Capture("04-draft");
            File.WriteAllText(Path.Combine(output,"verified.txt"),"Inspected the cooler, entered and left the shift, asked a free question, then opened the unsigned cheque beside the player's earlier promise. Cash 160, days 10.");
        }
        IEnumerator StartCheckedSeason(){
            bool fresh=game.book==null;
            Click("start");yield return new WaitForSecondsRealtime(.9f);
            if(fresh)yield return FromShopToMeeting();
        }
        IEnumerator FromShopToMeeting(){
            var s=game.book.fund;
            if(game.Mode!="firstShop" || s.cash!=Fund.StartCash || s.time!=Fund.StartTime ||
                Fund.Deal(s,"night").conversation!=null || Fund.Deal(s,"night").evidence.Count!=0)
                throw new Exception("Opening the shop invented a promise, charged the player, or skipped the shop.");
            Click("firstMeeting");yield return new WaitForSecondsRealtime(.6f);
            if(game.Mode!="talk")throw new Exception("The shop did not lead to Shen He's meeting.");
        }
        IEnumerator EnterMeetingAfterRestart(){
            yield return new WaitForSecondsRealtime(.65f);
            if(game.Mode=="title"){Click("start");yield return new WaitForSecondsRealtime(.9f);}
            yield return FromShopToMeeting();
        }
        IEnumerator Route(){
            yield return new WaitForSecondsRealtime(.6f);ExpectGuide("start");Capture("01-street");
            var args=Environment.GetCommandLineArgs();
            string checkpoint=args.Contains("--resume-draft")?"terms":args.Contains("--resume-owner")?"ownerReport":null;
            yield return StartCheckedSeason();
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
            if(game.Mode!="talk")throw new Exception("Opening did not reach the first founder's decision");
            ExpectGuide(null);Capture("01-first-decision");
            game.SelectMenu(5);yield return null;
            if(!game.Paused)throw new Exception("Help did not open");
            Capture("02-help");game.SelectMenu(0);yield return null;
            var path=new[]{"lateShift","visit","inspect-customers","back","terms","promise-channel","promise-pilot","sign",
               "edit","mode","guard","test","advance","pilot","next","terms","promise-autonomy","sign","manage","edit",
               "part","mode","guard","guard","order","test","advance","rollout","next","terms","promise-channel","sign",
               "manage","edit","mode","guard","test","advance","pilot","next","close","confirm","exit-hold","exit-sell","exit-hold"};
            bool followGuide=Environment.GetCommandLineArgs().Contains("--follow-guide");
            int trials=0;
            foreach(var id in path){
                if(followGuide && game.Mode=="exit"){
                    string before=JsonUtility.ToJson(game.book.fund);
                    string firm=game.book.firm;
                    Click("offerRecords");yield return new WaitForSecondsRealtime(.55f);
                    if(game.Mode!="offerRecords")throw new Exception("Missing operating receipts at exit for "+firm);
                    Capture("offer-"+firm);
                    Click("recordBack");yield return new WaitForSecondsRealtime(.55f);
                    if(game.Mode!="exit" || game.book.firm!=firm || JsonUtility.ToJson(game.book.fund)!=before)
                        throw new Exception("Reading receipts changed the investment or advanced to another firm");
                }
                if(followGuide && game.Mode=="bench" && (id=="mode"||id=="part"||id=="guard"||id=="order"))continue;
                if(followGuide && game.Mode=="bench" && id=="test"){
                    if(trials==0){
                        Click("test");yield return new WaitForSecondsRealtime(.5f);Click("advance");yield return new WaitForSecondsRealtime(.45f);
                        ExpectGuide("revise");Click("revise");yield return new WaitForSecondsRealtime(.45f);
                    }
                    var swaps=new[]{game.book.firm=="class"?"order1":"order2","order0","order2","order1"};
                    foreach(string card in swaps){Click(card);yield return new WaitForSecondsRealtime(.52f);}
                }
                if(followGuide && (id=="pilot"||id=="rollout"))ExpectGuide(null);
                var guide=game.CurrentGuide();
                if(string.IsNullOrWhiteSpace(guide.action))throw new Exception("Missing guide for "+game.Mode);
                if(!string.IsNullOrEmpty(guide.target)&&!game.Targets().Any(p=>p.key==guide.target))
                    throw new Exception("Unavailable guide target "+guide.target+" in "+game.Mode);
                if(id=="advance" && (followGuide||trials==0)){
                    float until=Time.unscaledTime+16;
                    while(!game.Targets().Any(p=>p.key=="pilot") && Time.unscaledTime<until)yield return null;
                    if(!game.Targets().Any(p=>p.key=="pilot"))throw new Exception("Trial animation did not finish.");
                    yield return new WaitForEndOfFrame();ExpectGuide(null);Capture("trial-"+trials++);continue;
                }
                Click(id=="pilot" && followGuide?"pilot1":id);yield return new WaitForSecondsRealtime(id=="sign"?.85f:id=="edit"||id=="terms"||id=="visit"||id=="manage"||id=="order"?.7f:.25f);
                if(id=="lateShift")Capture("02-followup");
                if(id=="lateShift")ExpectGuide(null);
                if(id=="inspect-customers")ExpectGuide(null);
                if(id=="terms" && trials==0){
                    ExpectGuide(null);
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
                if(id=="pilot"&&trials==1){
                    Capture("07-workshop-result");
                    var deal=Fund.Deal(game.book.fund,game.book.firm);
                    int count=deal.actions.Count;
                    Click("manage");yield return new WaitForSecondsRealtime(.6f);
                    Click("counter");yield return new WaitForSecondsRealtime(.6f);
                    if(game.ActiveShiftPhase!="ready")throw new Exception("Cannot take a shift after releasing a product.");
                    Click("shiftBack");yield return new WaitForSecondsRealtime(.55f);
                    if(game.Mode!="site" || deal.actions.Count!=count)throw new Exception("Leaving a live product opened its old editor or repeated rollout.");
                }
                if(id=="test")Capture("during-trial-"+trials);
                if(id=="edit")Capture("bench-"+trials);if(id=="terms"&&trials==0)Capture("03-cheque");
                if(id=="visit")Capture("site-night");
                if(id=="advance"){Capture("trial-"+trials);trials++;}
            }
            if(game.Mode!="final"||game.book.fund.deals.Any(d=>!d.actions.Any(a=>a.id=="workshop")))throw new Exception("Incomplete season");
            var report=Fund.Report(game.book.fund);if(Math.Abs(report.cash+report.holdings-report.nav)>.12f)throw new Exception("NAV");
            yield return new WaitForSecondsRealtime(.7f);Capture("09-ledger");Click("page");
            Click("again");game.SelectMenu(1);yield return EnterMeetingAfterRestart();ExpectGuide(null);Click("back");yield return new WaitForSecondsRealtime(.5f);
            var mix=new[]{"terms","underbid","promise-autonomy","sign","next","terms","promise-autonomy","sign","decision","expand","manage","op-supplier","next","pass","confirm","next","close","confirm","exit-sell"};
            foreach(var step in mix){
                if(step=="underbid")Click("amount",-47);else Click(step);
                yield return new WaitForSecondsRealtime(step=="sign"?.85f:.36f);
                if(step=="sign" && game.Mode=="financeCounter"){
                    Click("reviseFinance");yield return new WaitForSecondsRealtime(.5f);
                    Click("amount-down");Click("sign");yield return new WaitForSecondsRealtime(.85f);
                }
                if(step=="decision")Capture("10-owner-decision");
                if(step=="expand"){game.KeepCheckSave("ownerReport");Capture("11-owner-result");}
                if(step=="manage")Capture("12-owner-site");
                if(step=="confirm"&&game.Mode=="exit")Capture("13-impact");
            }
            if(game.Mode!="final"||game.book.fund.deals[0].status!="lost"||
                game.book.fund.deals[1].actions.Single(a=>a.id=="decision").release!="expand" || game.book.fund.deals[1].fulfilled ||
                !game.book.fund.deals[1].actions.Any(a=>a.id=="supplier")||game.book.fund.deals[2].status!="passed")
                throw new Exception("Mixed-season branches");
            Click("again");game.SelectMenu(1);yield return EnterMeetingAfterRestart();Click("back");yield return new WaitForSecondsRealtime(.4f);
            for(int i=0;i<3;i++){
                Click("pass");yield return new WaitForSecondsRealtime(.3f);Click("confirm");yield return new WaitForSecondsRealtime(.3f);
                Click("next");yield return new WaitForSecondsRealtime(.3f);
            }
            if(game.Mode!="final"||Fund.Report(game.book.fund).nav!=160f)throw new Exception("All-pass settlement");
            File.WriteAllText(Path.Combine(output,"verified.txt"),"Three signed, three on-site releases, physical trials and mixed exits. Cash "+report.cash+" + equity "+report.holdings+" = "+report.nav+". Rejected low offer, negotiated supply, skipped third deal; all-pass replay 160.");
        }
        IEnumerator ShiftRoute(){
            yield return new WaitForSecondsRealtime(.6f);
            yield return StartCheckedSeason();
            if(Environment.GetCommandLineArgs().Contains("--resume-counter")){
                if(game.Mode!="counter" || game.ActiveShiftPhase!="ready" || game.book.seasonSeed==0)
                    throw new Exception("Could not restore the owned shift.");
                if(Environment.GetCommandLineArgs().Contains("--expect-prior-season") && ClearBatch.Active(game.book.fund))
                    throw new Exception("New batch economics were applied retroactively to an existing season.");
                File.WriteAllText(Path.Combine(output,"roster.txt"),game.ShiftBriefing);
                yield break;
            }
            Click("lateShift");yield return new WaitForSecondsRealtime(.3f);
            var fund=game.book.fund;
            var deal=Fund.Deal(fund,"night");
            Click("shadow");yield return new WaitForSecondsRealtime(.75f);
            Capture("01-arrival");
            if(game.ActiveShiftPhase!="ready")throw new Exception("Clock started while the player was reading the room.");
            if(game.Targets().Any(x=>x.key.StartsWith("teach")))throw new Exception("Unsigned visitor was treated as an employee's manager.");
            Click("shiftBack");yield return new WaitForSecondsRealtime(.5f);
            if(game.Mode!="talk" || fund.time!=Fund.StartTime || deal.evidence.Count!=0)
                throw new Exception("Backing out of a visit consumed time or fabricated evidence.");
            Click("shadow");yield return new WaitForSecondsRealtime(.7f);
            Click("shiftGo");yield return new WaitForSecondsRealtime(.55f);
            game.StartCheckDrag(1);
            for(int step=1;step<=6;step++){
                game.MoveCheckDrag(1,"check1",step/6f);yield return new WaitForSecondsRealtime(.075f);
            }
            Click("shiftPause");yield return new WaitForSecondsRealtime(.35f);
            if(game.ActiveShiftPhase!="paused")throw new Exception("The shift did not pause.");
            Capture("02-planning");
            Click("shiftPause");yield return new WaitForSecondsRealtime(4f);
            Click("rush0");yield return new WaitForSecondsRealtime(3f);
            Capture("03-counter");
            Click("shiftEnd");yield return new WaitForSecondsRealtime(.45f);
            Click("shiftAgain");yield return new WaitForSecondsRealtime(.45f);
            if(game.ActiveShiftPhase!="ready" || deal.evidence.Count!=0)throw new Exception("Retry did not reset an unbooked shift.");
            Click("shiftGo");
            float timeout=Time.realtimeSinceStartup+70;
            while(game.ActiveShiftPhase!="result" && Time.realtimeSinceStartup<timeout)yield return null;
            if(game.ActiveShiftPhase!="result")throw new Exception("Unattended shift never ended.");
            yield return new WaitForSecondsRealtime(.35f);
            Capture("04-field-result");
            Click("shiftBook");yield return new WaitForSecondsRealtime(.6f);
            if(game.Mode!="talk" || deal.actions.Count!=0 || !Fund.HasFieldEvidence(deal) ||
                fund.time!=Fund.StartTime-2 || fund.log.Count(x=>x.type=="fieldVisit")!=1 ||
                game.TryReplyScreenPoint("shadow",out _))throw new Exception("The visit did not file its results exactly once.");
            Click("terms");yield return new WaitForSecondsRealtime(.6f);
            Click("promise-pilot");Click("sign");yield return new WaitForSecondsRealtime(1f);
            Click("counter");yield return new WaitForSecondsRealtime(.75f);
            game.KeepCheckSave("counter");Capture("05-roster");
            File.WriteAllText(Path.Combine(output,"roster.txt"),game.ShiftBriefing);
            var student=game.Targets().Single(x=>x.key=="teach0" || x.key=="teach1");
            Click(student.key);yield return new WaitForSecondsRealtime(.7f);
            if(game.ActiveShiftPhase!="running")throw new Exception("Teaching the employee did not start work.");
            Capture("05-teaching");
            var workingPositions=game.Targets().Where(p=>p.key.StartsWith("rush") || p.key.StartsWith("check"))
                .Select(p=>(Vector2)game.eye.WorldToScreenPoint(p.GetComponent<Collider>().bounds.center)).ToArray();
            if(workingPositions.Length!=4)throw new Exception("Missing work handles.");
            timeout=Time.realtimeSinceStartup+70;
            while(game.ActiveShiftPhase!="result" && Time.realtimeSinceStartup<timeout)yield return null;
            yield return new WaitForSecondsRealtime(.6f);
            var cash=fund.cash;var days=fund.time;
            foreach(var at in workingPositions){
                var hit=game.Pick(at);
                if(hit)throw new Exception("Old work position can trigger a new result action: "+hit.key);
            }
            if(deal.actions.Count!=0)throw new Exception("Shift filed without consent.");
            Capture("05-review");
            Click("shiftBook");yield return new WaitForSecondsRealtime(.55f);
            var booked=deal.actions.Single();
            if(game.Mode!="ownerReport" || !booked.summary.Contains("学会") || days-fund.time!=booked.time || cash-fund.cash!=booked.cost)
                throw new Exception("Accepted shift failed to book the operating result exactly once.");
            Capture("05-record");
            foreach(string key in new[]{"next","pass","confirm","next","pass","confirm","next","close","confirm","exit-sell"}){
                Click(key);yield return new WaitForSecondsRealtime(.5f);
            }
            if(game.Mode!="final" || deal.actions.Count!=1 || deal.exit==null)throw new Exception("Shift did not survive to the season ledger.");
            Capture("06-season");
            File.WriteAllText(Path.Combine(output,"verified.txt"),"Entered from founder dialogue, abandoned, paused and retried the shift; filed a visit and recorded a signed operating shift, then sold at season close. "+booked.summary);
        }
        IEnumerator Drive(){
            var flags=Environment.GetCommandLineArgs();
            var route=flags.Contains("--bakery-check")?CheckBakery():flags.Contains("--freight-check")?CheckFreight():flags.Contains("--legacy-finance-check")?LegacyFinance():flags.Contains("--finance-counter-check")?CheckReturnedFinance():flags.Contains("--finance-check")?CheckFinance(flags.Contains("--reserve")):
                flags.Contains("--yard-check") || flags.Contains("--monday-check")?CheckYard():flags.Contains("--classroom-check")?CheckClassroom():flags.Contains("--morning-check")?CheckMorning():flags.Contains("--opening-check")?CheckOpening():flags.Contains("--night-shop") || flags.Contains("--night-buyer")?NightMeeting():
                flags.Contains("--lot-normal") || flags.Contains("--lot-recall")?TestReturnedUnit():flags.Contains("--filter-shift")?OtherCompanyShift("clear"):flags.Contains("--school-shift")?
                OtherCompanyShift("class"):flags.Contains("--shift-check")?ShiftRoute():Route();
            var steps=new Stack<IEnumerator>();steps.Push(route);
            while(steps.Count>0){
                object step;try{
                    var current=steps.Peek();
                    if(!current.MoveNext()){steps.Pop();continue;}
                    step=current.Current;
                    if(step is IEnumerator inner && !(step is CustomYieldInstruction)){steps.Push(inner);continue;}
                }
                catch(Exception e){Debug.LogError(e);Capture("failure");File.WriteAllText(Path.Combine(output,"failed.txt"),e.ToString());Application.Quit(1);yield break;}
                yield return step;
            }Debug.Log("OLD STREET PLAYER OK");Application.Quit(0);
        }
        IEnumerator OtherCompanyShift(string id)
        {
            yield return new WaitForSecondsRealtime(.6f);
            yield return StartCheckedSeason();
            Click("back");yield return new WaitForSecondsRealtime(.5f);
            while(game.book.firm!=id){
                foreach(string key in new[]{"pass","confirm","next"}){
                    Click(key);yield return new WaitForSecondsRealtime(.5f);
                }
            }
            Click("terms");yield return new WaitForSecondsRealtime(.75f);
            Click(id=="clear"?"promise-autonomy":"promise-channel");Click("sign");yield return new WaitForSecondsRealtime(1f);
            Click("counter");yield return new WaitForSecondsRealtime(.7f);
            var person=game.Targets().Single(x=>x.key=="teach0" || x.key=="teach1");
            Capture("01-roster");Click(person.key);
            yield return new WaitForSecondsRealtime(.7f);Capture("02-working");
            float until=Time.realtimeSinceStartup+70;
            while(game.ActiveShiftPhase!="result" && Time.realtimeSinceStartup<until)yield return null;
            if(game.ActiveShiftPhase!="result")throw new Exception("Signed shift did not end.");
            yield return new WaitForSecondsRealtime(.5f);Capture("03-people");
            Click("shiftBook");yield return new WaitForSecondsRealtime(.5f);
            var action=Fund.Deal(game.book.fund,id).actions.Single(x=>x.id=="shift");
            if(!action.summary.Contains("学会") || game.Mode!="ownerReport")throw new Exception("Company did not record human learning.");
            File.WriteAllText(Path.Combine(output,"verified.txt"),action.summary);
        }
        IEnumerator TestReturnedUnit()
        {
            yield return new WaitForSecondsRealtime(.6f);
            yield return StartCheckedSeason();
            foreach(string key in new[]{"back","pass","confirm","next","talk","engineer","shadow"}){
                Click(key);yield return new WaitForSecondsRealtime(.65f);
            }
            if(game.Mode!="shadow" || !string.IsNullOrEmpty(ClearBatch.ChequeNote(game.book.fund)))
                throw new Exception("The dealer knows the test result before anyone handled a sample.");
            Capture("01-returns");
            int days=game.book.fund.time;
            bool alignedFirst=Environment.GetCommandLineArgs().Contains("--lot-recall");
            for(int attempt=0;attempt<2;attempt++){
                bool aligned=attempt==0?alignedFirst:!alignedFirst;
                if(attempt!=0){Click("shadow");yield return new WaitForSecondsRealtime(.65f);}
                Click("sample");yield return new WaitForSecondsRealtime(.45f);
                Click("seat");yield return new WaitForSecondsRealtime(.45f);
                if(aligned){Click("twist");yield return new WaitForSecondsRealtime(.45f);}
                Click("water");yield return new WaitForSecondsRealtime(3.5f);
                Capture(aligned?"03-retest":"02-loose");
                Click("note");yield return new WaitForSecondsRealtime(.65f);
                if(game.book.fund.time!=days-1)throw new Exception("Returning to the same sample charged a second day.");
            }
            string note=ClearBatch.ChequeNote(game.book.fund);
            if(game.Mode!="talk" || note.Split('\n').Length!=2 ||
                Fund.Deal(game.book.fund,"clear").evidence.Count(x=>x.id=="returns")!=1)
                throw new Exception("The two observed setups did not survive in the same investigation: "+note);
            Capture("03-notebook");
            Click("terms");yield return new WaitForSecondsRealtime(.65f);Capture("04-offer");
            Click("promise-autonomy");Click("sign");yield return new WaitForSecondsRealtime(1f);
            var deal=Fund.Deal(game.book.fund,"clear");
            if(deal.status!="owned")throw new Exception("The matched offer was rejected.");
            if(Environment.GetCommandLineArgs().Contains("--verify-rework")){
                Click("manage");yield return new WaitForSecondsRealtime(.7f);Capture("04-site");
                var cash=game.book.fund.cash;var time=game.book.fund.time;
                Click("rework");yield return new WaitForSecondsRealtime(.55f);
                if(!deal.actions.Any(a=>a.id=="rework") || cash-game.book.fund.cash!=9 || time-game.book.fund.time!=2)
                    throw new Exception("Production rework cost or action was not booked.");
                Capture("04-rework");
            }
            foreach(string key in new[]{"next","pass","confirm","next","close","confirm","exit-sell"}){
                Click(key);yield return new WaitForSecondsRealtime(.5f);
            }
            if(game.Mode!="final" || deal.exit==null)throw new Exception("The inspected investment did not settle.");
            Capture("05-season");
            File.WriteAllText(Path.Combine(output,"verified.txt"),note+"\n"+deal.exit.value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }
    }
}

