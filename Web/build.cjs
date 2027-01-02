// Export the supported C# subset used by this playtest. Run from the repository root.
const fs=require('fs');
const d='Assets/DeepRelic/Runtime/', dir='Assets/Resources/DeepRelic/';
const all=fs.readdirSync(d).filter(s=>s.endsWith('.cs')&&s!=='Calc.cs'&&s!=='Glyphs.cs').map(s=>fs.readFileSync(d+s,'utf8')).join('\n');
let prog=
 'const Mathf={Clamp:(x,a,b)=>Math.min(b,Math.max(a,x)),Min:Math.min,Max:Math.max,Cos:Math.cos,Sin:Math.sin,PI:Math.PI,Pow:Math.pow,FloorToInt:Math.floor,CeilToInt:Math.ceil,RoundToInt:Math.round,Sqrt:Math.sqrt,Atan2:Math.atan2,Abs:Math.abs};\n';
const groups={};
for (let m of all.matchAll(/public sealed (?:partial )?class (\w+)\n    \{([\s\S]+?)\n    \}/g)) groups[m[1]]=(groups[m[1]]||'')+m[2]+'\n';
function convert(t) {
 return t.replace(/\bint\[\] (\w+) = new int\[(\w+)\]/g,'let $1 = Array($2).fill(0)').replace(/\b(\d+(?:\.\d+)?)[fL]\b/g,'$1').replace(/\.Length\b/g,'.length').replace(/\.IndexOf\(/g,'.indexOf(')
 .replace(/\(int\)/g,'').replace(/new \w+\[\] \{([^{}]*)\}/g,'[$1]').replace(/new \w+\[(\d+)\]/g,'Array($1).fill(0)')
 .replace(/\b(?:int|float|bool|string|long|Enemy|Effect|Shot|GuardianZone|Journal|IRelicInk)\s+([A-Za-z][\w]*)/g,'let $1');
}
// Resolve simple member references at build time. Dynamic scope lookups in
// the inner loops get expensive with hundreds of enemies and pickups.
function bindMembers(head,body) {
 const members=new Set([...head,...body].map(s=>s.match(/^obj\.(\w+)/)[1]));
 const tokens=/"(?:\\.|[^"\\])*"|\/\/[^\n]*|\.\w+|\b\w+\b/g;
 function bind(code,params=[]){
  return code.replace(tokens,t=>members.has(t)&&!params.includes(t)?'obj.'+t:t);
 }
 const methods=body.map(s=>{
  const at=s.indexOf('){')+2, code=s.slice(at);
  const params=s.slice(s.indexOf('(')+1,at-2).split(',').map(a=>a.split('=')[0].trim());
  // Keep original lexical semantics in the few methods with shadowed fields.
  for(const statement of code.matchAll(/\blet\s+([^;]+)/g)){
   const plain=statement[1].replace(/"(?:\\.|[^"\\])*"/g,'""');
   let depth=0, expect=true;
   for(const [t] of plain.matchAll(/[()[\],]|\w+/g)){
    if(expect && members.has(t)) return 'with(obj){'+s+'}\n';
    if(t==='('||t==='[')depth++;
    if(t===')'||t===']')depth--;
    expect=t===','&&depth===0;
   }
  }
  return bind(s,params);
 });
 return head.map(s=>bind(s)).join('')+methods.join('');
}
for(let [name,src] of Object.entries(groups)){
 let head=[],body=[];
 src=src.replace(/^        (?:private|public) (\w+) (\w+)\(([^)]*)\)\s*\{([\s\S]*?)^        \}/gm,(m,ret,n,args,code)=>{
  let arg=args.replace(/\b\w+\s+(\w+)/g,'$1');
  body.push('obj.'+n+'=function('+convert(arg)+'){'+convert(code)+'};\n');return '';
 });
 src=src.replace(/^        (?:private|public) (?:const )?([\w\[\]]+) ([^;]+);/gm,(m,type,fields)=>{
  for(let f of fields.includes('{') ? [fields] : fields.split(/,\s*(?=\w+\s*(?:=|,|$))/g)){
   head.push('obj.'+convert(f)+(f.includes('=')?'':type==='bool'?'=false':type==='string'?'=""':type==='IRelicInk'?'=null':'=0')+';\n');
  }
  return '';
 });
 if(src.replace(/\/\/[^\n]*/g,'').trim())console.log('leftover',src.trim().slice(0,140));
 prog+='function '+name+'(){const obj=this;\n'+bindMembers(head,body)+'}\n';
}
// Use the same game model and audio assets as Unity. The web view works in
// logical sprite IDs rather than the coordinates of Unity's texture sheets.
prog = require('./pixel.cjs')(prog);
const { createHash } = require('node:crypto');
const regions = require('./pixel/rect.json');
// Shared pixel art. The boot sheet still supplies effects, procedural masks
// and the remaining icons. Only the extracted rectangles use the new sheet.
const shared = new Map([
 ['pixel/kit.png','PixelKit.png'],
 ['pixel/rail.png','RailDepth.png'],
 ['pixel/rider.png','RailRider.png'],
 ['pixel/outpost.png','Outpost.png'],
 ['pixel/home.png','PixelTown.png'],
 ['pixel/armory.png','PixelForge.png']
]);
// The C# order is also used by RelicHost, including during a collapse.
const sceneList=all.match(/string\[\] floorTextures = new string\[\] \{ ([^}]+) \}/);
const floors=JSON.parse('['+sceneList[1]+']');
if(floors.length!==6||new Set(floors).size!==6)throw Error('Check room list');
const rooms=floors.map(name=>{
 const file=name+'.png', dest='pixel/'+file;
 const bytes=fs.readFileSync(dir+file);
 if(bytes.readUInt32BE(16)!==270||bytes.readUInt32BE(20)!==512)throw Error('Check dimensions of '+file);
 shared.set(dest,file);
 return dest;
});
const kitRegions={};
const kit=fs.readFileSync(dir+'PixelKit.png');
const nativeRects=[];
for (const t of JSON.parse(fs.readFileSync(dir+'PixelLayout.json','utf8')).tiles) {
 const {id,x,y,w,h,u,v,dw,dh}=t;
 if(kitRegions[id] || ![id,x,y,w,h,u,v,dw,dh].every(Number.isInteger) ||
    Math.min(id,x,y,u,v)<0 || Math.min(w,h,dw,dh)<1 ||
    x+w>kit.readUInt32BE(16) || y+h>kit.readUInt32BE(20) ||
    u+dw>2560 || v+dh>4094 || nativeRects.some(r=>
      u<r.u+r.dw && u+dw>r.u && v<r.v+r.dh && v+dh>r.v))
   throw Error('Invalid or overlapping PixelKit tile '+id);
 kitRegions[id]=[x,y,w,h];
 nativeRects.push(t);
}
for(let i=0;i<20;i++){
 const t=nativeRects.find(r=>r.id===700+i);
 if(!t||t.u!==1+52*i||t.v!==2049||t.w!==50||t.h!==50||t.dw!==50||t.dh!==50||
   nativeRects.some(r=>t!==r&&r.x<t.x+t.w&&t.x<r.x+r.w&&r.y<t.y+t.h&&t.y<r.y+r.h))
  throw Error('Invalid vein frame '+i);
}
for(let i=0;i<40;i++){
 const t=nativeRects.find(r=>r.id===720+i);
 if(!t||t.u!==1+51*i||t.v!==2102||t.dw!==50||t.w!==50||t.dh!==72||t.h!==72||
    nativeRects.some(r=>t!==r&&r.x<t.x+t.w&&t.x<r.x+r.w&&r.y<t.y+t.h&&t.y<r.y+r.h))
  throw Error('Invalid lodge artwork '+i);
}
for(let i=0;i<35;i++){
 const t=nativeRects.find(r=>r.id===760+i),pan=i>=32;
 if(!t||t.u!==(pan?2049+170*(i-32):2049+64*(i%8))||t.v!==(pan?3434:3177+64*Math.floor(i/8))||
    t.w!==(pan?168:62)||t.h!==(pan?64:62)||t.dw!==t.w||t.dh!==t.h||
    nativeRects.some(r=>t!==r&&r.x<t.x+t.w&&t.x<r.x+r.w&&r.y<t.y+t.h&&t.y<r.y+r.h))
   throw Error('Invalid expedition art '+i);
}
for(let i=0;i<11;i++){
 const t=nativeRects.find(r=>r.id===795+i),pan=i>=8;
 if(!t||t.u!==(pan?2049+162*(i-8):2049+64*i)||t.v!==(pan?2998:2933)||
    t.w!==(pan?160:62)||t.h!==(pan?176:62)||t.dw!==t.w||t.dh!==t.h||
    nativeRects.some(r=>t!==r&&r.x<t.x+t.w&&t.x<r.x+r.w&&r.y<t.y+t.h&&t.y<r.y+r.h))
   throw Error('Invalid awakening art '+i);
}
// A skill uses the same unmodified colors in the cards, on the battlefield
// and in the recap. Check its native stamp against Expedition.Tile.
const spells = new Set();
for(let i=0;i<24;i++){
 const id=i<6?24+i:i<12?140+i-6:60+i-12;
 const tile=nativeRects.find(t=>t.id===id);
 const left=i<6?192*i:i<12?90*(i-6):160*(i-12);
 const top=i<6?576:i<12?4004:2192;
 const span=i<6?190:i<12?88:158;
 if(!tile||tile.w!==40||tile.h!==40||tile.u!==left+1||tile.v!==top+1||
    tile.dw!==span||tile.dh!==span||spells.has(tile.y+','+tile.x))
   throw Error('Check skill artwork '+i);
 spells.add(tile.y+','+tile.x);
}
// The seven UI weapons and the pick share a native row. The original hand-held
// sprites retain their old pivots. Guard the row against an accidental re-pack.
for(let id=680;id<=687;id++){
 const t=nativeRects.find(r=>r.id===id);
 if(!t || t.u!==2+(id-680)*124 || t.v!==935 || t.dw!==122 || t.dh!==122 ||
    kitRegions[id][2]!==32 || kitRegions[id][3]!==32)
   throw Error('Check native equipment icon '+id);
}
fs.mkdirSync('public/pixel',{recursive:true});
// RelicBoard reuses the old wordmark rectangle for these six cells.
const logo=fs.readFileSync(dir+'RailLogo.png');
const rider=fs.readFileSync(dir+'RailRider.png');
const depth=fs.readFileSync(dir+'RailDepth.png');
if(logo.readUInt32BE(16)!==192 || logo.readUInt32BE(20)!==106 ||
   rider.readUInt32BE(16)!==800 || rider.readUInt32BE(20)!==160 ||
   depth.readUInt32BE(16)!==216 || depth.readUInt32BE(20)!==432 ||
   nativeRects.some(t=>t.u<994 && t.u+t.dw>2 && t.v<933 && t.v+t.dh>773))
 throw Error('Check rail sprites and title space in the native atlas');
