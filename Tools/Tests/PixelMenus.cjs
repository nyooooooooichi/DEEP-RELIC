// After node Web/build.cjs, exercise the exported model without a browser or a real save.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const html = fs.readFileSync('public/index.html', 'utf8');
const model = html.split('<script>')[1].split('const canvas=document.querySelector')[0];
const scout = html.match(/const scoutRegions=\{[\s\S]*?\n\};/)[0];
const {Expedition, Journal} = vm.runInNewContext(model + '\n' + scout + '\n({Expedition, Journal})');

function check(height, simpleArt, reduceFlash) {
    const g = new Expedition();
    const data = Object.assign(new Journal(), {
        savedAt: 1, keys: 10, discovered: 15, simpleArt, reduceFlash,
        ranks: [3,1,0,3,2,4,5,6,7,3,3,2], copies: Array(12).fill(4)
    });
    const icons = [680,681,682,16,17,18,19,20,683,684,685,686];
    const sprites = [], labels = [];
    const ink = {
        HomeLayer() {}, ClipY() {},
        Text(s,x,y,size) { labels.push({s,x,y,size}); },
        Quad(id, mode, u, v, x, y, w, h, angle, color, opacity) {
            assert([x,y,w,h,angle,opacity].every(Number.isFinite), 'invalid sprite ' + id);
            sprites.push({id, x, y, w, h});
        }
    };
    function tick(n) {
        for (let i = 0; i < n; i++) g.Tick(1/60);
        sprites.length = labels.length = 0;
        g.Paint(ink);
    }
    function tap(action, wait = 42) {
        const i = g.actions.slice(0, g.hitCount).lastIndexOf(action);
        assert(i >= 0, 'action ' + action + ' missing on page ' + g.page);
        g.Down(1, g.hotX[i] + g.hotW[i]/2, g.hotY[i] + g.hotH[i]/2);
        tick(3);
        g.Up(1);
        tick(wait);
    }
    g.StartLoading(0);
    g.Init(data, 123, 0);
    g.FinishLoading(true);
    g.menuPad = g.MenuPadding(height);
    tick(150);
    assert.equal(g.page, g.Home);
    assert.equal(g.Grouped(1000205), '1,000,205');
    assert.equal(g.HomeNumber(999999), '999,999');
    assert.equal(g.HomeNumber(1000000), '100万');
    assert.equal(g.ShortCount(9999), '9,999');
    assert.equal(g.ShortCount(10000), '1万');
    assert.equal(g.ShortCount(19999), '1.9万');
    assert.equal(g.ShortCount(99999999), '9999.9万');
    assert.equal(g.ShortCount(100000000), '1億');
    assert.equal(g.ShortCount(199999999), '1.9億');
    data.language = 1;
    assert.equal(g.HomeNumber(1999999), '1.9M');
    assert.equal(g.HomeNumber(1000000000), '1B');
    data.language = 0;
    assert(sprites.some(s => s.id === g.GearPick));
    g.ink = ink;
    for (let i = 0; i < icons.length; i++) {
        g.ItemArt(i, 100, 100, 42);
        assert.equal(sprites.at(-1).id, icons[i]);
        if (g.ArmorSlot(i)) continue;
        g.WeaponIcon(g.CombatIndex(i), 100, 100, 42);
        assert.equal(sprites.at(-1).id, icons[i]);
    }

    g.ink = null;
    tap(g.OpenGear);
    const visible = () => g.rackItems.slice(0, g.rackCount);
    const ranks = visible().map((item, i) => g.ItemRank(item, g.rackCopies[i]));
    assert.equal(ranks[0], 7);
    assert(ranks.every((r,i) => !i || r <= ranks[i-1]), 'rank order');
    const first = g.rackItems[0];
    tap(g.RackItem);
    assert(g.gearDetail && g.selected === first);
    tap(g.CloseGear);
    tap(g.ShowArmor);
    assert.equal(g.rackCount, 5);
    assert(visible().every(i => g.ArmorSlot(i)));
    tap(g.ShowWeapons);
    assert(visible().every(i => !g.ArmorSlot(i)));
    g.Down(1, 130, g.rackBottom - 16);
    g.Drag(1, 130, g.rackTop + 30);
    g.Up(1);
    tick(60);
    assert(g.rackScroll > 0 && !g.gearDetail, 'drag must not equip or open a card');

    tap(g.OpenShop);
    assert(labels.some(t => t.s === '武器7種・防具5種'));
    assert(labels.some(t => t.s === '各 1/12'));
    for (const [action, n] of [[g.OpenChest, 1], [g.DrawFive, 5]]) {
        const i = g.actions.slice(0, g.hitCount).indexOf(action);
        assert(i >= 0);
        const title = labels.find(t => t.s === n + '回引く');
        const cost = labels.find(t => t.s === '×' + n);
        assert(title && cost && title.y + title.size < cost.y, 'separate action and key cost');
        for (const t of [title, cost]) {
            assert(t.x > g.hotX[i] && t.x < g.hotX[i] + g.hotW[i]);
            assert(t.y - t.size/2 >= g.hotY[i] && t.y + t.size/2 <= g.hotY[i] + g.hotH[i]);
        }
    }
    tap(g.DrawFive);
    tap(g.CancelFive);
    assert.equal(data.keys, 10);
    for (const n of [5, 1]) {
        const keys = data.keys;
        if (n === 5) tap(g.DrawFive);
        tap(n === 5 ? g.AgreeFive : g.OpenChest, 5);
        assert.equal(g.drawCount, n);
        assert.equal(data.keys, keys - n);
        assert.equal(g.hitCount, 0);
        const chest = id => sprites.some(s => s.id === id && s.w === 136);
        assert.equal(chest(g.ChestArt), !simpleArt);
        tick(12);
        assert.equal(chest(g.OpenArt), !simpleArt);
        tick(23);
        assert(!chest(g.OpenArt));
        if (n === 5) tap(g.FindAt + 4);
        assert(sprites.some(s => s.id === icons[g.finds[n-1]] && Math.abs(s.w - 134) < 0.01));
        tap(g.CloseFind);
        assert.equal(data.keys, keys - n, 'reveal must not charge twice');
    }
}
for (const height of [820, 936, 1020]) {
    check(height, false, false);
    check(height, true, false);
    check(height, false, true);
}
console.log('Pixel menu checks passed at 3 heights and 3 effect settings.');

