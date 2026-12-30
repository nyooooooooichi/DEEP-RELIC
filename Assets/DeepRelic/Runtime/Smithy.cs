using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int ViewWeapon = 320;

        private void InspectBase(int item)
        {
            page = Gear;
            gearFilter = 0;
            rackScroll = 0;
            ShowRack();
            GearAction(Slot + item);
        }

        private void OpenSmithy()
        {
            smithAge = 2;
            page = Workshop;
        }

        private void Panorama(bool vault, float y, float height)
        {
            Rect(17, y - 2, 398, height + 4, 0xb68648);
            Tile(vault ? 614 : 613, 216, y + height / 2, 394, height);
            if (vault)
            {
                Tile(35, 105, y + 35, 82, 78, Sun, 0.44f + 0.11f * Mathf.Sin(time * 4));
                Tile(35, 327, y + 35, 82, 78, Sun, 0.46f + 0.13f * Mathf.Sin(time * 5));
            }
            else
            {
                Rounded(209, y + 11, 196, height - 22, 8, Navy, 0.88f);
                Tile(35, 91, y + 48, 149, 112, 0xff842d, 0.34f + 0.12f * Mathf.Sin(time * 9));
            }
            if (save.simpleArt) return;
            for (int i = 0; i < 9; i++)
            {
                float t = (time * (vault ? 0.36f : 0.72f) + i * 0.371f) % 1;
                float x = vault ? 216 + (i % 2 == 0 ? 1 : -1) * (94 + i * 9) : 51 + 11 * i;
                float size = (vault ? 13 : 5) * Mathf.Sin(t * Mathf.PI);
                Tile(37, x + Mathf.Sin(t * 5 + i) * 8, y + (vault ? 103 : 61) - t * (vault ? 64 : 58),
                    size, size * 1.4f, vault ? Gold : Sun, 1 - t, t * 2);
            }
        }

        private void Smith()
        {
            float slide = uiSlide;
            uiSlide = slide - menuPad;
            Header("鍛冶");
            Rounded(307, 16, 109, 47, 14, 0x195069);
            Tile(OreBag, 329, 39, 34, 34);
            Label("鉱石図鑑", 377, 39, 14, White, 0, 68);
            Zone(Catalog, 303, 13, 116, 53);
            uiSlide = slide - 0.72f * menuPad;
            Panorama(false, 96, 109);
            Pop("鉱山の工房", 311, 136, 25, Gold, 175, 2);
            Label("指輪と強化本の作製", 307, 174, 15, White, 0, 180);

            uiSlide = slide - 0.32f * menuPad;
            int ready = 0, count = 0;
            for (int i = 0; i < 9; i++) if (CanMake(i)) ready++;
            Panel(17, 225, 398, 228, 0xffbe65, 0x20213e, 15);
            Tile(35, 82, 297, 153, 142, 0xff934c, 0.52f);
            Tile(CushionArt, 83, 290 + Mathf.Sin(time * 2) * 3, 100, 100);
            BadgeText("指輪工房", 151, 267, 24, Gold, -1, 113, 1.85f);
            BadgeText("所持  " + save.RingCount(save.ringBook) + " / 9", 391, 267, 15, Paper, 1, 119, 1.2f);
            if (save.pinned > 0)
            {
                int id = save.pinned - 1;
                Tile(179, 164, 308, 30, 30);
                Label(jewelNames[id] + "の指輪   " + (CanMake(id) ? "作製可能" : "追跡中"), 184, 308, 16, Aqua, -1, 209);
            }
            else Label(save.ringBook == 511 ? "すべての指輪を作製済み" : ready > 0 ? "作製できる指輪  " + ready + "種" : "宝窟で専用素材を集めよう", 151, 308, 16, Aqua, -1, 242);
            Label("装備中", 93, 358, 14, Mist);
            for (int i = 0; i < 3; i++)
            {
                Tile(34, 49 + i * 46, 402, 43, 43, Rim);
                Tile(34, 49 + i * 46, 402, 40, 40, Navy);
            }
            for (int i = 0; i < 9; i++)
                if (Wearing(i)) { Tile(RingArt + jewelArt[i], 49 + count * 46, 402, 37, 37); count++; }
            Button(ChooseRings, "指輪を選ぶ", 181, 353, 211, 74, 0, 20);
            Zone(ChooseRings, 20, 227, 392, 222);

            uiSlide = slide + 0.17f * menuPad;
            Panel(17, 470, 398, 184, 0x519cdc, 0x112e4b, 15);
            Tile(35, 79, 532, 135, 107, 0x6193ff, 0.65f);
            Tile(TomeArt, 80, 536, 86, 86);
            if (save.books >= 3) StarBurst(80, 536, smithAge, Gold);
            BadgeText("強化本  ×3", 143, 514, 21, Paper, -1, 120, 1.7f);
            BadgeText("所持  " + save.books, 390, 514, 15, Gold, 1, 121, 1.2f);
            Label("装備のレベル強化に使用", 143, 554, 15, Mist, -1, 245);
            OreIcon(0, 54, 610, 39);
            Label("銅鉱石", 79, 609, 15, White, -1, 59);
            BadgeText("" + save.stock[0] + " / 2", 235, 609, 16, save.stock[0] >= 2 ? Aqua : Coral, 1, 90);
            Button(Craft, "作る", 252, 581, 141, 58, save.stock[0] >= 2 ? 1 : 2);
            uiSlide = slide + 0.58f * menuPad;
            if (toast <= 0) Label("武器と防具はショップの装備ガシャで入手", 216, 685, 14, Mist, 0, 390);
        }
    }
}
