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
            UiQuad(1442, TrayTop + (vault ? 137 : 2), 604, 131, 216, y + height / 2, 394, height, 0, 0xffffff, 1);
        }

        private void Smith()
        {
            Header("鍛冶");
            Rounded(307, 16, 109, 47, 14, 0x195069);
            Tile(OreBag, 329, 39, 34, 34);
            Label("鉱石図鑑", 377, 39, 14, White);
            Zone(Catalog, 303, 13, 116, 53);
            Panorama(false, 96, 109);
            Pop("鉱山の工房", 311, 136, 25, Gold, 175, 2);
            Label("指輪と強化本の作製", 311, 174, 15, White);

            int ready = 0, count = 0;
            for (int i = 0; i < 9; i++) if (CanMake(i)) ready++;
            Panel(17, 225, 398, 228, 0xffbe65, 0x20213e, 15);
            Tile(35, 82, 297, 153, 142, 0xff934c, 0.52f);
            Tile(CushionArt, 83, 290 + Mathf.Sin(time * 2) * 3, 100, 100);
            Label("指輪工房", 151, 267, 24, Gold, -1);
            Label("所持  " + save.RingCount(save.ringBook) + " / 9", 391, 267, 15, White, 1);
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

            Panel(17, 470, 398, 184, 0x519cdc, 0x112e4b, 15);
            Tile(35, 79, 532, 135, 107, 0x6193ff, 0.65f);
            Tile(TomeArt, 80, 536, 86, 86);
            if (save.books >= 3) StarBurst(80, 536, smithAge, Gold);
            Label("強化本  ×3", 143, 514, 21, White, -1);
            Label("所持  " + save.books, 390, 514, 15, Gold, 1, 121);
            Label("装備のレベル強化に使用", 143, 554, 15, Mist, -1);
            OreIcon(0, 54, 610, 39);
            Label("銅鉱石", 79, 609, 15, White, -1);
            Label("" + save.stock[0] + " / 2", 230, 609, 16, save.stock[0] >= 2 ? Aqua : Coral, 1, 95);
            Button(Craft, "作る", 252, 581, 141, 58, save.stock[0] >= 2 ? 1 : 2);
            if (toast <= 0) Label("武器と防具はショップの装備ガシャで入手", 216, 685, 14, Mist);
        }
    }
}
