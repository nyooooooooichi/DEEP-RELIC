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
  method('Header');
  method('Button');
  method('Navigation',fs.readFileSync('Web/menu.js','utf8'));
  // A common palette across the browser menus. Leave skill and rarity hues alone.
  const theme={Mist:'d0d9ff',Navy:'192052',Rim:'696cc2',Dark:'0b0f30',Outline:'090e2b',Gold:'ffda77'};
  for(const [name,rgb] of Object.entries(theme)){
    const old=model.match(new RegExp('obj\\.'+name+' = 0x[0-9a-f]+;'))[0];
    change(old,'obj.'+name+' = 0x'+rgb+';');
  }
  change('border = 0x476481, fill = 0x0a1b31','border = 0x737fcd, fill = 0x292d5e');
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

  // Keep the exported rank ordering, clipping and scroll correction.
  method('GearTile');
  method('GearStats',fs.readFileSync('Web/gear.js','utf8'));
  function viewSection(first,last,to){
    const begin=model.indexOf(first), end=model.indexOf(last,begin);
    if(begin<0||end<begin)throw Error('Missing view section: '+first);
    change(model.slice(begin,end),to);
  }
  viewSection('obj.Rounded(122, 301, 188, 34,','obj.GearStats();','');
  viewSection('obj.Rect(0, 404, 432, 416 + obj.menuPad','obj.Medal(216, 405',
    'obj.RackUnderlay();\n            obj.Line(0,405,432,405,2,0x8371d0);\n            ');
  viewSection('obj.Rounded(12, 413, 118, 40','obj.FillRack();','obj.FilterBar();\n            ');
  change('obj.Pollen(14, obj.Gold);','obj.Rect(0,65,432,280,0x111340,.27);obj.Pollen(7, obj.Gold);');
  change('obj.lobbyScale = 2.64 - 0.18 * (1 - enter);',
         'obj.lobbyScale = (obj.WeaponId()>=3?2.32:2.43) - 0.13 * (1 - enter);');
  change('obj.Arrow(obj.GoHome, 37, 32, -1, true);',
         'obj.Arrow(obj.gearDetail||obj.rankGuide?obj.CloseGear:obj.GoHome, 37, 32, -1, true);');

  // Extend the two HUD edges without changing world space or touch vectors.
  method('ExperienceMeter');
  method('Hud',fs.readFileSync('Web/field.js','utf8'));
  change('obj.MenuPadding=function(height){',
    'obj.MenuPadding=function(height){\n            if(!obj.launching&&obj.IsBoard())return Mathf.Clamp((height-820)/2,0,100);');
  change('cy < -ext || cy > 820 + ext','cy < -obj.menuPad-ext || cy > 820+obj.menuPad+ext');
  change('obj.Rect(0, 0, 432, 820, obj.Dark, (obj.page == obj.Choice',
         'obj.Rect(0, -obj.menuPad, 432, 820+2*obj.menuPad, obj.Dark, (obj.page == obj.Choice');
  change('let goalX = coin ? 288 : 87 + 271 *','let goalX = coin ? 273 : 95 + 174 *');
  change('let goalY = coin ? 28 : 52;', 'let goalY = (coin ? 22 : 45)-obj.menuPad;');
  change('obj.Label("" + Mathf.CeilToInt(100 * left / obj.required) + "%", 152, 85, 15, c);',
         'obj.Label("残り " + left, 195, 85, 14, obj.Mist, 0, 88);');
  change('obj.Meter(60, 96, 312, 10, 1 * left / obj.required, c);',
         'obj.Meter(60, 96, 312, 10, 1 - left/obj.required, c);');
  change('obj.Label(name, 40, 73, 16, obj.White, -1, 184);','obj.Label(name, 40, 81, 16, obj.White, -1, 166);');
  change('obj.Label(move, 332, 74, 14,','obj.Label(move, 332, 81, 14,');
  change(' + "%", 390, 74, 14,',' + "%", 390, 81, 14,');
  change('obj.Rounded(x, y, w, h, h / 2, 0x020b19);',
         'obj.Rounded(x, y, w, h, h / 2, 0x3d4779);');
  // Keep the shared skill preview math and selection logic. The dark panels
  // use the same colors for offense, support, evolution and bonus rewards.
  change('obj.Rounded(22, y + 4, 388, 133, 12, evolution ? 0xffebc0 : 0xfff6dc);',
         'obj.Rounded(21, y+3,390,135,12,evolution?0x521d42:0x242857);');
  change('obj.Rounded(31, y + 13, 95, 115, 8, edge);',
         'obj.Rounded(31,y+13,95,115,8,0x161947); obj.Rounded(31,y+13,95,115,8,border,.12);');
  change('142, y + 26, 21, obj.Outline, -1, 158','142, y + 26, 21, obj.White, -1, 158');
  change('142, y + 76, 16, 0x694422','142, y + 76, 16, obj.Gold');
  change('obj.notes[id], 142, y + 55, 15, 0x394561','obj.notes[id], 142, y + 55, 15.5, 0xe4d8f6');
  change('obj.Growth(id, rank), 142, y + 81, 16, edge','obj.Growth(id, rank), 142, y + 81, 16, evolution?obj.Gold:border');
  change('ready || evolution ? 0x872536 : 0x213958','ready || evolution ? 0x872536 : 0x151939');
  // Replace texture coordinates with atlas IDs for icons, panels and effects.
  method('Rounded');
  method('Label');
  method('Pop');
  method('GlowText');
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

  // Only the pick uses the Unity attachment. The seven weapons share the
  // same native grid and handedness as the idle frames in scout.png.
  method('RelicWeapon');
  change('[ 0.277, 0.360, 0.215, 0.335 ]','[ 0.277, 0.360, 0.215, 0.315 ]');
  change('[ 0.746, 0.457, 0.592, 0.700 ]','[ 0.746, 0.457, 0.592, 0.69 ]');
  change('obj.UiQuad(obj.partLeft[id], 923, obj.partWidth[id], obj.partHeight[id],',
         'obj.UiQuad(id===0 && obj.liftScale>0 && (obj.time+.7)%3.2>3.06 ? 209 : 200+id,0,0,0,');
  change('(obj.page == obj.Gear ? 206 : 207) + (cx - obj.px)', '(obj.page == obj.Gear ? 203 : 205) + (cx - obj.px)');
  const hero='with(obj){obj.Hero=function(){';
  change(hero,fs.readFileSync('Web/pose.js','utf8')+hero+'\n            if(lobbyScale>0){ Stand(); return; }');

  // Widen the resting stance, preserving the original stride at full speed.
  change('layer * (6.8 - weight * 4.2)', 'layer * (11.6 - weight * 9)');
  change('43, 31.6, lean * 0.56 + headNod','47, 29, lean * 0.56 + headNod');
  change('rootX - 11.5 + 5.6 * stride','rootX - 14 + 5.6 * stride');
  viewSection('if (!digging && WeaponId() >= 3) RelicWeapon', 'Part(5, side, handX',
    `const held=digging ? -1 : WeaponId();
            if(digging) Attach(3,side,handX,handY,gripAngle);
            else Wield(held,side,handX,handY,gripAngle,aim);
            `);
  change('Part(5, side, elbowX + 0.8 + 4.2 * stride, elbowY + 3.3 - 2.7 * pace,',
    `const freeX=elbowX+.8+4.2*stride,freeY=elbowY+3.3-2.7*pace;
            if(held===3) Wield(held,-side,-freeX,freeY,-.91+.14*stride,1);
            Part(5, side, freeX, freeY,`);

  // Draw the cart rails in the same copper and blue-steel palette as the title.
  change('0x754534 : 0x694231','0x93493a : 0x783c43');
  change('obj.Rect(x, sy, 110, 6, 0x282735);','obj.Rect(x, sy, 110, 7, 0x111335);');
  change('obj.Rect(x, sy, 110, 2, 0x95a7b8);',
    'obj.Rect(x,sy+1,110,4,0x4958a2);obj.Rect(x,sy+1,110,1.5,0x95b5ee);');
  change('(obj.page == obj.Offline ? 0.16 : 0.58) + 0.28','(obj.page == obj.Offline ? 0.16 : 0.46) + 0.28');
  change('obj.Rounded(x + 1.25, y + 1.25, w - 2.5, h - 2.5, r - 1, fill);',
    'obj.Rounded(x+2,y+2,w-4,h-4,r-1,fill);\n            if(w>=140 && h>=50){obj.Rect(x+8,y+3,w-16,3,border,.18);obj.Rect(x+8,y+h-6,w-16,4,obj.Navy,.34);}');
  // Glints line up with the new illustrations.
  change('let lightX = obj.storyIndex == 0 ? 223 : obj.storyIndex == 1 ? 272 : 263;', 'let lightX = [268,315,268][obj.storyIndex];');
  change('let lightY = obj.storyIndex == 0 ? 322 : obj.storyIndex == 1 ? 358 : 442;', 'let lightY = [499,457,277][obj.storyIndex];');
  change('obj.Tile(35, 350, 551, 116, 122,','obj.Tile(35, 334, 588, 116, 122,');
  change('obj.Tile(37, 360, 267, 18 + pulse','obj.Tile(37, 376, 338, 18 + pulse');
  change('obj.Tile(37, 215, 66, 12 + pulse','obj.Tile(37, 192, 67, 12 + pulse');
  return model;
};
