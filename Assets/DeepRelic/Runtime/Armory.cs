using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int ShowAll = 260, ShowWeapons = 261, ShowArmor = 262, CloseGear = 263, Wear = 264;
        private const int RackItem = 270;
        public bool gearDetail = false;
        public int gearFilter = 0;
        private float gearAge = 0;
        private string[] gearTabs = new string[] { "すべて", "武器", "防具" };

        private void ShowRack()
        {
            gearDetail = false;
            selected = save.weapon;
            gearAge = mergeTime = toast = 0;
        }

        private bool GearAction(int action)
        {
            if (action == CloseGear) { ShowRack(); return true; }
            if (action >= ShowAll && action <= ShowArmor)
            {
                gearFilter = action - ShowAll;
                ShowRack();
                return true;
            }
            if ((action >= Slot && action < Slot + 8) || (action >= RackItem && action < RackItem + 8))
            {
                selected = action >= RackItem ? action - RackItem : action - Slot;
                gearDetail = true;
                gearAge = mergeTime = toast = 0;
                return true;
            }
            if (!gearDetail) return false;
            if (action == Wear && selected < 3 && save.weapon != selected)
            {
                save.weapon = selected;
                changed = true;
                Sound(15);
                Tell(parts[selected] + "を装備しました");
                mergeTime = 0.66f;
                return true;
            }
            if (action == Upgrade || action == Merge)
            {
                int oldRank = save.ranks[selected], oldLevel = save.levels[selected];
                if (action == Upgrade) Enhance();
                else Fuse();
                if (oldRank != save.ranks[selected]) mergeTime = 1.28f;
                else if (oldLevel != save.levels[selected]) mergeTime = 0.78f;
                return true;
            }
            return false;
        }

        private bool CanFuse(int item)
        {
            return save.ranks[item] < 7 && save.copies[item] >= (1 << save.ranks[item]);
        }

        private bool CanEnhance(int item)
        {
            return save.gold >= 100 + 50 * save.levels[item] && save.books >= 1 + Mathf.FloorToInt(save.levels[item] / 10f);
        }

        private void UpgradeMarker(float x, float y, bool fuse)
        {
            int c = fuse ? 0xffcf5b : 0x61ed9c;
            Tile(34, x, y, 22, 22, 0x07172c);
            Tile(34, x, y, 18, 18, c);
            Line(x - 5, y + 1, x, y - 4, 2.7f, Navy);
            Line(x, y - 4, x + 5, y + 1, 2.7f, Navy);
            Line(x, y - 3, x, y + 5, 2.7f, Navy);
        }

        // Upper slots show equipped pieces. Lower tiles are the full inventory.
        private void GearTile(int item, float x, float y, bool rack)
        {
            int rank = save.ranks[item], tint = swatch[rank];
            float w = rack ? 89 : 74, h = rack ? 97 : 75;
            float left = x - w / 2, top = y - h / 2;
            int action = (rack ? RackItem : Slot) + item;
            bool highlighted = !rack && gearDetail && selected == item;
            bool worn = item == save.weapon || item >= 3;
            float push = contact == action ? (menuAction >= 0 ? 1 : Smooth(pressTime / ReleaseTime)) : 0;
            if (highlighted) Tile(35, x, y, 148, 148, Gold, 0.75f);
            Rounded(left - 2, top - 2, w + 4, h + 6, 13, 0x020b17, 0.95f);
            Rounded(left, top, w, h, 11, highlighted ? Gold : tint);
            Rounded(left + 2, top + 2, w - 4, h - 4, 9, 0x0b1d32);
            Rounded(left + 4, top + 4, w - 8, h - 8, 8, tint, rank == 0 ? 0.13f : 0.23f);
            Tile(35, x, y - 5, w, h * 0.96f, tint, 0.52f);
            float size = (rack ? 62 : 54) * (1 - 0.09f * push);
            Tile(icons[item], x, y - 4 + push * 2, size, size);
            Rounded(left + 2, top + 2, 15 + rarity[rank].Length * 7, 17, 5, 0x091627, 0.95f);
            Label(rarity[rank], left + 7, top + 10, 11, tint, -1);
            if (rack)
            {
                Rounded(left + 3, top + h - 24, w - 6, 21, 6, Navy);
                Label("Lv." + (save.levels[item] + 1), x, top + h - 13, 14, White, 0, w - 11);
                if (worn)
                {
                    Tile(34, left + w - 10, top + 11, 20, 20, Navy);
                    Line(left + w - 16, top + 11, left + w - 12, top + 15, 2.5f, Aqua);
                    Line(left + w - 12, top + 15, left + w - 5, top + 7, 2.5f, Aqua);
                }
            }
            else
            {
                GlowText("Lv." + (save.levels[item] + 1), x, top + h - 11, 13, White);
                if (CanFuse(item) || CanEnhance(item)) UpgradeMarker(left + w - 5, top + 5, CanFuse(item));
            }
            Zone(action, left - 2, top - 2, w + 4, h + 4);
        }

        private void GearStats()
        {
            Rounded(18, 350, 396, 49, 16, 0x091729, 0.96f);
            Line(216, 362, 216, 386, 1, Rim);
            Tile(12, 46, 375, 31, 31);
            Label("攻撃力", 92, 374, 14, Mist);
            Label("" + Attack(), 163, 374, 20, Gold, 0, 76);
            Tile(17, 245, 375, 31, 31);
            Label("最大HP", 295, 374, 14, Mist);
            Label("" + Health(), 365, 374, 20, Aqua, 0, 72);
        }

        private void Outfit()
        {
            Tile(33, 216, 67, 432, -134, Dark, 0.90f);
            Rect(0, 0, 432, 65, Dark, 0.84f);
            Line(0, 65, 432, 65, 1.5f, 0xb0824b);
            Arrow(GoHome, 37, 32, -1, true);
            Label("装備", 100, 32, 23, Gold);
            Currency(22, save.gold, 151, 32, 143);
            Currency(30, save.books, 303, 32, 113);
            Pollen(14, Gold);
            float enter = EaseOut(uiAge / 0.56f);
            lobbyScale = 2.64f - 0.18f * (1 - enter);
            Hero();
            lobbyScale = 0;
            for (int i = 0; i < 6; i++)
            {
                int item = i == 0 ? save.weapon : i == 1 ? 4 : i == 2 ? 6 : i == 3 ? 3 : i == 4 ? 5 : 7;
                float slide = (1 - EaseOut((uiAge - 0.055f * (i % 3)) / 0.43f)) * 12;
                GearTile(item, i < 3 ? 56 - slide : 376 + slide, 118 + 91 * (i % 3), false);
            }
            Rounded(122, 301, 188, 34, 16, Dark, 0.91f);
            Tile(icons[save.weapon], 144, 318, 27, 27);
            Label(parts[save.weapon], 228, 318, 16, White, 0, 139);
            Zone(Slot + save.weapon, 120, 293, 192, 48);
            GearStats();

            Rect(0, 404, 432, 416, 0x09182c);
            Tile(33, 216, 549, 432, -290, 0x1d3852, 0.64f);
            Line(0, 405, 432, 405, 2, 0xc39355);
            Medal(216, 405, 10, Gold);
            float enterPane = EaseOut(gearAge / 0.38f);
            uiSlide = 14 * (1 - enterPane);
            uiAlpha = 0.4f + 0.6f * enterPane;
            if (gearDetail) GearDetails();
            else Inventory();
            EndFloat();
            Navigation(0);
        }

        private void Inventory()
        {
            Label("所持装備", 22, 443, 19, Gold, -1);
            for (int i = 0; i < 3; i++)
            {
                float x = 142 + i * 92;
                bool on = i == gearFilter;
                Rounded(x, 422, 84, 41, 12, on ? 0x60e6e0 : 0x34516d);
                Rounded(x + 1.5f, 423.5f, 81, 38, 11, on ? 0x116073 : 0x132740);
                Label(gearTabs[i], x + 42, 442, 16, on ? White : Mist);
                Zone(ShowAll + i, x - 2, 418, 88, 48);
            }
            int index = 0;
            for (int i = 0; i < 8; i++)
            {
                if ((gearFilter == 1 && i >= 3) || (gearFilter == 2 && i < 3)) continue;
                float dy = 9 * (1 - EaseOut((gearAge - 0.052f * Mathf.FloorToInt(index / 4f)) / 0.42f));
                GearTile(i, 60 + index % 4 * 104, 529 + Mathf.FloorToInt(index / 4f) * 116 + dy, true);
                index++;
            }
            if (gearFilter == 1)
            {
                Label("武器を選択して詳細を確認", 216, 623, 16, Mist);
                Button(OpenForge, "鍛冶へ", 117, 652, 198, 53, 2, 16);
            }
        }

        private void GearDetails()
        {
            int item = selected, rank = save.ranks[item];
            bool attack = item < 3 || item == 5 || item == 6;
            bool worn = item == save.weapon || item >= 3;
            int multiplier = attack ? 1 : 10;
            int stat = Bonus(item) * multiplier;
            int price = 100 + save.levels[item] * 50;
            int books = 1 + Mathf.FloorToInt(save.levels[item] / 10f);
            float pulse = Mathf.Sin(Mathf.PI * Mathf.Clamp(mergeTime / 1.28f, 0, 1));
            Tile(35, 72, 469, 122 + pulse * 22, 128 + pulse * 20, swatch[rank], 0.5f + 0.48f * pulse);
            Tile(icons[item], 72, 470, 81 + pulse * 9, 81 + pulse * 9);
            if (mergeTime > 0) StarBurst(72, 469, 1.28f - mergeTime, Gold);
            Label(parts[item], 130, 444, 22, White, -1, 220);
            Label(rarity[rank] + "   Lv." + (save.levels[item] + 1), 131, 476, 16, swatch[rank], -1, 124);
            Label(item < 3 ? style[item] : "防具", 388, 476, 14, Mist, 1, 138);
            Tile(34, 389, 440, 34, 34, 0x304968);
            Line(383, 434, 395, 446, 2.5f, White);
            Line(383, 446, 395, 434, 2.5f, White);
            Zone(CloseGear, 364, 416, 50, 48);
            string attribute = attack ? "攻撃力" : "最大HP";
            Label("強化で  " + attribute + "  +" + stat + "  →  +" + (stat + 4 * multiplier), 131, 508, 15, Aqua, -1, 258);
            Line(26, 536, 406, 536, 1, Rim);
            Tile(22, 45, 567, 27, 27);
            Label("" + price, 66, 567, 15, save.gold >= price ? Gold : Coral, -1, 64);
            Tile(30, 152, 567, 27, 27);
            Label("×" + books, 173, 567, 15, save.books >= books ? White : Coral, -1, 40);
            Label(rank == 7 ? "最高レアリティ" : "素材  " + save.copies[item] + " / " + (1 << rank),
                314, 567, 16, CanFuse(item) ? Aqua : Mist, 0, 169);
            Button(Upgrade, "強化", 21, 587, 189, 60, CanEnhance(item) ? 0 : 2, 18);
            if (rank < 7) Button(Merge, "合成  →  " + rarity[rank + 1], 222, 587, 189, 60, CanFuse(item) ? 1 : 2, 17);
            else Label("LR", 316, 617, 21, Gold);
            if (!worn)
            {
                int delta = Bonus(item) - Bonus(save.weapon);
                Label("装備時の攻撃力", 112, 669, 13, Mist);
                Label(Attack() + "  →  " + (Attack() + delta), 112, 693, 18, delta < 0 ? Coral : Aqua, 0, 176);
                Button(Wear, "装備する", 222, 653, 189, 57, 0, 18);
            }
            else
            {
                Label("装備中", 114, 681, 17, Aqua);
                Button(CloseGear, "一覧に戻る", 222, 653, 189, 57, 2, 16);
            }
        }
    }
}
