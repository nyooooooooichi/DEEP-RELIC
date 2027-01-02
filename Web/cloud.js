// Sign-in codes stay in memory for this session. The guest path makes no network request.
const vaultUrl='https://pomtaedcrzxbgpidmgic.supabase.co/functions/v1/relic-vault';
function enterCode(){
 return new Promise(resolve=>{
  const box=document.createElement('dialog'),t=s=>translate(s,game.save.language);
  box.className='vault';
  box.innerHTML='<form method="dialog"><label for="vault-key"></label><input id="vault-key" type="password" maxlength="70" autocomplete="off" spellcheck="false" autocapitalize="characters"><button value="login"></button><button value="cancel" type="button"></button></form>';
  const input=box.querySelector('input'),buttons=box.querySelectorAll('button');
  box.querySelector('label').textContent=t('引き継ぎコード');
  buttons[0].textContent=t('コードでログイン');
  buttons[1].textContent=t('キャンセル');
  buttons[1].onclick=()=>box.close('cancel');
  // A tap on the dialog backdrop only cancels. Ignore selection drags.
  let start=null;
  const outside=e=>{
   const r=box.getBoundingClientRect();
   return e.clientX<r.left||e.clientX>r.right||e.clientY<r.top||e.clientY>r.bottom;
  };
  box.onpointerdown=e=>{
   start=e.isPrimary&&e.button===0&&outside(e)?{id:e.pointerId,x:e.clientX,y:e.clientY}:null;
  };
  box.onpointercancel=()=>{start=null};
  box.onpointermove=e=>{
   if(start&&(!outside(e)||Math.hypot(e.clientX-start.x,e.clientY-start.y)>12))start=null;
  };
  box.onpointerup=e=>{
   if(start&&start.id===e.pointerId&&outside(e)&&Math.hypot(e.clientX-start.x,e.clientY-start.y)<=12)box.close('cancel');
   start=null;
  };
  box.onclose=()=>{
   const code=input.value.replace(/[\s-]/g,'').toUpperCase();
   input.value='';box.remove();
   resolve(box.returnValue==='login'?code:null);
  };
  document.body.appendChild(box);box.showModal();input.focus();
 })
}
async function serviceCloud(){
 const action=game.cloudRequest;
 if(!action)return;
 game.cloudRequest=0;
 if(action===game.CopyCode){
  try{await navigator.clipboard.writeText(game.cloudCode);game.VaultDone(200)}
  catch{game.VaultDone(403)}
  return
 }
 const ctl=new AbortController();
 let timer;
 try{
  let code=game.cloudCode;
  if(action===game.ReadVault){
   code=await enterCode();
   if(code===null){game.VaultDone(0);return}
  }
  const creating=action===game.NewVault;
  if(!creating&&!/^[2-9A-HJ-NP-Z]{32}$/.test(code)){game.VaultDone(401);return}
  const op=creating?'create':action===game.WriteVault?'write':action===game.EraseVault?'delete':'read';
  const request={op,key:code,revision:game.cloudRevision};
  if(op==='create'||op==='write'){
   if(!game.save.Valid()||game.save.prologuePending){game.VaultDone(422);return}
   request.progress={...game.save,savedAt:now()};
  }
  timer=setTimeout(()=>ctl.abort(),25000);
  const res=await fetch(vaultUrl,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify(request),credentials:'omit',cache:'no-store',referrerPolicy:'no-referrer',signal:ctl.signal});
  if(!res.ok){game.VaultDone(res.status===403?503:res.status);return}
  const reply=await res.json();
  if(op==='delete'&&reply.deleted){game.VaultClosed(true);return}
  const next=parseJournal(reply.progress,true);
  if(!next||next.prologuePending||!Number.isSafeInteger(reply.revision)||reply.revision<1||
     (creating&&!/^[2-9A-HJ-NP-Z]{32}$/.test(reply.key))){game.VaultDone(422);return}
  if(action===game.LoadVault){
   // Fetch once more so a newer save cannot replace the preview the player confirmed.
   if(reply.revision!==game.cloudRevision){game.VaultDone(409);return}
   game.VaultDone(0);game.storageRequest=game.SwapSnapshot;manualSave(next);
  }else game.VaultReady(creating?reply.key:code,reply.revision,next,creating);
 }catch{game.VaultDone(503)}
 finally{clearTimeout(timer)}
}
