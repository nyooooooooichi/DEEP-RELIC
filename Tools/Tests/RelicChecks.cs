using System;
using DeepRelic;

// Standalone regression tests. Compile alongside Assets/DeepRelic/Runtime/*.cs.
// This harness exercises simulation, actual hit areas, and every screen without Unity.
public class RelicChecks : IRelicInk
{
    private static int checks, frames, peak;
    private static readonly RelicChecks Sink = new RelicChecks();
    private int quads, veinMask, skillMask, artMask, poseMask, titleMask;
    private float skillSize;
    private int bladeSegments, bladesWithTrail;
    private bool clipping;

    public void ClipY(float top, float bottom)
    {
        if (bottom > top)
        {
            if (clipping || top < 376 || bottom > 796 || bottom - top < 230) throw new Exception("Bad inventory bounds");
            clipping = true;
        }
        else
        {
            if (!clipping || bottom != 0 || top != 0) throw new Exception("Unbalanced clip");
            clipping = false;
        }
    }
    private readonly bool[] observed = new bool[36];

    public void Quad(float sx, float sy, float sw, float sh, float x, float y,
        float w, float h, float radians, int color, float alpha)
    {
        if (clipping && (radians != 0 || h <= 0)) throw new Exception("Only upright tiles may be cropped");
        // The four spinning blades each draw a tapered strip, then tile 25 at its tip.
        if (sx == 1542 && sy == 6 && color == 0x68caff && alpha > 0 && w > 0 && w <= 9 && h > 1)
            bladeSegments++;
        if (sx == 193 && sy == 577 && w == h && w > 0 && alpha > 0)
        {
            if (bladeSegments >= 4) bladesWithTrail++;
            bladeSegments = 0;
        }
        if (sy == 2049.5f && sx < 2048)
        {
            float col = (sx - 1.5f) / 52;
            if (col < 0 || col >= 20 || (int)col != col || sw != 49 || sh != sw)
                throw new Exception("Invalid vein frame");
            if (alpha > 0) veinMask |= 1 << (int)col;
        }
        if (sy == 773.5f && sx < 994)
        {
            if (sx == 2.5f && sw == 191 && sh == 105) titleMask |= 32;
            else if (sx >= 194.5f && (sx - 194.5f) % 160 == 0 && sw == 159 && sh == 159)
                titleMask |= 1 << (int)((sx - 194.5f) / 160);
            else throw new Exception("Invalid launch frame");
        }
        if (sx < 2048 && sy >= Glyphs.Top && sy < 1808)
        {
            float col = (sx - .5f) / Glyphs.Cell, row = (sy - Glyphs.Top - .5f) / Glyphs.Cell;
            if (col < 0 || row < 0 || col != (int)col || row != (int)row || col >= Glyphs.Columns ||
                row * Glyphs.Columns + col >= Glyphs.Characters.Length || sw != Glyphs.Cell - 1 || sh != sw)
                throw new Exception("Invalid interface glyph cell");
        }
        if (sx >= 2048 && sy >= 3500)
        {
            float u = sx - 2048.5f, v = sy - 3500.5f;
            bool skyline = u == 0 && v == 0 && sw == 215 && sh == 95;
            bool house = u % 64 == 0 && u <= 128 && v >= 96 && v < 352 && (v - 96) % 64 == 0 && sw == 63 && sh == 63;
            bool strip = u == 224 && v < 192 && v % 64 == 0 && sw == 255 && sh == 63;
            bool prop = u >= 224 && (u - 224) % 64 == 0 && v >= 192 && v % 64 == 0 && sw == 63 && sh == 63;
            bool pose = u < 200 && u % 40 == 0 && v >= 352 && v <= 512 && (v - 352) % 40 == 0 && sw == 39 && sh == 39;
            if (u < 0 || v < 0 || sx + sw > 2528 || sy + sh > 4076 || !(skyline || house || strip || prop || pose))
                throw new Exception("Invalid world sprite");
            if (pose && alpha > 0) poseMask |= 1 << (int)((v - 352) / 40 * 5 + u / 40);
        }
        else if (sx >= 2048 && sy >= 3176)
        {
            float u = sx - 2049.5f, v = sy - 3177.5f;
            bool site = v == 257 && u % 170 == 0 && u <= 340 && sw == 167 && sh == 63;
            bool icon = v % 64 == 0 && u % 64 == 0 && v <= 192 && u <= 448 && sw == 61 && sh == 61;
            if (u < 0 || v < 0 || !(site || icon)) throw new Exception("Invalid relic sprite");
        }
        else if (sx >= 2048 && sy >= 2932)
        {
            float u = sx - 2049.5f, v = sy - 2933.5f;
            bool site = v == 65 && u % 162 == 0 && u <= 324 && sw == 159 && sh == 175;
            bool icon = v == 0 && u % 64 == 0 && u <= 448 && sw == 61 && sh == 61;
            if (u < 0 || !(site || icon)) throw new Exception("Invalid awakening sprite");
        }
        else if (sx >= 2048 && sy >= Expedition.StarHeight)
        {
            float col = (sx - 2048.5f) / TextCatalog.Cell, row = (sy - Expedition.StarHeight - .5f) / TextCatalog.Cell;
            if (col < 0 || row < 0 || col != (int)col || row != (int)row || col >= TextCatalog.Columns ||
                row * TextCatalog.Columns + col >= TextCatalog.GlyphCount || sw != TextCatalog.Cell - 1 || sh != sw ||
                sy + sh > Expedition.TrayTop + 3 * Expedition.TrayCell) throw new Exception("Invalid language cell");
        }
        else if (!(sx >= 0 && sy >= 0 && sw > 0 && sh > 0 && sx + sw <= (sx >= 2048 ? 2048 + Expedition.StarWidth : 2048) && (sx < 2048 || sy + sh <= Expedition.StarHeight) &&
              sy + sh <= (sy < Expedition.SkillTop ? Expedition.SkillTop : sy < Expedition.ArtTop ? Expedition.ArtTop : sy < Expedition.GuardianTop ? Expedition.GuardianTop : sy < Expedition.TrayTop ? Expedition.TrayTop : Expedition.TrayTop + 3 * Expedition.TrayCell)))
            throw new Exception("UV outside atlas");
        else if (sy >= Expedition.TrayTop)
        {
            int cell = Expedition.TrayCell;
            bool banner = sx == 1442 && sw == 604 && sh == 131 &&
                (sy == Expedition.TrayTop + 2 || sy == Expedition.TrayTop + 137);
            if (!banner && (sx >= 1440 || sx % cell != 1 || (sy - Expedition.TrayTop) % cell != 1 ||
                sw != cell - 2 || sh != sw || color != 0xffffff)) throw new Exception("Invalid treasury cell");
        }
        else if (sy >= Expedition.GuardianTop)
        {
            int col = (int)sx / Expedition.GuardianCell, row = ((int)sy - Expedition.GuardianTop) / Expedition.GuardianCell;
            if (col >= 9 || sx != col * Expedition.GuardianCell + 1 || sy != Expedition.GuardianTop + row * Expedition.GuardianCell + 1 ||
                sw != Expedition.GuardianCell - 2 || sh != sw || color != 0xffffff)
                throw new Exception("Invalid guardian sprite");
            if (alpha > 0) observed[9 * row + col] = true;
        }
        else if (sy >= Expedition.ArtTop && sx >= Expedition.OreLeft)
        {
            if ((sx - Expedition.OreLeft) % Expedition.OreCell != 1 || (sy - Expedition.ArtTop) % Expedition.OreCell != 1 || sw != Expedition.OreCell - 2 || sh != sw) throw new Exception("Ore cell");
        }
        else if (sy >= Expedition.ArtTop)
        {
            int col = (int)sx / Expedition.ArtCell, row = ((int)sy - Expedition.ArtTop) / Expedition.ArtCell;
            if (col >= 8 || sx != col * Expedition.ArtCell + 1 || sy != Expedition.ArtTop + row * Expedition.ArtCell + 1 ||
                sw != Expedition.ArtCell - 2 || sh != sw || color != 0xffffff)
                throw new Exception("Invalid attack artwork");
            if (alpha > 0) artMask |= 1 << (row * 8 + col);
        }
        else if (sy >= Expedition.SkillTop)
        {
            int cell = (int)sx / Expedition.SkillCell;
            if (cell >= Expedition.SkillCount || sx != cell * Expedition.SkillCell + 1 || sy != Expedition.SkillTop + 1 ||
                sw != Expedition.SkillCell - 2 || sw != sh || color != 0xffffff)
                throw new Exception("Invalid skill artwork or tint");
            if (alpha > 0) { skillMask |= 1 << cell; skillSize = w; }
        }
        if (float.IsNaN(x + y + w + h + radians + alpha) || float.IsInfinity(x + y + w + h + radians + alpha))
            throw new Exception("Non-finite geometry");
        if (alpha < -0.0001f || alpha > 1.0001f) throw new Exception("Opacity " + alpha + " at " + x + "," + y);
        quads++;
    }

    private static void Verify(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        checks++;
    }

    private static void Draw(Expedition g)
    {
        Sink.quads = Sink.skillMask = Sink.bladeSegments = Sink.bladesWithTrail = 0;
        g.Paint(Sink);
        if (Sink.clipping) throw new Exception("Inventory clip leaked onto other screens");
        frames++;
        peak = Math.Max(peak, Sink.quads);
        if (Sink.quads < 8 || Sink.quads * 4 >= 65000) throw new Exception("Invalid mesh vertex count");
        for (int i = 0; i < g.hitCount; i++)
            if (g.hotX[i] < 0 || g.hotY[i] < -g.menuPad || g.hotX[i] + g.hotW[i] > 432.1f || g.hotY[i] + g.hotH[i] > 820.1f + g.menuPad)
                throw new Exception("Offscreen button on page " + g.page);
    }

    private static Expedition Start(int away = 0)
    {
        Expedition g = new Expedition();
        g.Init(new Journal(), 10021, away);
        return g;
    }

    private static void Step(Expedition g, int ticks)
    {
        for (int i = 0; i < ticks; i++) g.Tick(1f / 60);
    }

    private static void Tap(Expedition g, int x, int y)
    {
        Step(g, 9);
        Draw(g);
        g.Down(3, x, y);
        g.Up(3);
        Arrive(g);
    }

    private static void Arrive(Expedition g)
    {
        if (g.ride == 0) return;
        for (int i = 0; i < 180 && g.ride > 0; i++)
        {
            Step(g, 1);
            if (i % 7 == 0) Draw(g);
        }
        Verify(g.ride == 0, "lift exits within three seconds");
        Draw(g);
    }

    private static void StageRides()
    {
        Expedition g = Start();
        int seed = g.seed;
        Draw(g); g.Down(1, 216, 665); g.Up(1);
        Step(g, 12); Draw(g);
        g.Down(2, 216, 665); g.Up(2); g.Back();
        Verify(g.page == Expedition.Home && g.ride > 0 && g.ride < .3f && g.seed == seed && g.hitCount == 0, "seal over home, swallow double tap");
        Step(g, 47); Draw(g);
        Verify(g.page == Expedition.Field && g.ride > 0 && g.hitCount == 0 && Heard(g, 68) && Heard(g, 69), "shaft after seal");
        seed = g.seed;
        g.PauseGame();
        float at = g.ride;
        Step(g, 90); Draw(g);
        Verify(g.ride == at && g.page == Expedition.Pause && g.elapsed == 0, "suspend on the lift");
        g.Back(); Arrive(g);
        Verify(g.elapsed == 0 && g.hp == g.maximum && g.clock == 0 && g.seed == seed && Heard(g, 70), "arrival before combat and no new rolls");
        g.Down(3, 115, 540); g.Drag(3, 175, 540); Step(g, 9); g.Up(3);
        Verify(g.px > 216 && g.elapsed > 0, "movement on arrival");
        for (int i = 1; i <= 4; i++)
        {
            g = Start();
            Tap(g, 303, 775); Step(g, 30); Draw(g);
            Verify(g.page == Expedition.Modes, "challenge tab");
            g.Down(1, 150, 200 + 132 * (i - 1)); g.Up(1);
            Step(g, 62); Draw(g);
            Verify(g.mode == i && g.ride > 0 && g.hitCount == 0 && g.elapsed == 0, "challenge entrance " + i);
            g.Down(2, 216, 410); g.Drag(2, 292, 418); g.Up(2);
            Step(g, 46); Draw(g);
            Verify(g.ride == 0 && g.page == Expedition.Field && !g.stick && g.px == 216, "skip without a stray input");
            if (i == Expedition.Mine) Verify(g.cave == 3 && g.passage == 0 && g.remaining == 7 && g.caveTime > 299.9f, "one intro, seven deposits and full time");
            if (i == Expedition.Rush) Verify(g.bossOut && Heard(g, 20), "guardian after brake");
        }
        g = Start(); g.save.sound = false;
        Draw(g); g.Down(1, 216, 665); g.Up(1); Step(g, 38);
        g.PauseGame(); g.Finish(false); Step(g, 200); Draw(g);
        Verify(g.ride == 0 && g.page == Expedition.Result && g.soundCount == 0, "retreat cancels muted ride");
    }

    private static void Controls()
    {
        Expedition g = Start();
        Verify(g.save.Valid() && g.Attack() == 100 && g.Health() == 1000, "starting stats");
        Tap(g, 50, 760);
        Verify(g.page == Expedition.Gear, "home to gear");
        Tap(g, 166, 530);
        Verify(g.gearDetail && g.selected == 1 && g.save.weapon == 0, "inspect without changing weapon");
        Tap(g, 312, 681);
        Verify(g.save.weapon == 1, "bow equipped");
        Tap(g, 40, 40);
        Verify(g.page == Expedition.Gear && !g.gearDetail, "back from a preview preserves the inventory");
        Step(g, 15);
        Tap(g, 40, 40);
        Verify(g.page == Expedition.Home, "back from inventory to home");
        Tap(g, 213, 668);
        Verify(g.page == Expedition.Field && g.floor == 1, "start");
        Draw(g);
        g.Down(1, 79, 690);
        g.Drag(1, 135, 690);
        g.Down(2, 365, 763);
        g.Up(2);
        Verify(g.stick && g.holding == 1, "second finger does not steal movement");
        Step(g, 12);
        Verify(g.px > 230 && g.px < 253, "ordinary movement only");
        g.Up(1);
        Verify(!g.stick && g.axisX == 0, "release");
        Tap(g, 392, 50);
        float elapsed = g.elapsed;
        Step(g, 120);
        Verify(g.page == Expedition.Pause && g.elapsed == elapsed, "pause freezes combat");
        Tap(g, 211, 680);
        Verify(g.page == Expedition.Retreat, "confirm retreat");
        Tap(g, 211, 680);
        Verify(g.page == Expedition.Retreat, "a double tap cannot confirm retreat");
        Step(g, 15);
        Tap(g, 211, 680);
        Verify(g.page == Expedition.Result, "retreat");
        Tap(g, 222, 770);
        Tap(g, 397, 35);
        Tap(g, 325, 192);
        Verify(!g.save.sound, "toggle sound");
        Tap(g, 323, 268);
        Verify(!g.save.shake, "toggle shake");
        Tap(g, 39, 40);
        Tap(g, 375, 775);
        Verify(g.page == Expedition.Shop, "bottom right opens shop");
        Tap(g, 216, 760);
        Tap(g, 395, 39);
        Tap(g, 153, 434);
        Verify(g.page == Expedition.Records, "record beneath profile in settings");
        g.Back();
        Verify(g.page == Expedition.Options, "records return to settings");
        Tap(g, 212, 437);
        Tap(g, 217, 776);
        Verify(g.page == Expedition.Collection, "collection");
        Tap(g, 54, 180);
        g.save.stock[0] = 2;
        int before = g.save.gold;
        Tap(g, 285, 642);
        Verify(g.save.stock[0] == 1 && g.save.gold == before + 1000, "sell one copper");
        Tap(g, 220, 777);
        Verify(g.page == Expedition.Workshop, "collection to workshop");
        Tap(g, 40, 40);
        Tap(g, 302, 760);
        Verify(g.page == Expedition.Modes, "challenges");
        Tap(g, 215, 200);
        Verify(g.mode == Expedition.Mine && g.cave == 3, "mining mode");
    }

    private static void Progression()
    {
        Expedition g = Start(10080);
        g.SyncIdle(1800000000, 20000);
        Verify(g.page == Expedition.Home && g.idleMinutes == 1440 && g.idleKeys == 4, "offline cap and four keys");
        Tap(g, 65, 638);
        Verify(g.page == Expedition.Offline && g.save.gold == 0, "preview is not an automatic payout");
        Tap(g, 217, 541);
        Draw(g);
        Verify(g.save.stock[1] == 32 && g.save.gold == 4320 && g.save.copies[0] == 0 && g.save.keys == 4, "offline payout");
        Verify(Start(4).save.gold == 0, "no payout on immediate reload");
        g.save.gold = 100;
        g.Enhance();
        Verify(g.Attack() == 104 && g.save.gold == 0 && g.save.books == 48, "upgrade");
        g.Enhance();
        Verify(g.save.levels[0] == 1 && g.save.books == 48, "no overdraft");
        g.save.copies[0] = 127;
        for (int i = 0; i < 8; i++) g.Fuse();
        Verify(g.save.ranks[0] == 7 && g.save.copies[0] == 0, "LR ceiling");
        g.save.stock[0] = 4;
        g.Forge(0);
        g.Forge(1);
        g.Forge(2);
        Verify(g.save.rings == 0 && g.save.books == 51 && g.save.copies[0] == 0 && g.save.stock[1] == 32, "weapon forging disabled");
        g.save.stock[16] = 1;
        g.Forge(2);
        Verify(g.save.ringBook == 0 && g.save.stock[16] == 1 && g.save.stock[1] == 32, "no automatic ring recipe");
        g.save.keys = 1;
        Tap(g, 212, 549);
        Tap(g, 41, 39);
        Tap(g, 387, 760);
        Tap(g, 108, 474);
        Verify(g.save.keys == 0, "key used once");
        g.save.ranks[1] = 8;
        Verify(!g.save.Valid(), "reject corrupt rank");
        g.save.ranks = null;
        Verify(!g.save.Valid(), "reject missing array");

        for (int id = 0; id < 6; id++)
        {
            g = Start();
            g.Begin(0, 1, false);
            g.abilities[id] = 4;
            g.abilities[id + 6] = 1;
            g.xp = g.needed;
            Step(g, 1);
            Draw(g);
            Verify(g.page == Expedition.Choice && g.cards[0] == id && g.cards[1] != g.cards[2], "guaranteed evolution");
            g.Pick(0);
            Verify(g.page == Expedition.Choice, "accidental tap rejected");
            Step(g, 60);
            Tap(g, 216, 242);
            Verify(g.abilities[id] == 5, "red Lv5");
            Step(g, 60);
            Draw(g);
        }
    }

    private static void PassThrough(Expedition g)
    {
        for (int t = 0; t < 130 && g.passage != 0; t++)
        {
            Step(g, 1);
            if (t % 6 == 0) Draw(g);
        }
        Verify(g.passage == 0, "door reopens");
    }