// Check the actual rendered targets, including shortcuts and the empty gutters.
function checkNavigation(height) {
    const g = new Expedition();
    const data = Object.assign(new Journal(), {savedAt:1, depth:23, keys:10, gems:100, energy:30});
    const ink = {HomeLayer(){}, Text(){}, Quad(){}, ClipY(){}};
    const tick = (n=40) => {
        for(let i=0; i<n; i++) g.Tick(1/60);
        g.menuPad = g.MenuPadding(height);
        g.Paint(ink);
    };
    const box = id => {
        const i = g.actions.slice(0,g.hitCount).lastIndexOf(id);
        assert(i >= 0, 'missing action ' + id + ' on page ' + g.page);
        return [g.hotX[i],g.hotY[i],g.hotW[i],g.hotH[i]];
    };
    const tap = (id, wait=40) => {
        let [x,y,w=0,h=0] = Array.isArray(id) ? id : box(id);
        x += w/2; y += h/2;
        g.Down(1,x,y); tick(2); g.Drag(1,x,y); g.Up(1); tick(wait);
    };
    const back = () => { g.Back(); tick(); };
    g.Init(data,123,0); tick(120);
    const y = g.RouteY(), p = g.menuPad;
    assert.equal(g.floor,23);
    g.Down(1,216,y); g.Drag(1,280,y); tick();
    assert.equal(g.floor,23,'no selection before release');
    g.CancelPointer(1); g.Up(1); tick();
    assert.equal(g.floor,23);
    g.Down(1,216,y); g.Drag(1,280,y); g.Drag(1,216,y); g.Up(1); tick();
    assert.equal(g.floor,23,'cancel by reversing');
    g.Down(1,216,y); g.Drag(1,280,y); g.Up(1); tick();
    assert.equal(g.floor,22);
    tap(g.JumpDeepest);
    assert.equal(g.floor,23);
    g.Down(1,320,636+p); g.Drag(1,320,650+p); g.Up(1); tick();
    assert(g.page===g.Home && !g.ride, 'crossing into trials must not launch');
    g.Down(1,217,630+p); g.Drag(1,250,630+p); g.Up(1); tick();
    assert(g.page===g.Home && !g.ride, 'dragging across departure cancels');

    for (const [open,screen] of [[g.ChooseRings,g.RingPage],[g.BrowseHints,g.Guide],
        [g.OpenDepot,g.Depot],[g.ToTrials,g.Trials],[g.OpenProfile,g.Profile],[g.Catalog,g.Collection]]) {
        tap(open);
        assert.equal(g.page,screen);
        assert.deepEqual(box(g.NavClose).slice(2),[62,62]);
        tap(g.NavClose);
        assert.equal(g.page,g.Home,'return from shortcut ' + open);
    }
    tap(g.OpenForge); tap(g.ChooseRings); tap(g.NavBack);
    assert.equal(g.page,g.Workshop); back();
    tap(g.OpenCamp); tap(g.OpenDepot); back();
    assert.equal(g.page,g.Camp); back();
    tap(g.OpenModes); tap(g.ToTrials); tap(g.NavBack);
    assert.equal(g.page,g.Modes); back();
    tap([431,156-0.62*p+(84+0.28*p)/2-1]);
    assert.equal(g.page,g.Missions,'edge of the mission panel');
    tap(g.ShowWeekly); tap(g.ToTrials); tap([4,300]);
    assert(g.page===g.Missions && g.weekView);
    tap(g.NavBack);

    tap(g.OpenSettings); tap(g.OpenStorage); tap(g.AskReset);
    assert.equal(g.preferenceView,g.ResetPrompt);
    g.Down(1,20,200); g.Drag(1,38,200); g.Up(1); tick();
    g.Down(1,20,200); g.CancelPointer(1); g.Up(1); tick();
    assert.equal(g.preferenceView,g.ResetPrompt);
    tap([-30,190]);
    assert(g.preferenceView===g.StorageView && !g.storageRequest);
    tap(g.NavClose); tap(g.OpenLanguage); tap([216,135]);
    assert.equal(g.preferenceView,0);
    tap(g.OpenCloud); tap(g.NewVault); tap([222,298]);
    assert(g.page===g.Cloud && !g.cloudPrompt && !g.cloudBusy && !g.cloudRequest);
    tap(g.NavBack); tap(g.NavClose);
    assert.equal(g.page,g.Home);

    tap(g.OpenShop); tap(g.DrawFive);
    const tab = [40,775+p];
    tap(tab,10); tap(tab);
    assert(g.page===g.Shop && !g.confirmFive && data.keys===10, 'no click through');
    tap(g.ReviewKey); tap(g.NavClose);
    assert(!g.buyingKey && data.gems===100 && data.keys===10);
    tap(g.DrawFive); tap(g.NavClose); assert.equal(data.keys,10);
    tap(g.OpenGear); tap(g.ExplainRanks); tap(g.NavBack);
    assert(g.page===g.Gear && !g.rankGuide);
    tap(g.RackItem); tap(g.NavClose);
    assert(g.page===g.Gear && !g.gearDetail);
    back();
    tap(g.OpenIdle); tap(g.QuickIdle); tap(g.NavClose);
    assert(!g.idleView && !data.quickUsed && data.energy===30);
    tap(g.NavBack);
    assert(g.page===g.Home && g.floor===23);
    g.Begin(g.Normal,1,false); g.safe=30; tick(100); g.PauseGame(); tick();
    const elapsed = g.elapsed;
    tap(g.GiveUp); tap([215,55]);
    tap(g.ToggleStats); tap(g.NavClose);
    assert(g.page===g.Pause && !g.statsOpen && g.elapsed===elapsed);
}
for(const height of [820,936,1020]) checkNavigation(height);
console.log('Back, close, backdrop, source screen, swipe and double tap checks passed at all 3 heights.');

