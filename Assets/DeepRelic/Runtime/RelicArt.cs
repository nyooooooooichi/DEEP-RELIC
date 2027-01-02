using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void RelicEntrance()
        {
            bool open = OpenRegions() > 0;
            float y = 661 + PressDepth(ToRelics) * 3;
            Panel(23, y, 386, 53, open ? Gold : 0x847cb8, open ? 0x532c73 : 0x29254c, 7);
            Tile(open ? 786 : LockArt, 54, y + 26, 48, 48);
            if (toast > 0)
            {
                Relief(notice, 233, y + 26, 16, Gold, 296);
                Zone(ToRelics, 23, 659, 386, 57);
                return;
            }
            Pop("遺物探査", 139, y + 26, 19, open ? Gold : Lavender, 113, 1.4f);
            Label(!open ? "地下5階クリアで解放" : OpenRegions() > save.relicSeen ? "新しい遺跡を発見！" : "遺晶  " + save.relicDust, 369, y + 26, 15, open ? Aqua : Lavender, 1, 172);
            if (open) Tile(Chevron, 388, y + 26, 17, 17);
            Zone(ToRelics, 23, 659, 386, 57);
        }

        private void RelicScreen()
        {
            float m = menuPad;
            int tint = ruinColors[region], tool = save.relicTool;
            int rank = save.relicRanks[tool];
            bool open = region < OpenRegions();
            Rect(0, -m, 432, 820 + m * 2, 0x16102e);
            Tile(35, 216, 330, 740, 835, tint, 0.15f);
            uiSlide = -m;
            Header("遺物探査");
            uiSlide = -0.83f * m;
            Panel(13, 78, 406, 164, tint, 0x130d2f, 8);
            Tile(792 + region, 216, 160, 400, 156);
            Rect(16, 82, 400, 31, 0x0a0a26, 0.71f);
            Tile(769, 37, 97, 30, 30);
            Pop("遺晶 " + Grouped(save.relicDust), 115, 97, 15, Gold, 123, 1.15f);
            Pop(save.relicTimes[region] > 0 ? "最速 " + Timer(save.relicTimes[region]) : "初回クリア   カギ ×1", 315, 97, 15, White, 180, 1.1f);
            float bob = save.simpleArt ? 0 : 4 * Mathf.Sin(time * 2.4f);
            Tile(34, 329, 218, 112, 22, Dark, 0.7f);
            Tile(35, 331, 176, 164, 139, tint, 0.61f);
            Tile(774 + 2 * region + (save.simpleArt ? 0 : Mathf.FloorToInt(time * 2.4f) % 2), 333, 167 + bob, 136, 136);
            Rounded(23, 177, 226, 52, 6, 0x100c26, 0.77f);
            Pop(ruinNames[region], 136, 156, 26, White, 211, 2.2f);
            Pop(wardenNames[region], 136, 191, 16, tint, 206, 1.2f);
            Label(open ? "討伐報酬   遺晶 ×" + (3 + 2 * region) : "地下" + regionsAt[region] + "階クリアで解放", 136, 215, 14, Gold, 0, 208);
            uiSlide = -0.56f * m;
            for (int i = 0; i < 3; i++)
            {
                float x = 15 + i * 135, y = 254 + 3 * PressDepth(RelicRegion + i);
                bool on = region == i;
                Panel(x, y, 130, 64, on ? ruinColors[i] : 0x625987, on ? 0x4d397f : 0x242045, 7);
                Tile(i >= OpenRegions() ? LockArt : 780 + i, x + 25, y + 31, 44, 44);
                Relief(ruinNames[i], x + 85, y + 19, 14.5f, on ? White : Lavender, 83);
                Label(i >= OpenRegions() ? "地下" + regionsAt[i] + "階" : (save.relicFull & (1 << i)) != 0 ? "完全制覇" :
                    HasPrize(i) ? "クリア" : "未踏", x + 85, y + 43, 13, i >= OpenRegions() ? Mist : Gold, 0, 78);
                if (on) Rect(x + 6, y + 59, 118, 3, ruinColors[i]);
                Zone(RelicRegion + i, x, 251, 130, 70);
            }
            uiSlide = -0.26f * m;
            Rect(0, 338, 432, 33, 0x36295b);
            Relief("持ち込む遺物", 216, 354, 18, Gold, 216);
            Button(ArtBook, "奥義帳", 16, 328, 100, 49, 1, 15);
            Button(RelicGuide, "遊び方", 316, 328, 100, 49, 1, 15);
            uiSlide = 0;
            for (int i = 0; i < 3; i++)
            {
                bool on = i == tool;
                float x = 15 + 135 * i, y = 390 + 3 * PressDepth(RelicSelect + i);
                Panel(x, y, 130, 119, on ? Gold : 0x615384, on ? 0x57337c : 0x262046, 7);
                Tile(35, x + 65, y + 47, 119, 112, toolColors[i], on ? 0.8f : 0.3f);
                Tile(760 + i, x + 65, y + 43 + (on ? bob * 0.6f : 0), 82, 82);
                if (on) Tile(CheckArt, x + 18, y + 16, 28, 28);
                Pop(relicNames[i], x + 65, y + 88, 17, on ? Gold : White, 111, 1.4f);
                for (int j = 0; j < 5; j++) Medal(x + 33 + 16 * j, y + 107, 8, j < save.relicRanks[i] ? Gold : 0x675c91);
                Zone(RelicSelect + i, x, 388, 130, 123);
            }
            uiSlide = m * 0.31f;
            Panel(15, 522, 400, 80, 0x60538a, 0x221c40, 7);
            if (!open || toast > 0 || plannedArt < 0)
                Relief(toast > 0 ? notice : relicNotes[tool], 215, 545, 16, toast > 0 ? Gold : Paper, 370);
            else
                Relief(artNames[plannedArt] + "  ・  " + runeNames[2 + plannedArt % 2] + "を選ぼう", 216, 545, 16, Gold, 360);
            Label("Lv." + rank + "    遺物の威力 +" + rank * 8 + "%", 139, 578, 15, toolColors[tool], 0, 231);
            Tile(769, 283, 578, 30, 30);
            Label(rank == 5 ? "MAX" : "" + save.relicDust + " / " + DustCost(), 345, 578, 16, Gold, 0, 89);
            uiSlide = m * 0.60f;
            Button(RelicForge, "遺物強化", 15, 627, 155, 67, rank < 5 && save.relicDust >= DustCost() ? 1 : 2, 17);
            Button(RelicStart, open ? "探査に出発" : "未解放", 180, 627, 235, 67, open ? 0 : 2, 20);
            uiSlide = 0;
            Navigation(3);
            if (relicPanel == 5) ArtBookSheet();
            else if (relicPanel > 0) RelicSheet();
        }

        private void RelicSheet()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.86f);
            bool help = relicPanel == 2;
            float y = help ? 104 : 181, h = help ? 612 : 454;
            DismissOutside(RelicBack, 21, y, 390, h);
            Panel(21, y, 390, h, Gold, 0x28204e);
            NavKey(true, 379, y + 33);
            int tool = save.relicTool, rank = save.relicRanks[tool];
            Pop(help ? "遺物探査の遊び方" : "遺物強化", 209, y + 44, 23, Gold, 251, 1.9f);
            if (help)
            {
                for (int i = 0; i < 5; i++)
                {
                    float row = 207 + i * 92;
                    Rounded(34, row - 39, 364, 81, 7, 0x16142f);
                    Tile(i == 0 ? 786 : i == 1 ? 770 : i == 2 ? 773 : i == 3 ? 787 : 783, 75, row, 65, 65);
                    Relief(i == 0 ? "地図で行き先を選ぶ" : i == 1 ? "祭壇で力を選ぶ" : i == 2 ? "2つ巡ると中央の門が開く" :
                        i == 3 ? "3つで覚醒、ボスも強化" : "勝利で記念品を入手", 247, row - 14, 17, Gold, 278);
                    Label(i == 0 ? "右下の地図をタップ。宝箱も探そう" : i == 1 ? "近くで止まり、2つから1つを選択" :
                        i == 2 ? "門に戻って守護者に挑もう" : i == 3 ? "完全制覇で遺晶がさらに3個" : "マイホームの「記念品」に追加", 247, row + 16, 14.5f, White, 0, 283);
                }
                Button(RelicBack, "戻る", 119, 632, 194, 58, 1, 17);
                return;
            }
            Tile(35, 216, 321, 213, 168, toolColors[tool], 0.77f);
            Tile(760 + tool, 216, 320, 119, 119);
            Pop(relicNames[tool], 216, 395, 21, Paper, 268, 1.6f);
            Relief(rank == 5 ? "MAX" : "遺物の威力 +" + rank * 8 + "%  →  +" + (rank + 1) * 8 + "%", 216, 435, 19, Aqua, 332);
            Label(rank == 5 ? "最大レベルです" : "遺晶 " + save.relicDust + " / " + DustCost(), 216, 473, 17, Gold, 0, 337);
            Label("遺跡の宝箱や地下6階以降の金色の鉱脈で入手", 216, 508, 14, Lavender, 0, 360);
            if (rank < 5 && save.relicDust >= DustCost())
            {
                Button(RelicBack, "やめる", 42, 544, 156, 61, 2, 17);
                Button(RelicPay, "強化する", 212, 544, 177, 61, 0, 18);
            }
            else Button(RelicBack, "戻る", 119, 544, 194, 61, 1, 17);
        }

        private void HuntOverlay()
        {
            hitCount = 0;
            bool map = relicPanel == 3;
            float y = map ? 41 : 147, h = map ? 737 : 526;
            DismissOutside(RelicBack, 17, y, 398, h);
            Panel(17, y, 398, h, Gold, 0x252047, 12);
            NavKey(true, 380, y + 34);
            Pop(map ? ruinNames[region] : shrineNames[altarPick], 209, y + 43, 23, Gold, 268, 2);
            if (!map)
            {
                Label(altarPick == 1 ? "3つ巡ったときの奥義を選ぼう" : "この探査で使う力を選ぼう", 216, 237, 16, White, 0, 349);
                for (int i = 0; i < 2; i++)
                {
                    int k = altarPick * 2 + i;
                    float row = 267 + i * 143 + 3 * PressDepth(RelicPick + i);
                    int tint = i == 0 ? Aqua : Gold;
                    bool plan = altarPick == 1 && plannedArt >= 0 && plannedArt % 2 == i;
                    Panel(34, row, 364, 130, plan ? Gold : tint, i == 0 ? 0x1e4170 : 0x583068, 9);
                    Tile(35, 90, row + 63, 120, 119, tint, 0.45f);
                    Tile(763 + k, 90, row + 61, 88, 88);
                    if (altarPick == 1)
                    {
                        int pick = save.relicTool * 2 + i;
                        if (plan) Tile(CheckArt, 57, row + 22, 29, 29);
                        Pop(runeNames[k], 254, row + 24, 19, tint, 181, 1.5f);
                        Label(runeNotes[k], 254, row + 58, 14, Paper, 0, 242);
                        Tile(795+pick, 174, row + 97, 45, 45);
                        Relief(artNames[pick], 272, row + 97, 17, Gold, 149);
                    }
                    else
                    {
                        Pop(runeNames[k], 257, row + 39, 23, tint, 199, 2);
                        Label(runeNotes[k], 257, row + 85, 16, Paper, 0, 255);
                    }
                    Zone(RelicPick + i, 34, row, 364, 130);
                }
                Label("どちらを選んでもHPが12%回復", 216, 589, 16, Aqua, 0, 336);
                Label(seals == 2 ? "覚醒すると守護者のHPも増えます" : "奥義がすぐに使えます", 216, 629, 15, Lavender, 0, 350);
                return;
            }
            Label("祭壇や宝箱をタップして追跡", 216, 122, 15, White);
            Panel(30, 150, 372, 393, 0x56518c, 0x101831);
            for (int i = 1; i < 8; i++)
            {
                Rect(31 + 46 * i, 153, 1, 387, 0x253255);
                Rect(32, 154 + 48 * i, 368, 1, 0x253255);
            }
            for (int i = 0; i < 3; i++)
            {
                float x = ChartX(shrX[i]), my = ChartY(shrY[i]);
                Line(216, 333, x, my, 4, shrineColors[i], RouteAvailable(i) ? 0.32f : 0.09f);
                if (RouteAvailable(4 + i))
                {
                    float cx = ChartX(shrX[4+i]), cy = ChartY(shrY[4+i]);
                    if (routePin == 4 + i) Tile(36, cx, cy, 55, 55, Gold);
                    Tile(785, cx, cy, 39, 39);
                    Zone(RelicPin + 4 + i, cx - 26, cy - 26, 52, 52);
                }
            }
            for (int i = 0; i < 4; i++)
            {
                float x = ChartX(shrX[i]), my = ChartY(shrY[i]);
                bool active = RouteAvailable(i);
                if (i == HuntTarget()) Tile(36, x, my, 67, 67, Gold);
                Tile(770 + i, x, my, 59, 59, Paper, active ? 1 : 0.54f);
                if (active) Zone(RelicPin + i, x - 32, my - 32, 64, 64);
                else Tile(i == 3 ? LockArt : CheckArt, x + 15, my + 10, 24, 24);
            }
            Tile(34, ChartX(px), ChartY(py), 14, 14, Paper);
            Tile(36, ChartX(px), ChartY(py), 26, 26, Aqua);
            for (int i = 0; i < 4; i++)
            {
                float x = 34 + i % 2 * 184, row = i < 2 ? 556 : 614;
                bool active = RouteAvailable(i);
                Panel(x, row, 179, 51, active ? shrineColors[i] : Rim, 0x191738, 7);
                Tile(770 + i, x + 25, row + 25, 42, 42);
                Relief(shrineNames[i], x + 108, row + 25, 15, active ? White : Mist, 125);
                if (active) Zone(RelicPin + i, x, row, 179, 51);
            }
            Label("祭壇 " + seals + "/3      宝箱 " + caches + "/3", 216, 689, 16, Gold);
            Button(RelicBack, "探索を続ける", 96, 710, 240, 53, 1, 17);
        }

        private void HuntSummary()
        {
            Pollen(18, Gold);
            bool all = success && seals == 3;
            int tool = save.relicTool;
            Pop(all ? "完全制覇" : success ? "探査成功" : "探査終了", 216, 67, 30, Gold, 310, 2.2f);
            Panel(19, 113, 394, 158, ruinColors[region], Navy);
            Tile(792 + region, 216, 192, 386, 150);
            Tile(35, 216, 194, 218, 164, Gold, 0.69f);
            Tile(success ? 780 + region : 760 + tool, 216, 187, 144, 144);
            if (success) StarBurst(216, 185, uiAge, Gold);
            Pop(ruinNames[region] + "   " + Timer(elapsed), 216, 300, 20, Paper, 360, 1.65f);
            Label((relicBest ? "最速！   " : "") + "祭壇 " + seals + "/3    宝箱 " + caches + "/3    討伐 " + down, 216, 334, 16, Aqua, 0, 363);
            Panel(20, 358, 392, 170, 0x8c84ce, 0x262047);
            for (int i = 0; i < 4; i++)
            {
                float x = 71 + 97 * i;
                Tile(i == 0 ? 769 : i == 1 ? TomeArt : i == 2 ? 22 : KeyArt, x, 403, 62, 62);
                Pop("+" + (i == 0 ? relicPrize : i == 1 ? runBooks : i == 2 ? runGold : runKeys), x, 451, 18, Gold, 77, 1.35f);
            }
            string note = all ? "完全制覇ボーナス  遺晶 +3" : success ? "記念品はマイホームで飾れます" :
                caches > 0 ? "見つけた宝箱の遺晶を持ち帰りました" : "宝箱の遺晶は帰還しても残ります";
            if (relicFirst == 1 || extraPrize >= 0)
            {
                note = "記念品を入手！  " + (relicFirst == 1 ? prizeNames[region] : prizeNames[extraPrize]);
                if (relicFirst == 1 && extraPrize >= 0) note += "  ・  " + prizeNames[extraPrize];
            }
            Label(note, 216, 495, 16, White, 0, 365);
            Tile(seals == 3 ? 795 + BoundArt() : 760 + tool, 97, 568, 64, 64);
            for (int i = 0; i < 3; i++)
            {
                float x = 179 + i * 78;
                if ((shrineMask & (1 << i)) != 0) Tile(763 + 2 * i + (Rune(i*2) ? 0 : 1), x, 568, 55, 55);
                else Tile(36, x, 568, 48, 48, Rim);
            }
            if (newSky || artBest)
                Relief((artBest ? artNames[artUsed] + "  " + Timer(elapsed) : "") +
                    (artBest && newSky ? "   ・   " : "") + (newSky ? "家の背景を入手！" : "  奥義帳に記録！"), 216, 619, 15, Gold, 385);
            else if (all && artUsed < 0) Label("守護者戦で奥義を使って勝つと記録", 216, 619, 15, Lavender, 0, 372);
            Button(ToRelics, "遺跡に戻る", 26, 649, 185, 63, 1, 18);
            Button(RelicRetry, "もう一度", 221, 649, 185, 63, 0, 18);
            Button(GoHome, "ホームへ", 56, 732, 194, 59, 2, 17);
            Button(ToggleStats, "記録", 265, 732, 112, 59, 1, 16);
        }
    }
}
