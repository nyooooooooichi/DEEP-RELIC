using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int StarStone = 179, GateInk = 0x171942, GateFace = 0x30397a;
        private string[] gateTracks = new string[] { "攻撃力", "採掘速度", "被ダメージ" };
        private int[] gateSteps = new int[] { 6, 8, 5 };
        private int[] gateTools = new int[] { 148, 21, 181 };

        private void GateEntrances()
        {
            for (int i = 0; i < 2; i++)
            {
                int action = i == 0 ? ToTrials : OpenGates;
                float x = 19 + 213 * i, width = i == 0 ? 207 : 181, y = 84 + PressDepth(action) * 3;
                int c = i == 0 ? 0x96d9ff : Gold;
                Panel(x, y, width, 86, c, i == 0 ? 0x273f7d : 0x522b74);
                Tile(35, x + 35, y + 43, 97, 80, c, 0.44f);
                Tile(i == 0 ? 189 : StarStone, x + 35, y + 43 + Mathf.Sin(time * 3 + i) * 3, 63, 63);
                Tile(37, x + 58, y + 21, 17, 17, White, 0.68f + 0.28f * Mathf.Sin(time * 3));
                Label(i == 0 ? "限定挑戦" : "深淵の三門", x + width / 2 + 26, y + 31, 19, c, 0, 110);
                Label(i == 0 ? "日替わり / 週間" : "道を選んで強化", x + width / 2 + 26, y + 59, 13.5f, White, 0, 111);
                Zone(action, x, 83, width, 89);
            }
        }

        private int GateIcon(int kind)
        {
            return kind == 3 ? bossIcons[save.gateBoss] : gateIcons[kind];
        }

        private string GateTitle()
        {
            return "第" + floor + "門" + (fierce ? "・強敵" : "・通常");
        }

        private string GateHint(int kind)
        {
            if (kind == 3) return "守護者を倒す";
            string mine = "鉱脈 " + GateQuota(kind) + "個";
            if (kind == 0) return mine + "を破壊";
            return mine + (kind == 1 ? "  ・  討伐 " : "  ・  結晶 ") + GateGoal(kind) + (kind == 1 ? "体" : "個");
        }

        // Each arch is built from rows of masonry, recessed light and a moving rune.
        private void GateArch(float x, float y, int icon, int color, float size)
        {
            float unit = size / 32;
            for (int row = 0; row < 8; row++)
            {
                float inset = row == 0 ? 9 : row == 1 ? 5 : row == 2 ? 2 : 0;
                float w = (16 - inset) * unit;
                float top = y + (4 * row - 16) * unit;
                Rect(x - w, top, w * 2, unit * 4, row % 2 == 0 ? 0x5d60ad : 0x404688);
                Rect(x - w, top, w * 2, unit * 0.65f, row % 2 == 0 ? 0x9193de : 0x7675c6);
                if (row == 0) continue;
                w -= 4 * unit;
                Rect(x - w, top, w * 2, unit * 4, color);
                w -= unit;
                Rect(x - w, top, w * 2, unit * 4, GateInk);
            }
            Rect(x - 17 * unit, y + 15 * unit, size + 2 * unit, 2 * unit, 0x363869);
            Rect(x - 15 * unit, y + 15 * unit, size - 2 * unit, unit, color);
            Tile(35, x, y + unit, size, size, color, 0.83f);
            for (int j = 0; j < 7; j++)
            {
                float p = (time * 0.31f + j * 0.37f) % 1;
                float u = x + (j * 7 % 23 - 11) * unit;
                Tile(37, u, y + (13 - 24 * p) * unit, 3 * unit, 3 * unit, color, Mathf.Sin(p * Mathf.PI));
            }
            Tile(icon, x, y + (2 + Mathf.Sin(time * 2.8f + x)) * unit, size * 0.85f, size * 0.85f);
            Medal(x, y - 14 * unit, 3.3f * unit, Gold);
            Medal(x, y - 14 * unit, 1.7f * unit, White);
        }

        private int SealCount(int bits)
        {
            int n = 0;
            for (int i = 0; i < 12; i++) if ((bits & (1 << i)) != 0) n++;
            return n;
        }

        private void DrawGateHall()
        {
            Header("深淵の三門");
            Panel(18, 88, 396, 240, 0xa984fe, GateInk);
            for (int i = -1; i <= 1; i += 2)
            {
                float x = 216 + i * 133;
                Tile(35, x, 204, 133, 193, 0x7858ff, 0.56f);
                for (int j = 0; j < 3; j++)
                {
                    float h = 38 + (3 - j) * 23;
                    Rect(x + (j * 28 - 39) * i - 10, 244 - h, 21, h, 0x352b74);
                    Rect(x + (j * 28 - 39) * i - 10, 244 - h, 21, 5, 0x5958ac);
                }
                Tile(187, x, 210, 88, 88);
                Tile(37, x + 20 * i, 181, 24, 24, White, 0.55f + 0.42f * Mathf.Sin(time * 3 + i));
            }
            GateArch(216, 171, bossIcons[save.gateBoss], 0xb786ff, 131);
            Tile(35, 216, 253, 330, 37, 0x9f68ff, 0.56f);
            Pop("第三門    " + bossNames[save.gateBoss], 216, 266, 20, White, 352);
            Label("突破 " + save.gateClears + "回", 44, 302, 15, Gold, -1, 134);
            Label("強敵での最高記録   " + save.bestGates + " / 3門", 390, 302, 15, Aqua, 1, 219);
            Panel(18, 345, 396, 133, 0x6578cc, GateFace);
            Tile(StarStone, 58, 384, 59, 59);
            Label("星石   " + save.starStones, 101, 373, 21, Gold, -1, 226);
            Label("強敵の道は時間制限あり。報酬2倍！", 101, 402, 15, White, -1, 292);
            Line(36, 426, 397, 426, 1.5f, 0x626fc2);
            Label("鉱脈と結晶で星灯をためて、タップで全方位攻撃", 216, 450, 15, Mist, 0, 364);
            Button(GateTargets, "守護者を選ぶ", 18, 498, 193, 62, 2, 18);
            Button(GateUpgrades, "星石で強化", 221, 498, 193, 62, 1, 18);
            if (GateKeys(true) > 0) Ping(193, 505);
            for (int i = 0; i < 3; i++)
                if (save.gateRanks[i] < 5 && save.starStones >= GateCost(i)) { Ping(394, 505); break; }
            Button(PlanGates, "第一門の道を選ぶ", 43, 585, 346, 74, 0, 22);
            Label("装備・精霊はそのまま   /   通常の階は進みません", 216, 687, 14, Mist, 0, 397);
        }

        private void DrawGateBook()
        {
            Header("守護者を選ぶ");
            Label("通常 " + SealCount(save.gateWins) + " / 12", 115, 109, 17, Aqua);
            Label("強敵 " + SealCount(save.gateCrowns) + " / 12", 317, 109, 17, Gold);
            for (int i = 0; i < 12; i++)
            {
                bool on = save.gateBoss == i;
                float x = 21 + i % 4 * 99, y = 137 + Mathf.FloorToInt(i / 4f) * 112;
                int bit = 1 << i;
                Panel(x, y, 92, 103, on ? Gold : 0x6981cf, on ? 0x5e4aa9 : GateFace, 9);
                Tile(bossIcons[i], x + 46, y + 44, on ? 76 : 70, on ? 76 : 70);
                if (on) Tile(CheckArt, x + 77, y + 14, 26, 26);
                for (int j = 0; j < 2; j++)
                {
                    bool done = ((j == 0 ? save.gateWins : save.gateCrowns) & bit) != 0;
                    Rounded(x + 10 + j * 38, y + 84, 34, 8, 3, done ? (j == 0 ? Aqua : Gold) : GateInk);
                }
                Zone(GateSelect + i, x, y, 92, 103);
            }
            Panel(20, 482, 392, 118, 0x9674db, GateInk);
            Label(bossNames[save.gateBoss], 216, 507, 21, White);
            Tile(KeyArt, 58, 547, 43, 43);
            Label("初回のカギ    通常  +" + GateKeys(false) + "    強敵  +" + GateKeys(true), 235, 542, 17, Gold, 0, 310);
            Label("強敵を先に倒すと通常の分も獲得", 235, 573, 14, Mist);
            Button(OpenGates, "選択を確定", 57, 621, 318, 65, 0, 20);
        }

        private void DrawGateForge()
        {
            Header("星石で強化");
            Panel(20, 91, 392, 97, 0xb898fa, GateFace);
            Tile(StarStone, 71, 140, 74, 74);
            Label("星石   " + save.starStones, 125, 121, 23, Gold, -1, 256);
            Label("深淵の三門だけで効果が続きます", 125, 157, 16, White, -1, 269);
            for (int i = 0; i < 3; i++)
            {
                int rank = save.gateRanks[i], cost = GateCost(i);
                float y = 207 + i * 142;
                Panel(20, y, 392, 129, gateTint[i], GateInk);
                Tile(35, 72, y + 61, 102, 105, gateTint[i], 0.54f);
                Tile(gateTools[i], 72, y + 58, 68, 68);
                Label(gateTracks[i], 122, y + 30, 19, White, -1, 133);
                BadgeText("Lv." + rank, 390, y + 30, 18, gateTint[i], 1, 86);
                string sign = i == 2 ? "-" : "+";
                string next = rank == 5 ? "" : " → " + sign + ((rank + 1) * gateSteps[i]) + "%";
                Label((rank == 0 ? "" : sign) + (rank * gateSteps[i]) + "%" + next, 122, y + 67, 17, Gold, -1, 138);
                for (int j = 0; j < 5; j++)
                    Rounded(121 + j * 26, y + 93, 22, 10, 3, rank > j ? gateTint[i] : GateFace);
                if (rank == 5) Label("MAX", 333, y + 83, 23, Aqua);
                else Button(GateBuy + i, "星石 " + cost + "  強化", 269, y + 53, 128, 58, save.starStones >= cost ? 0 : 2, 16);
            }
            Label("門を突破すると星石が手に入ります", 216, 669, 17, Gold);
        }

        private void DrawGatePath()
        {
            Header("深淵の三門");
            Line(76, 121, 356, 121, 5, GateFace);
            if (gateIndex > 0) Line(76, 121, 76 + gateIndex * 140, 121, 4, Aqua);
            for (int j = 0; j < 3; j++)
            {
                float center = 76 + 140 * j;
                int tint = j < gateIndex ? Aqua : j == gateIndex ? Gold : Rim;
                Rounded(center - 50, 101, 100, 40, 11, tint);
                Rounded(center - 48, 103, 96, 36, 9, j == gateIndex ? 0x74431e : GateInk);
                Label("第" + (j + 1) + "門", center, 121, 17, j > gateIndex ? Mist : tint);
                if (j < gateIndex) Tile(CheckArt, center + 37, 114, 22, 22);
            }
            Label(gateIndex == 0 ? "道を選ぶと探索開始" : "突破！  HP +20%     星石 +" + gateStones + "   保存済み", 216, 173, 17, White, 0, 385);
            for (int j = 0; j < 2; j++)
            {
                bool hard = j == 1;
                int action = hard ? GateFierce : GateQuiet, kind = PathKind(hard);
                int accent = hard ? 0xff9569 : 0x71efff;
                float x = 14 + 205 * j, y = 206 + 3 * PressDepth(action), mid = x + 99;
                Panel(x, y, 198, 406, accent, hard ? 0x43203e : 0x1d3161);
                Rounded(x + 5, y + 5, 188, 43, 8, hard ? 0x992947 : 0x22519d);
                Label(hard ? "強敵  ・  " + GateSeconds() + "秒" : "通常  ・  無制限", mid, y + 27, 18, White);
                GateArch(mid, y + 116, GateIcon(kind), accent, 103);
                Label(kind == 3 ? bossNames[save.gateBoss] : gateNames[kind], mid, y + 195, 20, accent, 0, 184);
                Label(GateHint(kind), mid, y + 226, 16, White, 0, 179);
                Line(x + 13, y + 250, x + 185, y + 250, 1.5f, hard ? 0xb24c6b : 0x3866b8);
                Tile(kind == 3 ? KeyArt : gateEmblems[kind], mid - 46, y + 277, 31, 31);
                Label(kind == 3 ? "カギ +" + GateKeys(hard) : gateSigns[kind], mid + 19, y + 278, 18, Gold, 0, 103);
                Label(kind == 3 ? "初回の突破報酬" : gateGifts[kind], mid, y + 310, 15, White, 0, 178);
                Rounded(x + 9, y + 341, 180, 54, 9, hard ? 0xe06237 : 0x1670bf);
                Rect(x + 14, y + 342, 170, 3, accent);
                Tile(StarStone, mid - 65, y + 367, 34, 34);
                Label("星石 +" + GatePrize(hard), mid, y + 367, 19, White, 0, 96);
                Tile(Chevron, mid + 66, y + 367, 22, 22);
                Zone(action, x, 206, 198, 408);
            }
            Label("強敵は敵のHP +35%   攻撃力 +30%   雷撃あり", 216, 644, 15, Coral, 0, 389);
            if (gateIndex == 0)
            {
                Label("突破で印を獲得。効果は帰還まで続きます", 216, 691, 16, Mist, 0, 388);
                Label("雷撃は光の帯から離れるか、星灯で無効化！", 216, 724, 15, Gold, 0, 383);
            }
            else
            {
                Meter(39, 684, 224, 11, hp / maximum, Aqua);
                Label("HP  " + Mathf.CeilToInt(hp) + " / " + Mathf.CeilToInt(maximum), 152, 717, 16, White);
                Button(GateExit, "帰還する", 285, 674, 125, 60, 2, 16);
                int at = 0;
                for (int j = 0; j < 3; j++)
                {
                    if ((gateMarks & (1 << j)) == 0) continue;
                    float x = gateIndex == 1 ? 216 : 115 + 200 * at++;
                    Tile(gateEmblems[j], x - 76, 775, 32, 32);
                    Label(gateGifts[j], x + 19, 775, 15, gateTint[j], 0, 154);
                }
            }
            if (gateConfirm)
            {
                hitCount = 0;
                Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.86f);
                Panel(26, 253, 380, 280, Gold, GateInk);
                NavKey(true, 370, 289);
                Label("ここで帰還しますか？", 216, 309, 24, Gold, 0, 238);
                Label("突破した門の報酬は残ります", 216, 363, 17, White);
                Label("今回の印と技はリセットされます", 216, 396, 16, Mist);
                Button(GateStay, "続ける", 44, 442, 164, 64, 1, 18);
                Button(GateReturn, "帰還する", 224, 442, 164, 64, 2, 18);
                DismissOutside(GateStay, 26, 253, 380, 280);
            }
        }

        private void GateTime(float x, float y)
        {
            if (gateSeal > 0 || bossDead) return;
            float remain = Mathf.CeilToInt(Mathf.Max(0, GateSeconds() - clock));
            Pop(Timer(fierce ? remain : elapsed), x, y, 18, fierce ? (remain < 15 ? Coral : Gold) : Aqua, 76);
        }

        private void GateHud()
        {
            if (gateKind == 3 || gateSeal > 0) return;
            int extra = GateGoal(gateKind);
            int count = gateKind == 1 ? floorKills : recovered - gateCrystals;
            int c = gateTint[gateKind];
            Rounded(28, 70, 376, 49, 9, GateInk, 0.94f);
            Label("鉱脈 " + Mathf.Min(broken, required) + " / " + required, 45, 86, 16, White, -1, 141);
            string other = extra == 0 ? gateNames[0] : (gateKind == 1 ? "討伐 " : "結晶 ") + Mathf.Min(count, extra) + " / " + extra;
            Label(other, 386, 86, 16, c, 1, 164);
            Meter(45, 101, extra == 0 ? 342 : 160, 10, 1f * broken / required, Aqua);
            if (extra > 0) Meter(226, 101, 161, 10, 1f * count / extra, c);
        }

        private void DrawGateSurge()
        {
            // Same coordinates and half-width as the collision test.
            float t = arcClock > 0 ? 1 - arcClock / ArcNotice : 1;
            float a = arcClock > 0 ? 1 : -arcClock * 4;
            int tint = arcClock > 0 ? 0xffc02d : White;
            for (int i = 0; i < 2; i++)
            {
                if ((arcMask & (1 << i)) == 0) continue;
                float x = i == 0 ? arcX : px, y = i == 0 ? py : arcY;
                float u = i == 0 ? 0 : 1, v = 1 - u;
                float length = i == 0 ? 735 : 335;
                Line(x - length * u, y - length * v, x + length * u, y + length * v, 2 * ArcHalf, tint, a * (0.16f + t * 0.11f));
                for (int k = -1; k <= 1; k += 2)
                {
                    float rx = x + k * v * ArcHalf, ry = y + k * u * ArcHalf;
                    Line(rx - length * u, ry - length * v, rx + length * u, ry + length * v, 3, tint, a);
                    for (int j = -8; j <= 8; j++)
                    {
                        float d = j * 85;
                        float mark = k * ArcHalf * (1 - t);
                        Tile(37, x + u * d + v * mark, y + v * d + u * mark, 15, 15, White, a * 0.84f);
                    }
                }
                if (arcClock < 0)
                {
                    Line(x - length * u, y - length * v, x + length * u, y + length * v, 36, tint, a * 0.68f);
                    Fissure(x - length * u, y - length * v, i == 0 ? 1.5708f : 0, 2 * length, 6, 1, arcNumber, a);
                }
            }
        }

        private void GateControl()
        {
            if (gateSeal > 0)
            {
                Tile(35, 216, 344, 493, 125, 0x4599ff, 0.87f);
                Pop("第" + gateIndex + "門   突破！", 216, 344, 30, White, 360);
                return;
            }
            if (bossDead) return;
            if (fierce && arcClock > 0)
            {
                Rounded(81, 602, 270, 34, 7, GateInk, 0.93f);
                GlowText(lantern >= 100 ? "星灯で雷撃を無効化！" : "光の帯から離れよう！", 216, 619, 17, Gold);
            }
            if (gateFlash > 0)
            {
                float t = gateFlash / 0.52f;
                for (int k = 0; k < 12; k++)
                {
                    float a = k * Mathf.PI / 6 + t * 0.3f;
                    float r = 240 * (1 - t * t);
                    Tile(37, 216 + r * Mathf.Cos(a), 440 + r * Mathf.Sin(a), 33 * t, 33 * t, k % 2 == 0 ? Gold : Aqua, t);
                }
            }
            bool ready = lantern >= 100;
            int c = ready ? Gold : 0x829dff;
            uiSlide = menuPad;
            if (ready) Tile(35, 216, 686, 269, 96, c, 0.51f + 0.24f * Mathf.Sin(time * 5));
            Panel(114, 654, 204, 58, c, ready ? 0x773a30 : GateInk, 9);
            Tile(StarStone, 143, 683, 43, 43);
            Label(ready ? "星灯解放！" : "星灯   " + Mathf.FloorToInt(lantern) + "%", 232, 675, 18, ready ? Gold : White, 0, 147);
            Meter(170, 691, 126, 11, lantern / 100, ready ? Gold : Aqua);
            if (ready) Zone(LightGate, 107, 648, 218, 71);
            uiSlide = 0;
        }

        private void GateSummary()
        {
            Pollen(23, Gold);
            string title = success ? "三門突破！" : gateTimeout ? "時間切れ" : hp <= 0 ? "探索終了" : "帰還完了";
            Pop(title, 216, 91, 33, success ? Gold : White, 360);
            Panel(22, 144, 388, 450, 0xb996fb, GateInk);
            StarBanner(2, 208, 378, 115);
            Tile(35, 216, 206, 200, 149, Gold, 0.61f);
            Tile(success ? 191 : 189, 216, 207, 103, 103);
            if (success) StarBurst(216, 211, uiAge, Gold);
            Label("突破 " + gateIndex + " / 3門    ・    強敵 " + gateDanger + "門", 216, 294, 20, White);
            Label("獲得報酬    保存済み", 216, 336, 16, Gold);
            for (int i = 0; i < 4; i++)
            {
                float x = 52 + 174 * (i % 2), y = i < 2 ? 383 : 440;
                int id = i == 0 ? StarStone : i == 1 ? 22 : i == 2 ? TomeArt : KeyArt;
                int value = i == 0 ? gateStones : i == 1 ? runGold : i == 2 ? runBooks : runKeys;
                string word = i == 0 ? "星石" : i == 1 ? "金貨" : i == 2 ? "強化本" : "カギ";
                Rounded(x - 12, y - 24, 166, 49, 8, GateFace);
                Tile(id, x + 17, y, 40, 40);
                Label(word + " +" + value, x + 45, y, 17, value > 0 ? White : Mist, -1, 101);
            }
            Line(47, 485, 385, 485, 1, Rim);
            Label("討伐 " + down + "    鉱脈 " + runVeins + "    星灯 " + gateBursts + "回", 216, 514, 16, Aqua, 0, 336);
            Label("探索時間   " + Timer(elapsed) + (save.spirit > 0 ? "      精霊の絆 +" + bondGain : ""), 216, 556, 16, Mist);
            Button(OpenGates, "深淵の三門へ", 64, 618, 304, 72, 0, 20);
            Button(GoHome, "ホームへ", 66, 708, 169, 59, 2, 17);
            Button(ToggleStats, "記録", 245, 708, 120, 59, 1, 17);
        }
    }
}
