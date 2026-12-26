using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed class GuardianZone
    {
        public int kind, rank;
        public float x, y, radius, wait, warning, span, left;
    }

    // One guardian per arena. The telegraphs and collisions use the same world coordinates.
    public sealed partial class Expedition
    {
        private const int Crystal = 0, Eclipse = 1, Scarab = 2, Glacier = 3, Briar = 4, Hydra = 5,
            Cinder = 6, Revenant = 7, Mirage = 8, Storm = 9, Gravity = 10, Burrow = 11;
        public GuardianZone[] hazards = new GuardianZone[48];
        public float stagger = 0, dashTime = 0, blind = 0;
        public int cycles = 0;
        private float dashX = 0, dashY = 0, slipX = 0, slipY = 0, trailClock = 0, emberClock = 0;
        private float[] stepsX = new float[9], stepsY = new float[9];
        private int fallen = 0, attackRank = 0;
        private int[] remains = new int[6];
        private float[] pace = new float[] { 3.25f, 3.65f, 3.25f, 3.4f, 3.85f, 3.32f, 3.26f, 4.15f, 3.75f, 3.72f, 3.92f, 3.38f };

        private bool Sheltered(Enemy e)
        {
            return e.boss && (e.arrival > 0 || (e.pattern == Burrow && e.wind > 0));
        }

        private void EndGuardian(Enemy e)
        {
            fallenArt = MonsterArt(e); fallenX = e.x; fallenY = e.y;
            ResetDomain();
            for (int i = 0; i < enemies.Length; i++)
                if (enemies[i].echo) enemies[i].hp = 0;
            for (int i = 0; i < shots.Length; i++)
                if (shots[i].hostile) shots[i].age = 0;
        }

        private void ResetDomain()
        {
            blind = stagger = dashTime = slipX = slipY = emberClock = trailClock = 0;
            cycles = 0;
            for (int i = 0; i < hazards.Length; i++) hazards[i].left = 0;
        }

        private void Mark(int kind, int rank, float x, float y, float r, float delay, float duration)
        {
            for (int i = 0; i < hazards.Length; i++)
            {
                GuardianZone s = hazards[i];
                if (s.left > 0) continue;
                s.kind = kind; s.rank = rank;
                s.x = Mathf.Clamp(x, -1004, 1436);
                s.y = Mathf.Clamp(y, -880, 1760);
                s.radius = r; s.wait = s.warning = delay; s.span = s.left = duration;
                return;
            }
        }

        private void ArmGuardian(Enemy e)
        {
            ResetDomain();
            e.clock = e.pattern == Scarab ? 1.93f : 0.54f;
            for (int i = 0; i < 9; i++) { stepsX[i] = px; stepsY[i] = py; }
            if (e.pattern == Scarab) GoldOutcrops(e);
        }

        // Two offset targets leave the straight route open. Lure the beetle around either one.
        private void GoldOutcrops(Enemy e)
        {
            for (int i = 0; i < hazards.Length; i++)
                if (hazards[i].left > 0 && hazards[i].kind == Scarab) hazards[i].left = 0;
            float dir = Mathf.Atan2(py - e.y, px - e.x);
            for (int k = -1; k <= 1; k += 2)
            {
                float a = dir + 0.62f * k;
                float x = e.x + 166 * Mathf.Cos(a), y = e.y + 166 * Mathf.Sin(a);
                if (x < -980 || x > 1412) x = 2 * e.x - x;
                if (y < -856 || y > 1736) y = 2 * e.y - y;
                Mark(Scarab, 0, x, y, 34, 0, 12);
            }
        }

        private void Fan(float x, float y, float dir, int n, float gap, float speed, int style)
        {
            for (int i = 0; i < n; i++)
                Fire(x, y, dir + (i - (n - 1) * 0.5f) * gap, speed, 92, 3.2f, true, 0, false, style);
        }

        private void RaiseEcho(GuardianZone s)
        {
            int ghosts = 0;
            for (int i = 0; i < enemies.Length; i++)
                if (enemies[i].hp > 0 && enemies[i].echo) ghosts++;
            if (ghosts >= 6) return;
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0) continue;
                e.echo = true; e.elite = e.captain = e.boss = false;
                e.kind = fallen == 0 ? 4 : remains[(fallen - 1 - ghosts % Mathf.Min(6, fallen)) % 6];
                e.x = s.x; e.y = s.y; e.radius = 16;
                e.hp = e.maxHp = FloorScale() * (110 + s.rank * 38);
                e.speed = 109 + 8 * s.rank;
                e.clock = 1.5f;
                e.variant = e.breed = e.stage = 0;
                e.arrival = e.flash = e.wind = e.dx = e.dy = e.venom = e.burn = e.chill = e.pulse = 0;
                return;
            }
        }

        // Resolve once per fixed tick, separately from the guardian's own stun and chill.
        private void TerrainStep(float dt, float vx, float vy)
        {
            blind = Mathf.Max(0, blind - dt);
            trailClock -= dt;
            if (trailClock <= 0)
            {
                trailClock += 0.17f;
                for (int i = 8; i > 0; i--) { stepsX[i] = stepsX[i - 1]; stepsY[i] = stepsY[i - 1]; }
                stepsX[0] = px; stepsY[0] = py;
            }
            bool ice = false;
            float pullX = 0, pullY = 0, drag = 1;
            for (int i = 0; i < hazards.Length; i++)
            {
                GuardianZone s = hazards[i];
                if (s.left <= 0) continue;
                int kind = s.kind;
                float d = Dist(px, py, s.x, s.y);
                if (s.wait > 0)
                {
                    s.wait -= dt;
                    if (s.wait > 0)
                    {
                        if (kind == Gravity && d < 264)
                        {
                            float force = (67 + 16 * s.rank) / Mathf.Max(18, d);
                            pullX += (s.x - px) * force;
                            pullY += (s.y - py) * force;
                        }
                        continue;
                    }
                    if (kind == Revenant) RaiseEcho(s);
                    if (kind == Mirage)
                        Fan(s.x, s.y, Mathf.Atan2(py - s.y, px - s.x), 1 + s.rank, 0.27f, 155, 13);
                    if (kind == Storm || kind == Crystal || kind == Burrow || kind == Gravity ||
                        kind == Hydra || kind == Glacier)
                    {
                        if (d <= s.radius) Hurt(kind == Glacier ? 75 : kind == Burrow || kind == Gravity ? 162 : 121);
                        if (kind != Glacier) Burst(s.x, s.y, guardianColor[kind], 6);
                        if ((kind == Storm || kind == Crystal) && i % 2 == 0) Sound(kind == Storm ? 27 : 35);
                    }
                }
                s.left -= dt;
                if (d > s.radius) continue;
                if (kind == Glacier) ice = true;
                if (kind == Briar) { drag = 0.47f; Hurt(80); }
                if (kind == Cinder) Hurt(83);
            }
            float mix = ice ? Mathf.Min(1, dt * 3.45f) : 1;
            slipX += (vx - slipX) * mix; slipY += (vy - slipY) * mix;
            px += (slipX * drag + pullX) * dt; py += (slipY * drag + pullY) * dt;
        }

        private void PlanAttack(Enemy e)
        {
            int kind = e.pattern, rank = e.stage;
            cycles++;
            attackRank = rank;
            float delay = 0.99f - 0.085f * rank;
            e.aimX = px; e.aimY = py;
            e.wind = delay;
            e.clock = pace[kind] - 0.26f * rank;
            float dir = Mathf.Atan2(py - e.y, px - e.x);
            if (kind == Crystal)
            {
                for (int i = -1 - rank; i <= 1 + rank; i++)
                {
                    float a = dir + (cycles % 2 == 0 ? 0 : 1.5708f);
                    Mark(kind, rank, px + 76 * i * Mathf.Cos(a), py + 76 * i * Mathf.Sin(a),
                        40, delay + Mathf.Abs(i) * 0.12f, 0.63f);
                }
                if (rank == 2)
                    for (int i = -1; i <= 1; i += 2)
                        Mark(kind, rank, px + 82 * i * Mathf.Cos(dir + 0.78f), py + 82 * i * Mathf.Sin(dir + 0.78f), 39, delay + 0.48f, 0.64f);
            }
            if (kind == Glacier)
            {
                for (int i = 0; i <= rank + 1; i++)
                {
                    float a = dir + 2.4f * i, r = i == 0 ? 0 : 150;
                    Mark(kind, rank, px + r * Mathf.Cos(a), py + r * Mathf.Sin(a), 78, delay + i * 0.12f, 3.55f);
                }
            }
            if (kind == Briar)
            {
                int count = 10 + rank * 2;
                // Leave two adjoining segments open, facing towards the arena on the edges.
                float open = Mathf.Atan2(440 - py, 216 - px) + 0.47f * Mathf.Sin(cycles);
                for (int i = 2; i < count - 1; i++)
                {
                    float a = open + i * 6.283185f / count;
                    Mark(kind, rank, px + 122 * Mathf.Cos(a), py + 122 * Mathf.Sin(a), 41, delay, 2.23f);
                }
            }
            if (kind == Hydra)
                Mark(kind, rank, px, py, 53 + rank * 7, delay + 0.48f, 0.49f);
            if (kind == Revenant || kind == Mirage)
            {
                int n = 2 + rank;
                for (int i = 0; i < n; i++)
                {
                    float a = dir + 1.36f + i * 6.283185f / n;
                    Mark(kind, rank, px + 159 * Mathf.Cos(a), py + 159 * Mathf.Sin(a), 46, delay + i * 0.17f, 0.53f);
                }
            }
            if (kind == Storm)
            {
                int count = 4 + rank * 2;
                for (int i = 0; i <= count; i++)
                {
                    int j = count - i;
                    Mark(kind, rank, j == 0 ? px : stepsX[j], j == 0 ? py : stepsY[j], 39,
                        delay + i * 0.13f, 0.34f);
                }
            }
            if (kind == Gravity) Mark(kind, rank, px, py, 68 + rank * 7, delay + 0.51f, 0.63f);
            if (kind == Burrow)
            {
                Mark(kind, rank, px, py, 66, delay, 0.52f);
                if (rank > 0)
                    for (int i = -1; i <= 1; i += 2)
                        Mark(kind, rank, px + i * 107 * Mathf.Sin(dir), py - i * 107 * Mathf.Cos(dir), 43, delay + 0.31f, 0.43f);
            }
        }

        private void LaunchAttack(Enemy e)
        {
            int k = e.pattern, n = attackRank;
            float a = Mathf.Atan2(e.aimY - e.y, e.aimX - e.x);
            Sound(41);
            if (k == Eclipse)
            {
                blind = 1.8f + n * 0.32f;
                Fan(e.x, e.y, a, 5 + n * 2, 0.34f, 156, 11);
            }
            if (k == Scarab || k == Cinder)
            {
                dashTime = 0.49f; emberClock = 0;
                float speed = (k == Scarab ? 610 : 527) + n * 55;
                dashX = speed * Mathf.Cos(a); dashY = speed * Mathf.Sin(a);
            }
            if (k == Hydra)
            {
                Fan(e.x - 37, e.y - 14, a - 0.21f, 3 + n, 0.36f, 128, 12);
                Fan(e.x + 37, e.y - 14, a + 0.13f, 1 + n, 0.18f, 249, 12);
            }
            if (k == Mirage) Fan(e.x, e.y, a, 3 + n, 0.26f, 193, 13);
            if (k == Briar || k == Glacier || k == Gravity)
                Fan(e.x, e.y, a, 1 + n * 2, 0.36f, 136 + n * 13, 0);
            if (k == Burrow)
            {
                e.x = e.aimX; e.y = e.aimY;
                quake = 4;
            }
            if (n == 2 && k != Scarab && k != Cinder)
                Fan(e.x, e.y, a + cycles * 0.5f, 8, 0.785398f, 122, k == Hydra ? 12 : 0);
        }

        private bool LinedUp(Enemy e, GuardianZone s)
        {
            float aimX = (e.wind > 0 ? e.aimX : px) - e.x;
            float aimY = (e.wind > 0 ? e.aimY : py) - e.y;
            float d = Mathf.Max(1, Dist(0, 0, aimX, aimY));
            float along = ((s.x - e.x) * aimX + (s.y - e.y) * aimY) / d;
            float len = 0.49f * (610 + (e.wind > 0 ? attackRank : e.stage) * 55);
            float fraction = Mathf.Clamp(along, 0, len) / d;
            return Dist(e.x + aimX * fraction, e.y + aimY * fraction, s.x, s.y) <= 59;
        }

        private void ChargeStep(Enemy e, float dt)
        {
            float stride = Mathf.Min(dt, dashTime);
            dashTime -= stride;
            e.x = Mathf.Clamp(e.x + dashX * stride, -1029, 1461);
            e.y = Mathf.Clamp(e.y + dashY * stride, -900, 1780);
            if (e.pattern == Scarab)
            {
                for (int i = 0; i < hazards.Length; i++)
                {
                    GuardianZone s = hazards[i];
                    if (s.kind != Scarab || s.left <= 0 || Dist(e.x, e.y, s.x, s.y) > 60) continue;
                    s.left = 0;
                    Burst(s.x, s.y, Gold, 20);
                    Fx(Sunburst, s.x, s.y, 0, 0, 99, Gold, 0.38f, "", 31);
                    stagger = 3; e.clock = 1.58f; dashTime = 0; quake = 5;
                    Tell("鉱脈に激突！  ダメージ ×1.5");
                    Sound(42);
                    return;
                }
                if (dashTime <= 0) GoldOutcrops(e);
            }
            else
            {
                emberClock -= stride;
                if (emberClock <= 0)
                {
                    Mark(Cinder, e.stage, e.x, e.y, 35, 0.22f, 2.32f + e.stage * 0.42f);
                    emberClock = 0.077f;
                }
            }
            if (Dist(px, py, e.x, e.y) < 51) Hurt(160);
        }

        private void GuardianStep(Enemy e, float dt, float distance, float nx, float ny)
        {
            int rank = e.hp <= e.maxHp * 0.2f ? 2 : e.hp <= e.maxHp * 0.5f ? 1 : 0;
            if (rank > e.stage)
            {
                e.stage = rank;
                if (stagger <= 0 && e.wind <= 0) e.clock = Mathf.Min(0.83f, e.clock);
                Tell(rank == 2 ? "守護者が激怒！" : "守護者   第二形態");
                Sound(20);
                Fx(2, e.x, e.y, 0, 0, 147, guardianColor[e.pattern], 0.53f);
                Burst(e.x, e.y, guardianColor[e.pattern], 16);
            }
            if (stagger > 0)
            {
                stagger -= dt;
                if (stagger <= 0) GoldOutcrops(e);
                return;
            }
            if (dashTime > 0) { ChargeStep(e, dt); return; }
            if (e.wind > 0)
            {
                e.wind -= dt;
                if (e.wind <= 0) LaunchAttack(e);
                return;
            }
            if (e.chill > 0) { e.chill -= dt; dt *= 0.64f; }
            e.clock -= dt;
            if (e.clock <= 0 && distance < 340) { PlanAttack(e); return; }
            int k = e.pattern;
            float speed = (e.speed + e.stage * 14) * (distance > 359 ? 3.6f : 1);
            float hold = k == Scarab ? 221 : k == Cinder || k == Storm || k == Hydra ? 157 : 108;
            float drift = k == Scarab ? 0 : Mathf.Sin(boardTime * 1.78f + k) * 36;
            float advance = speed * Mathf.Clamp((distance - hold) / 42, k == Scarab ? -0.32f : -0.64f, 1);
            e.x = Mathf.Clamp(e.x + (nx * advance - ny * drift) * dt, -1029, 1461);
            e.y = Mathf.Clamp(e.y + (ny * advance + nx * drift) * dt, -900, 1780);
            if (Dist(px, py, e.x, e.y) < 51) Hurt(167);
        }
    }
}
