const {course,runner}=require('./game/run'),assert=require('node:assert')
for(let map of [0,1]){
 const a=course(map),{p,step,spawn}=runner(a)
 for(let i=0;i<24;i++){
 const t=a[i],n=a[i+1]
 Object.assign(p,{x:t.x,y:t.y,z:t.z,ground:true,vx:0,vy:0,yaw:Math.atan2(n.x-t.x,n.y-t.y)})
 for(let j=0;j<128;j++){
 step(1/128,{KeyW:true,Space:true})
 if(p.stage===i+1)break
 }
 assert.equal(p.stage,i+1)
 }
 assert(p.done)
 spawn(true)
 for(let j=0;j<40;j++)step(1/128,{KeyW:true,Space:true})
 assert(!p.ground)
 let v=p.vy
 step(1/128,{KeyD:true})
 assert(Math.hypot(p.vx,p.vy)>v)
 p.cp=6;p.z=-120;step(1/128,{})
 assert.equal(p.stage,6);assert.equal(p.falls,1)
 console.log('Course',map,'24 individual jumps, autojump, strafe, checkpoint OK')
}
require('./models-test')
