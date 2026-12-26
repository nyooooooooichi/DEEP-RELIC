using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int MonsterArt(Enemy e)
        {
            return e.boss ? bossIcons[e.pattern] : e.variant == 0 ? e.kind : 44 + (e.variant - 1) * 4 + e.kind - 4;
        }

        private void Tracks(float y)
        {
            for (int i = -8; i <= 12; i++)
            {
                float x = i * 110;
                if (!Visible(x, y, 180)) continue;
                Rect(x, y - 38, 110, 76, 0x180f14, 0.84f);
                for (int k = 0; k < 5; k++)
                {
                    float sx = x + k * 22;
                    Rect(sx + 1, y - 36, 20, 72, k % 2 == 0 ? 0x754534 : 0x694231, 0.8f);
                    Rect(sx + 2, y - 35, 2, 69, Gold, 0.18f);
                }
                for (int k = -1; k <= 1; k += 2)
                {
                    float sy = y + k * 24;
                    Rect(x, sy, 110, 6, 0x282735);
                    Rect(x, sy, 110, 2, 0x95a7b8);
                }
            }
        }

        private void Ground()
        {
            if (cave == 0)
            {
                // Etched guide marks and mine bridges make the motion legible on the small screen.
                for (int i = -6; i < 10; i++)
                    for (int j = -5; j < 13; j++)
                    {
                        float x = i * 128 + (j + 6) % 2 * 64, y = j * 124;
                        if (!Visible(x, y, 45)) continue;
                        Tile(32, x, y, 21, 3, Navy, 0.36f, -0.25f);
                        Tile(32, x + 16, y + 4, 10, 2, Mist, 0.19f, 0.36f);
                        if ((i + j) % 3 == 0) Medal(x - 10, y + 14, 5, Gold, 0.5f);
                    }
                Tracks(-226); Tracks(788);
                for (int i = 0; i < 2; i++)
                {
                    float edge = i == 0 ? -795 : 1227, wallY = i == 0 ? -665 : 1545;
                    Rect(edge - 14, py - 725, 28, 1450, Navy, 0.84f);
                    Rect(px - 550, wallY - 14, 1100, 28, Navy, 0.84f);
                    for (int j = 0; j < 35; j++)
                    {
                        Tile(56, edge, -656 + j * 65, 86, 90, 0x6e87af);
                        Tile(56, -785 + j * 61, wallY, 89, 89, 0x6e87af);
                    }
                }
                for (int i = 0; i < props.Length; i++)
                {
                    int p = props[i];
                    float x = propX[i], y = propY[i];
                    if (p == 0 || !Visible(x, y, 74)) continue;
                    Tile(34, x, y + 17, 62, 21, Dark, 0.54f);
                    if (p == 1)
                    {
                        Tile(56, x - 13, y + 3, 51, 51, 0xa2b3d0);
                        Tile(56, x + 10, y - 7, 62, 62, 0xc9d3ff);
                    }
                    if (p == 2)
                    {
                        Rect(x - 20, y - 22, 40, 45, 0x391f18);
                        Rect(x - 18, y - 20, 36, 40, 0x915332);
                        for (int k = -1; k <= 1; k += 2)
                        {
                            Line(x - 16, y - k * 18, x + 16, y + k * 18, 4, 0xe5994c);
                            Rect(x - 20, y + k * 17, 40, 4, 0xefbb68);
                        }
                    }
                    if (p == 3)
                    {
                        Tile(35, x, y, 121, 121, 0x43dfff, 0.71f);
                        Tile(10, x, y, 67, 67);
                        Tile(37, x + 10, y - 14, 19, 19, White, 0.7f, boardTime);
                    }
                    if (p == 4)
                    {
                        float visibility = Dist(x, y, px, py) < 143 ? 1 : 0.38f;
                        Tile(15, x, y, 60, 60, White, visibility);
                        Tile(37, x - 5, y - 18, 21, 21, Gold, 1, time);
                    }
                    if (p == 5)
                    {
                        Tile(35, x, y, 97, 97, 0x52ffa4, 0.65f);
                        Tile(36, x, y, 49, 49, 0x55ff98);
                        Rect(x - 4, y - 13, 8, 26, 0x64ff94);
                        Rect(x - 13, y - 4, 26, 8, 0x64ff94);
                    }
                }
            }
            for (int i = 0; i < drops.Length; i++)
            {
                int n = drops[i];
                if (n == 0 || !Visible(dropX[i], dropY[i], 20)) continue;
                float x = dropX[i], y = dropY[i] + Mathf.Sin(i + boardTime * 4) * 2;
                if (n == 5)
                {
                    if (StrataMode())
                    {
                        Tile(35, x, y, 54, 54, 0xffac35, 0.73f);
                        Tile(34, x, y, 26, 26, Navy);
                        Tile(36, x, y, 28, 28, Gold);
                        Tile(24, x, y, 21, 21, Gold);
                        continue;
                    }
                    Tile(34, x, y, 35, 35, Navy);
                    Tile(36, x, y, 36, 36, Aqua);
                    Tile(35, x, y, 58, 58, Aqua, 0.52f);
                    for (int j = -1; j <= 1; j += 2)
                    {
                        Rect(x + j * 7 - 3, y - 8, 6, 13, 0xff554b);
                        Rect(x + j * 7 - 3, y - 10, 6, 5, White);
                        Line(x + j * 7, y + 4, x + j * 3, y + 9, 6, 0xff554b);
                    }
                    Rect(x - 4, y + 6, 8, 6, 0xff554b);
                    continue;
                }
                int c = gemTint[n - 1];
                float size = 8 + n * 2;
                Tile(35, x, y, size * 3, size * 3, c, 0.66f);
                Medal(x, y, size + 2, Navy);
                Medal(x, y, size, c);
                Medal(x - 1, y - 2, size * 0.45f, White);
                if (n > 2) Tile(37, x + 3, y - 5, 13, 13, White, 1, boardTime);
            }
        }

        private void CombatFx(Effect f)
        {
            float a = f.left / f.duration;
            if (f.type == 10)
            {
                Line(f.x, f.y, f.dx, f.dy, f.size * 2, f.color, a * 0.28f);
                Line(f.x, f.y, f.dx, f.dy, f.size * 1.2f, f.color, a * 0.87f);
                Line(f.x, f.y, f.dx, f.dy, f.size * 0.51f, White, a);
            }
            if (f.type == 11)
            {
                float t = 1 - a;
                Tile(f.color, f.x + f.dx * 0.45f * t, f.y + f.dy * 0.37f * t, f.size * 3 * a, f.size * 3 * a, White, a, 2 * t);
            }
            if (f.type == 12) Tile(0, f.x, f.y, f.size, f.size, f.color, a * 0.81f);
        }

        private void Radar()
        {
            if (cave > 0) return;
            Rounded(322, 716, 96, 88, 13, Dark, 0.78f);
            if (StrataMode())
                for (int i = 0; i < integrity.Length; i++)
                {
                    if (integrity[i] <= 0) continue;
                    Medal(370 + (seamX[i] - 216) * 0.033f, 760 + (seamY[i] - 440) * 0.028f, i == focus ? 6 : 3,
                        i == focus ? Gold : SeamColor(i), i == focus ? 1 : 0.55f);
                }
            for (int i = 0; i < props.Length; i++)
            {
                if (props[i] != 4 && props[i] != 5) continue;
                if (props[i] == 4 && Dist(propX[i], propY[i], px, py) > 211) continue;
                Medal(370 + (propX[i] - 216) * 0.033f, 760 + (propY[i] - 440) * 0.028f, 4, props[i] == 4 ? Gold : Aqua);
            }
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0 || (!e.boss && !e.captain)) continue;
                Medal(370 + (e.x - 216) * 0.033f, 760 + (e.y - 440) * 0.028f, 8, Coral);
            }
            float x = 370 + (px - 216) * 0.033f, y = 760 + (py - 440) * 0.028f;
            Tile(35, x, y, 23, 23, Aqua);
            Tile(34, x, y, 7, 7, White);
        }
    }
}
