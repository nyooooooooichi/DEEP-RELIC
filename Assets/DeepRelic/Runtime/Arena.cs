using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void Arena()
        {
            int tone = (Mathf.FloorToInt((floor - 1) / 5f) + 1) % 6;
            if (cave > 0 || tone != 1)
                Rect(0, 0, 432, 820, cave > 0 ? (cave == 2 ? 0x691060 : 0x007b8b) : elements[tone], 0.16f);
            if (save.shake)
            {
                offsetX = quake * Mathf.Cos(boardTime * 103);
                offsetY = quake * Mathf.Sin(boardTime * 147) * 0.73f;
            }
            if (cave > 0) Deposits();
            if (danger > 0)
            {
                float t = 1 - danger / 1.18f;
                Tile(34, dangerX, dangerY, 114, 114, 0xff2c32, 0.32f);
                Tile(34, dangerX, dangerY, 114 * t, 114 * t, 0xff4218, 0.46f);
                Tile(36, dangerX, dangerY, 118, 118, 0xff6044);
                GlowText("!", dangerX, dangerY - 49, 24, Gold);
            }
            int boss = -1;
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0) continue;
                if (e.boss) boss = i;
                if (e.wind <= 0) continue;
                bool charge = e.kind == 7 || e.kind == 8;
                float d = Mathf.Max(1, Dist(e.x, e.y, e.aimX, e.aimY));
                float len = charge ? (e.boss ? 200 : 150) : d;
                float endX = e.x + len * (e.aimX - e.x) / d;
                float endY = e.y + len * (e.aimY - e.y) / d;
                Line(e.x, e.y, endX, endY, charge ? e.radius * 2 : 8, 0xfa344b, 0.28f);
                Line(e.x, e.y, endX, endY, 2, 0xff8860, 0.94f);
                Tile(36, endX, endY, charge ? 30 : 17, charge ? 30 : 17, Coral);
            }
            for (int i = 0; i < enemies.Length; i++) if (enemies[i].hp > 0) Monster(enemies[i], i);
            Hero();
            // Keep the name outside both the character silhouette and the deposit.
            if (mining >= 0)
            {
                float x = Mathf.Clamp(veinsX[mining], 85, 347);
                float y = Mathf.Min(py, veinsY[mining]) - 73;
                if (y < 157) y = Mathf.Max(py, veinsY[mining]) + 59;
                Rounded(x - 77, y - 14, 154, 28, 14, Dark, 0.84f);
                Label(oreNames[rock[mining]], x, y, 14, Gold, 0, 142);
            }
            for (int i = 0; i < shots.Length; i++)
            {
                Shot b = shots[i];
                if (b.age <= 0) continue;
                int c = b.hostile ? 0xff403b : save.weapon == 2 ? 0xffbf45 : 0x46eeff;
                Line(b.x - b.dx * 0.047f, b.y - b.dy * 0.047f, b.x, b.y, b.radius, c, 0.74f);
                Tile(35, b.x, b.y, 38, 38, c, 0.96f);
                Tile(34, b.x, b.y, b.radius * 2.3f, b.radius * 2.3f, c);
                Tile(34, b.x, b.y, b.radius * 1.3f, b.radius * 1.3f, White);
            }
            for (int i = 0; i < effects.Length; i++) if (effects[i].left > 0) Particles(effects[i]);
            offsetX = offsetY = 0;
            if (hurt > 0)
            {
                Tile(33, 216, 116, 432, -235, 0xff2b18, hurt * 2);
                Tile(33, 216, 704, 432, 235, 0xff2b18, hurt * 2);
            }
            Hud(boss);
        }

        private void Deposits()
        {
            for (int i = 0; i < veinCount; i++)
            {
                float x = veinsX[i], y = veinsY[i];
                int c = rock[i] >= 15 ? 0xff5686 : rock[i] == 0 ? Gold : Aqua;
                if (respawn[i] > 0)
                {
                    Tile(36, x, y + 10, 26, 12, Mist, 0.54f);
                    continue;
                }
                Tile(35, x, y, 104, 95, c, 0.6f);
                Tile(34, x, y + 22, 61, 19, Dark, 0.64f);
                OreIcon(rock[i], x, y - 4, 67);
                Tile(37, x + 7, y - 20, 21, 21, White, 0.55f + Mathf.Sin(time * 3 + i) * 0.42f);
                if (mining == i)
                {
                    Tile(36, x, y, 111, 111, c, 0.64f);
                    Meter(x - 39, y - 49, 78, 11, progress, c);
                }
                if (rock[i] >= 15 && mining != i) GlowText(oreNames[rock[i]], Mathf.Clamp(x, 73, 359), y + 36, 13, c);
            }
        }

        private void Monster(Enemy e, int id)
        {
            float bob = Mathf.Sin(boardTime * (e.kind == 5 ? 10 : 5) + id);
            float size = e.radius * (e.boss ? 3.55f : 3.22f);
            float y = e.y + bob * (e.kind == 5 ? 5 : 1.8f);
            int color = e.elite ? 0xffc585 : 0xffffff;
            int art = e.boss ? bossIcons[e.pattern] : e.variant == 0 ? e.kind : 44 + (e.variant - 1) * 4 + e.kind - 4;
            Tile(34, e.x, e.y + 1.02f * e.radius, size * 0.8f, size * 0.29f, Dark, 0.56f);
            if (e.boss || e.elite) Tile(35, e.x, y, size * 1.6f, size * 1.6f, e.boss ? 0xff3738 : 0xffb333, 0.66f);
            Tile(art, e.x, y, (e.x < px ? 1 : -1) * size, size * (1 + 0.04f * bob), e.wind > 0 ? 0xff9e8d : color, 1, 0.055f * bob);
            if (e.flash > 0) Tile(37, e.x, y, size, size, White, e.flash * 7);
            if (!e.boss && (e.elite || e.hp < e.maxHp))
                Meter(e.x - 20, y - size * 0.56f, 40, 7, e.hp / e.maxHp, e.elite ? Gold : Coral);
            if (e.wind > 0) GlowText("!", e.x, y - size * 0.59f, 22, Coral);
        }

        private void Hero()
        {
            float lift = moving ? Mathf.Abs(Mathf.Sin(walk)) * 5 : 1 + Mathf.Sin(boardTime * 3);
            int sprite = mining >= 0 ? 2 : save.weapon == 1 ? 3 : save.weapon == 2 || (moving && strike <= 0) ? 1 : 0;
            float angle = mining >= 0 ? 0.23f * Mathf.Sin(boardTime * 16) : moving ? Mathf.Sin(walk) * 0.07f : 0;
            float x = px, y = py - lift;
            Tile(34, x, py + 22, 55, 18, Dark, 0.7f);
            Tile(36, x, py + 21, 59, 20, Aqua, 0.8f);
            Tile(35, x, py, 99, 99, 0x22fafa, 0.45f);
            if (safe > 0) Tile(36, x, py, 72, 72, Aqua, 0.42f);
            Tile(sprite, x, y, face * 70, 70, hurt > 0 ? 0xff9896 : 0xffffff, 1, face * angle);
            if (save.weapon == 2 && mining < 0)
                Tile(14, x + face * (23 - strike * 12), y + 7, 41 * face, 41, White, 1, 0.31f * face);
            if (slash > 0)
            {
                float t = 1 - slash / 0.19f;
                Tile(39, x, py, 194, 189, 0x3ddcfe, 1 - t, tilt - 0.74f + t * 1.65f);
                Tile(39, x, py, 171, 164, 0xf7fff6, 1 - t, tilt - 0.49f + t * 1.41f);
            }
            if (strike > 0 && save.weapon > 0)
                Tile(37, x + 31 * Mathf.Cos(tilt), y + 31 * Mathf.Sin(tilt), 40, 40, Gold, strike * 6);
            Meter(x - 24, py + 36, 48, 8, hp / maximum, hp > maximum * 0.25f ? 0x5ce39c : Coral);
        }

        private void Particles(Effect f)
        {
            float a = f.left / f.duration;
            if (f.type == 0) GlowText(f.label, f.x, f.y, f.size * (1 + 0.15f * a), f.color, Mathf.Min(1, a * 3.6f));
            if (f.type == 1) Medal(f.x, f.y, f.size * (0.5f + a), f.color, a);
            if (f.type == 2)
            {
                float size = f.size * 2 * (1 - a * a);
                Tile(35, f.x, f.y, size, size, f.color, a * 0.65f);
                Tile(36, f.x, f.y, size, size, f.color, a);
            }
            if (f.type == 3)
            {
                float x = f.x, y = f.y;
                for (int i = 1; i <= 5; i++)
                {
                    float tx = f.x + (f.dx - f.x) * i / 5 + (i == 5 ? 0 : Mathf.Sin(i * 17) * 9);
                    float ty = f.y + (f.dy - f.y) * i / 5 + (i == 5 ? 0 : Mathf.Cos(i * 19) * 10);
                    Line(x, y, tx, ty, f.size + 4, f.color, a * 0.5f);
                    Line(x, y, tx, ty, f.size, White, a);
                    x = tx;
                    y = ty;
                }
                Tile(37, f.dx, f.dy, 55, 55, f.color, a);
            }
        }

        private void Hud(int boss)
        {
            Tile(33, 216, 71, 432, -142, Dark);
            Rounded(12, 12, 408, 78, 17, Dark, 0.88f);
            Tile(0, 49, 49, 61, 61);
            Label("Lv." + level, 89, 31, 15, Gold, -1);
            Label(cave > 0 ? bgNames[cave] : mode == Normal ? "地下 " + floor + " 階" : modes[mode], 205, 31, 15, White, 0, 121);
            Tile(22, 288, 30, 22, 22);
            Label("" + runGold, 356, 31, 14, Gold, 1, 52);
            Meter(88, 46, 269, 19, hp / maximum, hp > maximum * 0.25f ? 0x19b884 : 0xd63738);
            GlowText(Mathf.CeilToInt(hp) + " / " + Mathf.CeilToInt(maximum), 222, 55, 12, White);
            Meter(88, 68, 269, 9, 1f * xp / needed, 0x5aaeff);
            Tile(34, 389, 51, 40, 40, 0x28435a);
            Rect(381, 43, 5, 16, Gold);
            Rect(392, 43, 5, 16, Gold);
            Zone(Stop, 360, 12, 62, 78);
            if (boss >= 0)
            {
                Enemy b = enemies[boss];
                Rounded(37, 96, 358, 41, 9, Dark, 0.86f);
                Label(bossNames[b.pattern] + (mode == Rush ? "   " + (phase + 1) + " / 6" : ""), 216, 108, 14, Gold);
                Meter(54, 119, 324, 12, b.hp / b.maxHp, 0xfc565d);
            }
            else
            {
                string task = cave > 0 ? Timer(caveTime) + "    採掘 " + (runIron + runOther + runCores) :
                    mode == Practice ? "討伐  " + down : ZoneName() + "   ・   討伐  " + floorKills + " / " + quota;
                Rounded(84, 96, 264, 28, 14, Dark, 0.76f);
                Label(task, 216, 110, 14, White, 0, 245);
            }
            if (chain > 0 && combo > 2 && cave == 0)
                GlowText(combo + "  COMBO", 349, 178, 18, Gold, Mathf.Min(1, chain * 2));
            if (intro > 0 && cave == 0 && mode != Rush)
                GlowText(mode == Normal ? "地下 " + floor + " 階" : modes[mode], 216, 294, 28, Gold, Mathf.Min(1, intro * 2));
            Tile(33, 216, 750, 432, 140, Dark);
            if (stick)
            {
                Tile(34, stickX, stickY, 101, 101, Dark, 0.46f);
                Tile(36, stickX, stickY, 97, 97, Aqua, 0.5f);
                Tile(34, stickX + axisX * 34, stickY + axisY * 34, 39, 39, White, 0.67f);
            }
            else
            {
                Tile(36, 66, 759, 74, 74, Mist, 0.47f);
                Tile(34, 66, 759, 33, 33, Mist, 0.52f);
            }
            if (cave != 3)
            {
                Tile(34, 368, 759, 80, 80, Dark, 0.84f);
                Tile(36, 368, 759, 79, 79, cool > 0 ? Rim : Aqua);
                Tile(35, 368, 759, 72, 72, Aqua, cool > 0 ? 0.1f : 0.4f);
                if (cool <= 0)
                {
                    for (int i = 0; i < 2; i++)
                    {
                        Line(354 + 14 * i, 739, 366 + 14 * i, 751, 4, White);
                        Line(354 + 14 * i, 763, 366 + 14 * i, 751, 4, White);
                    }
                    Label("回避", 368, 779, 12, Aqua);
                }
                else Label("" + Mathf.CeilToInt(cool), 368, 759, 23, Mist);
                Zone(RollAway, 317, 710, 103, 103);
            }
            if (portal > 0 || cave > 0)
                Button(Visit, cave == 1 ? "探索に戻る" : cave > 0 ? "帰還する" : "洞窟へ  " + Mathf.CeilToInt(portal), 126, 731, 180, 58, 0, 17);
            else if (elapsed < 6 || (danger > 0 && floor == 1))
            {
                GlowText(danger > 0 ? "赤い円から離れよう" : "ドラッグで移動", 216, 746, 16, danger > 0 ? Gold : White);
                GlowText("攻撃は自動", 216, 772, 13, Mist);
            }
            else
            {
                for (int i = 0; i < 6; i++)
                {
                    float x = 136 + i * 32;
                    Tile(34, x, 751, 31, 31, Dark, 0.85f);
                    if (abilities[i] > 0) Tile(24 + i, x, 751, 28, 28);
                    else Medal(x, 751, 5, Rim);
                }
                GlowText(Timer(elapsed), 216, 783, 14, Mist);
            }
        }
    }
}
