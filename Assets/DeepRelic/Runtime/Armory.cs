using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int ShowAll = 260, ShowWeapons = 261, ShowArmor = 262, CloseGear = 263, Wear = 264;
        private const int RackItem = 270, RackPrev = 265, RackNext = 266, ExplainRanks = 267;
        private bool rankGuide = false;
        private string[] slotNames = new string[] { "刀", "弓", "銃", "頭", "体", "腰", "手", "足", "双剣", "大剣", "杖", "砲" };
        public bool gearDetail = false;
        public int gearFilter = 0;
        private float gearAge = 0;
        private string[] gearTabs = new string[] { "すべて", "武器", "防具" };

        private void ShowRack()
        {
            gearDetail = rankGuide = false;
            gearCopy = Primary;
            selected = save.weapon;
            gearAge = mergeTime = toast = 0;
        }

        private bool GearAction(int action)
        {
            if (action == CloseGear) { ShowRack(); return true; }
            if (action >= ShowAll && action <= ShowArmor)
            {
                gearFilter = action - ShowAll;
                gearPage = 0;
                ShowRack();
                return true;
            }
            if (action == ExplainRanks)
            {
                rankGuide = true;
                gearAge = 0;
                return true;
            }
            if (action == RackPrev || action == RackNext)
            {
                gearPage = Mathf.Clamp(gearPage + (action == RackNext ? 1 : -1), 0, gearPages - 1);
                gearAge = 0;
                return true;
            }
            if ((action >= Slot && action < Slot + 12) || (action >= RackItem && action < RackItem + 8))
            {
                int cell = action - RackItem;
                if (cell >= rackCount) return true;
                int chosenItem = cell >= 0 ? rackItems[cell] : action - Slot;
                if (!save.Owns(chosenItem)) return true;
                selected = chosenItem;
                gearCopy = cell >= 0 ? rackCopies[cell] : Primary;
                rankGuide = false;
                gearDetail = true;
                gearAge = mergeTime = toast = 0;
                return true;
            }
            if (!gearDetail) return false;
            if (action == Wear && !ArmorSlot(selected) && save.Owns(selected) && (save.weapon != selected || gearCopy != Primary))
            {
                EquipCopy();
                save.form = 0;
                changed = true;
                Sound(15);
                Tell(parts[selected] + "を装備しました");
                mergeTime = 0.66f;
                return true;
            }
            if (action == Upgrade || action == Merge)
            {
                int oldRank = ItemRank(selected, gearCopy), oldLevel = ItemLevel(selected, gearCopy);
                if (action == Upgrade) Enhance();
                else Fuse();
                if (oldRank != ItemRank(selected, gearCopy)) mergeTime = 1.28f;
                else if (oldLevel != ItemLevel(selected, gearCopy)) mergeTime = 0.78f;
                return true;
            }
            return false;
        }

        private bool CanEnhance(int item, int handle)
        {
            int level = ItemLevel(item, handle);
            return level < 1000000 && save.gold >= 100 + 50 * level && save.books >= 1 + Mathf.FloorToInt(level / 10f);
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
        private void GearTile(int item, float x, float y, int cell)
        {
            bool rack = cell >= 0;
            int handle = rack ? rackCopies[cell] : Primary;
            int rank = ItemRank(item, handle), tint = swatch[rank];
            int level = ItemLevel(item, handle) + 1;
            float w = rack ? 92 : 76, h = rack ? 94 : 78;
            float left = x - w / 2, top = y - h / 2;
            int action = rack ? RackItem + cell : Slot + item;
            bool highlighted = !rack && gearDetail && selected == item && gearCopy == Primary;
            bool worn = handle == Primary && (item == save.weapon || ArmorSlot(item));
            float push = contact == action ? (menuAction >= 0 ? 1 : Smooth(pressTime / ReleaseTime)) : 0;
            if (highlighted) Tile(35, x, y, 148, 148, Gold, 0.75f);
            Rounded(left - 2, top - 2, w + 4, h + 6, 12, 0x020b17);
            Rounded(left, top, w, h, 10, tint);
            Rounded(left + 3, top + 10, w - 6, h - 13, 7, 0x0a1629);
            Rounded(left + 3, top + 10, w - 6, h - 30, 6, tint, 0.19f);
            Tile(35, x, y, w, h * 0.93f, tint, 0.65f);
            float size = (rack ? 55 : 45) * (1 - 0.09f * push);
            ItemArt(item, x, y + 1 + push * 2, size);
            float band = rack ? 21 : 18;
            Rect(left + 2, top + 9, w - 4, band - 9, tint);
            Label(rarity[rank], x, top + band * 0.5f, rack ? 16 : 14, Navy, 0, w - 12);
            Rounded(left + 3, top + h - 21, w - 6, 18, 6, Navy);
            Label((rack ? slotNames[item] + "  " : "") + "Lv." + level, x, top + h - 12, rack ? 14 : 13, White, 0, w - 9);
            if (rack && worn)
            {
                Tile(34, left + w - 12, top + 32, 20, 20, Navy);
                Line(left + w - 18, top + 32, left + w - 14, top + 36, 2.6f, Aqua);
                Line(left + w - 14, top + 36, left + w - 7, top + 28, 2.6f, Aqua);
            }
            if (!rack)
            {
                bool fuse = MergeSource(item, Primary) != Missing;
                if (fuse || CanEnhance(item, Primary)) UpgradeMarker(left + w - 2, top + 6, fuse);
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
                GearTile(item, i < 3 ? 56 - slide : 376 + slide, 118 + 91 * (i % 3), -1);
            }
            Rounded(122, 301, 188, 34, 16, Dark, 0.91f);
            Medal(145, 318, 12, Gold);
            Label("総合戦力", 190, 318, 15, White);
            Label("" + Power(), 264, 318, 19, Gold, 0, 78);
            GearStats();

            Rect(0, 404, 432, 416, 0x09182c);
            Tile(33, 216, 549, 432, -290, 0x1d3852, 0.64f);
            Line(0, 405, 432, 405, 2, 0xc39355);
            Medal(216, 405, 10, Gold);
            float enterPane = EaseOut(gearAge / 0.38f);
            uiSlide = 14 * (1 - enterPane);
            uiAlpha = 0.4f + 0.6f * enterPane;
            if (rankGuide || gearDetail) DismissOutside(CloseGear, 0, 404 - uiSlide, 432, 416);
            if (rankGuide) RarityGuide();
            else if (gearDetail) GearDetails();
            else Inventory();
            EndFloat();
            Navigation(0);
        }

        private void Inventory()
        {
            Label("所持装備", 22, 433, 19, Gold, -1);
            for (int i = 0; i < 3; i++)
            {
                float x = 142 + i * 92;
                bool on = i == gearFilter;
                Rounded(x, 413, 84, 40, 12, on ? 0x60e6e0 : 0x34516d);
                Rounded(x + 1.5f, 414.5f, 81, 37, 11, on ? 0x116073 : 0x132740);
                Label(gearTabs[i], x + 42, 433, 16, on ? White : Mist);
                Zone(ShowAll + i, x - 2, 409, 88, 48);
            }
            FillRack();
            for (int cell = 0; cell < rackCount; cell++)
            {
                int row = Mathf.FloorToInt(cell / 4f);
                float dy = 5 * (1 - EaseOut((gearAge - 0.05f * row) / 0.42f));
                GearTile(rackItems[cell], 60 + cell % 4 * 104, 509 + row * 103 + dy, cell);
            }
            Rounded(14, 669, 173, 40, 11, 0x203c56);
            for (int i = 0; i < 4; i++) Medal(32 + i * 10, 689, 9, swatch[i == 3 ? 7 : i + 1]);
            Label("レア度一覧", 121, 689, 16, White);
            Zone(ExplainRanks, 12, 665, 178, 48);
            if (gearPages > 1)
            {
                Arrow(RackPrev, 239, 689, -1, gearPage > 0);
                Label((gearPage + 1) + " / " + gearPages, 317, 689, 16, White, 0, 106);
                Arrow(RackNext, 395, 689, 1, gearPage + 1 < gearPages);
            }
            else Label(gearFilter == 1 ? "レア度の高い順" : "部位順  ・  高レア順", 308, 689, 15, Mist);
        }

        private void RarityGuide()
        {
            Label("レア度一覧", 24, 436, 20, Gold, -1);
            Label("上から強い順", 408, 436, 15, Mist, 1);
            for (int i = 0; i < 8; i++)
            {
                int rank = 7 - i;
                float y = 473 + i * 26;
                Rounded(25, y - 11, 94, 22, 6, swatch[rank]);
                Label(rarity[rank], 72, y, 15, Navy);
                Rounded(132, y - 4, 228, 8, 4, 0x263a50);
                Rounded(132, y - 4, 28.5f * (rank + 1), 8, 4, swatch[rank]);
                Label("" + (rank + 1), 387, y, 15, swatch[rank]);
            }
            Button(CloseGear, "一覧に戻る", 123, 667, 186, 47, 2, 16);
        }

        private void GearDetails()
        {
            int item = selected, rank = ItemRank(item, gearCopy);
            int level = ItemLevel(item, gearCopy);
            int donor = MergeSource(item, gearCopy);
            bool attack = !ArmorSlot(item) || item == 5 || item == 6;
            bool worn = gearCopy == Primary && (item == save.weapon || ArmorSlot(item));
            int multiplier = attack ? 1 : 10;
            int stat = EquipmentBonus(level, rank) * multiplier;
            int price = 100 + level * 50;
            int books = 1 + Mathf.FloorToInt(level / 10f);
            float pulse = Mathf.Sin(Mathf.PI * Mathf.Clamp(mergeTime / 1.28f, 0, 1));
            Tile(35, 72, 469, 122 + pulse * 22, 128 + pulse * 20, swatch[rank], 0.5f + 0.48f * pulse);
            ItemArt(item, 72, 470, 81 + pulse * 9);
            if (mergeTime > 0) StarBurst(72, 469, 1.28f - mergeTime, Gold);
            Label(parts[item], 130, 444, 22, White, -1, 220);
            Rounded(131, 463, 71, 26, 6, swatch[rank]);
            Label(rarity[rank], 166, 476, 16, Navy, 0, 65);
            Label("Lv." + (level + 1), 210, 476, 15, White, -1, 56);
            Label(!ArmorSlot(item) ? armNotes[CombatIndex(item)] : "防具  ・  " + slotNames[item], 395, 476, 14, Mist, 1, 124);
            Tile(34, 389, 440, 34, 34, 0x304968);
            Line(383, 434, 395, 446, 2.5f, White);
            Line(383, 446, 395, 434, 2.5f, White);
            Zone(CloseGear, 364, 416, 50, 48);
            string attribute = attack ? "攻撃力" : "最大HP";
            int current = attack ? Attack() : Health();
            if (!worn) current += stat - Bonus(save.weapon);
            Label("強化で  " + attribute + "  " + current + "  →  " + (current + 4 * multiplier), 131, 508, 15, Aqua, -1, 258);
            Line(26, 536, 406, 536, 1, Rim);
            Tile(22, 45, 567, 27, 27);
            Label("" + price, 66, 567, 15, save.gold >= price ? Gold : Coral, -1, 64);
            Tile(30, 152, 567, 27, 27);
            Label("×" + books, 173, 567, 15, save.books >= books ? White : Coral, -1, 40);
            string need = (!ArmorSlot(item) ? "同じ武器 N  " : "素材  ") + FreeCopies(item, gearCopy) + " / " + (1 << rank);
            if (donor >= 0 || donor == Primary) need = "同じ武器 " + rarity[rank] + " ×1";
            Label(rank == 7 ? "最高レアリティ" : need, 314, 567, 15, donor != Missing ? Aqua : Mist, 0, 182);
            Button(Upgrade, "強化", 21, 587, 189, 60, CanEnhance(item, gearCopy) ? 0 : 2, 18);
            if (rank < 7) Button(Merge, "合成  →  " + rarity[rank + 1], 222, 587, 189, 60, donor != Missing ? 1 : 2, 17);
            else Label("LR", 316, 617, 21, Gold);
            if (!worn)
            {
                Label("装備時の戦力", 112, 669, 13, Mist);
                int preview = Power() + (current - Attack()) * 5;
                Label(Power() + "  →  " + preview, 112, 693, 18, preview < Power() ? Coral : Aqua, 0, 176);
                Button(Wear, "装備する", 222, 653, 189, 57, 0, 18);
            }
            else
            {
                if (donor != Missing && rank < 7)
                {
                    int after = current - stat + EquipmentBonus(level, rank + 1) * multiplier;
                    Label("合成で  " + attribute, 112, 669, 13, Gold);
                    Label(current + "  →  " + after, 112, 693, 18, Aqua, 0, 176);
                }
                else if (!ArmorSlot(item))
                {
                    Label("探索Lv.6で覚醒", 114, 669, 14, Mist);
                    Label(awaken[CombatIndex(item)], 114, 693, 16, Gold);
                }
                else Label("装備中", 114, 681, 17, Aqua);
                Button(CloseGear, "一覧に戻る", 222, 653, 189, 57, 2, 16);
            }
        }
    }
}