// Hit the rendered card rectangles, including a hold, pointer cancellation,
// picking an upgrade and picking a shared support with several possible partners.
function checkHand(height, simpleArt, reduceFlash) {
    const g = new Expedition();
    const data = Object.assign(new Journal(), {savedAt: 1, simpleArt, reduceFlash});
    const sprites = [], labels = [];
    const ink = {
        Text(s) { labels.push(s); },
        Quad(id, mode, u, v, x, y, w, h, angle, color, opacity) {
            assert([x,y,w,h,angle,opacity].every(Number.isFinite));
            if (opacity > 0) sprites.push({id,x,y,w,h,opacity});
        }
    };
    const draw = () => { sprites.length = labels.length = 0; g.Paint(ink); };
    const tick = n => { for (let i=0; i<n; i++) g.Tick(1/60); draw(); };
    const hold = pos => {
        const i = g.actions.slice(0, g.hitCount).indexOf(g.SelectCard + pos);
        assert(i >= 0);
        g.Down(1, g.hotX[i] + 12, g.hotY[i] + g.hotH[i] - 6);
        tick(10);
    };
    const slot = (id, col, row) => sprites.find(s =>
        s.id === g.CardIcon(id) && s.w === 34 && s.x === 99 + col*56 &&
        Math.abs(s.y - (726 + 0.52*g.menuPad + 49*row)) < 0.01);
    g.Init(data, 811, 0);
    g.Begin(g.Normal, 1, false);
    g.menuPad = g.MenuPadding(height);
    g.xp = g.needed;
    tick(12);
    assert.equal(g.page, g.Choice);
    assert.equal(g.hitCount, 0);
    tick(55);
    assert.equal(g.hitCount, 4);
    for (let i=0; i<3; i++) assert(g.hotY[i+1] >= g.hotY[i]+g.hotH[i]+10);
    assert(g.hotY[3]+g.hotH[3]+10 < 706+0.52*g.menuPad);
    assert(795+0.52*g.menuPad < 820+g.menuPad);

    const seed = g.seed;
    for (let id=0; id<24; id++) {
        const pos = id % 3;
        g.cards[pos] = id;
        draw();
        const icon = id<6 ? 24+id : id<12 ? 140+id-6 : 60+id-12;
        assert(sprites.some(s => s.id===icon && s.x===78 && Math.abs(s.y-g.hotY[pos]-57)<0.01));
        hold(pos);
        const active = id<6 || id>=12;
        assert(active ? slot(id,0,0) : slot(id,id-6,1));
        if (active) assert(slot(6+id%6,id%6,1).opacity < 1);
        if (id%2) g.Drag(1,0,0);
        else g.CancelPointer(1);
        g.Up(1);
        tick(2);
        assert(!slot(id,active ? 0 : id-6,active ? 0 : 1));
        if (active) assert(!slot(6+id%6,id%6,1));
        assert(g.abilities.every(n => !n) && g.slots.every(n => n===-1));
        assert.equal(g.seed, seed);
    }
    g.slots[0] = 0; g.slots[1] = 12; g.slots[2] = 18;
    g.abilities[0] = 1; g.abilities[12] = 4; g.abilities[18] = 3;
    g.cards[0] = 6; g.cards[1] = 18; g.cards[2] = 20;
    draw();
    assert.equal(g.Partner(6), 12);
    assert(labels.includes('進化へ'));
    hold(1);
    assert(slot(18,2,0) && !slot(18,3,0));
    g.CancelPointer(1);
    hold(0);
    assert(slot(6,0,1));
    g.Up(1);
    draw();
    assert.equal(g.page, g.Field);
    assert.equal(g.abilities[6], 1);
    assert.equal(g.runPicks, 1);
    assert.equal(g.seed, seed);
    g.Deal(false);
    assert.equal(g.cards[0], 12);
    tick(50);
    const i = g.actions.slice(0,g.hitCount).indexOf(g.Redraw);
    assert(i >= 0);
    g.Down(1, g.hotX[i]+60, g.hotY[i]+25);
    g.Up(1);
    tick(50);
    assert.equal(g.cards[0], 12);
    assert.equal(g.hitCount, 3);
    hold(0);
    g.Up(1);
    assert.equal(g.abilities[12], 5);
    assert.equal(g.Partner(6), 18);
    assert.equal(g.runPicks, 2);
}
for (const height of [820,936,1020]) {
    checkHand(height,false,false);
    checkHand(height,true,false);
    checkHand(height,false,true);
}
console.log('24 skill cards, cancellation, shared passives, redraw and evolution passed.');