    private static void Mining()
    {
        Expedition g = Start();
        g.Begin(Expedition.Mine, 1, false);
        PassThrough(g);
        g.py = 352;
        Step(g, 30);
        Verify(g.mining == 6 && g.progress > 0, "mining started");
        g.py = 432;
        Step(g, 1);
        Verify(g.mining == -1 && g.progress == 0, "cancel by moving");
        g.px = g.veinsX[1];
        g.py = g.veinsY[1];
        Step(g, 86);
        Verify(g.runIron == 1 && g.bag[1] == 1, "iron mined");
        g.caveTime = 0.01f;
        Step(g, 1);
        PassThrough(g);
        Verify(g.page == Expedition.Result && g.save.stock[1] == 1 && g.save.depth == 1 && g.down == 0, "mining timeout");
        int gold = g.save.gold;
        g.Finish(true);
        Verify(g.save.gold == gold, "single payout");
        g.Begin(Expedition.Normal, 1, false);
        g.clock = 19;
        Step(g, 1);
        Verify(g.portal > 0, "first cave");
        Tap(g, 216, 759);
        Verify(g.passage == 1 && g.cave == 0, "entry begins on old floor");
        PassThrough(g);
        Verify(g.cave == 1 && g.caveTime == 120, "timed cave");
        g.caveTime = 0.01f;
        Step(g, 2);
        PassThrough(g);
        Verify(g.cave == 0 && g.page == Expedition.Field, "return to combat");
        g.Begin(Expedition.Practice, 1, false);
        Step(g, 120);
        g.runGold = 1000;
        g.Finish(false);
        Verify(g.save.gold == gold, "no training loot");
    }

    private static void FollowSeam(Expedition g)
    {
        int i = g.focus;
        bool go = g.page == Expedition.Field && g.fall == 0 && i >= 0 && g.drilling < 0 && g.broken < g.required;
        g.axisX = go ? g.seamX[i] - g.px : 0;
        g.axisY = go ? g.seamY[i] - g.py : 0;
    }

    private sealed class FloorProbe : IFloorInk
    {
        public float area;
        public int count;
        public void Plate(float ax, float ay, float bx, float by, float cx, float cy,
            float x, float y, float turn, float sx, float sy, float light)
        {
            if (float.IsNaN(x + y + turn) || float.IsInfinity(x + y + turn) || !(sx > 0 && sy > 0 && light > 0 && light <= 1))
                throw new Exception("Invalid floor transform");
            area += Math.Abs((bx - ax) * (cy - ay) - (cx - ax) * (by - ay)) / 2;
            count++;
        }
    }

    private static void Strata()
    {
        Expedition g = Start();
        g.Begin(Expedition.Normal, 1, false);
        g.clock = g.spawn = g.safe = 100;
        g.reload = 60;
        foreach (Enemy e in g.enemies) e.hp = 0;
        Step(g, 60);
        Verify(g.broken == 0 && g.required == 16 && g.floor == 1 && g.fall == 0, "no timed floor skips");
        g.ClearSounds();
        g.px = g.seamX[31]; g.py = g.seamY[31];
        Step(g, 20);
        Verify(g.integrity[31] == .75f && Heard(g, 59), "first hit");
        g.px = 216; g.py = 440;
        Step(g, 70);
        Verify(g.integrity[31] == .75f && g.drilling < 0, "partial progress is saved");
        g.px = g.seamX[31]; g.py = g.seamY[31];
        Enemy victim = g.enemies[0];
        victim.x = g.seamX[30]; victim.y = g.seamY[30];
        victim.hp = victim.maxHp = 1;
        victim.speed = 0;
        for (int j = 0; j < 140 && g.broken < 1; j++) Step(g, 1);
        Verify(g.broken == 1 && g.xp == 10 && Heard(g, 60) && victim.hp > 0, "only first seam hit");
        Step(g, 42);
        Verify(g.broken == 2 && g.xp == 20 && Heard(g, 61) && victim.hp <= 0, "delayed chain damages enemies");
        g.EnterCave(1);
        PassThrough(g);
        g.LeaveCave();
        PassThrough(g);
        Verify(g.integrity[31] == 0 && g.broken == 2, "side cave preserves seams");
        g.ClearSounds();
        g.broken = g.required;
        for (int i = 0; i < 120 && !g.Shattering(); i++) Step(g, 1);
        Verify(g.Shattering() && Heard(g, 62) && g.save.keys == 0, "fracture precedes payout");
        FloorProbe probe = new FloorProbe();
        g.DrawRift(probe);
        Verify(probe.count == 80 && Math.Abs(probe.area - 432 * 820) < 1, "all floor pieces cover the field");
        g.PauseGame();
        float time = g.fall;
        Step(g, 200);
        Verify(g.fall == time && g.save.keys == 0, "suspension stops the fall");
        g.page = Expedition.Field;
        Step(g, 180);
        Verify(g.floor == 2 && g.save.keys == 1 && g.xp == 21 && g.required == 20 && g.safe > 0 &&
            !g.Shattering() && Heard(g, 63), "single landing with grace time and correct carry");
        g.Begin(Expedition.Practice, 1, false);
        Step(g, 60);
        Verify(g.needed == 90 && !g.StrataMode() && g.drilling == -1, "practice still uses XP");
    }

    private static void CavernCycle()
    {
        Expedition g = Start();
        g.Begin(Expedition.Normal, 1, false);
        g.px = 221;
        float oldX = g.px, oldY = g.py;
        g.EnterCave(1);
        Step(g, 19);
        g.PauseGame();
        Step(g, 160);
        Verify(g.page == Expedition.Pause && g.passage == 1 && g.cave == 0, "pause during entry");
        g.page = Expedition.Field;
        PassThrough(g);
        g.safe = 180;
        Verify(g.caveTime == 120 && g.remaining == 7 && !g.stick, "no lost cave time");
        for (int i = 0; i < 7; i++)
        {
            g.px = g.veinsX[i]; g.py = g.veinsY[i];
            Step(g, 77);
            Verify(g.exhausted[i] && g.remaining == 6 - i, "finite node " + i);
            if (i == 0)
            {
                g.EnterCave(1);
                Step(g, 930);
                Verify(g.bag[0] == 1 && g.remaining == 6 && g.mining == -1, "no respawn or duplicate entry");
            }
        }
        Verify(g.harvestTime > 0 && g.remaining == 0, "completion banner");
        Step(g, 100);
        PassThrough(g);
        Verify(g.cave == 0 && g.px == oldX && g.py == oldY && g.offered && g.safe > 0, "return to exact location once");
        g.Begin(Expedition.Mine, 1, false);
        PassThrough(g);
        for (int i = 0; i < 7; i++)
        {
            g.px = g.veinsX[i]; g.py = g.veinsY[i];
            Step(g, 86);
            if (i == 0) Step(g, 541);
        }
        Step(g, 240);
        Verify(g.page == Expedition.Result && g.save.mined == 7 && g.save.depth == 1 && !g.returningHome, "finite quiet mine");
        g.save.depth = 5;
        g.Begin(Expedition.Normal, 5, false);
        g.bossDead = true;
        g.EnterCave(2);
        PassThrough(g);
        g.py = 352; g.safe = 60;
        Step(g, 990);
        Verify(g.runCores == 1 && g.remaining == 6, "guardian core leaves no second deposit");
        g.caveTime = .01f;
        Step(g, 1); PassThrough(g);
        Verify(g.page == Expedition.Result && g.returningHome && g.save.depth == 6 && g.save.stock[15] == 1, "fifth floor settles");
        int keys = g.save.keys, gold = g.save.gold;
        Step(g, 130); Tap(g, 220, 681);
        Verify(g.page == Expedition.Result && g.hitCount == 0 && g.save.keys == keys, "cannot enter sixth from results");
        Step(g, 200); Draw(g);
        Verify(g.page == Expedition.Home && g.floor == 6 && g.save.keys == keys && g.save.gold == gold, "automatic return, no extra loot");
        Tap(g, 216, 667);
        Verify(g.page == Expedition.Field && g.floor == 6 && g.level == 1 && g.cave == 0, "start B6 from home");
        g.Begin(Expedition.Normal, 5, false);
        g.Finish(false); Step(g, 370);
        Verify(g.page == Expedition.Result && !g.returningHome, "no forced return on defeat");
    }

    private static void Runs()
    {
        for (int w = 0; w < 7; w++)
        {
            Expedition g = Start();
            g.save.discovered = 15;
            g.save.weapon = w < 3 ? w : w + 5;
            g.Begin(Expedition.Normal, 1, false);
            for (int t = 0; t < 7200 && g.floor == 1 && g.page != Expedition.Result; t++)
            {
                FollowSeam(g);
                Step(g, 1);
                if (g.page == Expedition.Choice) g.Pick(0);
                if (t % 6 == 0) Draw(g);
            }
            Verify(g.page == Expedition.Field && g.save.depth == 2 && g.save.keys == 1 && g.level >= 2, "clear B1 weapon " + w);
            int lv = g.level;
            Step(g, 1);
            Verify(g.page == Expedition.Field && g.floor == 2 && g.level == lv, "carry over");
        }

        Expedition x = Start();
        x.save.depth = 30;
        for (int f = 5; f <= 30; f += 5)
        {
            x.Begin(0, f, false);
            x.broken = x.required;
            Step(x, 1);
            Draw(x);
            Verify(x.bossOut && x.enemies[0].pattern == f / 5 - 1 && x.enemies[0].kind == (f % 10 == 0 ? 9 : 8), "boss type");
            x.enemies[0].hp = 1;
            x.enemies[0].x = x.px + 50;
            x.enemies[0].y = x.py;
            x.reload = 0;
            for (int j = 0; j < 300 && x.cave != 2; j++) Step(x, 1);
            Verify(x.cave == 2 && x.rock[6] >= 15, "boss cave");
            PassThrough(x);
            x.py = 352;
            Step(x, 154);
            Verify(x.runCores == 1 && x.exhausted[6] && x.rock[6] >= 15, "core mined once");
            x.LeaveCave();
            PassThrough(x);
            Verify(x.success && x.save.depth >= f + 1, "cleared");
        }
        Verify(x.save.depth == 31, "endless unlock");
        x.Begin(Expedition.Rush, 1, false);
        for (int i = 0; i < 6; i++)
        {
            Verify(x.phase == i && x.bossOut, "rush phase");
            x.bossDead = true;
            Step(x, 1);
        }
        Verify(x.success && x.page == Expedition.Result, "rush ends");
        x.Begin(Expedition.Hard, x.save.depth, false);
        x.trainingRun = true;
        x.broken = x.required;
        Step(x, 180);
        Verify(x.runKeys == 2 && x.save.discovered == 0, "hard rewards");
    }

    // Capture the actual quads that go to the renderer. Body geometry must not depend on the item.
    private sealed class Pose : IRelicInk
    {
        public readonly System.Collections.Generic.List<float> body = new System.Collections.Generic.List<float>();
        public float itemX, itemY, handX, handY;
        public int hands, item = -1;
        private readonly float[] u = { 0.277f, 0.360f, 0.215f, 0.335f };
        private readonly float[] v = { 0.746f, 0.457f, 0.592f, 0.700f };

        public void ClipY(float top, float bottom) { }
        public void Quad(float sx, float sy, float sw, float sh, float x, float y, float w,
            float h, float radians, int color, float alpha)
        {
            if (sy == 923)
            {
                body.Add(sx);
                body.Add(x);
                body.Add(y);
                body.Add(w);
                body.Add(h);
                body.Add(radians);
                if (sx == 1628 && hands++ == 0) { handX = x; handY = y; }
            }
            if (sw != 190 || sh != 190) return;
            int art = (int)(sy / 192) * 8 + (int)(sx / 192);
            if ((art < 12 || art > 14) && art != 21) return;
            item = art == 21 ? 3 : art - 12;
            float dx = (u[item] - 0.5f) * w;
            float dy = (v[item] - 0.5f) * h;
            itemX = x + dx * Calc.Cos(radians) - dy * Calc.Sin(radians);
            itemY = y + dx * Calc.Sin(radians) + dy * Calc.Cos(radians);
        }

        public bool Matches(Pose other)
        {
            if (body.Count != other.body.Count || body.Count == 0) return false;
            for (int i = 0; i < body.Count; i++) if (body[i] != other.body[i]) return false;
            return true;
        }

        public bool Holds(int expected)
        {
            return hands == 2 && item == expected && Calc.Abs(handX - itemX) < 0.001f && Calc.Abs(handY - itemY) < 0.001f;
        }
    }

    private static void Character()
    {
        Expedition g = Start();
        g.Begin(Expedition.Practice, 1, false);
        foreach (Enemy e in g.enemies) e.hp = 0;
        g.spawn = 60;
        g.collapse = 60;
        Pose idle = new Pose();
        g.Paint(idle);
        Step(g, 22);
        Pose breathing = new Pose();
        g.Paint(breathing);
        Verify(!idle.Matches(breathing) && g.walk == 0, "breathing without skating");
        bool sameBody = true, attached = true;
        for (int t = 0; t < 240; t++)
        {
            g.axisX = t < 60 ? 1 : t < 180 ? -1 : 0.65f;

            if (t == 201) g.hurt = 0.25f;
            Step(g, 1);
            if (t == 20 || t == 120) { g.tilt = t == 20 ? 0.38f : -2.8f; g.strike = 0.15f; }
            Pose first = null;
            for (int weapon = 0; weapon < 3; weapon++)
            {
                g.save.weapon = weapon;
                Pose next = new Pose();
                g.Paint(next);
                attached &= next.Holds(weapon);
                if (weapon == 0) first = next;
                else sameBody &= next.Matches(first);
            }
        }
        Verify(attached, "all three grips stay on the hand in both directions");
        Verify(sameBody, "shared animation across 720 weapon samples");
        g.px = 1436;
        g.axisX = 1;
        float atWall = g.walk;
        Step(g, 16);
        Verify(g.walk == atWall && g.strideWeight == 0, "do not run against wall");
        g.axisX = -1;
        Step(g, 12);
        float beforeDash = g.walk;
        Step(g, 4);
        Verify(g.walk != beforeDash, "stride tracks actual motion");
        Pose dodge = new Pose();
        g.Paint(dodge);
        g.PauseGame();
        Step(g, 120);
        Pose frozen = new Pose();
        g.Paint(frozen);
        Verify(dodge.Matches(frozen), "pause freezes whole body");
        g.Begin(Expedition.Mine, 1, false);
        PassThrough(g);
        Verify(g.walk == 0 && g.strideWeight == 0, "no stale motion after transition");
        g.py = 352;
        Step(g, 20);
        Pose tool = new Pose();
        g.Paint(tool);
        Verify(tool.Holds(3), "pick uses same hand socket");
    }


    private static void RailStartup()
    {
        foreach (int pad in new[] { 0, 58, 100 })
        {
            Expedition g = new Expedition();
            g.StartLoading(4);
            g.menuPad = g.MenuPadding(820 + pad * 2);
            Verify(g.menuPad == pad, "rail uses safe height");
            Sink.titleMask = 0;
            g.ReportLoad(5, 0.625f);
            for (int i = 0; i < 238; i++) { Step(g, 1); Draw(g); }
            Verify(Sink.titleMask == 63 && g.launching && g.loadShown == 5.625f / 7, "rail poses follow real work");
            g.save.simpleArt = true;
            g.save.largeText = true;
            g.save.reduceFlash = true;
            Sink.titleMask = 0;
            for (int i = 0; i < 5; i++) { g.save.language = i; Step(g, 16); Draw(g); }
            Verify(Sink.titleMask == 33, "simple art uses one pose with the logo");
            g.FinishLoading(false);
            Draw(g);
            float top = g.hotY[0];
            Verify(g.hitCount == 1 && top >= 704 && top + g.hotH[0] <= 820 + pad, "retry fits portrait height");
            Tap(g, 216, (int)top - 2);
            Verify(!g.retryLaunch, "retry ignores touch outside moved button");
            Tap(g, 216, (int)top + 60);
            Verify(g.retryLaunch, "retry hit area follows visible button");
            g.StartLoading(0);
            g.Init(new Journal { savedAt = 1, gold = 651 }, 11, 0);
            g.FinishLoading(true);
            g.Down(5, 216, 650);
            Verify(!g.launching && g.page == Expedition.Home && g.save.gold == 651 && g.elapsed == 0,
                "ready tap cannot begin a run on tall screens");
        }
    }

    private static void Startup()
    {
        Expedition g = new Expedition();
        g.StartLoading(2);
        Step(g, 90);
        Draw(g);
        Verify(g.launching && g.loadShown == 0 && g.hitCount == 0, "no progress from elapsed time");
        g.ReportLoad(1, 0.5f);
        Step(g, 80);
        Verify(g.loadShown == 1.5f / 7, "loading follows work completed");
        g.ReportLoad(0, 0.2f);
        Verify(g.loadTarget == 1.5f / 7, "progress cannot go backwards");
        Tap(g, 220, 665);
        Verify(g.launching && g.elapsed == 0, "no click through");
        g.FinishLoading(false);
        Draw(g);
        Verify(g.launchFailed && !g.retryLaunch && g.hitCount == 1, "retry presented");
        Tap(g, 15, 96);
        Verify(!g.retryLaunch, "retry only in button");
        Tap(g, 218, 733);
        Verify(g.retryLaunch, "explicit retry");
        g.StartLoading(1);
        Verify(!g.launchFailed && !g.retryLaunch && g.loadShown == 0, "clean restart");
        g.ReportLoad(6, 1);
        Step(g, 360);
        Verify(g.loadShown < 1 && g.launching, "only the host can declare ready");
        g.Init(new Journal(), 17, 1440);
        g.FinishLoading(true);
        Step(g, 120);
        Draw(g);
        g.SyncIdle(1800000000, 20000);
        Verify(!g.launching && g.page == Expedition.Home && g.save.gold == 0, "no automatic reward on startup");
        Tap(g, 65, 638);
        Tap(g, 213, 539);
        Tap(g, 216, 550);
        Tap(g, 39, 38);
        Tap(g, 392, 32);
        Tap(g, 315, 740);
        Verify(g.page == Expedition.Guide, "hints accessible from settings");
        for (int i = 0; i < 7; i++) Tap(g, 382, 659);
        Tap(g, 45, 659);
        Verify(g.page == Expedition.Guide && g.save.gold == 4320 && g.seed == 17, "browsing never rerolls rewards");
        g.Back();
        Verify(g.page == Expedition.Options, "back to settings");
        g = new Expedition();
        g.StartLoading(3);
        g.Init(new Journal { savedAt = 1 }, 27, 0);
        g.FinishLoading(true);
        g.Down(1, 218, 666);
        Verify(!g.launching && g.page == Expedition.Home && g.elapsed == 0, "skip never starts unintended run");
        Tap(g, 216, 666);
        Step(g, 4);
        Verify(g.intro > 0 && g.elapsed > 0, "arrival is non-blocking");
    }

    private static Expedition Boot(Journal data, int away = 0)
    {
        Expedition g = new Expedition();
        g.StartLoading(0);
        g.Init(data, 10021, away);
        g.save.savedAt = 1;
        g.FinishLoading(true);
        Step(g, 100);
        Arrive(g);
        Draw(g);
        return g;
    }

    private static Expedition FirstTrip()
    {
        Expedition g = Boot(new Journal());
        Tap(g, 365, 40);
        Step(g, 18);
        Draw(g);
        return g;
    }

