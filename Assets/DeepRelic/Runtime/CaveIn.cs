using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public interface IFloorInk
    {
        void Plate(float ax, float ay, float bx, float by, float cx, float cy, float x, float y,
            float rotation, float scaleX, float scaleY, float light);
    }

    public sealed partial class Expedition
    {
        public bool Shattering()
        {
            return IsBoard() && fall >= 0.48f && !launching;
        }

        // The same jittered vertex is shared by every plate touching that corner.
        private float CornerX(int col, int row)
        {
            return col * 86.4f + (col == 0 || col == 5 ? 0 : 25 * Mathf.Sin(col * 41 + row * 85 + floor));
        }

        private float CornerY(int col, int row)
        {
            return row * (820 + 2 * menuPad) / 8 - menuPad + (row == 0 || row == 8 ? 0 : 29 * Mathf.Cos(col * 73 + row * 27 + floor));
        }

        public void DrawRift(IFloorInk renderer)
        {
            if (!Shattering() || fall > 1.97f) return;
            for (int i = 0; i < 80; i++)
            {
                int row = Mathf.FloorToInt(i / 10f), col = Mathf.FloorToInt((i % 10) / 2f);
                int edge = (col + row) % 2;
                int side = i % 2;
                float ax = CornerX(col + edge, row), ay = CornerY(col + edge, row);
                float bx = CornerX(col + 1 - edge, row + 1), by = CornerY(col + 1 - edge, row + 1);
                float cx = CornerX(col + (side == 0 ? 1 - edge : edge), row + side);
                float cy = CornerY(col + (side == 0 ? 1 - edge : edge), row + side);
                float x = (ax + bx + cx) / 3, y = (ay + by + cy) / 3;
                float dx = x - 216, dy = y - 440;
                float r = Mathf.Max(1, Dist(0, 0, dx, dy));
                float seedA = Mathf.Sin(i * 37 + floor), seedB = Mathf.Cos(i * 79 + floor);
                float t = Mathf.Clamp((fall - 0.48f - r * 0.00075f) * (1.11f + 0.22f * seedA), 0, 1);
                if (t >= 1) continue;
                float s = 1 - Smooth(t) * 0.94f;
                float kick = 48 * Mathf.Sin(t * Mathf.PI) + 180 * t * t;
                float ex = x + dx / r * kick + 41 * seedB * t;
                float ey = y + dy / r * kick + 440 * t * t - 73 * t;
                renderer.Plate(ax, ay, bx, by, cx, cy, ex, ey, t * t * seedB * 5, s,
                    s * Mathf.Max(0.08f, Mathf.Abs(Mathf.Cos(4 * t + t * seedA))), 1 - t * t);
            }
        }

        private void Fracture()
        {
            float t = fall / 0.48f;
            Rect(0, 0, 432, 820, 0x1a0a26, 0.35f * t);
            for (int i = 0; i < 11; i++)
                Fissure(216, 440, i * 0.5712f + 0.09f * floor, 490, 13, t * 1.55f - (i % 3) * 0.11f, i, 0.96f);
            Tile(35, 216, 440, 440, 440, 0xff8a28, t);
            Tile(0, 216, 440, face * 57, 57, White);
            Rect(0, 0, 432, 820, 0xffdc91, 0.25f * t * t);
            BreakTitle();
        }

        private void BreakTitle()
        {
            float a = Smooth(fall / 0.3f) * (1 - Smooth((fall - 1.18f) / 0.4f));
            if (a <= 0) return;
            uiAlpha = a;
            float top = 217 + 35 * (1 - EaseOut(fall / 0.53f));
            Tile(35, 216, top, 488, 157, 0xff7119, 0.51f);
            Line(45, top, 110, top, 2, Gold);
            Line(322, top, 387, top, 2, Gold);
            Medal(45, top, 7, Sun);
            Medal(387, top, 7, Sun);
            Pop("地層崩壊", 216, top, 42, 0xffdb69, 206, 3);
            uiAlpha = 1;
        }

        private void FreeFall()
        {
            float t = fall - 0.48f;
            float plunge = Smooth((t - 0.13f) / 0.98f);
            float light = Smooth((fall - 2.27f) / 0.45f);
            Tile(35, 216, 434, 646, 910, 0x2859b6, plunge * 0.66f);
            for (int i = 0; i < 2; i++)
            {
                int side = i * 2 - 1;
                for (int j = 0; j < 9; j++)
                {
                    float d = (t * (420 + (j % 3) * 112) + 140 * j + i * 66) % 1210;
                    float x = 216 + side * (224 + Mathf.Sin(j * 17 + side) * 41);
                    Tile(56, x, 1010 - d, 172, 201, 0x384882, plunge * 0.73f, j * 1.9f);
                    if (j % 3 == 0)
                    {
                        Tile(35, x, 980 - d, 160, 129, Aqua, plunge * 0.44f);
                        Tile(10, x, 980 - d, 63, 72, 0x77eaff, plunge, side * 1.15f);
                    }
                }
            }
            for (int i = 0; i < 66; i++)
            {
                float x = (i * 83 + 47) % 432;
                float y = 970 - (i * 181 + (351 + (i % 6) * 196) * t * t * 0.58f) % 1130;
                float len = i % 3 == 0 ? 48 : 13;
                int c = i % 4 == 0 ? Gold : Aqua;
                Line(x, y, x + (216 - x) * 0.017f, y - len * plunge, 1 + i % 2, c, plunge * 0.46f);
                if (i % 4 == 0) Tile(35, x, y, 31, 41, c, plunge * 0.78f);
            }
            // Keep the glowing fissures on the intact outer rock during separation.
            if (t < 0.37f)
            {
                float fade = 1 - Smooth(t / 0.37f);
                Rect(0, 0, 432, 820, 0xffcb77, 0.34f * fade);
                float gap = 808 * t;
                for (int i = 0; i < 11; i++)
                {
                    float a = i * 0.5712f + 0.09f * floor;
                    Fissure(216 + gap * Mathf.Cos(a), 440 + gap * Mathf.Sin(a), a, 490 - gap, 13 * fade, 1, i, fade);
                }
                Tile(35, 216, 440, 545, 545, 0xff9126, fade);
            }
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0 || !Visible(e.x, e.y, 52)) continue;
                float u = Smooth((t - (i % 7) * 0.044f) / 1.38f);
                float x = 216 + (e.x - px) * zoom * (1 - u * 0.81f) + 39 * Mathf.Sin(i * 7) * u;
                float y = 440 + (e.y - py) * zoom * (1 - u) + 390 * u;
                float sz = e.radius * 3.5f * zoom * (1 - u);
                Tile(MonsterArt(e), x, y, sz, sz, White, 1 - u, u * (i % 2 == 0 ? -5 : 5));
            }
            for (int i = 0; i < 30; i++)
            {
                float a = i * 2.4f;
                float speed = 59 + i % 7 * 24;
                float u = Mathf.Clamp(t * 0.83f - (i * 37 % 29) * 0.011f, 0, 1);
                float x = 216 + Mathf.Cos(a) * (48 + speed * u);
                float y = 440 + Mathf.Sin(a) * (43 + speed * u) + 480 * u * u - speed * u;
                float size = (26 + i % 5 * 6) * (1 - u) * Smooth(u * 13);
                Tile(56, x, y, size, size, i % 3 == 0 ? 0xffaf74 : Mist, 1 - u, a + t * 4);
            }
            float heroY = 440 - 62 * Mathf.Sin(Mathf.Min(1, t / 0.76f) * Mathf.PI) + plunge * 41 + 44 * light;
            float scale = 56 + 19 * Mathf.Sin(Mathf.Min(1, t / 0.97f) * Mathf.PI) + 33 * plunge - 32 * light;
            float heroX = 216 + Mathf.Sin(t * 6) * 8;
            Tile(35, heroX, heroY, 185, 260, Aqua, 0.32f + 0.35f * plunge);
            for (int j = -1; j <= 1; j++)
                Line(heroX + j * 20, heroY, heroX + j * 27, heroY - 90 * plunge, 3, White, plunge * 0.4f);
            Tile(0, heroX, heroY, face * scale, scale, White, 1, 0.22f * Mathf.Sin(t * 5));
            BreakTitle();
            float revealDepth = Smooth((fall - 1.58f) / 0.36f) * (1 - light);
            if (revealDepth > 0)
            {
                uiAlpha = revealDepth;
                Pop(bossDead ? "守護者の宝窟" : trainingRun ? "地下1階 突破" : "地下 " + (floor + 1) + " 階", 216, 292, 32, White, 312);
                if (!bossDead && !trainingRun)
                {
                    GlowText(zones[Mathf.FloorToInt(floor / 5f) % 6], 216, 333, 19, Gold);
                    DepthPath(floor + 1, 378, LiftTint(), revealDepth);
                }
                uiAlpha = 1;
            }
            Tile(35, 216, 749, 720, 800, 0xffc358, light);
            Rect(0, 0, 432, 820, 0xfff1c5, 0.78f * light);
        }
    }
}
