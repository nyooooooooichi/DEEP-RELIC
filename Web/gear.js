// The rank cards, power bar and armory illustration are shared with Unity.
// Cache the weave behind them on Web.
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
