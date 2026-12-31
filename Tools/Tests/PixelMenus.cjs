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
    const sprites = [];
    const ink = {
        HomeLayer() {}, Text() {}, ClipY() {},
        Quad(id, mode, u, v, x, y, w, h, angle, color, opacity) {
            assert([x,y,w,h,angle,opacity].every(Number.isFinite), 'invalid sprite ' + id);
            sprites.push({id, x, y, w, h});
        }
    };
    function tick(n) {
        for (let i = 0; i < n; i++) g.Tick(1/60);
        sprites.length = 0;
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
