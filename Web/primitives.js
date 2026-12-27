// Pixel drawing routines for the web Expedition, using sprite indices.
obj.Tile=function(id,x,y,w,h,color=0xffffff,a=1,angle=0){
    if(a>0&&w&&h)obj.UiQuad(id,0,0,0,x+obj.offsetX,y+obj.offsetY,w,h,angle,color,a);
};

obj.Rounded=function(x,y,w,h,r,c,a=1){
    if (w<=0 || h<=0 || a<=0) return;
    const cut=Math.min(3,Math.round(r/4),Math.floor((h-1)/4),Math.floor((w-1)/4));
    if(cut<1){obj.Rect(x,y,w,h,c,a);return}
    for(let j=0;j<cut;j++){
        const inset=(cut-j)*2;
        obj.Rect(x+inset,y+j*2,w-2*inset,2,c,a);
        obj.Rect(x+inset,y+h-j*2-2,w-2*inset,2,c,a);
    }
    obj.Rect(x,y+2*cut,w,h-cut*4,c,a);
};

obj.Label=function(s,x,y,size,color=0xfff9eb,align=0,limit=422,opacity=1){
    if(opacity<=0||s.length==0)return;
    const {Characters,Advance}=Glyphs;
    let width=0;
    for(let j=0;j<s.length;j++)width+=(Advance[Characters.indexOf(s[j])]||100)*.01;
    size=Math.min(size,limit/Math.max(.01,width));
    if(align===0)x-=width*size*.5;
    if(align===1)x-=width*size;
    for(let j=0;j<s.length;j++){
        const idx=Characters.indexOf(s[j]);
        const adv=(Advance[idx]||100)*.01*size;
        if(idx>0)obj.UiQuad(300+idx,0,0,0,x+obj.offsetX+adv*.5,y+obj.offsetY,size,size,0,color,opacity);
        x+=adv;
    }
};
