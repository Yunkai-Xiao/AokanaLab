using System;
using UnityEngine;

namespace FirstCheque
{
    public sealed partial class ChequeSheet
    {
        Action storeQuote;
        Action<string> quoteNotice;
        GameObject capitalLeft,meetingLeft,quoteRight,capitalRight,firmAttachment,schoolCallPage;
        GameObject[] ticketMarks;
        TextMesh budgetInk,remainingInk,savedInk,previewInk,evidenceInk,phoneInk,voteInk,schoolReplyInk,schoolCashInk;
        float shownAmount=float.NaN,shownShare,shownSavedAmount,shownSavedShare;
        string shownPromise,shownSavedPromise;
        bool shownRead,capitalDirty=true;
        string LotUnit=>firm.id=="clear"?"批":"组";
        bool SchoolKnown=>draft.fund.schoolPurchaseRead || Fund.Deal(draft.fund,"class").evidence.Exists(e=>e.id=="employers");

        GameObject Section(string title,Action layOut){
            int start=transform.childCount;layOut();int count=transform.childCount-start;
            var group=new GameObject(title);group.transform.SetParent(transform,false);
            for(int n=0;n<count;n++)transform.GetChild(start).SetParent(group.transform,false);
            return group;
        }
        void SetCapitalLeaf(int leaf,bool persist=true){
            draft.capitalLeaf=Mathf.Clamp(leaf,0,3);
            bool notes=draft.capitalLeaf==1,attachment=draft.capitalLeaf>=2;
            capitalLeft.SetActive(!notes);meetingLeft.SetActive(notes);
            quoteRight.SetActive(!attachment);capitalRight.SetActive(attachment);
            capitalDirty=true;if(persist)storeQuote?.Invoke();
        }
        void CapitalAllocation(){
            var order=Financing.Terms(firm.id);
            Text("order heading","这笔钱怎么花",54,39,30,Ink,true);
            Text("order for",firm.name,386,54,18,Pine,true,TextAnchor.UpperRight);
            Text("base heading","买股份的钱",39,118,17,Pine,true);
            Text("base cost",order.core+"万元",385,117,19,Ink,true,TextAnchor.UpperRight);
            Text("base use",Wrap(order.purpose,20),39,148,16,Ink);
            Text("additional heading",firm.id=="clear"?"再排几批货？":firm.id=="night"?"再派几组人去门店？":"再开几组企业班？",39,205,21,Ink,true);
            Text("price per lot",order.lotCost+"万元／"+LotUnit,386,207,16,Pine,true,TextAnchor.UpperRight);
            Text("additional use",order.lot,39,233,15,Faded);
            var spoken=deal.conversation;
            var prior=spoken==null?null:Array.Find(firm.commitments,t=>t.id==spoken.approach);
            Text("会上的意向",prior==null?"你们还没谈过投后要做什么。":"会上提过　"+prior.label,39,251,14,Pine);
            ticketMarks=new GameObject[order.lots+1];
            float width=348f/ticketMarks.Length;
            for(int n=0;n<ticketMarks.Length;n++){
                int qty=n;float x=39+n*width;
                Block(x,274,width-2,48,0,Tone("#E3D1A1"),2);
                Block(x+2,276,width-6,43,-1,Tone("#F8E9BA"),2);
                Stroke(x+4,280,x+width-7,280,1,-2,Ochre);
                ticketMarks[n]=Block(x+3,310,width-8,7,-3,Pine);
                Text("排期联 "+n,n+LotUnit,x+(width-2)/2,287,16,Ink,true,TextAnchor.UpperCenter);
                var tab=Hit(n==0?"fundBase":"fundBatch"+n,n==0?"只付原合同首款":"拨款预订"+n+LotUnit,x,272,width-2,52,()=>SetLots(qty));
                tab.turn=step=>SetLots(Mathf.Clamp(Financing.LotsFor(firm.id,draft.amount)+step,0,order.lots));
            }
            budgetInk=Text("拨款合计","",39,337,15,Ink);
            remainingInk=Text("下一笔投资可用现金","",39,373,22,Pine,true);
            Block(39,410,348,1,0,Rule);
            savedInk=Text("夹存报价比较","",39,423,15,Ink);
            Pad("pinQuote",39,475,166,37,"留一份作比较",PinCapital,false);
            Pad("swapQuote",215,475,172,37,"换回另一份",SwapCapital,false);
            Pad("capitalOrder",39,529,166,38,"查看订单",()=>SetCapitalLeaf(draft.capitalLeaf==2?0:2),false);
            Pad("capitalNotes",215,529,172,38,"回看当时的话",()=>SetCapitalLeaf(1),false);
            if(Financing.CanCallSchool(draft.fund) || firm.id=="clear" || firm.id=="class"){
                phoneInk=Text("采购来电","",214,590,16,Pine,true,TextAnchor.MiddleCenter);
                Hit("callSchool","打给见习社的采购联系人",39,572,348,33,CallProcurement);
            }else{
                Text("排期联操作","点排期联选数量，也可按住拖动。",39,579,14,Faded);
            }
        }
        void Procurement(){
            firmAttachment=Section("本轮采购附件",CompanyAttachment);
            schoolCallPage=Section("园区采购回话",SchoolCallback);
            Pad("capitalQuote",710,567,286,43,"回到"+firm.name+"的报价单",()=>SetCapitalLeaf(0),true);
        }
        void CompanyAttachment(){
            var order=Financing.Terms(firm.id);
            Text("采购附件标题","采购附件",451,38,31,Ink,true);
            Text("参考来源",Wrap(order.document,31),452,85,17,Pine,true);
            Block(452,122,545,2,0,Ink);
            Text("核过的订单","已经核到哪一步",452,138,18,Pine,true);
            evidenceInk=Text("核过的凭据","",452,170,17,Ink);
            Text("创始人说",firm.founder+"愿意签的条件",452,282,19,Pine,true);
            Text("签字条件",Wrap("“"+order.founderLine+"”",31),452,312,16,Ink);
            Text("表决条款","员工预留"+order.optionPool+"%　创始团队须保住"+order.control+"%表决权",452,373,16,Pine,true);
            Block(452,399,545,1,0,Rule);
            Text("本报价演算","照手上这张支票",452,418,18,Pine,true);
            previewInk=Text("本报价明细","",452,450,16,Ink);
            Text("订单回收顺序","订单回款先还垫款，余下按股份分。\n货没交够，垫出去的钱可能收不齐。",452,502,16,Pine);
        }
        void SchoolCallback(){
            bool nextFirm=firm.id!="class";
            Text("回电抬头","园区回电",451,38,31,Ink,true);
            Text("订单归属","见习社 · 园区企业培训采购单",452,88,18,Pine,true);
            Block(452,122,545,2,0,Ink);
            Text("来电人","园区人事采购员",452,148,19,Pine,true);
            schoolReplyInk=Text("采购员的原话","",452,189,18,Ink);
            Block(452,303,545,1,0,Rule);
            Text("投资人的盘算",nextFirm?"签完"+firm.name+"，还够投见习社吗？":"这份采购单要垫多少钱？",452,328,22,Ink,true);
            schoolCashInk=Text("预留现金核对","",452,383,18,Ink);
            Text("可调整的支票",nextFirm?"拨左页的排期联，可试算另一笔"+firm.name+"报价。":"拨左页的排期联，可调整要订的企业班。",452,505,16,Pine);
        }
        string SchoolCashComparison(CapitalMandate current,int lots){
            float remaining=cash-draft.amount;
            string balance=remaining>=0?"基金还剩"+FloorGame.Money(remaining)+"元。":"基金现金还差"+FloorGame.Money(-remaining)+"元。";
            if(firm.id=="class")
                return "见习社首期认股"+current.core+"万元，追加"+lots+"组企业班。\n"
                    +"订单垫款"+FloorGame.Money(lots*current.lotCost)+"元。"+balance;
            int first=Financing.Terms("class").core;
            float afterBoth=remaining-first;
            string result=afterBoth>=0?"留够后还有"+FloorGame.Money(afterBoth)+"元。":"照这张支票，还差"+FloorGame.Money(-afterBoth)+"元。";
            return "手头"+FloorGame.Money(cash)+"元，"+firm.name+"报价"+FloorGame.Money(draft.amount)+"元。\n"
                +balance+"\n见习社首期要"+first+"万元。"+result;
        }
        bool HasSavedQuote=>draft.savedQuoteFirm==firm.id && draft.savedQuoteAmount>0;
        void SetLots(int lots){
            draft.amount=Financing.AmountFor(firm.id,lots);storeQuote?.Invoke();
            capitalDirty=true;quoteNotice?.Invoke("");
        }
        void PinCapital(){
            draft.savedQuoteFirm=firm.id;draft.savedQuoteAmount=draft.amount;draft.savedQuoteShare=draft.share;draft.savedQuotePromise=draft.promise;
            capitalDirty=true;storeQuote?.Invoke();quoteNotice?.Invoke("这份报价已夹好。可以改一张，随时换回来。");
        }
        void SwapCapital(){
            if(!HasSavedQuote){quoteNotice?.Invoke("先夹存一份报价，就能来回比较。");return;}
            var amount=draft.amount;var equity=draft.share;var pledge=draft.promise;
            draft.amount=draft.savedQuoteAmount;draft.share=draft.savedQuoteShare;draft.promise=draft.savedQuotePromise;
            draft.savedQuoteAmount=amount;draft.savedQuoteShare=equity;draft.savedQuotePromise=pledge;
            capitalDirty=true;storeQuote?.Invoke();quoteNotice?.Invoke("两份报价已对调，右页是现在准备递交的一份。");
        }
        void CallProcurement(){
            if(!Financing.CanCallSchool(draft.fund)){quoteNotice?.Invoke("本季已没有余下的工作日打这通电话。");return;}
            var answer=Financing.CallSchool(draft.fund);
            storeQuote?.Invoke();capitalDirty=true;
            if(answer.ok)SetCapitalLeaf(3);
            quoteNotice?.Invoke(answer.ok?"采购答复已经夹进附件。":answer.message);
        }
        void RefreshCapitalInk(){
            if(!capitalDirty && shownAmount==draft.amount && shownShare==draft.share && shownPromise==draft.promise &&
                shownSavedAmount==draft.savedQuoteAmount && shownSavedShare==draft.savedQuoteShare && shownSavedPromise==draft.savedQuotePromise &&
                shownRead==SchoolKnown)return;
            capitalDirty=false;shownAmount=draft.amount;shownShare=draft.share;shownPromise=draft.promise;
            shownSavedAmount=draft.savedQuoteAmount;shownSavedShare=draft.savedQuoteShare;shownSavedPromise=draft.savedQuotePromise;
            shownRead=SchoolKnown;
            var order=Financing.Terms(firm.id);int qty=Financing.LotsFor(firm.id,draft.amount);
            float allocated=Financing.AmountFor(firm.id,qty);
            decimal votes=order.FounderAfter(draft.share);
            voteInk.text="团队还剩 "+votes.ToString("0.0")+"% 投票权，至少要 "+order.control+"%";
            voteInk.color=votes<order.control?Rust:Pine;
            for(int i=0;i<ticketMarks.Length;i++)ticketMarks[i].SetActive(draft.amount>=order.core && i==qty);
            float reserve=draft.amount-allocated;
            budgetInk.text=draft.amount<order.core?"首期款还差"+FloorGame.Money(order.core-draft.amount)+"元。":
                "买股份 "+order.core+"万　垫款"+(qty*order.lotCost)+"万"+(reserve>0?"　待退还 "+FloorGame.Money(reserve):"");
            remainingInk.text=draft.amount<=cash?"签后手里剩 "+FloorGame.Money(cash-draft.amount)+"元":"手头现金还差 "+FloorGame.Money(draft.amount-cash)+"元";
            if(HasSavedQuote){
                var savedTerm=Array.Find(firm.commitments,v=>v.id==draft.savedQuotePromise);
                savedInk.text="留存报价　"+FloorGame.Money(draft.savedQuoteAmount)+" ／ "+draft.savedQuoteShare+"%　"+(savedTerm?.label??"未写承诺")+"\n"+
                    "签那份剩 "+FloorGame.Money(cash-draft.savedQuoteAmount)+"元 · 追加 "+Financing.LotsFor(firm.id,draft.savedQuoteAmount)+LotUnit;
            }else savedInk.text="想比较两种投法？\n留一份报价，再改金额或股份。";
            bool school=draft.capitalLeaf==3 && SchoolKnown;
            firmAttachment.SetActive(!school);schoolCallPage.SetActive(school);
            evidenceInk.text=Wrap(Financing.Evidence(draft.fund,firm.id),31);
            if(school){
                schoolReplyInk.text=Wrap(Financing.SchoolNote(draft.fund),28);
                schoolCashInk.text=SchoolCashComparison(order,qty);
            }
            previewInk.text=Wrap(Financing.Preview(draft.fund,firm.id,draft.amount,draft.share),33);
            if(phoneInk)phoneInk.text=SchoolKnown?"听筒　重听企业采购答复（已查）":"听筒　打给见习社采购方（占1天）";
        }
    }

