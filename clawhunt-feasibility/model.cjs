const fs=require("node:fs")
const assert=require("node:assert/strict")
const a=JSON.parse(fs.readFileSync("assumptions.json"))
function calc(s,mode) {
  const m=mode==="market", p=s.price, f=a.monthlyFixed[mode], n=s.volume
  const rate=m?s.take:1, revenue=p*(1-s.refund)*rate
  const card=p*a.cardPct+a.cardFlat
  const payout=m?(1-s.refund)*(a.payoutFlat+p*(1-rate)*a.payoutPct)+a.activeSeller/s.ordersPerSeller:0
  const labour=s[mode+"Min"]*a.labourPerHour/60, compute=s[mode+"Compute"]
  const loss=p*s.loss, acquisition=s.cac/s.lifetimeOrders
  const beforeCAC=revenue-card-payout-labour-compute-loss
  const contribution=beforeCAC-acquisition
  const breakEven=contribution>1e-8?Math.ceil(f/contribution):null
  const minTake=m?(card+labour+compute+loss+acquisition+(1-s.refund)*(a.payoutFlat+p*a.payoutPct)+a.activeSeller/s.ordersPerSeller)/((1-s.refund)*p*(1+a.payoutPct)):null
  const profit=n*contribution-f
  const result={scenario:s.name,mode,price:p,volume:n,revenue,card,payout,labour,compute,loss,acquisition,beforeCAC,contribution,fixed:f,profit,breakEven,breakEvenGMV:breakEven?breakEven*p:null,minTake,minLifetimeOrders:beforeCAC>0?s.cac/beforeCAC:null,monthlyOpsHours:s[mode+"Min"]*n/60}
  if(breakEven)assert(breakEven*contribution>=f&&(breakEven-1)*contribution<f)
  return result
}
let rows=[]
for(const s of a.scenarios){
  for(const mode of ["direct","market"])rows.push(calc(s,mode))
  const t=calc(s,"market").minTake
  assert(Math.abs(calc({...s,take:t},"market").contribution)<1e-8)
}
const b=a.scenarios[1]
const sensitivity=[{take:.25},{lifetimeOrders:1},{marketMin:12},{price:299},{marketMin:12,take:.25,lifetimeOrders:8},{take:.25,price:299,lifetimeOrders:8,marketMin:12}]
for(const change of sensitivity)rows.push({...calc({...b,...change},"market"),scenario:JSON.stringify(change).replaceAll(","," ").replaceAll('"','')})
const keys=Object.keys(rows[0])
const csv=[keys.join(","),...rows.map(r=>keys.map(k=>typeof r[k]==="number"?+r[k].toFixed(4):r[k]??"NA").join(","))].join("\n")
fs.writeFileSync("economics.csv","\uFEFF"+csv+"\n")
console.log(csv)

