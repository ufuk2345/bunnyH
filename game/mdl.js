function model(data,texture,mesh){
 const d=new DataView(data),I=p=>d.getInt32(p,true),F=p=>d.getFloat32(p,true),S=p=>d.getInt16(p,true),B=p=>d.getUint8(p)
 const list=(n,fn)=>Array.from({length:n},(_,i)=>fn(i))
 const parts=list(I(180),j=>{
  let p=I(184)+80*j,w=I(p+68),h=I(p+72),a=I(p+76),rgb=new Uint8Array(w*h*3)
  for(let k=0;k<w*h;k++){
   let q=a+w*h+B(a+k)*3
   for(let l=0;l<3;l++)rgb[k*3+l]=B(q+l)
  }
  return {tex:texture(w,h,rgb),w,h,v:[]}
 })
 for(let j=0;j<I(204);j++){
  let m=I(I(208)+76*j+72)
  for(let k=0;k<I(m+72);k++){
   let p=I(m+76)+20*k,q=I(p+4),part=parts[S(I(200)+2*I(p+8))]
   while(S(q)){
    let n=S(q);q+=2
    let strip=list(Math.abs(n),()=>{
     let id=S(q),a=I(m+88)+id*12
     let v=[F(a),F(a+4),F(a+8),S(q+4)/part.w,S(q+6)/part.h,B(I(m+84)+id)]
     q+=8;return v
    })
    for(let t=2;t<strip.length;t++)part.v.push(...strip[n<0?0:t-2],...strip[t-1],...strip[t])
   }
  }
 }
 for(let part of parts)part.buffer=mesh(part.v)
 const bones=list(I(140),j=>I(144)+112*j),mat=new Float32Array(16*bones.length)
 function pose(seq,time,blend=0,localOnly=false){
  let p=I(168)+176*seq,frame=time*F(p+32)%(I(p+56)-1),anim=I(p+124)+blend*12*bones.length
  for(let j=0;j<bones.length;j++){
   let b=bones[j],parent=I(b+32),o=16*j
   function channel(k){
    let a=anim+12*j,off=d.getUint16(a+k*2,true),v=F(b+64+k*4)
    if(!off)return v
    let r=a+off,f=Math.floor(frame)
    while(B(r+1)&&f>=B(r+1)){f-=B(r+1);r+=2*(B(r)+1)}
    let x=S(r+2*Math.min(f+1,B(r))),y=f+1<B(r+1)?S(r+2*Math.min(f+2,B(r))):S(r+2*(B(r)+2))
    return v+(x+(y-x)*(frame%1))*F(b+88+k*4)
   }
   let x=channel(3),y=channel(4),z=channel(5),a=Math.cos(x),s=Math.sin(x),c=Math.cos(y),t=Math.sin(y),e=Math.cos(z),u=Math.sin(z)
   let local=[e*c,u*c,-t,0,e*t*s-u*a,u*t*s+e*a,c*s,0,e*t*a+u*s,u*t*a-e*s,c*a,0,channel(0),channel(1),channel(2),1]
   if(localOnly||parent<0)mat.set(local,o)
   else for(let l=0;l<16;l++){
    let h=16*parent+l%4,r=l-l%4
    mat[o+l]=mat[h]*local[r]+mat[h+4]*local[r+1]+mat[h+8]*local[r+2]+mat[h+12]*local[r+3]
   }
  }
  return mat
 }
 return {parts,pose,parents:bones.map(b=>I(b+32)),duration:j=>(I(I(168)+176*j+56)-1)/F(I(168)+176*j+32)}
}
if(typeof module!='undefined')module.exports=model

