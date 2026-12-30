// Vitra • coordenadas em 64 unidades. A ponta sempre fica ancorada.
const roles='Arrow Hand IBeam Wait AppStarting Help Crosshair NWPen No SizeNS SizeWE SizeNWSE SizeNESW SizeAll UpArrow Person Pin'.split(' ')
const names='Ponteiro|Link|Texto|Ocupado|Em segundo plano|Ajuda|Precisão|Escrita|Indisponível|Vertical|Horizontal|Diagonal ↘|Diagonal ↙|Mover|Alternativo|Pessoa|Localização'.split('|')
const sets={
 vinyl:['Lado B','171320','ff9a63','e92c55','6effd5','wave'],
 manta:['Abismo • Nori','092351','8efaff','5864ec','ffe791','bubble'],
 ballet:['Cisne de cristal','341933','fff9f2','ff9bb7','c199ff','feather'],
 billiard:['Bola oito','111321','e4fff3','129674','ffce62','shot'],
 match:['Fósforo','391626','fff1a5','ff4d2a','ffbc46','flame'],
 cosmic:['Nebulosa • Pip','211853','f4faff','877cf7','65ffee','beam'],
 blade:['Ateliê de costura','26243c','fffef2','89bfc4','fc3e67','thread'],
 sushi:['Bento • Miso','261927','fffdf0','ffcbb3','fc6444','rice'],
 petal:['Herbário','14302e','dcff9e','28af7b','ff98c9','petal'],
 silver:['Mercúrio','13182a','ffffff','7e94ac','9ff6ff','ring'],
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
 if(k==='vinyl'){
 const record=o(32,32,28,'#242036')+seq(3,j=>o(32,32,16+4*j,'none','#58516b',1))+p('M32 32L9 20L16 12ZM32 32L55 44L49 52Z','#a9a2cd','none')+o(32,32,11)+o(32,32,3,A)+o(32,25,2,H,'none')
 base=p('M5 5L30 13L13 30Z')+l('M20 20L38 38L50 31',D,10)+l('M20 20L38 38L50 31',H,5)+at(44,43,.59,record)
 busy=R(spin,record);link+=at(40,42,.53,record)
 pen=l('M5 59L45 19',D,7)+p('M29 26L51 4L60 13L39 35Z')+l('M41 22L50 13',A,3)
 bar=l('M32 7V57M19 7H45M19 57H45',D,9)+l('M32 7V57M19 7H45M19 57H45',H,4)+seq(5,j=>l('M'+(14+j*9)+' '+[27,21,13,24,29][j]+'V'+[37,43,51,40,35][j],A,4))
 aim=record+ray(4,l('M32 3V19',A,3));if(i>=9)badge=record
 }
 if(k==='manta'){
 const nori=p('M3 20Q20 23 24 12Q32 5 40 12Q44 23 61 20Q53 38 38 39Q36 58 53 54Q35 67 28 40Q13 39 3 20Z')+l('M12 26L19 29M45 29L52 26',H,3)+o(24,24,i===5?4:2,D)+o(40,24,2,D)+l(i===1?'M26 30Q32 39 38 30':'M29 31Q32 33 35 31',D,2)+o(18,31,2,A,'none')+o(46,31,2,A,'none')
 base=g('rotate(-43 32 32)',at(32,28,.91,nori))+p('M5 5L24 10L16 15L10 24Z');busy=ray(6,o(32,7,4,'none',H,2),spin)+at(32,32,.72,nori)
 link+=at(39,41,.63,nori);bar+=ray(2,at(32,12,.39,nori))
 if(i>=9)badge=nori
 aim+=at(32,32,.43,nori);pen+=o(45,19,6,A)
 }
 if(k==='ballet'){
 const swan=p('M4 43Q25 47 22 33C10 2 40 2 43 16L55 23L39 22C36 9 20 16 34 30Q48 46 60 26Q57 54 28 55Q11 55 4 43Z')+o(36,15,1.6,D)+l('M25 45Q42 51 51 40',H,3)
 base=p('M5 5Q24 18 54 12L40 24L60 25Q50 56 24 39L13 56Z')+p('M5 5L40 24L53 26L26 30Z',H,D,1.5)+p('M5 5L26 30L14 49Z',A,D,1)+star(42,45,11)
 link+=at(40,41,.6,swan);busy=ray(8,star(32,6,5),spin)+at(32,32,.78,swan)
 pen=p('M5 59L14 41Q17 8 59 5L49 23L37 28L44 30Q34 44 19 45Z')+l('M5 59L46 15',D,2)
 bar+=ray(2,star(32,11,10));if(i>=9)badge=swan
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
 if(k==='blade'){
 const thread=l('M51 49C26 28 15 56 32 57Q50 58 60 37',A,4)
 base=p('M5 5L51 38Q64 63 39 50Z')+o(44,44,4,A)+thread
 link+=l('M28 48Q30 23 43 41T54 34',A,4)
 busy=ray(2,p('M32 5Q21 40 28 49Q32 56 36 49Z'),spin)+o(32,32,5,A)
 pen=g('translate(0 64) scale(1 -1)',base)
 bar=p('M16 6H48V14H42V50H48V58H16V50H22V14H16Z')+seq(6,j=>l('M21 '+(18+j*6)+'l22 -3',A,4))
 aim=ray(4,p('M32 32L27 10L32 4L37 10Z'))+o(32,32,5,A)
 }
 if(k==='sushi'){
 const roll=p('M6 43L20 14Q32 -2 44 14L58 43Q61 55 50 56H14Q2 55 6 43Z')+p('M23 43H41V56H23Z','#183637')+l(i===1?'M16 32L20 29L24 32M40 32L44 29L48 32':'M20 28V32M44 28V32',D,3.5)+l('M28 34Q32 39 36 34')+o(15,36,2,A,'none')+o(49,36,2,A,'none')
 base=p('M5 5L51 16L16 51Z',A)+l('M12 10Q21 18 15 40M23 10Q31 17 28 27',H,3)+at(42,42,.69,roll)
 link+=at(39,41,.57,roll)
 busy=R(spin,o(32,32,28,'#183637')+o(32,32,22,H)+p('M19 22L34 19L38 33L23 37Z',A)+o(40,39,7,'#90c858'))
 if(i>=9||i===2)badge=roll
 pen=p('M5 59L37 5L44 10ZM10 59L54 13L59 20Z','#bf7039')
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
 if(k==='glitch'||k==='honey'||k==='silver')busy+=o(32,32,4,A)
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
