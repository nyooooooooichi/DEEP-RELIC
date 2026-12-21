// Use the same unlocked Web Audio context as the effects, but an independent gain control.
const musicButton=document.getElementById('musicStart');
let song=null,musicRequest=null,musicHidden=document.hidden,musicRetry=0,musicHint='';
function pauseMusic(){
 musicHidden=true;
 if(audio&&audio.state==='running')audio.suspend().catch(()=>{});
}
function resumeMusic(){
 musicHidden=document.hidden;
 if(!musicHidden&&audio&&audio.state!=='running')audio.resume().catch(()=>{});
}
function musicHintAt(where){
 if(where===musicHint)return;
 musicHint=where;
 musicButton.hidden=!where;
 if(!where)return;
 const box=canvas.getBoundingClientRect();
 musicButton.style.top=(box.top+box.height*where/820)+'px';
}
addEventListener('resize',()=>{musicHint=-1});
musicButton.addEventListener('click',()=>{musicRetry=0;enableSound()});
function fadeSong(s,duration){
 const t=audio.currentTime;
 s.gain.gain.cancelScheduledValues(t);
 s.gain.gain.setTargetAtTime(0,t,duration/4);
 s.source.stop(t+duration);
}
function startSong(name,buffer){
 const source=audio.createBufferSource(),gain=audio.createGain(),t=audio.currentTime;
 source.buffer=buffer;
 source.loop=true;
 source.connect(gain);gain.connect(mixer);
 source.onended=()=>{source.disconnect();gain.disconnect();if(song?.source===source)song=null};
 const volume=game.MusicVolume();
 gain.gain.value=0;
 gain.gain.setTargetAtTime(volume,t,song ? .20 : .09);
 source.start(t);
 if(song)fadeSong(song,.85);
 song={name,source,gain,volume};
}
async function loadSong(name){
 const request=new AbortController();
 musicRequest={name,request};
 try{
  const response=await fetch('Music/'+name+'.mp3',{signal:request.signal});
  if(!response.ok)throw Error('HTTP '+response.status);
  const bytes=await response.arrayBuffer();
  if(request.signal.aborted)return;
  const buffer=await audio.decodeAudioData(bytes);
  if(!request.signal.aborted&&game.MusicTrack()===name)startSong(name,buffer);
 }catch(e){
  if(!request.signal.aborted){
   musicRetry=performance.now()+8000;
   console.warn('BGM',name,e.message);
  }
 }finally{
  if(musicRequest?.request===request)musicRequest=null;
 }
}
function syncMusic(){
 if(musicHidden||document.hidden)return;
 const name=game.MusicTrack();
 const running=audio?.state==='running';
 const hint=game.launching?590:game.page===game.Story?114:game.page===game.Home?198:0;
 musicHintAt(name&&(!running||musicRetry>performance.now())?hint:0);
 if(!audio)return;
 if(musicRequest&&musicRequest.name!==name){
  musicRequest.request.abort();
  musicRequest=null;
 }
 if(!name){
  if(song)fadeSong(song,.16);
  song=null;
  return;
 }
 if(!running)return;
 if(song?.name===name){
  const volume=game.MusicVolume();
  if(song.volume!==volume){
   song.gain.gain.setTargetAtTime(volume,audio.currentTime,.12);
   song.volume=volume;
  }
 }else if(!musicRequest&&performance.now()>=musicRetry)loadSong(name);
}
