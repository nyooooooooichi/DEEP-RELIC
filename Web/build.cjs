// Export the supported C# subset used by this playtest. Run from the repository root.
const fs=require('fs');
const d='Assets/DeepRelic/Runtime/', dir='Assets/Resources/DeepRelic/';
const all=fs.readdirSync(d).filter(s=>s.endsWith('.cs')&&s!=='Calc.cs'&&s!=='Glyphs.cs').map(s=>fs.readFileSync(d+s,'utf8')).join('\n');
const source=fs.readFileSync(d+'Glyphs.cs','utf8');
const font={glyphs:JSON.parse(source.match(/Characters = (.*);/)[1]),widths:JSON.parse('['+source.match(/Advance = .*?\{(.*?)\}/)[1]+']')};
let prog='const Glyphs='+JSON.stringify({Characters:font.glyphs,Advance:font.widths,Extra:source.match(/Extra = "(.*?)"/)[1],BattleType:source.match(/BattleType = "(.*?)"/)[1]})+';\n'+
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
fs.mkdirSync('public',{recursive:true});
let s=fs.readFileSync('Web/player.html','utf8').replace('/* MODEL */',()=>prog);
for (let file of ['Armory.jpg','Sanctuary.jpg','Vault.jpg','Cavern.jpg','Railway.jpg','Relics.png','SkillIcons.png','CombatArt.png','Guardians.png','Treasury.png','Ores.png','Starfall.png','AmberMine.jpg','StarGate.jpg','Return.jpg','Lantern.jpg','Descent.jpg']){
  fs.copyFileSync(dir+file,'public/'+file);
  s=s.replace('FILE'+file,file);
}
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
