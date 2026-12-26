const B=window.BABYLON,V=B.Vector3
export const colors=['#ff5825','#24e0d9','#ff559d','#b5f154','#9381ff','#ffb936','#48aaff','#e7f3ff']
export function group(parent,x=0,y=0,z=0){
 const g=new B.TransformNode('joint',parent?.getScene())
 g.parent=parent;g.position.set(x,y,z);return g
}
const vertex=`
precision highp float;
attribute vec3 position;
attribute vec3 normal;
attribute vec4 color;
uniform mat4 viewProjection;
#include<instancesDeclaration>
varying vec3 N,P;
varying vec4 C;
void main(){
 #include<instancesVertex>
 vec4 p=finalWorld*vec4(position,1.);
 gl_Position=viewProjection*p;
 N=normalize(mat3(finalWorld)*normal);
 P=p.xyz;C=color;
}`
const fragment=`
precision highp float;
varying vec3 N,P;
varying vec4 C;
uniform vec3 eye,accent;
uniform float time,ghost;
float noise(vec2 p){
 vec3 h=fract(p.xyx*vec3(.1031,.11369,.13787));
 h+=dot(h,h.yzx+19.19);
 return fract((h.x+h.y)*h.z);
}
void main(){
 vec3 v=normalize(eye-P),n=normalize(N);
 float rim=pow(max(0.,1.-abs(dot(n,v))),2.4);
 float mode=C.w;
 if(ghost>.0){
   float scan=step(.74,fract(P.y*43.+time*2.));
   float k=.18+.85*rim+.14*scan+.17*step(2.5,mode);
   vec3 tint=ghost>2.5?vec3(1.,.42,.055):mix(vec3(.08,.39,1.),vec3(.29,.96,1.),ghost-1.);
   float alpha=ghost>2.5?.175:eye.y>5.?.095:.15;
   gl_FragColor=vec4(tint*k+(ghost>2.5?vec3(.9,.29,.06):vec3(.18,.52,.66))*rim,alpha*(.84+1.52*rim+.5*scan));
   return;
 }
 vec3 r=reflect(-v,n);
 vec3 base=mode>1.5&&mode<3.5?accent:C.rgb;
 vec3 sun=normalize(vec3(-.72,.98,-.45));
 vec3 key=vec3(.63,.74,.91)*max(dot(sun,n),0.);
 vec3 sky=mix(vec3(.08,.12,.20),vec3(.26,.35,.48),n.y*.5+.5);
 vec3 fill=vec3(1.,.36,.10)*max(0.,dot(n,normalize(vec3(.9,-.15,-.6))))*.59;
 float highlight=pow(max(0.,dot(r,sun)),32.);
 float strip=pow(max(0.,dot(r,normalize(vec3(.52,.22,.85)))),8.);
 vec3 spec=vec3(.71,.84,.99)*highlight*.9+vec3(.23,.67,1.)*strip*.75;
 vec3 col=base*(sky+key+fill)+spec*.52;
 col+=vec3(.16,.58,.94)*rim*(.36+max(0.,n.x)) + vec3(1.,.43,.16)*rim*max(0.,-n.x);
 if(mode>.5&&mode<1.5){
   float band=smoothstep(.015,.095,r.y);
   col=mix(vec3(.012,.022,.04),vec3(.08,.21,.30),band);
   col+=vec3(.32,.68,1.)*pow(max(0.,1.-abs(r.y-.11)),32.)*.55+spec+rim*.37;
   col+=vec3(1.,.39,.15)*pow(max(0.,dot(r,normalize(vec3(-.79,.25,-.51)))),17.);
 }
 if(mode>2.5)col=base*1.6+vec3(.24);
 else{
   col*=.97+.052*noise(gl_FragCoord.xy);
   col+=vec3(1.,.55,.23)*pow(max(0.,dot(n,normalize(vec3(.68,.25,.76)))),6.)*.9;
   col=col/(.89+.23*col);
 }
 gl_FragColor=vec4(col,1.);
}`
function shader(scene,accent,ghost){
 const mat=new B.ShaderMaterial('enamel',scene,{vertexSource:vertex,fragmentSource:fragment},{
  attributes:['position','normal','color'],uniforms:['world','viewProjection','eye','accent','time','ghost'],needAlphaBlending:ghost>0
 })
 mat.setColor3('accent',B.Color3.FromHexString(accent));mat.setFloat('ghost',ghost)
 mat.backFaceCulling=false
 if(ghost){mat.alphaMode=B.Engine.ALPHA_ADD;mat.disableDepthWrite=true}
 return mat
}
// Loft tapered hard-surface shells. Each profile is [height, half-width, half-depth, forward, lateral].
class Hull{
 constructor(detail){this.detail=detail;this.p=[];this.n=[];this.i=[];this.c=[]}
 shell(paint,levels,facets=12,shape=.72){
  let mode=0
  if(paint==='team'){paint='#ffffff';mode=2}
  if(paint==='lamp'){paint='#ffffff';mode=3}
  if(paint==='glass'){paint='#0f2236';mode=1}
  if(paint[0]==='!'){paint=paint.slice(1);mode=4}
  const color=B.Color3.FromHexString(paint),n=facets>10&&!this.detail?8:facets
  const sp=x=>Math.sign(x)*Math.abs(x)**shape
  function point(l,j){
   const [y,w,d,z=0,x=0]=l,t=(j+.5)*2*Math.PI/n
   return new V(x+w*sp(Math.sin(t)),y,z+d*sp(Math.cos(t)))
  }
  const add=(v,norm)=>{
   this.p.push(v.x,v.y,v.z);this.n.push(norm.x,norm.y,norm.z);this.c.push(color.r,color.g,color.b,mode)
  }
  for(let k=1;k<levels.length;k++){
   const a=levels[k-1],b=levels[k]
   for(let j=0;j<n;j++){
    const v=point(a,j),w=point(a,j+1),r=point(b,j),s=point(b,j+1)
    const normal=V.Cross(w.subtract(v),r.subtract(v)).normalize()
    const ix=this.p.length/3
    if(this.detail&&facets>=10){
     const left=V.Cross(w.subtract(point(a,j-1)),r.subtract(v)).normalize()
     const right=V.Cross(point(a,j+2).subtract(v),s.subtract(w)).normalize()
     const blend=mode===1?1:.66
     const l=V.Lerp(normal,left,blend).normalize(),u=V.Lerp(normal,right,blend).normalize()
     add(v,l);add(w,u);add(r,l);add(s,u)
    }else for(const q of [v,w,r,s])add(q,normal)
    this.i.push(ix,ix+1,ix+2,ix+2,ix+1,ix+3)
   }
  }
  for(const e of [0,levels.length-1]){
   const norm=new V(0,e?1:-1,0),ix=this.p.length/3
   for(let j=0;j<n;j++)add(point(levels[e],j),norm)
   for(let j=1;j<n-1;j++)this.i.push(ix,ix+j,ix+j+1)
  }
 }
 band(c,x,y,z,w,h,d,n=8){
  this.shell(c,[[y-h/2,w,d,z,x],[y+h/2,w,d,z,x]],n,.43)
 }
 mesh(scene,parent,mat){
  const obj=new B.Mesh('plate',scene),data=new B.VertexData()
  data.positions=this.p;data.normals=this.n;data.colors=this.c;data.indices=this.i
  data.applyToMesh(obj);obj.material=mat;obj.parent=parent;obj.isPickable=false;obj.hasVertexAlpha=false
  return obj
 }
}
const black='#0f1824',iron='#263547',slate='#425261',white='#c1cbd2',gray='#738394',ice='!#66eaff'
function helmet(h){
 h.shell(black,[[-.15,.108,.115],[-.08,.149,.15],[.105,.15,.143],[.18,.115,.117]],20)
 h.shell('glass',[[-.07,.14,.16,.024],[-.03,.165,.186,.021],[.052,.171,.195,.017],[.094,.16,.175,.012]],30,.79)
 h.shell(white,[[.072,.179,.212,.007],[.098,.18,.205,.004],[.154,.155,.17,-.009],[.193,.111,.127,-.02],[.207,.049,.074,-.024]],20)
 h.shell(iron,[[.07,.184,.215,.01],[.083,.183,.215,.01]],20)
 h.shell('team',[[.083,.056,.219,.006],[.146,.049,.186,-.002],[.194,.04,.135,-.016],[.21,.033,.079,-.018]],12)
 h.shell('lamp',[[.021,.164,.197,.022],[.028,.164,.197,.022]],24,.84)
 h.shell(iron,[[-.159,.088,.114,.077],[-.12,.118,.161,.048],[-.066,.148,.157,.034],[-.044,.155,.148,.02]],16,.56)
 h.shell(black,[[-.132,.062,.034,.182],[-.079,.088,.028,.189],[-.056,.046,.025,.19]],8)
 for(const s of [-1,1]){
  h.band(black,s*.165,.006,-.029,.032,.164,.096)
  h.band(slate,s*.187,.012,-.035,.022,.111,.065)
  h.band('team',s*.196,.011,-.026,.016,.073,.047)
  h.shell(white,[[-.153,.022,.041,.144,s*.073],[-.115,.032,.069,.128,s*.118],[-.038,.022,.064,.095,s*.149],[.018,.016,.046,.051,s*.164]],8)
  if(h.detail){
   h.band(black,s*.184,.064,.032,.013,.084,.014)
   h.band(ice,s*.169,-.053,.135,.012,.015,.02)
   for(let i=0;i<4;i++)h.band(gray,s*(.014+i*.012),-.1,.219,.003,.029,.003)
   h.band(iron,s*.14,.13,-.079,.014,.06,.052)
   for(let i=0;i<3;i++)h.band(black,s*.131,.146,-.052+i*.027,.019,.008,.008)
  }
 }
 if(h.detail){
  h.band(black,.19,.128,-.089,.009,.224,.012)
  h.band('lamp',.19,.24,-.089,.009,.016,.012)
  h.band(iron,0,.116,.209,.032,.025,.007)
  h.band(ice,0,.116,.218,.017,.005,.003)
 }
}
function torso(h){
 h.shell(black,[[.01,.19,.122],[.136,.158,.106],[.4,.239,.139],[.52,.236,.136],[.57,.122,.11]])
 h.shell(iron,[[.49,.122,.12],[.66,.108,.104]])
 h.shell(white,[[.507,.177,.143],[.567,.148,.138],[.595,.135,.126]])
 for(let i=0;i<3;i++)h.shell(i===0?slate:iron,[[.064+i*.079,.166,.123],[.126+i*.079,.171,.13],[.141+i*.079,.156,.122]])
 h.shell(black,[[-.015,.19,.137],[.065,.194,.143]],12,.44)
 h.band(gray,0,.027,.145,.063,.062,.018)
 h.band(black,0,.027,.159,.039,.038,.012)
 for(const s of [-1,1]){
  h.shell(white,[[.262,.072,.037,.108,s*.089],[.38,.125,.052,.115,s*.128],[.489,.116,.045,.121,s*.132],[.543,.067,.048,.088,s*.161]],8,.42)
  h.shell('team',[[.303,.075,.009,.155,s*.104],[.363,.102,.01,.169,s*.125],[.396,.104,.011,.174,s*.121]],8,.52)
  h.band(black,s*.185,.06,.046,.045,.137,.067)
  h.band(iron,s*.193,.074,.061,.044,.085,.061)
  h.band('team',s*.192,.09,.122,.033,.019,.004)
  h.band(iron,s*.17,.44,-.127,.088,.24,.091)
  h.band('lamp',s*.174,.454,-.22,.049,.026,.006)
  if(h.detail){
   h.band(iron,s*.157,.528,.14,.032,.065,.04)
   h.band(black,s*.158,.531,.18,.021,.026,.008)
   for(let j=0;j<5;j++)h.band(black,s*(.132+.016*j),.449,.171,.004,.02,.005)
   for(let j=0;j<3;j++)h.band(slate,s*.105,.089+j*.079,.12,.043,.016,.009)
  }
 }
 h.band(iron,0,.388,.18,.051,.205,.025)
 h.band('lamp',0,.42,.209,.019,.088,.008)
 h.band(black,0,.363,-.176,.114,.404,.102)
 h.band('team',0,.381,-.274,.09,.276,.012)
 h.band(ice,0,.412,-.288,.036,.118,.008)
}
function arm(h,s){
 h.shell(black,[[-.355,.073,.07],[-.218,.085,.082],[-.057,.103,.103],[.03,.083,.096]])
 h.shell('team',[[-.145,.117,.117,0,s*.023],[-.046,.13,.132,0,s*.014],[.042,.115,.122],[.092,.078,.088]],12)
 h.shell(white,[[-.039,.132,.135,0,s*.014],[.027,.126,.13],[.082,.096,.112],[.101,.064,.081]],12)
 h.band(iron,0,-.227,0,.086,.076,.088)
 if(h.detail){
  h.band(black,s*.092,-.067,.112,.044,.047,.018)
  for(let i=-1;i<=1;i++)h.band(ice,s*.092+i*.018,-.068,.133,.004,.026,.003)
  h.band(iron,s*.102,-.08,0,.014,.069,.07)
  h.band(gray,0,-.285,0,.076,.02,.076)
 }
}
function forearm(h){
 h.shell(iron,[[-.304,.066,.062],[-.132,.108,.095],[-.03,.089,.089],[.034,.06,.06]])
 h.shell(white,[[-.267,.082,.077],[-.113,.115,.105],[-.076,.108,.093]],10,.52)
 h.band(black,0,-.277,0,.079,.046,.076)
 h.band('lamp',0,-.273,0,.081,.014,.08)
 h.band(black,0,-.388,.02,.069,.167,.078)
 if(h.detail)for(let j=0;j<4;j++)h.band(slate,0,-.324-j*.035,.067,.063,.029,.04)
}
function thigh(h){
 h.shell(black,[[-.469,.084,.086],[-.24,.112,.111],[-.079,.123,.125],[.054,.096,.112]])
 h.shell(slate,[[-.388,.083,.074,.029],[-.148,.111,.095,.034],[-.117,.102,.082,.041]],10,.6)
 h.band(black,0,-.19,0,.123,.037,.129)
 h.band('team',0,-.242,.126,.067,.029,.012)
}
function shin(h){
 h.shell(iron,[[-.435,.069,.072],[-.222,.094,.113,-.024],[-.027,.092,.087]])
 h.shell(white,[[-.35,.069,.046,.052],[-.127,.088,.061,.059],[.014,.101,.056,.072],[.056,.081,.05,.069]],10)
 h.band(black,0,-.043,.111,.078,.101,.034)
 h.band('team',0,-.15,0,.093,.054,.122)
 h.band(black,0,-.454,.055,.098,.119,.167)
 h.band(slate,0,-.491,.051,.102,.048,.172)
 h.band('lamp',0,-.446,-.112,.072,.018,.008)
}
export function factory(scene){
 const templates=new Map(),materials=new Map()
 function plate(parent,key,mat,builder,detail){
  const tag=key+mat.name+detail
  if(templates.has(tag)){
   const o=templates.get(tag).createInstance('skin')
   o.parent=parent;return
  }
  const hull=new Hull(detail);builder(hull)
  const mesh=hull.mesh(scene,parent,mat)
  templates.set(tag,mesh)
 }
 function make(id,ghost=0,detail=false){
  const matKey=ghost?'trace'+ghost:'runner'+id
  if(!materials.has(matKey)){
   const m=shader(scene,colors[id],ghost);m.name=matKey;materials.set(matKey,m)
  }
  const mat=materials.get(matKey)
  const root=group(null),hip=group(root,0,.99,0),head=group(hip,0,.764,.024)
  if(detail){head.scaling.setAll(.88);head.position.y=.731}
  function joint(parent,k,x,y,z,shape){
    const a=group(parent,x,y,z)
    plate(a,k,mat,shape,detail);return a
  }
  plate(hip,'body',mat,torso,detail);plate(head,'head',mat,helmet,detail)
  const limbs=[-1,1].map(s=>{
   const shoulder=joint(hip,'arm'+s,.291*s,.469,0,h=>arm(h,s))
   const elbow=joint(shoulder,'fore',0,-.338,0,forearm)
   const leg=joint(hip,'thigh',.114*s,0,0,thigh)
   const knee=joint(leg,'calf',0,-.463,0,shin)
   return {s,shoulder,elbow,leg,knee}
  })
  let stride=id,impact=0
  function animate(dt,t,v,dash,hit,pulse){
   const run=Math.min(1,v/5.5)
   stride+=dt*v*2.65
   impact=pulse?1:Math.max(0,impact-dt*4)
   hip.position.y=.985+Math.sin(t*2.3+id)*.006-run*(.073+.052*Math.sin(stride*2))-(dash?.17:0)
   hip.rotation.x=hit?-.46:dash?.66:.048+run*.24
   hip.rotation.y=run*.126*Math.sin(stride)
   head.rotation.x=detail?.065:-hip.rotation.x*.63
   head.rotation.y=detail?-.28+.08*Math.sin(t*.6):-.12*Math.sin(stride)*run
   for(const {s,shoulder,elbow,leg,knee} of limbs){
    const swing=Math.sin(stride)*s*run
    leg.rotation.z=s*.115
    leg.rotation.x=-.095-.82*swing-.28*run+(dash?s*.52:0)
    knee.rotation.x=.13+run*(.51+.54*Math.cos(stride)*s)
    shoulder.rotation.x=.09+.82*swing+(dash?.8:0)
    shoulder.rotation.z=s*(.17+impact*1.36+(hit?.8:0))
    elbow.rotation.x=detail?(s===1?-1.08:-.39):-.35-run*.86+impact*.28
    elbow.rotation.z=detail?-s*.23:0
   }
  }
  return {root,animate}
 }
 return {make,update(t,camera){for(const m of materials.values()){m.setVector3('eye',camera.position);m.setFloat('time',t)}}}
}
