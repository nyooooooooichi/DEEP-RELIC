using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Keep combat silhouettes alive even when many enemies drop sparks at once.
        private const int NumbersAt = 276, SpellsAt = 300, SparksAt = 348, HitText = -1;
        private int textCursor = NumbersAt, artCursor = SpellsAt, sparkCursor = SparksAt;
        private int serial = 0;
        private int[] hitSerial = new int[288];
        public float hitStop = 0, boardTime = 0, choiceLock = 0;
        public int wave = 0;

        private void Fx(int type, float x, float y, float dx, float dy, float radius,
            int color, float life, string label = "", int origin = -1)
        {
            int index = cursor;
            if (type == HitText)
            {
                index = textCursor++;
                if (textCursor == SpellsAt) textCursor = NumbersAt;
            }
            else if (type == 15)
            {
                index = sparkCursor++;
                if (sparkCursor == effects.Length) sparkCursor = SparksAt;
            }
            else if (type == 3 || (type >= Impact && type != 11))
            {
                index = artCursor++;
                if (artCursor == SparksAt) artCursor = SpellsAt;
            }
            else cursor = (cursor + 1) % NumbersAt;
            Effect f = effects[index];
            f.source = origin < 0 ? sourceId : origin;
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

        private void DamageText(float x, float y, float drift, int amount, int color, bool critical, bool leader)
        {
            // Spread labels on a tight clump. Keep every hit in the report, even when
            // there is no space for another ordinary number above the same target.
            if (Mathf.Abs(x - px) < 45 && y < py + 53 && y > py - 80)
                x = px + (x < px ? -52 : 52);
            for (int row = 0; row < 3; row++)
            {
                bool busy = false;
                for (int i = NumbersAt; i < SpellsAt; i++)
                {
                    Effect other = effects[i];
                    if (other.left <= 0.11f || Mathf.Abs(other.x - x) > 44 || Mathf.Abs(other.y - y) > 19) continue;
                    busy = true;
                    break;
                }
                if (!busy) break;
                if (row == 1 && !leader && !critical) return;
                y -= 23;
            }
            Fx(HitText, x, y, drift * 0.54f, -66, critical ? 21 : 15, color, 0.54f, "" + amount);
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
                if (e.hp <= 0 || Sheltered(e) || (ignore >= 0 && hitSerial[i] == ignore)) continue;
                float d = Dist(x, y, e.x, e.y) - e.radius;
                if (d < range) { range = d; best = i; }
            }
            return best;
        }

        private void Fire(float x, float y, float angle, float speed, float power, float life, bool hostile, int passes, bool shard = false, int style = 0)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                Shot b = shots[i];
                if (b.age > 0) continue;
                b.x = b.wakeX = b.tailX = x;
                b.y = b.wakeY = b.tailY = y;
                b.dx = Mathf.Cos(angle) * speed;
                b.dy = Mathf.Sin(angle) * speed;
                b.power = power;
                b.age = life;
                b.radius = hostile ? 6 : 4;
                b.hostile = hostile;
                b.shard = shard;
                b.source = sourceId;
                b.style = style;
                b.passes = passes;
                b.last = -1;
                return;
            }
        }

        private void Hurt(float damage)
        {
            if (safe > 0 || hp <= 0) return;
            if (mode == RelicHunt && relicGuard)
            {
                relicGuard = false;
                relicGuardTime = 8;
                safe = 0.85f;
                Sound(23);
                Burst(px, py, Aqua, 15);
                return;
            }
            if (shield > 0)
            {
                shield = 0;
                safe = 0.8f;
                Sound(23);
                Burst(px, py, 0x70dbff, 18);
                Fx(0, px, py - 42, 0, -36, 16, Aqua, 0.75f, "氷盾で防御");
                return;
            }
            float defense = 20 * (1 + (save.playerLv - 1) * 0.01f) * (mining < 0 ? 1 : 0.8f);
            float incoming = damage * FloorScale() * (mode == Hard ? 1.6f : 1);
            if (mode == RelicHunt) incoming *= 0.86f + region * 0.26f;
            if (mode == Escort) incoming *= (express ? 1.17f : 1) * (0.83f + 0.045f * railLine);
            if (mode == Gates) incoming *= (fierce ? 1.30f : 1) * (1 - 0.05f * save.gateRanks[2]);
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
            if (e.hp <= 0 || Sheltered(e)) return;
            bool critical = Roll(100) < BaseCrit() + 8 * abilities[8];
            if (mode == Gates) power *= 1 + 0.06f * save.gateRanks[0] + ((gateMarks & 2) != 0 ? 0.15f : 0);
            int damage = Mathf.Max(1, Mathf.RoundToInt(power * (critical ? 1.5f : 1)));
            if (e.boss && e.pattern == Scarab && stagger > 0) damage = Mathf.RoundToInt(damage * 1.5f);
            if (sourceId < 7)
            {
                if (oreBuff[0] > 0) e.burn = 2;
                if (oreBuff[1] > 0 && Roll(100) < 18) e.chill = 0.7f;
                if (oreBuff[2] > 0 && Roll(100) < 20)
                {
                    damage += Attack();
                    Fx(3, e.x - 12, e.y - 115, e.x, e.y, 4, Gold, 0.18f);
                }
                if (oreBuff[4] > 0 && !e.boss) push -= 230;
            }
            dealt[sourceId] += Mathf.Min(damage, Mathf.CeilToInt(e.hp));
            e.hp -= damage;
            e.flash = 0.115f;
            if (critical || e.boss || e.captain || e.hp <= 0 || index % 2 == 0)
                Fx(15, e.x, e.y, Mathf.Atan2(e.y - py, e.x - px), critical ? 1 : 0,
                    critical ? 68 : e.boss ? 58 : 39, critical ? Sun : White, critical ? 0.22f : 0.145f);
            int color = critical ? 0xffd15c : 0xfff4d1;
            // Limit simultaneous small labels in crowds without changing random rolls.
            float textX = e.x + Roll(17) - 8, textDX = Roll(40) - 20;
            if (critical || e.boss || e.captain || (damage >= 30 && (index % 3 == 0 || down < 12)))
                DamageText(textX, e.y - e.radius, textDX, damage, color, critical, e.boss || e.captain);
            if (!e.boss && push != 0)
            {
                float l = Mathf.Max(1, Dist(px, py, e.x, e.y));
                e.dx += push * (e.x - px) / l;
                e.dy += push * (e.y - py) / l;
            }
            if (e.hp > 0) { Sound(critical ? 34 : 10); return; }
            if (e.echo)
            {
                Burst(e.x, e.y, 0xff8738, 8);
                return;
            }
            if (!e.boss && !e.captain && cave == 0)
            {
                remains[fallen % 6] = e.kind;
                fallen++;
            }
            Sound(e.boss ? 32 : e.captain ? 42 : 12);
            if (oreBuff[3] > 0) hp = Mathf.Min(maximum, hp + maximum * 0.009f);
            if (!e.boss) Fx(11, e.x, e.y, e.x < px ? -105 : 105, -108, e.radius, MonsterArt(e), 0.23f);
            Burst(e.x, e.y, 0x4cf8f0, e.boss ? 18 : 6);
            down++;
            if (mode == RelicHunt) relicPower = Mathf.Min(100, relicPower + (e.captain ? 20 : 1.8f));
            if (mode == Escort) steam = Mathf.Min(100, steam + 3);
            combo = chain > 0 ? combo + 1 : 1;
            chain = 2.5f;
            record = Mathf.Max(record, combo);
            if (combo > 0 && combo % 20 == 0) Sound(40);
            int roll = Roll(1000);
            int type = e.boss ? 4 : e.captain || e.elite ? 3 : roll < 138 ? 2 : 1;
            if (e.captain && (floor % 5 == 4 || floor % 5 == 0)) type = 4;
            if (StrataMode()) type = e.boss ? 4 : e.captain ? 3 : e.elite ? 2 : 1;
            Drop(e.x, e.y, type);
            if (e.captain || down % 45 == 0) Drop(e.x + 8, e.y, 5);
            if (mode != Gates && mode != Escort && mode != RelicHunt)
            {
                runGold += e.boss ? 220 : e.elite ? 12 : 1 + Mathf.Min(5, Mathf.FloorToInt(floor / 5f));
                if (!IsTrial() && (e.elite || down % 4 == 0)) LootTrail(e.x, e.y, false);
                if (e.captain || down % 48 == 0) runBooks++;
            }
            if (down % 32 == 0) hp = Mathf.Min(maximum, hp + maximum * 0.05f);
            if (cave == 0 && !e.boss) floorKills++;
            if (e.boss)
            {
                runGuardians++;
                EndGuardian(e);
                bossDead = true;
                if (mode == Gates && gateIndex == 2) BankGate();
                quake = 6;
                hitStop = 0.045f;
                endSlow = 0.68f;
                Fx(Sunburst, e.x, e.y, 0, 0, 235, Gold, 0.42f, "", 31);
            }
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

        private float CastDelay(int id, int rank)
        {
            return (id == 5 || id == 16 || id == 23 ? 5f : 3.6f) - 0.23f * (rank == 5 ? 8 : rank);
        }

        private void Cast(int id, int rank, float power, int nearest, int slot)
        {
            sourceId = 7 + id;
            Sound(id < 6 ? 25 + id : 43 + id - 12);
            Enemy e = enemies[nearest];
            float n = rank == 5 ? 8 : rank;
            float value = power * (0.54f + n * 0.25f);
            recharge[slot] = CastDelay(id, rank);
            if (id >= 12) { NewSpell(id, e, value, rank); return; }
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
                    Hit(next, b.chill > 0 ? value * 2.3f : value, 0);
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
                bool hot = abilities[14] > 0;
                Nova(e.x, e.y, 110 + n * 7, hot ? value * 1.8f : value, 0, hot ? 0xff7638 : 0x54f7c5, Vortex);
            }
            if (id == 5) Nova(px, py, 165 + n * 18, 1.4f * value, 82, 0xffb044, Sunburst);
        }
    }
}