    private static void StoryFlow()
    {
        Expedition g = Boot(new Journal());
        Verify(g.page == Expedition.Story && g.storyIndex == 0 && g.automatic, "story follows loading");
        int seed = g.seed, pulses = 0;
        for (int i = 0; i < 1080 && g.page == Expedition.Story; i++)
        {
            g.cue = 0;
            Step(g, 1);
            if (g.cue == 9) pulses++;
            if (i % 5 == 0) Draw(g);
            if (g.page == Expedition.Story && (g.elapsed > 0 || g.seed != seed || g.openingLesson))
                throw new Exception("simulation advanced behind story");
        }
        Verify(pulses == 3, "lantern signals exactly three times");
        Verify(g.openingLesson && g.page == Expedition.Field && g.elapsed == 0 && g.floor == 1, "autoplay leads to tutorial");
        g = Boot(new Journal());
        Tap(g, 58, 41);
        Step(g, 520);
        Verify(!g.automatic && g.storyIndex == 0, "manual reading does not time out");
        Tap(g, 213, 760);
        Verify(g.storyIndex == 1 && g.PreviousOpacity() == 1 && g.previousArt == 0, "art starts as preceding plate");
        Step(g, 13);
        Verify(g.PreviousOpacity() > 0 && g.PreviousOpacity() < 1, "art dissolves");
        Step(g, 17);
        Verify(g.PreviousOpacity() == 0, "no extra layer after blend");
        Tap(g, 48, 766);
        Verify(g.storyIndex == 0, "go back one story page");
        Step(g, 16);
        Tap(g, 222, 421);
        g = Boot(g.save, 600);
        Verify(g.page == Expedition.Story && g.storyIndex == 1 && g.save.gold == 0, "resume unfinished story without a reward");
        Tap(g, 222, 759);
        Verify(g.storyIndex == 2, "last story page");
        Step(g, 20);
        Tap(g, 217, 760);
        Verify(g.openingLesson && !g.stick && g.trainingRun, "final tap cannot start combat");
        g = Boot(g.save);
        Verify(g.openingLesson && g.page == Expedition.Field, "resume at the first drag");
        Tap(g, 217, 760);
        Verify(g.page == Expedition.Home && !g.save.prologuePending, "leaving the tutorial finishes the introduction");
        g = Boot(g.save);
        Verify(g.page == Expedition.Home, "returning players see the home screen");
        g.save.gold = 521;
        g.save.depth = g.floor = 12;
        g.changed = false;
        seed = g.seed;
        Tap(g, 394, 36);
        Tap(g, 116, 738);
        Verify(g.page == Expedition.Story && g.replay && g.storyIndex == 0, "replay from settings");
        Step(g, 1050);
        Verify(g.page == Expedition.Options && g.save.gold == 521 && g.seed == seed && g.floor == 12
            && !g.changed && g.save.introStep == 3, "replay cannot change progress, equipment or random rolls");
        Tap(g, 118, 737);
        Tap(g, 364, 40);
        Verify(g.page == Expedition.Options && !g.trainingRun, "close replay without starting combat");
    }

    private static void VerifyVeinMap()
    {
        Expedition g = Start();
        g.save.depth = 10;
        for (int i = 1; i <= 10; i++)
        {
            g.Begin(Expedition.Normal, i, false);
            Verify(g.FloorScene() == (i - 1) % 5, "stratum art repeats by depth");
        }
        g.Begin(Expedition.Normal, 1, false);
        g.safe = g.spawn = 99;
        Step(g, 42); Draw(g);
        g.Down(2, 371, 760); g.Drag(2, 295, 760);
        Verify(g.stick && g.axisX < -.9f, "a swipe on the map steers");
        g.Up(2);
        g.Down(2, 371, 760); g.CancelPointer(2); g.Up(2);
        Verify(!g.stick && g.page == Expedition.Field, "cancelled map tap");
        Tap(g, 371, 760);
        float t = g.boardTime;
        int seed = g.seed;
        Step(g, 60); Draw(g);
        Verify(g.page == Expedition.Pause && g.boardTime == t && g.seed == seed, "map freezes simulation");
        Verify(Array.IndexOf(g.actions, 891, 0, g.hitCount) >= 0, "chart has a pick area");
        Tap(g, 233, 313);
        Step(g, 25); Draw(g);
        Verify(Array.IndexOf(g.actions, 892, 0, g.hitCount) >= 0 && g.boardTime == t, "inspect a linked vein");
        Tap(g, 300, 740);
        Verify(g.page == Expedition.Field && g.boardTime == t, "pin returns to field without moving");
        Tap(g, 371, 760); Step(g, 25); Draw(g);
        g.Back();
        Verify(g.page == Expedition.Field, "device back closes only the map");
        int stage = 0;
        foreach (float health in new float[] { 1, .75f, .25f, 0 })
        {
            g.integrity[31] = health;
            Sink.veinMask = 0;
            Draw(g);
            Verify((Sink.veinMask & (1 << (stage * 5))) != 0, "mined vein native art " + stage);
            stage++;
        }
        g.Begin(Expedition.Hard, 5, false);
        g.safe = g.spawn = 99;
        Step(g, 45); Tap(g, 371, 760);
        Verify(g.page == Expedition.Pause, "hard mode survey");
        g.Back();
        g.EnterCave(2); Arrive(g); Step(g, 120); Draw(g);
        Verify(g.FloorScene() == 5 && Array.IndexOf(g.actions, 890, 0, g.hitCount) < 0, "treasury has independent ore");
    }

    private static void InterfaceMotion()
    {
        Expedition g = Start();
        Tap(g, 391, 33);
        Draw(g);
        float start = g.hotY[0];
        Step(g, 5);
        Draw(g);
        float mid = g.hotY[0];
        Step(g, 23);
        Draw(g);
        Verify(start > mid && mid > g.hotY[0] && g.hotY[0] == 6, "menu and touch target ease into position");
        g.Back();
        Tap(g, 207, 667);
        for (int i = 0; i < 42; i++) { Step(g, 1); Draw(g); }
        Verify(g.page == Expedition.Field && g.hitCount == 2 && g.actions[0] == 160 && g.actions[1] == 890, "pause and vein map before portal");
        g.trainingRun = true;
        for (int t = 0; t < 2170 && g.page == Expedition.Field; t++) { FollowSeam(g); Step(g, 1); }
        Verify(g.page == Expedition.Choice, "broken veins lead to cards");
        for (int i = 0; i < 70; i++) { Step(g, 1); Draw(g); }
        Verify(g.hitCount == 3 && g.hotY[0] == 158 && g.hotY[2] == 482 && g.hotH[2] == 146, "staggered cards and hit zones settle together");
        int id = g.cards[1];
        Tap(g, 215, 425);
        for (int i = 0; i < 54; i++) { Step(g, 1); Draw(g); }
        Verify(g.abilities[id] == 1, "one grant during the flight from card to character");
        g.Finish(true);
        int earned = g.save.gold, seed = g.seed;
        for (int i = 0; i < 68; i++) { Step(g, 1); Draw(g); }
        Verify(g.save.gold == earned && g.save.keys == 1 && g.seed == seed, "counting rewards is purely cosmetic");
    }

    private static void FirstLaunch()
    {
        Expedition g = FirstTrip();
        Verify(g.page == Expedition.Field && g.floor == 1 && g.openingLesson && g.hitCount == 1, "fresh save goes to B1");
        g.Down(2, 87, 540);
        g.Drag(2, 88, 541);
        Step(g, 900);
        Verify(g.openingLesson && g.hp == g.maximum && g.elapsed == 0, "hold until intentional movement");
        g.PauseGame();
        Verify(!g.stick && g.openingLesson, "app suspension clears the pointer");
        g.Down(4, 90, 540);
        g.Drag(4, 145, 540);
        Step(g, 6);
        g.Up(4);
        Verify(!g.openingLesson && g.px > 216 && g.elapsed > 0 && g.trainingRun, "first drag starts combat");
        g.hp = 1;
        for (int t = 0; t < 7200 && g.page != Expedition.Result; t++)
        {
            FollowSeam(g);
            Step(g, 1);
            if (g.page == Expedition.Choice) g.Pick(0);
        }
        Verify(g.success && g.save.depth == 2 && g.save.keys == 1, "finish the tutorial even at minimum health");
        Tap(g, 216, 679);
        Verify(g.floor == 2 && !g.trainingRun && !g.openingLesson, "protection ends after the first floor");
        g = FirstTrip();
        Tap(g, 212, 755);
        Verify(g.page == Expedition.Home && !g.trainingRun && g.save.gold == 0 && g.save.keys == 0, "skip to home without rewards");
        Tap(g, 216, 666);
        Verify(!g.openingLesson && !g.trainingRun, "manual run is unaffected");
        g = FirstTrip();
        g.Back();
        Verify(g.page == Expedition.Home && !g.openingLesson, "system back skips the lesson");
    }

    private static bool Heard(Expedition g, int id)
    {
        for (int i = 0; i < g.soundCount; i++) if (g.soundQueue[i] == id) return true;
        return false;
    }

    private static void SoundEvents()
    {
        Expedition g = Start();
        int seed = g.seed;
        g.Sound(3); g.Sound(3); g.Sound(11);
        Verify(g.soundCount == 2 && Heard(g, 3) && Heard(g, 11) && g.seed == seed, "SFX coalesce without changing RNG");
        g.ClearSounds();
        Verify(g.soundCount == 0 && g.cue == 0, "drain clears SFX");
        g.save.sound = false;
        g.Sound(8);
        Verify(g.soundCount == 0, "mute prevents sound");
        for (int w = 0; w < 3; w++)
        {
            g = Start();
            g.save.weapon = w;
            g.Begin(Expedition.Normal, 1, false);
            Verify(Heard(g, 33), "descent sound");
            g.ClearSounds();
            foreach (Enemy e in g.enemies) e.hp = 0;
            Enemy a = g.enemies[0];
            a.hp = a.maxHp = 1000; a.x = g.px + 40; a.y = g.py; a.speed = 0;
            Step(g, 1);
            Verify(Heard(g, w == 0 ? 1 : w == 1 ? 2 : 8), "weapon specific SFX");
            Step(g, 10);
            Verify(Heard(g, 10) || Heard(g, 34), "independent impact SFX");
            g.ClearSounds(); g.Down(3, 365, 763); g.Up(3);
            Verify(!Heard(g, 7), "old dodge hotspot silent");
            g.ClearSounds(); g.EnterCave(1);
            Verify(Heard(g, 18), "cave entry sound");
            PassThrough(g);
            g.ClearSounds(); g.px = g.veinsX[0]; g.py = g.veinsY[0];
            Step(g, 80);
            Verify(Heard(g, 24) && Heard(g, 13), "mining strike plus collection");
            g.ClearSounds(); g.LeaveCave();
            Verify(Heard(g, 19), "leave cave");
            PassThrough(g);
            g.ClearSounds(); g.Finish(true);
            Verify(Heard(g, 16), "finish sound");
        }
        g = Start(); g.save.gold = 1000; g.save.books = 3; g.save.copies[g.selected] = 5;
        g.Enhance(); g.Fuse();
        Verify(Heard(g, 5) && Heard(g, 6), "upgrade and merge distinct");
    }

    private sealed class MeterProbe : IRelicInk
    {
        public int hpBars = 0, weaponBars = 0;
        public float hpX, hpY, hpW, weaponX, weaponY, weaponW;
        public int hpColor;
        public void ClipY(float top, float bottom) { }
        public void Quad(float sx, float sy, float sw, float sh, float x, float y,
            float w, float h, float radians, int rgb, float opacity)
        {
            if (sx != 1542 || sy != 6 || radians != 0) return;
            if (rgb == 0x38df91 || rgb == 0xff535b)
            {
                hpBars++; hpX = x; hpY = y; hpW = w; hpColor = rgb;
            }
            if (rgb == 0xffd065)
            {
                weaponBars++; weaponX = x; weaponY = y; weaponW = w;
            }
        }
    }

    private static bool Near(float a, float b) { return Calc.Abs(a - b) < 0.001f; }

    private static void HeroMeters()
    {
        Expedition g = Start();
        g.Begin(Expedition.Practice, 1, false);
        g.save.shake = false;
        g.hp = g.maximum * 0.5f;
        g.reloadDuration = 0.8f; g.reload = 0.4f;
        MeterProbe p = new MeterProbe(); g.Paint(p);
        Verify(p.hpBars == 1 && p.weaponBars == 1 && Near(p.hpW, 22) && Near(p.weaponW, 22),
            "one small HP bar and one half-filled cooldown");
        Verify(Near(p.hpX, g.px - 11) && Near(p.hpY, g.ScreenY(g.py) - 51 * g.zoom + 3.5f) &&
            Near(p.weaponX, p.hpX) && Near(p.weaponY, g.ScreenY(g.py) - 51 * g.zoom + 11.25f), "bars stacked above head");
        g.px = 34; g.py = 149; g.hp = g.maximum * .2f; g.reload = -1;
        p = new MeterProbe(); g.Paint(p);
        Verify(p.hpColor == 0xff535b && Near(p.hpW, 8.8f) && Near(p.weaponW, 44), "low HP and ready weapon");
        Verify(p.hpY > 92 && p.hpX - p.hpW / 2 > 0 && Near(p.weaponX, g.ScreenX(g.px)), "top corner remains visible");
        g.save.shake = true; g.quake = 9; g.boardTime = .023f;
        p = new MeterProbe(); g.Paint(p);
        Verify(Near(p.weaponX, g.ScreenX(g.px) + g.zoom * g.quake * Calc.Cos(g.boardTime * 103)) &&
            Near(p.hpY, g.ScreenY(g.py) - 51 * g.zoom + 3.5f + g.zoom * g.quake * Calc.Sin(g.boardTime * 147) * .73f), "meters follow world-space shake");
        g.save.shake = false;
        for (int w = 0; w < 3; w++)
        {
            g = Start(); g.save.weapon = w; g.Begin(Expedition.Practice, 1, false);
            g.abilities[7] = 2;
            foreach (Enemy e in g.enemies) e.hp = 0;
            Enemy a = g.enemies[0]; a.hp = a.maxHp = 10000; a.x = g.px + 40; a.y = g.py; a.speed = 0;
            Step(g, 1);
            float expected = (w == 0 ? .43f : w == 1 ? .36f : .72f) / 1.36f;
            Verify(Near(g.reloadDuration, expected) && Near(g.reload, expected), "actual attack interval for weapon " + w);
            p = new MeterProbe(); g.Paint(p);
            Verify(p.weaponBars == 0, "cooldown starts empty");
            g.reload = g.reloadDuration * .25f;
            p = new MeterProbe(); g.Paint(p);
            Verify(p.weaponBars == 1 && Near(p.weaponW, 33), "cooldown refills to 75%");
        }
        g.Begin(Expedition.Mine, 1, false);
        PassThrough(g);
        p = new MeterProbe(); g.Paint(p);
        Verify(p.hpBars == 1 && p.weaponBars == 0, "mining-only mode has no weapon cooldown");
        g.PauseGame(); p = new MeterProbe(); g.Paint(p);
        Verify(p.hpBars == 0 && p.weaponBars == 0, "modal hides combat meters");
    }

    private static void IdleRewards()
    {
        const long stamp = 1800000000;
        Expedition g = Start();
        g.SyncIdle(stamp, 20833);
        Verify(g.save.energy == 30 && g.save.quickUsed == 0, "daily allowance");
        Tap(g, 65, 638);
        g.SyncIdle(stamp + 299, 20833);
        Tap(g, 216, 537);
        Verify(g.save.gold == 0 && g.idleMinutes == 4 && g.idleView == 0, "five minute minimum");
        g.SyncIdle(stamp + 300, 20833);
        Tap(g, 216, 537);
        Verify(g.save.gold == 15 && g.idleView == 3 && g.idleMinutes == 0, "claim only once");
        Tap(g, 210, 550);
        Tap(g, 215, 536);
        Verify(g.save.gold == 15, "no double claim");
        g.SyncIdle(stamp + 3911, 20833);
        Tap(g, 216, 690);
        Tap(g, 116, 550);
        Verify(g.save.energy == 30 && g.save.quickUsed == 0, "confirmation canceled");
        int seed = g.seed;
        for (int i = 1; i <= 2; i++)
        {
            Tap(g, 214, 690);
            Tap(g, 266, 548);
            Verify(g.save.energy == 30 - i * 15 && g.save.quickUsed == i && g.save.gold == 15 + i * 360, "15 energy per quick reward");
            Tap(g, 214, 554);
        }
        g.save.savedAt = stamp + 3911;
        Expedition resumed = new Expedition();
        resumed.Init(g.save, 10021, 0);
        resumed.SyncIdle(stamp + 3920, 20833);
        g = resumed;
        Verify(g.page == Expedition.Home && g.idleMinutes == 60 && g.save.energy == 0 && g.save.quickUsed == 2, "reload and quick do not reset pending rewards");
        Tap(g, 65, 638);
        Tap(g, 207, 698);
        Tap(g, 260, 545);
        g.idlePaused = true;
        Step(g, 600);
        Verify(g.idleView == 2 && g.save.quickUsed == 2, "background time does not qualify");
        g.idlePaused = false;
        Step(g, 240);
        Tap(g, 211, 757);
        Verify(g.idleView == 0 && g.save.quickUsed == 2 && g.save.gold == 735, "ad cancellation no charge or payout");
        for (int i = 3; i <= 4; i++)
        {
            Tap(g, 210, 689);
            Tap(g, 258, 552);
            Step(g, 478);
            Draw(g);
            Verify(g.idleView == 2 && g.save.quickUsed == i - 1, "one full ad required");
            Step(g, 5);
            Verify(g.idleView == 3 && g.save.quickUsed == i && g.save.energy == 0 && g.save.gold == 15 + 360 * i, "one viewing one reward");
            Tap(g, 205, 550);
        }
        Tap(g, 212, 685);
        Verify(g.idleView == 0 && g.save.quickUsed == 4 && g.seed == seed && g.save.stock[1] == 8 && g.save.copies[0] == 0, "four per day and no game RNG");
        g.SyncIdle(stamp + 4500, 20834);
        Verify(g.save.quickUsed == 0 && g.save.energy == 30 && g.idleMinutes == 70, "JST reset preserves idle stash");
        g.SyncIdle(stamp + 3911, 20833);
        Verify(g.save.quickDay == 20834, "clock rollback cannot refill");
        g.SyncIdle(stamp + 4501, 20834);
        Tap(g, 219, 682);
        g.save.energy = 14;
        Tap(g, 261, 550);
        Verify(g.idleView == 1 && g.save.energy == 14 && g.save.quickUsed == 0, "insufficient energy");
        g.Back();
        g.save.quickUsed = 2;
        Tap(g, 216, 687);
        Tap(g, 262, 551);
        g.SyncIdle(stamp + 90500, 20835);
        Step(g, 510);
        Verify(g.idleView == 0 && g.save.quickUsed == 0 && g.save.energy == 30 && g.save.gold == 1455, "midnight during ad cancels stale entitlement");
        g.Back();
        g.save.depth = 7; g.floor = 3;
        Draw(g);
        g.Down(11, 216, 566); g.Drag(11, 132, 569); g.Drag(11, 60, 567); g.Up(11);
        Verify(g.floor == 4 && g.page == Expedition.Home, "swipe once per gesture");
        g.Down(12, 220, 565); g.Drag(12, 280, 565); g.Up(12);
        Verify(g.floor == 3, "reverse swipe");
        Tap(g, 386, 250);
        Tap(g, 217, 766);
        Verify(g.page == Expedition.Home, "shortcut hints return home");
    }

    private static void GearAndTouch()
    {
        Expedition g = Start();
        g.save.gold = 500;
        g.save.books = 3;
        g.save.copies[1] = 1;
        Step(g, 60);
        Draw(g);
        g.Down(1, 47, 760);
        Step(g, 120);
        Draw(g);
        g.Down(2, 390, 760);
        g.Up(2);
        Verify(g.page == Expedition.Home, "hold and unrelated release keep menu open");
        g.Drag(1, 185, 600);
        g.Up(1);
        Verify(g.page == Expedition.Home, "slide clear cancels menu tap");
        g.Down(1, 47, 760);
        g.CancelPointer(1);
        g.Up(1);
        Verify(g.page == Expedition.Home, "canceled touch cannot commit");
        Tap(g, 47, 760);
        Verify(g.page == Expedition.Gear && !g.gearDetail, "released navigation opens rack");
        Tap(g, 370, 442);
        Tap(g, 60, 530);
        Verify(g.gearFilter == 2 && g.gearDetail && g.selected == 3, "armor filter remaps first tile");
        g.Back();
        Verify(!g.gearDetail && g.gearFilter == 2 && g.page == Expedition.Gear, "back keeps inventory filter");
        Tap(g, 275, 442);
        Tap(g, 164, 530);
        Verify(g.gearFilter == 1 && g.selected == 1 && g.save.weapon == 0, "preview leaves active gear unchanged");
        Step(g, 30);
        Draw(g);
        g.Down(7, 112, 619);
        Step(g, 60);
        Draw(g);
        Verify(g.save.gold == 500 && g.save.books == 3, "no spending while held");
        g.Up(7);
        g.Up(7);
        g.Down(8, 112, 619);
        g.Up(8);
        Verify(g.save.gold == 400 && g.save.books == 2 && g.save.levels[1] == 1, "one debit per press");
        Tap(g, 316, 618);
        Tap(g, 316, 618);
        Verify(g.save.copies[1] == 0 && g.save.ranks[1] == 1 && g.Attack() == 100, "fuse only with enough material");
        Tap(g, 314, 680);
        Verify(g.save.weapon == 1 && g.Attack() == 107, "equipment stats applied on confirmation");
        Tap(g, 376, 117);
        Verify(g.gearDetail && g.selected == 3, "equipped armor quick inspect");
        Tap(g, 216, 770);
        Verify(g.page == Expedition.Home, "home from gear detail");
    }

