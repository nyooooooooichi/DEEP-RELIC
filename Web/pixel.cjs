// Web-only bindings for the indexed renderer. Keep simulation, inventory and
// serialization in the C# exporter. Fail the build if a shared hook moves.
const fs = require('node:fs');
module.exports = function pixelView(model) {
  function change(from, to) {
    const at=model.indexOf(from);
    if (at<0 || model.indexOf(from,at+from.length)!==-1)
      throw Error('Expected one web view hook: '+from);
    model=model.slice(0,at)+to+model.slice(at+from.length);
  }
  function method(name, replacement='') {
    const pattern=new RegExp('^(with\\(obj\\)\\{)?obj\\.'+name+'=function\\([\\s\\S]*?^\\};\\n','gm');
    const matches=[...model.matchAll(pattern)];
    if(matches.length!==1) throw Error('Expected one exported method: '+name);
    const [body,wrapped]=matches[0];
    change(body+(wrapped?'}\n':''),replacement);
  }

  // The new home shares navigation, progress and touches with the other pages.
  for (const k of ['IdleShortcut','PowerStrip','Shortcut','FloorArrow','Balance','HomeBar','FloorRoute','Depart']) method(k);
  method('Front',fs.readFileSync('Web/home.js','utf8'));
  method('RouteOffset','obj.RouteY=function(){\n            return 489 + obj.menuPad * 0.64;\n};\n');
  change('obj.Navigation=function(current){',`obj.Navigation=function(current){
            if (current == 2) { obj.HomeNav(); return; }`);
  change('i == 4 ? obj.OpenShop : i == 2 ? obj.GoHome : i == 3 ? obj.OpenModes : obj.OpenGear + i','obj.TabAction(i)');
  change('let y = obj.page == obj.Home ? 444 :','let y = obj.page == obj.Home ? 222 - 0.55 * obj.menuPad :');
  change('x >= 68 && x <= 364 && y >= 522 + obj.RouteOffset() && y <= 582 + obj.RouteOffset()',
         'x >= 66 && x <= 366 && Mathf.Abs(y - obj.RouteY()) <= 28');
  change('if (x < obj.hotX[i] || y < obj.hotY[i] || x > obj.hotX[i] + obj.hotW[i] || y > obj.hotY[i] + obj.hotH[i]) continue;',
    `if (y < obj.hotY[i] || y > obj.hotY[i] + obj.hotH[i]) continue;
                let left = obj.hotX[i], right = left + obj.hotW[i];
                if (obj.page == obj.Home && obj.hotY[i] == obj.departTop + obj.menuPad)
                {
                    // Follow the diagonal edges between the three buttons.
                    let offset = (obj.departTop + obj.menuPad + 40 - y) * 0.25;
                    if (obj.actions[i] != obj.OpenSpirits) left += offset;
                    if (obj.actions[i] != obj.ToTrials) right += offset;
                }
                if (x < left || x > right) continue;`);
  change('obj.menuLeft = obj.hotX[i] - 5;', 'obj.menuLeft = left - 5;');
  change('obj.menuRight = obj.hotX[i] + obj.hotW[i] + 5;', 'obj.menuRight = right + 5;');

  // Remember the origin of shortcuts, for both the arrow and Back.
  change('obj.profileFromHome = false;', 'obj.profileFromHome = false;\nobj.ringsFromHome = false;\nobj.trialsFromHome = false;');
  change('if (obj.page == obj.RingPage) { obj.OpenSmithy(); return; }',
         'if (obj.page == obj.RingPage) { obj.Act(obj.ringsFromHome ? obj.GoHome : obj.OpenForge); return; }');
  change('if (obj.page == obj.Trials) { obj.page = obj.Modes; return; }',
         'if (obj.page == obj.Trials) { obj.page = obj.trialsFromHome ? obj.Home : obj.Modes; return; }');
  change('if (obj.page == obj.Workshop && action == obj.ChooseRings)',
         'if ((obj.page == obj.Workshop || obj.page == obj.Home) && action == obj.ChooseRings)');
  change('obj.OpenRings=function(){','obj.OpenRings=function(){\n            obj.ringsFromHome = obj.page == obj.Home;');
  change('obj.Header("指輪工房", obj.OpenForge);','obj.Header("指輪工房", obj.ringsFromHome ? obj.GoHome : obj.OpenForge);');
  change('obj.Header("限定挑戦", obj.OpenModes);','obj.Header("限定挑戦", obj.trialsFromHome ? obj.GoHome : obj.OpenModes);');
  change('if ((obj.page == obj.Modes || obj.page == obj.Missions) && action == obj.ToTrials) { obj.page = obj.Trials; return true; }',
    `if ((obj.page == obj.Modes || obj.page == obj.Missions || obj.page == obj.Home) && action == obj.ToTrials)
            {
                obj.trialsFromHome = obj.page == obj.Home;
                obj.page = obj.Trials;
                return true;
            }`);

  // Replace texture coordinates with atlas IDs for icons, panels and effects.
  method('Rounded');
  method('Label');
  method('Tile',fs.readFileSync('Web/primitives.js','utf8'));
  change('obj.UiQuad(1442, obj.TrayTop + (vault ? 137 : 2), 604, 131,','obj.UiQuad(vault?245:244,0,0,0,');
  change('obj.UiQuad(2304 - srcW * 0.5, 569 + 114 * kind - srcH * 0.5, srcW, srcH,','obj.UiQuad(246+kind,1,srcW/510,srcH/112,');
  change(`obj.UiQuad(shape % 8 * obj.ArtCell + 1, obj.ArtTop + Mathf.FloorToInt(shape / 8) * obj.ArtCell + 1,
                obj.ArtCell - 2, obj.ArtCell - 2,`, 'obj.UiQuad(220+shape,0,0,0,');
  change('obj.SpiritArt();\n            obj.Hero();',`if (obj.bossOut && !obj.bossDead && obj.cave===0) {
                for(let j=0;j<obj.hazards.length;j++){
                    const mark=obj.hazards[j];
                    if(mark.left<=0||mark.wait<=0||!obj.Visible(mark.x,mark.y,255))continue;
                    const radius=mark.radius;
                    for(let n=0;n<4;n++){
                        const dx=n===0?1:n===2?-1:0,dy=n===1?1:n===3?-1:0;
                        const x=mark.x+dx*radius,y=mark.y+dy*radius;
                        obj.Tile(32,x,y,dx?7:11,dx?11:7,0x670c26,.92);
                        obj.Tile(32,x,y,dx?4:8,dx?8:4,0xff4362);
                        obj.Tile(32,x-dx,y-dy,dx?2:6,dx?6:2,0xffedb2);
                    }
                }
            }
            obj.SpiritArt();
            obj.Hero();`);

  // Hand positions refer to the trimmed weapon sprites, in both poses.
  change('[ 38, 38, 36, 37 ]','[ 38, 43, 38, 37 ]');
  change('[ 0.277, 0.360, 0.215, 0.335 ]','[ 0.277, 0.295, 0.215, 0.315 ]');
  change('[ 0.746, 0.457, 0.592, 0.700 ]','[ 0.746, 0.457, 0.649, 0.69 ]');
  change('[ 0.79, 2.73, 0.13, 1.067 ]','[ 0.79, 2.59, 0.22, 1.067 ]');
  change('obj.UiQuad(obj.partLeft[id], 923, obj.partWidth[id], obj.partHeight[id],',
         'obj.UiQuad(id===0 && obj.lobbyScale>0 && obj.time%4.6>4.45 ? 209 : 200+id,0,0,0,');
  change('(obj.page == obj.Gear ? 206 : 207) + (cx - obj.px)', '(obj.page == obj.Gear ? 206 : 203) + (cx - obj.px)');
  const start='let lobby = lobbyScale > 0 || liftScale > 0;';
  const end='0.87 - stride * 0.75 - aim * 0.5, front);';
  change(start,start+'\n            if(lobbyScale>0)ink.beginActor(page===Gear?206:203,(page===Gear?280:406)+uiSlide,lobbyScale);');
  change(end,end+'\n            if(lobbyScale>0)ink.endActor();');
  change('let gripAngle = angle;',`let gripAngle = angle;
            if(lobbyScale>0 && WeaponId()===1){
                handX+=3;
                gripAngle=0.11+breath*.025;
                Brush(ArrowHead,px+handX+2,py+handY,28,14,-.06,.97);
            }`);
  const arm='Limb(4, side, rootX + 5, rootY + 3, handX - 1, handY, 10, back);';
  const held='if (!digging && WeaponId() >= 3) RelicWeapon';
  change(arm,'');
  change(held,arm+'\n            '+held);

  // Glints line up with the new illustrations.
  change('let lightX = obj.storyIndex == 0 ? 223 : obj.storyIndex == 1 ? 272 : 263;', 'let lightX = [265,301,279][obj.storyIndex];');
  change('let lightY = obj.storyIndex == 0 ? 322 : obj.storyIndex == 1 ? 358 : 442;', 'let lightY = [470,420,225][obj.storyIndex];');
  change('obj.Tile(35, 350, 551, 116, 122,','obj.Tile(35, 345, 595, 116, 122,');
  change('obj.Tile(37, 360, 267, 18 + pulse','obj.Tile(37, 353, 297, 18 + pulse');
  change('obj.Tile(37, 215, 66, 12 + pulse','obj.Tile(37, 206, 66, 12 + pulse');
  return model;
};