const words=fs.readFileSync(dir+'Words.txt','utf8').trimEnd().split(/\r?\n/).map(line=>line.split('\t'));
if(words.some(row=>row.length!==5||row.some(x=>!x.trim()))||new Set(words.map(row=>row[0])).size!==words.length)
 throw Error('Check five-column language table');
// Keep the extra native glyph cells in sync with the same five-column catalog.
const alphabet=fs.readFileSync(dir+'Alphabet.txt','utf8').trimEnd();
const atlas=fs.readFileSync(dir+'LanguageType.png');
const town=fs.readFileSync(dir+'Outpost.png');
if(town.readUInt32BE(16)!==480||town.readUInt32BE(20)!==576||
   nativeRects.some(t=>t.u+t.dw>2048&&t.v+t.dh>3500&&t.u<2528&&t.v<4076))
 throw Error('Check native outpost sprite placement');
const outpostRects=Array.from({length:64},(_,k)=>{
 if(!k)return [0,0,216,96];
 if(k<13)return [(k-1)%3*64,96+Math.floor((k-1)/3)*64,64,64];
 if(k<16)return [224,(k-13)*64,256,64];
 if(k<40)return [224+k%4*64,192+Math.floor((k-16)/4)*64,64,64];
 return [k%5*40,352+Math.floor((k-40)/5)*40,40,40];
});
for(const [i,[x,y,w,h]] of outpostRects.entries()){
 if(x+w>480||y+h>576||outpostRects.slice(0,i).some(([a,b,u,v])=>x<a+u&&y<b+v&&a<x+w&&b<y+h))
  throw Error('Outpost tile overlap or overflow at '+(600+i));
}
const group=fs.readFileSync(d+'Glyphs.cs','utf8').match(/const string Characters = "([^"]+)"/)[1];
const type=fs.readFileSync(dir+'RelicType.png');
const typeHeight=44*Math.ceil(group.length/46);
if(type.readUInt32BE(16)!==2024 || type.readUInt32BE(20)!==typeHeight ||
   1060+typeHeight>1808 || new Set(group).size!==group.length ||
   nativeRects.some(t=>t.u<2024&&t.v+t.dh>1060&&t.v<1060+typeHeight))
 throw Error('Check RelicType glyph cells in the Unity atlas');