    private static void ShopAndProfile()
    {
        Expedition g = Start();
        g.save.stock[0] = 1;
        g.save.gems = 80;
        g.specimen = 18;
        Tap(g, 395, 40);
        Tap(g, 213, 353);
        Verify(g.page == Expedition.Profile, "profile in settings");
        Tap(g, 156, 576);
        g.Back();
        Verify(g.page == Expedition.Options && g.save.portrait == 0, "back drops draft");
        Tap(g, 214, 352);
        Tap(g, 156, 576);
        Tap(g, 216, 721);
        Verify(g.page == Expedition.Options && g.save.portrait == 5 && g.changed, "save icon");
        Tap(g, 155, 440);
        Tap(g, 216, 778);
        g.Back();
        Verify(g.page == Expedition.Records, "catalog from records");
        Tap(g, 39, 40);
        Step(g, 15);
        Tap(g, 39, 40);
        Tap(g, 39, 39);
        Verify(g.page == Expedition.Home, "repeated back tap cannot open the profile underneath");
        Step(g, 15);
        Tap(g, 39, 39);
        Verify(g.page == Expedition.Profile, "home profile shortcut");
        Tap(g, 39, 40);
        Verify(g.page == Expedition.Home, "shortcut return");
        Tap(g, 388, 765);
        Verify(g.page == Expedition.Shop && g.specimen == 0, "merchant only selects sellable ore");
        Tap(g, 330, 590);
        Draw(g);
        Verify(g.hitCount == 3 && g.actions[0] == 896 && g.save.gems == 80, "only confirmation controls active");
        Tap(g, 318, 641);
        Verify(g.save.stock[0] == 1, "modal blocks sale");
        Draw(g);
        Verify(g.page == Expedition.Shop && g.hitCount > 3 && g.save.keys == 0 && g.save.gems == 80, "outside tap cancels order");
        Tap(g, 337, 590);
        Tap(g, 295, 516);
        Verify(g.save.gems == 0 && g.save.keys == 1, "spend exactly 80 diamonds");
        Tap(g, 338, 590);
        Tap(g, 294, 517);
        Verify(g.save.gems == 0 && g.save.keys == 1, "cannot overdraw");
        Tap(g, 312, 170);
        Tap(g, 59, 340);
        Tap(g, 309, 641);
        Tap(g, 309, 641);
        Verify(g.save.gold == 1000 && g.save.stock[0] == 0, "buyback once");
        Tap(g, 39, 766);
        Verify(g.page == Expedition.Gear, "shop to armory");
        Tap(g, 390, 764);
        Verify(g.page == Expedition.Shop, "armory to shop");
        Tap(g, 215, 765);
        Verify(g.page == Expedition.Home, "return via center");
    }

    private static void ScrollInventory()
    {
        Expedition g = Start();
        g.save.copies[0] = 42; // 50 items, 10 rows. The five armor pieces are the final row.
        Tap(g, 45, 764);
        Step(g, 35); Draw(g);
        Verify(g.rackCount == 15 && g.rackLimit == 7 * 84, "five columns and three full rows");
        int seed = g.seed;
        g.ClearSounds();
        g.Down(11, 212, 644);
        Step(g, 3);
        g.Drag(11, 212, 560);
        Draw(g);
        Verify(g.rackScroll == 84 && !g.gearDetail && g.contact == -1, "finger moves one row and cancels the tap");
        g.Down(12, 380, 765); g.Up(12);
        Verify(g.page == Expedition.Gear, "second finger cannot change tabs mid-scroll");
        g.Up(11); Step(g, 5); Draw(g);
        Verify(g.rackScroll > 84 && g.rackScroll < 588 && g.soundCount == 0, "silent flick continues after release");
        float y = g.rackScroll;
        g.Down(12, 212, 543); g.Up(12); Step(g, 32);
        Verify(g.rackScroll == y && !g.gearDetail, "touch moving grid to brake");
        g.Down(12, 212, 540); g.Drag(12, 212, 582); g.CancelPointer(12); g.Up(12); Step(g, 32);
        Verify(Near(g.rackScroll, y - 42) && !g.gearDetail, "cancel pointer stops momentum and selection");
        y = g.rackScroll;
        g.Down(9, 89, 558); g.Drag(9, 89, 487); Step(g, 10); g.Up(9); Step(g, 30);
        Verify(Near(g.rackScroll, y + 71), "drag from a gap and hold to avoid a flick");
        g.ScrollRack(212, 301, 300);
        Verify(Near(g.rackScroll, y + 71), "wheel outside list leaves inventory alone");
        g.ScrollRack(88, 581, 10000); Draw(g);
        Verify(g.rackScroll == 588 && g.rackItems[14] == 7, "wheel stops at the feet slot");
        g.Down(5, 376, 666); g.Drag(5, 374, 663); g.Up(5);
        Verify(g.gearDetail && g.selected == 7, "tap after a small finger movement selects the correct item");
        g.ScrollRack(212, 620, -5000);
        g.Back(); Step(g, 36); Draw(g);
        Verify(g.rackScroll == 588 && g.rackItems[14] == 7, "details preserve the position");
        Tap(g, 64, 433); g.Back(); Step(g, 36); Draw(g);
        Verify(g.rackScroll == 588, "rarity guide preserves the position");
        g.Down(2, 130, 654); g.Drag(2, 130, 735); g.Up(2);
        Step(g, 70); Draw(g);
        Verify(g.page == Expedition.Gear && !g.gearDetail && g.rackScroll < 507, "drag onto tab area never activates it");
        Tap(g, 373, 433); Step(g, 34); Draw(g);
        Verify(g.gearFilter == 2 && g.rackScroll == 0 && g.rackLimit == 0 && g.rackCount == 5, "filter starts at top");
        g.Down(8, 48, 500); g.Drag(8, 48, 466); g.Up(8);
        Verify(!g.gearDetail && g.rackScroll == 0, "short list still rejects a vertical swipe as a tap");
        Tap(g, 184, 433); Step(g, 34); Draw(g);
        Verify(g.gearFilter == 0 && g.seed == seed && g.save.copies[0] == 42, "scrolling never mutates inventory or random state");
        g.menuPad = g.MenuPadding(935);
        Draw(g);
        Verify(g.rackCount == 20 && g.rackLimit == 504, "four rows on phone portrait");
        g.menuPad = g.MenuPadding(1020);
        Draw(g);
        Verify(g.rackCount == 25 && g.rackLimit == 420, "five rows at max height");
        g.ScrollRack(170, 550, 33);
        Draw(g);
        int visible = 0;
        for (int i = 0; i < g.hitCount; i++)
            if (g.actions[i] >= 500 && g.actions[i] < 530)
            {
                visible++;
                Verify(g.hotY[i] >= 376 && g.hotY[i] + g.hotH[i] <= 796, "partial row hit areas stay inside the list");
            }
        Verify(visible == 30 && g.hitCount < g.actions.Length, "tall viewport with partial rows at both ends");
        g.ScrollRack(130, 620, 5000);
        g.save.copies[0] = 8;
        Draw(g);
        Verify(g.rackScroll == 0 && g.rackCount == 16, "shrinking content clamps offset");
        g.save.ranks[7] = 7;
        g.save.ranks[3] = 6;
        g.save.spares = new int[] { 1, 6, 2 };
        Draw(g);
        Verify(g.rackItems[0] == 7 && g.rackItems[1] == 1 && g.rackCopies[1] == 0 && g.rackItems[2] == 3,
            "LR boots lead the SSR+3 spare bow and matching helm, ahead of all N weapons");
    }

    private static void WeaponCopies()
    {
        Expedition g = Start();
        g.save.spares = null;
        Verify(g.save.Valid() && g.save.spares.Length == 0, "legacy journal");
        g.save.ranks = new int[] { 2, 1, 4, 0, 7, 3, 1, 5, 0, 0, 0, 0 };
        g.save.levels[0] = 3;
        g.save.copies[0] = 2;
        g.save.copies[1] = 1;
        g.save.gold = 1000;
        g.save.books = 10;
        Tap(g, 39, 762);
        Draw(g);
        int[] order = new int[] { 4, 7, 2, 5, 0, 1, 6, 0, 0, 1, 3 };
        Verify(g.rackCount == order.Length && g.rackLimit == 0, "eleven items fit in three compact rows");
        for (int i = 0; i < order.Length; i++) Verify(g.rackItems[i] == order[i], "rarity before slot " + i);
        Step(g, 30);
        Draw(g);
        g.Down(8, 212, 510);
        g.Drag(8, 80, 510);
        g.Up(8);
        Verify(g.rackScroll == 0 && !g.gearDetail, "horizontal drag neither pages nor opens an item");
        Tap(g, 63, 433);
        Draw(g);
        g.Back();
        Verify(g.page == Expedition.Gear && g.rackScroll == 0, "rarity guide back");
        Tap(g, 368, 434);
        Draw(g);
        int[] armor = new int[] { 4, 7, 5, 6, 3 };
        Verify(g.rackCount == armor.Length, "armor filter excludes weapons and copies");
        for (int i = 0; i < armor.Length; i++) Verify(g.rackItems[i] == armor[i], "armor rarity order " + i);
        Tap(g, 273, 434);
        Draw(g);
        Verify(g.rackScroll == 0 && g.rackCount == 6, "weapons filter");
        Verify(g.rackItems[0] == 2 && g.rackItems[1] == 0 && g.rackItems[2] == 1, "weapons keep descending rarity");
        int attack = g.Attack();
        Tap(g, 294, 501);
        Tap(g, 111, 616);
        Verify(g.save.levels[0] == 3 && g.save.copies[0] == 1 && g.save.spares[2] == 1 && g.Attack() == attack,
            "individual enhancement");
        Tap(g, 307, 616);
        Verify(g.save.ranks[0] == 2 && g.save.copies[0] == 0 && g.save.spares[1] == 1, "separate fusion");
        Tap(g, 309, 680);
        Verify(g.save.ranks[0] == 1 && g.save.levels[0] == 1 && g.save.spares[1] == 2 &&
            g.save.spares[2] == 3 && g.Attack() == attack - 14, "same weapon swap");
        Verify(g.save.Valid(), "valid after swapping");
        g.Back();
        Draw(g);
        Tap(g, 165, 508);
        Tap(g, 309, 680);
        Verify(g.Attack() == attack && g.save.spares[2] == 1, "switch back to original");
        g = Start();
        g.save.copies[0] = 1;
        Tap(g, 40, 765);
        Tap(g, 162, 507);
        Tap(g, 313, 615);
        Verify(g.save.ranks[0] == 0 && g.save.copies[0] == 1 && g.save.spares.Length == 0, "cannot consume self or equipped");
        g.Back();
        g.save.spares = new int[] { 0, 1, 0, 0, 1, 3, 0, 1, 4 };
        Tap(g, 165, 509);
        Tap(g, 308, 617);
        Verify(g.save.spares.Length == 6 && g.save.spares[1] == 2 && g.save.spares[2] == 3 &&
            g.save.spares[5] == 4, "merge recalculates selected index when an earlier spare was spent");
        g.Back();
        Tap(g, 165, 509);
        Tap(g, 309, 617);
        Verify(g.save.spares.Length == 6 && g.save.spares[4] == 1 && g.save.spares[5] == 4, "never consume leveled items");
        g.Back();
        g.save.copies[1] = 1000000;
        Step(g, 30);
        Draw(g);
        Verify(g.rackLimit > 16000000 && g.rackCount == 15, "only visible cells of a million-copy stack");
        g.Down(8, 422, 471);
        g.Drag(8, 422, 742);
        g.Up(8);
        Draw(g);
        Verify(!g.gearDetail && g.rackScroll == g.rackLimit && g.rackItems[g.rackCount - 1] == 7, "jump to final row");
        g.save.copies[1] = 0;
        Draw(g);
        Verify(g.rackScroll == 0 && g.rackCount == 11, "clamp after fusion");
        g.save.spares = new int[] { 0, 2 };
        Verify(!g.save.Valid(), "truncated spare data rejected");
        g.save.spares = new int[] { 3, 2, 0 };
        Verify(!g.save.Valid(), "nonweapon spare rejected");
    }

    private static void HomeControls()
    {
        Expedition g = Start();
        g.save.depth = 23;
        g.floor = 3;
        Step(g, 45); Draw(g);
        g.Down(1, 216, 552); g.Drag(1, 142, 553);
        Verify(g.floor == 3, "horizontal drag previews without advancing");
        g.CancelPointer(1); g.Up(1);
        Verify(g.floor == 3, "interrupted swipe cannot advance");
        g.Down(2, 216, 552); g.Drag(2, 142, 553); g.Drag(2, 213, 552); g.Up(2);
        Verify(g.floor == 3, "reversing the swipe cancels it");
        g.Down(3, 216, 552); g.Drag(3, 171, 553); g.Up(3);
        Verify(g.floor == 4, "release advances once");
        Tap(g, 344, 91);
        Verify(g.floor == 23 && g.page == Expedition.Home && g.ride == 0, "jump to deepest without departing");
        Tap(g, 384, 422); Tap(g, 391, 37);
        Verify(g.page == Expedition.Home, "close direct escort shortcut to home");
        Tap(g, 48, 422); Tap(g, 215, 766); Tap(g, 40, 37);
        Verify(g.page == Expedition.Camp, "escort opened from camp returns to camp");
        g.Back();
        Tap(g, 47, 365); Tap(g, 300, 108); Tap(g, 93, 667);
        Verify(g.page == Expedition.Trials && g.weekView, "trial from weekly missions");
        Tap(g, 4, 330);
        Verify(g.page == Expedition.Missions && g.weekView, "side margin preserves weekly selection");
        g.Back();
        Tap(g, 393, 34); Tap(g, 312, 603); Tap(g, 220, 713);
        Verify(g.preferenceView == 6, "open reset prompt");
        Tap(g, -16, 357);
        Verify(g.page == Expedition.Options && g.preferenceView == 3 && g.storageRequest == 0, "outer gutter cancels one layer");
        Tap(g, 393, 40);
        Verify(g.page == Expedition.Options && g.preferenceView == 0, "X returns to preferences");
        Tap(g, 40, 40);
        Verify(g.page == Expedition.Home && g.floor == 23, "arrow preserves selected floor");
    }

    private static void NavigationAndDismissal()
    {
        int[] tabs = { Expedition.Gear, Expedition.Workshop, Expedition.Home, Expedition.Modes, Expedition.Shop };
        for (int start = 0; start < tabs.Length; start++)
        {
            for (int end = 0; end < tabs.Length; end++)
            {
                Expedition model = Start();
                Tap(model, 44 + 86 * start, 772);
                Verify(model.page == tabs[start], "enter tab " + start);
                Tap(model, 44 + 86 * end, 772);
                Verify(model.page == tabs[end], "tab " + start + " to " + end);
            }
        }

        Expedition g = Start();
        Tap(g, 130, 761);
        Tap(g, 360, 38);
        Verify(g.page == Expedition.Collection, "catalog moved to workshop header");
        Tap(g, 41, 40);
        Verify(g.page == Expedition.Workshop, "catalog back to workshop");
        Tap(g, 389, 760);
        g.save.gems = 100;
        Tap(g, 331, 590);
        Tap(g, 218, 341);
        Draw(g);
        Verify(g.hitCount == 3 && g.actions[0] == 896, "inside confirmation stays open");
        Step(g, 20);
        g.Down(2, 51, 770);
        g.Drag(2, 95, 770);
        g.Up(2);
        Draw(g);
        Verify(g.hitCount == 3 && g.actions[0] == 896, "dragging on the backdrop cannot dismiss");
        g.Down(3, 50, 770);
        g.CancelPointer(3);
        g.Up(3);
        Draw(g);
        Verify(g.hitCount == 3 && g.actions[0] == 896, "interrupted backdrop gesture cannot dismiss");
        Tap(g, 45, 770);
        Draw(g);
        Verify(g.page == Expedition.Shop && g.hitCount > 3 && g.save.gems == 100 && g.save.keys == 0,
            "tap over a dimmed tab cancels without navigating");
        Tap(g, 44, 768);
        Verify(g.page == Expedition.Shop, "double tap on the backdrop never hits the tab below");
        Step(g, 15);
        Tap(g, 44, 768);
        Tap(g, 164, 511);
        Verify(g.gearDetail, "open detail");
        Tap(g, 216, 204);
        Verify(!g.gearDetail && g.page == Expedition.Gear && g.save.weapon == 0, "dismiss without equipping");
        Tap(g, 63, 433);
        Tap(g, 212, 170);
        Tap(g, 166, 510);
        Verify(g.gearDetail && g.selected == 1, "close rarity guide via background");
        Tap(g, 216, 770);
        g.SyncIdle(1800000000, 20833);
        Tap(g, 65, 638);
        Tap(g, 213, 693);
        Tap(g, 212, 690);
        Verify(g.page == Expedition.Offline && g.idleView == 0 && g.save.energy == 30 && g.save.quickUsed == 0,
            "dismiss quick claim without spending or reopening");
        g.SyncIdle(1800000320, 20833);
        Tap(g, 216, 534);
        int paid = g.save.gold;
        Tap(g, 205, 95);
        Verify(g.idleView == 0 && g.save.gold == paid && paid > 0, "dismiss receipt without changing reward");
        Tap(g, 38, 41);
        Tap(g, 300, 770);
        Tap(g, 218, 203);
        PassThrough(g);
        Tap(g, 391, 40);
        Tap(g, 220, 682);
        Verify(g.page == Expedition.Retreat, "open return confirmation");
        float elapsed = g.elapsed;
        Tap(g, 218, 75);
        Step(g, 60);
        Verify(g.page == Expedition.Pause && g.elapsed == elapsed, "dismiss return leaves game paused");
    }

