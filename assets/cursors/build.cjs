// node build.cjs [art.js] [output] • npm install sharp jszip
const fs=require('fs'),sharp=require('sharp'),Zip=require('jszip')
const src=fs.readFileSync(process.argv[2]||'art.js','utf8')
const {art,sets,roles,names}=Function(src+';return {art,sets,roles,names}')()
const out=process.argv[3]||'out'
fs.mkdirSync(out,{recursive:true})
const cat=Buffer.concat,u=(...x)=>{let b=Buffer.alloc(x.length*4);x.forEach((v,i)=>b.writeUInt32LE(v,i*4));return b}
const chunk=(id,data)=>cat([Buffer.from(id),u(data.length),data,Buffer.alloc(data.length%2)])
function ani(frames){return chunk('RIFF',cat([Buffer.from('ACON'),chunk('anih',u(36,frames.length,frames.length,0,0,0,0,4,1)),chunk('LIST',cat([Buffer.from('fram'),...frames.map(x=>chunk('icon',x))]))]))}
async function render(k,i,t,size){
 let {svg,hot:[x,y]}=art(k,i,t,size)
 let bitmap=sharp(Buffer.from(svg),{density:288}).resize(size,size).ensureAlpha()
 let rgba=await bitmap.raw().toBuffer()
 let mask=Buffer.alloc(Math.ceil(size/32)*4*size),pixels=Buffer.alloc(size*size*4)
 for(let row=0;row<size;row++)for(let col=0;col<size;col++){
 let m=((size-row-1)*size+col)*4,n=(row*size+col)*4
 pixels.writeUInt32LE(rgba.readUInt32LE(m),n);pixels[n]=rgba[m+2];pixels[n+2]=rgba[m]
 if(!pixels[n+3])mask[row*Math.ceil(size/32)*4+(col>>3)]|=128>>(col%8)
 }
 let dib=cat([u(40,size,size*2,2097153,0,pixels.length,0,0,0,0),pixels,mask])
 let cur=cat([u(131072),Buffer.from([1,0,size,size,0,0,x,0,y,0]),u(dib.length,22),dib])
 return {cur,svg,x,y,rgba}
}
async function build(){
 let all=new Zip(),sheet=[]
 for(let [row,k] of Object.keys(sets).entries()){
 let zip=new Zip(),meta={id:k,name:sets[k][0],click:sets[k][5],accent:'#'+sets[k][4],frameJiffies:4,roles:{}}
 for(let i=0;i<17;i++){
 let frames=i===3||i===4||(k==="glitch"&&i<2)?16:1,id=roles[i],files=[],info=meta.roles[id]={hotspots:{},frames}
 for(let j=0;j<frames;j++){
 let {svg}=art(k,i,j/frames,256)
 all.file(k+'/svg/'+id+'-'+j+'.svg',svg)
 if(!j&&[0,1,2,3,4,6,7,9,13].includes(i))sheet.push({input:Buffer.from(art(k,i,0,48).svg),left:row%2*510+10+[0,1,2,3,4,6,7,9,13].indexOf(i)*55,top:Math.floor(row/2)*60+5,i})
 }
 for(let size of [14,16,20,24,32,48,64,96,128]){
 let arr=await Promise.all(Array.from({length:frames},(_,j)=>render(k,i,j/frames,size)))
 info.hotspots[size]=[arr[0].x,arr[0].y]
 let data=frames===1?arr[0].cur:ani(arr.map(v=>v.cur)),file=id+(frames===1?'.cur':'.ani')
 if(size===32)zip.file(file,data)
 all.file(k+'/sizes/'+size+'/'+file,data)
 if(size===128)for(let j=0;j<frames;j++)all.file(k+'/png/'+id+'-'+j+'.png',await sharp(arr[j].rgba,{raw:{width:size,height:size,channels:4}}).png().toBuffer())
 }
 }
 all.file(k+'/manifest.json',JSON.stringify(meta,null,2))
 let buff=await zip.generateAsync({type:'nodebuffer',compression:'DEFLATE'})
 all.file('import/'+k+'.zip',buff);fs.writeFileSync(out+'/'+k+'.zip',buff)
 console.log(k)
 }
 await sharp({create:{width:1020,height:Math.ceil(Object.keys(sets).length/2)*60,channels:3,background:'#73778b'}}).composite(sheet.map(({input,left,top})=>({input,left,top}))).png().toFile(out+'/preview.png')
 fs.writeFileSync(out+'/kit.zip',await all.generateAsync({type:'nodebuffer',compression:'DEFLATE',compressionOptions:{level:3}}))
}
build().catch(e=>{console.error(e);process.exitCode=1})
