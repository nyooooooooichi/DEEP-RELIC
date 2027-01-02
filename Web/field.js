// Screen-space only. The mine, collision radii and camera stay in 432 x 820.
obj.Hud=function(boss){
    const pad=obj.menuPad;
    const title=obj.cave?obj.bgNames[obj.cave]:
        obj.mode===obj.RelicHunt?obj.ruinNames[obj.region]:
        obj.mode===obj.Escort?obj.routes[obj.railLine]:
        obj.mode===obj.Gates?obj.GateTitle():
        obj.IsTrial()?obj.modes[obj.mode]:
        obj.StrataMode()?(obj.mode===obj.Hard?"高難易度 ":"地下 ")+obj.floor+" 階":obj.modes[obj.mode];
    obj.uiSlide=-pad;
    obj.Tile(33,216,55,432,-114,obj.Dark);
    obj.Rect(0,0,432,63,0x171d50,.96);
    obj.Rect(0,62,432,2,0x5f76d6);
    obj.Rounded(10,8,47,47,9,0xffc150);
    obj.Rounded(12,10,43,43,8,0x29368b);
    obj.Tile(obj.save.portrait||210,33,31,42,42);
    obj.BadgeText("Lv."+obj.level,68,22,17,obj.Lavender,-1,48,1.35);
    obj.Label(title,187,22,16,obj.White,0,132);
    if(obj.mode===obj.RelicHunt)obj.HuntTime(307,23);
    else if(obj.mode===obj.Escort)obj.RailTime(307,23);
    else if(obj.mode===obj.Gates)obj.GateTime(307,23);
    else if(obj.IsTrial()){
        const left=Math.max(0,(obj.mode===obj.Daily?90:150)-obj.elapsed);
        obj.Pop(obj.Timer(Math.ceil(left)),307,23,20,left<15?obj.Coral:obj.Paper,85,1.6);
    }else{
        const beat=Math.sin(obj.moneyPulse*Math.PI/.34);
        obj.Tile(22,273,22,25+beat*5,25+beat*5);
        obj.BadgeText(obj.HomeNumber(obj.runGold),352,22,15+beat,obj.Paper,1,65,1.3);
    }
    if(obj.cave===3){
        obj.Label("採掘",68,45,13,obj.Mist,-1);
        obj.Meter(107,39,175,12,(obj.veinCount-obj.remaining)/Math.max(1,obj.veinCount),obj.Aqua);
        obj.Label((obj.veinCount-obj.remaining)+" / "+obj.veinCount,351,45,13,obj.Aqua,1);
    }else{
        obj.Label("XP",68,45,13,obj.Aqua,-1);
        obj.ExperienceMeter();
        obj.Label(obj.xp+" / "+obj.needed,352,45,13,obj.Aqua,1,76);
    }
    if(obj.openingLesson){
        obj.uiSlide=0;
        obj.MovementLesson();
        return;
    }
    obj.Rounded(367,10,49,44,10,0x89adff);
    obj.Rounded(369,12,45,40,9,0x384a99);
    obj.Rect(383,23,6,18,obj.White);obj.Rect(394,23,6,18,obj.White);
    obj.Zone(obj.Stop,358,0,72,64);
    if(boss>=0)obj.GuardianBar(obj.enemies[boss]);
    else if(obj.cave>0)obj.CaveHud();
    else if(obj.mode===obj.RelicHunt)obj.HuntHud();
    else if(obj.mode===obj.Gates)obj.GateHud();
    else if(obj.mode===obj.Escort)obj.RailHud();
    else if(obj.IsTrial())obj.TrialHud();
    else if(obj.StrataMode())obj.FaultHud();
    else if(obj.intro>0&&obj.mode!==obj.Rush)obj.Arrival();
    else{
        obj.Rounded(136,70,160,28,10,obj.Dark,.84);
        obj.Pop("討伐  "+obj.down,216,84,15,obj.Paper,145,1.25);
    }
    obj.uiSlide=0;
    if(boss>=0&&obj.enemies[boss].arrival>0)obj.GuardianIntro(obj.enemies[boss]);
    if(obj.chain>0&&obj.combo>2&&!obj.cave&&obj.endSlow<=0){
        const beat=Mathf.Clamp((obj.chain-2.22)/.28,0,1);
        obj.GlowText(obj.combo+"  COMBO",346,188-beat*3,(obj.combo>=20?21:16)+2*beat,
            obj.combo>=20?obj.Sun:obj.Gold,Math.min(1,obj.chain*2));
    }
    obj.uiSlide=pad;
    obj.Tile(33,216,750,432,156,obj.Dark);
    obj.Rounded(107,724,207,79,11,obj.Dark,.68);
    if(!obj.stick){
        obj.Tile(34,60,762,80,80,obj.Dark,.5);
        obj.Tile(36,60,762,72,72,obj.Mist,.51);
        obj.Tile(34,60,762,33,33,obj.Mist,.52);
    }
    obj.Radar();
    const entry=obj.portal>0&&obj.fuse<0;
    if(!obj.cave&&entry)obj.PortalFlare();
    if(obj.trainingRun&&entry&&!obj.cave){
        const y=709+4*Math.sin(5*obj.boardTime);
        obj.Tile(35,216,y,79,63,obj.Aqua,.62);
        obj.Tile(obj.Chevron,216,y,20,20,obj.White,1,Math.PI/2);
    }
    if(obj.mode===obj.RelicHunt)obj.RelicDeck();
    else if(entry||obj.cave>0){
        const action=obj.cave===1?"探索に戻る":obj.cave>0?"帰還する":"洞窟へ  "+Math.ceil(obj.portal);
        obj.Button(obj.Visit,action,119,733,184,59,0,18);
    }else if((obj.elapsed<6&&boss<0)||obj.danger>0&&obj.floor===1){
        obj.Label(obj.danger>0?"落石の円から逃げよう":"ドラッグで移動",211,750,16,obj.danger>0?obj.Gold:obj.White,0,196);
        obj.Label(obj.danger>0?"敵を巻き込もう":obj.StrataMode()?"鉱脈に近づくと自動で採掘":"攻撃は自動",211,777,14,obj.Mist,0,193);
    }else{
        if(obj.SlotSkill(0)<0){
            obj.Label(boss>=0?"赤い予告から離れよう":"敵の結晶でレベルアップ",210,751,15,obj.Mist,0,187);
        }else for(let i=0;i<6;i++)obj.SkillMeter(i);
        obj.Pop(obj.Timer(obj.elapsed),210,789,15,obj.Paper,99,1.25);
    }
    obj.uiSlide=0;
    // A floating joystick must remain centered on the finger, even if the
    // fixed deck moved down into the extra space on a tall phone.
    if(obj.stick&&!obj.save.hideStick){
        const x=obj.stickX,y=obj.stickY;
        const fade=Math.hypot(x-obj.ScreenX(obj.px),y-obj.ScreenY(obj.py))<94 ? .42 : .9;
        obj.Tile(34,x,y,92,92,obj.Dark,.46*fade);
        obj.Tile(36,x,y,92,92,obj.Aqua,.8*fade);
        obj.Tile(34,x+obj.axisX*32,y+obj.axisY*32,34,34,obj.White,.7*fade);
    }
};
obj.ExperienceMeter=function(){
    const value=Mathf.Clamp(obj.xpFill,0,1);
    obj.Rounded(92,38,180,14,5,0x4c386b);
    obj.Rounded(94,40,176,10,4,0x101538);
    const w=174*value;
    if(w>0){
        obj.Rect(95,41,w,8,0x17dce4);
        obj.Rect(95,41,w,2,0xb5fff8);
    }
    if(obj.xpPulse>0)obj.Tile(37,95+w,45,15,15,obj.White,2*obj.xpPulse);
};
