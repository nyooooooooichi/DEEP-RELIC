using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void PortalFlare()
        {
            float t = 14 - portal;
            Tile(35, 216, 760, 338, 139, Aqua, 0.5f + 0.14f * Mathf.Sin(5 * t));
            for (int j = 0; j < 18; j++)
            {
                float q = (j * 0.39f + t * 0.68f) % 1;
                float x = 216 + (j % 2 == 0 ? -1 : 1) * (74 + 27 * Mathf.Cos(j * 13 + q));
                Tile(37, x, 777 - 93 * q, 12, 12, j % 4 == 2 ? Gold : Aqua, Mathf.Sin(q * Mathf.PI), q * 4);
            }
            if (t < 1.13f) StarBurst(216, 751, t, Aqua);
        }

        // Twin stone doors meet at the cut. The inlaid ring splits back into the walls.
        private void DrawPassage()
        {
            float t = gateAge;
            bool homeward = passage >= 4;
            int gem = passage == 2 ? 0xffa1fc : homeward ? Gold : Aqua;
            float lockIn = Smooth(t / 0.52f);
            float unlock = passage == 5 ? 0 : Smooth((t - 1.01f) / 0.71f);
            float opacity = lockIn * (1 - unlock);
            Rect(0, 0, 432, 820, Dark, 0.84f * opacity);
            for (int k = -1; k <= 1; k += 2)
            {
                float dx = k * (1 - opacity) * 302;
                float x = 216 + dx;
                Rect(x + (k < 0 ? -246 : -1), 0, 247, 820, 0x071326);
                for (int row = 0; row < 10; row++)
                {
                    float y = row * 96 - 15;
                    Tile(56, x + k * (149 + 31 * Mathf.Sin(row * 24)), y, k * 228, 185, 0x456787, 0.77f, k * row);
                    Line(x + k * 11, y, x + k * 82, y - 38, 2, Rim);
                    Line(x + k * 11, y + 5, x + k * 82, y - 33, 1, Gold, 0.32f);
                    Medal(x + k * 30, y - 8, 7, gem, 0.63f);
                }
                Line(x + k * 12, 0, x + k * 12, 820, 9, Dark);
                Line(x + k * 12, 0, x + k * 12, 820, 2.4f, 0xb9863c);
                Line(x + k * 2, 0, x + k * 2, 820, 4, gem, 0.93f);
                for (int j = 0; j < 12; j++)
                {
                    float a = (j - 6) * 0.2618f, b = a + 0.2618f;
                    float ax = k * Mathf.Cos(a), ay = Mathf.Sin(a);
                    float bx = k * Mathf.Cos(b), by = Mathf.Sin(b);
                    Line(x + ax * 124, 337 + ay * 124, x + bx * 124, 337 + by * 124, 9, Navy);
                    Line(x + ax * 124, 337 + ay * 124, x + bx * 124, 337 + by * 124, 2.3f, Gold);
                    Line(x + ax * 134, 337 + ay * 134, x + ax * (j % 3 == 0 ? 149 : 140),
                        337 + ay * (j % 3 == 0 ? 149 : 140), 3, gem, 0.8f);
                }
            }
            float stamp = Smooth((t - 0.23f) / 0.26f) * (1 - Smooth((t - 1.03f) / 0.42f));
            float flash = 1 - Mathf.Min(1, Mathf.Abs(t - DoorClosed) * 4.8f);
            Tile(35, 216, 338, 245 + 150 * flash, 1001, gem, opacity);
            if (stamp > 0)
            {
                uiAlpha = stamp;
                float r = 198 + 14 * stamp + flash * 29;
                Tile(34, 216, 337, r, r, Navy);
                Tile(36, 216, 337, r, r, Gold);
                Tile(36, 216, 337, r - 17, r - 17, gem, 0.65f);
                Tile(35, 216, 337, 403, 394, gem, 0.84f);
                float turn = t * (homeward ? -1 : 1);
                for (int j = 0; j < 12; j++)
                {
                    float a = turn + 0.5236f * j;
                    float x = 216 + Mathf.Cos(a) * (r * 0.5f - 5), y = 337 + Mathf.Sin(a) * (r * 0.5f - 5);
                    Medal(x, y, j % 3 == 0 ? 12 : 6, Gold);
                    if (j % 3 == 0) Tile(37, x, y, 31, 31, White, 0.9f, turn);
                }
                float size = 134 + 23 * flash;
                Tile(passage == 5 ? 15 : passage == 4 ? 0 : passage == 2 ? 59 : 10, 216, 336 - 4 * Mathf.Sin(5 * t), size, size, White);
                Tile(37, 246, 301, 36 + 26 * flash, 36 + 26 * flash, White, 1, 2.5f * turn);
                Tile(33, 216, 491, 465, 96, Dark, 0.9f);
                Tile(33, 216, 586, 465, -97, Dark, 0.9f);
                string place = passage == 4 ? "地下 " + floor + " 階へ" : passage == 5 ? "帰還" : bgNames[passage];
                Pop(place, 216, 506 + 12 * (1 - stamp), 34, White, 307, 2.6f);
                Line(80, 538, 352, 538, 1.5f, Gold);
                Medal(74, 538, 7, Gold);
                Medal(358, 538, 7, Gold);
                GlowText(homeward ? "採掘  " + (veinCount - remaining) + " / " + veinCount :
                    passage == 2 ? "専用素材を探そう" : "鉱石  7 か所", 216, 561, 16, gem);
                uiAlpha = 1;
            }
            for (int j = 0; j < 52; j++)
            {
                float u = (t * 0.75f + j * 0.17f) % 1;
                float x = 216 + (j % 2 == 0 ? -1 : 1) * (u * u * 139 + j * 31 % 125);
                Tile(37, x, (j * 171 + (homeward ? 594 * t : 1553 - 641 * t)) % 932 - 35,
                    5 + j % 10, 5 + j % 10, j % 3 == 0 ? gem : Gold, opacity * (1 - u), t + j);
            }
            StarBurst(216, 334, t - DoorClosed, gem);
            if (!save.reduceFlash) Rect(0, 0, 432, 820, gem, flash * flash * 0.19f);
        }

        private void CaveHud()
        {
            int shade = cave == 2 ? 0xffaceb : Aqua;
            Rounded(34, 70, 364, 39, 12, Dark, 0.91f);
            Label(Timer(caveTime), 78, 89, 17, caveTime < 20 ? Coral : White);
            Line(117, 78, 117, 100, 2, Rim);
            Label("残り " + remaining + " / " + veinCount, 175, 89, 15, shade);
            for (int i = 0; i < veinCount; i++)
            {
                float x = 240 + i * 22;
                Medal(x, 89, 12, i < remaining ? shade : Rim);
                Medal(x, 87, 6, i < remaining ? White : Navy);
            }
            if (haulAge >= 0.69f && haulAge <= 1.19f)
            {
                float pop = Mathf.Sin((haulAge - 0.69f) * 6.28318f);
                Tile(37, 240 + remaining * 22, 89, 41, 41, Gold, pop, haulAge * 6);
            }
        }

        private void HaulSpark()
        {
            if (haul < 0) return;
            int kind = rock[haul], tint = kind >= 15 ? 0xffa4fd : Gold;
            float t = haulAge, q = Smooth((t - 0.21f) / 0.61f);
            float x = veinsX[haul], y = veinsY[haul];
            Tile(36, x, y, 50 + 113 * EaseOut(t * 2), 35 + 85 * EaseOut(t * 2), tint, 1 - Smooth(t * 1.7f));
            StarBurst(x, y, t, tint);
            x += (240 + remaining * 22 - x) * q + 105 * q * (1 - q);
            y += (89 - y) * q - 121 * q * (1 - q) - 55 * (1 - q) * EaseOut(t * 5);
            float a = 1 - Smooth((t - 0.74f) / 0.18f);
            Tile(35, x, y, 131, 131, tint, a);
            Tile(kind < 4 ? 620 + kind : OreArt + kind, x, y, 62 - 42 * q, 62 - 42 * q, White, a, (1 - q) * 0.3f);
        }

        private void DrawHarvest()
        {
            float a = Smooth((harvestTime - 0.14f) / 0.31f);
            uiAlpha = a;
            float y = 338 + 25 * (1 - a);
            Rect(0, 0, 432, 820, Dark, 0.48f);
            Tile(35, 216, y, 511, 230, 0x29daca, 0.76f);
            StarBurst(216, y, harvestTime - 0.19f, Gold);
            Pop("採掘完了", 216, y, 37, Gold, 290, 3);
            GlowText(cave == 1 ? "探索に戻ります" : "報酬を持って帰還します", 216, y + 49, 17, White);
            uiAlpha = 1;
        }

        private void GuardianIntro(Enemy e)
        {
            float age = 1.42f - e.arrival;
            float t = EaseOut(age / 0.31f) * Smooth(e.arrival / 0.4f);
            uiAlpha = t;
            float y = 238 - 25 * (1 - t);
            int tint = guardianColor[e.pattern];
            float x = 86 - 113 * (1 - t);
            Rect(0, y - 59, 432, 118, Navy, 0.96f);
            Tile(35, 113, y, 473, 205, tint, 0.57f);
            for (int i = -1; i <= 1; i += 2)
            {
                float edge = y + i * 59;
                Line(0, edge, 432 * t, edge, 2, tint);
                Line(0, edge + i * 5, 383 * t, edge + i * 5, 1, tint, 0.58f);
            }
            if (mode != RelicHunt) Tile(96 + e.pattern, x, y, 205, 186, White, 0.52f);
            Tile(MonsterArt(e), x, y, 163, 163, White, 1, (t - 1) * 0.21f);
            string step = mode == RelicHunt ? ruinNames[region] : mode == Rush ? (phase + 1) + " / 6" : "地下 " + floor + " 階";
            Label(step + "  ・  守護者出現", 288, y - 46, 14, tint, 0, 213);
            Pop(mode == RelicHunt ? wardenNames[region] : bossNames[e.pattern], 289, y - 2, 27, White, 242, 2);
            Label(guardianHint[e.pattern], 288, y + 25, 15, Gold, 0, 245);
            uiAlpha = 1;
        }

        private void Homecoming()
        {
            float a = Smooth((homeTime - 1.08f) / 0.49f);
            uiAlpha = a;
            Tile(35, 216, 641, 437, 166, Aqua, 0.48f);
            Pop("次の探索は地下 " + pendingFloor + " 階", 216, 633 - 14 * a, 25, White, 284, 2);
            StarBurst(216, 620, homeTime - 1.26f, Gold);
            if (floor >= 5 && floor % 5 == 0 && floor <= 15 && save.depth == floor + 1)
                GlowText("挑戦  ・  遺物探査    " + ruinNames[Mathf.FloorToInt(floor / 5f) - 1], 216, 655, 16, Gold);
            else GlowText("報酬を受け取りました", 216, 655, 16, Aqua);
            Meter(87, 702, 258, 10, (5.2f - homeTime) / 3.7f, Gold);
            Label("ホームに戻ります  " + Mathf.Max(1, Mathf.CeilToInt(5.2f - homeTime)), 216, 738, 16, Mist);
            uiAlpha = 1;
        }

        private void CaveLight()
        {
            int c = cave == 2 ? 0xf3a1ff : 0x6beaff;
            for (int k = 0; k < 3; k++)
            {
                float center = 100 + k * 157 + 13 * Mathf.Sin(boardTime * 0.42f + k);
                Tile(35, center, 275, 87 + k * 26, 790, c, 0.18f, 0.29f);
                Tile(35, center - 34, 275, 21, 650, c, 0.14f, 0.29f);
            }
            for (int i = 0; i < 29; i++)
            {
                float q = (i * 0.316f + boardTime * (0.12f + i % 4 * 0.018f)) % 1;
                float x = 19 + (i * 83 % 387) + 12 * Mathf.Cos(q * 6 + i);
                float y = 731 - 622 * q;
                float p = Mathf.Sin(q * Mathf.PI);
                Tile(35, x, y, 18, 18, c, 0.38f * p);
                Medal(x, y, 2 + i % 3, i % 2 == 1 ? Gold : White, 0.77f * p);
            }
        }

        private void VictoryCut()
        {
            float t = Mathf.Clamp(1 - endSlow / 0.68f, 0, 1);
            float a = EaseOut(t * 5) * (1 - Smooth((t - 0.78f) / 0.22f));
            Line(32, 371, 400, 288, 67, Dark, 0.63f * a);
            Tile(35, 216, 325, 534, 144, 0xff811c, a, -0.221f);
            float d = 239 * EaseOut(t * 2);
            Line(216 - d, 327 + d * 0.22f, 216 + d, 327 - d * 0.22f, 10 * (1 - t), Sun, a);
            Line(216 - d, 327 + d * 0.22f, 216 + d, 327 - d * 0.22f, 4 * (1 - t), White, a);
            StarBurst(216, 325, t * 1.12f, Gold);
            uiAlpha = a;
            Pop("守護者撃破！", 216, 325, 37 + 16 * (1 - EaseOut(t * 3)), Sun, 332, 3);
            uiAlpha = 1;
        }

        // Reused on the workshop reveal and the expedition chest. Visual time only.
        private void RewardRays(float x, float y, float age)
        {
            float q = Mathf.Clamp(age / 1.18f, 0, 1);
            if (q <= 0 || q >= 1) return;
            float glow = Mathf.Sin(q * Mathf.PI);
            for (int i = 0; i < 22; i++)
            {
                float rad = 0.2856f * i + q * 0.33f;
                float r = (93 + 38 * Mathf.Cos(17 * i)) * EaseOut(q * 2);
                float dx = Mathf.Cos(rad), dy = Mathf.Sin(rad);
                Line(x + r * 0.36f * dx, y + r * 0.36f * dy, x + r * dx, y + r * dy,
                    6 + 5 * (i % 3), i % 2 == 1 ? Sun : 0xff8d44, glow * 0.27f);
                Tile(37, x + dx * r, y + dy * r, 14, 14, Gold, glow, q * 4);
            }
            Tile(36, x, y, 225 * EaseOut(q), 225 * EaseOut(q), Gold, glow * 0.72f);
        }
    }
}
