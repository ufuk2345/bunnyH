const $=id=>document.getElementById(id),canvas=$('scene'),id=Math.random().toString(36).slice(2)
let engine,track,run,p,map,active=false,started=false,keys={},seq=3,anim=0,bob=0,players=[],online=true,best=0,last=0,acc=0
const fmt=t=>Math.floor(t/60)+':'+(t%60).toFixed(3).padStart(6,'0')
const showError=e=>$('error').textContent=e.message||e
function change(){
 map=$('map').selectedIndex;track=course(map);run=runner(track);p=run.p;engine.build(track)
 best=Number(localStorage.getItem('record'+map))||0;players=[];started=false;$('play').textContent='Parkura gir　 →'
}
function action(n){seq=n;anim=performance.now()/1000}
function reset(){run.spawn(true);$('end').hidden=true;action(3)}
function sync(){
 if(!started)return setTimeout(sync,300)
 let nick=encodeURIComponent($('nick').value.trim()||'Oyuncu')
 let data={id,name:nick,map,x:p.x,y:p.y,z:p.z,yaw:p.yaw,stage:p.stage,speed:Math.hypot(p.vx,p.vy),best,time:p.time}
 fetch('/sync',{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(data),signal:AbortSignal.timeout(2000)})
 .then(r=>r.json()).then(a=>{players=a.filter(o=>o.map===map).map(o=>{
 let prev=players.find(v=>v.id===o.id)
 o.display=prev?.display||{x:o.x,y:o.y,z:o.z}
 return o
 });online=true})
 .catch(()=>{online=false;players=[]}).finally(()=>setTimeout(sync,active?45:700))
}
function frame(ms){
 let dt=Math.min(.1,(ms-last)/1000);last=ms
 if(active&&!p.done){
 acc+=dt
 while(acc>=1/128){run.step(1/128,keys);acc-=1/128}
 if(p.done){
 let record=!best||p.time<best
 if(record){best=p.time;localStorage.setItem('record'+map,best)}
 $('end').hidden=false;$('end').textContent=(record?'Yeni rekor!':'Parkur tamamlandı')+'\n'+fmt(p.time)+'　·　'+p.falls+' düşüş\nR ile tekrar dene'
 }
 }
 let speed=Math.round(Math.hypot(p.vx,p.vy))
 if(active){
 bob+=dt*speed*.035
 $('timer').textContent=fmt(p.time)
 $('speed').textContent=speed+' u/s'
 $('status').textContent=p.stage+' / 24　 •　 '+p.falls+' düşüş'
 $('room').textContent=(online?'LAN　'+Math.max(1,players.length)+' kişi':'Bağlantı kesildi')+'　 •　 '+(best?fmt(best):'—')
 $('board').hidden=!keys.Tab
 if(keys.Tab){
 $('end').hidden=true
 $('board').textContent='OYUNCU             ETAP    REKOR\n'+players.slice().sort((a,b)=>(a.best||1e9)-(b.best||1e9)||b.stage-a.stage).slice(0,12).map(o=>{
 let name;try{name=decodeURIComponent(o.name)}catch{name='?'}
 return name.replace(/[\r\n]/g,'').slice(0,16).padEnd(19)+String(o.stage).padEnd(8)+(o.best?fmt(o.best):'—')
 }).join('\n')
 }else $('end').hidden=!p.done
 }
 engine.frame(started?p:{x:-68,y:18,z:40,yaw:.21+.05*Math.sin(ms*.0003),pitch:-.31},players.filter(o=>o.id!==id).map(o=>{
 let v=o.display
 for(let k of ['x','y','z'])v[k]+= (o[k]-v[k])*(Math.abs(o[k]-v[k])>150?1:1-Math.exp(-dt*22))
 return v
 }),$('weapon').selectedIndex,seq,ms/1000-anim,bob)
 requestAnimationFrame(frame)
}
async function init(){
 for(let n of ['nick','sens','weapon','map']){
 let el=$(n);el.value=localStorage.getItem(n)||el.value;el.onchange=()=>{localStorage.setItem(n,el.value);if(n==='map'&&run)change();if(n==='weapon')action(3)}
 }
 $('lan').textContent=await (await fetch('/lan')).text()||'Yerel ağ bulunamadı'
 engine=renderer(canvas);await engine.init();change();frame(performance.now());sync()
 $('play').disabled=false
 $('play').onclick=()=>{canvas.requestPointerLock()?.catch(showError)}
 document.onpointerlockchange=()=>{
 active=document.pointerLockElement===canvas;keys={};$('menu').hidden=active;$('hud').hidden=!active
 if(active){if(!started||p.done)reset();started=true;action(3)}
 else $('play').textContent=p.done?'Tekrar oyna　 →':'Devam et　 →'
 }
 document.onmousemove=e=>{if(active){let scale=Number($('sens').value)*.00015;p.yaw+=e.movementX*scale;p.pitch=Math.max(-1.52,Math.min(1.52,p.pitch-e.movementY*scale))}}
 document.onmousedown=e=>{if(active)action(e.button===2?5:1)}
 document.oncontextmenu=e=>e.preventDefault()
 document.onkeydown=e=>{
 if(!active)return
 if(e.code==='Tab'||e.code==='Space')e.preventDefault()
 keys[e.code]=true;if(e.repeat)return
 if(e.code==='KeyR')reset()
 if(e.code==='KeyQ'&&!p.done){p.falls++;run.spawn(false)}
 if(e.code==='KeyF')action(8+Math.floor(Math.random()*2))
 }
 document.onkeyup=e=>delete keys[e.code]
 window.onblur=()=>keys={}
}
init().catch(showError)
