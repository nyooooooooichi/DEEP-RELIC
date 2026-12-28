// Six equipped pieces and the scrollable rack share the same rank treatment.
// Resolve the selected copy, never the base item's stats for every duplicate.
obj.GearTile=function(item,x,y,cell){
    const rack=cell>=0, handle=rack?obj.rackCopies[cell]:obj.Primary;
    const rank=obj.ItemRank(item,handle), tint=obj.swatch[rank];
    const level=obj.ItemLevel(item,handle)+1, name=obj.rarity[rank];
    const active=!rack&&obj.gearDetail&&obj.selected===item&&obj.gearCopy===obj.Primary;
    const worn=handle===obj.Primary&&(item===obj.save.weapon||obj.ArmorSlot(item));
    const action=rack?obj.RackItem+cell:obj.Slot+item;
    const push=obj.PressDepth(action);
    const w=rack?72:74, h=rack?76:78;
    const l=x-w/2,t=y-h/2, edge=active?obj.Gold:tint;
    obj.Rounded(l-2,t-2,w+4,h+6,9,0x080514);
    obj.Rounded(l,t,w,h,8,edge,(active||rank) ? .98 : .75);
    obj.Rounded(l+2,t+2,w-4,h-4,7,0x120d22);
    obj.Rounded(l+2,t+2,w-4,h-6,6,tint,active ? .32 : rank ? .14 : .075);
    obj.Rect(l+3,t+h-25,w-6,22,tint,.13);
    obj.Rect(l+3,t+h-19,w-6,16,0x0d081c,.85);
    const tag=Math.max(18,8+8.2*name.length);
    obj.Rounded(l,t,tag,17,5,edge);
    obj.Label(name,l+tag/2,t+8,12.8,0x120821,0,tag-3);
    if(rank>=2||active)obj.Tile(35,x,y-2,66,69,tint,.48);
    const size=(rack?47:49)-push*4;
    obj.ItemArt(item,x,y-4+2*push,size);
    obj.Label((rack?obj.slotNames[item]+' ':'')+'Lv.'+level,x,t+h-11,13.6,0xfffafa,0,w-8);
    const markX=l+w-9, markY=t+8;
    if(rack&&worn){
        obj.Tile(34,markX,markY,21,21,obj.Dark);
        obj.Tile(obj.CheckArt,markX,markY,19,19);
    }else if(!rack){
        const fuse=obj.MergeSource(item,obj.Primary)!==obj.Missing;
        if(fuse||obj.CanEnhance(item,obj.Primary))obj.UpgradeMarker(markX,markY,fuse);
    }
    const top=rack?Math.max(t-2,obj.rackTop-obj.uiSlide):t-2;
    const end=rack?Math.min(t+h+2,obj.rackBottom-obj.uiSlide):t+h+2;
    if(end>top)obj.Zone(action,l-3,top,w+6,end-top);
};
obj.GearStats=function(){
    // Use a quiet ledge below the character so the three stats remain legible.
    obj.Rounded(110,295,212,42,8,0x785599);
    obj.Rounded(112,297,208,38,7,0x1b102e);
    obj.Medal(132,316,12,obj.Gold);
    obj.Label("総合戦力",150,315,16,obj.White,-1,73);
    obj.Label(obj.Power(),302,315,21,obj.Gold,1,76);
    obj.Rect(0,345,432,60,0x140f24,.97);
    obj.Rect(0,345,432,2,0x4f3768);
    obj.Line(216,357,216,391,1.5,obj.Rim);
    obj.Tile(12,35,375,34,34);
    obj.Label("攻撃力",59,374,14.5,obj.Mist,-1);
    obj.Label(obj.Attack(),198,374,20,obj.Gold,1,85);
    obj.Tile(17,240,375,34,34);
    obj.Label("最大HP",262,374,14.5,obj.Mist,-1);
    obj.Label(obj.Health(),414,374,20,obj.Aqua,1,88);
};
obj.RackUnderlay=function(){
    obj.LobbyLayer(9,406,821+obj.menuPad+obj.GearLift(),obj.menuPad,g=>{
        g.fillStyle='#100b1e';g.fillRect(0,406,432,605);
        g.fillStyle='#1e142f';
        for(let x=7;x<432;x+=20)g.fillRect(x,456,1,555);
        for(let y=457;y<1011;y+=20)g.fillRect(0,y,432,1);
        g.fillStyle='#211632';g.fillRect(0,406,432,49);
    });
};
obj.FilterBar=function(){
    obj.Rounded(12,413,118,40,10,0x966bb1);
    obj.Rounded(14,415,114,36,8,0x2b1841);
    for(let i=0;i<3;i++)obj.Medal(24+i*8,433,9,obj.swatch[3-i]);
    obj.Label("レア度一覧",86,433,14,0xffdf99,0,77);
    obj.Zone(obj.ExplainRanks,10,409,123,48);
    for(let i=0;i<3;i++){
        const x=142+i*92, on=i===obj.gearFilter;
        obj.Rounded(x,413,84,40,10,on?0xda9fff:0x553979);
        obj.Rounded(x+2,415,80,36,8,on?0x7131a5:0x180f2c);
        if(on)obj.Rect(x+12,449,60,3,0xf6cdff);
        obj.Label(obj.gearTabs[i],x+42,432,16,on?obj.White:obj.Mist);
        obj.Zone(obj.ShowAll+i,x-2,409,88,48);
    }
};