    private static void HomeLayout()
    {
        Expedition g = Start();
        g.floor = 2;
        g.save.depth = 7;
        g.menuPad = g.MenuPadding(980);
        Verify(g.menuPad == 80, "tall home extends around original center");
        Tap(g, 336, 596);
        Verify(g.floor == 5 && g.page == Expedition.Home, "select boss without starting run");
        Tap(g, 397, 596);
        Verify(g.floor == 6, "advance to next group");
        Tap(g, 216, 596);
        Verify(g.floor == 6 && g.toast > 0, "locked route does not select or spend");
        Tap(g, 156, 596);
        Verify(g.floor == 7 && g.toast == 0, "select unlocked floor clears warning");
        Step(g, 20); Draw(g);
        g.Down(7, 96, 596); g.Drag(7, 130, 480); g.Up(7);
        Verify(g.floor == 7 && g.page == Expedition.Home, "vertical drag cancels floor selection");
        g.Down(8, 96, 596); g.CancelPointer(8); g.Up(8);
        Verify(g.floor == 7, "cancel never selects a floor");
        g.Down(9, 96, 596); g.Down(10, 216, 720); g.Up(10); g.Up(9);
        Verify(g.floor == 6 && g.page == Expedition.Home, "second touch cannot launch during floor selection");
        Tap(g, 35, 596);
        Verify(g.floor == 5, "return to preceding group");
        Tap(g, 215, 720);
        Verify(g.page == Expedition.Field && g.floor == 5 && g.MenuPadding(980) == 0, "run opens selected floor with original combat layout");
        g = Start();
        g.menuPad = g.MenuPadding(1060);
        Verify(g.menuPad == 100, "cap extra room");
        Tap(g, 120, -48);
        Verify(g.page == Expedition.Offline && g.MenuPadding(1060) == 0, "energy opens idle from upper safe region");
        g.Back();
        Tap(g, 387, 895);
        Verify(g.page == Expedition.Shop, "extended bottom tab responds at foot of screen");
        Tap(g, 216, 880);
        Verify(g.page == Expedition.Home, "tabs stay aligned on tall screens");
        Tap(g, 399, -57);
        Verify(g.page == Expedition.Options, "settings accessible at top edge");
    }

    private static void Preferences()
    {
        Journal legacy = new Journal { sound = false, musicMuted = true, shake = false };
        legacy.language = -1;
        legacy.sensitivity = 3;
        legacy.effectsLevel = 0;
        legacy.musicLevel = 101;
        Verify(legacy.Valid() && legacy.language == 0 && legacy.sensitivity == 1 && legacy.effectsLevel == 100 &&
            legacy.musicLevel == 100 && !legacy.sound && legacy.musicMuted && !legacy.shake, "legacy switches and defaults");

        Expedition g = Start();
        Tap(g, 390, 37);
        Tap(g, 155, 130);
        Tap(g, 92, 206);
        Verify(g.save.musicLevel == 50 && g.save.effectsLevel == 20 &&
            Math.Abs(g.MusicVolume() - .13f) < .001f && Math.Abs(g.EffectsVolume() - .2f) < .001f, "two independent levels");
        Tap(g, 50, 130);
        Verify(g.save.musicMuted && g.MusicVolume() == 0 && g.save.sound, "zero gain mutes only music");
        Tap(g, 326, 122);
        Verify(!g.save.musicMuted && g.save.musicLevel == 50, "restore previous volume");
        Step(g, 10);
        Draw(g);
        g.changed = false;
        g.Down(7, 80, 201);
        g.Drag(7, 320, 160);
        g.Down(8, 50, 130);
        Verify(!g.changed && g.save.effectsLevel == 100 && g.save.musicLevel == 50, "slider capture, clamp and delayed save");
        g.CancelPointer(7);
        Verify(g.changed, "slider release on interruption");
        for (int i = 0; i < 5; i++)
        {
            Tap(g, 216, 517);
            Verify(g.preferenceView == 1, "language picker opens");
            Tap(g, 216, 286 + 92 * i);
            Verify(g.preferenceView == 0 && g.save.language == i, "select language");
        }
        Tap(g, 111, 600);
        for (int i = 0; i < 6; i++) Tap(g, 200, 126 + 81 * i);
        Tap(g, 348, 675);
        Verify(g.save.simpleArt && g.save.economy && g.save.reduceFlash && g.save.largeText &&
            g.save.hideNumbers && g.save.hideStick && g.save.sensitivity == 2, "display and input settings");
        g.Back();
        Tap(g, 313, 600);
        Tap(g, 210, 581);
        Verify(g.preferenceView == 3 && g.storageRequest == 0, "empty snapshot disabled");
        Tap(g, 210, 500);
        Tap(g, 217, 665);
        Verify(g.storageRequest == 0 && g.preferenceView == 3, "cancel save");
        Tap(g, 210, 500);
        Tap(g, 217, 580);
        Verify(g.storageRequest == Expedition.WriteSnapshot, "save confirmation");
        g.FinishSnapshot(true, g.save);
        Tap(g, 210, 581);
        Tap(g, 217, 580);
        Verify(g.storageRequest == 0 && g.preferenceView == 5, "a double tap cannot restore a snapshot");
        Step(g, 15);
        Tap(g, 217, 580);
        Verify(g.storageRequest == Expedition.SwapSnapshot, "restore confirmation");
        g.FinishSnapshot(false, null);
        Verify(g.preferenceView == 3 && g.storageRequest == 0 && g.backupDepth > 0, "restore failure leaves snapshot");
        int gold = g.save.gold;
        Tap(g, 212, 710);
        Tap(g, 217, 580);
        Verify(g.save.gold == gold && g.save.language == 4 && !g.save.largeText && g.save.sensitivity == 1 &&
            g.save.musicLevel == 100 && g.backupDepth > 0 && g.preferenceView == 0, "reset preserves journal, language and snapshot");

        const string root = "Assets/Resources/DeepRelic/";
        if (System.IO.File.Exists(root + "Words.txt"))
        {
            string words = System.IO.File.ReadAllText(root + "Words.txt");
            string letters = System.IO.File.ReadAllText(root + "Alphabet.txt").TrimEnd('\r', '\n');
            TextCatalog.Load(words, letters);
            string atlas = Glyphs.Characters + letters + "\t\r\n";
            foreach (char c in words + TextCatalog.Translate("3体", 2) + TextCatalog.Translate("3体", 3) + TextCatalog.Translate("3体", 4))
                if (atlas.IndexOf(c) < 0) throw new Exception("Missing glyph " + c);
            Verify(TextCatalog.Glyph(letters[letters.Length - 1]) == letters.Length - 1, "glyph indices");
            Verify(TextCatalog.Translate("地下 12 階", 1) == "Floor 12" && TextCatalog.Translate("体", 1) == "Coat" &&
                TextCatalog.Translate("3体", 1) == "3" && TextCatalog.Translate("3体", 2) == "3마리", "numeric localization");
            for (int i = 0; i < 5; i++)
            {
                g.save.language = i;
                g.save.largeText = true;
                for (int view = 0; view <= 6; view++) { g.preferenceView = view; Draw(g); }
                Verify(TextCatalog.Translate("設定", i).Length > 0, "translated preferences");
            }
        }
    }

    private static void ScoreRouting()
    {
        Expedition g = Start();
        Verify(g.MusicTrack() == "Home", "default score for existing saves");
        Tap(g, 390, 37);
        Tap(g, 326, 122);
        Verify(g.save.musicMuted && g.save.sound && g.MusicTrack() == "" && g.changed, "music mute independent of effects");
        Tap(g, 326, 122);
        Tap(g, 325, 194);
        Verify(!g.save.sound && g.MusicTrack() == "Home", "effects mute independent of music");
        g.page = Expedition.Shop;
        Verify(g.MusicTrack() == "Home", "do not restart music on tabs");
        g.StartLoading(0);
        Verify(g.MusicTrack() == "Title", "title cue");
        g = Start();
        g.page = Expedition.Story;
        Verify(g.MusicTrack() == "Opening", "story cue");
        g.Begin(Expedition.Normal, 1, false);
        g.trainingRun = true;
        Verify(g.MusicTrack() == "Tutorial", "lesson cue");
        g.save.depth = 11;
        g.Begin(Expedition.Normal, 10, false);
        Verify(g.MusicTrack() == "Battle", "ordinary wave cue");
        g.bossOut = true;
        Verify(g.MusicTrack() == "Boss", "living boss overrides regular waves");
        float combatVolume = g.MusicVolume();
        g.PauseGame();
        Verify(g.MusicTrack() == "Boss" && g.MusicVolume() < combatVolume, "reduce volume while paused");
        g.page = Expedition.Field;
        g.bossDead = true;
        g.EnterCave(2);
        Verify(g.MusicTrack() == "Depths", "treasure cave cue");
        g.Begin(Expedition.Normal, 11, false);
        Verify(g.MusicTrack() == "Depths", "deep floor cue");
        g.Begin(Expedition.Rush, 1, false);
        Verify(g.MusicTrack() == "Boss", "rush cue");
        g.Finish(true);
        Verify(g.MusicTrack() == "Clear", "victory cue");
        g.Begin(Expedition.Normal, 1, false);
        g.Finish(false);
        Verify(g.MusicTrack() == "Home", "never play victory cue on defeat");
    }

    private static void OwnedEquipment()
    {
        Journal prior = new Journal { weapon = 2, form = 4, ranks = new int[8], copies = new int[8], levels = new int[8],
            gold = 2928, books = 135, depth = 11, spares = new int[] { 2, 1, 5 } };
        prior.ranks[2] = 6; prior.levels[2] = 4; prior.copies[2] = 3;
        Verify(prior.Valid(), "legacy gear save accepted");
        Expedition g = new Expedition();
        g.Init(prior, 10021, 0);
        Verify(g.save.Valid() && g.save.form == 0 && g.save.weapon == 2 && g.save.ranks.Length == 12 &&
            g.save.ranks[2] == 6 && g.save.levels[2] == 4 && g.save.copies[2] == 3 && g.save.spares[2] == 5 &&
            g.save.books == 135 && g.save.depth == 11 && g.save.gold == 2928 && g.save.discovered == 0, "migrate real gear once, ignore borrowed form");
        int rating = g.Power();
        Tap(g, 42, 766);
        Tap(g, 216, 318); Draw(g);
        Verify(g.save.weapon == 2 && !g.gearDetail && g.Power() == rating && g.rackItems[0] == 2, "no form picker");
        g.save.stock[1] = 120;
        for (int i = 0; i < 12; i++)
        {
            if (i >= 3 && i < 8) continue;
            g.selected = i;
            int before = g.save.copies[i];
            g.Forge(1);
            Verify(g.save.stock[1] == 120 && g.save.copies[i] == before, "cannot craft weapon " + i);
        }
        for (int item = 8; item < 12; item++)
        {
            g = Start();
            g.save.weapon = 2;
            g.save.ranks[2] = 6; g.save.levels[2] = 4;
            g.save.gold = 100; g.save.books = 1; g.save.keys = 2;
            g.selected = item;
            g.Enhance();
            Verify(g.save.gold == 100 && !g.save.Owns(item), "locked gear is not upgradable");
            Tap(g, 386, 766);
            g.seed = (7 * item) % 12;
            Tap(g, 103, 472);
            Verify(g.save.Owns(item) && g.save.copies[item] == 0 && g.save.keys == 1 && g.save.Valid(), "first drop fills primary slot " + item);
            Step(g, 50);
            Tap(g, 315, 620);
            Verify(g.page == Expedition.Gear && g.gearDetail && g.selected == item && g.save.weapon == 2 && g.Power() == rating, "inspect only");
            Tap(g, 314, 682);
            Verify(g.save.weapon == item && g.Power() == 1000 && g.Attack() == 100, "new drop cannot borrow power");
            Tap(g, 115, 610);
            Verify(g.save.levels[item] == 1 && g.save.levels[2] == 4 && g.Power() == 1020, "independent growth");
            Tap(g, 386, 764);
            g.seed = (7 * item) % 12;
            Tap(g, 103, 472); Step(g, 50);
            Verify(g.save.copies[item] == 1 && g.save.keys == 0, "second drop is one spare");
            Tap(g, 315, 620); Tap(g, 312, 612);
            Verify(g.save.ranks[item] == 1 && g.save.copies[item] == 0 && g.save.ranks[2] == 6, "matching spare only");
            Expedition resumed = new Expedition();
            resumed.Init(g.save, 7129, 0);
            Verify(resumed.save.Valid() && resumed.Power() == 1035 && resumed.save.weapon == item, "special weapon persists");
            resumed.Begin(Expedition.Normal, 1, false);
            Step(resumed, 12); Draw(resumed);
        }
        g = Start();
        g.save.weapon = 8;
        Verify(!g.save.Valid(), "reject equipping a locked weapon");
    }

    private static void DepthBalance()
    {
        Expedition g = Start(); g.save.depth = 100;
        for (int f = 1; f <= 36; f++)
        {
            g.Begin(0, f, false);
            Verify(g.required == 16 + (f - 1) % 5 * 4 + Math.Min(12, (f - 1) / 5 * 2) &&
                g.required < g.integrity.Length && g.Suggested(f + 1, false) > g.Suggested(f, false), "rising quota and recommendation");
            for (int i = 0; i < g.integrity.Length; i++)
                if (g.seamX[i] < -1004 || g.seamX[i] > 1436 || g.seamY[i] < -880 || g.seamY[i] > 1760)
                    throw new Exception("unreachable seam");
        }
        for (int f = 2; f <= 4; f++)
        {
            g.Begin(0, f, false);
            g.spawn = g.safe = g.reload = 100;
            foreach (Enemy e in g.enemies) e.hp = 0;
            int id = 0;
            while (id < g.integrity.Length && g.SeamKind(id) != f - 1) id++;
            Verify(id < g.integrity.Length, "special deposit per layer");
            g.px = g.seamX[id]; g.py = g.seamY[id];
            Enemy target = g.enemies[0];
            target.x = g.px + 305; target.y = g.py; target.hp = target.maxHp = 1; target.speed = 0;
            Step(g, 125); Draw(g);
            if (f == 3)
            {
                Verify(g.broken == 0 && g.integrity[id] > 0, "hard crystal survives four hits");
                Step(g, 86);
            }
            Verify(g.broken == 1 && g.xp == (f == 3 ? 24 : 10), "layer XP and blast reach " + f + " xp " + g.xp + " broken " + g.broken);
        }
    }

    private static void WorkshopAndSkills()
    {
        Expedition g = Start();
        g.save.keys = 2;
        g.save.stock[0] = 2;
        g.save.stock[1] = 6;
        Tap(g, 216, 486);
        Verify(g.page == Expedition.Gear && g.gearDetail && g.selected == g.save.weapon, "home weapon shortcut");
        Tap(g, 129, 770);
        int seed = g.seed;
        for (int i = 0; i < 12; i++)
        {
            g.selected = i;
            g.Forge(1);
            Verify(g.save.stock[1] == 6 && g.save.copies[i] == 0, "ore cannot create equipment " + i);
        }
        Tap(g, 325, 610);
        Verify(g.save.books == 3 && g.save.stock[0] == 0, "workshop books");
        Tap(g, 325, 610);
        Verify(g.save.books == 3 && g.save.keys == 2, "unaffordable book spends nothing");
        Tap(g, 280, 380);
        Tap(g, 346, 376);
        Tap(g, 310, 610);
        Verify(g.page == Expedition.RingPage && g.save.ringBook == 0 && g.save.keys == 2, "inspect unowned ring without payment");
        g.Back();
        Verify(g.page == Expedition.Workshop, "ring page returns to workshop");
        Tap(g, 386, 760);
        g.seed = 9;
        Tap(g, 108, 475);
        seed = g.seed;
        Tap(g, 108, 475);
        Verify(g.save.copies[3] == 1 && g.save.weapon == 0 && g.save.keys == 1, "one draw, reveal cannot spend twice");
        Step(g, 50);
        Draw(g);
        Verify(g.hitCount == 3 && g.actions[0] == 896 && g.seed == seed, "receipt blocks other buttons");
        Tap(g, 321, 617);
        Verify(g.page == Expedition.Gear && g.gearDetail && g.selected == 3 && g.save.weapon == 0, "preview armor without equipping");
        Tap(g, 312, 610);
        Verify(g.save.ranks[3] == 1 && g.save.copies[3] == 0, "merge duplicate from shop");

        g.Begin(Expedition.Normal, 1, false);
        for (int i = 0; i < 6; i++) g.abilities[i] = 5;
        g.enemies[0].x = g.px + 65;
        g.enemies[0].y = g.py;
        g.enemies[0].hp = g.enemies[0].maxHp = 100000;
        g.needed = 1000; // Keep the effects test on the field even if all nearby enemies die.
        Step(g, 1);
        for (int i = 0; i < 6; i++)
            Verify(Math.Abs(g.recharge[i] - (i == 5 ? 3.16f : 1.76f)) < 0.001f, "evolved cast interval " + i);
        int shards = 0;
        foreach (Shot s in g.shots) if (s.age > 0 && s.shard) shards++;
        Verify(shards == 16, "crystal burst projectiles marked for rendering");
        seed = g.seed;
        float life = g.enemies[0].hp;
        for (int i = 0; i < 8; i++) Draw(g);
        Verify(g.seed == seed && g.enemies[0].hp == life, "skill effects cannot reroll or deal extra damage");
        for (int i = 0; i < 35; i++) { Step(g, 1); Draw(g); }
        g.Finish(true);
        int amount = g.save.copies[3];
        seed = g.seed;
        for (int i = 0; i < 90; i++) { Step(g, 1); Draw(g); }
        Verify(g.seed == seed && g.save.copies[3] == amount && g.save.keys == 2 && g.save.discovered == 0, "result animation does not duplicate loot");
    }

    private static void CombatPacing()
    {
        Expedition g = Start();
        g.save.depth = 4;
        g.Begin(0, 4, false);
        foreach (Enemy enemy in g.enemies) enemy.hp = 0;
        g.spawn = 30;
        Enemy captain = g.enemies[0];
        captain.elite = captain.captain = true;
        captain.x = g.px + 48;
        captain.y = g.py;
        captain.hp = captain.maxHp = 1;
        Step(g, 1);
        Verify(g.down == 1 && g.xp == 0 && g.broken == 0, "captain leaves XP on the floor");
        Step(g, 30);
        Verify(g.level == 1 && g.xp == 12 && g.needed == 90 && g.magnet > 0, "captain magnet recovers the crystal");
        g.xp += 198;
        Step(g, 1);
        Verify(g.page == Expedition.Choice && g.needed == 120 && g.xp == 120, "carry excess XP");
        Step(g, 60);
        g.Pick(0);
        Step(g, 330);
        Verify(g.level == 2 && g.page == Expedition.Field, "breathing room after a big drop");
        Step(g, 45);
        Verify(g.level == 3 && g.page == Expedition.Choice && g.xp == 0 && g.needed == 150, "banked XP eventually awarded");
        Verify(g.RequiredXP() == 700, "persistent advancement adjusted for larger hordes");
        for (int start = 0; start < 24; start += 6)
        {
            if (start == 6) continue;
            g.Begin(0, 1, false);
            for (int i = 0; i < 6; i++) { g.slots[i] = start + i; g.abilities[start + i] = 5; }
            g.enemies[0].x = g.px + 58;
            g.enemies[0].y = g.py;
            g.enemies[0].hp = g.enemies[0].maxHp = 100000;
            Step(g, 1);
            for (int i = 0; i < 6; i++) Verify(g.recharge[i] > 0, "skill cast " + (start + i));
            for (int i = 0; i < 95; i++) { Draw(g); Step(g, 1); }
        }
        g.Begin(0, 1, false);
        g.reload = 99;
        g.safe = 99;
        g.clock = 22;
        g.spawn = 0;
        Step(g, 2);
        int count = 0;
        foreach (Enemy enemy in g.enemies) if (enemy.hp > 0 && enemy.captain) count++;
        Verify(count == 1, "one mid-boss per floor");
        g.axisX = 1;
        Step(g, 220);
        Verify(g.px > 432 && g.ScreenX(g.px) == 216, "camera follows movement outside the original arena");
    }

