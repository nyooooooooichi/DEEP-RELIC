// Six equipped pieces and the scrollable rack share the same rank treatment.
// Midtones behind item art follow the existing rank swatches. The footer
// keeps a constant contrast for white level labels, including normal items.
const gearFace=[0x6775a6,0x22796a,0x2468b5,0x7946ad,0x94662c,0xa95325,0xae4636,0xaf3359];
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
    obj.Rounded(l-2,t-2,w+4,h+6,9,0x121840);
    obj.Rounded(l,t,w,h,8,edge);
    obj.Rounded(l+2,t+2,w-4,h-4,7,gearFace[rank]);
    obj.Rect(l+5,t+3,w-10,3,tint,.51);
    obj.Rect(l+3,t+6,w-6,15,tint,active ? .32 : .14);
    obj.Rect(l+3,t+h-26,w-6,6,0x232958,.23);
    obj.Rect(l+3,t+h-21,w-6,2,edge,.78);
    obj.Rect(l+3,t+h-19,w-6,16,0x262e5f);
    const tag=Math.max(18,8+8.2*name.length);
    obj.Rounded(l,t,tag,17,5,edge);
    obj.Label(name,l+tag/2,t+8,12.8,0x120821,0,tag-3);
    if(rank||active)obj.Tile(35,x,y-5,62,57,tint,.32);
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
    obj.Rounded(110,295,212,42,8,0x97afff);
    obj.Rounded(112,297,208,38,7,0x344787);
    obj.Medal(132,316,12,obj.Gold);
    obj.Label("総合戦力",150,315,16,obj.White,-1,73);
    obj.Label(obj.Power(),302,315,21,obj.Gold,1,76);
    obj.Rect(0,345,216,60,0x3e3d86);
    obj.Rect(216,345,216,60,0x284884);
    obj.Rect(0,345,216,3,0xffca4b);
    obj.Rect(216,345,216,3,0x61edff);
    obj.Line(216,355,216,395,2,0x858bdb);
    obj.Tile(12,35,375,34,34);
    obj.Label("攻撃力",59,374,14.5,0xf2ebff,-1);
    obj.Label(obj.Attack(),198,374,20,obj.Gold,1,85);
    obj.Tile(17,240,375,34,34);
    obj.Label("最大HP",262,374,14.5,0xe7eeff,-1);
    obj.Label(obj.Health(),414,374,20,obj.Aqua,1,88);
};
obj.RackUnderlay=function(){
    const bottom=Math.ceil(821+obj.menuPad+obj.GearLift());
    const list=!obj.gearDetail&&!obj.rankGuide;
    // Keep the weave stationary during scroll and out of detail/guide text.
    obj.LobbyLayer(9,406,bottom,list,g=>{
        g.fillStyle=list?'#3b4387':'#30376b';
        g.fillRect(0,406,432,bottom-406);
        if(!list)return;
        g.fillStyle='#424c92';
        for(let y=456,row=0;y<bottom;y+=24,row++){
            for(let x=(row%2)*24;x<=432;x+=48){
                for(let i=0;i<12;i++){
                    const r=2*Math.min(i+1,12-i);
                    g.fillRect(x-r,y+i*2,2*r,2);
                }
            }
        }
        g.fillStyle='#6975be';
        for(let y=468;y<bottom;y+=48){
            for(let x=24;x<432;x+=48){
                g.fillRect(x-1,y-3,2,6);
                g.fillRect(x-3,y-1,6,2);
            }
        }
        g.fillStyle='#394082';g.fillRect(0,406,432,50);
        g.fillStyle='#8f93ed';g.fillRect(0,456,432,2);
    });
};
obj.FilterBar=function(){
    obj.Rounded(12,413,118,40,10,0xe2b762);
    obj.Rounded(14,415,114,36,8,0x3b396f);
    for(let i=0;i<3;i++)obj.Medal(24+i*8,433,9,obj.swatch[3-i]);
    obj.Label("レア度一覧",86,433,14,0xffe996,0,77);
    obj.Zone(obj.ExplainRanks,10,409,123,48);
    for(let i=0;i<3;i++){
        const x=142+i*92, on=i===obj.gearFilter;
        obj.Rounded(x,413,84,40,10,on?0x93e7ff:0x8796e5);
        obj.Rounded(x+2,415,80,36,8,on?0x3154cd:0x465090);
        if(on)obj.Rect(x+12,449,60,3,0xffd558);
        obj.Label(obj.gearTabs[i],x+42,432,16,on?obj.White:0xeee9ff);
        obj.Zone(obj.ShowAll+i,x-2,409,88,48);
    }
};
