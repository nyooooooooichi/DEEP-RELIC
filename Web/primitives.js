// Pixel drawing routines for the web Expedition, using sprite indices.
obj.Tile=function(id,x,y,w,h,color=0xffffff,a=1,angle=0){
    if(obj.save.reduceFlash&&(id===35||id===37))a*=.27;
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

// Match UiQuad's world-to-screen projection for ore labels and damage.
// Text is intentionally independent of the low-resolution sprite surfaces.
obj.Typeset=function(s,x,y,size,rgb,align,limit,opacity,rim){
    if(opacity<=0||s==null||s==='')return;
    x+=obj.offsetX;y+=obj.offsetY;
    if(obj.worldPass){
        x=obj.ScreenX(x); y=obj.ScreenY(y);
        size*=obj.zoom;limit*=obj.zoom;rim*=obj.zoom;
        if(x < -limit || x>432+limit || y < -obj.menuPad-size || y>820+obj.menuPad+size)return;
    }
    obj.ink.Text(String(s),x,y+obj.uiSlide,size,rgb,align,limit,opacity*obj.uiAlpha,rim);
};
obj.Label=function(s,x,y,size,color=0xfff9eb,align=0,limit=422,opacity=1){
    obj.Typeset(s,x,y,size,color,align,limit,opacity,0);
};
obj.BadgeText=function(s,x,y,size,color,align,limit,rim=1.4,opacity=1){
    obj.Typeset(s,x,y,size,color,align,limit,opacity,rim);
};
obj.Pop=function(s,x,y,size,color,limit,rim=1.6){
    obj.Typeset(s,x,y,size,color,0,limit,1,rim);
};
obj.GlowText=function(s,x,y,size,color,opacity=1){
    obj.Typeset(s,x,y,size,color,0,408,opacity,Math.min(2,size*.085));
};