    public partial class FloorGame
    {
        void ReturnedFinancing(){
            if(!Financing.Active(S) || D.financingCounter<=0){Goto("terms");return;}
            Prepare("office","counter",C.id);
            var original=Array.Find(C.commitments,p=>p.id==D.financingPromise);
            var slip=Paper("退回的融资计划",new Vector3(0,1.30f,.10f),2.12f,1.17f,"");
            Print(slip,C.name+"　待改报价",0,.36f,.159f);
            Print(slip,Money(D.financingAmount)+"元　换"+D.financingEquity+"%",0,.05f,.201f);
            Print(slip,original?.label??"未写承诺",0,-.29f,.157f);
            Item("reviseFinance","pen",D.financingCounter==2?"接着改这一份":"花1天再谈这份报价",1.53f,-.26f,()=>{
                bool first=D.financingCounter==1;var result=Fund.ReviseFinancing(S);
                if(!result.ok){Notice(result.message);return;}
                if(first){
                    book.reply=C.id;book.amount=D.financingAmount;book.share=D.financingEquity;book.promise=D.financingPromise;book.capitalLeaf=0;
                }
                Goto("terms");
            },1.62f);
            Item("leaveFinance","envelope","收回报价，离开会场",-1.58f,-.16f,LeaveNight,1.48f);
            Say(C.founder,D.reason);StartCoroutine(ReturnOffer(slip));
        }
    }
}
