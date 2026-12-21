using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int serial = 0;
        private int[] hitSerial = new int[48];
        public float hitStop = 0, boardTime = 0, choiceLock = 0;
        public int wave = 0;

        private void Fx(int type, float x, float y, float dx, float dy, float radius,
            int color, float life, string label = "")
        {
            Effect f = effects[cursor];
            cursor = (cursor + 1) % effects.Length;
            f.type = type;
            f.x = x;
            f.y = y;
            f.dx = dx;
            f.dy = dy;
            f.size = radius;
            f.color = color;
            f.duration = f.left = life;
            f.label = label;
        }

        private void Burst(float x, float y, int color, int count)
        {
            for (int j = 0; j < count; j++)
            {
                float a = j * 2.4f + time;
                float speed = 36 + j % 5 * 23;
                Fx(1, x, y, Mathf.Cos(a) * speed, Mathf.Sin(a) * speed, 2 + j % 4, color, 0.24f + 0.04f * (j % 4));
            }
        }

        private int Closest(float x, float y, float range, int ignore = -1)
        {
            int best = -1;
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0 || (ignore >= 0 && hitSerial[i] == ignore)) continue;
                float d = Dist(x, y, e.x, e.y) - e.radius;
                if (d < range) { range = d; best = i; }
            }
            return best;
        }

        private void Spawn(bool boss)
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0) continue;
                e.boss = boss;
                e.elite = !boss && cave == 0 && wave >= 5 && (wave + floor) % 9 == 0;
                int tier = Mathf.FloorToInt((floor - 1) / 5f);
                e.pattern = (mode == Rush ? phase : tier) % 6;
                e.variant = tier % 3;
                e.kind = boss ? ((mode == Rush ? phase % 2 == 1 : floor % 10 == 0) ? 9 : 8) :
                    4 + (wave < 3 && floor == 1 ? wave % 2 : Roll(4));
                e.radius = boss ? 38 : e.elite ? 23 : 15;
                float scaling = FloorScale(1.12f);
                if (mode == Hard) scaling *= 1.6f;
                float baseHp = e.kind == 4 ? 86 : e.kind == 5 ? 65 : e.kind == 6 ? 145 : 180;
                e.hp = e.maxHp = scaling * (boss ? 2900 + 550 * e.pattern : baseHp * (e.elite ? 2.4f : 1));
                e.speed = (boss ? 37 : e.kind == 5 ? 75 : e.kind == 4 ? 52 : 43) +
                    Mathf.Min(32, floor * 1.2f) + (e.elite ? 15 : 0);
                e.clock = 1.25f + Roll(90) * 0.01f;
                e.flash = e.wind = e.dx = e.dy = 0;
                for (int j = 0; j < 10; j++)
                {
                    int edge = Roll(4);
                    e.x = edge == 0 ? 32 : (edge == 1 ? 400 : 40 + Roll(352));
                    e.y = edge == 2 ? 152 : (edge == 3 ? 692 : 156 + Roll(530));
                    if (boss) { e.x = 216; e.y = py < 356 ? 630 : 202; }
                    if (Dist(px, py, e.x, e.y) > 156) break;
                    if (j == 9) e.y = py < 420 ? 678 : 155;
                }
                if (boss)
                {
                    bossOut = true;
                    Sound(20);
                    safe = Mathf.Max(1, safe);
                    Tell(bossNames[e.pattern] + "が現れた");
                }
                wave++;
                Fx(2, e.x, e.y, 0, 0, e.radius + 8, boss ? 0xff6666 : 0x80f6fc, 0.35f);
                return;
            }
        }

        private void Fire(float x, float y, float angle, float speed, float power, float life, bool hostile, int passes, bool shard = false)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                Shot b = shots[i];
                if (b.age > 0) continue;
                b.x = x;
                b.y = y;
                b.dx = Mathf.Cos(angle) * speed;
                b.dy = Mathf.Sin(angle) * speed;
                b.power = power;
                b.age = life;
                b.radius = hostile ? 6 : 4;
                b.hostile = hostile;
                b.shard = shard;
                b.passes = passes;
                b.last = -1;
                return;
            }
        }

        private void Hurt(float damage)
        {
            if (safe > 0 || dash > 0 || hp <= 0) return;
            float defense = 20 * (1 + (save.playerLv - 1) * 0.01f) * (mining < 0 ? 1 : 0.8f);
            float incoming = damage * FloorScale(1.075f) * (mode == Hard ? 1.6f : 1);
            int amount = Mathf.Max(1, Mathf.RoundToInt(incoming / (1 + defense / 100)));
            hp = Mathf.Max(mode == Practice || trainingRun ? 1 : 0, hp - amount);
            safe = 0.62f;
            quake = 5;
            hurt = 0.25f;
            Sound(4);
            chain = 0;
            Fx(0, px, py - 30, 0, -54, 19, 0xff796f, 0.7f, "-" + amount);
        }

        private void Hit(int index, float power, float push)
        {
            Enemy e = enemies[index];
            if (e.hp <= 0) return;
            bool critical = Roll(100) < 5 + 8 * abilities[8];
            int damage = Mathf.Max(1, Mathf.RoundToInt(power * (critical ? 1.5f : 1)));
            e.hp -= damage;
            e.flash = 0.115f;
            int color = critical ? 0xffd15c : 0xfff4d1;
            Fx(0, e.x + Roll(17) - 8, e.y - e.radius, Roll(40) - 20, -66, critical ? 21 : 15, color, 0.54f, "" + damage);
            if (!e.boss && push != 0)
            {
                float l = Mathf.Max(1, Dist(px, py, e.x, e.y));
                e.dx += push * (e.x - px) / l;
                e.dy += push * (e.y - py) / l;
            }
            if (e.hp > 0) { Sound(critical ? 34 : 10); return; }
            Sound(e.boss ? 32 : 12);
            Burst(e.x, e.y, 0x4cf8f0, e.boss ? 18 : 6);
            down++;
            combo = chain > 0 ? combo + 1 : 1;
            chain = 2.5f;
            record = Mathf.Max(record, combo);
            xp += e.boss ? 6 : (e.elite ? 3 : 1);
            runGold += e.boss ? 220 : e.elite ? 30 : 6 + Mathf.Min(30, floor);
            LootTrail(e.x, e.y, true);
            if (e.elite || down % 12 == 0) runBooks++;
            if (down % 12 == 0) hp = Mathf.Min(maximum, hp + maximum * 0.05f);
            if (cave == 0 && !e.boss) floorKills++;
            if (e.boss) { bossDead = true; quake = 9; hitStop = 0.095f; }
        }

        private const int Impact = 6, Blades = 7, Vortex = 8, Sunburst = 9;

        private void Nova(float x, float y, float radius, float power, float force, int color, int visual = 2)
        {
            Fx(visual, x, y, 0, 0, radius, color, visual == 2 ? 0.36f : 0.46f);
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0 && Dist(x, y, e.x, e.y) <= radius + e.radius) Hit(i, power, force);
            }
        }

        public void Dodge()
        {
            if (page != Field || openingLesson || cool > 0) return;
            float d = Dist(0, 0, axisX, axisY);
            dashX = d < 0.15f ? face : axisX / d;
            dashY = d < 0.15f ? 0 : axisY / d;
            dash = 0.15f;
            evadeTime = 0.24f;
            cool = 2.4f;
            safe = Mathf.Max(safe, 0.32f);
            Sound(7);
        }

        private void Swing(float power)
        {
            int weapon = save.weapon;
            int t = Closest(px, py, weapon == 0 ? 90 : weapon == 1 ? 430 : 198);
            if (t < 0) return;
            Sound(weapon == 0 ? 1 : (weapon == 1 ? 2 : 8));
            Enemy aim = enemies[t];
            if (mining < 0) face = aim.x > px ? 1 : -1;
            tilt = Mathf.Atan2(aim.y - py, aim.x - px);
            strike = 0.15f;
            float rate = 1 + abilities[7] * 0.18f;
            reloadDuration = (weapon == 0 ? 0.43f : weapon == 1 ? 0.36f : 0.8f) / rate;
            reload = reloadDuration;
            if (weapon == 0)
            {
                slash = 0.19f;
                for (int j = 0; j < enemies.Length; j++)
                {
                    Enemy e = enemies[j];
                    if (e.hp <= 0) continue;
                    float d = Dist(px, py, e.x, e.y);
                    float dot = (e.x - px) * Mathf.Cos(tilt) + (e.y - py) * Mathf.Sin(tilt);
                    if (d < 97 + e.radius && (dot > -0.48f * d || d < 42)) Hit(j, power * 1.36f, 140);
                }
                hitStop = Mathf.Max(hitStop, 0.025f);
            }
            else if (weapon == 1)
            {
                Fire(px, py, tilt, 650, power * 1.14f, 0.76f, false, 2);
            }
            else
            {
                for (int j = -2; j <= 2; j++) Fire(px, py, tilt + j * 0.16f, 525, power * 0.72f, 0.43f, false, 0);
                quake = 2.4f;
            }
            if (mining < 0) aimTime = Mathf.Min(0.5f, reload + 0.05f);
        }

        private float CastDelay(int id, int rank)
        {
            return (id == 5 ? 5f : 3.6f) - 0.23f * (rank == 5 ? 8 : rank);
        }

        private void Cast(int id, int rank, float power, int nearest)
        {
            Sound(25 + id);
            Enemy e = enemies[nearest];
            float n = rank == 5 ? 8 : rank;
            float value = power * (0.54f + n * 0.25f);
            recharge[id] = CastDelay(id, rank);
            if (id == 0)
            {
                Nova(e.x, e.y, 58 + n * 10, value * 1.65f, 120, 0xff7b34, Impact);
            }
            if (id == 1) Nova(px, py, 98 + n * 7, value, 260, 0x92ceff, Blades);
            if (id == 2)
            {
                float ax = px, ay = py;
                serial++;
                for (int i = 0; i < 2 + n; i++)
                {
                    int next = Closest(ax, ay, i == 0 ? 650 : 230, serial);
                    if (next < 0) break;
                    hitSerial[next] = serial;
                    Enemy b = enemies[next];
                    Fx(3, ax, ay, b.x, b.y, 3, 0xffdf67, 0.28f);
                    ax = b.x;
                    ay = b.y;
                    Hit(next, value, 0);
                }
            }
            if (id == 3)
            {
                int count = 6 + rank * 2;
                for (int i = 0; i < count; i++) Fire(px, py, i * 6.283185f / count + time, 300, value, 1.2f, false, 1, true);
            }
            if (id == 4)
            {
                for (int i = 0; i < enemies.Length; i++)
                {
                    Enemy other = enemies[i];
                    if (other.hp <= 0 || other.boss || Dist(e.x, e.y, other.x, other.y) > 176) continue;
                    other.dx += (e.x - other.x) * 6;
                    other.dy += (e.y - other.y) * 6;
                }
                Nova(e.x, e.y, 110 + n * 7, value, 0, 0x54f7c5, Vortex);
            }
            if (id == 5) Nova(px, py, 165 + n * 18, 1.4f * value, 82, 0xffb044, Sunburst);
        }

        private void AdvanceShots(float dt)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                Shot b = shots[i];
                if (b.age <= 0) continue;
                b.x += b.dx * dt;
                b.y += b.dy * dt;
                b.age -= dt;
                if (b.x < -8 || b.x > 440 || b.y < 85 || b.y > 760) b.age = 0;
                if (b.hostile)
                {
                    if (Dist(b.x, b.y, px, py) < 12 + b.radius) { Hurt(b.power); b.age = 0; }
                    continue;
                }
                for (int j = 0; j < enemies.Length && b.age > 0; j++)
                {
                    Enemy e = enemies[j];
                    if (e.hp <= 0 || j == b.last || Dist(b.x, b.y, e.x, e.y) > b.radius + e.radius) continue;
                    Hit(j, b.power, 65);
                    b.last = j;
                    if (b.passes-- <= 0) b.age = 0;
                }
            }
        }

        private void StepEnemy(Enemy e, int id, float dt)
        {
            float distance = Mathf.Max(1, Dist(px, py, e.x, e.y));
            float nx = (px - e.x) / distance, ny = (py - e.y) / distance;
            float advance = e.speed;
            float drift = 0;
            e.flash -= dt;
            e.clock -= dt;
            if (e.kind == 4) advance *= 1 + 0.5f * Mathf.Sin(6 * boardTime + id);
            if (e.kind == 5) drift = Mathf.Sin(4 * boardTime + id) * 53;
            if (e.kind == 6 && distance < 175) advance = distance < 122 ? -24 : 0;
            if (e.wind > 0)
            {
                advance = 0;
                e.wind -= dt;
                if (e.wind <= 0)
                {
                    float angle = Mathf.Atan2(e.aimY - e.y, e.aimX - e.x);
                    if (e.kind == 7 || e.kind == 8)
                    {
                        float lunge = e.kind == 8 ? 1480 : 1120;
                        e.dx = Mathf.Cos(angle) * lunge;
                        e.dy = Mathf.Sin(angle) * lunge;
                    }
                    if (e.boss)
                    {
                        int count = 7 + e.pattern;
                        for (int j = 0; j < count; j++) Fire(e.x, e.y, angle + j * 6.283185f / count, 115 + 9 * e.pattern, 134, 5, true, 0);
                    }
                    if (e.kind == 6 || e.kind == 9)
                    {
                        Fire(e.x, e.y, angle, 190, 95, 3.5f, true, 0);
                        if (e.elite || e.boss)
                        {
                            Fire(e.x, e.y, angle - 0.24f, 200, 95, 3.5f, true, 0);
                            Fire(e.x, e.y, angle + 0.24f, 200, 95, 3.5f, true, 0);
                        }
                    }
                }
            }
            else if (e.kind >= 6 && e.clock <= 0 && distance < 354)
            {
                e.aimX = px;
                e.aimY = py;
                e.wind = e.boss ? 0.85f : 0.6f;
                e.clock = e.boss ? 2.5f : 3.2f;
            }
            float vx = nx * advance - ny * drift + e.dx;
            float vy = ny * advance + nx * drift + e.dy;
            for (int j = 0; j < enemies.Length; j++)
            {
                Enemy other = enemies[j];
                if (id == j || other.hp <= 0 || e.boss) continue;
                float gap = Dist(other.x, other.y, e.x, e.y);
                float apart = e.radius + other.radius - gap;
                if (apart <= 0) continue;
                vx += gap < 0.01f ? (j < id ? -24 : 24) : (e.x - other.x) * apart * 6 / gap;
                vy += (e.y - other.y) * apart * 6 / Mathf.Max(1, gap);
            }
            e.x = Mathf.Clamp(e.x + vx * dt, 15 + e.radius, 417 - e.radius);
            e.y = Mathf.Clamp(e.y + vy * dt, 109 + e.radius, 728 - e.radius);
            e.dx *= 0.876f;
            e.dy *= 0.876f;
            if (Dist(px, py, e.x, e.y) <= e.radius + 12) Hurt(e.boss ? 185 : e.elite ? 140 : 98);
        }
    }
}
