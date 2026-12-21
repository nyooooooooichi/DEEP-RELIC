using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Persistent per-floor deposits. Ordinary caves keep their own timed mining rules.
        public float[] seamX = new float[42], seamY = new float[42], integrity = new float[42];
        private float[] splitAt = new float[42];
        private int[] twins = new int[42];
        public int broken = 0, required = 0, focus = -1, drilling = -1;
        private int fuse = -1, lastSeam = -1, lastBlast = 0;
        private float fuseTime = 0, pulseTime = 0, shockAge = 1, chargeTime = 0, landing = 0;
        public float fall = 0;
        private const float FallDuration = 2.72f;

        public bool StrataMode()
        {
            return mode == Normal || mode == Hard;
        }

        private int Milestone()
        {
            if (!StrataMode()) return Mathf.Min(310, 90 + 16 * (level - 1));
            if (level < 4) return 2 * level + 1;
            return Mathf.Min(16, 10 + (level - 4) * 3);
        }

        private void LaySeams()
        {
            broken = 0;
            required = 8 + 2 * ((floor - 1) % 5);
            drilling = focus = lastSeam = fuse = -1;
            pulseTime = chargeTime = fall = landing = 0;
            shockAge = 1;
            lastBlast = 0;
            if (!StrataMode()) return;
            for (int i = 0; i < seamX.Length; i++)
            {
                int row = Mathf.FloorToInt(i / 7f);
                seamX[i] = -622 + 274 * (i % 7) + Roll(69) - 34;
                seamY[i] = -451 + 352 * row + Roll(91) - 45;
                integrity[i] = 1;
                twins[i] = -1;
                if (i % 7 == (row + floor - 1) % 5 + 1)
                {
                    twins[i] = i - 1;
                    twins[i - 1] = i;
                }
            }
            // A visible first target and a linked pair within reach of the spawn.
            if (floor == 1)
            {
                seamX[17] = 328; seamY[17] = 302;
                seamX[18] = 537; seamY[18] = 204;
                seamX[16] = 66; seamY[16] = 238;
                seamX[24] = 165; seamY[24] = 629;
            }
            for (int i = 0; i < props.Length; i++)
            {
                if (props[i] == 3) props[i] = 0;
                if (props[i] == 0) continue;
                for (int j = 0; j < seamX.Length; j++)
                    if (Dist(propX[i], propY[i], seamX[j], seamY[j]) < 95) props[i] = 0;
            }
            FindSeam();
        }

        private void FindSeam()
        {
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
            float x = seamX[i], y = seamY[i];
            integrity[i] = 0;
            splitAt[i] = boardTime;
            broken++;
            xp++;
            runGold += 15 + floor;
            lastSeam = i;
            shockAge = 0;
            sourceId = 31;
            int before = down;
            int accent = linked ? 0xffba3a : 0x59fff2;
            // A fissure strikes enemies caught over the seam, including the guardian.
            Nova(x, y, linked ? 285 : 218, Attack() * (linked ? 9 : 6), 290, accent, Sunburst);
            lastBlast = down - before;
            Burst(x, y, accent, 26);
            Fx(5, ScreenX(x), ScreenY(y), 0, 0, 9, accent, 0.52f);
            Fx(0, x, y - 58, 0, -46, 21, linked ? Gold : White, 0.84f, linked ? "連鎖破壊！" : "鉱脈破壊！");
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
            if (!StrataMode() || cave > 0 || bossDead || (fuse < 0 && broken >= required && !bossOut)) return;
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
            pulseTime -= dt * (1 + Mathf.Min(0.38f, (Attack() - 100) * 0.002f) + (chargeTime > 0 ? 0.65f : 0));
            if (pulseTime > 0) return;
            pulseTime = 0.57f;
            if (integrity[i] <= 0.251f)
            {
                BreakSeam(i, false);
                return;
            }
            integrity[i] -= 0.25f;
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
