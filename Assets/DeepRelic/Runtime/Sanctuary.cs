using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public void Paint(IRelicInk canvas)
        {
            ink = canvas;
            layoutPage = page;
            hitCount = 0;
            if (launching)
            {
                layoutPage = -1;
                LaunchScreen();
                ink = null;
                return;
            }
            SyncPage();
            if (page == Story) StoryBook();
            else if (page == Guide) LaunchScreen();
            else if (IsBoard())
            {
                Arena();
                if (page != Field)
                {
                    hitCount = 0;
                    Rect(0, 0, 432, 820, Dark, (page == Choice ? 0.80f : 0.86f) * (0.25f + EaseOut(uiAge / 0.22f) * 0.75f));
                    FloatIn();
                    if (page == Choice) Cards();
                    if (page == Pause || page == Retreat) Paused();
                    if (page == Result) Summary();
                    EndFloat();
                }
            }
            else if (page == Home) Front();
            else
            {
                Rect(0, 0, 432, 820, Dark, 0.58f + 0.28f * EaseOut(uiAge / 0.21f));
                FloatIn();
                if (page == Gear) Outfit();
                if (page == Workshop) Smith();
                if (page == Modes) Challenges();
                if (page == Options) Settings();
                if (page == Records) Log();
                if (page == Offline) Earnings();
                if (page == Collection) Encyclopedia();
                EndFloat();
            }
            if (toast > 0 && (page == Field || !IsBoard()))
            {
                float y = page == Field ? (bossOut && cave == 0 ? 165 : 143) : 721;
                float fade = EaseOut(Mathf.Min(2.1f - toast, toast) / 0.22f);
                y += (1 - fade) * (toast < 1 ? -9 : 9);
                Rounded(47, y - 19, 338, 38, 19, Dark, 0.93f * fade);
                Label(notice, 216, y, 15, Gold, 0, 312, fade);
            }
            TouchLight();
            // Draw over combat effects and transient notices, never under an enemy.
            if (page == Field) HeroMeters();
            if (reveal > 0) Rect(0, 0, 432, 820, Dark, reveal * reveal);
            ink = null;
        }

        private void Pollen(int count, int color)
        {
            for (int i = 0; i < count; i++)
            {
                float x = 15 + i * 137 % 395 + 9 * Mathf.Sin(i + time * 0.7f);
                float y = 710 - (i * 257 + time * (8 + i % 11)) % 645;
                float a = 0.5f + 0.4f * Mathf.Sin(i * 103 + time * 1.5f);
                Tile(35, x, y, 13, 13, color, a * 0.6f);
                Tile(i % 4 == 0 ? 37 : 34, x, y, i % 4 == 0 ? 10 : 2, i % 4 == 0 ? 10 : 2, color, a);
            }
        }

        private void Ornament(float y, float space)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                float x = 216 + i * space;
                Line(x, y, x + i * 42, y, 1, Gold, 0.62f);
                Medal(x, y, 5, Gold);
                Medal(x + i * 10, y, 3, Gold);
            }
        }

        private void Currency(int icon, int amount, float x, float y, float w)
        {
            Rounded(x, y - 15, w, 30, 14, 0x5f7794, 0.65f);
            Rounded(x + 1, y - 14, w - 2, 28, 13, Dark, 0.92f);
            Tile(icon, x + 13, y, 33, 33);
            Label("" + amount, x + (w + 20) / 2, y, 16, White, 0, w - 42);
        }

        private string ZoneName()
        {
            return zones[Mathf.FloorToInt((floor - 1) / 5f) % 6];
        }

        private void Shortcut(int action, int icon, string title, float x, float y, bool ready)
        {
            Tile(34, x, y, 62, 62, Dark, 0.89f);
            Tile(36, x, y, 60, 60, 0xd59e50);
            Tile(35, x, y, 70, 70, 0x1571ac, 0.61f);
            Tile(icon, x, y - 3 + Mathf.Sin(time * 2 + y), 48, 48);
            Rounded(x - 32, y + 16, 64, 23, 9, Dark, 0.95f);
            Label(title, x, y + 27, 14, White);
            if (ready)
            {
                Tile(34, x + 22, y - 21, 21, 21, Gold);
                Tile(34, x + 22, y - 21, 18, 18, 0xdc3626);
                Label("!", x + 22, y - 22, 12, White);
            }
            Zone(action, x - 36, y - 34, 72, 76);
        }

        private void Front()
        {
            Tile(33, 216, 68, 432, -136, Dark);
            Rounded(9, 10, 414, 56, 19, Dark, 0.88f);
            Tile(34, 39, 38, 50, 50, 0x284669);
            Tile(0, 39, 37, 48, 48);
            Label("Lv." + save.playerLv, 93, 31, 15, Gold);
            Meter(67, 44, 54, 8, save.playerLv == 100 ? 1 : 1f * save.playerXP / RequiredXP(), Aqua);
            Zone(OpenRecord, 9, 9, 115, 58);
            Currency(22, save.gold, 133, 38, 126);
            Currency(57, save.gems, 267, 38, 98);
            for (int i = 0; i < 3; i++)
            {
                Line(382, 29 + i * 9, 404, 29 + i * 9, 2, Gold);
                Tile(34, i == 1 ? 398 : 388, 29 + i * 9, 6, 6, Gold);
            }
            Zone(OpenSettings, 370, 10, 50, 54);
            Pollen(24, Gold);
            Shortcut(OpenForge, 15, "宝箱", 47, 154, save.keys > 0);
            Shortcut(Catalog, 10, "図鑑", 47, 254, false);
            Shortcut(PlayMode + Mine, 21, "採掘", 385, 154, false);
            Shortcut(BrowseHints, 30, "ヒント", 385, 254, false);

            float lift = 1 - EaseOut(uiAge / 0.35f);
            lobbyScale = 2.76f - 0.32f * lift;
            Hero();
            lobbyScale = 0;
            Zone(OpenGear, 120, 273, 200, 201);
            Tile(33, 216, 551, 432, 197, Dark);
            Rect(0, 649, 432, 171, Dark);
            Rounded(106, 486, 220, 40, 19, Dark, 0.88f);
            Tile(icons[save.weapon], 132, 505, 35, 35);
            Label(parts[save.weapon], 198, 505, 15, White, 0, 91);
            Label("攻撃 " + Attack(), 280, 505, 14, Gold, 0, 76);
            Zone(OpenGear, 106, 482, 220, 48);
            Arrow(Previous, 53, 578, -1, floor > 1);
            Arrow(Next, 379, 578, 1, floor < save.depth);
            Ornament(552, 77);
            GlowText((floor > 30 ? "無限 " : "地下 ") + floor + " 階", 216, 552, 18, Gold);
            GlowText(ZoneName() + (floor % 5 == 0 ? "  ・  守護者" : ""), 216, 588, 26, White);
            Button(StartRun, "探索開始", 57, 620, 318, 94, 0, 27);

            Rect(0, 728, 432, 92, 0x10223e);
            Line(0, 728, 432, 728, 2, 0xcba269);
            Rounded(173, 716, 86, 118, 16, Gold);
            Rounded(175, 718, 82, 117, 15, 0x175c78);
            for (int i = 0; i < 5; i++)
            {
                float x = 44 + 86 * i;
                bool active = i == 2;
                float t = EaseOut((uiAge - i * 0.035f) / 0.24f);
                float size = (active ? 63 : 48) * (0.76f + 0.24f * t);
                float y = (active ? 749 : 759) + 10 * (1 - t);
                Tile(35, x, y, 90, 80, active ? Aqua : 0x3276b6, 0.57f);
                Tile(badges[i], x, y, size, size);
                Label(bottom[i], x, 797, 15, active ? Gold : White);
                if (!active) Zone(OpenGear + (i > 2 ? i - 1 : i), x - 43, 732, 86, 88);
            }
        }

        private void Header(string title)
        {
            Arrow(GoHome, 39, 40, -1, true);
            Ornament(40, 72);
            Label(title, 216, 40, 24, Gold);
            Line(22, 77, 410, 77, 1, 0x617b95);
        }

        private void Outfit()
        {
            Header("装備");
            Currency(22, save.gold, 22, 109, 159);
            Currency(30, save.books, 194, 109, 110);
            Currency(23, save.keys, 317, 109, 89);
            Label("攻撃力  " + Attack(), 110, 154, 18, Gold);
            Label("最大HP  " + Health(), 316, 154, 18, Aqua);
            for (int i = 0; i < 8; i++)
            {
                float x = 32 + i % 4 * 95;
                float y = 184 + Mathf.FloorToInt(i / 4f) * 97;
                bool chosen = selected == i;
                int tint = swatch[save.ranks[i]];
                if (chosen) Rounded(x - 3, y - 3, 89, 91, 13, Gold);
                Panel(x, y, 83, 85, chosen ? Gold : tint, chosen ? 0x47321e : 0x112d4b, 10);
                Tile(icons[i], x + 42, y + 42, 58, 58);
                Label(rarity[save.ranks[i]], x + 8, y + 11, 12, tint, -1);
                Label("Lv." + (save.levels[i] + 1), x + 74, y + 73, 12, White, 1);
                if (i == save.weapon) Medal(x + 71, y + 12, 8, Aqua);
                Zone(Slot + i, x, y, 83, 85);
            }
            Label("武器をタップで装備  ・  防具は常に有効", 216, 395, 14, Mist);
            Panel(22, 420, 388, 262);
            float scale = 1 + 0.26f * mergeTime * Mathf.Sin(mergeTime * 15);
            Tile(35, 85, 479, 138, 122, swatch[save.ranks[selected]], 0.45f + mergeTime * 0.5f);
            Tile(icons[selected], 85, 479, 82 * scale, 82 * scale);
            if (mergeTime > 0) Tile(36, 85, 479, 148 - mergeTime * 145, 148 - mergeTime * 145, Gold, mergeTime);
            Label(rarity[save.ranks[selected]] + "   " + parts[selected], 145, 455, 21, Gold, -1, 244);
            bool attack = selected < 3 || selected == 5 || selected == 6;
            Label(selected < 3 ? style[selected] : "装備中", 145, 486, 15, Mist, -1);
            Label(attack ? "攻撃力  +" + Bonus(selected) : "最大HP  +" + Bonus(selected) * 10, 145, 511, 16, Aqua, -1);
            Line(44, 541, 388, 541, 1, Rim);
            int rank = save.ranks[selected];
            Label("強化本 " + (1 + Mathf.FloorToInt(save.levels[selected] / 10f)) + "  ・  " + (100 + 50 * save.levels[selected]) + " G", 125, 568, 14, Gold, 0, 162);
            Label(rank == 7 ? "最高レアリティ" : "素材  " + save.copies[selected] + " / " + (1 << rank), 305, 568, 14, Mist);
            Button(Upgrade, "強化", 43, 588, 165, 62);
            Button(Merge, rank == 7 ? "LR" : "合成  " + rarity[rank + 1], 224, 588, 165, 62, 1);
            Button(OpenForge, "鍛冶へ", 101, 747, 230, 57, 2);
        }

        private void Smith()
        {
            Header("鍛冶");
            Currency(56, save.stock[1], 23, 114, 118);
            Currency(11, save.stock[0], 157, 114, 118);
            Currency(58, CoreCount(), 291, 114, 118);
            Tile(11, 170, 114, 33, 33, 0xff9558);
            Label("鉄鉱石", 81, 151, 13, Mist);
            Label("銅鉱石", 216, 151, 13, Mist);
            Label("専用素材", 350, 151, 13, Mist);
            for (int i = 0; i < 4; i++)
            {
                float y = 177 + 131 * i;
                Panel(20, y, 392, 118);
                Tile(35, 66, y + 59, 95, 95, i == 2 ? 0xc754e8 : 0x58ccc2, 0.5f);
                Tile(i == 0 ? 30 : i == 1 ? icons[selected] : i == 2 ? 31 : 15, 66, y + 59, 66, 66);
                string s = i == 0 ? "強化本  ×3" : i == 1 ? parts[selected] : i == 2 ? rings[Mathf.Min(2, save.rings)] : "装備の宝箱";
                Label(s, 110, y + 30, 18, White, -1, 165);
                string cost = i == 0 ? "銅鉱石  ×2" : i == 1 ? "鉄鉱石  ×3" : i == 2 ? "鉄鉱石5  銅鉱石2  専用素材1" : "カギ  1 / 所持 " + save.keys;
                Label(cost, 110, y + 60, 14, Gold, -1, 172);
                if (i == 1)
                {
                    Arrow(PrevItem, 129, y + 93, -1, true);
                    Label("素材選択", 193, y + 93, 13, Aqua);
                    Arrow(NextItem, 257, y + 93, 1, true);
                }
                else Label(i == 0 ? "装備の強化に使用" : i == 2 ? "攻撃力 +12  (" + save.rings + "/3)" : "ランダムな合成素材1個", 110, y + 88, 13, Mist, -1, 172);
                Button(i == 3 ? OpenChest : Craft + i, i == 3 ? "開く" : i == 2 && save.rings == 3 ? "完成" : "作る", 288, y + 31, 109, 56, i == 3 ? 0 : 1, 16);
            }
            Button(OpenGear, "装備へ", 24, 747, 177, 57, 2);
            Button(Catalog, "鉱石図鑑", 231, 747, 177, 57, 1);
        }

        private void Challenges()
        {
            Header("挑戦");
            Label("地下 " + floor + " 階   ・   " + weapons[save.weapon], 216, 116, 17, Aqua);
            for (int i = 1; i <= 4; i++)
            {
                float y = 149 + 147 * (i - 1);
                int color = i == 1 ? Aqua : i == 2 ? Coral : i == 3 ? Gold : 0xcb93ff;
                Panel(23, y, 386, 132, color);
                Tile(35, 78, y + 66, 115, 115, color, 0.37f);
                Tile(i == 1 ? 10 : i == 2 ? 8 : i == 3 ? 1 : 9, 78, y + 66, 88, 88);
                Label(modes[i], 133, y + 42, 22, color, -1);
                Label(submode[i], 133, y + 86, 15, White, -1, 252);
                Medal(377, y + 42, 8, color);
                Zone(PlayMode + i, 23, y, 386, 132);
            }
            Label("モードを選んで出発", 216, 770, 15, Mist);
        }

        private void Log()
        {
            Header("探索記録");
            Tile(35, 216, 179, 218, 196, 0xffd37a, 0.32f);
            Tile(0, 216, 174, 149, 149);
            Label("プレイヤー  Lv." + save.playerLv + "     " + save.playerXP + " / " + RequiredXP() + " XP", 216, 270, 17, Gold);
            Meter(80, 289, 272, 9, save.playerLv == 100 ? 1 : 1f * save.playerXP / RequiredXP(), Aqua);
            Panel(27, 314, 378, 406);
            for (int i = 0; i < 6; i++)
            {
                float y = 350 + i * 66;
                int n = i == 0 ? save.depth : i == 1 ? save.kills : i == 2 ? save.streak : i == 3 ? save.mined : i == 4 ? save.gold : save.books;
                Label(stats[i], 57, y, 16, Mist, -1);
                Label("" + n, 375, y, 21, i == 0 ? Gold : White, 1);
                if (i < 5) Line(57, y + 33, 375, y + 33, 1, Rim);
            }
            Button(Catalog, "鉱石図鑑", 101, 747, 230, 57, 1);
        }

        private void Settings()
        {
            Header("設定");
            for (int i = 0; i < 2; i++)
            {
                float y = 116 + i * 98;
                bool on = i == 0 ? save.sound : save.shake;
                Panel(29, y, 374, 83);
                Label(i == 0 ? "効果音" : "画面の揺れ", 54, y + 41, 18, White, -1);
                Button(i == 0 ? ChangeSound : ChangeShake, on ? "ON" : "OFF", 264, y + 16, 121, 54, on ? 1 : 2);
            }
            Panel(29, 349, 374, 333);
            Label("遊び方", 216, 393, 23, Gold);
            Ornament(393, 63);
            Label("画面をドラッグして移動。攻撃は自動。", 216, 459, 16, White, 0, 331);
            Label("赤い攻撃予告から回避で抜け出そう。", 216, 505, 16, White, 0, 331);
            Label("洞窟の鉱石に近づくと採掘が始まる。", 216, 551, 16, White, 0, 331);
            Label("技は対応する能力と組み合わせて進化。", 216, 597, 16, White, 0, 331);
            Label("5階ごとに守護者が待ち受ける。", 216, 643, 16, Aqua);
            Button(ReadStory, "序章を読む", 23, 707, 188, 60, 0, 17);
            Button(BrowseHints, "探索のヒント", 219, 707, 191, 60, 1, 17);
            Label("NOVA studios    /    DEEP RELIC", 216, 792, 13, Mist);
        }

        private void Earnings()
        {
            Tile(35, 216, 200, 364, 316, 0xffbd47, 0.5f);
            Tile(15, 216, 199, 162, 162);
            Label("放置報酬", 216, 322, 29, Gold);
            Label(Mathf.FloorToInt(idleMinutes / 60f) + "時間" + idleMinutes % 60 + "分   ・   最大24時間", 216, 368, 15, Mist);
            Panel(38, 419, 356, 205);
            Label("ゴールド +" + idleGold + "    強化本 +" + idleBooks, 216, 464, 18, Gold);
            Label("ダイヤ +" + idleGems + "    鉄鉱石 +" + Mathf.FloorToInt(idleMinutes / 15f), 216, 519, 18, Aqua);
            Label(idleRank >= 0 ? weapons[save.weapon] + "  " + rarity[idleRank] + "相当の素材" : "1時間以上で装備素材を獲得", 216, 576, 16, White);
            Button(GoHome, "ホームへ", 75, 693, 282, 77);
        }
    }
}
