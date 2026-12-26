// Use the same unlocked Web Audio context as the effects, but an independent gain control.
let song=null,musicRequest=null,musicHidden=document.hidden,musicRetry=0,preparedSong=null;
function pauseMusic(){
 musicHidden=true;
 if(audio&&audio.state==='running')audio.suspend().catch(()=>{});
}
function resumeMusic(){
 musicHidden=document.hidden;
 if(!musicHidden&&(initialized||game.launching)&&(audio||!game.save.musicMuted))enableSound();
}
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
  if(!request.signal.aborted&&game.MusicTrack()===name){
   // If the browser is waiting for input, keep just the current scene ready.
   preparedSong={name,buffer};
  }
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
 if(musicHidden||document.hidden||(!initialized&&!game.launching))return;
 const name=game.MusicTrack();
 if(!audio)return;
 if(preparedSong&&preparedSong.name!==name)preparedSong=null;
 if(musicRequest&&musicRequest.name!==name){
  musicRequest.request.abort();
  musicRequest=null;
 }
 if(!name){
  if(song)fadeSong(song,.16);
  song=null;
  return;
 }
 if(preparedSong){
  if(audio.state!=='running')return;
  startSong(name,preparedSong.buffer);
  preparedSong=null;
 }
 if(song?.name===name){
  const volume=game.MusicVolume();
  if(song.volume!==volume){
   song.gain.gain.setTargetAtTime(volume,audio.currentTime,.12);
   song.volume=volume;
  }
 }else if(!musicRequest&&performance.now()>=musicRetry)loadSong(name);
}
