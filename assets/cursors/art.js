// Vitra • coordenadas em 64 unidades. A ponta sempre fica ancorada.
const roles='Arrow Hand IBeam Wait AppStarting Help Crosshair NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Person Pin'.split(' ')
const names='Ponteiro|Link|Texto|Ocupado|Em segundo plano|Ajuda|Precisão|Escrita|Indisponível|Vertical|Horizontal|Diagonal ↘|Diagonal ↙|Mover|Alternativo|Pessoa|Localização'.split('|')
const sets={
 manta:['Abismo • Nori','092351','8efaff','5864ec','ffe791','bubble'],
 billiard:['Bola oito','111321','e4fff3','129674','ffce62','shot'],
 match:['Fósforo','391626','fff1a5','ff4d2a','ffbc46','flame'],
 cosmic:['Nebulosa • Pip','211853','f4faff','877cf7','65ffee','beam'],
 petal:['Herbário','14302e','dcff9e','28af7b','ff98c9','petal'],
 silver:['Mercúrio','13182a','ffffff','7e94ac','9ff6ff','ring'],
 glitch:['Ruído digital','0a0815','10101a','000000','19fbff','split'],
 ink:['Seixo • nanquim','fafaff','20212c','020208','abbcff','ring'],
}
const pi=Math.PI, seq=(n,f)=>Array.from({length:n},(_,i)=>f(i)).join('')
function art(k,i,t=0,px=64){
 const [title,d,h,b,a]=sets[k], D='#'+d,H='#'+h,B='#'+b,A='#'+a,G='url(#g)',thin=px<22
 const p=(s,f=G,c=D,w=3)=>'<path d="'+s+'" fill="'+f+'" stroke="'+c+'" stroke-width="'+w+'"/>',
 l=(s,c=D,w=2)=>p(s,'none',c,w),
 o=(x,y,r,f=G,c=D,w=2)=>'<circle cx="'+x+'" cy="'+y+'" r="'+r+'" fill="'+f+'" stroke="'+c+'" stroke-width="'+w+'"/>',
 g=(tr,s)=>'<g transform="'+tr+'">'+s+'</g>',R=(v,s)=>g('rotate('+v+' 32 32)',s),
 at=(x,y,z,s)=>g('translate('+x+' '+y+') scale('+z+') translate(-32 -32)',s),
 star=(x,y,r,f=A)=>at(x,y,r/12,p('M32 20Q34 30 44 32Q34 34 32 44Q30 34 20 32Q30 30 32 20Z',f,D,1.5)),
 ray=(n,s,v=0)=>seq(n,j=>R(v+j*360/n,s)),
 spin=t*360,arrow='M5 5L54 33L35 36L46 54L35 60L24 41L10 55Z',
 hand='M18 36V10C18 2 29 2 29 10V25C30 18 39 19 40 25C42 20 49 22 50 28C55 25 60 29 59 35L57 46Q56 51 51 55V60H24V55L6 35Q3 25 13 30Z'
 let shape=arrow,detail='',badge='',link=p(hand)+l('M29 24V33M40 24V33M50 27V35M24 54H51',D,1.8),busy=ray(8,o(32,10,5,H),spin)
 let hot=[[5,5],[23,5],[32,32],[32,32],[5,5],[5,5],[32,32],[5,59],[32,32],[32,32],[32,32],[32,32],[32,32],[32,32],[32,5],[23,5],[23,5]][i]
 let tip=p('M32 4L43 18L36 16V33H28V16L21 18Z'), bar=p('M17 6H47V13H36V51H47V58H17V51H28V13H17Z')
 let aim=o(32,32,20,'none',D,6)+o(32,32,20,'none',H,2.6)+ray(4,l('M32 4V19',D,6)+l('M32 4V19',A,2.5))+o(32,32,2.5,H)
 const orbit=()=>seq(10,j=>R(spin+j*36,o(32,10,2+j*.43,j>6?A:G,D,1.6)))
 busy=orbit()
 let base, pen=p('M5 59L9 43L47 5Q50 2 57 9Q62 14 59 17L21 55Z')+p('M5 59L9 43L21 55Z',A)+l('M15 45L46 14',H,3)+l('M41 11L53 23')
 function clip(path,s){return '<clipPath id="cut"><path d="'+path+'"/></clipPath><g clip-path="url(#cut)">'+s+'</g>'}
 if(k==='ink'){shape='M5 5Q7 3 12 6L55 26Q64 31 53 34L36 38Q31 39 28 44L19 56Q12 64 11 51L4 11Q3 7 5 5Z';base=p(shape,G,D,5)+l('M10 10L46 28L16 20Z','#555864',1);busy=R(spin,o(32,32,20,B,D,4)+l('M32 17A15 15 0 0 1 47 32',A,5))}
 if(k==='manta'){
 const nori=p('M3 20Q20 23 24 12Q32 5 40 12Q44 23 61 20Q53 38 38 39Q36 58 53 54Q35 67 28 40Q13 39 3 20Z')+l('M12 26L19 29M45 29L52 26',H,3)+o(24,24,i===5?4:2,D)+o(40,24,2,D)+l(i===1?'M26 30Q32 39 38 30':'M29 31Q32 33 35 31',D,2)+o(18,31,2,A,'none')+o(46,31,2,A,'none')
 base=g('rotate(-43 32 32)',at(32,28,.91,nori))+p('M5 5L24 10L16 15L10 24Z');busy=ray(6,o(32,7,4,'none',H,2),spin)+at(32,32,.72,nori)
 link+=at(39,41,.63,nori);bar+=ray(2,at(32,12,.39,nori))
 if(i>=9)badge=nori
 aim+=at(32,32,.43,nori);pen+=o(45,19,6,A)
 }
 if(k==='billiard'){
 let ball=o(32,32,28,'#252433')+o(32,32,17,'#fffff8')+o(32,26,5,H,D,3)+o(32,37,6,H,D,3)+l('M12 21Q17 11 29 10','#aaaec4',3)
 base=p('M5 5L56 13L13 56Z')+p('M14 14L39 18L18 39Z',A)+at(43,43,.56,ball)
 link+=at(40,42,.54,ball);busy=R(spin,ball)
 pen=p('M5 59L50 5L59 14Z','#ffd986')+l('M35 25L40 30',D,4)
 aim=ray(4,l('M32 3V21',D,5)+l('M32 3V21',H,2))+o(32,32,9,'#fffcf6')
 if(i>=9||i===2)badge=ball
 }
 if(k==='match'){
 let fire=p('M31 58C4 56 5 30 19 21Q17 30 23 31Q34 20 25 4Q43 10 44 27L50 21C63 47 49 58 31 58Z')+p('M31 55Q17 53 32 30Q48 54 31 55Z',H,'none')
 base=p('M5 5L53 41L41 53Z','#ffcb85')+p('M5 5Q25 3 21 21Q3 25 5 5Z','#fd4435')+at(44,44,.64,fire);link+=at(40,42,.54,fire)
 busy=at(32,32,.85+.13*Math.sin(t*pi*4),fire)+ray(5,star(32,6,4),spin)
 bar=p('M18 5H46V13H36V51H46V59H18V51H28V13H18Z','#ffd89a')+at(32,15,.44,fire)
 pen+=at(49,16,.45,fire);if(i>=9)badge=fire
 }
 if(k==='cosmic'){
 const pip=p('M18 51L13 59L26 55L32 59L39 55L53 59L46 47Z',A)+o(32,30,26)+p('M11 29Q11 14 32 14Q53 14 53 29Q54 46 32 46Q10 46 11 29Z','#221b51')+l(i===1?'M17 30L23 26L28 30M37 30L42 26L47 30':i===5?'M17 26H27M38 30V24':'M22 26V31M42 26V31',A,4)+l('M29 35Q32 39 35 35',H,2)
 base=p('M5 5L40 13L23 24L13 40Z')+at(39,39,.77,pip)+star(48,10,6)
 link+=at(40,41,.55,pip);busy=at(32,32,.69,pip)+R(spin,o(32,32,27,'none',D,2)+star(32,6,7))
 aim+=at(32,32,.48,pip);if(i>=9||i===2)badge=pip
 pen+=star(47,17,10)
 }
 if(k==='petal'){
 const flower=ray(5,o(32,17,11,A))+o(32,32,10,'#ffdc75')
 base=p('M5 5Q58 6 40 40Q6 58 5 5Z')+l('M6 6L56 56M22 22V13M31 31H14',D,2.5)+at(45,45,.55,flower)
 link+=at(39,41,.53,flower);busy=R(spin,flower)
 pen=g('translate(0 64) scale(1 -1)',base);if(i>=9||i===2)badge=flower
 }
 if(k==='silver'){
 shape='M5 5Q33 26 56 22Q39 29 52 51L45 58Q29 37 14 56Q24 32 5 5Z'
 detail=p('M7 7Q29 24 52 23L32 30L46 54L23 30Z','#37435f','none')+l('M11 12L24 34L19 45',H,2)
 link+=p('M22 10L25 38L48 30L50 44L29 51Z','#536682','none')
 busy=R(spin,ray(3,p('M32 5Q64 13 55 44Q49 23 32 23Q19 12 32 5Z')))
 bar+=p('M32 14L41 32L32 50L23 32Z')
 }
 if(k==='glitch'){shape='M7 5H11V9H15V13H19V17H23V21H27V25H31V29H35V33H39V37H43V41H31L40 56L30 60L21 43L7 55Z';hot=[0,4,5].includes(i)?[7,5]:hot;detail=l('M8 14L10 16L7 20L10 24L7 28',A,1.5)}
 if(k==='ink'){link=p(hand,G,D,4.7)+l('M29 24V33M40 24V33M50 27V35','#8e96ae',2)}
 if(badge){detail+=at(44,44,.63,badge);link+=at(41,44,.49,badge)}
 base=(base||p(shape))+detail
 let resize=R([0,90,-45,45,0][i-9]||0,tip+R(180,tip)+(i===13?R(90,tip)+R(270,tip):'')+(badge&&!thin?at(32,32,.42,badge):o(32,32,5,A)))
 if(k==='glitch'||k==='silver')busy+=o(32,32,4,A)
 let s=[base,link,bar,busy,at(hot[0],hot[1],.75,g('translate('+(32-hot[0])+' '+(32-hot[1])+')',base))+at(46,46,.6,busy),base+o(48,44,14,A)+l('M43 40C42 32 57 33 53 41L48 46V47M48 52v.1',D,4),aim,pen,o(32,32,24,'none',D,11)+o(32,32,24,'none',A,6)+l('M16 16L48 48',D,11)+l('M16 16L48 48',A,6),resize,resize,resize,resize,resize,p('M32 5L53 31H39V58H25V31H11Z'),link+o(47,36,9,A)+p('M33 57Q33 44 47 44Q61 44 61 57Z',A),link+p('M46 60Q20 28 46 28Q72 28 46 60Z',A)+o(46,39,4,D)][i]
 if(i===2&&badge&&!thin)s+=at(44,46,.47,badge)
 if(k==='glitch'){
 const echo=(x,y,c)=>g('translate('+x+' '+y+')',s.replace(/url\(#g\)|#[a-f0-9]{6}/gi,c))
 let shift=[0,1,3,1,0,0,0,2,0,0,1,4,2,0,0,0][Math.round(t*16)%16];s=echo(-2-shift,1,'#ff009d')+echo(2+shift,-1,A)+s+l('M2 28H17M41 37H61M30 10H36',A,1.8)+l('M9 40H22M36 25H55','#ff009d',2)
 if(shift>0&&i<2){let y=14+(Math.round(t*16)*7)%30;s+=l("M4 "+y+"h"+(10+shift*4),A,2)+l("M28 "+(y+6)+"h"+(12+shift*3),"#ff009d",2.5)}
 }
 const svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+px+'" height="'+px+'" viewBox="0 0 64 64" stroke-linejoin="round" stroke-linecap="round"><defs><linearGradient id="g" x2="0.28" y2="1"><stop stop-color="'+H+'"/><stop offset="1" stop-color="'+B+'"/></linearGradient></defs>'+s+'</svg>'
 const id=k+i+'x'+px+'f'+Math.round(t*16);return {svg:svg.replaceAll('id="g"','id="g'+id+'"').replaceAll('#g)','#g'+id+')').replaceAll('id="cut"','id="cut'+id+'"').replaceAll('#cut)','#cut'+id+')'),hot:hot.map(c=>Math.floor(c*px/64))}
}
