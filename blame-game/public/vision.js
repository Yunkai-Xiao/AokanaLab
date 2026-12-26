// World coordinates, shared by the server and the light drawn on the floor.
export const racks=[-3,4].flatMap(x=>[-4.4,4.4].map(z=>({x,z})))
export function reach(p,dx,dz){
  let limit=p.dx*dx+p.dz*dz < -.16 ? 2.35 : 5.25
  for(const r of racks){
    const rx=r.x-p.x,rz=r.z-p.z
    if(Math.abs(rx)>limit+1.54||Math.abs(rz)>limit+.62)continue
    const x=dx||1e-9,z=dz||1e-9
    const a=(rx-1.54)/x,b=(rx+1.54)/x,c=(rz-.62)/z,d=(rz+.62)/z
    const enter=Math.max(Math.min(a,b),Math.min(c,d))
    if(enter>0&&enter<limit&&enter<=Math.min(Math.max(a,b),Math.max(c,d)))limit=enter
  }
  return limit
}
export function sees(p,o){
  const x=o.x-p.x,z=o.z-p.z,d=Math.hypot(x,z)
  return d===0||d<=reach(p,x/d,z/d)
}
