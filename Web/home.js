// Home is laid out in the same 432-unit space as the other game screens.
// The camera stays on the platform. The top and bottom HUD follow the safe area.
obj.LobbyLayer=function(slot,top,bottom,key,draw){
    obj.ink.HomeLayer(obj.uiSlide,obj.uiAlpha,slot,top,bottom,key,draw);
};
obj.Plaque=function(g, points, fill, rim, weight=1){
    g.beginPath();
    g.moveTo(points[0],points[1]);
    for (let i=2;i<points.length;i+=2) g.lineTo(points[i],points[i+1]);
    g.closePath();
    if (fill) { g.fillStyle=fill; g.fill(); }
    if (rim) { g.strokeStyle=rim; g.lineWidth=weight; g.stroke(); }
};
obj.Wash=function(g,top,bottom,colors){
    const paint=g.createLinearGradient(0,top,0,bottom);
    colors.forEach((c,i)=>{
        paint.addColorStop(i/colors.length,c);
        paint.addColorStop((i+1)/colors.length,c);
    });
    return paint;
};
obj.HomeNumber=function(n){
    if (n>=1000000000) return Math.floor(n/100000000)/10+"B";
    if (n>=1000000) return Math.floor(n/100000)/10+"M";
    return String(n);
};
obj.Balance=function(icon, amount, x, w){
    obj.Rounded(x,12,w,30,9,0x667ddd,0.9);
    obj.Rounded(x,10,w,30,9,0x131a43);
    obj.Tile(icon,x+13,25,33,33);
    obj.Pop(amount,x+(w+24)/2,25,16.5,obj.Paper,w-31,1.45);
};
obj.HomeBar=function(){
    const save=obj.save, push=obj.PressDepth(obj.OpenSettings);
    obj.LobbyLayer(0,-5,99,0,g=>{
        g.fillStyle=obj.Wash(g,0,54,['#354791','#283370','#20245b']);
        g.fillRect(0,0,432,54);
        g.fillStyle='#688be8';g.fillRect(0,51,432,1.5);
        g.fillStyle='#101339';g.fillRect(0,53,432,2);
        obj.Plaque(g,[-3,-4,164,-4,146,51,135,61,-3,61],
            obj.Wash(g,0,63,['#3b519d','#2e3478']),'#81a6f6',1.5);
        obj.Plaque(g,[0,68,108,68,119,82,108,96,0,96],
            obj.Wash(g,68,96,['#444696','#252859']),'#9fb8fa',1.4);
    });
    const y=33+2*obj.PressDepth(obj.OpenProfile);
    obj.Rounded(7,y-27,56,56,11,obj.Dark);
    obj.Rounded(9,y-26,52,52,10,0xffcd61);
    obj.Rounded(11,y-24,48,48,8,0x25317b);
    obj.Tile(35,35,y,62,59,0x3bb5ff,0.8);
    obj.Tile(save.portrait||210,35,y,47,47);
    obj.Label("探索者",71,y-15,16,0xece4ff,-1,68);
    obj.BadgeText("Lv."+save.playerLv,71,y+4,15,obj.Paper,-1,68,1.15);
    obj.Meter(70,y+14,63,7,save.playerLv==100?1:save.playerXP/obj.RequiredXP(),obj.Aqua);
    obj.Zone(obj.OpenProfile,0,0,145,62);
    obj.Balance(obj.EnergyArt,save.energy+"/"+obj.DailyEnergy,156,82);
    obj.Balance(22,obj.HomeNumber(save.gold),245,94);
    obj.Balance(57,obj.HomeNumber(save.gems),346,80);
    obj.Zone(obj.OpenIdle,150,1,91,49);
    obj.Zone(obj.OpenShop,242,1,190,49);
    obj.WeaponIcon(3,16,82,27);
    obj.Label("戦力",33,82,13,obj.Lavender,-1,25);
    obj.Pop(obj.HomeNumber(Math.round(obj.Power())),83,82,16.5,0xeab2ff,46,1.3);
    obj.Zone(obj.OpenGear,0,63,118,39);
    const resource=obj.PressAt(obj.OpenIdle,195,25,91,50), shop=obj.PressAt(obj.OpenShop,337,25,190,50);
    const power=obj.PressAt(obj.OpenGear,59,82,118,39);
    if(resource) obj.Rounded(152,9,87,34,9,obj.Gold,0.28*resource);
    if(shop) obj.Rounded(obj.touchX<342?243:343,9,obj.touchX<342?98:85,34,9,obj.Gold,0.28*shop);
    if(power) obj.Rounded(0,68,115,28,9,obj.Gold,0.28*power);
    const cy=82+3*push;
    obj.Rounded(376,cy-21,44,43,10,0x0a123d,0.94);
    obj.Rounded(377,cy-21,42,41,9,0x85a7ff);
    obj.Rounded(379,cy-19,38,37,7,0x293373);
    for (let j=-1;j<=1;j++){
        obj.Rounded(386,cy-2+j*7,4,4,1,obj.Gold);
        obj.Rounded(393,cy-2+j*7,16,4,1,obj.White);
    }
    obj.Zone(obj.OpenSettings,366,53,66,58);
};
obj.LobbyStage=function(){
    const floor=obj.floor, guard=floor%5==0;
    const first=floor-(floor-1)%5, best=Mathf.Clamp(obj.save.depth-first,0,5);
    const target=obj.Suggested(floor,false), strong=obj.Power()>=target;
    const sweep=1-obj.EaseOut(obj.routeAge/0.36);
    const x=216+obj.routeSide*16*sweep;
    obj.uiAlpha=1-0.36*sweep;
    if(floor<obj.save.depth){
        obj.uiAlpha=1;
        obj.DepthShortcut(216,92);
        obj.uiAlpha=1-0.36*sweep;
    } else {
        obj.LobbyLayer(1,77,112,x,g=>{
            g.translate(x,0);
            const band=obj.Wash(g,80,106,['#454f9f','#303478']);
            for (const dir of [-1,1]){
                g.save();g.scale(dir,1);
                obj.Plaque(g,[56,87,86,87,78,98,86,108,56,108],'#292d74','#6f82d6',0.9);
                obj.Plaque(g,[57,103,65,103,57,109],'#141940');
                g.restore();
            }
            obj.Plaque(g,[-65,80,65,80,65,104,-65,104],band,'#93cfff',1.4);
        });
        obj.Pop("最高記録",x-20,92,14,obj.Lilac,66,1.15);
        obj.Pop(best+"/5",x+34,92,16.5,obj.Paper,43,1.35);
    }
    const badge=String(floor);
    const w=Math.max(48,Math.min(82,24+badge.length*14));
    const name=obj.ZoneName(), size=Math.min(30,(250-w)/name.length);
    const nameWidth=obj.save.language===0?name.length*size:Math.min(250-w,Math.max(106,name.length*size+40));
    const left=x-(nameWidth+w+9)/2;
    const bx=left+w/2, by=131;
    obj.LobbyLayer(2,104,160,bx+'-'+guard+'-'+w,g=>{
        g.translate(bx,by);
        const h=w/2;
        obj.Plaque(g,[-h,-11,-h+9,-21,h-9,-21,h,-11,h,11,h-9,20,0,24,-h+9,20,-h,11],
            obj.Wash(g,-21,23,guard?['#b84848','#601c35']:['#6a41a6','#321950']),'#0f091c',5);
        obj.Plaque(g,[-h,-11,-h+9,-21,h-9,-21,h,-11,h,11,h-9,20,0,24,-h+9,20,-h,11],
            null,'#f5c56f',2);
    });
    obj.Pop(badge,bx,by,28,obj.Paper,w-9,2.6);
    obj.Pop(name,left+w+9+nameWidth/2,131,size,obj.Paper,nameWidth,2.65);
    const tw=target>=100000?164:144;
    obj.Rounded(x-tw/2,159,tw,27,13,obj.Dark,0.9);
    obj.Tile(obj.GearBlade,x-tw/2+14,172,25,25);
    obj.Label("推奨戦力",x-tw/2+30,172,13.5,0xe7d7f8,-1,54);
    obj.BadgeText(String(target),x+tw/2-10,172,16.5,strong?obj.Aqua:0xff9b9c,1,tw-96,1.3);
    obj.uiAlpha=1;
};
obj.LobbyShortcuts=function(){
    const pad=obj.menuPad;
    const first=156-0.62*pad, gap=84+0.28*pad;
    const rows=[
        [obj.OpenShop,obj.ChestArt,"ガシャ",obj.save.keys>0],
        [obj.ChooseRings,31,"指輪",false],
        [obj.Catalog,10,"図鑑",false],
        [obj.BrowseHints,obj.BookArt,"ヒント",false],
        [obj.OpenTasks,188,"任務",obj.CanClaim(false)||obj.CanClaim(true)],
        [obj.PlayMode+obj.Rush,9,"ボス戦",false],
        [obj.PlayMode+obj.Hard,626,"高難易度",false],
        [obj.PlayMode+obj.Practice,142,"訓練場",false]
    ];
    obj.LobbyLayer(3,first-45,first+gap*3+45,pad,g=>{
        for (let side=0;side<=1;side++){
            g.save();
            if(side){ g.translate(432,0); g.scale(-1,1); }
            const top=first-43,bottom=first+3*gap+42;
            const sidePath=[-1,top,57,top,72,top+15,72,bottom-15,57,bottom,-1,bottom];
            obj.Plaque(g,sidePath,'rgba(19,28,76,.86)','rgba(122,151,246,.75)',1.5);
            for(let j=0;j<3;j++){
                const mid=first+gap*(j+.5);
                g.fillStyle='#3d528d';g.fillRect(10,Math.round(mid),52,1);
                g.fillStyle='#759ce2';g.fillRect(34,Math.round(mid)-1,4,3);
            }
            g.restore();
        }
    });
    for (let i=0;i<rows.length;i++){
        const [action,icon,label,ping]=rows[i];
        const x=i<4?37:395, y=first+gap*(i%4);
        const top=i%4===0?y-43:y-gap/2, bottom=i%4===3?y+42:y+gap/2;
        const press=obj.PressAt(action,x,y,76,gap+2);
        if(press>0)obj.Rounded(x-32,top+4,64,bottom-top-8,8,obj.Gold,0.22*press);
        const drift=obj.save.simpleArt?0:Math.round(Math.max(0,Math.sin(obj.time*2.3-i*.91))**4*2);
        const cy=y-9+press*3-drift, size=50-press*5;
        obj.Tile(35,x,cy,76,77,0x355fc4,0.35);
        obj.Tile(icon,x,cy+2,size,size,obj.Outline,0.52);
        obj.Tile(icon,x,cy,size,size);
        obj.Pop(label,x,y+23+press*3,16.5,obj.Lilac,68,1.65);
        if (ping) obj.Ping(x+21,cy-19);
        obj.Zone(action,i<4?0:360,top,72,bottom-top);
    }
};
obj.LobbyHero=function(){
    const pad=obj.menuPad;
    obj.uiSlide=24+0.18*pad;
    const stars=obj.save.simpleArt||obj.save.reduceFlash?0:9;
    for (let j=0;j<stars;j++){
        const u=(obj.time*0.17+j*0.373)%1;
        const x=216+(j%2===0?1:-1)*(72+51*Mathf.Sin(j+u*2));
        obj.Tile(37,x,429-219*u,9,12,j%3===0?obj.Gold:obj.Aqua,0.77*Mathf.Sin(u*Mathf.PI),j+u);
    }
    obj.Dais(216,406,122);
    const heavy=obj.WeaponId()>=3;
    obj.lobbyScale=(heavy?2.72:2.88)-0.20*(1-obj.EaseOut(obj.uiAge/0.62))-0.06*obj.PressAt(obj.OpenGear,215,322.5,266,207);
    obj.Hero();
    obj.lobbyScale=0;
    obj.Zone(obj.OpenGear,82,219,266,207);
    if (obj.save.spirit>0){
        const pet=obj.save.spirit-1;
        const y=407+[0,-2,-3,-2,0,1][Math.floor(obj.time*5)%6];
        obj.Tile(34,108,430,71,16,obj.Navy,0.48);
        obj.Tile(35,108,y,93,93,obj.petTint[pet],0.45);
        const pose=Math.floor(obj.time*4)%6;
        obj.Tile(176+pet+(pose===1||pose===2?4:0),109,y,73,73);
        obj.Zone(obj.OpenSpirits,73,365,74,80);
    }
    obj.uiSlide=0;
};
obj.FloorRoute=function(){
    const first=obj.floor-(obj.floor-1)%5, y=obj.RouteY();
    const end=96+60*Mathf.Clamp(obj.save.depth-first,0,4);
    obj.LobbyLayer(4,y-18,y+18,y,g=>{
        const shadow=g.createLinearGradient(6,0,426,0);
        shadow.addColorStop(0,'rgba(14,7,28,0)');
        shadow.addColorStop(0.14,'rgba(18,24,67,0.9)');
        shadow.addColorStop(0.86,'rgba(18,24,67,0.9)');
        shadow.addColorStop(1,'rgba(4,12,29,0)');
        g.fillStyle=shadow;
        g.fillRect(0,y-17,432,34);
    });
    obj.Rect(96,y-2,240,4,0x505b99);
    obj.Rect(96,y-2,end-96,4,obj.Gold);
    for (let i=0;i<5;i++){
        const n=first+i, x=96+i*60;
        const active=obj.floor===n, open=n<=obj.save.depth;
        const cy=y+2*obj.PressDepth(obj.FloorSlot+i);
        const s=active?45+4*Mathf.Sin(obj.Smooth(obj.routeAge/0.42)*Mathf.PI):i===4?38:34;
        if(active){
            const q=(obj.time*0.53)%1;
            obj.Tile(35,x,cy,85,71,obj.Sun,0.63);
            obj.Tile(36,x,cy,48+22*q,48+22*q,obj.Gold,0.65*(1-q));
            if(obj.homeTime>=5.2) obj.StarBurst(x,cy,obj.uiAge-0.12,obj.Gold);
        }
        obj.Tile(34,x,cy+2,s+5,s+5,obj.Dark);
        obj.Tile(34,x,cy,s,s,active?0xffe182:open?0x93baff:0x737ab1);
        obj.Tile(34,x,cy,s-(active?6:4),s-(active?6:4),active?0xf39b1c:open?0x354a94:0x272959);
        if(i===4){
            obj.Tile(obj.bossIcons[Mathf.FloorToInt((n-1)/5)%12],x,cy-4,s+3,s+3,obj.White,open?1:0.78);
            obj.Pop(""+n,x,cy+13,14,obj.White,44,1.4);
        } else {
            obj.Pop(""+n,x,cy-1,active?22:16,open?obj.White:obj.Mist,s-5,1.35);
        }
        obj.Zone(obj.FloorSlot+i,x-30,y-28,60,56);
    }
    if(obj.save.depth>1){
        for (let side of [-1,1]){
            const action=side<0?obj.Previous:obj.Next;
            const enabled=side<0?obj.floor>1:obj.floor<obj.save.depth;
            const x=216+side*179;
            obj.Tile(obj.Chevron,x,y+obj.PressDepth(action)*3,side*36,36,obj.White,enabled?1:0.37);
            if(enabled) obj.Zone(action,x-28,y-27,56,54);
        }
        obj.FloorFeedback(y);
    }
};
obj.WorkSites=function(){
    const ready=obj.idleMinutes>=5;
    const y=550+0.77*obj.menuPad;
    obj.LobbyLayer(5,y-27,y+42,y,g=>{
        g.translate(216,y);
        obj.Plaque(g,[-110,-14,-99,-25,99,-25,110,-14,110,31,101,40,-101,40,-110,31],
            obj.Wash(g,-25,40,['rgba(57,67,136,.98)','rgba(33,37,84,.97)']),'#83a7ff',1.1);
    });
    obj.Line(216,y-12,216,y+28,1,0x7585ca);
    obj.Medal(216,y+8,5,obj.Gold);
    const cy=y-12+obj.PressAt(obj.OpenIdle,160,y+5,110,74)*2;
    obj.Tile(ready?obj.OpenArt:obj.ChestArt,161,cy,44,44);
    if(!ready)obj.Tile(189,176,cy+7,24,24);
    obj.Pop("放置報酬",161,y+13,15.5,obj.Lilac,96,1.4);
    obj.Pop(ready?"受け取る":obj.IdleTimer(),161,y+31,13,ready?obj.Sun:obj.Paper,96,1.1);
    if(ready) obj.Ping(183,cy-12);
    obj.Zone(obj.OpenIdle,105,y-32,110,74);
    const mine=obj.PlayMode+obj.Mine;
    const swing=obj.save.simpleArt?0:Math.max(0,Math.sin(obj.time*2.3))**6;
    obj.Tile(obj.GearPick,271,y-10+obj.PressDepth(mine)*2,46,46,obj.White,1,-.33*swing);
    obj.Pop("採掘",271,y+13,15.5,obj.Lilac,87,1.4);
    obj.Label("静寂の鉱床",271,y+31,13,obj.White,0,99);
    obj.Zone(mine,217,y-32,110,74);
    obj.CampShortcut(obj.OpenCamp,603,"基地",54,y);
    obj.CampShortcut(obj.OpenDepot,610,"護衛",378,y);
};
obj.departTop=596;
obj.Depart=function(){
    // The flanking buttons open the spirit and trial screens.
    const push=obj.PressDepth(obj.StartRun);
    const y=635+4*push, guard=obj.floor%5===0;
    const petPress=obj.PressAt(obj.OpenSpirits,57,obj.departTop+40,126,80), trialPress=obj.PressDepth(obj.ToTrials);
    obj.LobbyLayer(6,594,679,y+'-'+petPress+'-'+trialPress,g=>{
        for(let side of [-1,1]){
            g.save();
            g.translate(side<0?0:432,2*(side<0?petPress:trialPress));
            g.scale(side<0?1:-1,1);
            const bg=side<0?['#17778d','#164273']:['#5f49b9','#35296b'];
            const right=side>0;
            const points=[11,615,21,605,right?99:112,605,right?116:95,669,21,669,11,659];
            obj.Plaque(g,points,obj.Wash(g,605,669,bg),'#0a0515',5);
            obj.Plaque(g,points,null,side<0?'#5cfff3':'#b4a2ff',1.7);
            obj.Plaque(g,[14,617,24,608,right?97:108,608,right?103:101,633,14,640],'rgba(255,255,255,.055)');
            g.restore();
        }
        g.translate(216,y);
        const outer=[-94,-33,99,-33,108,-24,92,34,-101,34,-109,25];
        obj.Plaque(g,outer,'#984314','#0a1020',7);
        obj.Plaque(g,outer,null,'#edaa38',2.7);
        const face=[-92,-31,98,-31,105,-24,91,28,-99,28,-106,22];
        obj.Plaque(g,face,obj.Wash(g,-33,29,['#fff1a0','#ffca43','#f59218']),'#ffec89',2);
        obj.Plaque(g,[-90,-29,97,-29,102,-23,99,-13,-100,6],'rgba(255,255,252,.17)');
        obj.Plaque(g,[-99,11,96,11,91,28,-99,28,-104,23],'rgba(152,59,8,.58)');
    });
    const pet=obj.save.spirit;
    const ly=626+2*petPress, ry=626+2*trialPress;
    obj.Tile(35,56,ly,95,78,0x20e1ff,0.42);
    const blink=pet&&!obj.save.simpleArt&&Math.floor(obj.time*4)%6<2;
    obj.Tile(pet?175+pet+(blink?4:0):179,56,ly-2,54,54);
    obj.Pop("精霊",56,ly+28,16,obj.Lilac,78,1.5);
    obj.Zone(obj.OpenSpirits,5,obj.departTop,104,80);
    obj.Tile(35,372,ry,93,85,0xba86ff,0.64);
    obj.Tile(189,372,ry-2,53,53);
    obj.Pop("限定挑戦",372,ry+28,15,obj.Lilac,78,1.5);
    obj.Zone(obj.ToTrials,321,obj.departTop,106,80);
    obj.Pop("探索開始",216,y-10,27.5,obj.Paper,159,2.6);
    const caption=(obj.floor>30?"無限 ":"地下 ")+obj.floor+" 階"+(guard?" ・ 守護者":"");
    obj.Pop(caption,216,y+18,15,obj.Paper,165,1.35);
    obj.Medal(135,y-9,7,0xab5913);
    obj.Medal(297,y-9,7,0xab5913);
    const shine=Mathf.Max(0,Mathf.Sin(obj.time*1.9));
    obj.Tile(37,301,y-31,26*shine,26*shine,obj.White,shine,obj.time*0.61);
    obj.Zone(obj.StartRun,109,obj.departTop,212,80);
};
obj.WeaponStrip=function(){
    const y=699+2*obj.PressDepth(obj.ViewWeapon);
    const item=obj.save.weapon,rank=obj.save.ranks[item];
    const merge=obj.MergeSource(item,obj.Primary)!=obj.Missing;
    obj.Rounded(10,y-18,412,36,8,0x6378c7);
    obj.Rounded(11,y-17,410,34,7,0x232b5f);
    obj.Rounded(12,y-17,41,34,6,0x34428a);
    obj.WeaponIcon(obj.WeaponId(),32,y,34);
    obj.Label(obj.armNames[obj.WeaponId()],63,y,15.5,obj.White,-1,92);
    obj.Label(obj.rarity[rank]+"  Lv."+(obj.save.levels[item]+1),205,y,14.5,obj.swatch[rank],0,100);
    obj.Line(264,y-9,264,y+9,1,0x725284);
    obj.Pop("攻撃  "+obj.Attack(),326,y,15,0xffe094,109,1.15);
    if(merge||obj.CanEnhance(item,obj.Primary)) obj.UpgradeMarker(400,y,merge);
    else obj.Tile(obj.Chevron,400,y,19,19);
    obj.Zone(obj.ViewWeapon,7,678,418,42);
};
obj.TabAction=function(i){
    return i===4?obj.OpenShop:i===2?obj.GoHome:i===3?obj.OpenModes:obj.OpenGear+i;
};
obj.Front=function(){
    const p=obj.menuPad;
    // Keep the relic and the explorer bright against the quiet gallery walls.
    obj.LobbyLayer(8,-p,820+p,p,g=>{
        const top=-p, bottom=820+p;
        const shade=g.createLinearGradient(0,top,0,bottom);
        for (const [at,alpha] of [[0,.78],[.2,.53],[.36,.12],[.52,.09],[.62,.38],[.73,.73],[1,1]])
            shade.addColorStop(at,'rgba(11,14,56,'+alpha+')');
        g.fillStyle=shade;g.fillRect(0,top,432,bottom-top);
        const pool=g.createRadialGradient(216,342,24,216,342,198);
        pool.addColorStop(0,'#15112c00');pool.addColorStop(1,'#0a123642');
        g.fillStyle=pool;g.fillRect(0,top,432,bottom-top);
    });
    obj.LobbyHero();
    obj.uiSlide=-p;
    obj.HomeBar();
    obj.uiSlide=-0.72*p;
    obj.LobbyStage();
    obj.uiSlide=0;
    obj.LobbyShortcuts();
    obj.Tile(33,216,554+0.75*p,432,180+0.45*p,0x1c2156,0.68);
    obj.Rect(0,656+p,432,165,0x191d49);
    obj.FloorRoute();
    obj.WorkSites();
    obj.uiSlide=p;
    obj.Depart();
    obj.WeaponStrip();
    obj.uiSlide=0;
    obj.Navigation(2);
};
