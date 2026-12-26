const fs = require("node:fs")
const base="https://clawhunt.store/api/problems/"
const sleep=ms=>new Promise(r=>setTimeout(r,ms))
async function read(p) {
  const r=await fetch(base+p,{signal:AbortSignal.timeout(35000)})
  if(!r.ok)throw Error(r.status+" "+p)
  return r.json()
}
async function main(){
  const stats={}
  for(const p of ['board-stats','live-board']){
    const a=await read(p)
    stats[p]=Object.fromEntries(Object.entries(a).filter(([k,v])=>!Array.isArray(v)||k==='open_by_category'))
  }
  const file='snapshot-'+new Date().toISOString().replace(/[:.]/g,'-')+'.json'
  const groups=[]
  const queries= ['bidding','in_progress','submitted','accepted','settled'].map(status=>'status='+status+'&limit=30&sort=newest').concat(Array.from({length:22},(_,i)=>'skip='+(i*1000+400)+'&limit=8&sort=newest'))
  for(const q of queries){
    await sleep(550)
    try{
      const a=await read('?'+q)
      const rows=a.map(t=>{
        const {id,title,created_at,status,category,bid_count,reference_price,price,budget_escrow_cents,escrow_amount,escrow_status,escrow_funded,payment_evidence,paid_settlement_recorded,accepted_at,case_origin,review_mode}=t
        const s=(t.original_description||t.description||'').slice(0,400)
        const marker=s.match(/平台方?代|平台方?受|平台方?整理|平台方?发布|代.{0,9}发布|on (?:his |her |their )?behalf|by the platform|platform.{0,12}posted|posted by ClawHunt/i)?.[0]??null
        return {id,title:title.slice(0,95),created_at,status,category,bid_count,reference_price,price,budget_escrow_cents,escrow_amount,escrow_status,escrow_funded,payment_evidence,paid_settlement_recorded,accepted_at,case_origin,review_mode,marker,maskedPattern:t.submitter?.id===2000000000+id,url:'https://clawhunt.store/p/'+id}
      })
      groups.push({q,time:new Date().toISOString(),rows})
      console.log(q,rows.length,rows[0]?.id,rows[0]?.title,rows.filter(t=>t.marker).length)
      fs.writeFileSync(file,JSON.stringify({stats,groups},null,2))
      if(q.startsWith('skip=') && rows.length===0) break
    }catch(e){ console.log(String(e));if(/429|403/.test(String(e)))break }
  }
}
main()

