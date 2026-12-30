// Keep the manual snapshot separate from the active v1 journal. A restore
// swaps them so the user can undo it, without restoring obsolete preferences.
const snapshotKey=idSave+'.manual';
let storageLocked=false;
function readActive(){
 // Never replace a previous journal if it could not be read or preserved.
 storageLocked=true;
 const raw=localStorage.getItem(idSave);
 let current=null;
 if(raw!==null){
  try{current=loadJournal(idSave)}catch(e){}
  if(!current){
   const recovery=idSave+'.recovery';
   const prior=localStorage.getItem(recovery);
   if(prior!==null&&prior!==raw)throw Error('Recovery slot is in use');
   localStorage.setItem(recovery,raw);
   if(localStorage.getItem(recovery)!==raw)throw Error('Recovery failed');
  }
 }
 storageLocked=false;
 return current;
}
function loadJournal(key,full=false){
 const raw=localStorage.getItem(key);
 if(!raw)return null;
 return parseJournal(JSON.parse(raw),full);
}
function parseJournal(fields,full){
 if(!fields||typeof fields!=='object'||Array.isArray(fields))return null;
 const journal=new Journal();
 for(const name of Object.keys(journal)){
  const ref=journal[name];
  if(typeof ref==='function')continue;
  if(!Object.prototype.hasOwnProperty.call(fields,name)){
   if(full&&['version','savedAt','depth','playerLv','stock','ranks','copies','levels'].includes(name))return null;
   continue;
  }
  const value=fields[name];
  if(Array.isArray(ref)){
   if(!Array.isArray(value)||!value.every(Number.isSafeInteger))return null;
  }else if(typeof ref!==typeof value||typeof value==='number'&&!Number.isSafeInteger(value))return null;
  journal[name]=value;
 }
 return journal.Valid()?journal:null;
}
function writeJournal(key,value){
 if(storageLocked)throw Error('Storage is unavailable');
 const text=JSON.stringify(value);
 localStorage.setItem(key,text);
 if(localStorage.getItem(key)!==text)throw Error('Save was not persisted');
}
function save(){
 if(!initialized)return;
 game.save.savedAt=now();
 try{writeJournal(idSave,game.save);game.storageError=false}
 catch(e){game.storageError=true}
 game.changed=false;
}
function manualSave(remote=null){
 const swap=game.storageRequest===game.SwapSnapshot;
 let old=null, written=false;
 try{
  if(!game.save.Valid())throw Error('Invalid journal');
  old=localStorage.getItem(snapshotKey);
  const next=remote||(swap?loadJournal(snapshotKey,true):null);
  if(swap&&(!next||next.prologuePending))throw Error('Invalid snapshot');
  game.save.savedAt=now();
  if(swap){
   next.CopyPreferences(game.save);
   next.savedAt=now();
   next.idleSince=Math.max(next.idleSince,game.save.idleSince);
  }
  const fresh=remote&&game.save.prologuePending;
  if(!fresh){
   writeJournal(snapshotKey,game.save);
   written=true;
  }
  const copy=loadJournal(snapshotKey,true);
  if(!copy&&!fresh)throw Error('Invalid snapshot');
  if(swap){
   writeJournal(idSave,next);
   data=next;
   game.Init(data,game.seed,0);
   syncClock();
  }
  game.storageError=false;
  game.FinishSnapshot(true,copy);
 }catch(e){
  if(written)try{
   if(old===null)localStorage.removeItem(snapshotKey);
   else localStorage.setItem(snapshotKey,old);
  }catch(ignore){}
  game.storageError=true;
  game.FinishSnapshot(false,null);
 }
}