function checkVeins(height, mode) {
    const g = new Expedition();
    g.Init(Object.assign(new Journal(), {savedAt: 1, depth: 10}), 912, 0);
    g.Begin(mode === 'hard' ? g.Hard : g.Normal, 5, false);
    g.spawn = g.safe = 99;
    g.menuPad = g.MenuPadding(height);
    const sprites = [];
    const ink = {
        HomeLayer() {}, Text() {}, ClipY() {},
        Quad(id, mode, u, v, x, y, w, h, a, tint, opacity) {
            assert([x,y,w,h,a,opacity].every(Number.isFinite));
            sprites.push(id);
        }
    };
    function draw(n = 30) {
        for (let i = 0; i < n; i++) g.Tick(1/60);
        sprites.length = 0;
        g.Paint(ink);
    }
    function tap(action, index = -1) {
        const i = g.actions.slice(0, g.hitCount).lastIndexOf(action);
        assert(i >= 0, 'missing map control ' + action);
        const x = index < 0 ? g.hotX[i] + g.hotW[i] / 2 : g.ChartX(g.seamX[index]);
        const y = index < 0 ? g.hotY[i] + g.hotH[i] / 2 : g.ChartY(g.seamY[index]);
        g.Down(3, x, y);
        g.Up(3);
        draw();
    }
    draw();
    assert.equal(g.FloorScene(), 4);
    for (let type = 0; type < 5; type++) {
        const i = g.integrity.findIndex((_, j) => (g.StarSeam(j) ? 4 : g.SeamKind(j)) === type);
        assert(i >= 0);
        for (const [stage,hp] of [1,0.75,0.25,0].entries()) {
            g.integrity[i] = hp;
            assert.equal(g.VeinFrame(i), 700 + 5 * stage + type);
        }
        g.integrity[i] = 1;
    }
    const twin = g.twins.findIndex(j => j >= 0);
    const star = g.integrity.findIndex((_, j) => g.StarSeam(j));
    tap(g.OpenChart);
    assert(g.chartOpen && g.page === g.Pause);
    const at = [g.seed, g.boardTime, g.elapsed, g.hp, g.px, g.py, g.xp];
    for (let i = 0; i < g.integrity.length; i++) {
        tap(g.PointAtVein, i);
        assert.equal(g.chartChoice, i);
    }
    tap(g.PointAtVein, star);
    assert.deepEqual([g.seed, g.boardTime, g.elapsed, g.hp, g.px, g.py, g.xp], at);
    tap(g.ConfirmVein);
    assert(g.page === g.Field && g.pinnedSeam === star);
    tap(g.OpenChart);
    tap(g.PointAtVein, twin);
    tap(g.ExitChart);
    assert.equal(g.pinnedSeam, star, 'closing a preview keeps the first pin');
    tap(g.OpenChart);
    tap(g.ConfirmVein);
    assert.equal(g.pinnedSeam, -1);
    tap(g.OpenChart);
    tap(g.PointAtVein, twin);
    tap(g.ConfirmVein);
    assert.equal(g.pinnedSeam, twin);
    g.BreakSeam(g.twins[twin], false);
    assert(!g.ChartTarget(twin) && g.pinnedSeam === -1);
    draw(60);
    assert.equal(g.integrity[twin], 0);
    tap(g.OpenChart);
    tap(g.PointAtVein, star);
    tap(g.ConfirmVein);
    g.Begin(g.Normal, 6, false);
    assert.equal(g.pinnedSeam, -1);
    assert.equal(g.FloorScene(), 0);
    g.EnterCave(2);
    draw(120);
    assert.equal(g.FloorScene(), 5);
    assert(!g.actions.slice(0, g.hitCount).includes(g.OpenChart));
}
for (const h of [820,936,1020]) for (const mode of ['normal','hard']) checkVeins(h, mode);
console.log('Vein map, all 72 targets, freeze, links, navigation and 20 mining frames passed.');

