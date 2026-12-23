import assert from 'node:assert/strict'
import test from 'node:test'
import {Game, HZ, ROUND, HOME, EDGE} from '../game.js'

function advance(g,n){for(let i=0;i<n;i++)g.tick()}
function arena(count=4,bot=false){
 const g=new Game()
 for(let i=0;i<count;i++)g.add('p'+i,bot)
 g.start();advance(g,HZ*4)
 assert.equal(g.phase,'run')
 return g
}

test('replay follows original movement, warns, then hits its own player at the recorded time',()=>{
 const g=arena(),p=g.players[0]
 advance(g,30);g.control(p,{op:'pulse'});g.tick()
 g.control(p,{op:'keys',z:1});g.control(p,{op:'dash'})
 advance(g,ROUND-31)
 assert.equal(g.phase,'break')
 assert.equal(g.view().players[0].z,g.record.at(-1)[0].z)
 advance(g,HZ*3-1)
 assert.equal(g.view().players[0].z,-HOME)
 advance(g,1+HZ*3+7)
 assert.equal(g.hazards[0].in,.6)
 advance(g,23)
 assert.equal(p.own,0)
 g.tick()
 assert.equal(p.own,1)
 assert.ok(p.stun>0)
 assert.equal(g.events.at(-1).past,1)
 for(let t=31;t<ROUND;t++){
  g.tick()
  assert.deepEqual(g.echoes[0],{...g.tracks[0][t][0],past:1})
 }
})
test('dash evades impact, pulse cannot fire twice during cooldown',()=>{
 const g=arena(),[p,o]=g.players
 Object.assign(o,{x:1,z:p.z})
 g.control(p,{op:'pulse'});g.control(o,{op:'dash'});g.tick()
 assert.equal(o.stun,0);assert.ok(p.fire)
 g.control(p,{op:'pulse'});g.tick()
 assert.equal(p.fire,false)
})
test('auto-pickup, points for possession and bank, core resets',()=>{
 const g=arena(),p=g.players[0]
 p.z=0;advance(g,HZ)
 assert.equal(g.core.owner,0)
 assert.equal(p.score,1)
 p.z=-HOME;g.tick()
 assert.equal(p.score,11);assert.equal(p.banks,1)
 assert.equal(g.core.owner,-1);assert.equal(g.core.z,0)
 assert.ok(g.core.cool>0)
})
test('knockback forces carrier to drop the core',()=>{
 const g=arena(),[p,o]=g.players
 p.z=0;g.tick()
 Object.assign(o,{x:2,z:0});g.control(o,{op:'pulse'});g.tick()
 assert.equal(g.core.owner,-1);assert.ok(p.grab>0);assert.equal(o.hits,1)
 assert.equal(g.events.at(-1).drop,true)
})
for(const n of [4,5,6,7,8])test(n+' runners complete all five rounds with additive scores',()=>{
 const g=arena(n,true)
 for(let i=0;i<5;i++){
  if(i)advance(g,6*HZ)
  assert.equal(g.phase,'run')
  advance(g,ROUND)
  assert.equal(g.echoes.length,n*i)
  assert.equal(g.tracks[i].length,800)
  for(const p of g.players){
   assert.ok(Math.hypot(p.x,p.z)<=EDGE+.001)
   assert.equal(p.score,g.recap.reduce((sum,round)=>sum+round[p.id],0))
  }
 }
 assert.equal(g.phase,'final')
})
