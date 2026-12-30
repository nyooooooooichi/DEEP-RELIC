// The rank cards, power bar and armory illustration are shared with Unity.
// Cache the weave behind them on Web.
obj.RackUnderlay=function(){
    const bottom=Math.ceil(821+obj.menuPad+obj.GearLift());
    const list=!obj.gearDetail&&!obj.rankGuide;
    // Keep the weave stationary during scroll and out of detail/guide text.
    obj.LobbyLayer(9,406,bottom,list,g=>{
        g.fillStyle=list?'#2d285a':'#30376b';
        g.fillRect(0,406,432,bottom-406);
        if(!list)return;
        // Keep the gaps quiet and the small silhouettes legible between rows.
        g.fillStyle='#393369';
        for(let y=456;y<bottom;y+=22)g.fillRect(0,y,432,1);
        for(let x=7;x<432;x+=22)g.fillRect(x,456,1,bottom-456);
        g.fillStyle='#5d528d';
        for(let y=478;y<bottom;y+=88)
            for(let x=29;x<432;x+=88)g.fillRect(x-1,y-1,3,3);
        g.fillStyle='#394082';g.fillRect(0,406,432,50);
        g.fillStyle='#8f93ed';g.fillRect(0,456,432,2);
    });
};
