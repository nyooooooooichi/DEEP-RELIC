using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Persistent per-floor deposits. Ordinary caves keep their own timed mining rules.
        public float[] seamX = new float[72], seamY = new float[72], integrity = new float[72];
        private float[] splitAt = new float[72];
        private int[] twins = new int[72];
        public int broken = 0, required = 0, focus = -1, drilling = -1;
        private int fuse = -1, lastSeam = -1, lastBlast = 0;
        private float fuseTime = 0, pulseTime = 0, shockAge = 1, chargeTime = 0, landing = 0;
        public float fall = 0;
        private const float FallDuration = 2.72f;

        public bool StrataMode()
        {
            return mode == Normal || mode == Hard || mode == Gates || mode == Escort || IsTrial();
        }

        private int Milestone()
        {
            if (!StrataMode()) return Mathf.Min(310, 90 + 16 * (level - 1));
            return Mathf.Min(520, 90 + 30 * (level - 1));
        }

        // Five-floor expeditions have a rising quota. Extra deposits remain available
        // as weapons during guardian fights. No clock can force or delay a descent.
        public int Quota(int depth)
        {
            return 16 + 4 * ((depth - 1) % 5) + Mathf.Min(12, 2 * Mathf.FloorToInt((depth - 1) / 5f));
        }

        private string[] strataNames = new string[] { "通常層", "加速層", "硬晶層", "爆裂層", "混合層" };

        // Keep pairs predictable. Isolated colored crystals reward a change of route.
        public int SeamKind(int i)
        {
            if (twins[i] >= 0 || (i + floor) % 4 != 0) return 0;
            int layer = (IsTrial() || mode == Gates) ? 4 : (floor - 1) % 5;
            return layer == 4 ? 1 + i % 3 : layer;
        }

        private int SeamHits(int i)
        {
            return SeamKind(i) == 2 ? 6 : 4;
        }

        private int SeamColor(int i)
        {
            int kind = SeamKind(i);
            if (i == buried && buried >= 0) return 0xffcf55;
            if (StarSeam(i)) return 0xffbaef;
            return twins[i] >= 0 ? 0xffbd46 : kind == 1 ? 0x71ff88 : kind == 2 ? 0xd3a2ff : kind == 3 ? 0xff755d : 0x51f9ff;
        }

        private void LaySeams()
        {
            buried = -1;
            chartOpen = false;
            pinnedSeam = chartChoice = -1;
            broken = 0;
            required = mode == Gates ? GateQuota(gateKind) : IsTrial() ? TrialSeams() : Quota(floor);
            drilling = focus = lastSeam = fuse = -1;
            pulseTime = chargeTime = fall = landing = 0;
            shockAge = 1;
            lastBlast = 0;
            if (!StrataMode()) return;
            for (int i = 0; i < seamX.Length; i++)
            {
                int row = Mathf.FloorToInt(i / 9f);
                seamX[i] = -896 + 278 * (i % 9) + Roll(69) - 34;
                seamY[i] = -736 + 336 * row + Roll(91) - 45;
                integrity[i] = 1;
                twins[i] = -1;
                if (i % 9 == (row + floor - 1) % 7 + 1)
                {
                    twins[i] = i - 1;
                    twins[i - 1] = i;
                }
            }
            // A visible first target and a linked pair within reach of the spawn.
            if (floor == 1)
            {
                seamX[31] = 328; seamY[31] = 302;
                seamX[32] = 537; seamY[32] = 204;
                seamX[30] = 66; seamY[30] = 238;
                seamX[40] = 165; seamY[40] = 629;
            }
            for (int i = 0; i < props.Length; i++)
            {
                if (props[i] == 3) props[i] = 0;
                if (props[i] == 0) continue;
                for (int j = 0; j < seamX.Length; j++)
                    if (Dist(propX[i], propY[i], seamX[j], seamY[j]) < 95) props[i] = 0;
            }
            FindSeam();
            PlaceCache();
        }

        private void FindSeam()
        {
            if (mode == Escort) { focus = broken < required ? broken : -1; return; }
            float best = 5000;
            focus = -1;
            for (int i = 0; i < integrity.Length; i++)
            {
                if (integrity[i] <= 0 || fuse == i) continue;
                float d = Dist(px, py, seamX[i], seamY[i]);
                if (d < best) { best = d; focus = i; }
            }
        }

        private void BreakSeam(int i, bool linked)
        {
            if (integrity[i] <= 0) return;
            if (pinnedSeam == i || pinnedSeam == twins[i]) pinnedSeam = -1;
            float x = seamX[i], y = seamY[i];
            integrity[i] = 0;
            splitAt[i] = boardTime;
            broken++;
            runVeins++;
            if (i == buried && save.relicDust < 99999999)
            {
                save.relicDust++;
                changed = true;
                Sound(22);
                Tell("遺晶 +1   遺物探査で強化に使おう");
            }
            if (mode == Gates) ChargeLantern(25);
            if (mode == Escort) LoadOre();
            ChargeSpirit(StarSeam(i) ? 100 : 20);
            if (StarSeam(i)) magnet = Mathf.Max(magnet, 3);
            int kind = SeamKind(i);
            int award = kind == 2 ? 24 : 10;
            xp += award;
            if (kind == 1) chargeTime = 9;
            if (mode != Escort) runGold += 8 + Mathf.Min(25, floor);
            lastSeam = i;
            shockAge = 0;
            sourceId = 31;
            int before = down;
            int accent = SeamColor(i);
            // A fissure strikes enemies caught over the seam, including the guardian.
            Nova(x, y, kind == 3 ? 345 : linked ? 285 : 218, Attack() * (kind == 3 ? 12 : linked ? 9 : 6), 290, accent, Sunburst);
            lastBlast = down - before;
            Burst(x, y, accent, 26);
            Fx(5, ScreenX(x), ScreenY(y), 0, 0, 9, accent, 0.52f);
            string result = StarSeam(i) ? "星脈解放" : linked ? "連鎖破壊" : kind == 1 ? "採掘加速" : kind == 2 ? "硬晶破壊" : kind == 3 ? "爆裂" : "鉱脈破壊";
            Fx(0, x, y - 58, 0, -46, 18, kind > 0 || linked ? accent : White, 0.89f, result + "  +" + award + " XP");
            quake = linked ? 7 : 5;
            hitStop = 0.057f;
            Sound(linked ? 61 : 60);
            safe = Mathf.Max(safe, broken >= required && !bossOut ? 0.75f : 0.38f);
            drilling = -1;
            pulseTime = 0;
            int paired = twins[i];
            if (!linked && paired >= 0 && integrity[paired] > 0)
            {
                fuse = paired;
                fuseTime = 0.48f;
            }
            if (broken >= required && !bossOut)
            {
                portal = 0;
                danger = 0;
            }
            FindSeam();
        }

        private void CutSeam(float dt)
        {
            if (!StrataMode() || cave > 0 || bossDead || (fuse < 0 && broken >= required && !bossOut) || (mode == Escort && !AtStation())) return;
            if (fuse >= 0)
            {
                fuseTime -= dt;
                if (fuseTime <= 0)
                {
                    int other = fuse;
                    fuse = -1;
                    BreakSeam(other, true);
                }
                return;
            }
            if (drilling >= 0 && Dist(px, py, seamX[drilling], seamY[drilling]) > 145)
            {
                drilling = -1;
                pulseTime = 0;
            }
            if (drilling < 0)
            {
                FindSeam();
                if (focus < 0 || Dist(px, py, seamX[focus], seamY[focus]) > 115) return;
                drilling = focus;
                pulseTime = 0.23f;
            }
            int i = drilling;
            float x = seamX[i], y = seamY[i];
            pulseTime -= dt * (1 + (mode == Gates ? 0.08f * save.gateRanks[1] : 0) + (Wearing(2) ? 0.12f : 0) + Mathf.Min(0.38f, (Attack() - 100) * 0.002f) + (chargeTime > 0 ? 0.65f : 0));
            if (pulseTime > 0) return;
            pulseTime = 0.57f;
            float cut = 1f / SeamHits(i);
            if (integrity[i] <= cut + 0.001f)
            {
                BreakSeam(i, false);
                return;
            }
            integrity[i] -= cut;
            Burst(x, y - 12, Gold, 8);
            Sound(59);
            quake = Mathf.Max(quake, 1.4f);
        }

        private void StartFall()
        {
            fall = 0.001f;
            portal = danger = 0;
            drilling = fuse = -1;
            stick = false;
            holding = -1;
            axisX = axisY = 0;
            hitCount = 0;
            toast = 0;
            Sound(62);
        }

        private void FallStep(float dt)
        {
            if (fall < 0.48f) Collect(dt, true);
            fall += dt;
            boardTime += dt;
            if (fall < FallDuration) return;
            fall = 0;
            Sound(63);
            if (bossDead)
            {
                EnterCave(2);
            }
            else if (trainingRun)
            {
                Finish(true);
                return;
            }
            else
            {
                ClearField();
                NextStage();
            }
            safe = 2.2f;
            landing = 0.72f;
            hitStop = 0;
            quake = 6;
            levelRest = Mathf.Max(levelRest, 1.35f);
            Burst(px, py, Gold, 28);
            Fx(2, px, py, 0, 0, 183, Aqua, 0.48f);
        }
    }
}
