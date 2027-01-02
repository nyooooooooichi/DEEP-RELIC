using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // The camera moves with the player. Board overlays stay in 432 x 820 screen space.
        public float zoom = 1;
        private bool worldPass = false;
        public float ScreenX(float x)
        {
            return cave > 0 ? x : 216 + (x - px) * zoom;
        }

        public float ScreenY(float y)
        {
            return cave > 0 ? y : 440 + (y - py) * zoom;
        }

        // The renderer, elevator and collapsing tiles use the same room index.
        // Blue, green, violet, forge, observatory and the guardian's treasury.
        public string[] floorTextures = new string[] { "SapphireHall", "JadeGarden", "AmethystHall", "EmberForge", "StarCourt", "SunVault" };

        public int FloorScene()
        {
            if (cave > 0) return cave == 2 ? 5 : cave == 3 ? 1 : 0;
            if (mode == RelicHunt) return region == 0 ? 1 : region == 1 ? 3 : 4;
            if (mode == Escort) return railLine == 1 ? 4 : railLine == 2 ? 3 : 0;
            if (mode == Gates) return gateKind == 3 ? 4 : gateKind == 2 ? 2 : gateKind == 1 ? 3 : 0;
            if (mode == Daily) return 3;
            if (mode == Weekly || mode == Rush) return 4;
            return mode == Normal || mode == Hard ? (Mathf.Max(1, floor) - 1) % 5 : 0;
        }

        public const int FloorInsetX = 17, FloorInsetY = 34;

        public float ParallaxX()
        {
            return IsBoard() && cave == 0 ? Mathf.Clamp((216 - px) * 0.016f, -16, 16) : 0;
        }

        public float ParallaxY()
        {
            return IsBoard() && cave == 0 ? Mathf.Clamp((440 - py) * 0.029f, -33, 33) : 0;
        }

        private bool Visible(float x, float y, float extra)
        {
            return Mathf.Abs(ScreenX(x) - 216) < 216 + extra && Mathf.Abs(ScreenY(y) - 410) < 410 + extra;
        }

        private float[] propX = new float[120], propY = new float[120];
        private int[] props = new int[120];
        private float[] dropX = new float[512], dropY = new float[512];
        private int[] drops = new int[512], dropValue = new int[512], dropCount = new int[512];
        private float[] dropAge = new float[512];
        private int recovered = 0;
        private bool[] attracted = new bool[512];
        private int dropIndex = 0;
        public int[] oreBuff = new int[5];
        public float magnet = 0, levelRest = 0, endSlow = 0;
        private int[] oreTints = new int[] { 0xff8142, 0x75eaff, 0xffdd44, 0xff699f, 0xae80ff };
        private string[] oreSpells = new string[] { "炎上", "凍結", "落雷", "吸血", "引き寄せ" };
        private int[] gemTint = new int[] { 0x5dbdff, 0x52ffa4, 0xd786ff, 0xffd643 };
        private int[] gemXP = new int[] { 1, 5, 20, 50 };
        private int[] strataXP = new int[] { 1, 4, 12, 35 };
        private bool captainSent = false;
        private float nextHorde = 0;
        private int completed = 0;
        public int[] dealt = new int[35];
        private int sourceId = 0;

        private void ClearTransients()
        {
            for (int i = 0; i < drops.Length; i++) drops[i] = 0;
            magnet = endSlow = beamTime = beamTick = 0;
            for (int i = 0; i < life.Length; i++) life[i] = 0;
        }

        private void ResetRun()
        {
            for (int i = 0; i < abilities.Length; i++) abilities[i] = 0;
            for (int i = 0; i < slots.Length; i++) slots[i] = -1;
            for (int i = 0; i < dealt.Length; i++) dealt[i] = 0;
            for (int i = 0; i < oreBuff.Length; i++) oreBuff[i] = 0;
            levelRest = 0;
            statsOpen = false;
        }

        private void ResetStage()
        {
            zoom = 0.80f;
            clock = 0;
            floorKills = 0;
            captainSent = offered = false;
            nextHorde = 8;
            // Retries share a layout during a rotation. Keep the random stream used by loot separate.
            int beforeLayout = seed;
            if (IsTrial()) seed = 1 + (mode == Daily ? 100003 + trialDay % 100000 : 300007 + WeekOf(trialDay) % 100000);
            // A jittered grid leaves the spawn and every passage open.
            for (int i = 0; i < props.Length; i++)
            {
                int col = i % 10, row = Mathf.FloorToInt(i / 10f);
                propX[i] = -953 + col * 251 + Roll(86);
                propY[i] = -835 + row * 220 + Roll(75);
                props[i] = i % 11 == 5 ? 5 : i % 7 == 1 ? 4 : 1 + Roll(3);
                if (Dist(propX[i], propY[i], px, py) < 120) props[i] = 0;
            }
            props[0] = 2; propX[0] = 343; propY[0] = 535;
            props[1] = 3; propX[1] = 55; propY[1] = 274;
            LaySeams();
            if (IsTrial()) seed = beforeLayout;
        }

        private void WalkMap()
        {
            if (cave > 0) return;
            for (int i = 0; i < props.Length; i++)
            {
                int prop = props[i];
                if (prop == 0) continue;
                float x = propX[i], y = propY[i];
                float d = Dist(x, y, px, py);
                if (prop == 1)
                {
                    if (d < 36 && d > 0) { px = x + (px - x) * 36 / d; py = y + (py - y) * 36 / d; }
                    continue;
                }
                if (d > (prop == 3 ? 61 : 46)) continue;
                if (prop == 5 && hp >= maximum) continue;
                props[i] = 0;
                Burst(x, y, prop == 3 ? Aqua : Gold, 10);
                if (prop == 3)
                {
                    sourceId = 31;
                    Nova(x, y, 190, Attack() * 4, 260, Aqua, Sunburst);
                    Sound(30);
                }
                else if (prop == 5)
                {
                    hp = Mathf.Min(maximum, hp + maximum * 0.22f);
                    Sound(13);
                    Fx(0, x, y, 0, -40, 20, Aqua, 0.8f, "HP +22%");
                }
                else
                {
                    if (mode != Gates && mode != Escort && mode != RelicHunt) runGold += prop == 4 ? 45 : 8;
                    Sound(prop == 4 ? 22 : 24);
                    if (prop == 4)
                    {
                        Drop(x + 9, y, 5);
                        if (IsTrial() || mode == Gates || mode == Escort || mode == RelicHunt) Tell("隠し宝箱   結晶を回収");
                        else { runBooks++; Tell("隠し宝箱   強化本 +1"); }
                    }
                    if (!StrataMode()) Drop(x, y, prop == 4 ? 3 : 2);
                }
            }
        }

        // Merge two loose crystals under pool pressure. Only contact pays XP.
        private int DropSlot()
        {
            int first = -1, second = -1;
            for (int i = 0; i < drops.Length; i++)
            {
                int at = dropIndex;
                dropIndex = (dropIndex + 1) % drops.Length;
                if (drops[at] == 0) return at;
                if (drops[at] == 5) continue;
                if (first < 0) first = at;
                else if (second < 0) second = at;
            }
            if (second < 0) return drops[dropIndex] == 5 ? dropIndex : (dropIndex + 1) % drops.Length;
            dropValue[second] += dropValue[first];
            dropCount[second] += dropCount[first];
            drops[second] = Mathf.Max(drops[first], drops[second]);
            return first;
        }

        private void Drop(float x, float y, int type)
        {
            int at = DropSlot();
            dropX[at] = x; dropY[at] = y; drops[at] = type;
            dropValue[at] = type == 5 ? 0 : StrataMode() ? strataXP[type - 1] : gemXP[type - 1];
            dropCount[at] = type == 5 ? 0 : 1;
            dropAge[at] = 0;
            attracted[at] = false;
        }

        private void Collect(float dt, bool sweep = false)
        {
            magnet -= dt;
            float reach = Wearing(3) ? 136 : 96;
            for (int i = 0; i < drops.Length; i++)
            {
                int type = drops[i];
                if (type == 0) continue;
                dropAge[i] += dt;
                if (dropAge[i] < (sweep ? 0.09f : 0.26f)) continue;
                float x = dropX[i], y = dropY[i], d = Dist(x, y, px, py);
                if (type == 5 && sweep) continue;
                if ((type != 5 && (sweep || magnet > 0)) || d <= reach) attracted[i] = true;
                if (!attracted[i]) continue;
                if (d > 19)
                {
                    float step = Mathf.Min(1, dt * (sweep ? 1100 + d * 16 : 460 + d * 3) / d);
                    dropX[i] += (px - x) * step;
                    dropY[i] += (py - y) * step;
                    continue;
                }
                drops[i] = 0;
                if (type == 5)
                {
                    if (StrataMode()) chargeTime = Mathf.Max(6, chargeTime);
                    magnet = Mathf.Max(3, magnet);
                    Sound(38);
                    continue;
                }
                xp += dropValue[i];
                recovered += dropCount[i];
                if (mode == Gates) ChargeLantern(dropCount[i]);
                ChargeSpirit(2 * dropCount[i]);
                Sound(type >= 3 ? 23 : 37);
                if (type >= 3) Fx(0, px, py - 35, 0, -46, 17, gemTint[type - 1], 0.73f, "+" + dropValue[i] + " XP");
                if (type > 1 || recovered % 4 == 1) Fx(5, ScreenX(px), ScreenY(py), 0, 0, 9, gemTint[type - 1], 0.43f);
            }
        }

        private void NextStage()
        {
            if (floor % 5 == 0)
            {
                ClearField();
                portal = 0;
                Spawn(true);
                return;
            }
            if (trainingRun) { Finish(true); return; }
            // Settle this floor once, but keep the player's controls, run stats and loadout.
            int gained = AwardKeys();
            runGold += 100 + 10 * floor;
            runBooks += mode == Hard ? 4 : 2;
            completed++;
            floor++;
            pendingFloor = floor;
            save.depth = Mathf.Max(save.depth, floor);
            changed = true;
            hp = Mathf.Min(maximum, hp + maximum * 0.25f);
            safe = 1.2f;
            intro = 1.45f;
            ResetStage();
            portal = 0;
            magnet = StrataMode() ? 0 : 2;
            Tell("地下 " + floor + " 階" + (gained > 0 ? "   カギ +" + gained : "") + "   HP +25%");
        }

        private void Horde()
        {
            int alive = 0;
            for (int i = 0; i < enemies.Length; i++) if (enemies[i].hp > 0) alive++;
            int cap = cave > 0 ? 5 : Mathf.Min(260, 64 + 28 * ((floor - 1) % 5) + Mathf.FloorToInt(clock * 1.4f));
            if (mode == Practice) cap = 180;
            if (mode == RelicHunt) cap = bossOut ? 16 + region * 4 : 52 + 10 * region;
            if (cave == 0 && !captainSent && (clock >= 21 || (StrataMode() && broken * 2 >= required)))
            {
                Spawn(false, true);
                captainSent = true;
                Tell("中ボス出現！");
                Sound(20);
            }
            if (cave == 0 && clock >= nextHorde)
            {
                packAngle = Roll(36) * 0.174533f;
                int size = Mathf.Min(cap - alive, 17 + ((floor - 1) % 5) * 6 + Mathf.Min(floor, 12));
                // One wave on the guardian floor leaves a path open behind the player.
                bool surge = floor % 5 == 0 && nextHorde == 20 && mode != Practice && mode != RelicHunt;
                if (surge) size = Mathf.Min(cap - alive, 150);
                if (size > 0) Sound(7);
                for (int i = 0; i < size; i++) Spawn(false, false, surge ? i % 48 : i);
                nextHorde += 12;
                spawn = 0.52f;
            }
            else
            {
                if (alive < cap) Spawn(false);
                // A fresh deep-floor start has no skills yet. Pack pressure rises as the run develops.
                float tempo = Mathf.Max(0.105f, 0.32f - Mathf.Min(8, floor - 1) * 0.034f);
                if (mode == RelicHunt) tempo = bossOut ? 0.82f : 0.32f - region * 0.045f;
                if (StrataMode()) tempo = Mathf.Max(tempo, 0.25f - Mathf.Min(1, elapsed / 65f) * 0.145f);
                spawn = cave > 0 ? 3.3f : tempo;
            }
        }
    }
}
