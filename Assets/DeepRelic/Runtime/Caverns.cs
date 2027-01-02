using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int MonsterArt(Enemy e)
        {
            if (e.boss && mode == RelicHunt) return WardenTile(e);
            return e.boss ? bossIcons[e.pattern] + (e.stage > 0 ? 12 : 0) : e.variant == 0 ? e.kind : 44 + (e.variant - 1) * 4 + e.kind - 4;
        }

        private int[] roomGlow = new int[] { 0x4bdeff, 0xadff4e, 0xeb96ff, 0xff9523, 0xffdb71, 0xffcd42 };

        // The mural moves behind the faster, world-space props. Particles
        // use the board clock so opening the map freezes the entire scene.
        private void RoomLights()
        {
            int room = FloorScene(), tint = roomGlow[room];
            float motion = save.reduceFlash ? 0.4f : 1;
            for (int i = 0; i < 2; i++)
            {
                float x = (i == 0 ? -13 : 445) + ParallaxX();
                for (int j = 0; j < 3; j++)
                {
                    float y = 153 + 245 * j + ParallaxY();
                    float flicker = 0.22f + 0.065f * motion * Mathf.Sin(boardTime * 2 + j * 3 + i);
                    Tile(35, x, y, 170, 252, tint, flicker);
                }
            }
            for (int i = 0; i < 22; i++)
            {
                float speed = room == 3 ? 0.27f : room == 1 ? 0.10f : 0.07f;
                float p = (i * 0.371f + boardTime * (speed + (i % 4) * 0.012f)) % 1;
                float x = 6 + (i * 127) % 416 + 14 * Mathf.Sin(i + 5 * p) + ParallaxX();
                float y = 180 + i * 107 % 582 + (room == 1 ? 1 : -1) * 175 * (p - 0.5f) + ParallaxY();
                float glow = Mathf.Sin(p * Mathf.PI) * motion;
                if (room == 1 || room == 3)
                    Tile(32, x, y, room == 3 ? 2 : 4, 6, tint, glow * 0.58f, i + 7 * p);
                else if (i % 3 == 0) Tile(37, x, y, 9, 11, tint, 0.65f * glow);
                else Medal(x, y, 2.5f, tint, 0.54f * glow);
            }
        }

        private void Tracks(float y)
        {
            // Leave the floor visible between sleepers. Pins sit on the same
            // world grid as the ties, even at the camera's minimum zoom.
            for (int i = -8; i < 12; i++)
            {
                float x = i * 132;
                if (!Visible(x + 66, y, 145)) continue;
                Rect(x, y - 31, 132, 68, Navy, 0.35f);
                for (int k = 0; k < 4; k++)
                {
                    float sx = x + k * 33;
                    float top = y - 36 + (k == 2 ? 3 : 0);
                    Rect(sx + 1, top, 22, 77, 0x130f20, 0.87f);
                    Rect(sx + 3, top + 2, 17, 71, k % 2 == 0 ? 0x794a38 : 0x68403b);
                    Rect(sx + 4, top + 2, 3, 69, 0xb97d4c, 0.70f);
                    if (!save.simpleArt) Rect(sx + 12, top + 18 + k * 7, 3, 19, 0x432337, 0.7f);
                }
                for (int k = -1; k <= 1; k += 2)
                {
                    float sy = y + k * 23;
                    Rect(x, sy - 5, 132, 12, 0x151631);
                    Rect(x, sy - 3, 130, 7, 0x565875);
                    Rect(x, sy - 3, 130, 2, 0xa7b2cc);
                    if (!save.simpleArt)
                        for (int j = 0; j < 4; j++)
                        {
                            float pin = x + j * 33 + 8;
                            Rect(pin, sy - 2, 7, 6, 0x35273b);
                            Rect(pin + 1, sy - 2, 4, 4, 0xe7ab61);
                        }
                }
            }
        }

        private void Ground()
        {
            if (cave == 0)
            {
                // Etched guide marks and mine bridges make the motion legible on the small screen.
                for (int i = -8; i < 12; i++)
                    for (int j = -7; j < 15; j++)
                    {
                        float x = i * 128 + (j + 8) % 2 * 64, y = j * 124;
                        if (!Visible(x, y, 45)) continue;
                        Tile(32, x, y, 21, 3, Navy, 0.36f, -0.25f);
                        Tile(32, x + 16, y + 4, 10, 2, Mist, 0.19f, 0.36f);
                        if ((i + j) % 3 == 0) Medal(x - 10, y + 14, 5, Gold, 0.5f);
                    }
                Tracks(-226); Tracks(788);
                for (int i = 0; i < 2; i++)
                {
                    // Draw the wall just outside the walking limits, beyond the outermost veins.
                    float edge = i == 0 ? -1040 : 1472, wallY = i == 0 ? -916 : 1796;
                    Rect(edge - 14, py - 725, 28, 1450, Navy, 0.84f);
                    Rect(px - 550, wallY - 14, 1100, 28, Navy, 0.84f);
                    for (int j = 0; j < 43; j++)
                    {
                        Tile(56, edge, -916 + j * 65, 86, 90, 0x6e87af);
                        Tile(56, -1040 + j * 60, wallY, 89, 89, 0x6e87af);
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
                        Tile(616, x, y - 5, i % 2 == 0 ? 73 : -73, 67, 0xd2ddff);
                    }
                    if (p == 2)
                    {
                        Tile(i % 2 == 0 ? PackArt : 618, x, y - 3, 48, 48);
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
                        Tile(35, x, y, 91, 74, Gold, 0.47f * visibility);
                        Tile(ChestArt, x, y, 60, 60, White, visibility);
                        Tile(37, x - 5, y - 18, 21, 21, Gold, 1, time);
                    }
                    if (p == 5)
                    {
                        Tile(35, x, y, 97, 97, 0x52ffa4, 0.65f);
                        Tile(36, x, y, 49, 49, 0x55ff98);
                        Tile(PotionArt, x, y - 4 + 2 * Mathf.Sin(boardTime * 3 + i), 42, 42);
                    }
                }
            }
            for (int i = 0; i < drops.Length; i++)
            {
                int n = drops[i];
                if (n == 0 || !Visible(dropX[i], dropY[i], 20)) continue;
                float age = Mathf.Min(1, dropAge[i] / 0.26f);
                float x = dropX[i], y = dropY[i] + Mathf.Sin(i + boardTime * 4) * 2 - Mathf.Sin(age * Mathf.PI) * 14;
                if (n == 5)
                {
                    Tile(35, x, y, 56, 56, Gold, 0.66f);
                    Tile(MagnetArt, x, y, 34, 34);
                    continue;
                }
                int tint = gemTint[n - 1];
                float size = (14 + n * 4 + (dropCount[i] > 1 ? 5 : 0)) * (0.55f + 0.45f * EaseOut(age));
                Tile(35, x, y, size * 2, size * 2, tint, attracted[i] ? 0.82f : 0.44f);
                Tile(n == 4 ? GoldGem : GemArt + n - 1, x, y, size, size, White, 1, (1 - age) * 1.8f);
                if (n > 2) Tile(37, x + 6, y - 7, 14, 14, White, 1, boardTime);
            }
        }

        private void Radar()
        {
            if (cave > 0) return;
            if (mode == RelicHunt) { HuntRadar(); return; }
            bool survey = CanSurvey();
            if (survey) Rounded(320, 714, 100, 92, 14, pinnedSeam >= 0 ? Gold : 0x81a0dc, 0.94f);
            Rounded(322, 716, 96, 88, 13, Dark, 0.78f);
            if (StrataMode())
                for (int i = 0; i < integrity.Length; i++)
                {
                    if (integrity[i] <= 0) continue;
                    bool chosen = i == (pinnedSeam >= 0 ? pinnedSeam : focus);
                    float mx = 370 + (seamX[i] - 216) * 0.033f, my = 760 + (seamY[i] - 440) * 0.028f;
                    if (i == pinnedSeam) Tile(36, mx, my, 16, 16, Gold);
                    Medal(mx, my, chosen ? 6 : 3, chosen ? Gold : SeamColor(i), chosen ? 1 : 0.74f);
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
            if (survey)
            {
                Rounded(390, 708, 31, 26, 6, Navy);
                Rect(398, 715, 14, 3, White);
                Rect(409, 715, 3, 14, White);
                Line(398, 729, 410, 717, 3, White);
                Zone(OpenChart, 320, 708, 102, 99);
            }
        }
    }
}
