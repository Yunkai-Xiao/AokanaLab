const fs=require("node:fs")
const base="https://clawhunt.store/api/problems/"
const queries=['status=in_progress','status=submitted','status=accepted','search=GT','search=BB-','created_before=2026-12-19T00%3A00%3A00.000Z','created_before=2026-12-01T00%3A00%3A00.000Z','created_before=2026-11-01T00%3A00%3A00.000Z']
async function main(){
const samples=[]
const file="crosscheck-"+new Date().toISOString().replace(/[:.]/g,"-")+".json"
for(const q of queries){
const path='?limit=10&description_chars=400&locale=zh-CN&'+q
const r=await fetch(base+path,{signal:AbortSignal.timeout(35000)})
if(!r.ok)break
const rows=(await r.json()).map(t=>{
const {id,title,created_at,status,payment_evidence}=t
const d=(t.description||'').slice(0,400)
return {id,title:title.slice(0,85),created_at,status,payment_evidence,disclosure:d.match(/.{0,5}(?:平台方代|代发|平台受|代客户|由平台|代采购方|委托平台|采购方名称).{0,16}/)?.[0]??null,source:d.match(/杭州友合汇科技|[\u4e00-\u9fa5]{2,12}科技有限公司|采购方名称已隐去/)?.[0]??null,url:'https://clawhunt.store/p/'+id}
})
samples.push({path,rows})
fs.writeFileSync(file,JSON.stringify(samples,null,2))
console.log(q,rows[0]?.id,rows[0]?.title,rows[0]?.source,rows[0]?.disclosure)
await new Promise(r=>setTimeout(r,700))
}
}
main()

