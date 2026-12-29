// The same terms and sentence fragments are consumed by the native renderer.
const terms=/* WORDS */null;
const byKey=new Map(),byInitial=new Map(),translations=new Map();
for(const row of terms){
 const key=row[0];
 byKey.set(key,row);
 if(!byInitial.has(key[0]))byInitial.set(key[0],[]);
 byInitial.get(key[0]).push(row);
}
for(const rows of byInitial.values())rows.sort((a,b)=>b[0].length-a[0].length);
function translate(value,lang){
 if(!lang||!/[ぁ-ヿ一-龥々]/u.test(value))return value;
 const exact=byKey.get(value);
 if(exact)return exact[lang];
 const key=lang+'|'+value;
 if(translations.has(key))return translations.get(key);
 let out='';
 for(let i=0;i<value.length;){
  const row=byInitial.get(value[i])?.find(r=>value.startsWith(r[0],i));
  const stem=row?.[0];
  let token=row?row[lang]:value[i];
  if(stem==='体'&&/[0-9]/.test(value[i-1]||''))token=['体','','마리','只','隻'][lang];
  if(lang===1&&(stem==='階'||stem==='階へ'||stem==='個'||stem==='回'||stem==='門'))token='';
  if(row&&lang===1&&/[A-Za-z0-9]$/.test(out)&&/^[A-Za-z-]/.test(token))out+=' ';
  out+=token;
  i+=row?row[0].length:1;
  if(row&&lang===1&&/[a-zA-Z]$/.test(token)&&/[0-9]/.test(value[i]||''))out+=' ';
 }
 if(translations.size>1024)translations.clear();
 out=out.trim();
 translations.set(key,out);
 return out;
}
