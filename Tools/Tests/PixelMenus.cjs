// After node Web/build.cjs, exercise the exported model without a browser or a real save.
const assert = require('node:assert/strict');
const fs = require('node:fs');
const vm = require('node:vm');
const html = fs.readFileSync('public/index.html', 'utf8');
const model = html.split('<script>')[1].split('const canvas=document.querySelector')[0];
const {Expedition, Journal} = vm.runInNewContext(model + '\n({Expedition, Journal})');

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
