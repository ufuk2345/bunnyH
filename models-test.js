for(let f of ['classic','flip']){
let m=require('./game/mdl.js')(require('fs').readFileSync('game/'+f).buffer,()=>0,()=>0),a=m.pose(0,0)
for(let {v} of m.parts){
let xyz=[[],[],[]]
for(let j=0;j<v.length;j+=6)xyz.forEach((arr,i)=>{let h=v[j+5]*16+i;arr.push(a[h]*v[j]+a[h+4]*v[j+1]+a[h+8]*v[j+2]+a[h+12])})
console.log(v.length/6,xyz.map(arr=>[Math.min(...arr),Math.max(...arr)]))
}
for(let j of [0,1,3,8,9])for(let t=0;t<m.duration(j);t+=.02)if(m.pose(j,t).some(isNaN))throw Error(f)
}