    private static void SkillGestures()
    {
        foreach (int pad in new[] { 0, 58, 100 })
        {
            Expedition g = Start();
            g.Begin(Expedition.Normal, 1, false);
            g.menuPad = pad;
            g.xp = g.needed;
            Step(g, 10);
            Draw(g);
            Verify(g.page == Expedition.Choice && g.hitCount == 0, "all skill inputs locked during reveal");
            Step(g, 50);
            g.slots[0] = 0;
            g.slots[1] = 12;
            g.abilities[0] = 1;
            g.abilities[12] = 4;
            g.cards[0] = 6;
            g.cards[1] = 20;
            g.cards[2] = 0;
            Draw(g);
            Verify(g.hitCount == 4 && g.hotY[3] >= g.hotY[2] + g.hotH[2] + 10 &&
                g.hotY[3] + g.hotH[3] + 10 < 706 + 0.52f * pad, "clear space above and below redraw");
            int seed = g.seed;
            float at = g.boardTime;
            g.Down(3, 216, g.hotY[1] + 60);
            Step(g, 12);
            Draw(g);
            Verify(Sink.skillSize == 34 && (Sink.skillMask & (1 << 8)) != 0, "held skill drawn in preview");
            g.Drag(3, 4, 4);
            g.Up(3);
            Step(g, 3);
            Draw(g);
            Verify(g.page == Expedition.Choice && g.abilities[20] == 0 && g.slots[2] == -1 &&
                g.runPicks == 0 && g.boardTime == at && g.seed == seed, "drag away cancels without advancing");
            g.Down(5, 216, g.hotY[0] + 60);
            g.CancelPointer(5);
            g.Up(5);
            Verify(g.abilities[6] == 0 && g.runPicks == 0, "pointer loss cancels passive");
            Tap(g, 216, (int)g.hotY[0] + 60);
            Verify(g.abilities[6] == 1 && g.slots[2] == -1 && g.runPicks == 1, "single passive grant");
            g.xp = g.needed;
            Step(g, 430);
            Draw(g);
            Verify(g.page == Expedition.Choice && g.cards[0] == 12, "evolution available in later matching slot");
            Tap(g, 216, (int)g.hotY[0] + 60);
            Verify(g.abilities[12] == 5 && g.abilities[0] == 1 && g.slots[1] == 12 && g.slots[2] == -1,
                "upgrade stays in its original slot");
        }
    }

    private static void SkillArtwork()
    {
        for (int id = 12; id < 24; id++)
        {
            Expedition g = Start();
            g.Begin(Expedition.Normal, 1, false);
            g.xp = g.needed;
            Step(g, 75);
            int mask = 1 << (id - 12);
            g.cards[0] = id;
            g.cards[1] = 6;
            g.cards[2] = 0;
            Draw(g);
            Verify(g.page == Expedition.Choice && Sink.skillMask == mask, "card " + g.skill[id]);
            g.Pick(0);
            Draw(g);
            Verify(g.abilities[id] == 1 && Sink.skillMask == mask, "pickup " + g.skill[id]);
            g.elapsed = 8;
            Step(g, 60);
            Draw(g);
            Verify(Sink.skillSize == 28 && Sink.skillMask == mask, "cooldown " + g.skill[id]);
            g.PauseGame();
            Step(g, 45);
            Draw(g);
            Verify(Sink.skillSize == 34 && Sink.skillMask == mask, "pause " + g.skill[id]);
            g.dealt[7 + id] = 900;
            Tap(g, 216, 90);
            Draw(g);
            Verify(Sink.skillSize == 42 && Sink.skillMask == mask, "damage ranking " + g.skill[id]);
        }
    }

    private static void AttackArtwork()
    {
        // Exercise the actual trigger, trail and impact for each source, including awakenings.
        int[] weapons = { 0, 11, 3, 17, 16, 13, 21 };
        int[] spells = { 6, -1, 1, 20, 7, 16, 4, 5, 3, 15, 8, 12, 21, 23, 14, 10, 17, 9 };
        int seen = 0;
        for (int sample = 0; sample < 14 + spells.Length; sample++)
        {
            bool magic = sample >= 14;
            int id = sample - 14;
            if (id >= 6) id += 6;
            int w = magic ? 0 : sample % 7;
            Expedition g = Start();
            g.save.discovered = 15;
            g.save.weapon = w < 3 ? w : w + 5;
            g.Begin(Expedition.Normal, 1, false);
            g.needed = 999999;
            g.safe = g.spawn = 99;
            g.level = sample >= 7 && !magic ? 6 : 4;
            foreach (Enemy enemy in g.enemies) enemy.hp = 0;
            Enemy target = g.enemies[0];
            target.hp = target.maxHp = 50000;
            target.kind = 4;
            target.radius = 15;
            target.x = g.px + 74; target.y = g.py;
            target.speed = target.arrival = target.wind = 0;
            target.clock = 99;
            if (magic)
            {
                g.reload = 99;
                g.slots[0] = id;
                g.abilities[id] = 3;
                g.recharge[0] = 0;
            }
            else g.reload = 0;
            Sink.artMask = 0;
            bool sawBlades = false;
            for (int frame = 0; frame < 32; frame++)
            {
                Step(g, 1);
                int seed = g.seed;
                Draw(g);
                if (Sink.bladesWithTrail == 4) sawBlades = true;
                if (g.seed != seed) throw new Exception("Drawing changed combat randomness");
            }
            int signature = magic ? spells[sample - 14] : weapons[w];
            string title = magic ? "skill " + id : "weapon " + w + " level " + g.level;
            Verify(signature < 0 ? sawBlades : (Sink.artMask & (1 << signature)) != 0, "missing signature for " + title);
            seen |= Sink.artMask;
            if (!magic) Verify(g.dealt[w] > 0, "weapon hit " + title);
            if (magic && id == 18)
            {
                Verify((Sink.skillMask & (1 << 6)) != 0, "guardian visible at shot origin");
                foreach (Effect f in g.effects)
                    if (f.left > 0 && f.type == 12) throw new Exception("Guardian used hero clone");
            }
            g.PauseGame();
            float at = g.boardTime;
            Step(g, 10);
            Verify(g.boardTime == at, "paused effect clock " + title);
        }
        int[] boostArt = { 18, 0, 1, 19, 21, 23 };
        for (int id = 6; id < 12; id++)
        {
            Expedition g = Start();
            g.Begin(Expedition.Normal, 1, false);
            g.spawn = g.reload = 60;
            g.page = Expedition.Choice;
            g.cards[0] = id;
            g.Pick(0);
            Step(g, 36);
            Sink.artMask = 0;
            Draw(g);
            Verify(g.abilities[id] == 1 && (Sink.artMask & (1 << boostArt[id - 6])) != 0, "boost pickup " + g.skill[id]);
            Step(g, 25);
            Sink.artMask = 0;
            Draw(g);
            Verify(Sink.artMask == 0, "boost fades " + g.skill[id]);
        }
        Expedition fight = Start();
        fight.Begin(Expedition.Normal, 1, false);
        Shot hostile = fight.shots[0];
        hostile.hostile = true;
        hostile.x = fight.px + 64; hostile.y = fight.py;
        hostile.age = 1;
        Sink.artMask = 0;
        Draw(fight);
        Verify((Sink.artMask & (1 << 18)) != 0, "hostile projectile");
        seen |= Sink.artMask;
        Verify(seen == 0xffffff, "all 24 combat sprites, mask " + seen.ToString("X"));
    }

    private static Expedition GuardianArena(int pattern)
    {
        Expedition g = Start();
        g.save.depth = 65;
        g.Begin(Expedition.Normal, (pattern + 1) * 5, false);
        g.broken = g.required;
        Step(g, 1);
        g.needed = 50000;
        g.safe = g.reload = 90;
        return g;
    }

    private static void Guardians()
    {
        for (int pattern = 0; pattern < 12; pattern++)
        {
            Expedition g = GuardianArena(pattern);
            Enemy boss = g.enemies[0];
            string label = " B" + g.floor;
            Verify(g.bossOut && boss.pattern == pattern && boss.boss, "guardian route" + label);
            Array.Clear(Sink.observed, 0, Sink.observed.Length);
            Step(g, 40);
            Draw(g);
            Verify(Sink.observed[pattern], "intro form" + label);
            Array.Clear(Sink.observed, 0, Sink.observed.Length);
            bool signature = false;
            bool wind = false, launched = false;
            for (int i = 40; i < 524; i++)
            {
                Step(g, 1);
                if (i == 342) boss.hp = boss.maxHp * 0.48f;
                if (i == 451) boss.hp = boss.maxHp * 0.19f;
                if (boss.wind > 0) wind = true;
                if (wind && boss.wind <= 0) launched = true;
                if (pattern == 1 && g.blind > 0) signature = true;
                if (pattern == 2 && g.dashTime > 0) signature = true;
                if (pattern == 7)
                {
                    foreach (Enemy e in g.enemies) if (e.hp > 0 && e.echo) signature = true;
                }
                if (pattern != 2 && pattern != 7)
                    foreach (GuardianZone s in g.hazards)
                        if (s.left > 0 && s.kind == pattern) signature = true;
                if (i % 4 == 0)
                {
                    int seed = g.seed;
                    Draw(g);
                    if (seed != g.seed) throw new Exception("Painting rerolled guardian" + label);
                }
                if (i == 389) Verify(boss.stage == 1 && Sink.observed[pattern + 12], "second form" + label);
            }
            Verify(signature && wind && launched && g.cycles >= 2, "distinct telegraph and attack" + label);
            Verify(Sink.observed[24 + pattern], "signature art" + label);
            Verify(boss.stage == 2 && g.hp > 0, "rage" + label);
            g.PauseGame();
            float f = boss.clock, h = g.hazards[0].left, w = boss.wind;
            Step(g, 70);
            Verify(boss.clock == f && h == g.hazards[0].left && boss.wind == w, "pause" + label);
            g.Begin(Expedition.Normal, 1, false);
            bool cleared = g.cycles == 0 && g.stagger == 0 && g.blind == 0 && g.dashTime == 0;
            foreach (GuardianZone s in g.hazards) if (s.left > 0) cleared = false;
            Verify(cleared, "clear guardian effects" + label);
        }
        Expedition gold = GuardianArena(2);
        Step(gold, 136);
        gold.axisX = 1;
        Step(gold, 49);
        gold.axisX = 0;
        Step(gold, 90);
        Verify(gold.stagger > 2.5f && gold.dashTime == 0, "lure by walking behind the right ore");
        Enemy beetle = gold.enemies[0];
        gold.px = beetle.x + 77;
        gold.py = beetle.y;
        float start = beetle.hp;
        gold.reload = 0;
        Step(gold, 1);
        float first = start - beetle.hp;
        Verify(first == 204 || first == 306, "stagger multiplies normal or critical katana damage by 1.5");
        Step(gold, 191);
        Verify(gold.stagger <= 0, "stagger expires");
        Expedition direct = GuardianArena(2);
        Step(direct, 281);
        Verify(direct.stagger <= 0, "straight charge misses the ore");

        Expedition dig = GuardianArena(11);
        Step(dig, 143);
        Enemy hidden = dig.enemies[0];
        float last = hidden.hp;
        dig.save.weapon = 1;
        dig.reload = 0;
        Step(dig, 8);
        Verify(hidden.wind > 0 && hidden.hp == last && dig.reload <= 0, "burrow does not waste auto attacks");
        dig.reload = 99;
        Step(dig, 39);
        Verify(hidden.wind <= 0 && Math.Abs(hidden.x - dig.px) < 12, "beetle surfaces on its telegraph");
        Expedition gravity = GuardianArena(10);
        Step(gravity, 133);
        gravity.axisX = 1;
        float oldX = gravity.px;
        Step(gravity, 32);
        Verify(gravity.px > oldX + 36 && gravity.px < oldX + 85, "gravity can be resisted");
        Expedition ice = GuardianArena(3);
        Step(ice, 187);
        ice.axisX = 1;
        Step(ice, 13);
        oldX = ice.px; ice.axisX = 0;
        Step(ice, 6);
        Verify(ice.px > oldX + 3, "slippery ground has momentum");
        Verify(GuardianArena(12).enemies[0].pattern == 0, "cycle repeats on B65");
    }

    private static void RingBookAndMarket()
    {
        Expedition g = new Expedition();
        Journal old = new Journal { rings = 3, keys = 7 };
        Verify(old.Valid(), "legacy journal");
        g.Init(old, 10021, 0);
        Verify(old.Valid() && old.ringBook == 73 && old.wornRings == 73 && old.rings == 0 &&
            g.Attack() == 136 && old.keys == 7 && g.changed, "preserve all legacy ring bonuses once");
        old.MigrateGear();
        Verify(old.wornRings == 73 && old.ringBook == 73, "migration idempotent");
        old.wornRings = 2;
        Verify(!old.Valid(), "unowned ring cannot be active");
        old.ringBook = old.wornRings = 15;
        Verify(!old.Valid(), "four active rings rejected");
        g = Start();
        for (int i = 0; i < 20; i++) g.save.stock[i] = 10;
        g.save.stock[19] = 1;
        Tap(g, 129, 766);
        Tap(g, 300, 386);
        Tap(g, 347, 382);
        Tap(g, 311, 612);
        Verify(g.save.ringBook == 0 && g.save.stock[9] == 10 && g.save.stock[19] == 1 && g.save.stock[18] == 10,
            "short on required core, never substitute or consume partial costs");
        g.save.stock[19] = 10;
        int[] order = { 8, 1, 4, 2, 6, 3, 0, 5, 7 };
        int mask = 0;
        foreach (int i in order)
        {
            Tap(g, 85 + 131 * (i % 3), 172 + 105 * (i / 3));
            Tap(g, 308, 608);
            mask |= 1 << i;
            Tap(g, 308, 608);
            Verify(g.save.ringBook == mask && g.save.Valid() && g.save.RingCount(g.save.wornRings) == Math.Min(3, g.save.RingCount(mask)),
                "free order, no duplicate craft or accidental removal " + i);
        }
        Verify(g.save.wornRings == 274 && g.save.ringBook == 511 && g.Attack() == 115 && g.Health() == 1220 &&
            g.save.stock[15] == 7 && g.save.stock[16] == 8 && g.save.stock[17] == 9 && g.save.stock[18] == 6 && g.save.stock[19] == 8,
            "nine recipes, only three active bonuses, exact vault costs");
        Step(g, 40);
        Tap(g, 300, 605);
        Verify(g.save.wornRings == 274, "fourth equip leaves all slots intact");
        Tap(g, 11, 180);
        Verify(g.save.wornRings == 274, "cancel swap by tapping outside");
        Tap(g, 300, 605);
        Tap(g, 215, 318);
        Verify(g.save.wornRings == 400 && g.save.ringBook == 511 && g.Health() == 1300, "atomic ring replacement");
        Step(g, 43);
        Tap(g, 216, 382); Tap(g, 300, 605);
        Verify(g.save.wornRings == 272 && g.Health() == 1100, "take off a ring while keeping it in storage");
        Tap(g, 216, 382); Tap(g, 300, 605);
        Verify(g.save.wornRings == 400 && g.Health() == 1300 && g.save.Valid(), "manual swap without spending materials");
        Tap(g, 388, 763);
        g.save.keys = 5;
        int seed = g.seed;
        Tap(g, 320, 474); Tap(g, 10, 127);
        Verify(g.save.keys == 5 && g.seed == seed, "tap outside cancels batch without spending or rolling");
        Tap(g, 320, 474); Tap(g, 310, 517); Tap(g, 310, 517);
        Step(g, 55);
        int total = 0;
        for (int i = 0; i < 12; i++) total += g.save.copies[i] + (i >= 8 && g.save.Owns(i) ? 1 : 0);
        Verify(total == 5 && g.save.keys == 0 && g.save.Valid(), "five new items, one payment");
        Tap(g, 110, 615);
        g.save.keys = 4;
        seed = g.seed;
        Tap(g, 320, 474); Tap(g, 310, 517);
        Verify(g.save.keys == 4 && g.seed == seed, "no partial batch");
        g = Start();
        g.save.depth = 6;
        g.Begin(Expedition.Normal, 2, false); g.Finish(true);
        Verify(g.save.keys == 0, "replaying old regular floor pays no keys");
        g.Begin(Expedition.Normal, 5, false); g.Finish(true);
        Verify(g.save.keys == 1, "guardian repeat pays one key");
        g.Begin(Expedition.Hard, 5, false); g.Finish(true);
        Verify(g.save.keys == 3 && g.save.discovered == 0, "hard guardian pays two keys, no equipment");
    }

    private static void CrystalAndDraft()
    {
        Expedition g = Start();
        g.save.weapon = 1;
        g.Begin(Expedition.Normal, 1, false);
        g.spawn = 90;
        foreach (Enemy e in g.enemies) e.hp = 0;
        Enemy dummy = g.enemies[0];
        dummy.hp = dummy.maxHp = 1; dummy.radius = 16; dummy.speed = 0;
        dummy.x = g.px + 209; dummy.y = g.py;
        Step(g, 66);
        Draw(g);
        Verify(g.down == 1 && g.xp == 0, "ranged kill leaves a crystal, no direct XP");
        g.px += 145;
        Step(g, 1);
        Verify(g.xp == 0, "entering pickup radius starts travel, no instant XP");
        Step(g, 23);
        Verify(g.xp == 1, "normal crystal pays one on contact");
        Step(g, 20);
        g.Finish(false);
        Verify(g.xp == 1 && g.earnedXP == 4, "settle a collected crystal once");
        int[] expected = new int[3];
        for (int w = 0; w < 7; w++)
        {
            g = Start();
            g.save.discovered = 15;
            int item = w < 3 ? w : w + 5;
            g.save.weapon = item;
            g.Begin(Expedition.Normal, 1, false);
            g.spawn = g.reload = 90;
            g.xp = g.needed;
            Step(g, 1);
            Verify(g.page == Expedition.Choice, "draft opened " + w);
            for (int i = 0; i < 3; i++)
            {
                if (w == 0) expected[i] = g.cards[i];
                Verify(g.cards[i] == expected[i], "same skill pool and seed across weapons " + w + "/" + i);
            }
            Step(g, 45);
            g.Pick(0);
            Verify(g.abilities[expected[0]] == 1 && g.save.weapon == item && g.save.ranks[item] == 0,
                "skill selection leaves weapon unchanged " + w);
        }
    }

