// The five tabs use one set of edges for every menu and every screen height.
const navEdges=[0,79,158,274,353,432];
obj.Navigation=function(current){
    const p=obj.menuPad, enter=obj.EaseOut(obj.uiAge/.26);
    obj.uiSlide=p;
    obj.LobbyLayer(7,710,824,current,g=>{
        g.fillStyle='#302550';g.fillRect(0,726,432,97);
        g.fillStyle='#a48ae2';g.fillRect(0,728,432,2);
        for(let i=0;i<5;i++){
            const on=i===current, x=navEdges[i]+2, w=navEdges[i+1]-x-2;
            const y=on?720:733, h=819-y;
            const edge=on?'#ffdf7b':'#a99be9';
            const outer=on?'#7941bc':'#4d4282';
            const panel=[x,y+7,x+7,y,x+w-7,y,x+w,y+7,x+w,814,x,814];
            obj.Plaque(g,panel,outer,'#251840',5);
            obj.Plaque(g,panel,null,edge,on?2:1);
            g.fillStyle=on?'#a865ed':'#68599e';g.fillRect(x+2,y+9,w-4,h-37);
            g.fillStyle=on?'#d69cff':'#8c7cca';g.fillRect(x+6,y+3,w-12,3);
            g.fillStyle=on?'#662995':'#3a3063';g.fillRect(x+2,787,w-4,25);
            g.fillStyle=on?'#e6b0ff':'#9885d3';g.fillRect(x+3,785,w-6,2);
            if(on){
                for(let j=0;j<3;j++)for(let k=0;k<Math.floor(w/18);k++){
                    const u=x+10+18*k+(j%2)*6,v=y+17+17*j;
                    obj.Plaque(g,[u-4,v,u,v-4,u+4,v,u,v+4],'#9553d9');
                }
                g.fillStyle='#ffd45e';g.fillRect(x+8,813,w-16,3);
            }
        }
    });
    for(let i=0;i<5;i++){
        const active=i===current,left=navEdges[i];
        const close=i===0&&active&&(obj.gearDetail||obj.rankGuide);
        const action=close?obj.CloseGear:obj.TabAction(i);
        const w=navEdges[i+1]-left,x=left+w/2;
        const clickable=!active||close||i===1&&obj.page===obj.RingPage||i===3&&obj.page===obj.Trials;
        const push=clickable?obj.PressDepth(action):0;
        const y=(active?755-enter*5:759)+push*3;
        const size=(active?59+enter*6:52)-4*push;
        if(active)obj.Tile(35,x,751,w+20,87,0xc1a1ff,.54);
        obj.Tile(obj.badges[i],x,y,size,size);
        obj.Label(obj.bottom[i],x,799,active?17.5:15.5,active?0xffeb8c:0xfffaff,0,w-5);
        if(clickable)obj.Zone(action,left,active?720:728,w,active?100:92);
    }
    obj.uiSlide=0;
};
obj.Header=function(title,backAction=obj.GoHome){
    obj.Rounded(10,8,412,63,10,0x171026,.95);
    obj.Rect(14,70,404,2,0x684792);
    obj.Arrow(backAction,39,40,-1,true);
    const half=Math.min(114,title.length*11.6+19);
    for(const d of [-1,1]){
        obj.Medal(216+d*half,40,7,0xcda0ff);
        obj.Medal(216+d*(half+10),40,3,0x906ab6);
    }
    obj.Label(title,216,39,23.5,0xfff4df,0,228);
};
// One stepped bevel, with independent shadow, face and edge colors.
const buttonInk=[
    [0xffe087,0xffb02d,0x994014,0xffedae,0x39152a],
    [0x63f0ed,0x137880,0x0d4259,0x2ba3aa,0xf6ffff],
    [0x9c7ac6,0x382455,0x211337,0x543973,0xf5ecff]
];
obj.Button=function(action,text,x,y,w,h,theme=0,size=18){
    const [border,fill,shade,top,type]=buttonInk[theme]||buttonInk[2];
    const down=obj.PressDepth(action), dy=3*down, cy=y+dy;
    obj.Rounded(x,cy+2,w,h-1-dy,10,0x090616);
    obj.Rounded(x+1,cy,w-2,h-2-dy,10,border);
    obj.Rounded(x+3,cy+2,w-6,h-6-dy,8,shade);
    obj.Rounded(x+3,cy+2,w-6,h-10,8,fill);
    obj.Rect(x+6,cy+3,w-12,3,top,.86);
    if(theme===0&&w>=150){
        for(let d of [1,-1])obj.Medal(x+w*.5+d*(w*.5-13),cy+h*.5-2,5,0xa95626);
    }
    obj.Label(text,x+w*.5,cy+h*.5-2,size,type,0,w-(w>144?32:14));
    obj.Zone(action,x,y,w,h);
};
