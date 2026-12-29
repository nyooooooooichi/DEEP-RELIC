// The five tabs use one set of edges for every menu and every screen height.
const navEdges=[0,79,158,274,353,432];
obj.Navigation=function(current){
    const p=obj.menuPad, enter=obj.EaseOut(obj.uiAge/.26);
    obj.uiSlide=p;
    obj.LobbyLayer(7,710,824,current,g=>{
        g.fillStyle='#202251';g.fillRect(0,726,432,97);
        g.fillStyle='#7d8eff';g.fillRect(0,728,432,2);
        for(let i=0;i<5;i++){
            const on=i===current, x=navEdges[i]+2, w=navEdges[i+1]-x-2;
            const y=on?720:733, h=819-y;
            const edge=on?'#ffde61':'#96aeff';
            const outer=on?'#344fd3':'#42529c';
            const panel=[x,y+7,x+7,y,x+w-7,y,x+w,y+7,x+w,814,x,814];
            obj.Plaque(g,panel,outer,'#10133e',5);
            obj.Plaque(g,panel,null,edge,on?2:1);
            g.fillStyle=on?'#5379ff':'#696ec2';g.fillRect(x+2,y+9,w-4,h-37);
            g.fillStyle=on?'#a3eeff':'#97a6f9';g.fillRect(x+6,y+3,w-12,3);
            g.fillStyle=on?'#293eb4':'#30356d';g.fillRect(x+2,787,w-4,25);
            g.fillStyle=on?'#6de5ff':'#9194df';g.fillRect(x+3,785,w-6,2);
            if(on){
                for(let j=0;j<3;j++)for(let k=0;k<Math.floor(w/18);k++){
                    const u=x+10+18*k+(j%2)*6,v=y+17+17*j;
                    obj.Plaque(g,[u-4,v,u,v-4,u+4,v,u,v+4],'#4362db');
                }
                g.fillStyle='#ffcf43';g.fillRect(x+7,812,w-14,5);
                // The split scarf marks the active tab at both edges.
                for(const s of [-1,1]){
                    g.save();g.translate(s<0?x:x+w,0);g.scale(-s,1);
                    obj.Plaque(g,[2,735,10,735,10,750,6,746,2,750],'#e82c4e');
                    g.fillStyle='#ffbe45';g.fillRect(2,734,8,2);
                    g.restore();
                }
            }
        }
    });
    for(let i=0;i<5;i++){
        const active=i===current,left=navEdges[i];
        const close=i===0&&active&&(obj.gearDetail||obj.rankGuide);
        const action=close?obj.CloseGear:obj.TabAction(i);
        const w=navEdges[i+1]-left,x=left+w/2;
        const clickable=!active||close||i===1&&obj.page===obj.RingPage||i===3&&(obj.page===obj.Trials||obj.GateMenu());
        const push=clickable?obj.PressDepth(action):0;
        const y=(active?755-enter*5:759)+push*3;
        const size=(active?59+enter*6:52)-4*push;
        if(active)obj.Tile(35,x,751,w+20,87,0x8ed5ff,.45);
        obj.Tile(obj.badges[i],x,y,size,size);
        obj.Label(obj.bottom[i],x,799,active?17.5:15.5,active?0xffeb8c:0xfffaff,0,w-5);
        if(clickable)obj.Zone(action,left,active?720:728,w,active?100:92);
    }
    obj.uiSlide=0;
};
obj.Header=function(title,backAction=obj.GoHome){
    obj.Rounded(10,8,412,63,10,0x181b48,.97);
    obj.Rounded(10,8,412,55,10,0x2c377c);
    obj.Rect(16,9,400,3,0x6673bc);
    obj.Rect(14,66,404,2,0x728de9);
    obj.Rect(171,66,90,2,obj.Gold);
    obj.Arrow(backAction,39,40,-1,true);
    const half=obj.save.language===0&&title!=="Language"?Math.min(116,title.length*11.6+23):132;
    for(const d of [-1,1]){
        obj.Medal(216+d*half,40,7,0x6eeaff);
        obj.Medal(216+d*(half+10),40,3,0x7088e6);
    }
    obj.Label(title,216,39,23.5,0xfff4df,0,228);
};
// One stepped bevel, with independent shadow, face and edge colors.
const buttonInk=[
    [0xffdb66,0xffbd30,0xc65024,0xfff590,0x351334],
    [0x60faff,0x165fbd,0x192e88,0x519ffe,0xf6ffff],
    [0x8891df,0x404578,0x212659,0x686da5,0xf5ecff]
];
obj.Button=function(action,text,x,y,w,h,theme=0,size=18){
    const [border,fill,shade,top,type]=buttonInk[theme]||buttonInk[2];
    const down=obj.PressDepth(action), dy=3*down, cy=y+dy;
    obj.Rounded(x,cy+2,w,h-1-dy,10,0x0a0d29);
    obj.Rounded(x+1,cy,w-2,h-2-dy,10,border);
    obj.Rounded(x+3,cy+2,w-6,h-6-dy,8,shade);
    obj.Rounded(x+3,cy+2,w-6,h-10,8,fill);
    obj.Rect(x+6,cy+3,w-12,3,top,.95);
    obj.Rect(x+5,cy+6,3,h-18,top,.35);
    obj.Rect(x+6,cy+h-11,w-12,3,shade,.38);
    if(theme===0&&w>=150){
        for(let d of [1,-1])obj.Medal(x+w*.5+d*(w*.5-13),cy+h*.5-2,5,0xa95626);
    }
    obj.Label(text,x+w*.5,cy+h*.5-2,size,type,0,w-(w>144?32:14));
    obj.Zone(action,x,y,w,h);
};
