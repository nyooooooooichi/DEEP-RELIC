using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int WardenTile(Enemy e)
        {
            bool wing = !save.simpleArt && (e.wind > 0 || Mathf.FloorToInt(boardTime * (3 + e.stage)) % 2 == 1);
            return 774 + 2 * region + (wing ? 1 : 0);
        }

        private void WardenBody(Enemy e, float y, float size)
        {
            int tint = e.stage == 2 ? Coral : ruinColors[region];
            size *= 1.05f + e.stage * 0.08f;
            Tile(34, e.x, y + 40, size, size * 0.31f, Dark, 0.78f);
            Tile(35, e.x, y, size * 1.56f, size * 1.62f, tint, 0.75f);
            if (e.stage > 0) Tile(36, e.x, y, size, size, tint, 0.65f);
            if (e.wind > 0) Tile(36, e.x, y, size * 0.94f, size * 0.94f, Coral);
            if (!save.simpleArt) y += 6 * Mathf.Sin(boardTime * 3.4f);
            Tile(WardenTile(e), e.x, y - 9, size, size, e.flash > 0.06f ? 0xffc4ba : Paper);
            if (e.stage > 0)
            {
                for (int j = 0; j < 3; j++)
                {
                    float a = j * 2.0944f + (save.simpleArt ? 0 : boardTime * 1.7f);
                    Tile(37, e.x + 72 * Mathf.Cos(a), y + 68 * Mathf.Sin(a), 18, 18, tint);
                }
            }
        }

        private void DrawRuins()
        {
            float t = save.simpleArt ? 0 : boardTime;
            for (int j = 0; j < 3; j++)
            {
                float xx = shrX[j] - 216, yy = shrY[j] - 440;
                for (int k = 1; k <= 8; k++)
                {
                    float step = k * 0.108f;
                    float tx = 216 + step * xx, ty = 440 + step * yy;
                    if (!Visible(tx, ty, 91)) continue;
                    Tile(34, tx, ty, 78, 53, Dark, 0.52f);
                    if (k % 3 == 0)
                        Tile(788 + region, tx - yy * 0.13f, ty + xx * 0.13f - 25, 80, 80);
                    if (!bossOut && RouteAvailable(j))
                    {
                        float a = Mathf.Atan2(yy, xx) + 1.5708f;
                        Tile(DirectionArt, tx, ty, 21, 21, shrineColors[j], 0.51f + 0.25f * Mathf.Sin(t * 4 - k), a);
                    }
                }
                if (!bossOut && (cacheMask & (1 << j)) == 0 && Visible(shrX[4+j], shrY[4+j], 100))
                {
                    Tile(35, shrX[4+j], shrY[4+j], 117, 106, Gold, 0.55f);
                    Tile(785, shrX[4+j], shrY[4+j] - 12, 77, 77);
                    Tile(37, shrX[4+j]+17, shrY[4+j]-36, 16, 16, Gold, 0.7f + 0.26f * Mathf.Sin(t*4));
                }
            }
            if (!bossOut)
                for (int i = 0; i < 4; i++)
                {
                    float x = shrX[i], y = shrY[i];
                    if (!Visible(x, y, 232)) continue;
                    bool ready = RouteAvailable(i);
                    int tint = ready ? shrineColors[i] : Mist;
                    Tile(34, x, y + 6, 213, 115, Dark, 0.63f);
                    Tile(36, x, y, 205, 106, tint, ready ? 0.84f : 0.31f);
                    if (ready)
                    {
                        Tile(35, x, y - 40, 264, 251, tint, 0.53f);
                        for (int j = 0; j < 7; j++)
                        {
                            float a = t * 0.8f + j * 0.8976f;
                            Tile(37, x + 90 * Mathf.Cos(a), y + 42 * Mathf.Sin(a), 19, 19, tint);
                        }
                    }
                    Tile(770 + i, x, y - 62, 156, 156, ready ? Paper : 0x9798ba);
                    Tile(ready ? 37 : i == 3 ? LockArt : CheckArt, x, y - 139 + 4 * Mathf.Sin(t*3), 32, 32, tint);
                    if (nearShrine == i) Meter(x - 58, y + 55, 116, 15, sealCharge, Gold);
                }
            if (!bossDead && pulseWarn > 0)
            {
                float p = 1 - pulseWarn / 1.28f;
                for (int i = 0; i < PulseLines(); i++)
                {
                    float a = PulseAxis(i), dx = 345 * Mathf.Cos(a), dy = 345 * Mathf.Sin(a);
                    Line(pulseX-dx, pulseY-dy, pulseX+dx, pulseY+dy, 50, 0xff224b, 0.37f);
                    Line(pulseX-dx, pulseY-dy, pulseX+dx, pulseY+dy, 3 + 46*p, 0xff9950, 0.6f);
                    Line(pulseX-dx, pulseY-dy, pulseX+dx, pulseY+dy, 3, 0xffecd1);
                }
            }
        }

        private void DrawRelic()
        {
            int tool = save.relicTool, tint = toolColors[tool];
            float t = save.simpleArt ? 0 : boardTime;
            float x = px - face * 39, y = py - 42 + 6 * Mathf.Sin(t * 4.5f);
            Tile(35, x, y, 77, 77, tint, 0.65f);
            Tile(seals == 3 ? 795 + BoundArt() : 760 + tool, x, y, face * 46, 46, Paper, 1, 0.14f * Mathf.Sin(t * 2));
            if (relicGuard) Tile(36, px, py, 109, 109, Aqua, 0.79f);
            if (relicTrail <= 0) return;
            float age = 1 - relicTrail / 0.42f, a = 1 - age;
            float radius = impactRadius * (0.63f + 0.37f * age);
            if (tool == 0)
            {
                for (int i = 0; i < (relicNova ? 8 : 4); i++)
                {
                    float angle = i * (relicNova ? 0.7854f : 1.5708f) + age * 3.9f;
                    Tile(760, impactX + radius * Mathf.Cos(angle), impactY + radius * Mathf.Sin(angle), 53, 53, White, a, angle + 2.34f);
                }
            }
            if (tool != 0 || relicNova)
                Tile(787, impactX, impactY, radius*2, radius*2, tint, a, t*2);
        }

        private void HuntRadar()
        {
            Rounded(321, 714, 100, 92, 9, bossOut ? Coral : Gold);
            Rounded(323, 716, 96, 88, 8, 0x110f28);
            if (!bossOut)
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = 371 + (shrX[i]-216)*0.034f, y = 759 + (shrY[i]-440)*0.029f;
                    if (i == HuntTarget()) Tile(36,x,y,20,20,Gold);
                    Medal(x,y,10,RouteAvailable(i) ? shrineColors[i] : Rim);
                    if (i < 3 && (cacheMask & (1 << i)) == 0)
                    {
                        float cx = 371 + (shrX[4+i]-216)*0.034f, cy = 759 + (shrY[4+i]-440)*0.029f;
                        if (routePin == 4 + i) Tile(36,cx,cy,20,20,Gold);
                        Medal(cx,cy,6,Gold);
                    }
                }
                Tile(786, 410, 716, 30, 30);
                Zone(OpenChart, 320, 708, 102, 99);
            }
            else
            {
                for (int i = 0; i < enemies.Length; i++)
                {
                    Enemy e = enemies[i];
                    if (e.boss && e.hp > 0) Medal(371 + (e.x-216)*0.034f,759 + (e.y-440)*0.029f,11,Coral);
                }
            }
            Tile(34, 371 + (px-216)*0.034f,759 + (py-440)*0.029f,9,9,Paper);
        }

        private void HuntTime(float x, float y)
        {
            Pop(Timer(elapsed), x, y, 17, Paper, 84, 1.4f);
        }

        private void HuntHud()
        {
            Rounded(42, 72, 348, 46, 8, Dark, 0.91f);
            Tile(786, 70, 95, 40, 40);
            Relief("祭壇 " + seals + "/3", 134, 94, 16, Gold, 100);
            int i = HuntTarget();
            if (i >= 0)
            {
                Relief(i > 3 ? "宝箱" : shrineNames[i], 251, 94, 15, i > 3 ? Gold : shrineColors[i], 120);
                Label("" + Mathf.CeilToInt(Dist(px, py, shrX[i], shrY[i])/10) + "m", 371, 94, 15, Paper, 1, 60);
            }
        }

        private void RelicDeck()
        {
            int tool = save.relicTool;
            bool ready = relicPower >= 100 && activeArt < 0;
            Panel(108, 721, 200, 81, ready ? Gold : Rim, ready ? 0x763872 : 0x25214d, 9);
            Tile(seals == 3 ? 795+BoundArt() : 760+tool, 143, 754, 59, 59);
            if (seals == 3 && ready)
            {
                float pulse = save.reduceFlash || save.simpleArt ? 0.5f : 0.5f + 0.5f * Mathf.Sin(boardTime * 5);
                Tile(37, 158, 738, 11 + 14 * pulse, 11 + 14 * pulse, Gold);
            }
            Pop(ready && seals == 3 ? artNames[BoundArt()] : ready ? "奥義発動" : "奥義  " + Mathf.FloorToInt(relicPower) + "%", 228, 745, 17, ready ? Gold : White, 134, 1.4f);
            Meter(175, 766, 115, 13, relicPower/100, toolColors[tool]);
            if (ready && !bossDead) Zone(RelicBurst, 108, 719, 201, 87);
            for (int i = 0; i < 3; i++)
                if ((shrineMask & (1 << i)) != 0)
                    Tile(763+2*i+(Rune(i*2) ? 0 : 1), 175+38*i, 710, 37, 37);
        }

        private void HuntControl()
        {
            if (bossOut) return;
            int i = HuntTarget();
            if (i >= 0) TargetMarker(shrX[i],shrY[i],i > 3 ? 785 : 770+i,i > 3 ? Gold : shrineColors[i]);
            uiSlide = menuPad;
            if (nearShrine >= 0 && sealCharge >= 1)
                Button(RelicCall, nearShrine == 3 ? "守護者に挑む" : "祭壇を調べる", 113, 606, 206, 62, 0, 18);
            else if (seals == 2)
                GlowText("中央の門へ進むか、3つ目の祭壇で覚醒", 216, 662, 15, Gold);
            else if (elapsed < 9 || seals == 3)
                GlowText(seals == 3 ? "中央の門で守護者に挑もう" : "祭壇に近づこう   右下で地図を開く", 216, 662, 16, Gold);
            uiSlide = 0;
        }
    }
}