fs.mkdirSync('public/type',{recursive:true});
fs.copyFileSync(dir+'TypeLicense.txt','public/type/TypeLicense.txt');
const gothic=fs.readFileSync('Web/type/Gothic.woff2');
const digits=fs.readFileSync('Web/type/Figures.woff2');
if([gothic,digits].some(file=>file.toString('ascii',0,4)!=='wOF2'))throw Error('Invalid interface typeface');
const fontFile='type/gothic-'+createHash('sha256').update(gothic).digest('hex').slice(0,12)+'.woff2';
fs.writeFileSync('public/'+fontFile,gothic);
const charset=new Set(group+alphabet);
if(atlas.readUInt32BE(20)>2932-1430||atlas.readUInt32BE(16)!==504||atlas.readUInt32BE(20)!==24*Math.ceil(alphabet.length/21)||
   new Set(alphabet).size!==alphabet.length||[...words.flat().join('')+'마리只隻'].some(c=>!charset.has(c))||
   nativeRects.some(t=>t.u+t.dw>2048&&t.v+t.dh>1430&&t.v<1430+atlas.readUInt32BE(20)))
 throw Error('Check native language atlas and character coverage');
let s=fs.readFileSync('Web/player.html','utf8')
 .replaceAll('type/Gothic.woff2',fontFile)
 .replace('/* FIGURES */',()=>digits.toString('base64'))
 .replace('/* RAIL LOGO */',()=>logo.toString('base64'))
 .replace('/* CLOUD */',()=>fs.readFileSync('Web/cloud.js','utf8'))
 .replace('/* PREFERENCES */',()=>fs.readFileSync('Web/preferences.js','utf8'))
 .replace('/* LOCALIZATION */',()=>fs.readFileSync('Web/localization.js','utf8'))
 .replace('/* ROOMS */null',()=>JSON.stringify(rooms))
 .replace('/* WORDS */null',()=>JSON.stringify(words))
 .replace('/* MODEL */',()=>prog)
 .replace('/* SPRITES */null',()=>JSON.stringify(regions))
 .replace('/* OUTPOST */null',()=>JSON.stringify(outpostRects))
 .replace('/* PIXEL KIT */null',()=>JSON.stringify(kitRegions))
 .replace(/"pixel\/[a-zA-Z0-9]+\.png"/g,token=>{
  const file=JSON.parse(token);
  const bytes=fs.readFileSync(shared.has(file)?dir+shared.get(file):'Web/'+file);
  const version=createHash('sha256').update(bytes).digest('hex').slice(0,12);
  const name=file.slice(0,-4)+'-'+version+'.png';
  fs.writeFileSync('public/'+name,bytes);
  return JSON.stringify(name);
 });
fs.mkdirSync('public/Music',{recursive:true});
for(const track of ['Title','Opening','Tutorial','Home','Battle','Boss','Depths','Clear']){
 const file='Music/'+track+'.mp3';
 if(fs.statSync(dir+file).size<1024)throw Error('Missing audio data '+file);
 fs.copyFileSync(dir+file,'public/'+file);
}
s=s.replace('/* MUSIC PLAYER */',()=>fs.readFileSync('Web/music.js','utf8'));
const bank=dir+'FX/Bank.wav';
s=s.replace('/* SOUND CATALOG */null',()=>fs.readFileSync(dir+'FX/Catalog.json','utf8').trim());
fs.copyFileSync(bank,'public/SfxBank.wav');
s=s.replace('FILESfxBank.wav','SfxBank.wav?v='+fs.statSync(bank).size);
fs.writeFileSync('public/index.html',s);
