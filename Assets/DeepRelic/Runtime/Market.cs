using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int Shop = 15, Profile = 16;
        private const int OpenShop = 280, OpenProfile = 281, ChoosePortrait = 282, SavePortrait = 290,
            ReviewKey = 291, BuyKey = 292, CancelKey = 293, KeyPrice = 80;
        private bool profileFromHome = false, catalogFromRecords = false, buyingKey = false;
        private int portraitChoice = 0;

        private void MenuRow(int action, int icon, string title, float y)
        {
            bool down = contact == action;
            Panel(29, y, 374, 72, down ? Gold : Rim, down ? 0x214461 : 0x122b46);
            Tile(35, 70, y + 36, 71, 71, 0x53b5dc, 0.49f);
            Tile(icon, 70, y + 36, 52, 52);
            Label(title, 113, y + 36, 17.5f, White, -1, 239);
            Tile(Chevron, 368, y + 36, 21, 21);
            Zone(action, 29, y, 374, 72);
        }

        private void ProfileScreen()
        {
            Header("プロフィール設定");
            Tile(35, 216, 206, 304, 285, 0x2cb0ec, 0.51f);
            Tile(34, 216, 206, 183, 183, Navy);
            Tile(36, 216, 206, 188, 188, Gold);
            Tile(portraitChoice, 216, 205 + 3 * Mathf.Sin(time * 2), 153, 153);
            Label("プレイヤー  Lv." + save.playerLv, 216, 328, 20, Gold);
            Label("アイコンを選択", 216, 400, 18, White);
            Ornament(400, 82);
            for (int i = 0; i < 8; i++)
            {
                float x = 28 + (i % 4) * 96, y = i < 4 ? 438 : 537;
                bool active = portraitChoice == i;
                Panel(x, y, 87, 87, active ? Gold : Rim, active ? 0x534128 : 0x10243d);
                Tile(i, x + 43, y + 43, 72, 72);
                if (active) Medal(x + 43, y, 9, Gold);
                Zone(ChoosePortrait + i, x, y, 87, 87);
            }
            Button(SavePortrait, "保存する", 74, 683, 284, 72, 0, 20);
        }

        private void OpenMarket()
        {
            page = Shop;
            selling = confirmFive = false;
            drawCount = 0;
            smithAge = 0;
            buyingKey = false;
            if (specimen < 0 || specimen >= 15 || save.stock[specimen] == 0)
            {
                specimen = 0;
                for (int i = 0; i < 15; i++) if (save.stock[i] > 0) { specimen = i; break; }
            }
        }

        private bool KeyOrder(int action)
        {
            if (action == CancelKey) { buyingKey = false; return true; }
            if (action != ReviewKey && action != BuyKey) return false;
            if (action == BuyKey && !buyingKey) return true;
            buyingKey = false;
            if (save.gems < KeyPrice) { Tell("ダイヤが足りません"); return true; }
            if (save.keys >= 2147483647) { Tell("カギの所持上限です"); return true; }
            if (action == ReviewKey) { buyingKey = true; toast = 0; return true; }
            save.gems -= KeyPrice;
            save.keys++;
            changed = true;
            Sound(31);
            Tell("通常カギ  +1");
            return true;
        }

        private const int CloseFind = 321, InspectFind = 322, ShowDraw = 323, ShowTrade = 324,
            DrawFive = 325, AgreeFive = 326, CancelFive = 327, FindAt = 330;
        private int drawCount = 0, findAt = 0;
        private int[] finds = new int[5];
        private bool selling = false, confirmFive = false;

        // Normal key draws are the sole source of new gear. Apply the batch once, before animating.
        private void DrawItems(int count)
        {
            if ((count != 1 && count != 5) || save.keys < count || drawCount > 0) return;
            int startSeed = seed;
            for (int i = 0; i < count; i++)
            {
                int item = Roll(12);
                finds[i] = item;
                int amount = 1;
                for (int j = 0; j < i; j++) if (finds[j] == item) amount++;
                if (save.copies[item] > 2147483647 - amount)
                {
                    seed = startSeed;
                    Tell("所持上限です");
                    return;
                }
            }
            save.keys -= count;
            for (int i = 0; i < count; i++)
            {
                int item = finds[i];
                if (!save.Owns(item)) save.discovered |= 1 << (item - 8);
                else save.copies[item]++;
            }
            changed = true;
            drawCount = count;
            findAt = hitCount = 0;
            smithAge = toast = 0;
            Sound(22);
        }

        private bool ShopDraw(int action)
        {
            if (buyingKey) { KeyOrder(action); return true; }
            if (drawCount > 0)
            {
                if (action >= FindAt && action < FindAt + drawCount) findAt = action - FindAt;
                if (action == CloseFind || action == InspectFind)
                {
                    drawCount = hitCount = 0;
                    if (action == InspectFind) InspectBase(finds[findAt]);
                }
                return true;
            }
            if (confirmFive)
            {
                if (action == CancelFive || action == AgreeFive)
                {
                    confirmFive = false;
                    if (action == AgreeFive) DrawItems(5);
                }
                return true;
            }
            if (action == ShowDraw || action == ShowTrade)
            {
                selling = action == ShowTrade;
                toast = 0;
                hitCount = 0;
                return true;
            }
            if (!selling && (action == OpenChest || action == DrawFive))
            {
                if (save.keys < (action == DrawFive ? 5 : 1)) Tell("カギが足りません");
                else if (action == DrawFive) { confirmFive = true; toast = 0; }
                else DrawItems(1);
                return true;
            }
            return false;
        }

        // Keep the verb and the cost on separate lines. The entire key is one target.
        private void DrawKey(int count, float x)
        {
            bool ready = save.keys >= count;
            int action = count == 1 ? OpenChest : DrawFive;
            float dy = 3 * PressDepth(action), y = 445 + dy;
            int rim = !ready ? 0x62567d : count == 1 ? 0x25c79c : 0xcca0ff;
            int panel = !ready ? 0x2a233f : count == 1 ? 0x0d3839 : 0x3e1c57;
            int band = !ready ? 0x423858 : count == 1 ? 0x14615c : 0x653488;
            Rounded(x, 448, 185, 65, 8, 0x110b24);
            Rounded(x, y, 185, 65 - dy, 8, rim);
            Rounded(x + 3, y + 3, 179, 59 - dy, 6, panel);
            Rect(x + 7, y + 32, 171, 27 - dy, band);
            Rect(x + 7, y + 32, 171, 1, rim, 0.45f);
            Pop(count == 1 ? "1回引く" : "5回引く", x + 92, y + 17, 18, ready ? Paper : Lavender, 161, 1.32f);
            Tile(KeyArt, x + 77, y + 45, 25, 25);
            BadgeText("×" + count, x + 94, y + 45, 17.5f, ready ? Paper : 0xffabb5, -1, 53, 1.22f);
            Zone(action, x, 445, 185, 66);
        }

        private void MarketTab(bool trade, float x)
        {
            int action = trade ? ShowTrade : ShowDraw;
            bool on = selling == trade;
            float y = 146 + 2 * PressDepth(action);
            Rounded(x, y + 2, 192, 57, 8, 0x140e27);
            Rounded(x, y, 192, 55, 8, on ? 0xc08bff : 0x554576);
            Rounded(x + 3, y + 3, 186, 49, 6, on ? 0x742fb0 : 0x251e3d);
            if (on)
            {
                Rect(x + 7, y + 4, 178, 3, 0x9949d8);
                Rect(x + 46, y + 50, 100, 3, 0xf3c0ff);
                Medal(x + 23, y + 27, 8, 0xd68aff);
                Medal(x + 169, y + 27, 8, 0xd68aff);
            }
            Relief(trade ? "鉱石買取" : "装備ガシャ", x + 96, y + 26, 18, on ? Paper : 0xbfa7e8, 132);
            Zone(action, x, 146, 192, 58);
        }

        private void DrawCounter()
        {
            float slide = uiSlide;
            uiSlide = slide - 0.17f * menuPad;
            Panorama(true, 228, 134);
            float push = Mathf.Max(PressDepth(OpenChest), PressDepth(DrawFive));
            float hover = save.simpleArt ? 0 : Mathf.RoundToInt(2 * Mathf.Sin(time * 1.95f));
            float chestY = 282 + hover + 4 * push;
            Tile(35, 216, 298, 215, 156, Sun, 0.68f);
            Tile(34, 216, 330, 94 + hover, 15, Dark, 0.64f);
            Tile(ChestArt, 216, chestY, 112, 112);
            if (!save.simpleArt && !save.reduceFlash)
            {
                float phase = time % 3.2f;
                float gleam = Mathf.Sin(Mathf.PI * Smooth(phase / 0.84f));
                if (gleam > 0)
                {
                    Tile(35, 204, chestY + 7, 54, 54, Aqua, gleam * 0.65f);
                    Tile(37, 198 + 12 * phase, chestY + 6 - 11 * phase, 19, 19, Paper, gleam);
                }
            }
            uiSlide = slide + 0.06f * menuPad;
            // The ribbon gives the pool and odds a stable background over the vault art.
            Rect(22, 368, 388, 66, 0x20142f, 0.97f);
            Rect(15, 375, 402, 23, 0x5e204e);
            Rect(20, 371, 392, 29, 0x97365f);
            Rect(20, 371, 392, 2, 0xd45d86);
            Rect(20, 399, 392, 2, 0x4f183b);
            Relief("武器7種・防具5種", 155, 385, 16.5f, 0xffedbd, 244);
            Rect(281, 378, 2, 16, 0xf394ac, 0.7f);
            Relief("各 1/12", 345, 385, 16.5f, Paper, 108);
            Label("すべてNランク。同じ装備は合成できます", 216, 418, 14.5f, 0xe9defb, 0, 368);
            DrawKey(1, 22);
            DrawKey(5, 225);
            uiSlide = slide + 0.32f * menuPad;
            Panel(20, 532, 392, 120, 0x735a93, 0x261d3f);
            Tile(35, 73, 593, 125, 110, 0xffb254, 0.68f);
            Tile(KeyArt, 73, 593, 71, 71);
            Label("通常カギ ×1", 118, 572, 18, 0xffdc91, -1, 132);
            Tile(57, 140, 612, 30, 30);
            BadgeText("" + KeyPrice, 164, 612, 20, Paper, -1, 76, 1.75f);
            Button(ReviewKey, "購入する", 261, 563, 131, 60, save.gems >= KeyPrice ? 0 : 2, 17);
            uiSlide = slide + 0.62f * menuPad;
            if (toast <= 0) Label("カギは初クリアや守護者討伐、放置報酬で入手", 216, 684, 14, Lavender, 0, 389);
        }

        private void Market()
        {
            float slide = uiSlide;
            uiSlide = slide - menuPad;
            Header("ショップ");
            uiSlide = slide - 0.76f * menuPad;
            Currency(22, save.gold, 19, 110, 148);
            Currency(57, save.gems, 177, 110, 114);
            Currency(KeyArt, save.keys, 301, 110, 112);
            uiSlide = slide - 0.50f * menuPad;
            MarketTab(false, 19);
            MarketTab(true, 221);
            uiSlide = slide;
            if (selling) TradeCounter();
            else DrawCounter();
            EndFloat();
            Navigation(4);
            if (drawCount > 0) { FindPanel(); return; }
            if (!buyingKey && !confirmFive) return;
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.83f);
            DismissOutside(confirmFive ? CancelFive : CancelKey, 30, 237, 372, 337);
            Panel(30, 237, 372, 337, Gold);
            NavKey(true, 367, 272);
            Relief(confirmFive ? "装備ガシャ 5回" : "購入確認", 216, 280, 21, Paper, 228);
            Tile(confirmFive ? ChestArt : KeyArt, 216, 351, 85, 85);
            Label(confirmFive ? "通常カギを5個使います" : "通常カギ ×1", 216, 415, 18, White, 0, 330);
            Label(confirmFive ? "カギ  " + Grouped(save.keys) + "  →  " + Grouped(save.keys - 5) :
                "ダイヤ  " + Grouped(save.gems) + "  →  " + Grouped(save.gems - KeyPrice), 216, 454, 17, Aqua, 0, 327);
            Button(confirmFive ? CancelFive : CancelKey, "キャンセル", 49, 490, 157, 60, 2, 16);
            Button(confirmFive ? AgreeFive : BuyKey, confirmFive ? "5回引く" : "購入する", 226, 490, 157, 60, 0, 17);
        }

        private void TradeCounter()
        {
            Label("売却する鉱石を選択", 216, 266, 18, Gold);
            Ornament(266, 96);
            for (int i = 0; i < 15; i++)
            {
                float x = 22 + i % 5 * 79, y = 307 + Mathf.FloorToInt(i / 5f) * 82;
                bool active = i == specimen;
                Panel(x, y, 71, 71, active ? Gold : Rim, active ? 0x51381c : 0x11263f, 9);
                OreIcon(i, x + 35.5f, y + 25, 46);
                if (ReservedOre(i) > 0) Tile(179, x + 13, y + 13, 24, 24);
                Pop("" + save.stock[i], x + 35, y + 57, 14, save.stock[i] > 0 ? Paper : Mist, 61, 1.15f);
                Zone(Inspect + i, x, y, 71, 71);
            }
            Panel(22, 589, 388, 101);
            Label(oreNames[specimen], 40, 619, 18, White, -1, 199);
            Tile(22, 53, 655, 31, 31);
            BadgeText(Grouped(sale[Mathf.FloorToInt(specimen / 3f)]) + " G", 76, 655, 17, Gold, -1, 139);
            if (save.stock[specimen] > 0 && save.stock[specimen] <= ReservedOre(specimen)) Label("売却保護中", 320, 639, 16, Gold);
            else if (save.stock[specimen] > 0) Button(Trade, "1個売却", 244, 610, 150, 59, 1, 17);
            else Label("未所持", 320, 639, 16, Mist);
        }

        // DrawItems owns the transaction. The catch, lid and item share a visual clock.
        private void RevealItem(int item)
        {
            Tile(35, 216, 291, 324, 239, Gold, 0.55f);
            if (save.simpleArt)
            {
                ItemArt(item, 216, 291, 134);
                return;
            }
            float age = smithAge - 0.20f;
            float lid = 1 - Smooth((age - 0.09f) / 0.29f);
            if (lid > 0)
            {
                float catchY = 5 * Mathf.Sin(Mathf.PI * Smooth(smithAge / 0.20f));
                Tile(34, 216, 366, 123, 16, Dark, 0.63f * lid);
                Tile(age < 0 ? ChestArt : OpenArt, 216, 305 + catchY, 136, 136, Paper, lid);
            }
            if (age <= 0) return;
            if (!save.reduceFlash && age < 0.92f)
            {
                float phase = age / 0.92f;
                float shine = Mathf.Sin(phase * Mathf.PI);
                float radius = 105 * EaseOut(phase);
                Tile(35, 216, 296, 265, 190, Sun, 0.83f * shine);
                for (int i = 0; i < 8; i++)
                {
                    float angle = (i + 0.5f) * Mathf.PI / 4;
                    float dx = radius * Mathf.Cos(angle), dy = radius * 0.78f * Mathf.Sin(angle);
                    float star = i % 2 == 0 ? 15 : 10;
                    Tile(37, 216 + dx, 291 + dy, star, star, i % 2 == 0 ? Sun : Paper, shine);
                }
            }
            float rise = EaseOut(age / 0.44f);
            float arc = Mathf.Sin(Mathf.PI * rise);
            ItemArt(item, 216, 323 - 32 * rise - 21 * arc, 52 + 82 * rise + 22 * arc, Smooth(age / 0.17f));
        }

        private void FindPanel()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.86f);
            outsideAction = -1;
            Panel(18, 124, 396, 560, 0xffbd56, 0x112342, 21);
            if (smithAge >= 0.65f)
            {
                DismissOutside(CloseFind, 18, 124, 396, 560);
                NavKey(true, 378, 160);
            }
            int item = finds[findAt];
            float t = save.simpleArt ? 1 : Smooth((smithAge - 0.32f) / 0.28f);
            Pop("装備獲得！", 216, 171, 25, Sun, 250, 1.85f);
            RevealItem(item);
            BadgeText(parts[item], 216, 389, 23, Paper, 0, 335, 1.95f, t);
            Label(ArmorSlot(item) ? "防具  N  ×1" : "武器  N  Lv.1", 216, 424, 16, Aqua, 0, 335, t);
            if (drawCount == 5)
            {
                for (int i = 0; i < 5; i++)
                {
                    float entry = save.simpleArt ? 1 : EaseOut((smithAge - 0.26f - 0.04f * i) / 0.22f);
                    float x = 72 + i * 72, y = 493 + (1 - entry) * 10;
                    Panel(x - 32, y - 33, 64, 66, i == findAt ? Gold : Rim, i == findAt ? 0x654125 : Navy, 9);
                    if (i == findAt) Medal(x, y - 33, 8, Gold);
                    ItemArt(finds[i], x, y, 50, entry);
                    Zone(FindAt + i, x - 34, y - 34, 68, 68);
                }
                Label("装備をタップして詳細を確認", 216, 550, 14, Mist);
            }
            else
            {
                bool fusion = MergeSource(item, Primary) != Missing;
                Label(fusion ? "合成できます" : "所持品に追加しました", 216, 503, 18, Gold, 0, 322, t);
            }
            Button(CloseFind, "ショップへ", 37, 590, 170, 62, 2, 17);
            Button(InspectFind, "装備詳細へ", 223, 590, 170, 62, 0, 17);
            if (smithAge < 0.65f) hitCount = 0;
        }
    }
}
