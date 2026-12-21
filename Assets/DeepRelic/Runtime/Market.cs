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
            Label(title, 113, y + 36, 18, White, -1);
            Line(365, y + 29, 372, y + 36, 3, Gold);
            Line(372, y + 36, 365, y + 43, 3, Gold);
            Zone(action, 29, y, 374, 72);
        }

        private void ProfileScreen()
        {
            Header("プロフィール設定", profileFromHome ? GoHome : OpenSettings);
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

        private void ShopSign(float x, float y, float size)
        {
            float u = size / 50;
            Rounded(x - 20*u, y - 11*u, 40*u, 30*u, 4*u, 0x47212a);
            Rect(x - 17*u, y - 6*u, 34*u, 21*u, 0xa95c29);
            Rect(x - 14*u, y - 5*u, 28*u, 15*u, 0x382437);
            Rounded(x - 22*u, y + 10*u, 44*u, 6*u, 2*u, 0xffbb57);
            Tile(22, x, y + 4*u, 23*u, 23*u);
            for (int i = 0; i < 5; i++)
            {
                float c = x + (i - 2) * 9*u;
                int color = i % 2 == 0 ? 0xf24c32 : 0xffe7a0;
                Line(x + (i - 2) * 7*u, y - 17*u, c, y - 6*u, 9.4f*u, color);
                Tile(34, c, y - 6*u, 9.4f*u, 9.4f*u, color);
            }
            Rounded(x - 19*u, y - 20*u, 38*u, 4*u, 2*u, Gold);
        }

        private void OpenMarket()
        {
            page = Shop;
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

        private void Market()
        {
            Header("ショップ");
            Currency(22, save.gold, 19, 110, 148);
            Currency(57, save.gems, 177, 110, 114);
            Currency(23, save.keys, 301, 110, 112);
            Panel(20, 147, 392, 125, 0xd5a053, 0x36233c);
            Tile(35, 85, 209, 160, 150, 0xf0852e, 0.66f);
            Tile(15, 74, 212, 91, 91);
            Tile(23, 105, 225 + 3 * Mathf.Sin(time * 2), 63, 63);
            Label("通常カギ", 144, 183, 20, Gold, -1);
            Label("装備の宝箱用", 144, 215, 15, White, -1);
            Label("1個", 144, 243, 14, Mist, -1);
            Tile(57, 310, 186, 32, 32);
            Label("" + KeyPrice, 352, 186, 21, Aqua);
            Button(ReviewKey, "購入", 270, 206, 125, 51, save.gems >= KeyPrice ? 0 : 2, 17);
            Label("鉱石買取", 216, 306, 19, Gold);
            Ornament(306, 60);
            for (int i = 0; i < 15; i++)
            {
                float x = 22 + i % 5 * 79, y = 336 + Mathf.FloorToInt(i / 5f) * 80;
                bool active = i == specimen;
                Panel(x, y, 71, 71, active ? Gold : Rim, active ? 0x51381c : 0x11263f, 9);
                OreIcon(i, x + 35.5f, y + 25, 46);
                Label("" + save.stock[i], x + 35, y + 57, 14, save.stock[i] > 0 ? White : Mist, 0, 61);
                Zone(Inspect + i, x, y, 71, 71);
            }
            Panel(22, 589, 388, 101);
            Label(oreNames[specimen], 40, 619, 18, White, -1, 199);
            Tile(22, 53, 655, 31, 31);
            Label("" + sale[Mathf.FloorToInt(specimen / 3f)] + " G", 76, 655, 17, Gold, -1);
            if (save.stock[specimen] > 0) Button(Trade, "1個売却", 244, 610, 150, 59, 1, 17);
            else Label("未所持", 320, 639, 16, Mist);
            EndFloat();
            Navigation(4);
            if (!buyingKey) return;
            hitCount = 0;
            Rect(0, 0, 432, 820, Dark, 0.83f);
            DismissOutside(CancelKey, 30, 237, 372, 337);
            Panel(30, 237, 372, 337, Gold);
            Label("購入確認", 216, 280, 22, Gold);
            Tile(23, 216, 351, 85, 85);
            Label("通常カギ  ×1", 216, 415, 19, White);
            Label("ダイヤ  " + save.gems + "  →  " + (save.gems - KeyPrice), 216, 454, 17, Aqua);
            Button(CancelKey, "キャンセル", 49, 490, 157, 60, 2, 16);
            Button(BuyKey, "購入する", 226, 490, 157, 60, 0, 17);
        }
    }
}
