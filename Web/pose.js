// A repeating four-pose idle for the two large previews. The boots stay on
// the same plane throughout. The scarf and wrist trail the shoulders.
const restPoses=[
 // chest, hood, reach, palm, blade tilt, tail, lower tail, free elbow
 [-.85,-1.02, .18,-.94,-.023,-.11,-.65, .46],
 [ .12,    0, .54, .14, .01, -.04,-.48, .29],
 [1.06, 1.17, .06,1.14, .022,-.22,-.51,-.32],
 [ .09,    0,-.30, .11,-.005,-.34,-.78,-.64]
];
obj.Stand=function(){
    const t=obj.time, step=Math.floor(t*5)%4;
    const [chest,head,reach,wrist,pitch,tail,hem,arm]=restPoses[step];
    const gear=obj.page===obj.Gear, weapon=obj.WeaponId();
    const front=0xffffff,back=0xb5acd3;
    // One local anchor for the shadow, parts and all seven attachments.
    const anchorX=gear?203:201;
    obj.ink.beginActor(anchorX,(gear?280:406)+obj.uiSlide,obj.lobbyScale);
    try{
        obj.Tile(34,obj.px,obj.py+24,54,14,0x090520,.82);
        obj.Tile(36,obj.px,obj.py+23,59,17,0x68e7ff,.57);
        obj.Tile(35,obj.px,obj.py+3,89,83,0x8463ff,.29);
        obj.Scarf(8,1,-6,chest+1,28,hem,back);
        obj.Scarf(3,1,-5,chest,29,tail,front);
        obj.Leg(1,1,0,0,chest,0,back);
        obj.Leg(1,-1,0,0,chest,0,front);
        obj.Part(1,1,0,chest+7,24,23.5,0,front);
        // Tilt the longer weapons up and in, clear of the right equipment column.
        const hx=(weapon===1?20:weapon===4?15:17)+reach;
        const hy=4.2+wrist;
        const angle=[-.61,.1,-.50,-.49,-.61,-.54,-.28][weapon]+pitch;
        obj.Limb(4,1,5,chest+3,hx-1,hy,10,back);
        if(weapon===1)obj.Brush(obj.ArrowHead,obj.px+hx+2,obj.py+hy,28,14,-.06,.97);
        if(weapon>=3)obj.RelicWeapon(1,hx,hy,angle);
        else obj.Attach(weapon,1,hx,hy,angle);
        obj.Part(5,1,hx,hy,11.7,10.4,-.23+pitch,front);
        obj.Part(2,1,1,chest-.8,25.5,13.6,0,front);
        obj.Part(0,1,-1.8,-17.1+head,43,31.6,0,front);
        obj.Limb(4,1,-7.3,chest+2.4,-11.8+arm,chest+9.6,10.3,front);
        obj.Part(5,1,-10.8+arm,chest+12.6,11.7,10.8,.87+pitch,front);
    }finally{obj.ink.endActor()}
};
