using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void ArtBookSheet()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + menuPad * 2, Dark, 0.88f);
            DismissOutside(RelicBack, 16, 38, 400, 742);
            Panel(16, 38, 400, 742, Gold, 0x201839, 12);
            NavKey(true, 381, 74);
            Relief("奥義帳", 216, 79, 24, Gold, 164);
            Tile(802, 102, 78, 50, 50);
            for (int i = 0; i < 3; i++)
            {
                float x = 29 + i * 126;
                bool on = i == previewRegion, open = i < OpenRegions();
                Panel(x, 117, 122, 66, on ? ruinColors[i] : Rim, on ? 0x493770 : 0x272344, 7);
                Relief(ruinNames[i], x + 61, 137, 14, open ? Paper : Mist, 112);
                Label(open ? BookCount(i) + " / 6" : "地下" + regionsAt[i] + "階", x + 61, 163, 14, open ? Gold : Mist);
                Zone(ArtRegion + i, x, 117, 122, 66);
            }
            Label("祭壇を3つ巡ると、奥義が変化", 216, 210, 16, Paper, 0, 357);
            for (int i = 0; i < 6; i++)
            {
                bool selectedArt = i == previewArt;
                int tint = i % 2 == 0 ? Aqua : 0xff9659;
                int bestTime = save.artTimes[previewRegion * 6 + i];
                float x = 31 + (i % 2) * 188, y = 237 + Mathf.FloorToInt(i / 2f) * 89 + 3 * PressDepth(ArtChoose + i);
                Panel(x, y, 181, 82, selectedArt ? Gold : Rim, i % 2 == 0 ? 0x143761 : 0x512135, 8);
                Tile(35, x+36, y+39, 86, 91, tint, selectedArt ? 0.8f : 0.32f);
                Tile(795+i, x+35, y+41, 60, 60);
                Relief(artNames[i], x+122, y+25, 16, selectedArt ? Gold : Paper, 100);
                if (bestTime > 0) Tile(CheckArt, x+86, y+56, 26, 26);
                Label(bestTime > 0 ? Timer(bestTime) : "未記録", x+(bestTime>0?134:122), y+56, 14, bestTime>0 ? Aqua : Mist, 0, 80);
                Zone(ArtChoose+i, x, y, 181, 82);
            }
            int tool = Mathf.FloorToInt(previewArt / 2f), rune = 2 + previewArt % 2;
            Panel(30, 517, 372, 117, 0x8278bb, 0x16132f, 9);
            Tile(760+tool, 57, 553, 44, 44);
            Relief(relicNames[tool], 132, 553, 16, White, 92);
            Pop("+", 193, 553, 20, Gold, 30);
            Tile(763+rune, 242, 553, 47, 47);
            Relief(runeNames[rune], 323, 553, 16, rune == 2 ? Aqua : 0xff9856, 109);
            Label(artNotes[previewArt], 216, 603, 15.5f, White, 0, 348);
            Label("守護者戦で奥義を使って勝つと記録", 216, 663, 15, Lavender, 0, 360);
            bool available = previewRegion < OpenRegions();
            Button(RelicBack, "戻る", 31, 694, 132, 62, 2, 17);
            Button(available ? ArtPlan : RelicBack, available ? "この奥義を狙う" : "未解放", 172, 694, 228, 62, available ? 0 : 2, 18);
        }

        // The hit origin stays in world space. Wheel techniques follow the hero,
        // while the cannon telegraphs each landing point before the next impact.
        private void ArtField()
        {
            if (activeArt < 0 || bossDead) return;
            int k = activeArt, tint = k % 2 == 0 ? 0x79eaff : 0xffad4f;
            float t = Mathf.Clamp(1 - artDelay / artPeriod[k], 0, 1);
            float x = artX, y = artY, r = artRadius;
            float spin = save.simpleArt ? 0 : (artBeat+t)*2.2f;
            if (k < 2)
            {
                float ring = r * (k == 0 ? 0.3f+0.7f*t : 0.92f);
                Tile(36, x, y, ring*2, ring*2, tint, 0.7f);
                int count = k == 0 ? 6 : 2;
                for (int i = 0; i < count; i++)
                {
                    float a = spin + 6.28319f * i / count;
                    float bx = x + ring * Mathf.Cos(a), by = y + ring * Mathf.Sin(a);
                    float size = k == 0 ? 42 : 79;
                    if (!save.simpleArt)
                    {
                        for (int j = 1; j <= 3; j++)
                        {
                            float back = a - j * 0.12f;
                            Tile(35, x+ring*Mathf.Cos(back), y+ring*Mathf.Sin(back), size, size, tint, 0.68f/j);
                        }
                    }
                    Tile(795+k, bx, by, size, size, Paper, 0.96f, a+1.57f);
                }
                return;
            }
            if (k == 2)
            {
                Tile(36, x, y, 2*r, 2*r, tint, 0.84f);
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 1.0472f;
                    float bx = x + r*Mathf.Cos(a), by = y + r*Mathf.Sin(a);
                    Line(bx, by, x+r*Mathf.Cos(a+2.0944f), y+r*Mathf.Sin(a+2.0944f), 4, tint, 0.46f);
                    Tile(797, bx, by-13, 53, 53, Paper, 0.88f);
                }
                return;
            }
            if (k == 3)
            {
                Tile(798, px, py-98, 83, 83, Paper, 0.92f, -0.17f+t*0.34f);
                return;
            }
            Tile(36, x, y, 2*r, 2*r, tint, 0.85f);
            Tile(36, x, y, 2*r*t, 2*r*t, tint, 0.69f);
            float extent = k == 4 ? 174 : 103, h = (1-t*t)*356;
            float sx = x + (k == 4 ? 0 : h*0.44f);
            Tile(34, x, y, extent*(0.46f+t), extent*0.37f, Dark, 0.71f);
            if (!save.simpleArt)
                for (int i = 1; i < 5; i++)
                    Tile(35, sx + (k == 4 ? 0 : 10*i), y-h-23*i, extent, extent, tint, 0.75f/i);
            Tile(795+k, sx, y-h-31, extent, extent, Paper, 0.93f, 0.15f*spin);
        }
    }
}
