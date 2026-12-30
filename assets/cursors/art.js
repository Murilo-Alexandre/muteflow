// Vitra • coordenadas em 64 unidades. A ponta sempre fica ancorada.
const roles='Arrow Hand IBeam Wait AppStarting Help Crosshair NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Person Pin'.split(' ')
const names='Ponteiro|Link|Texto|Ocupado|Em segundo plano|Ajuda|Precisão|Escrita|Indisponível|Vertical|Horizontal|Diagonal ↘|Diagonal ↙|Mover|Alternativo|Pessoa|Localização'.split('|')
const sets={
 glitch:['Ruído digital','0a0815','10101a','000000','19fbff','split'],
 fold:['Correio aéreo','102336','ffffff','66ccd4','ff8555','paper'],
 coast:['Último verão','35152f','ffd783','ee4268','ffe770','sun'],
 ink:['Seixo • nanquim','fafaff','20212c','020208','abbcff','ring'],
 scope:['Mira orbital','0f1625','affff0','35d5bd','ff664b','zoom'],
 witch:['Salem • familiar','291931','edcdfc','8652b2','ffdb76','stars'],
 koi:['Carpa de jade','0a2d38','aafceb','008280','ff7741','wave'],
 frost:['Geleira','182d58','ecfcff','599ce3','96fcff','shard'],
 rocket:['Órbita 09','251e46','fffaf2','b19ada','ff7850','jet'],
 honey:['Apiário','42210d','fff478','f38708','fffad5','hex']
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
 const palm=(x,y,z)=>at(x,y,z,p('M29 62Q45 40 32 20Q16 19 7 35Q6 18 24 16Q14 12 5 16Q17 3 29 12Q34 -1 52 6L38 14Q54 10 60 28Q48 18 39 19Q53 26 49 39L36 22Q49 46 35 62Z',D,'none'))
 function clip(path,s){return '<clipPath id="cut"><path d="'+path+'"/></clipPath><g clip-path="url(#cut)">'+s+'</g>'}
 if(k==='coast'){
 shape='M5 5Q6 3 10 6L57 31Q62 35 54 37Q32 38 22 55Q18 62 15 54Z'
 let q=i===1?hand:shape;let scene=clip(q,o(32,36,12,A,'none')+seq(4,j=>l('M0 '+(39+j*4)+'h64',H,1.5))+palm(22,35,.75)+palm(39,42,.55))
 if(i===1)link+=scene;else detail=scene
 busy=o(32,32,20)+ray(12,l('M32 4V8',A,3),spin)+palm(32,34,.55)
 }
 if(k==='ink'){shape='M5 5Q7 3 12 6L55 26Q64 31 53 34L36 38Q31 39 28 44L19 56Q12 64 11 51L4 11Q3 7 5 5Z';base=p(shape,G,D,5)+l('M10 10L46 28L16 20Z','#555864',1);busy=R(spin,o(32,32,20,B,D,4)+l('M32 17A15 15 0 0 1 47 32',A,5))}
 if(k==='fold'){
 base=p('M5 5L59 32L39 39L32 60Z')+p('M5 5L39 39L49 53L26 43Z','#267482')+p('M5 5L32 60L32 41Z',H)+l('M6 6L45 30','#ffffff')
 busy=ray(4,p('M32 32L20 12L32 4L40 16Z'),spin)+o(32,32,5,A)
 detail=l('M39 41L48 50M46 39L56 49',A,2)
 }
 if(k==='scope'){base=aim+ray(4,l('M5 17V5H17',A,3));hot=[0,4,5].includes(i)?[32,32]:hot;link=aim+ray(4,p('M32 15L27 5H37Z',A));hot=[1,15,16].includes(i)?[32,32]:hot;busy=aim+R(spin,p('M32 32L32 12A20 20 0 0 1 52 32Z',B,'none')+o(32,14,3,A))}
 if(k==='witch'){
 const cat=p('M11 24L11 5L24 16Q32 13 40 16L54 5L53 26Q65 54 32 56Q0 54 11 24Z','#392345')+l('M18 31v6M44 31v6',A,5)+p('M27 39H36L32 44Z','#ffaacc','none')+l('M3 40H17M46 40H61',H)
 badge=cat;busy=R(spin,ray(5,star(32,8,6)))+at(32,32,.58,cat);detail=star(35,13,7)
 }
 if(k==='koi'){
 const fish=p('M32 32Q2 36 5 5Q11 2 20 8Q33 13 32 32Q47 31 52 20Q58 33 42 40Q42 56 26 58Q34 48 32 32Z')+p('M8 8Q20 2 24 15L13 24Q4 18 8 8Z',A,D,1)+o(12,13,2,D)+l('M21 28L29 20M25 30L31 25',H)
 base=fish;busy=R(spin,ray(2,at(32,20,.66,fish)));badge=at(32,32,.9,fish)
 }
 if(k==='frost'){shape='M5 5L28 12L56 32L37 36L45 51L34 59L24 42L9 52Z';detail=p('M5 5L35 34L24 41L10 50L17 22Z',A,D,1)+p('M5 5L28 13L54 32L29 23Z',H,'none');busy=R(spin,ray(6,l('M32 32V6M23 13L32 20L41 13',D,6)+l('M32 32V6M23 13L32 20L41 13',H,2.5)))}
 if(k==='rocket'){base=p('M5 5Q29 4 45 29L29 45Q5 29 5 5Z')+p('M12 28L8 48L24 41ZM28 12L48 8L41 24Z',A)+o(21,21,7,'#56dafe')+o(19,18,2,H,'none')+p('M35 45Q38 56 59 59Q56 38 45 35Z',A)+p('M38 43L51 51L43 38Z','#ffe98b','none');busy=o(32,32,14)+R(spin,l('M6 33Q12 50 46 37Q65 29 55 23',D,4)+o(8,33,5,A))}
 if(k==='honey'){const bee=p('M32 24C2 -2 0 28 22 32C2 40 25 55 32 33C39 55 62 40 42 32C64 28 62 -2 32 24Z',A)+o(32,35,15)+l('M20 30H44M19 39H45',D,5)+o(32,20,7,D);badge=bee;busy=R(spin,ray(6,p('M32 4L40 9V17L32 22L24 17V9Z')));detail=l('M13 18L20 14M14 26L28 18',A,3)}
 // PERSONAL
 if(k==='witch'){pen=p('M5 59Q10 16 57 5L50 23L40 26L42 30Q34 42 16 44Z')+l('M5 59Q29 26 49 13')+star(46,44,8);bar+=star(48,19,8)}
 if(k==='rocket'){link+=at(40,42,.5,o(32,32,18)+l('M6 31Q5 48 44 34L60 23',D,6));aim+=star(32,32,9)}
 if(k==='honey')bar+=ray(2,star(32,10,7))
 if(k==='fold'){link+=at(40,41,.42,base);bar+=p('M36 14L48 26H36Z',A)}
 if(k==='frost'){link+=at(40,42,.45,busy);bar+=at(32,32,.4,busy)}
 if(k==='glitch'){shape='M7 5H11V9H15V13H19V17H23V21H27V25H31V29H35V33H39V37H43V41H31L40 56L30 60L21 43L7 55Z';hot=[0,4,5].includes(i)?[7,5]:hot;detail=l('M8 14L10 16L7 20L10 24L7 28',A,1.5)}
 if(k==='scope')bar+=aim
 if(k==='ink'){link=p(hand,G,D,4.7)+l('M29 24V33M40 24V33M50 27V35','#8e96ae',2)}
 if(badge){detail+=at(44,44,.63,badge);link+=at(41,44,.49,badge)}
 base=(base||p(shape))+detail
 if(k==='coast'){bar+=at(31,33,.52,palm(32,32,1));pen+=star(47,16,8)}
 let resize=R([0,90,-45,45,0][i-9]||0,tip+R(180,tip)+(i===13?R(90,tip)+R(270,tip):'')+(badge&&!thin?at(32,32,.42,badge):o(32,32,5,A)))
 if(k==='glitch'||k==='honey')busy+=o(32,32,4,A)
 let s=[base,link,bar,busy,at(hot[0],hot[1],.75,g('translate('+(32-hot[0])+' '+(32-hot[1])+')',base))+at(46,46,.6,busy),base+o(48,44,14,A)+l('M43 40C42 32 57 33 53 41L48 46V47M48 52v.1',D,4),aim,pen,o(32,32,24,'none',D,11)+o(32,32,24,'none',A,6)+l('M16 16L48 48',D,11)+l('M16 16L48 48',A,6),resize,resize,resize,resize,resize,p('M32 5L53 31H39V58H25V31H11Z'),link+o(47,36,9,A)+p('M33 57Q33 44 47 44Q61 44 61 57Z',A),link+p('M46 60Q20 28 46 28Q72 28 46 60Z',A)+o(46,39,4,D)][i]
 if(i===4&&k==='scope')s=at(32,32,.8,base)+at(49,49,.5,busy)
 if(i===2&&badge&&!thin)s+=at(44,46,.47,badge)
 if(k==='glitch'){
 const echo=(x,y,c)=>g('translate('+x+' '+y+')',s.replace(/url\(#g\)|#[a-f0-9]{6}/gi,c))
 let shift=[0,0,1,0,0,0,0,0,0,0,0,2,0,1,0,0][Math.round(t*16)%16];s=echo(-2-shift,1,'#ff009d')+echo(2+shift,-1,A)+s+l('M2 28H17M41 37H61M30 10H36',A,1.8)+l('M9 40H22M36 25H55','#ff009d',2)
 }
 const svg='<svg xmlns="http://www.w3.org/2000/svg" width="'+px+'" height="'+px+'" viewBox="0 0 64 64" stroke-linejoin="round" stroke-linecap="round"><defs><linearGradient id="g" x2="0.28" y2="1"><stop stop-color="'+H+'"/><stop offset="1" stop-color="'+B+'"/></linearGradient></defs>'+s+'</svg>'
 const id=k+i+'x'+px+'f'+Math.round(t*16);return {svg:svg.replaceAll('id="g"','id="g'+id+'"').replaceAll('#g)','#g'+id+')').replaceAll('id="cut"','id="cut'+id+'"').replaceAll('#cut)','#cut'+id+')'),hot:hot.map(c=>Math.floor(c*px/64))}
}