    private static void StarProgress()
    {
        Journal old = new Journal { depth = 17, keys = 9, tasks = null, bonds = null, pinned = 18, spirit = -2 };
        Verify(old.Valid() && old.spirit == 0 && old.pinned == 0 && old.tasks.Length == 20 && old.bonds.Length == 3 &&
            old.keys == 9 && old.depth == 17, "legacy saves acquire empty star progress without losing gear");
        Expedition g = Start();
        g.SyncIdle(1800000000, 21001);
        Tap(g, 47, 368);
        Verify(g.page == Expedition.Missions && !g.weekView && g.Points(false) == 0, "home opens daily quests");
        Tap(g, 307, 112);
        Verify(g.weekView && g.Points(true) == 0, "weekly tab");
        Tap(g, 91, 671);
        Verify(g.page == Expedition.Trials, "missions link to trial board");
        g.Back();
        Verify(g.page == Expedition.Missions && g.weekView, "trial back restores weekly missions");
        Tap(g, 302, 777);
        Verify(g.page == Expedition.Modes, "challenges tab opens classic challenges");
        Tap(g, 208, 111);
        Verify(g.page == Expedition.Trials, "classic challenges link to trial board");
        Tap(g, 212, 774);
        Verify(g.page == Expedition.Home, "trial bottom tabs remain active");
        g.Begin(Expedition.Practice, 1, false);
        g.down = 99; g.runPicks = 4; g.runVeins = 15;
        g.Finish(true);
        Verify(g.Points(false) == 0 && g.save.tasks[10] == 0, "practice cannot earn points");
        g.Begin(Expedition.Normal, 1, false);
        g.down = 25; g.runPicks = 2; g.runVeins = 10;
        g.Finish(false);
        Verify(g.Points(false) == 35 && g.save.tasks[10] == 25 && g.save.tasks[6] == 0, "failed runs keep progress but not completed floors");
        g.Finish(false);
        Verify(g.save.tasks[10] == 25, "one settlement per run");
        for (int i = 0; i < 20; i++) g.save.tasks[i] = 450;
        Verify(g.Points(false) == 100 && g.Points(true) == 300, "8 daily and 10 weekly tasks cap at design values");
        g.Back(); Tap(g, 45, 363); Step(g, 33);
        Tap(g, 74, 205);
        Verify(g.save.gold == 100 && g.save.dailyMask == 1 && g.save.keys == 0, "claim a single chest");
        Tap(g, 74, 205);
        Verify(g.save.gold == 100, "claimed chest stops accepting touches");
        Tap(g, 297, 670); Draw(g);
        Verify(g.save.gold == 300 && g.save.books == 2 && g.save.keys == 1 && g.save.dailyMask == 15, "daily collect remaining");
        Tap(g, 311, 112); Tap(g, 299, 670); Tap(g, 299, 670);
        Verify(g.save.gold == 1200 && g.save.books == 8 && g.save.keys == 3 && g.save.weeklyMask == 15, "weekly collect once");
        g.save.bestDay = g.save.bestWeek = 1234;
        g.SyncIdle(1800086400, 21002);
        Verify(g.Points(false) == 0 && g.save.dailyMask == 0 && g.save.bestDay == 0 && g.save.weeklyMask == 15 &&
            g.save.bestWeek == 1234 && g.Points(true) == 300, "Saturday refresh keeps weekly chests");
        g.SyncIdle(1800172800, 21003);
        Verify(g.save.weeklyMask == 15, "Sunday retains week");
        g.SyncIdle(1800259200, 21004);
        Verify(g.save.bestWeek == 0 && g.save.weeklyMask == 0 && g.Points(true) == 0, "Monday resets the week");
        g.save.tasks[10] = g.save.tasks[0] = 12;
        g.SyncIdle(1800000000, 21001);
        Verify(g.save.missionDay == 21004 && g.save.tasks[10] == 12 && g.save.tasks[0] == 12, "clock rollback never restores spent chests");
        for (int i = 0; i < 8; i++) g.save.tasks[i] = 450;
        g.save.gold = int.MaxValue;
        Tap(g, 106, 112); Tap(g, 289, 672);
        Verify(g.save.dailyMask == 0 && g.save.keys == 3 && g.save.gold == int.MaxValue, "reward overflow is atomic");
    }

    private static void StarCompanions()
    {
        Expedition g = Start();
        Tap(g, 384, 365);
        Verify(g.page == Expedition.Spirits && g.save.spirit == 0, "pets are opt in");
        for (int p = 0; p < 3; p++)
        {
            Tap(g, 81 + 135 * p, 304); Draw(g);
            Verify(g.petIndex == p && g.save.spirit == p, "selecting a spirit only previews it");
            Tap(g, 222, 676);
            Verify(g.save.spirit == p + 1 && g.save.weapon == 0 && g.save.keys == 0, "free swap without spending keys");
        }
        Tap(g, 224, 670);
        Verify(g.save.spirit == 0, "opt out");
        for (int pet = 1; pet <= 3; pet++)
        {
            g.save.spirit = pet;
            g.Begin(Expedition.Normal, 1, false);
            g.safe = g.reload = g.spawn = 50;
            foreach (Enemy e in g.enemies) e.hp = 0;
            Enemy dummy = g.enemies[0];
            dummy.hp = dummy.maxHp = 5000; dummy.x = g.px + 112; dummy.y = g.py; dummy.speed = 0; dummy.clock = 60;
            g.spiritPower = 100;
            Step(g, 1); Draw(g);
            Verify(g.casts == 1 && g.spiritPower == 0 && g.abilities[18] == 0 && g.slots[0] == -1, "passive pet owns no skill slot");
            if (pet == 1)
            {
                Verify(g.flight > 0 && g.dealt[32] == 0, "fireball travels before damage");
                g.PauseGame(); Step(g, 40);
                Verify(g.flight > 0 && g.dealt[32] == 0, "pause freezes pet projectile");
                g.Back(); Step(g, 25); Draw(g);
                Verify(g.dealt[32] >= 400 && g.dealt[0] == 0, "dragon damage belongs to dragon");
                g.PauseGame(); Tap(g, 210, 91); Draw(g); g.Back(); g.Back();
            }
            if (pet == 2)
            {
                Verify(g.shield > 7 && dummy.chill > 0, "fox chills nearby foes");
                dummy.chill = 0; dummy.x = g.px; dummy.y = g.py; g.safe = 0;
                Step(g, 1);
                Verify(g.shield == 0 && g.hp == g.maximum && g.safe > 0, "fox absorbs a hit");
                g.safe = 0; Step(g, 1);
                Verify(g.hp < g.maximum, "one fox cast does not prevent a second hit");
            }
            if (pet == 3) Verify(g.gust > 3 && g.magnet > 3, "owl wind starts collection");
            g.runVeins = 11; g.runIron = 1; g.Finish(false); Draw(g);
            Verify(g.save.bonds[pet - 1] == 12 && g.BondLevel(pet - 1) == 2, "only active companion gains bond");
            g.Begin(Expedition.Practice, 1, false);
            g.runVeins = 88; g.Finish(true);
            Verify(g.save.bonds[pet - 1] == 12, "training cannot farm bonds");
        }
        g.save.spirit = 3;
        g.Begin(Expedition.Normal, 1, false);
        foreach (Enemy e in g.enemies) e.hp = 0;
        g.safe = g.reload = g.spawn = 50;
        int star = 0;
        while (star < g.integrity.Length && !g.StarSeam(star)) star++;
        Verify(star < g.integrity.Length && g.SeamKind(star) == 0, "special seams never mask layer mechanics");
        g.px = g.seamX[star]; g.py = g.seamY[star];
        Step(g, 131); Draw(g);
        Verify(g.casts == 1 && g.broken == 1 && g.gust > 0 && g.magnet > 0, "a star vein fills the meter");
        g.save.bonds[2] = 199; g.runVeins = 17; g.Finish(false);
        Verify(g.BondLevel(2) == 5 && g.save.bonds[2] == 200, "bond cap");
        g.save.spirit = 1;
        g.Begin(Expedition.Mine, 1, false);
        Step(g, 230); g.spiritPower = 100; Step(g, 1);
        Verify(g.cave == 3 && g.gust > 0 && g.flight == 0, "all spirits can help in peaceful mines");
    }

    private static void StarTrials()
    {
        Expedition g = Start();
        g.save.depth = g.floor = 19;
        g.SyncIdle(1800000000, 21000);
        Tap(g, 303, 774); Tap(g, 225, 110); Tap(g, 316, 311);
        Verify(g.mode == Expedition.Daily && g.floor == 1 && g.required == 18 && g.elapsed == 0, "daily enters via lift");
        float mapX = g.seamX[19];
        g.PauseGame(); Step(g, 60); Draw(g);
        Verify(g.elapsed == 0, "pause stops trial clock");
        g.Back();
        g.broken = g.required; g.runGold = 500; g.runBooks = 19; g.elapsed = 31;
        Step(g, 1); Draw(g);
        int first = g.save.bestDay;
        Verify(g.page == Expedition.Result && g.success && g.newBest && first > 0 && g.save.tasks[7] == 1 && g.save.tasks[17] == 1, "first daily clear");
        Verify(g.pendingFloor == 19 && g.save.depth == 19 && g.save.gold == 0 && g.save.books == 0 && g.save.keys == 0 &&
            !g.returningHome, "trial keeps selected depth and has no repeat loot");
        Tap(g, 208, 659);
        Verify(g.mode == Expedition.Daily && g.seamX[19] == mapX, "same-day retries keep layout");
        g.broken = g.required; g.elapsed = 42; Step(g, 1);
        Verify(!g.newBest && g.save.bestDay == first && g.save.tasks[17] == 1, "replays do not farm weekly counts");
        g.Back();
        Verify(g.floor == 19 && g.page == Expedition.Home, "original exploration floor restored");
        g.Begin(Expedition.Daily, 19, false); g.elapsed = 15; g.broken = g.required; Step(g, 1);
        Verify(g.newBest && g.save.bestDay < first && g.save.tasks[17] == 1, "faster retry replaces record only");
        g.SyncIdle(1800086400, 21001);
        g.Begin(Expedition.Daily, 19, false);
        Verify(g.required == 12 && g.seamX[19] != mapX, "daily layout and objective rotate");
        g.broken = g.required; g.down = 109; Step(g, 1);
        Verify(g.page == Expedition.Field && g.portal == 0, "hunt requires both objectives");
        g.down = 110; Step(g, 1);
        Verify(g.success && g.save.tasks[17] == 2, "new day counts for weekly mission");
        g.SyncIdle(1800172800, 21002);
        g.Begin(Expedition.Daily, 19, false); g.broken = g.required; g.down = 500; Step(g, 1);
        Verify(g.page == Expedition.Field, "kills cannot replace crystal pickups");
        g.elapsed = 89.999f; Step(g, 1); Draw(g);
        Verify(!g.success && g.page == Expedition.Result && g.save.bestDay == 0, "daily timeout pays no clear");
        g.SyncIdle(1800259200, 21003);
        g.Begin(Expedition.Daily, 19, false);
        g.SyncIdle(1800345600, 21004);
        g.broken = g.required; Step(g, 1);
        Verify(g.staleTrial && g.save.bestDay == 0 && g.save.tasks[17] == 0, "Sunday run cannot win Monday's challenge");
        g.Begin(Expedition.Weekly, 19, false);
        g.broken = g.required; Step(g, 1); Draw(g);
        Verify(g.bossOut && g.enemies[0].pattern == (21004 + 3) / 7 % 12 && g.cave == 0, "weekly guardian rotates on Monday");
        g.enemies[0].hp = 1; g.enemies[0].arrival = 0; g.enemies[0].x = g.px + 34; g.enemies[0].y = g.py; g.reload = 0;
        Step(g, 70); Draw(g);
        Verify(g.success && g.save.bestWeek > 0 && g.save.tasks[19] == 1 && g.save.tasks[18] == 1 && g.save.keys == 0, "guardian kill settles weekly trial without vault");
        g.Begin(Expedition.Weekly, 19, false); g.elapsed = 149.999f; Step(g, 1);
        Verify(!g.success && g.page == Expedition.Result && g.pendingFloor == 19, "weekly timeout");
    }

    private static void StarMenus()
    {
        Expedition g = Start();
        Tap(g, 129, 768); Tap(g, 260, 390); Tap(g, 221, 464);
        Verify(g.page == Expedition.RingPage && g.save.pinned == 1 && g.ReservedOre(1) == 5 && g.ReservedOre(3) == 0, "pin exact recipe materials");
        g.save.stock[0] = 3; g.save.stock[1] = 5; g.save.stock[15] = 1;
        g.Back(); Draw(g); Tap(g, 362, 40); Tap(g, 52, 185);
        Tap(g, 313, 645); Tap(g, 313, 645);
        Verify(g.page == Expedition.Collection && g.save.stock[0] == 2 && g.save.gold > 0, "only sell surplus");
        g.Back(); Tap(g, 266, 388); Draw(g); Tap(g, 302, 604);
        Verify(g.save.pinned == 0 && g.save.ringBook == 1 && g.ReservedOre(1) == 0, "crafting clears recipe tracking");
        g.Begin(Expedition.Normal, 1, false); g.xp = 100;
        Step(g, 60); Draw(g);
        int a = g.cards[0], b = g.cards[1], c = g.cards[2];
        Verify(g.page == Expedition.Choice && g.hitCount == 4, "three cards and one free reroll");
        Tap(g, 321, 682); Step(g, 60); Draw(g);
        Verify(g.rerolled && g.level == 2 && g.xp == 10 && g.needed == 120 && g.hitCount == 3, "redraw spends no additional XP");
        foreach (int n in g.cards) Verify(n != a && n != b && n != c, "draw fresh cards when available");
        Tap(g, 212, 229);
        Verify(g.runPicks == 1 && g.page == Expedition.Field, "only completed choices count");
        g.Begin(Expedition.Normal, 1, false); g.xp = 90; g.abilities[0] = 4; g.abilities[6] = 1; g.slots[0] = 0;
        Step(g, 60); Tap(g, 316, 683);
        Verify(g.cards[0] == 0 && g.rerolled, "redraw preserves the guaranteed evolution");
        foreach (char starLetter in Expedition.StarGlyphs)
            if (Glyphs.Characters.IndexOf(starLetter) < 0) throw new Exception("Missing star glyph " + starLetter);
    }

