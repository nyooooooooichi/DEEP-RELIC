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
    obj.Rounded(x,12,w,30,9,0x5082a0,0.9);
    obj.Rounded(x,10,w,30,9,0x061324);
    obj.Tile(icon,x+13,25,33,33);
    obj.Label(amount,x+(w+22)/2,25,15.5,obj.White,0,w-31);
};
obj.HomeBar=function(){
    const save=obj.save, push=obj.PressDepth(obj.OpenSettings);
    obj.LobbyLayer(0,-5,99,0,g=>{
        g.fillStyle=obj.Wash(g,0,54,['#244870','#142d50','#0a1a32']);
        g.fillRect(0,0,432,54);
        g.fillStyle='#48769a';g.fillRect(0,51,432,1.5);
        g.fillStyle='#0a1223';g.fillRect(0,53,432,2);
        obj.Plaque(g,[-3,-4,164,-4,146,51,135,61,-3,61],
            obj.Wash(g,0,63,['#234c7a','#0e2849']),'#487095',1.5);
        obj.Plaque(g,[0,68,108,68,119,82,108,96,0,96],
            obj.Wash(g,68,96,['#263654','#101b34']),'#b88b49',1.4);
    });
    const y=33+2*obj.PressDepth(obj.OpenProfile);
    obj.Rounded(7,y-27,56,56,11,obj.Dark);
    obj.Rounded(9,y-26,52,52,10,0xffcd61);
    obj.Rounded(11,y-24,48,48,8,0x173a65);
    obj.Tile(35,35,y,62,59,0x3bb5ff,0.8);
    obj.Tile(save.portrait,35,y,51,51);
    obj.Label("探索者",71,y-15,16,obj.White,-1,68);
    obj.Label("Lv."+save.playerLv,71,y+4,15,obj.Gold,-1,68);
    obj.Meter(70,y+14,63,7,save.playerLv==100?1:save.playerXP/obj.RequiredXP(),obj.Aqua);
    obj.Zone(obj.OpenProfile,0,0,145,62);
    obj.Balance(obj.EnergyArt,save.energy+"/"+obj.DailyEnergy,156,82);
    obj.Balance(22,obj.HomeNumber(save.gold),245,94);
    obj.Balance(57,obj.HomeNumber(save.gems),346,80);
    obj.Zone(obj.OpenIdle,150,1,91,49);
    obj.Zone(obj.OpenShop,242,1,190,49);
    obj.Tile(obj.TwinArt,16,82,29,29);
    obj.Label("戦力",33,82,13,obj.White,-1);
    obj.Label(obj.HomeNumber(obj.Power()),83,82,16,obj.Gold,0,45);
    obj.Zone(obj.OpenGear,0,63,118,39);
    const cy=82+3*push;
    obj.Rounded(376,cy-21,44,43,10,0x061225,0.94);
    obj.Rounded(377,cy-21,42,41,9,0x6791b9);
    obj.Rounded(379,cy-19,38,37,7,0x142c4d);
    for (let j=-1;j<=1;j++){
        obj.Rounded(386,cy-2+j*7,4,4,1,obj.Gold);
        obj.Rounded(393,cy-2+j*7,16,4,1,obj.White);
    }
    obj.Zone(obj.OpenSettings,369,55,60,54);
};
obj.LobbyStage=function(){
    const floor=obj.floor, guard=floor%5==0;
    const first=floor-(floor-1)%5, best=Mathf.Clamp(obj.save.depth-first,0,5);
    const target=obj.Suggested(floor,false), strong=obj.Power()>=target;
    const sweep=1-obj.EaseOut(obj.routeAge/0.36);
    const x=216+obj.routeSide*16*sweep;
    obj.uiAlpha=1-0.36*sweep;
    obj.LobbyLayer(1,77,112,x,g=>{
        g.translate(x,0);
        const band=obj.Wash(g,80,106,['#285987','#11294a']);
        for (const dir of [-1,1]){
            g.save();g.scale(dir,1);
            obj.Plaque(g,[56,87,86,87,78,98,86,108,56,108],'#11294b','#8fa5b5',0.9);
            obj.Plaque(g,[57,103,65,103,57,109],'#081528');
            g.restore();
        }
        obj.Plaque(g,[-65,80,65,80,65,104,-65,104],band,'#ebc680',1.4);
    });
    obj.Label("最高記録",x-18,92,13.5,0xe4f5ff);
    obj.Label(best+"/5",x+34,92,16.5,obj.Gold);
    const badge=String(floor);
    const w=Math.max(48,Math.min(82,24+badge.length*14));
    const name=obj.ZoneName(), size=Math.min(30,(250-w)/name.length);
    const left=x-(name.length*size+w+6)/2;
    const bx=left+w/2, by=131;
    obj.LobbyLayer(2,104,160,bx+'-'+guard+'-'+w,g=>{
        g.translate(bx,by);
        const h=w/2;
        obj.Plaque(g,[-h,-11,-h+9,-21,h-9,-21,h,-11,h,11,h-9,20,0,24,-h+9,20,-h,11],
            obj.Wash(g,-21,23,guard?['#b84848','#601c35']:['#196486','#092f58']),'#081020',5);
        obj.Plaque(g,[-h,-11,-h+9,-21,h-9,-21,h,-11,h,11,h-9,20,0,24,-h+9,20,-h,11],
            null,'#f5c56f',2);
    });
    obj.Pop(badge,bx,by,26,0xffdf73,w-9,1.6);
    obj.Pop(name,left+w+7+name.length*size/2,131,size,obj.White,252-w,2.5);
    const tw=target>=100000?164:144;
    obj.Rounded(x-tw/2,159,tw,27,13,obj.Dark,0.9);
    obj.Tile(12,x-tw/2+14,172,25,25);
    obj.Label("推奨戦力",x-tw/2+30,172,13.5,0xe4eefb,-1);
    obj.Label(String(target),x+tw/2-11,172,16,strong?obj.Aqua:obj.Coral,1,tw-98);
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
        [obj.PlayMode+obj.Hard,58,"高難易度",false],
        [obj.PlayMode+obj.Practice,142,"訓練場",false]
    ];
    obj.LobbyLayer(3,first-45,first+gap*3+45,pad,g=>{
        for (let side=0;side<=1;side++){
            g.save();
            if(side){ g.translate(432,0); g.scale(-1,1); }
            const edge=g.createLinearGradient(0,0,91,0);
            edge.addColorStop(0,'rgba(2,11,33,0.66)');
            edge.addColorStop(0.59,'rgba(4,15,39,0.44)');
            edge.addColorStop(1,'rgba(6,22,47,0)');
            const top=first-43,bottom=first+3*gap+43;
            obj.Plaque(g,[-1,top,61,top,91,top+28,91,bottom-28,61,bottom,-1,bottom],edge);
            g.restore();
        }
    });
    for (let i=0;i<rows.length;i++){
        const [action,icon,label,ping]=rows[i];
        const x=i<4?37:395, y=first+gap*(i%4);
        const press=obj.PressDepth(action);
        const cy=y-9+press*3, size=52-press*5;
        obj.Tile(35,x,cy,83,81,0x092042,0.83);
        obj.Tile(icon,x,cy+2,size,size,obj.Outline,0.64);
        obj.Tile(icon,x,cy,size,size);
        obj.Pop(label,x,cy+32,15.5,obj.White,68,1.8);
        if (ping) obj.Ping(x+21,cy-19);
        obj.Zone(action,x-36,y-40,72,80);
    }
};
obj.LobbyHero=function(){
    const pad=obj.menuPad;
    obj.uiSlide=24+0.18*pad;
    for (let j=0;j<17;j++){
        const u=(obj.time*0.17+j*0.373)%1;
        const x=216+(j%2===0?1:-1)*(72+51*Mathf.Sin(j+u*2));
        obj.Tile(37,x,429-219*u,9,12,j%3===0?obj.Gold:obj.Aqua,0.77*Mathf.Sin(u*Mathf.PI),j+u);
    }
    const heavy=obj.WeaponId()>=3;
    obj.lobbyScale=(heavy?2.84:3.10)-0.20*(1-obj.EaseOut(obj.uiAge/0.62))-0.06*obj.PressDepth(obj.OpenGear);
    obj.Hero();
    obj.lobbyScale=0;
    obj.Zone(obj.OpenGear,82,215,268,207);
    if (obj.save.spirit>0){
        const pet=obj.save.spirit-1;
        const y=401+4*Mathf.Sin(obj.time*2.4);
        obj.Tile(34,113,424,74,17,obj.Navy,0.48);
        obj.Tile(35,113,y,113,113,obj.petTint[pet],0.45);
        obj.Tile(176+pet,113,y,88,88);
        obj.Zone(obj.OpenSpirits,76,359,80,76);
    }
    obj.uiSlide=0;
};
obj.FloorRoute=function(){
    const first=obj.floor-(obj.floor-1)%5, y=obj.RouteY();
    const end=96+60*Mathf.Clamp(obj.save.depth-first,0,4);
    obj.LobbyLayer(4,y-18,y+18,y,g=>{
        const shadow=g.createLinearGradient(6,0,426,0);
        shadow.addColorStop(0,'rgba(4,12,29,0)');
        shadow.addColorStop(0.14,'rgba(4,12,28,0.76)');
        shadow.addColorStop(0.86,'rgba(4,12,28,0.76)');
        shadow.addColorStop(1,'rgba(4,12,29,0)');
        g.fillStyle=shadow;
        g.fillRect(0,y-17,432,34);
    });
    obj.Rect(96,y-2,240,4,0x6f86a4);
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
        obj.Tile(34,x,cy,s,s,active?0xffe182:open?0x68e2eb:0x7485a3);
        obj.Tile(34,x,cy,s-(active?6:4),s-(active?6:4),active?0xf39b1c:open?0x134165:0x1b2c45);
        if(i===4){
            obj.Tile(obj.bossIcons[Mathf.FloorToInt((n-1)/5)%12],x,cy-4,s+3,s+3,obj.White,open?1:0.78);
            obj.Pop(""+n,x,cy+13,14,obj.White,44,1.4);
        } else {
            obj.Pop(""+n,x,cy-1,active?22:16,open?obj.White:obj.Mist,s-5,1.35);
        }
        obj.Zone(obj.FloorSlot+i,x-29,y-28,58,56);
    }
    if(obj.save.depth>1){
        for (let side of [-1,1]){
            const action=side<0?obj.Previous:obj.Next;
            const enabled=side<0?obj.floor>1:obj.floor<obj.save.depth;
            const x=216+side*179;
            obj.Tile(obj.Chevron,x,y+obj.PressDepth(action)*3,side*36,36,obj.White,enabled?1:0.37);
            if(enabled) obj.Zone(action,x-28,y-27,56,54);
        }
    }
};
obj.WorkSites=function(){
    const ready=obj.idleMinutes>=5;
    const y=550+0.77*obj.menuPad;
    obj.LobbyLayer(5,y-27,y+42,y,g=>{
        g.translate(216,y);
        obj.Plaque(g,[-110,-14,-99,-25,99,-25,110,-14,110,31,101,40,-101,40,-110,31],
            obj.Wash(g,-25,40,['rgba(5,17,36,0.50)','rgba(6,16,35,0.87)']),'#466180',1.1);
    });
    obj.Line(216,y-12,216,y+28,1,0x60718b);
    obj.Medal(216,y+8,5,obj.Gold);
    const cy=y-12+obj.PressDepth(obj.OpenIdle)*2;
    obj.Tile(ready?190:obj.OpenArt,161,cy,44,44);
    obj.Pop("放置報酬",161,y+13,15,obj.White,96,1.3);
    obj.Label(ready?"受け取る":obj.IdleTimer(),161,y+30,13,ready?obj.Sun:obj.Aqua);
    if(ready) obj.Ping(183,cy-12);
    obj.Zone(obj.OpenIdle,105,y-32,110,74);
    const mine=obj.PlayMode+obj.Mine;
    obj.Tile(21,271,y-10+obj.PressDepth(mine)*2,46,46);
    obj.Pop("採掘",271,y+13,15,obj.White,87,1.3);
    obj.Label("静寂の鉱床",271,y+30,13,obj.Gold);
    obj.Zone(mine,217,y-32,110,74);
};
obj.departTop=596;
obj.Depart=function(){
    // The flanking buttons open the spirit and trial screens.
    const push=obj.PressDepth(obj.StartRun);
    const y=635+4*push, guard=obj.floor%5===0;
    obj.LobbyLayer(6,594,679,y+'-'+obj.PressDepth(obj.OpenSpirits)+'-'+obj.PressDepth(obj.ToTrials),g=>{
        for(let side of [-1,1]){
            g.save();
            const action=side<0?obj.OpenSpirits:obj.ToTrials;
            g.translate(side<0?0:432,2*obj.PressDepth(action));
            g.scale(side<0?1:-1,1);
            const bg=side<0?['#214963','#12253d']:['#543778','#221e4c'];
            const right=side>0;
            const points=[11,615,21,605,right?99:112,605,right?116:95,669,21,669,11,659];
            obj.Plaque(g,points,obj.Wash(g,605,669,bg),'#080f21',5);
            obj.Plaque(g,points,null,side<0?'#52c8c9':'#b28af5',1.7);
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
        obj.Plaque(g,[-99,11,96,11,91,28,-99,28,-104,23],'rgba(176,75,12,.32)');
    });
    const pet=obj.save.spirit;
    const ly=626+2*obj.PressDepth(obj.OpenSpirits), ry=626+2*obj.PressDepth(obj.ToTrials);
    obj.Tile(35,56,ly,95,78,0x20e1ff,0.42);
    obj.Tile(pet?175+pet:179,56,ly-2,54,54);
    obj.Pop("精霊",56,ly+28,16,obj.White,78,1.5);
    obj.Zone(obj.OpenSpirits,5,obj.departTop,104,80);
    obj.Tile(35,372,ry,93,85,0xba86ff,0.64);
    obj.Tile(189,372,ry-2,53,53);
    obj.Pop("限定挑戦",372,ry+28,15,obj.White,78,1.5);
    obj.Zone(obj.ToTrials,321,obj.departTop,106,80);
    obj.Label("探索開始",216,y-8,29,0xfff5b2,0,159);
    obj.Label("探索開始",216,y-10,29,0x48210a,0,159);
    const caption=(obj.floor>30?"無限 ":"地下 ")+obj.floor+" 階"+(guard?" ・ 守護者":"");
    obj.Label(caption,213,y+18,15,0x532506,0,165);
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
    obj.Rounded(10,y-18,412,36,8,0x2f4e74);
    obj.Rounded(11,y-17,410,34,7,0x0f2441);
    obj.Rounded(12,y-17,41,34,6,0x234264);
    obj.WeaponIcon(obj.WeaponId(),32,y,34);
    obj.Label(obj.armNames[obj.WeaponId()],63,y,15.5,obj.White,-1,92);
    obj.Label(obj.rarity[rank]+"  Lv."+(obj.save.levels[item]+1),205,y,14.5,obj.swatch[rank],0,100);
    obj.Line(264,y-9,264,y+9,1,0x6382a8);
    obj.Label("攻撃  "+obj.Attack(),326,y,15,obj.Gold,0,109);
    if(merge||obj.CanEnhance(item,obj.Primary)) obj.UpgradeMarker(400,y,merge);
    else obj.Tile(obj.Chevron,400,y,19,19);
    obj.Zone(obj.ViewWeapon,7,678,418,43);
};
obj.TabAction=function(i){
    return i===4?obj.OpenShop:i===2?obj.GoHome:i===3?obj.OpenModes:obj.OpenGear+i;
};
obj.HomeNav=function(){
    const enter=obj.EaseOut(obj.uiAge/0.42);
    const edges=[0,79,158,274,353,432], top=731-9*enter;
    obj.uiSlide=obj.menuPad;
    obj.LobbyLayer(7,716,826,top,g=>{
        g.fillStyle=obj.Wash(g,728,820,['#27496f','#182e50','#0d1e39']);
        g.fillRect(0,728,432,94);
        g.fillStyle='#7497af';g.fillRect(0,728,432,1.8);
        g.fillStyle='rgba(255,255,255,.035)';g.fillRect(0,730,432,34);
        for(const x of [79,353]){
            g.fillStyle='#0c1d38';g.fillRect(x-1,735,2,79);
            g.fillStyle='#466487';g.fillRect(x+1,735,1,79);
        }
        const arch=[158,823,158,top+12,170,top,262,top,274,top+12,274,823];
        obj.Plaque(g,arch,obj.Wash(g,top,820,['#278dd4','#0a5caa','#112e66']),'#07172b',6);
        obj.Plaque(g,arch,null,'#e7b351',2);
        obj.Plaque(g,[160,top+13,171,top+2,261,top+2,272,top+13,272,760,160,776],
            obj.Wash(g,top,773,['#47c3ec77','#37b8ea05']));
    });
    for(let i=0;i<5;i++){
        const active=i===2, action=obj.TabAction(i);
        const x=(edges[i]+edges[i+1])/2, press=obj.PressDepth(action);
        const s=(active?65:52)-4*press;
        if(active) obj.Tile(35,x,751,110,94,obj.Aqua,0.55);
        obj.Tile(obj.badges[i],x,(active?753-4*enter:760)+3*press,s,s);
        obj.Pop(obj.bottom[i],x,799,active?18:15.5,active?obj.Sun:obj.White,75,1.5);
        if(!active) obj.Zone(action,edges[i]+1,727,edges[i+1]-edges[i]-2,93);
    }
    obj.uiSlide=0;
};
obj.Front=function(){
    const p=obj.menuPad;
    obj.Tile(33,216,117-p,432,-257,obj.Dark,0.96);
    obj.LobbyHero();
    obj.uiSlide=-p;
    obj.HomeBar();
    obj.uiSlide=-0.72*p;
    obj.LobbyStage();
    obj.uiSlide=0;
    obj.LobbyShortcuts();
    obj.Tile(33,216,545+0.75*p,432,223+0.5*p,obj.Dark,0.95);
    obj.Rect(0,656+p,432,165,obj.Dark);
    obj.FloorRoute();
    obj.WorkSites();
    obj.uiSlide=p;
    obj.Depart();
    obj.WeaponStrip();
    obj.uiSlide=0;
    obj.Navigation(2);
};
