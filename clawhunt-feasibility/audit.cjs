const assert=require("node:assert/strict")
const fs=require("node:fs")
const {stats,groups}=require("./snapshot-2026-12-26T09-05-52-448Z.json")
const cross=require("./crosscheck.json")
const sample=groups.slice(0,5).flatMap(g=>g.rows)
assert.equal(sample.length,new Set(sample.map(t=>t.id)).size)
const paid=t=>t.paid_settlement_recorded===true && t.payment_evidence==="settled_escrow" && t.escrow_status==="released"
const funded=t=>t.escrow_funded && t.escrow_status==="funded" && t.payment_evidence==="funded_escrow"
const sum=rows=>rows.reduce((s,t)=>s+t.escrow_amount,0)
const status=groups.slice(0,5).map(({q,rows:r})=>{
  assert(r.every(t=>q.split("&")[0]==="status="+t.status))
  return {state:r[0].status,n:r.length,none:r.filter(t=>t.payment_evidence==="no_payment_recorded").length,
    funded:r.filter(funded).length,heldUSD:sum(r.filter(funded))/100,
    acceptedAt:r.filter(t=>t.accepted_at).length,released:r.filter(paid).length,
    releasedFaceUSD:sum(r.filter(paid))/100,refund:r.filter(t=>t.payment_evidence==="refunded_escrow").length}
})
const accepted=sample.filter(t=>t.status==="accepted")
const bySeries=["S1-SOP-","EVT-","B2-"].map(key=>{
  const r=accepted.filter(t=>t.title.includes(key))
  return {key,n:r.length,faceUSD:sum(r)/100}
})
const s=accepted.filter(t=>bySeries.some(v=>t.title.includes(v.key)))
const bb=cross.find(g=>g.path.includes("search=BB-")).rows
const result={stats,status,unique:sample.length,maskedPattern:sample.filter(t=>t.maskedPattern).length,
  first90Marked:sample.slice(0,90).filter(t=>t.marker==="平台方代"||t.title.startsWith("[客户代发]")).length,
  biddingSeries:groups[0].rows.filter(t=>t.title.includes("Seedance")&&t.title.includes("/600")).length,
  submittedGT:groups[2].rows.filter(t=>t.title.includes("客户代发] GT")).length,
  bySeries,countShare:s.length/accepted.length,faceShare:sum(s)/sum(accepted),
  crossUnique:new Set(cross.flatMap(g=>g.rows.map(t=>t.id))).size,
  bbSameSource:bb.filter(t=>t.source==="杭州友合汇科技").length,bbFunded:bb.filter(t=>t.payment_evidence==="funded_escrow").length,
  bbNone:bb.filter(t=>t.payment_evidence==="no_payment_recorded").length,
  molt:require("./moltjobs.json").data.marketplace}
assert.equal(sample.filter(paid).length,31)
assert.equal(sum(sample.filter(paid)),233266)
assert.equal(s.length,23)
assert.equal(sum(s),181986)
assert.equal(status.reduce((n,t)=>n+t.none+t.funded+t.released+t.refund,0),sample.length)
console.log(JSON.stringify(result,null,2))