    private static void ThreeGates()
    {
        Journal legacy = new Journal();
        legacy.gateRanks = null;
        legacy.gold = 890;
        legacy.weapon = 2;
        legacy.depth = 14;
        Verify(legacy.Valid() && legacy.gateRanks.Length == 3 && legacy.starStones == 0 && legacy.gold == 890 &&
               legacy.weapon == 2 && legacy.depth == 14, "v1 gate defaults");
        legacy.gateRanks = new int[] { -1, 7, 3 };
        legacy.gateWins = 4099; legacy.gateCrowns = 7; legacy.gateBoss = 12;
        Verify(legacy.Valid() && legacy.gateRanks[0] == 0 && legacy.gateRanks[1] == 5 &&
               legacy.gateWins == 3 && legacy.gateCrowns == 3 && legacy.gateBoss == 11, "sanitize gate progression");

        Expedition g = Start();
        g.save.depth = 14;
        g.floor = 9;
        Tap(g, 303, 774); Tap(g, 318, 117);
        Verify(g.page == Expedition.GateHall, "challenge tile opens gates");
        Tap(g, 116, 531);
        for (int i = 0; i < 12; i++)
        {
            Tap(g, 62 + 99 * (i % 4), 183 + 112 * (i / 4));
            Verify(g.page == Expedition.GateBook && g.save.gateBoss == i, "pick guardian " + i);
        }
        Tap(g, 206, 650); Tap(g, 309, 521); Tap(g, 331, 294);
        Verify(g.page == Expedition.GateForge && g.save.gateRanks[0] == 0, "gate cost enforced");
        int originalAttack = g.Attack(), originalHealth = g.Health();
        g.save.starStones = 180;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 6; j++) Tap(g, 325, 287 + 142 * i);
            Verify(g.save.gateRanks[i] == 5 && g.save.starStones == 120 - i * 60, "capped upgrade " + i);
        }
        Verify(originalAttack == g.Attack() && originalHealth == g.Health(), "upgrades do not change ordinary power");
        g.Back(); Tap(g, 217, 616);
        Verify(g.page == Expedition.GatePath, "planning a route");
        g.Back();
        Verify(g.page == Expedition.GateHall && g.floor == 9, "cancel before entry");
        Tap(g, 215, 626); Tap(g, 328, 427);
        Verify(g.mode == Expedition.Gates && g.fierce && g.clock == 0 && g.gateIndex == 0 && g.floor == 1, "fierce gate arrival");
        g.PauseGame(); Step(g, 90); Draw(g);
        Verify(g.clock == 0, "gate countdown stops in menus");
        g.Back(); g.clock = 60; Step(g, 1); Draw(g);
        Verify(g.page == Expedition.Result && !g.success && g.pendingFloor == 9 && g.save.depth == 14 &&
            g.save.gold == 0 && g.save.starStones == 0 && g.save.keys == 0, "timeout drops no loot or floors");
        Tap(g, 216, 650);
        Verify(g.page == Expedition.GateHall && g.floor == 9, "return to hall restores selected floor");

        g.save.gateBoss = 0;
        g.save.spirit = 2;
        g.save.levels[0] = 65;
        g.save.levels[3] = 50;
        // Walk to actual seams. Cast using the visible button and carry the same
        // journal through repeated wins at both difficulties.
        int[] paths = { 0, 7, 7, 2 };
        for (int run = 0; run < paths.Length; run++)
        {
            int stones = g.save.starStones, coins = g.save.gold, books = g.save.books;
            Tap(g, 218, 626);
            for (int room = 0; room < 3; room++)
            {
                Verify(g.page == Expedition.GatePath && g.gateIndex == room, "gate fork " + room);
                int hpLevel = g.level, marks = g.gateMarks;
                bool hard = (paths[run] & (1 << room)) != 0;
                Tap(g, hard ? 307 : 104, 424);
                Verify(g.page == Expedition.Field && g.fierce == hard && g.mode == Expedition.Gates &&
                    g.clock == 0 && (room == 0 || (g.level == hpLevel && g.gateMarks == marks)), "carry build into room");
                if (room < 2) Verify((g.gateMarks & (1 << g.gateKind)) == 0, "no duplicate gift");
                else Verify(g.bossOut && g.enemies[0].pattern == 0, "chosen guardian");
                bool creditedDuringClear = false;
                for (int i = 0; i < 4800 && g.page != Expedition.GatePath && g.page != Expedition.Result; i++)
                {
                    if (g.page == Expedition.Choice) g.Pick(0);
                    else if (g.page == Expedition.Field)
                    {
                        FollowSeam(g);
                        if (room == 2)
                        {
                            g.axisX = g.enemies[0].x - g.px;
                            g.axisY = g.enemies[0].y - g.py;
                        }
                        if (g.lantern >= 100)
                        {
                            Draw(g);
                            g.Down(15, 213, 684); g.Up(15);
                        }
                    }
                    Step(g, 1);
                    if (g.page == Expedition.Field && g.gateIndex == room + 1 && g.save.starStones > stones)
                        creditedDuringClear = true;
                    if (i % 45 == 0) Draw(g);
                }
                Verify(creditedDuringClear, "bank before victory animation ends");
                Draw(g);
                int prize = (room == 0 ? 3 : room == 1 ? 4 : 6) * (hard ? 2 : 1);
                stones += prize;
                coins += 20 * prize;
                books += (room == 2 ? 2 : 1) * (hard ? 2 : 1);
                Verify(g.gateIndex == room + 1 && g.save.starStones == stones &&
                    g.save.gold == coins && g.save.books == books, "immediate bank, run " + run + " room " + room);
                if (room == 0)
                {
                    g.Back(); Step(g, 75); Draw(g); g.Back();
                    Verify(g.page == Expedition.GatePath && g.gateIndex == 1 && g.save.starStones == stones, "close exit confirmation");
                }
            }
            Verify(g.success && g.page == Expedition.Result && g.save.gateClears == run + 1 && g.gateBursts > 0 &&
                g.save.keys == (run == 0 ? 1 : 2) && g.save.gateWins == 1 && g.save.gateCrowns == (run == 0 ? 0 : 1), "one key per guardian tier");
            g.Finish(true); g.Finish(false); Step(g, 360); Draw(g);
            Verify(g.save.starStones == stones && g.save.gold == coins && g.save.books == books &&
                g.pendingFloor == 9 && g.save.depth == 14 && g.save.Valid(), "no repeat settlement");
            Tap(g, 228, 650);
        }
        Verify(g.save.bestGates == 3, "keep best full fierce run");
        g.Back(); g.Back();
        g.Begin(Expedition.Normal, 9, false);
        Verify(g.mode == Expedition.Normal && g.required == g.Quota(9) && g.floor == 9 && g.save.gateClears == 4,
            "return to normal exploration");
    }

    private static void VisualChecks()
    {
        int[] menus = { Expedition.Home, Expedition.Gear, Expedition.Workshop, Expedition.Shop,
            Expedition.Modes, Expedition.Camp, Expedition.Depot };
        foreach (int pad in new[] { 0, 58, 100 })
        for (int language = 0; language < 5; language++)
        {
            Expedition g = Start();
            g.save.language = language;
            g.save.largeText = true;
            for (int i = 0; i < 3; i++) g.save.buildings[i] = (i + language) % 3 * 2;
            foreach (int screen in menus)
            {
                g.page = screen;
                g.menuPad = g.MenuPadding(820 + 2 * pad);
                Step(g, 36);
                Draw(g);
                Verify(g.hitCount > 0 && g.menuPad == pad, "tall menu input " + screen + "/" + language);
                if (screen == Expedition.Workshop || screen == Expedition.Shop || screen == Expedition.Modes ||
                    screen == Expedition.Camp || screen == Expedition.Depot)
                    Verify(g.actions[0] == 895 && g.hotY[0] == 6 - pad && g.hotH[0] == 62, "pinned back control " + screen);
            }
        }

        Expedition field = Start();
        field.Begin(Expedition.Practice, 1, false);
        Step(field, 90);
        foreach (Enemy e in field.enemies) e.hp = 0;
        for (int i = 0; i < 12; i++)
        {
            Enemy e = field.enemies[i];
            e.boss = e.captain = e.elite = false;
            e.variant = i / 4;
            e.kind = 4 + i % 4;
            e.arrival = 0;
            e.hp = e.maxHp = 20;
            e.radius = 14;
            e.x = field.px - 90 + 60 * (i % 4);
            e.y = field.py - 120 + 40 * (i / 4);
        }
        for (int pass = 0; pass < 2; pass++)
        {
            field.save.simpleArt = pass == 1;
            Sink.poseMask = 0;
            for (int t = 0; t < 60; t++) { field.boardTime = t / 60f; Draw(field); }
            Verify(Sink.poseMask == (pass == 0 ? 0xffffff : 0), "enemy poses and reduced effects");
        }
    }

    private static void HuntChecks()
    {
        foreach (int depth in new int[] { 1, 5, 6, 10, 11, 15, 16, 31 })
        {
            var old = new Journal { depth = depth, relicRanks = null, relicTimes = new int[1], relicDust = 35, artTimes = null, lodgeSky = 2 };
            var g = new Expedition();
            g.Init(old, 4100 + depth, 0);
            Verify(old.Valid() && old.relicTimes.Length == 3 && old.relicRanks.Length == 3 &&
                old.artTimes.Length == 18 && old.lodgeSky == 0, "pre-hunt journal");
            Tap(g, 214, 132);
            Verify(g.page == Expedition.DepthMap, "map shortcut");
            Tap(g, 70, 131);
            Tap(g, 70, 265);
            Tap(g, 286, 734);
            Verify(g.page == Expedition.Home && g.floor == 1 && old.depth == depth, "select first without starting");
            Tap(g, 340, 134);
            Tap(g, 340, 134);
            Tap(g, 286, 734);
            Verify(g.page == Expedition.Home && g.floor == 1, "double tap does not select deepest");
            Tap(g, 340, 134);
            Step(g, 16);
            Tap(g, 355, 131);
            Tap(g, 286, 734);
            Verify(g.page == Expedition.Home && g.floor == depth, "select deepest");
            Tap(g, 302, 776);
            Tap(g, 216, 685);
            int zones = depth > 15 ? 3 : depth > 10 ? 2 : depth > 5 ? 1 : 0;
            Verify(old.relicSeen == zones && g.page == (zones == 0 ? Expedition.Modes : Expedition.RelicHall), "region unlock");
            if (zones == 0)
            {
                g.Begin(Expedition.RelicHunt, 1, false);
                Verify(g.page == Expedition.Modes, "cannot bypass first clear");
                continue;
            }
            Tap(g, 355, 287);
            if (zones < 3)
            {
                Tap(g, 300, 660);
                Verify(g.page == Expedition.RelicHall && g.ride == 0, "locked ruin refuses entry");
            }
            int z = zones - 1;
            Tap(g, 76 + 135 * z, 287);
            Tap(g, 76 + 135 * z, 445);
            Verify(old.relicTool == z, "relic selection");
            Tap(g, 66, 352);
            Tap(g, 8, 642);
            Tap(g, 66, 352);
            Tap(g, 309, 275 + 89 * ((z + 1) % 3));
            Tap(g, 290, 723);
            Verify(g.page == Expedition.RelicHall && old.relicTool == (z + 1) % 3, "book selects tool");
            Tap(g, 76 + 135 * z, 445);
            Tap(g, 82, 662);
            Tap(g, 8, 520);
            Verify(g.page == Expedition.RelicHall && old.relicDust == 35, "cancel forge");
            for (int rank = 1; rank <= 5; rank++)
            {
                Tap(g, 82, 662);
                Tap(g, 291, 570);
                Verify(old.relicRanks[z] == rank && old.relicDust == 35 - rank * (rank + 2), "forge cost per rank");
            }
            Step(g, 22);
            Tap(g, 300, 660);
            Verify(g.mode == Expedition.RelicHunt && g.page == Expedition.Field, "shaft to ruins");
            g.safe = 999;
            g.needed = 999999;
            for (int j = 0; j <= 3; j++)
            {
                Tap(g, 375, 762);
                Verify(g.page == Expedition.Pause, "open map");
                float elapsed = g.elapsed;
                Step(g, 60);
                Draw(g);
                Verify(g.elapsed == elapsed, "map pauses combat");
                int h = 0;
                while (h < g.hitCount && g.actions[h] != 990 + j) h++;
                Verify(h < g.hitCount && g.hotW[h] == 64, "map pin");
                int x = (int)(g.hotX[h] + 32), y = (int)(g.hotY[h] + 32);
                Tap(g, x, y);
                Verify(g.page == Expedition.Field, "map navigation");
                g.px = 216 + (x - 216) / 0.154f;
                g.py = 440 + (y - 333) / 0.147f;
                Step(g, 70);
                Draw(g);
                if (j == 3) break;
                Verify(g.page == Expedition.Pause, "altar freezes field");
                Tap(g, 186, j == z ? 470 : 330);
                Verify(g.page == Expedition.Field, "bind altar");
            }
            int keys = old.keys;
            Tap(g, 216, 630);
            Verify(g.bossOut, "guardian summoned");
            Step(g, 82);
            Tap(g, 207, 760);
            Draw(g);
            g.safe = 999;
            for (int f = 0; f < 1200 && g.page == Expedition.Field; f++)
            {
                Step(g, 1);
                if (f % 17 == 0) Draw(g);
            }
            if (g.page == Expedition.Field)
            {
                foreach (var enemy in g.enemies)
                    if (enemy.hp > 0 && enemy.boss) { enemy.hp = 1; enemy.x = g.px + 34; enemy.y = g.py; }
                Step(g, 240);
            }
            Draw(g);
            Verify(g.page == Expedition.Result && g.success && old.depth == depth && g.pendingFloor == depth, "clear restores original progress");
            Verify(old.OwnsPrize(z) && old.OwnsPrize(3) && !old.OwnsPrize(4) && old.relicTimes[z] > 0 &&
                old.relicDust == 6 + 2 * z && old.keys == keys + 1, "three seals award");
            Verify(old.artTimes[z * 6 + 2 * z + (z == 1 ? 1 : 0)] == old.relicTimes[z], "boss art record");
            g.Finish(true);
            Verify(old.keys == keys + 1 && old.relicDust == 6 + 2 * z, "single settlement");
            Tap(g, 130, 761);
            Verify(g.page == Expedition.Home && g.floor == depth, "return from ruin");
            old.hasLodge = true;
            Tap(g, 48, 422);
            Tap(g, 315, 751);
            Tap(g, 312, 760);
            Tap(g, 163 + z * 102, 651);
            Verify(old.lodgeSky == z + 1, "earned scenery");
            Tap(g, 111, 743);
            Draw(g);
            Verify(g.hitCount == 1, "photo mode");
            Tap(g, 174, 445);
            Draw(g);
            Verify(g.hitCount >= 6 && old.lodgeSky == z + 1, "tap restores controls");
        }
    }

    private static void LodgeChecks()
    {
        var data = new Journal { depth = 13, furnishings = null, cupboard = null, finishes = null };
        var g = new Expedition();
        g.Init(data, 10021, 0);
        Verify(data.Valid() && !data.hasLodge && data.furnishings.Length == 48 && data.finishes.Length == 48 &&
            data.cupboard.Length == 25 && data.depth == 13, "pre-housing journal migration");
        data.stock[0] = 2;
        data.stock[1] = 6;
        data.stock[2] = 5;
        data.pinned = 1;
        int atk = g.Attack(), hp = g.Health();
        Tap(g, 48, 422);
        Tap(g, 315, 751);
        Verify(g.page == Expedition.Lodge, "enter home from camp");
        Tap(g, 216, 762);
        Step(g, 24);
        Tap(g, 285, 515);
        Verify(!data.hasLodge && data.stock[0] == 2 && data.stock[1] == 6, "respect ring reservation");
        data.stock[0] = 4;
        Tap(g, 216, 521);
        Tap(g, 216, 762);
        Tap(g, 8, 400);
        Verify(!data.hasLodge && data.stock[0] == 4, "tap away from construction confirmation");
        Tap(g, 216, 762);
        Tap(g, 285, 515);
        Verify(data.hasLodge && data.stock[0] == 2 && data.stock[1] == 5 && data.finishes[0] == 1 &&
            data.finishes[46] == 1 && data.cupboard[18] == 1, "confirm blue castle once");
        Verify(data.furnishings[18] == 22 && data.furnishings[37] == 11, "mirrored lamp and window");
        Tap(g, 296, 596);
        Tap(g, 216, 297);
        Tap(g, 311, 761);
        Tap(g, 285, 515);
        Verify(data.stock[2] == 3 && data.furnishings[14] == 4, "craft and place shelf");
        Tap(g, 216, 297);
        Tap(g, 153, 759);
        Tap(g, 311, 761);
        Verify(data.stock[2] == 3 && data.furnishings[14] == 20, "flip is free");
        Tap(g, 216, 297);
        Tap(g, 58, 759);
        Verify(data.cupboard[3] == 1 && data.furnishings[14] == 0, "return item to storage");
        Tap(g, 296, 596);
        Tap(g, 216, 361);
        Tap(g, 311, 761);
        Verify(data.cupboard[3] == 0 && data.stock[2] == 3 && data.furnishings[28] == 4, "reuse stored furniture");
        Verify(data.Valid() && g.Attack() == atk && g.Health() == hp, "decoration leaves combat stats intact");
        g.Back();
        Draw(g);
        Verify(g.page == Expedition.Camp, "return to camp");
        data.furnishings[10] = -4;
        data.furnishings[11] = 16;
        data.cupboard[21] = 99;
        data.finishes[0] = -1;
        data.finishes[1] = 4;
        data.furnishings[37] = -6;
        data.furnishings[8] = 11;
        data.InitLodge();
        Verify(data.cupboard[21] == 1 && data.finishes[0] == 0 && data.finishes[1] == 0 &&
            data.furnishings[37] == 0 && data.furnishings[8] == 0 && data.furnishings[28] == 4 &&
            data.furnishings[10] == 0 && data.furnishings[11] == 0, "repair only invalid slots");
    }

    private static void CampChecks()
    {
        var legacy = new Journal { depth = 13, gold = 789, buildings = null, lessons = null };
        var g = new Expedition();
        g.Init(legacy, 10021, 0);
        Verify(legacy.Valid() && g.CampLevel() == 0 && g.save.gold == 789 && g.floor == 13, "camp migration");
        Tap(g, 48, 422);
        Verify(g.page == Expedition.Camp, "home camp access");
        g.save.stock[0] = 4;
        g.save.pinned = 1;
        Tap(g, 216, 630);
        Verify(g.CampLevel() == 0 && g.save.stock[0] == 4, "a ring reserves copper");
        g.save.pinned = 0;
        Tap(g, 216, 630);
        Verify(g.CampLevel() == 1 && g.save.stock[0] == 1, "one build and one charge");
        int atk = g.Attack(), hp = g.Health();
        g.save.stock[1] = 80;
        Tap(g, 217, 389);
        Tap(g, 177, 634);
        Tap(g, 177, 634);
        Verify(g.Attack() == atk + 4 && g.save.stock[1] == 78, "weapon training capped by hall");
        Tap(g, 334, 381);
        Tap(g, 214, 635);
        Verify(g.Health() == hp + 40 && g.save.stock[1] == 76, "armor training");
        g.save.stock[0] = g.save.stock[2] = g.save.embers = 100;
        Tap(g, 212, 302);
        Tap(g, 219, 618);
        for (int p = 0; p < 3; p++)
        {
            Tap(g, 168 + p * 95, 381);
            Tap(g, 129, 621);
            Tap(g, 316, 635);
            Verify(g.save.spirit == p + 1 && g.save.lessons[p + 2] == 1, "spirit trains and joins");
        }
        Tap(g, 352, 307);
        for (int level = 0; level < 6; level++) Tap(g, 221, 626);
        Verify(g.save.buildings[2] == 5 && g.CampLevel() == 7, "cart shed cap");
        Tap(g, 216, 762);
        Tap(g, 215, 220);
        Tap(g, 215, 760);
        Verify(g.page == Expedition.Depot && g.save.depth == 13, "previous delivery required");
        Tap(g, 215, 131);
        Tap(g, 215, 761);
        Verify(g.mode == Expedition.Escort && g.page == Expedition.Field && g.hull == 175, "freight mode");
        g.steam = 100;
        g.hull = 60;
        Tap(g, 216, 682);
        Verify(g.steam < 25 && g.hull >= 81, "horn spends charge and repairs " + g.steam + "/" + g.hull + " on page " + g.page);
        g.Finish(true);
        Verify(!g.success && g.save.keys == 0 && g.pendingFloor == 13 && g.save.railWins == 0, "cannot skip route");
        Tap(g, 308, 651);
        Verify(g.page == Expedition.Depot && g.floor == 13, "return from freight");
        g.Back();
        g.Back();
        Tap(g, 384, 422);
        Verify(g.page == Expedition.Depot, "direct depot shortcut");
        Tap(g, 215, 402);
        Tap(g, 215, 753);
        g.clock = 90;
        Step(g, 2);
        Verify(g.page == Expedition.Result && !g.success && g.save.railStars == 0, "express deadline");
        g.Begin(Expedition.Escort, 13, false);
        g.hull = 0;
        Step(g, 2);
        Verify(!g.success && g.page == Expedition.Result && g.save.railWins == 0, "cart loss");
        for (int line = 0; line < 3; line++)
        {
            for (int k = 0; k < 3; k++)
            {
                g.railLine = line;
                g.express = k == 0;
                int oldKeys = g.save.keys, oldStars = g.save.embers, copper = g.save.stock[0];
                g.Begin(Expedition.Escort, 13, false);
                // Exercise both stamps in reverse order and the no-repeat reward.
                g.travelled = 1152;
                g.broken = 3;
                g.bossDead = true;
                g.Finish(true);
                g.Finish(true);
                Draw(g);
                Verify(g.success && g.save.keys == oldKeys + (k == 2 ? 0 : 1) &&
                    g.save.embers == oldStars + (1 + line) * (k == 0 ? 2 : 1) &&
                    g.save.stock[0] == copper + (4 + line * 2) * (k == 0 ? 2 : 1), "route reward exactly once");
            }
        }
        Verify(g.save.railStars == 63 && g.save.railWins == 9 && g.save.depth == 13, "route stamps and depth");
        g = Start();
        g.Begin(Expedition.Escort, 1, false);
        for (int i = 0; i < 4000 && g.page != Expedition.Result && !g.bossOut; i++)
        {
            if (g.page == Expedition.Choice) g.Pick(0);
            if (g.page == Expedition.Field)
            {
                bool docked = g.AtStation();
                g.axisX = ((docked ? g.seamX[g.broken] : g.cartX) - g.px) / 30;
                g.axisY = ((docked ? g.seamY[g.broken] : g.cartY - 70) - g.py) / 30;
            }
            Step(g, 1);
            if (i % 53 == 0) Draw(g);
        }
        Verify(g.broken == 3 && g.bossOut && g.travelled >= 1152 && g.hull > 0, "mobile escort to guardian");
        g = Start();
        Tap(g, 390, 37);
        Tap(g, 216, 670);
        Tap(g, 216, 501);
        Verify(g.page == Expedition.Cloud && !g.cloudBusy && g.cloudRequest == 0, "guest stays local pending consent");
        Tap(g, 216, 646);
        Verify(g.cloudBusy && g.cloudRequest == Expedition.NewVault, "create only after explicit confirmation");
        g.Back();
        Verify(g.page == Expedition.Cloud, "block navigation during cloud operation");
        g.VaultReady("EXAMPLE", 1, new Journal(), true);
        for (int i = 0; i < 5; i++)
        {
            g.save.language = i;
            g.save.largeText = true;
            Draw(g);
        }
        Tap(g, 317, 621);
        g.Back();
        Verify(!g.cloudBusy && g.cloudRevision == 1 && g.cloudRequest == 0, "cancel restore");
        Tap(g, 125, 617);
        Tap(g, 216, 656);
        Verify(g.cloudRequest == Expedition.WriteVault, "manual upload");
        g.VaultDone(409);
        Verify(!g.cloudBusy && g.cloudRevision == 1, "conflicts keep old preview");
        Tap(g, 215, 770);
        Tap(g, 215, 650);
        Verify(g.cloudRequest == Expedition.EraseVault, "confirmed delete");
        g.VaultClosed(true);
        Verify(g.cloudCode == "" && g.cloudRevision == 0 && g.save.language == 4, "clear session only");
        g.Back();
        Verify(g.page == Expedition.Options, "leave account page");
        g = Start();
        g.save.prologuePending = true;
        g.page = Expedition.Story;
        Tap(g, 378, 765);
        Verify(g.page == Expedition.Cloud && !g.automatic, "sign-in before first tutorial");
        Tap(g, 218, 497);
        Verify(!g.cloudBusy && g.cloudRevision == 0, "cannot upload an empty story");
        g.Back();
        Verify(g.page == Expedition.Story && !g.automatic, "restore paused story");
        g = Start();
        g.save.language = 1;
        for (int line = 0; line < 3; line++)
        {
            g.railLine = line;
            g.Begin(Expedition.Escort, 1, false);
            Step(g, 5);
            Draw(g);
            g.PauseGame();
            Draw(g);
            g.Finish(false);
            Draw(g);
        }
    }

    public static void Main()
    {
        ThreeGates();
        StarProgress();
        StarCompanions();
        StarTrials();
        StarMenus();
        RingBookAndMarket();
        CrystalAndDraft();
        Guardians();
        AttackArtwork();
        SkillGestures();
        SkillArtwork();
        OwnedEquipment();
        DepthBalance();
        StageRides();
        CavernCycle();
        Strata();
        CombatPacing();
        WorkshopAndSkills();
        ScoreRouting();
        Preferences();
        CampChecks();
        LodgeChecks();
        HuntChecks();
        VisualChecks();
        HomeLayout();
        HomeControls();
        NavigationAndDismissal();
        WeaponCopies();
        ScrollInventory();
        ShopAndProfile();
        GearAndTouch();
        Startup();
        RailStartup();
        StoryFlow();
        VerifyVeinMap();
        InterfaceMotion();
        FirstLaunch();
        Character();
        Controls();
        Progression();
        Mining();
        Runs();
        SoundEvents();
        HeroMeters();
        IdleRewards();
        int rows = (Glyphs.Characters.Length + Glyphs.Columns - 1) / Glyphs.Columns;
        Verify(Glyphs.Characters.Length == Glyphs.Advance.Length && Glyphs.Top + rows * Glyphs.Cell <= 1808 &&
            Glyphs.Columns * Glyphs.Cell <= 2048, "interface type fits before the inventory sprites");
        Verify(Glyphs.Characters[0] == ' ' && Array.TrueForAll(Glyphs.Advance, a => a > 0 && a <= 132),
            "interface glyphs have a valid advance");
        Verify(Glyphs.Advance[Glyphs.Characters.IndexOf('1')] < Glyphs.Advance[Glyphs.Characters.IndexOf('8')],
            "display counters use the correct glyph metrics");
        foreach (char mark in ",./×万億")
            Verify(Glyphs.Characters.IndexOf(mark) > 0, "counter glyph present: " + mark);
        Console.WriteLine("PASS: " + checks + " checks, " + frames + " draws, peak " + peak + " quads");
    }
}
