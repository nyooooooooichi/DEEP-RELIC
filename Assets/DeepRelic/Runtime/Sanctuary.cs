using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public void Paint(IRelicInk canvas)
        {
            ink = canvas;
            layoutPage = page;
            outsideAction = -1;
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
                    Rect(0, 0, 432, 820, Dark, (page == Choice ? 0.80f : 0.86f) * (0.25f + EaseOut(uiAge / 0.36f) * 0.75f));
                    FloatIn();
                    if (page == Choice) Cards();
                    if (page == Pause || page == Retreat) Paused();
                    if (page == Result) Summary();
                    EndFloat();
                }
            }
            else if (page == Home) Front();
            else if (page == Gear) Outfit();
            else
            {
                Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, (page == Offline ? 0.16f : 0.58f) + 0.28f * EaseOut(uiAge / 0.35f));
                FloatIn();
                if (page == Workshop) Smith();
                if (page == Modes) Challenges();
                if (page == Options) Settings();
                if (page == Profile) ProfileScreen();
                if (page == Shop) Market();
                if (page == Records) Log();
                if (page == Offline) Earnings();
                if (page == Collection) Encyclopedia();
                EndFloat();
                if (page == Workshop) Navigation(1);
                if (page == Modes) Navigation(3);
            }
            if (toast > 0 && (page == Field || !IsBoard()))
            {
                float y = page == Home ? 444 : page == Field ? (bossOut && cave == 0 ? 165 : 143) : page == Gear ? 377 : page == Shop ? 306 : page == Workshop ? 686 : 721;
                float fade = EaseOut(Mathf.Min(2.8f - toast, toast) / 0.36f);
                y += (1 - fade) * (toast < 1 ? -9 : 9);
                Rounded(47, y - 19, 338, 38, 19, Dark, 0.93f * fade);
                Label(notice, 216, y, 15, Gold, 0, 312, fade);
            }
            TouchLight();
            // Draw over combat effects and transient notices, never under an enemy.
            if (page == Field) HeroMeters();
            if (reveal > 0) Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, reveal * reveal);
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

        private const int Outline = 0x10162a, Sun = 0xffdf42;
        private const int FloorSlot = 310;
        // Centered coordinates let both hosts extend the menus without scaling sprites or combat.
        public float menuPad = 0;
        public float MenuPadding(float height)
        {
            if (launching || (page != Home && page != Gear && page != Shop && page != Modes && page != Workshop)) return 0;
            return Mathf.Clamp((height - 820) / 2, 0, 100);
        }

        private float RouteOffset()
        {
            return menuPad * 0.55f;
        }

        // The existing atlas is shared by both hosts. Trace a dark edge for text over artwork.
        private void Pop(string text, float x, float y, float size, int color, float limit, float rim = 1.6f)
        {
            if (rim >= 2)
            {
                float d = 0.72f * rim;
                Label(text, x - d, y - d, size, Outline, 0, limit);
                Label(text, x + d, y - d, size, Outline, 0, limit);
                Label(text, x - d, y + d, size, Outline, 0, limit);
                Label(text, x + d, y + d, size, Outline, 0, limit);
            }
            Label(text, x, y + rim + 1.4f, size, Outline, 0, limit);
            Label(text, x - rim, y, size, Outline, 0, limit);
            Label(text, x + rim, y, size, Outline, 0, limit);
            Label(text, x, y - rim, size, Outline, 0, limit);
            Label(text, x, y + rim, size, Outline, 0, limit);
            Label(text, x, y, size, color, 0, limit);
        }

        private float PressDepth(int action)
        {
            if (contact != action) return 0;
            return menuAction >= 0 ? 0.4f + 0.6f * Smooth(touchAge / 0.12f) : Smooth(pressTime / ReleaseTime);
        }

        private void Ping(float x, float y)
        {
            Tile(34, x, y + 1, 24, 24, Outline);
            Tile(34, x, y, 22, 22, White);
            Tile(34, x, y, 19, 19, 0xf63222);
            Label("!", x, y - 1, 16, White);
        }

        private void Shortcut(int action, int icon, string title, float x, float y, bool ready)
        {
            float press = PressDepth(action);
            float s = 62 - 5 * press;
            float cy = y - 6 + 4 * press;
            Tile(icon, x, cy + 3, s, s, Outline, 0.85f);
            Tile(icon, x, cy, s, s);
            Pop(title, x, cy + 34, 17, White, 80);
            if (ready) Ping(x + 23, cy - 20);
            Zone(action, x - 41, y - 41, 82, 84);
        }

        private void Balance(int icon, string amount, float x, float w)
        {
            Rounded(x, 19, w, 30, 9, 0x4e6d8d);
            Rounded(x, 17, w, 30, 9, Outline);
            if (icon == -1)
            {
                // Energy for the two daily quick claims.
                for (int i = 0; i < 2; i++)
                {
                    int c = i == 0 ? Outline : Sun;
                    float t = i == 0 ? 11 : 7;
                    Line(x + 17, 17, x + 6, 33, t, c);
                    Line(x + 4, 32, x + 21, 32, t, c);
                    Line(x + 20, 31, x + 9, 47, t, c);
                }
            }
            else Tile(icon, x + 14, 32, 38, 38);
            Label(amount, x + w / 2 + 14, 32, 16, White, 0, w - 41);
        }

        private void HomeBar()
        {
            Rect(0, 0, 432, 66, Outline);
            Rect(0, 0, 432, 62, 0x254870);
            Rect(0, 0, 432, 30, 0x305883);
            Rect(0, 59, 432, 3, 0x467199);
            Rounded(8, 5, 57, 55, 12, Outline);
            Rounded(11, 8, 51, 48, 10, 0x5db9f7);
            Tile(save.portrait, 36, 29, 48, 48);
            Pop("Lv." + save.playerLv, 37, 50, 14, Sun, 52, 1.3f);
            Meter(13, 60, 47, 6, save.playerLv == 100 ? 1 : 1f * save.playerXP / RequiredXP(), Aqua);
            Zone(OpenProfile, 0, 0, 71, 69);
            Balance(-1, save.energy + "/" + DailyEnergy, 77, 91);
            Balance(22, "" + save.gold, 177, 100);
            Balance(57, "" + save.gems, 287, 86);
            Zone(OpenIdle, 72, 3, 99, 58);
            float y = 21 + 3 * PressDepth(OpenSettings);
            for (int i = 0; i < 3; i++)
            {
                Rounded(386, y + i * 10 - 3, 32, 9, 4, Outline);
                Rounded(388, y + i * 10 - 1, 28, 4, 2, White);
            }
            Zone(OpenSettings, 377, 2, 55, 60);
        }

        private void FloorArrow(float x, int dir, bool enabled)
        {
            int action = dir < 0 ? Previous : Next;
            float y = 552 + 4 * PressDepth(action);
            for (int i = 0; i < 2; i++)
            {
                int c = i == 0 ? Outline : enabled ? Sun : 0x8393ab;
                float w = i == 0 ? 15 : 9;
                Line(x - dir * 7, y - 14, x + dir * 7, y, w, c);
                Line(x - dir * 7, y + 14, x + dir * 7, y, w, c);
                Tile(34, x + dir * 7, y, w, w, c);
            }
            if (enabled) Zone(action, x - 32, 520, 64, 64);
        }

        private void FloorRoute()
        {
            int first = floor - (floor - 1) % 5;
            Rect(96, 547, 240, 10, Outline);
            Rect(96, 550, 240, 4, 0x7592ad);
            Rect(96, 550, 60 * Mathf.Clamp(save.depth - first, 0, 4), 4, Sun);
            for (int i = 0; i < 5; i++)
            {
                int n = first + i;
                bool active = floor == n, open = n <= save.depth;
                float x = 96 + i * 60, y = 552 + 3 * PressDepth(FloorSlot + i);
                float s = active ? 49 : 37;
                Tile(34, x, y + 2, s + 6, s + 6, Outline);
                Tile(34, x, y, s, s, active ? Sun : open ? 0x6bdfee : 0x546785);
                Tile(34, x, y + 1, s - 7, s - 7, active ? 0xffaf20 : 0x203555);
                if (i == 4)
                {
                    Tile(9, x, y - 6, s + 2, s + 2, open ? 0xffffff : 0xabbbd7);
                    Pop("" + n, x, y + 15, 15, White, 44);
                }
                else Pop("" + n, x, y - 1, active ? 23 : 17, open ? White : Mist, s - 6);
                Zone(FloorSlot + i, x - 28, 522, 56, 60);
            }
            if (save.depth > 1)
            {
                FloorArrow(35, -1, floor > 1);
                FloorArrow(397, 1, floor < save.depth);
            }
        }

        private void Depart()
        {
            float y = 606 + 6 * PressDepth(StartRun);
            Rounded(124, 610, 288, 91, 20, Outline, 0.78f);
            Rounded(124, y, 288, 698 - y, 20, Outline);
            Rounded(128, y + 4, 280, 690 - y, 16, 0x207131);
            Rounded(128, y + 4, 280, 75, 16, 0xe0ff9c);
            Rounded(130, y + 9, 276, 70, 14, 0x53d638);
            Rounded(133, y + 9, 270, 33, 12, 0x89eb44);
            Rounded(140, y + 10, 40, 5, 2, White, 0.86f);
            Rounded(184, y + 10, 9, 5, 2, White, 0.86f);
            Pop("探索開始", 268, y + 41, 36, White, 238, 2.7f);
            float glint = Mathf.Max(0, Mathf.Sin(time * 1.7f));
            Tile(37, 391, y + 13, 33 * glint, 33 * glint, White, glint, time * 0.52f);
            Zone(StartRun, 122, 600, 292, 103);
        }

        private void Front()
        {
            Tile(33, 216, 113 - menuPad, 432, -246, Dark);
            Rect(0, -menuPad, 432, 0.15f * menuPad + 1, 0x305883);
            uiSlide = -0.85f * menuPad;
            HomeBar();
            uiSlide = -0.63f * menuPad;
            Pop((floor > 30 ? "無限 " : "地下 ") + floor + " 階", 216, 94, 20, Sun, 216);
            Pop(ZoneName() + (floor % 5 == 0 ? " ・ 守護者" : ""), 216, 130, 31, White, 308, 2.4f);
            uiSlide = -0.45f * menuPad;
            Shortcut(OpenForge, 15, "宝箱", 47, 182, save.keys > 0);
            Shortcut(Catalog, 10, "図鑑", 47, 276, false);
            Shortcut(PlayMode + Mine, 21, "採掘", 385, 182, false);
            Shortcut(BrowseHints, 30, "ヒント", 385, 276, false);
            uiSlide = 0;
            lobbyScale = 2.76f - 0.24f * (1 - EaseOut(uiAge / 0.62f)) - 0.05f * PressDepth(OpenGear);
            Hero();
            lobbyScale = 0;
            Zone(OpenGear, 95, 232, 242, 234);
            Tile(33, 216, 527 + menuPad * 0.5f, 432, 182 + menuPad, Dark);
            Rect(0, 618 + menuPad, 432, 202, Dark);
            uiSlide = 0.30f * menuPad;
            Tile(icons[save.weapon], 116, 486, 44, 44);
            Pop(parts[save.weapon], 193, 487, 18, White, 104);
            Pop("攻撃 " + Attack(), 292, 487, 17, Sun, 89);
            Zone(OpenGear, 84, 466, 264, 50);
            uiSlide = RouteOffset();
            FloorRoute();
            uiSlide = menuPad * 0.78f;
            IdleShortcut();
            Depart();
            uiSlide = 0;
            Navigation(2);
        }

        private void Navigation(int current)
        {
            uiSlide = menuPad * 0.86f;
            Rect(0, 725, 432, 95 + menuPad, Outline);
            for (int i = 0; i < 5; i++)
            {
                float x = 44 + 86 * i;
                bool active = i == current;
                int action = i == 4 ? OpenShop : i == 2 ? GoHome : i == 3 ? OpenModes : OpenGear + i;
                float enter = active ? EaseOut(uiAge / 0.42f) : 1;
                float push = active ? 0 : PressDepth(action);
                float top = 729 - (active ? 13 * enter : 0);
                if (active) Rounded(x - 44, top - 4, 88, 64, 12, Outline);
                Rounded(x - 42, top, 84, 828 + menuPad - top, active ? 10 : 2, active ? 0x168ce0 : 0x2b496f);
                Rounded(x - 42, top, 84, 39, active ? 10 : 2, active ? 0x31bcfb : 0x355982);
                Rect(x - 42, top + 7, 84, 32, active ? 0x31bcfb : 0x355982);
                Rect(x - 38, top + 1, 76, 3, active ? 0x99faff : 0x52789b);
                float size = (active ? 54 + 12 * enter : 51) - 4 * push;
                float y = 759 - (active ? 8 * enter : 0) + 3 * push;
                if (i == 4) ShopSign(x, y, size);
                else Tile(badges[i], x, y, size, size);
                Pop(bottom[i], x, 798, 16, active ? Sun : White, 78, 1.4f);
                if (!active) Zone(action, x - 43, 728, 86, 92 + menuPad);
            }
            uiSlide = 0;
        }

        private void Header(string title, int backAction = GoHome)
        {
            Arrow(backAction, 39, 40, -1, true);
            Ornament(40, page == Profile ? 111 : 72);
            Label(title, 216, 40, 24, Gold);
            Line(22, 77, 410, 77, 1, 0x617b95);
        }

        private void Smith()
        {
            Header("鍛冶");
            Rounded(307, 16, 109, 47, 14, 0x195069);
            Tile(10, 329, 39, 34, 34);
            Label("鉱石図鑑", 377, 39, 14, White);
            Zone(Catalog, 303, 13, 116, 53);
            Currency(56, save.stock[1], 23, 114, 118);
            Currency(11, save.stock[0], 157, 114, 118);
            Currency(58, CoreCount(), 291, 114, 118);
            Tile(11, 170, 114, 33, 33, 0xff9558);
            Label("鉄鉱石", 81, 151, 13, Mist);
            Label("銅鉱石", 216, 151, 13, Mist);
            Label("専用素材", 350, 151, 13, Mist);
            for (int i = 0; i < 4; i++)
            {
                float y = 166 + 124 * i;
                Panel(20, y, 392, 114);
                Tile(35, 66, y + 59, 95, 95, i == 2 ? 0xc754e8 : 0x58ccc2, 0.5f);
                Tile(i == 0 ? 30 : i == 1 ? icons[selected] : i == 2 ? 31 : 15, 66, y + 59, 66, 66);
                string s = i == 0 ? "強化本  ×3" : i == 1 ? parts[selected] : i == 2 ? rings[Mathf.Min(2, save.rings)] : "装備の宝箱";
                Label(s, 110, y + 30, 18, White, -1, 165);
                string cost = i == 0 ? "銅鉱石  ×2" : i == 1 ? "鉄鉱石  ×3" : i == 2 ? "鉄鉱石5  銅鉱石2  専用素材1" : "カギ  1 / 所持 " + save.keys;
                Label(cost, 110, y + 60, 14, Gold, -1, 172);
                if (i == 1)
                {
                    Arrow(PrevItem, 129, y + 90, -1, true);
                    Label(selected < 3 ? "武器選択" : "素材選択", 193, y + 90, 13, Aqua);
                    Arrow(NextItem, 257, y + 90, 1, true);
                }
                else Label(i == 0 ? "装備の強化に使用" : i == 2 ? "攻撃力 +12  (" + save.rings + "/3)" : "武器か防具素材を1つ", 110, y + 88, 13, Mist, -1, 172);
                Button(i == 3 ? OpenChest : Craft + i, i == 3 ? "開く" : i == 2 && save.rings == 3 ? "完成" : "作る", 288, y + 31, 109, 56, i == 3 ? 0 : 1, 16);
            }
        }

        private void Challenges()
        {
            Header("挑戦");
            Label("地下 " + floor + " 階   ・   " + weapons[save.weapon], 216, 116, 17, Aqua);
            for (int i = 1; i <= 4; i++)
            {
                float y = 141 + 132 * (i - 1);
                int color = i == 1 ? Aqua : i == 2 ? Coral : i == 3 ? Gold : 0xcb93ff;
                Panel(23, y, 386, 119, color);
                Tile(35, 78, y + 59, 115, 115, color, 0.37f);
                Tile(i == 1 ? 10 : i == 2 ? 8 : i == 3 ? 1 : 9, 78, y + 59, 88, 88);
                Label(modes[i], 133, y + 37, 22, color, -1);
                Label(submode[i], 133, y + 81, 15, White, -1, 252);
                Medal(377, y + 37, 8, color);
                Zone(PlayMode + i, 23, y, 386, 119);
            }
            Label("モードを選んで出発", 216, 688, 15, Mist);
        }

        private void Log()
        {
            Header("探索記録", OpenSettings);
            Tile(35, 216, 179, 218, 196, 0xffd37a, 0.32f);
            Tile(save.portrait, 216, 174, 149, 149);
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
            for (int i = 0; i < 3; i++)
            {
                float y = 88 + i * 74;
                bool on = i == 0 ? !save.musicMuted : i == 1 ? save.sound : save.shake;
                Panel(29, y, 374, 65);
                Label(i == 0 ? "BGM" : i == 1 ? "効果音" : "画面の揺れ", 54, y + 32, 18, White, -1);
                Button(i == 0 ? ChangeMusic : i == 1 ? ChangeSound : ChangeShake, on ? "ON" : "OFF", 264, y + 5, 121, 55, on ? 1 : 2);
            }
            MenuRow(OpenProfile, save.portrait, "プロフィール設定", 317);
            MenuRow(OpenRecord, 30, "探索記録", 401);
            Panel(29, 493, 374, 196);
            Label("遊び方", 216, 519, 18, Gold);
            Ornament(519, 51);
            Label("画面をドラッグして移動。攻撃は自動。", 216, 551, 15, White);
            Label("赤い攻撃予告から回避で抜け出そう。", 216, 580, 15, White);
            Label("洞窟の鉱石に近づくと採掘が始まる。", 216, 609, 15, White);
            Label("技は対応する能力と組み合わせて進化。", 216, 638, 15, White);
            Label("5階ごとに守護者が待ち受ける。", 216, 667, 15, Aqua);
            Button(ReadStory, "序章を読む", 23, 707, 188, 60, 0, 17);
            Button(BrowseHints, "探索のヒント", 219, 707, 191, 60, 1, 17);
            Label("NOVA studios    /    DEEP RELIC", 216, 792, 13, Mist);
        }

    }
}
