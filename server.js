const http=require('node:http'),fs=require('node:fs'),os=require('node:os'),path=require('node:path')
const port=47880,room=new Map()
const ips=Object.values(os.networkInterfaces()).flat().filter(i=>i.family==='IPv4'&&!i.internal).map(i=>'http://'+i.address+':'+port)
const files=new Map(['index.html','run.js','mdl.js','view.js','main.js','classic','flip','tex'].map(n=>['/'+n,fs.readFileSync(path.join(__dirname,'game',n))]))
files.set('/lan',ips.join('  '))
const server=http.createServer((req,res)=>{
 const url=req.url.split('?')[0],key=url==='/'?'/index.html':url
 res.setHeader('Cache-Control','no-store')
 if(req.method==='GET'&&files.has(key)){
 res.setHeader('Content-Type',key.endsWith('.html')?'text/html; charset=utf-8':key.endsWith('.js')?'application/javascript':'application/octet-stream')
 return res.end(files.get(key))
 }
 if(url!=='/sync'||req.method!=='POST'||req.headers['content-type']!=='application/json'||req.headers.origin&&req.headers.origin!=='http://'+req.headers.host){res.writeHead(404);return res.end()}
 let body=''
 req.on('data',b=>{body+=b;if(body.length>2048)req.destroy()})
 req.on('end',()=>{
 try{
 let {id,name,map,x,y,z,yaw,stage,speed,best,time}=JSON.parse(body)
 if(typeof id!=='string'||id.length>40||typeof name!=='string'||name.length>200||![0,1].includes(map)||![x,y,z,yaw,stage,speed,best,time].every(n=>Number.isFinite(n)&&Math.abs(n)<1e6))throw Error()
 let now=Date.now()
 for(let [k,v] of room)if(now-v.seen>4000)room.delete(k)
 if(room.size>=32&&!room.has(id)){res.writeHead(503);return res.end()}
 room.set(id,{id,name,map,x,y,z,yaw,stage,speed,best,time,seen:now})
 res.setHeader('Content-Type','application/json')
 res.end(JSON.stringify([...room.values()].filter(r=>r.map===map)))
 }catch{res.writeHead(400);res.end()}
 })
})
server.on('error',e=>{console.error(e.message);process.exitCode=1})
server.listen(port,'0.0.0.0',()=>{
 console.log('bunnyH   /   LAN\n\nBu bilgisayar: http://127.0.0.1:47880/\nArkadaslarin: '+ips.join('  ')+'\n\nSunucuyu durdurmak icin bu pencereyi kapat.')
 if(process.argv.includes('--play'))require('node:child_process').execFile('explorer.exe',['http://127.0.0.1:47880/'])
})
