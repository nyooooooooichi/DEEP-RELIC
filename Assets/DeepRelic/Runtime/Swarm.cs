using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // World partition. Each actor is linked once per fixed step, with a spare border
        // of cells so queries for nearby bodies never have to wrap to the next row.
        private const int GridWidth = 42;
        private int[] heads = new int[1764], links = new int[288];
        private float packAngle = 0;

        private int Cell(float x, float y)
        {
            return Mathf.Clamp(Mathf.FloorToInt((x + 1260) / 72), 1, 40) +
                GridWidth * Mathf.Clamp(Mathf.FloorToInt((y + 1050) / 72), 1, 40);
        }

        private void IndexEnemies()
        {
            for (int i = 0; i < heads.Length; i++) heads[i] = -1;
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0) continue;
                int cell = Cell(e.x, e.y);
                links[i] = heads[cell];
                heads[cell] = i;
            }
        }

        private void Spawn(bool boss, bool captain = false, int pack = -1)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0) continue;
                e.boss = boss;
                e.captain = captain;
                e.elite = captain || (!boss && cave == 0 && wave > 12 && wave % 22 == 0);
                int tier = Mathf.FloorToInt((floor - 1) / 5f);
                e.pattern = (mode == Rush ? phase : tier) % 12;
                e.breed = (wave + floor + Roll(6)) % (e.elite ? 12 : 24);
                e.variant = Mathf.FloorToInt(e.breed / 4f) % 3;
                e.kind = boss ? ((mode == Rush ? phase % 2 == 1 : floor % 10 == 0) ? 9 : 8) :
                    captain ? 7 : 4 + (wave < 10 && floor == 1 ? wave % 2 : e.breed % 4);
                e.radius = boss ? 39 : captain ? 29 : e.elite ? 20 : e.kind == 5 ? 12 : 14;
                float hpBase = e.kind == 4 ? 75 : e.kind == 5 ? 57 : e.kind == 6 ? 99 : 125;
                float scale = FloorScale() * (mode == Hard ? 1.6f : 1) * (StrataMode() && !trainingRun ? 1.06f : 1);
                e.hp = e.maxHp = scale * (boss ? 9200 + 820 * e.pattern : captain ? 1060 :
                    hpBase * (e.elite ? 2.5f : 1) * (e.breed >= 12 ? 0.82f : 1));
                e.speed = (boss ? 52 : captain ? 79 : e.kind == 5 ? 99 : e.kind == 6 ? 59 : 71) +
                    Mathf.Min(29, floor * 1.5f) + e.variant * 5 + (e.breed >= 12 ? 11 : 0);
                e.stage = 0;
                e.plates = boss ? 2 : 0;
                e.ward = e.maxHp * 0.12f;
                e.clock = 1.25f + Roll(120) * 0.01f;
                e.flash = e.wind = e.dx = e.dy = e.venom = e.burn = e.chill = e.pulse = 0;
                e.arrival = boss ? 1.42f : 0;
                for (int j = 0; j < 12; j++)
                {
                    float a = pack < 0 || j > 0 ? Roll(360) * 0.0174533f : packAngle + pack * 0.078f;
                    float radius = boss ? 249 : cave > 0 ? 213 : wave < 12 ? 159 + Roll(125) : 332 + Roll(95);
                    e.x = Mathf.Clamp(px + Mathf.Cos(a) * radius, cave > 0 ? 25 : -1014, cave > 0 ? 407 : 1446);
                    e.y = Mathf.Clamp(py + Mathf.Sin(a) * radius * (boss ? 1 : 1.28f), cave > 0 ? 135 : -900, cave > 0 ? 710 : 1780);
                    if (Dist(px, py, e.x, e.y) > radius * 0.83f) break;
                    if (j == 11) e.x = px < 216 ? px + 178 : px - 178;
                }
                if (boss)
                {
                    e.x = px; e.y = py < 440 ? py + 258 : py - 258;
                    bossOut = true;
                    safe = 1.55f;
                    if (ride <= 0) Sound(20);
                    toast = 0;
                }
                wave++;
                if (captain || boss) Fx(2, e.x, e.y, 0, 0, e.radius + 8, Gold, 0.55f);
                return;
            }
        }

        private void Volley(Enemy e)
        {
            float angle = Mathf.Atan2(e.aimY - e.y, e.aimX - e.x);
            if (e.kind == 7 || e.kind == 8)
            {
                float lunge = e.boss ? 1500 : e.captain ? 1160 : 460;
                Fx(14, e.x, e.y, Mathf.Cos(angle), Mathf.Sin(angle), e.boss ? 200 : e.captain ? 150 : 65,
                    e.boss || e.captain ? Coral : Gold, 0.30f);
                e.dx = Mathf.Cos(angle) * lunge;
                e.dy = Mathf.Sin(angle) * lunge;
            }
            if (e.boss || e.captain)
            {
                int count = e.captain ? 5 : 7 + e.pattern % 6 + 2 * e.stage;
                for (int j = 0; j < count; j++)
                {
                    if (e.pattern % 3 == 1 && j % 4 == 2) continue;
                    float theta = angle + j * 6.283185f / count + 0.14f * e.stage;
                    Fire(e.x, e.y, theta, 104 + 6 * e.pattern + e.stage * 17, 110, 4.7f, true, 0);
                }
                if (e.boss && e.pattern >= 6)
                    for (int j = 0; j < 6; j++) Fire(e.x, e.y, angle + j * 1.0472f + 0.52f, 85, 98, 5, true, 0);
                Fx(17, e.x, e.y, 0, 0, e.radius * 2, Coral, 0.32f);
                Sound(41);
            }
            if (e.kind == 6 || e.kind == 9)
            {
                int spread = e.elite || e.boss ? 1 : 0;
                for (int j = -spread; j <= spread; j++)
                    Fire(e.x, e.y, angle + j * 0.28f, e.boss ? 202 : 133, e.boss ? 98 : 57, 3.1f, true, 0);
            }
        }

        private void StepEnemy(Enemy e, int id, float dt)
        {
            float distance = Mathf.Max(1, Dist(px, py, e.x, e.y));
            float nx = (px - e.x) / distance, ny = (py - e.y) / distance;
            e.flash -= dt;
            if (e.arrival > 0) { e.arrival -= dt; return; }
            if (e.burn > 0 || e.venom > 0)
            {
                e.burn -= dt; e.venom -= dt; e.pulse -= dt;
                if (e.pulse <= 0)
                {
                    e.pulse = 0.48f;
                    sourceId = e.venom > 0 ? 20 : abilities[14] > 0 ? 21 : 31;
                    Hit(id, Attack() * (e.venom > 0 ? 0.48f : 0.22f), 0);
                    if (e.hp <= 0) return;
                }
            }
            if (e.chill > 0)
            {
                e.chill -= dt;
                if (!e.boss || e.chill > 0.5f) return;
                dt *= 0.65f;
            }
            e.clock -= dt;
            float advance = e.speed, drift = 0;
            if (e.boss)
            {
                int phaseNow = e.hp <= e.maxHp * 0.20f ? 2 : e.hp <= e.maxHp * 0.5f ? 1 : 0;
                if (phaseNow > e.stage)
                {
                    e.stage = phaseNow;
                    e.clock = 0.85f;
                    Tell(e.stage == 2 ? "守護者が激怒！" : "守護者   第二形態");
                    Sound(20);
                    Fx(2, e.x, e.y, 0, 0, 150, Coral, 0.55f);
                }
                advance += e.stage * 19;
                drift = Mathf.Sin(boardTime * (1.2f + e.pattern * 0.19f)) * (e.pattern % 3) * 44;
                if (distance > 370) advance += 185;
            }
            else
            {
                if (distance > 890 && !e.captain) { e.hp = 0; return; }
                if (distance > 450) advance += 91;
                if (e.kind == 4) advance *= 1 + 0.39f * Mathf.Sin(6 * boardTime + id);
                if (e.kind == 5) drift = Mathf.Sin(4 * boardTime + id) * 53;
                if (e.kind == 6 && distance < 216) advance = distance < 125 ? -21 : 0;
                if (e.breed >= 12 && distance > 96) drift += e.breed % 2 == 0 ? 58 : -58;
                if (e.variant == 1 && distance < 170) advance *= 1.21f;
                if (e.variant == 2) drift += 36 * Mathf.Cos(2 * boardTime + id);
            }
            if (e.wind > 0)
            {
                advance = drift = 0;
                e.wind -= dt;
                if (e.wind <= 0) Volley(e);
            }
            else if (e.kind >= 6 && e.clock <= 0 && distance < (e.boss || e.captain ? 341 : 231))
            {
                e.aimX = px; e.aimY = py;
                e.wind = e.boss ? 0.96f - 0.1f * e.stage : e.captain ? 0.8f : 0.5f;
                e.clock = e.boss ? 2.46f - 0.44f * e.stage : e.captain ? 2.8f : 4.25f;
            }
            float vx = nx * advance - ny * drift + e.dx;
            float vy = ny * advance + nx * drift + e.dy;
            int home = Cell(e.x, e.y);
            if (!e.boss)
                for (int row = -1; row <= 1; row++)
                    for (int col = -1; col <= 1; col++)
                        for (int j = heads[home + row * GridWidth + col]; j >= 0; j = links[j])
                        {
                            Enemy other = enemies[j];
                            if (id == j || other.hp <= 0) continue;
                            float ox = e.x - other.x, oy = e.y - other.y, r = e.radius + other.radius;
                            if (ox * ox + oy * oy > r * r) continue;
                            float length = Mathf.Max(0.1f, Mathf.Sqrt(ox * ox + oy * oy));
                            float push = (r - length) * 6 / length;
                            vx += length <= 0.1f ? (j < id ? -24 : 24) : ox * push;
                            vy += oy * push;
                        }
            e.x = Mathf.Clamp(e.x + vx * dt, cave > 0 ? 21 : -1029, cave > 0 ? 411 : 1461);
            e.y = Mathf.Clamp(e.y + vy * dt, cave > 0 ? 129 : -900, cave > 0 ? 708 : 1780);
            e.dx *= 0.876f; e.dy *= 0.876f;
            if (Dist(px, py, e.x, e.y) <= e.radius + 12) Hurt(e.boss ? 167 : e.elite ? 102 : 65);
        }
    }
}