// Exercise actual touch targets with an old journal and real confirmation overlays.
function checkLodge(height) {
    const g = new Expedition();
    const data = Object.assign(new Journal(), {savedAt:1, depth:23, stock:Array(20).fill(20), furnishings:null, cupboard:null, finishes:null});
    const ink = {HomeLayer(){}, Text(){}, Quad(id, mode, u, v, x, y, w, h){ assert([x,y,w,h].every(Number.isFinite), "invalid geometry for " + id); }, ClipY(){}};
    const tick = (n=40) => {
        for(let i=0; i<n; i++) g.Tick(1/60);
        g.menuPad = g.MenuPadding(height);
        g.Paint(ink);
    };
    const box = id => {
        const i = g.actions.slice(0,g.hitCount).lastIndexOf(id);
        assert(i >= 0, 'missing action ' + id + ' on page ' + g.page);
        return [g.hotX[i],g.hotY[i],g.hotW[i],g.hotH[i]];
    };
    const tap = (id, wait=40) => {
        let [x,y,w=0,h=0] = Array.isArray(id) ? id : box(id);
        x += w/2; y += h/2;
        g.Down(1,x,y); tick(2); g.Drag(1,x,y); g.Up(1); tick(wait);
    };
    const back = () => { g.Back(); tick(); };
    g.Init(data,123,0); tick(120);
    const cell = i => [g.SpotX(i),g.SpotY(i)-(i>=36?58:0)];
    const pick = i => { tap(g.LodgeGroup + Math.floor(i/5)); tap(g.LodgePick + i); };
    const place = i => { tap(cell(i)); tap(g.LodgeApply); };
    const count = () => data.furnishings.filter(Boolean).length + data.cupboard.slice(0,15).reduce((a,b)=>a+b,0);
    assert(data.Valid() && !data.hasLodge && data.finishes.length === 48);
    tap(g.OpenCamp); tap(g.EnterLodge);
    assert.equal(g.page,g.Lodge);
    for(let i=0;i<48;i++) assert.equal(i<36 ? g.FloorAt(...cell(i)) : g.WallAt(...cell(i)), i);
    data.pinned = 1; data.stock[0] = 3;
    tap(g.LodgeApply);
    assert.equal(g.roomPrompt,0);
    data.stock[0] = 4;
    tap(g.LodgePlan+1); tap(g.LodgeApply); tap([5,119]);
    assert(!data.hasLodge && data.stock[0]===4 && data.stock[1]===20);
    tap(g.LodgeApply); back();
    assert.equal(g.roomPrompt,0);
    tap(g.LodgeApply); tap(g.LodgeYes);
    assert(data.hasLodge && data.stock[0]===2 && data.stock[1]===19);
    assert.equal(count(),9);
    assert.equal(data.finishes[2],1);
    assert.equal(data.finishes[39],1);
    pick(1); place(14);
    assert.equal(g.roomPrompt,0, 'reserved copper cannot be used for a table');
    assert.equal(data.stock[0],2);
    back();
    const dragCard = (kind, pos) => {
        const [x,y,w,h]=box(g.LodgePick+kind);
        g.Down(1,x+w/2,y+h/2); tick(2);
        g.Drag(1,x+w/2,502); tick(2);
        g.Drag(1,...cell(pos)); tick(2);
        g.Up(1); tick();
        assert.equal(g.atSpot,pos);
        assert.equal(g.decor,kind);
    };
    const [cardX,cardY]=box(g.LodgePick+3);
    g.Down(1,cardX+34,cardY+35); g.Drag(1,216,480); g.Up(1); tick();
    assert.equal(g.decor,-1, 'releasing in the gap cancels the card');
    dragCard(3,15);
    tap(g.LodgeApply);
    assert.equal(g.roomPrompt,0, 'occupied table cannot be overwritten');
    place(14); tap(g.NavClose);
    assert.equal(data.stock[2],20);
    assert.equal(data.furnishings[14],0);
    tap(g.LodgeApply); tap(g.LodgeYes);
    assert.equal(data.stock[2],18);
    assert.equal(data.furnishings[14],4);
    assert.equal(count(),10);
    g.Down(1,...cell(14)); tick(2); g.Drag(1,...cell(28)); tick(3); g.Up(1); tick();
    assert.equal(g.atSpot,28);
    assert.equal(data.furnishings[14],4,'drag only previews');
    tap(g.LodgeTurn); tap(g.LodgeApply);
    assert.equal(data.furnishings[14],0);
    assert.equal(data.furnishings[28],20);
    assert(data.furnishings.every(v=>v>=0 && Number.isSafeInteger(v)), "vault accepts only nonnegative integers");
    tap(cell(28)); tap(g.LodgeStore);
    assert.equal(data.cupboard[3],1);
    pick(3); place(8);
    assert.equal(data.cupboard[3],0);
    assert.equal(data.furnishings[8],4);
    assert.equal(data.stock[2],18,'storage never charges again');
    tap(g.LodgeGroup+2); dragCard(13,44); tap(g.LodgeApply); tap(g.LodgeYes);
    assert.equal(data.furnishings[44],14);
    tap(cell(44)); place(38);
    assert.equal(data.furnishings[44],0);
    assert.equal(data.furnishings[38],14);
    pick(17); tap(g.LodgeApply); tap(g.LodgeYes);
    assert(data.finishes.slice(0,36).every(x=>x===2));
    assert(data.finishes.slice(36).every(x=>x===1));
    pick(18); tap(g.LodgeCell); place(5);
    assert.equal(data.finishes[5],3);
    pick(17); place(5);
    assert.equal(data.finishes[5],2);
    assert.equal(data.stock[2],15);
    pick(24); place(45); tap(g.LodgeYes);
    assert.equal(data.finishes[45],4);
    assert.equal(data.finishes[39],1);
    pick(24); tap(g.LodgeAll); tap(g.LodgeApply);
    assert(data.finishes.slice(36).every(x=>x===4));
    assert.equal(data.stock[12],19);
    assert(data.Valid());
    const restored=Object.assign(new Journal(),JSON.parse(JSON.stringify(data)));
    restored.InitLodge();
    for (const k of ['finishes','cupboard','furnishings','stock'])
        assert.deepEqual([...restored[k]],[...data[k]],'save and restore '+k);
    tap(g.LodgeView); assert(g.roomView); back(); assert(!g.roomView);
    tap(g.LodgeClear); tap(g.NavClose);
    assert.equal(data.furnishings.filter(Boolean).length,11);
    tap(g.LodgeClear); tap(g.LodgeYes);
    assert.equal(count(),11);
    assert(data.furnishings.every(x=>!x) && data.finishes[38]===4);
    data.furnishings.fill(2,0,36);
    pick(4); tap(g.LodgeApply);
    assert.equal(g.atSpot,-1);
    assert.equal(g.roomPrompt,0);
    back(); back(); assert.equal(g.page,g.Camp);
}
for(const height of [820,936,1020]) checkLodge(height);
console.log('Lodge checks passed at 3 heights, including all 48 targets, costs, dragging, surfaces and storage.');

