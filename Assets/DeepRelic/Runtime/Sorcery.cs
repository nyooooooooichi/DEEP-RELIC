using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private float[] fieldX = new float[24], fieldY = new float[24], life = new float[24], tick = new float[24];
        private float beamTick = 0;
        private int[] spellArt = new int[] { 10, 29, 24, 12, 28, 14, 31, 27, 26, 56, 0, 59 };
        private int[] spellTint = new int[] { 0x73ecff, 0x81ef66, 0xff6f31, 0xffafde, 0xab65ff, 0xffba42, 0x79ffd9, 0x36fff4, 0xffed7a, 0xeaaf85, 0x95aeff, 0xf983ff };

        private int SkillTint(int id)
        {
            return id < 12 ? elements[id % 6] : spellTint[id - 12];
        }

        private int Link(int id)
        {
            if (id == 2 || id == 12) return id == 2 ? 12 : 2;
            if (id == 0 || id == 16) return id == 0 ? 16 : 0;
            if (id == 4 || id == 13) return 14;
            if (id == 14) return abilities[13] > 0 ? 13 : 4;
            if (id == 19 || id == 22) return id == 19 ? 22 : 19;
            return -1;
        }

        private void Ranking()
        {
            Panel(19, 52, 394, 708, 0xffbf49, 0x0d2038, 21);
            DismissOutside(ToggleStats, 19, 52, 394, 708);
            Pop("ダメージ記録", 216, 108, 26, Sun, 330);
            Label("地下 " + floor + " 階     " + Timer(elapsed) + "     " + down + " 撃破", 216, 152, 17, Mist);
            int total = 0, previous = -1;
            for (int i = 0; i < dealt.Length; i++) total += dealt[i];
            if (total == 0) Label("まだダメージなし", 216, 402, 18, Mist);
            for (int row = 0; row < 8; row++)
            {
                int top = -1;
                for (int i = 0; i < dealt.Length; i++)
                {
                    if (dealt[i] == 0 || (previous >= 0 && (dealt[i] > dealt[previous] || (dealt[i] == dealt[previous] && i <= previous)))) continue;
                    if (top < 0 || dealt[i] > dealt[top]) top = i;
                }
                if (top < 0) break;
                float y = 204 + 59 * row;
                float pct = 1f * dealt[top] / total;
                int c = top < 7 ? weaponTint[top] : top == 31 ? Aqua : SkillTint(top - 7);
                if (top < 7) WeaponIcon(top, 66, y, 43);
                else Tile(top == 31 ? 10 : CardIcon(top - 7), 66, y, 42, 42, c);
                Label(top < 7 ? armNames[top] : top == 31 ? "鉱脈・落石" : skill[top - 7], 98, y - 11, 16, White, -1, 151);
                Label(dealt[top] + "   " + Mathf.RoundToInt(pct * 100) + "%", 382, y - 11, 15, Gold, 1, 124);
                Meter(98, y + 7, 284, 11, pct, c);
                previous = top;
            }
            Button(ToggleStats, "戻る", 118, 681, 196, 59, 2, 17);
        }

        private void EchoStrike(float power, int copies)
        {
            for (int j = 0; j < copies; j++)
            {
                float x = px + (j == 0 ? -55 : 55), y = py - 28;
                int nearest = Closest(x, y, 500);
                if (nearest < 0) continue;
                Enemy e = enemies[nearest];
                Fx(12, x, y, 0, 0, 61, 0x8bbcff, 0.46f);
                float a = Mathf.Atan2(e.y - y, e.x - x);
                if (abilities[19] > 0 || WeaponId() == 6) Ray(x, y, a, 532, 12, power, Aqua);
                else Fire(x, y, a, 560, power, 1, false, 3, true);
            }
        }

        private void NewSpell(int id, Enemy target, float value, int rank)
        {
            int tint = SkillTint(id);
            float x = target.x, y = target.y, a = Mathf.Atan2(y - py, x - px);
            float size = 128 + 9 * rank;
            if (id == 12)
            {
                for (int i = 0; i < enemies.Length; i++)
                {
                    Enemy e = enemies[i];
                    if (e.hp <= 0 || Dist(e.x, e.y, px, py) > size + e.radius) continue;
                    e.chill = 1.55f;
                    if (abilities[2] > 0) Fx(3, px, py, e.x, e.y, 2, Gold, 0.23f);
                }
                Nova(px, py, size, value * (abilities[2] > 0 ? 1.45f : 0.8f), 0, tint, Sunburst);
            }
            if (id == 14)
            {
                for (int i = 0; i < enemies.Length; i++)
                {
                    Enemy e = enemies[i];
                    if (e.hp <= 0 || Dist(e.x, e.y, px, py) > 243) continue;
                    if ((e.x - px) * Mathf.Cos(a) + (e.y - py) * Mathf.Sin(a) < 0.63f * Dist(e.x, e.y, px, py)) continue;
                    e.burn = 2.3f;
                    Hit(i, value * 1.5f, 64);
                }
                for (int k = -3; k <= 3; k++)
                    Fx(10, px, py, px + 214 * Mathf.Cos(a + k * 0.22f), py + 214 * Mathf.Sin(a + k * 0.22f), 22, tint, 0.31f);
                if (life[13] > 0) { Nova(fieldX[13], fieldY[13], 165, value * 2.2f, 120, tint, Impact); life[13] = 0; }
            }
            if (id == 13 || id == 15 || id == 16 || id == 18 || id == 23)
            {
                fieldX[id] = x; fieldY[id] = y;
                life[id] = id == 16 ? 1.45f : 2.25f;
                tick[id] = 0;
                if (id == 13 && abilities[14] > 0) Nova(x, y, size, value, 88, 0xff8632, Impact);
            }
            if (id == 17)
                for (int j = 0; j < 3 + rank; j++)
                    Fire(px, py, a + j * 1.2f, 356, value, 1.8f, false, 0, false, 4);
            if (id == 19)
            {
                float ox = px, oy = py, u = Mathf.Cos(a), v = Mathf.Sin(a);
                for (int j = 0; j < 2 + rank; j++)
                {
                    float dx = Mathf.Abs(u) < 0.0001f ? 5000 : ((u > 0 ? px + 268 : px - 268) - ox) / u;
                    float dy = Mathf.Abs(v) < 0.0001f ? 5000 : ((v > 0 ? py + 350 : py - 415) - oy) / v;
                    float len = Mathf.Min(dx, dy);
                    Ray(ox, oy, Mathf.Atan2(v, u), len, 8, value, tint);
                    ox += u * len; oy += v * len;
                    if (dx <= dy) u = -u;
                    if (dy <= dx) v = -v;
                }
            }
            if (id == 20)
            {
                Ray(px, py, a, 500, 25, value * 1.5f, tint);
                Fx(3, px, py, px + 415 * Mathf.Cos(a), py + 415 * Mathf.Sin(a), 4, Gold, 0.34f);
            }
            if (id == 21)
            {
                for (int i = 0; i < enemies.Length; i++)
                    if (enemies[i].hp > 0 && Dist(enemies[i].x, enemies[i].y, px, py) <= 210) enemies[i].chill = 0.7f;
                Nova(px, py, 210, value * 1.35f, 60, tint, Sunburst);
                quake = 4;
            }
            if (id == 22) EchoStrike(value * 1.6f, 2);
        }

        private void ActiveFields(float dt, float power)
        {
            beamTick -= dt;
            if (beamTime > 0 && beamTick <= 0)
            {
                beamTick = 0.115f;
                Ray(px, py, tilt, 565, 26, power * 0.5f, Aqua);
            }
            for (int id = 12; id < life.Length; id++)
            {
                if (life[id] <= 0) continue;
                life[id] -= dt;
                sourceId = 7 + id;
                float x = fieldX[id], y = fieldY[id], size = 95 + abilities[id] * 9;
                float damage = power * (0.26f + abilities[id] * 0.105f);
                if (id == 15 || id == 18)
                {
                    x = px; y = py;
                    fieldX[id] = x; fieldY[id] = y;
                }
                if (id == 16 && life[id] <= 0 && abilities[0] > 0)
                    Nova(x, y, 175, damage * 6, 158, 0xff7733, Impact);
                tick[id] -= dt;
                if (tick[id] > 0) continue;
                tick[id] = id == 16 ? 0.16f : 0.38f;
                if (id == 18)
                {
                    EchoStrike(damage * 2, 1);
                    continue;
                }
                for (int i = 0; i < enemies.Length; i++)
                {
                    Enemy e = enemies[i];
                    if (e.hp <= 0) continue;
                    float d = Dist(e.x, e.y, x, y);
                    if (id == 16 && d < 230 && !e.boss)
                    {
                        e.dx = (x - e.x) * 4; e.dy = (y - e.y) * 4;
                    }
                    if (d > size + e.radius) continue;
                    if (id == 13) e.venom = 1.5f;
                    Hit(i, id == 16 ? damage * 0.32f : damage, id == 15 ? 41 : 0);
                }
            }
        }

        private void FieldArt()
        {
            for (int id = 12; id < life.Length; id++)
            {
                if (life[id] <= 0) continue;
                float x = fieldX[id], y = fieldY[id], radius = 95 + abilities[id] * 9;
                float alpha = Mathf.Min(1, life[id] * 3);
                int col = SkillTint(id);
                if (id == 18) { Tile(31, x - 44, y - 45 + 5 * Mathf.Sin(boardTime * 6), 37, 37, col, alpha); continue; }
                Tile(35, x, y, 3 * radius, 3 * radius, col, alpha * 0.64f);
                if (id == 16) Tile(34, x, y, 100, 100, Dark, alpha);
                Tile(36, x, y, radius * 2, radius * 2, col, alpha * 0.61f);
                for (int k = 0; k < 8; k++)
                {
                    float a = boardTime * (id == 15 ? 5 : 1.7f) + k * 0.7854f;
                    float r = id == 16 ? radius * (1 - (boardTime * 1.3f + k * 0.29f) % 1) : radius;
                    float xx = x + r * Mathf.Cos(a), yy = y + r * Mathf.Sin(a);
                    if (id == 23) Line(xx, yy, x + r * Mathf.Cos(a + 2.356f), y + r * Mathf.Sin(a + 2.356f), 2, col, 0.64f * alpha);
                    if (id == 15) Tile(12, xx, yy, 34, 34, col, alpha, a + 0.8f);
                    else Tile(id == 13 ? 35 : 37, xx, yy, id == 13 ? 128 : 17, id == 13 ? 128 : 17, col, 0.66f * alpha, a);
                }
            }
        }
    }
}
