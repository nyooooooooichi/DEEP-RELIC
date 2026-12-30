// Each weapon has four drawn poses and a matching set with closed eyes.
// Keep the glove and grip on one pixel grid. UiQuad handles projection,
// including entry animation, page slide, alpha and the device's safe area.
const idleFrames=[0,0,1,1,2,2,2,3,3,0,1,2,3,3,0,0];
const highlights=[[25,-7,45,-25],[29,-14,45,-5],[35,-13,45,-19],
                  [25,-7,45,-23],[26,-9,44,-32],[35,-22,39,-29],[33,-13,44,-21]];
obj.Stand=function(){
    const phase=idleFrames[Math.floor(obj.time*10)%idleFrames.length];
    const now=(obj.time+.7)%6.8;
    const row=phase+((now>2.87&&now<3.01||now>6.65)?4:0);
    const frame=400+7*row+obj.WeaponId();
    obj.Tile(34,obj.px,obj.py+24,54,14,0x090520,.82);
    obj.Tile(36,obj.px,obj.py+23,59,17,0x68e7ff,.57);
    obj.Tile(35,obj.px,obj.py+3,89,83,0x8463ff,.29);
    // The feet pivot at (44,59) in the 96x64 frame, on the shadow at y+24.
    obj.Tile(frame,obj.px+4,obj.py-3,96,64);
    const u=(obj.time+.9)%4.7/.52;
    if(u>=1||obj.save.simpleArt||obj.save.reduceFlash)return;
    const [x1,y1,x2,y2]=highlights[obj.WeaponId()];
    const x=obj.px+Math.round(x1+(x2-x1)*u);
    const y=obj.py+Math.round(y1+(y2-y1)*u)+(phase===2?1:0);
    const t=Math.sin(Math.PI*u);
    obj.Tile(35,x,y,16,16,obj.Aqua,.48*t);
    obj.Tile(37,x,y,10*t,10*t,obj.White,t,0);
};

// Grip in native pixels, then the weapon axis in the native drawing.
// Only the rendered sprite pivots here. Combat handles aim and hit tests.
const handles=[
    [9.5,23.5,-.67], [4.5,20.5,-.02], [12.5,20.5,-.48],
    [7.5,25.5,-.85], [7.5,33.5,-.97], [13.5,32.5,-.97],
    [10.5,21.5,-.45]
];
obj.Wield=function(weapon,side,x,y,pitch,aim){
    const tile=211+weapon;
    const [,,w,h]=scoutRegions[tile];
    const [gx,gy,axis]=handles[weapon];
    // HeroMotion starts the wrist at -.43 radians. Cancel that offset at
    // rest, and align the individual weapon axis with fully aimed attacks.
    const angle=pitch+.43*(1-aim)-axis*aim;
    const dx=w*.5-gx,dy=h*.5-gy,cos=Math.cos(angle),sin=Math.sin(angle);
    obj.Tile(tile,obj.px+side*(x+dx*cos-dy*sin),obj.py+y+dx*sin+dy*cos,
             side*w,h,0xffffff,1,side*angle);
};