function checkHunt(height) {
    let g = new Expedition();
    const data = Object.assign(new Journal(), {savedAt:1, depth:18, hasLodge:true, relicDust:9, relicRanks:null, relicTimes:null, stock:Array(20).fill(20), furnishings:null, cupboard:null, finishes:null});
    const ink = {HomeLayer(){}, Text(){}, Quad(id, mode, u, v, x, y, w, h){ assert([x,y,w,h].every(Number.isFinite), "invalid geometry for " + id); }, ClipY(){}};
    const tick = (n=40) => {
        for(let i=0; i<n; i++) g.Tick(1/60);
        g.menuPad = g.MenuPadding(height);
        g.Paint(ink);
    };
    const box = id => {
        const i = g.actions.slice(0,g.hitCount).lastIndexOf(id);
        assert(i >= 0, 'missing action ' + id + ' on page ' + g.page);
        return [g.hotX[i],g.hotY[i],g.hotW[i],g.hotH[i]];
    };
    const tap = (id, wait=40) => {
        let [x,y,w=0,h=0] = Array.isArray(id) ? id : box(id);
        x += w/2; y += h/2;
        g.Down(1,x,y); tick(2); g.Drag(1,x,y); g.Up(1); tick(wait);
    };
    const back = () => { g.Back(); tick(); };
    g.Init(data,123,0); tick(120);
    const has = id => g.actions.slice(0,g.hitCount).includes(id);
    const visit = i => { g.px=g.shrX[i]; g.py=g.shrY[i]; tick(66); };
    const start = id => {
        tap(id,190);
        assert(g.page===g.Field && g.mode===g.RelicHunt);
        g.safe = 999;
        g.needed = 99999;
    };
    assert.equal(g.OpenRegions(),3);
    g.floor=12; tick();
    tap(g.ShowDepths); tap(g.MapNext); tap(g.MapFloor+3);
    assert(g.page===g.DepthMap && !has(g.MapConfirm) && g.mapLocked===19);
    back();
    assert(g.page===g.Home && g.floor===12);
    tap(g.ShowDepths); tap(g.MapLast); tap(g.MapConfirm);
    assert(g.page===g.Home && g.floor===18 && data.depth===18);
    tap(g.ShowDepths); tap(g.MapPrev); tap(g.MapFloor+11); tap(g.MapConfirm);
    assert(g.page===g.Home && g.floor===12);
    tap(g.ShowDepths); tap([1,615]); assert.equal(g.page,g.Home);
    tap(g.OpenModes); tap(g.ToRelics);
    tap(g.ArtBook); tap(g.ArtChoose+5); tap([6,774]);
    assert(g.relicPanel===0 && data.relicTool===0);
    tap(g.ArtBook); tap(g.ArtChoose+3); tap(g.NavClose);
    assert(g.relicPanel===0 && data.relicTool===0);
    assert.equal(data.relicSeen,3);
    tap(g.RelicGuide); tap([3,102]);
    assert(g.page===g.RelicHall && g.relicPanel===0);
    tap(g.RelicForge); back(); assert.equal(data.relicDust,9);
    tap(g.RelicForge); tap(g.RelicPay);
    assert.equal(data.relicRanks[0],1);
    assert.equal(data.relicDust,6);
    const keys = data.keys;
    for(let z=0;z<3;z++){
        tap(g.RelicRegion+z); tap(g.RelicSelect+z);
        start(g.RelicStart);
        assert.equal(g.buried,-1);
        tap(g.OpenChart);
        const elapsed=g.elapsed;
        tick(80);
        assert.equal(g.elapsed,elapsed);
        assert(!has(g.RelicPin+3));
        tap(g.RelicPin+4);
        assert.equal(g.HuntTarget(),4);
        visit(4); visit(4);
        assert.equal(g.caches,1);
        tap(g.OpenChart);
        assert(!has(g.RelicPin+4));
        tap(g.RelicPin);
        visit(0);
        assert.equal(g.relicPanel,4);
        tap([5,70]);
        assert.equal(g.seals,0);
        tap(g.RelicCall); tap(g.RelicPick+1);
        assert.equal(g.seals,1);
        visit(1); tap(g.RelicPick);
        assert.equal(g.seals,2);
        tap(g.OpenChart);
        assert(has(g.RelicPin+3) && !has(g.RelicPin+1) && !has(g.RelicPin));
        tap(g.RelicPin+2); visit(2); tap(g.RelicPick+1);
        assert(g.Rune(1) && g.Rune(2) && g.Rune(5) && g.relicGuard);
        visit(3); tap(g.RelicCall);
        assert(g.bossOut && g.PulseLines()===z+1 && !has(g.OpenChart));
        tick(85);
        tap(g.RelicBurst,6);
        assert(g.relicPower<100 && g.dealt[g.RelicDamage]>0);
        tick(140);
        assert(g.pulseWarn>0 && g.InPulse(g.pulseX,g.pulseY));
        const boss=g.enemies.findIndex(e=>e.hp>0 && e.boss);
        assert(boss>=0);
        g.Hit(boss,9999999,0); tick(180);
        assert(g.page===g.Result && g.success && g.pendingFloor===12);
        assert.equal(g.relicPrize,7+2*z);
        assert(g.newSky && g.artBest && data.artTimes[6*z+2*z]===data.relicTimes[z]);
        assert.equal(data.keys,keys+z+1);
        tap(g.ToggleStats); assert(g.statsOpen); back();
        assert(!g.statsOpen && g.page===g.Result);
        tap(g.ToRelics);
        assert.equal(g.floor,12);
    }
    for(let i=0;i<5;i++) assert(data.OwnsPrize(i));
    const full=data.relicDust;
    start(g.RelicStart);
    visit(0); tap(g.RelicPick); visit(1); tap(g.RelicPick+1);
    visit(3); tap(g.RelicCall); tick(100);
    const boss=g.enemies.findIndex(e=>e.hp>0 && e.boss);
    g.Hit(boss,9999999,0); tick(160);
    assert(g.page===g.Result && g.success && g.seals===2);
    assert.equal(data.relicDust,full+7);
    assert(!g.newSky && !g.artBest && data.artTimes.filter(Boolean).length===3);
    assert.equal(data.keys,keys+3);
    start(g.RelicRetry);
    assert(!g.relicGuard && g.runeMask===0 && g.seals===0 && g.caches===0);
    visit(5); visit(6);
    tap(g.Stop); tap(g.GiveUp); tap(g.Leave);
    assert(!g.success && g.page===g.Result && data.relicDust===full+9);
    assert(data.depth===18 && data.relicFull===7 && data.relicWins===7);
    tap(g.GoHome); tick(60);
    assert.equal(g.floor,12);
    tap(g.OpenCamp); tap(g.EnterLodge);
    const cell = i => [g.SpotX(i),g.SpotY(i)];
    data.relicFull=3;
    tap(g.LodgeView); tap(g.ChangeSky+1); tap(g.ChangeSky+3);
    assert(g.toast>0 && data.lodgeSky===1);
    tap(g.ChangeSky+2); tap(g.HideRoomUI);
    assert(g.roomPhoto && g.hitCount===1 && data.lodgeSky===2);
    tap([42,320]); assert(!g.roomPhoto && g.roomView);
    tap(g.HideRoomUI); back(); assert(!g.roomPhoto && g.roomView);
    back(); assert(!g.roomView);
    tap(g.LodgeGroup+5);
    tap(g.PrizeHint+4);
    assert(g.toast>0 && g.decor===-1 && !has(g.LodgePick+29));
    data.relicFull=7; tick();
    for(let i=0;i<5;i++){
        tap(g.LodgePick+25+i); tap(cell(12+i)); tap(g.LodgeApply);
        assert.equal(data.furnishings[12+i],11+i);
    }
    tap(cell(13)); tap(g.LodgeTurn); tap(cell(20)); tap(g.LodgeApply);
    assert(data.furnishings[13]===0 && data.furnishings[20]===28);
    tap(cell(20)); tap(g.LodgeStore);
    assert.equal(data.furnishings[20],0);
    const copy=Object.assign(new Journal(),JSON.parse(JSON.stringify(data)));
    copy.furnishings[21]=27;
    copy.furnishings[41]=11;
    copy.InitRelics(); copy.InitLodge();
    assert(copy.Valid() && copy.furnishings[21]===0 && copy.furnishings[41]===11);
    assert.equal(copy.lodgeSky,2);
    copy.relicFull=1; copy.artTimes[0]=-1; copy.InitRelics();
    assert(copy.artTimes.every(v=>v===0) && copy.lodgeSky===0);
    copy.artTimes=null; copy.InitRelics(); assert.equal(copy.artTimes.length,18);
    back(); back(); tap(g.OpenModes); tap(g.ToRelics);
    for (let k=0; k<6; k++) {
        tap(g.ArtBook); tap(g.ArtRegion+2); tap(g.ArtChoose+k); tap(g.ArtPlan);
        assert(g.plannedArt===k && g.region===2 && data.relicTool===Math.floor(k/2));
        start(g.RelicStart); assert(g.activeArt===-1 && g.artUsed===-1);
        assert.equal(g.HuntTarget(),1);
        tap(g.OpenChart); tap(g.RelicPin); assert.equal(g.HuntTarget(),0);
        for(let i=0;i<3;i++){
            assert.equal(g.HuntTarget(),i);
            visit(i); tap(g.RelicPick+(i===1?k%2:0));
        }
        assert.equal(g.HuntTarget(),3);
        assert.equal(g.BoundArt(),k);
        visit(3); tap(g.RelicCall); tick(80); tap(g.RelicBurst,3);
        assert(g.activeArt===k && g.artUsed===k);
        tap(g.Stop);
        const wait=g.artDelay; tick(55); assert.equal(g.artDelay,wait);
        back(); tick(125);
        assert(g.activeArt===-1 && g.artBeat===g.artCount[k]);
        const boss=g.enemies.findIndex(e=>e.hp>0 && e.boss);
        assert(boss>=0);
        const oldTime=data.artTimes[12+k];
        g.Hit(boss,9999999,0); tick(175);
        assert(g.success && !g.newSky && data.artTimes[12+k]===(oldTime?Math.min(oldTime,Math.ceil(g.elapsed)):Math.ceil(g.elapsed)));
        tap(g.ToRelics);
    }
    assert.equal(g.BookCount(2),6);
    const old=Object.assign(new Journal(),{depth:5,savedAt:1});
    g=new Expedition(); g.Init(old,31,0); tick(120);
    tap(g.OpenModes); tap(g.ToRelics);
    assert.equal(g.page,g.Modes);
    old.depth=6; tick(); tap(g.ToRelics); tap(g.ArtBook); tap(g.ArtRegion+1);
    assert(!has(g.ArtPlan)); back(); back(); back();
    old.depth=1000000; g.floor=old.depth; tick();
    tap(g.ShowDepths); tap(g.MapLast); tap(g.MapConfirm);
    assert.equal(g.floor,1000000);
    tap(g.ShowDepths); tap(g.MapFirst); tap(g.MapConfirm,2);
    tap([234,750]); assert(g.page===g.Home && g.floor===1 && g.ride===0);
    old.depth=23;
    for(let f=5;f<=23;f++){
        for(const mode of [g.Normal,g.Hard]){
            g.Begin(mode,f,false);
            if(f===5){assert.equal(g.buried,-1);continue;}
            assert(g.buried>=0 && g.buried<72);
            const dust=old.relicDust;
            g.BreakSeam(g.buried,false);
            g.BreakSeam(g.buried,false);
            assert.equal(old.relicDust,dust+1);
        }
    }
}
for(const h of [820,936,1020]) checkHunt(h);
console.log('Relic Hunt passed at 3 heights, including floor map, all 6 arts, pause, records, scenes, two-seal wins, retry, retreat, trophies and gold veins.');
