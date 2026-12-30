using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int ShowAll = 260, ShowWeapons = 261, ShowArmor = 262, CloseGear = 263, Wear = 264;
        private const int ExplainRanks = 267, RackItem = 500;
        private bool rankGuide = false;
        private string[] slotNames = new string[] { "刀", "弓", "銃", "頭", "体", "腰", "手", "足", "双剣", "大剣", "杖", "砲" };
        public bool gearDetail = false;
        public int gearFilter = 0;
        private float gearAge = 0;
        private string[] gearTabs = new string[] { "すべて", "武器", "防具" };

        private void ShowRack()
        {
            gearDetail = rankGuide = false;
            rackSpeed = 0;
            gearCopy = Primary;
            selected = save.weapon;
            gearAge = mergeTime = toast = 0;
        }

        private bool GearAction(int action)
        {
            if (action == CloseGear) { ShowRack(); return true; }
            if (action >= ShowAll && action <= ShowArmor)
            {
                if (gearFilter != action - ShowAll) rackScroll = 0;
                gearFilter = action - ShowAll;
                ShowRack();
                return true;
            }
            if (action == ExplainRanks)
            {
                rankGuide = true;
                rackSpeed = 0;
                gearAge = 0;
                return true;
            }
            if ((action >= Slot && action < Slot + 12) || (action >= RackItem && action < RackItem + rackCount))
            {
                int cell = action - RackItem;
                int chosenItem = cell >= 0 ? rackItems[cell] : action - Slot;
                if (!save.Owns(chosenItem)) return true;
                selected = chosenItem;
                gearCopy = cell >= 0 ? rackCopies[cell] : Primary;
                rankGuide = false;
                gearDetail = true;
                rackSpeed = 0;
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

        private void UpgradeMarker(float x, float y, bool fuse, float size = 24)
        {
            Tile(fuse ? MergeArt : UpgradeArt, x, y, size, size);
        }

        // Upper slots show equipped pieces. Lower tiles are the full inventory.
        private int[] rackTone = new int[] { 0x393d71, 0x165257, 0x193d7a, 0x572c77, 0x71502c, 0x74381f, 0x75263a, 0x711d4b };

        private void GearTile(int item, float x, float y, int cell)
        {
            bool rack = cell >= 0;
            int handle = rack ? rackCopies[cell] : Primary;
            int rank = ItemRank(item, handle), tint = swatch[rank];
            int level = ItemLevel(item, handle) + 1;
            float w = rack ? 74 : 76, h = rack ? 76 : 78;
            float left = x - w / 2, top = y - h / 2;
            int action = rack ? RackItem + cell : Slot + item;
            bool highlighted = !rack && gearDetail && selected == item && gearCopy == Primary;
            bool worn = handle == Primary && (item == save.weapon || ArmorSlot(item));
            float push = PressDepth(action);
            int rim = highlighted ? Gold : tint;
            if (highlighted) Tile(35, x, y, 116, 108, Gold, 0.74f);
            Rounded(left - 2, top - 2, w + 4, h + 6, 8, 0x100f33);
            Rounded(left, top, w, h, 7, rim);
            Rounded(left + 2, top + 2, w - 4, h - 4, 6, rackTone[rank]);
            Rect(left + 6, top, w - 12, 1, Paper, 0.5f);
            Rect(left + 3, top + 3, w - 6, 14, tint, 0.12f);
            Rect(left + 3, top + 17, w - 6, 12, tint, 0.06f);
            // The top corners carry the rank and action. Leave the whole blade visible
            // even at SSR+3 with an upgrade marker or an equipped check on the right.
            float tag = 12 + rarity[rank].Length * 7.8f;
            Rounded(left, top, tag, 16, 5, rim);
            Label(rarity[rank], left + tag / 2, top + 8, 12.5f, 0x140e39, 0, tag - 4);
            float markX = left + w - 10;
            if (rack && worn)
            {
                Tile(34, markX, top + 9, 19, 19, 0x131132);
                Tile(CheckArt, markX, top + 9, 17, 17);
            }
            if (!rack)
            {
                bool fuse = MergeSource(item, Primary) != Missing;
                if (fuse || CanEnhance(item, Primary)) UpgradeMarker(markX, top + 9, fuse, 19);
            }

            float labelY = top + h - 18;
            Rect(left + 2, labelY, w - 4, 14, 0x171638);
            Rect(left + 4, labelY + 14, w - 8, 2, 0x171638);
            Rect(left + 2, labelY, w - 4, 1, tint, 0.66f);
            float centerY = top + (h - 1) * 0.5f;
            float size = (rack ? 42 : 44) - 3 * push;
            if (highlighted || rank >= 3)
                Tile(35, x, centerY, 69, 47, tint, highlighted ? 0.63f : 0.36f);
            Tile(34, x, labelY - 5, size * 0.85f, 7, 0x0e0d30, 0.46f);
            ItemArt(item, x, centerY + push, size);
            Pop((rack ? slotNames[item] + " " : "") + "Lv." + level, x, labelY + 8, 13, Paper, w - 9, 1);
            if (!rack) Zone(action, left - 2, top - 2, w + 4, h + 4);
            else
            {
                float start = Mathf.Max(top - 2, rackTop - uiSlide);
                float end = Mathf.Min(top + h + 2, rackBottom - uiSlide);
                if (end > start) Zone(action, left - 2, start, w + 4, end - start);
            }
        }

        private void GearStats()
        {
            Rounded(106, 295, 220, 42, 9, 0x96acff);
            Rounded(108, 297, 216, 38, 7, 0x323e80);
            Rect(113, 298, 206, 2, 0x6b7dd4);
            Medal(129, 316, 13, Gold);
            Medal(129, 316, 6, 0xf08625);
            Label("総合戦力", 144, 315, 16, Lavender, -1, 76);
            BadgeText("" + Power(), 308, 315, 22, Paper, 1, 83, 1.9f);
            for (int i = 0; i < 2; i++)
            {
                float x = i * 216;
                int accent = i == 0 ? Gold : Aqua;
                Rect(x, 345, 216, 60, i == 0 ? 0x373d82 : 0x22477c);
                Rect(x, 345, 216, 3, accent);
                Rect(x, 348, 216, 26, accent, 0.055f);
                Tile(35, x + 32, 376, 62, 58, accent, 0.29f);
                Tile(i == 0 ? GearBlade : 17, x + 32, 375, 37, 37);
                Label(i == 0 ? "攻撃力" : "最大HP", x + 55, 375, 15, White, -1, 63);
                BadgeText("" + (i == 0 ? Attack() : Health()), x + 202, 374, 20, accent, 1, 82, 1.55f);
            }
            Line(216, 354, 216, 395, 2, 0x929deb);
        }

        // Only use the space below a short list. Neither the items nor their touch targets move.
        private void RackScenery()
        {
            if (rackLimit > 0) return;
            float top = RackStart + Mathf.CeilToInt(rackCount / 5f) * RackStride + 8;
            float bottom = 710 + menuPad * 0.86f + GearLift();
            float space = bottom - top;
            if (space < 66) return;
            float height = Mathf.Min(111, space - 6);
            float y = bottom - height - 2;
            Rect(0, top - 1, 432, space, 0x232757, 0.94f);
            Tile(615, 216, y + height / 2, 432, height, White, 0.95f);
            Rect(0, y, 432, 2, 0x7b8ee1);
            Rect(0, bottom - 2, 432, 2, 0xdaa456);
            if (y - top >= 31)
            {
                float mid = (top + y) / 2;
                for (int sign = -1; sign <= 1; sign += 2)
                {
                    Rect(216 + sign * 110 - 53, mid - 1, 106, 2, 0x5d6eb3);
                    Medal(216 + sign * 49, mid, 6, Gold);
                    Medal(216 + sign * 171, mid, 5, 0x96bdff);
                }
                Label(gearTabs[gearFilter] + "  " + rackCount, 216, mid, 15, Mist, 0, 84);
            }
            if (save.simpleArt) return;
            Tile(35, 216, y + height * 0.42f, 72, 70, Sun, 0.25f + 0.10f * Mathf.Sin(time * 3));
            float glint = Mathf.Max(0, Mathf.Sin(time * 1.8f));
            Tile(37, 216, y + height * 0.42f, 19, 19, White, glint, time);
        }

        // Move the fixed loadout toward the top safe edge on tall phones.
        public float GearLift()
        {
            return 0.82f * menuPad;
        }

        private void Outfit()
        {
            uiSlide = -GearLift();
            Tile(33, 216, 67, 432, -134, Dark, 0.90f);
            Rect(0, 0, 432, 65, Dark, 0.84f);
            Line(0, 65, 432, 65, 1.5f, 0xb0824b);
            Arrow(GoHome, 37, 32, -1, true);
            Pop("装備", 100, 32, 23, Paper, 70, 1.85f);
            Currency(22, save.gold, 151, 32, 143);
            Currency(TomeArt, save.books, 303, 32, 113);
            Pollen(14, Gold);
            Dais(210, 278, 104);
            float enter = EaseOut(uiAge / 0.56f);
            lobbyScale = 2.64f - 0.18f * (1 - enter);
            Hero();
            lobbyScale = 0;
            for (int i = 0; i < 6; i++)
            {
                int item = i == 0 ? save.weapon : i == 1 ? 4 : i == 2 ? 6 : i == 3 ? 3 : i == 4 ? 5 : 7;
                float slide = save.simpleArt ? 0 : (1 - EaseOut((uiAge - 0.065f * (i % 3)) / 0.49f)) * 12;
                GearTile(item, i < 3 ? 56 - slide : 376 + slide, 118 + 91 * (i % 3), -1);
            }
            GearStats();

            Rect(0, 404, 432, 416 + menuPad + GearLift(), 0x37427e);
            Tile(33, 216, 549, 432, -290, 0x474c93, 0.64f);
            Line(0, 405, 432, 405, 2, 0xc39355);
            Medal(216, 405, 10, Gold);
            float enterPane = EaseOut(gearAge / 0.38f);
            uiSlide += 14 * (1 - enterPane);
            uiAlpha = 0.4f + 0.6f * enterPane;
            if (rankGuide || gearDetail) DismissOutside(CloseGear, 0, 404 - GearLift() - uiSlide, 432, 416 + menuPad + GearLift());
            if (rankGuide) RarityGuide();
            else if (gearDetail) GearDetails();
            else Inventory();
            EndFloat();
            Navigation(0);
        }

        private void Inventory()
        {
            Rounded(12, 413, 118, 40, 10, 0xe2b762);
            Rounded(14, 415, 114, 36, 8, 0x3b396f);
            for (int i = 0; i < 3; i++) Medal(24 + i * 8, 433, 9, swatch[3 - i]);
            Label("レア度一覧", 86, 433, 14, 0xffe996, 0, 77);
            Zone(ExplainRanks, 10, 409, 123, 48);
            for (int i = 0; i < 3; i++)
            {
                float x = 142 + i * 92;
                bool on = i == gearFilter;
                Rounded(x, 413, 84, 40, 10, on ? 0x93e7ff : 0x8796e5);
                Rounded(x + 2, 415, 80, 36, 8, on ? 0x3154cd : 0x465090);
                if (on) Rect(x + 12, 449, 60, 3, 0xffd558);
                Pop(gearTabs[i], x + 42, 432, 16, on ? Paper : Lavender, 74, on ? 1.45f : 1.1f);
                Zone(ShowAll + i, x - 2, 409, 88, 48);
            }
            FillRack();
            RackScenery();
            ink.ClipY(rackTop, rackBottom);
            for (int cell = 0; cell < rackCount; cell++)
            {
                int row = Mathf.FloorToInt(cell / 5f);
                float x = 48 + cell % RackColumns * 82;
                float y = RackStart + (row + 0.5f) * RackStride - rackInset;
                GearTile(rackItems[cell], x, y, cell);
            }
            ink.ClipY(0, 0);
            if (rackLimit <= 0) return;
            float height = rackBottom - rackTop;
            float thumb = ThumbHeight();
            float bar = RackStart + (height - thumb) * rackScroll / rackLimit;
            Rounded(420, RackStart, 5, height, 2.5f, Rim, 0.68f);
            Rounded(420, bar, 5, thumb, 2.5f, rackPointer != -1 || rackSpeed != 0 ? Aqua : Mist);
        }

        private void RarityGuide()
        {
            uiSlide += 0.14f * menuPad;
            Label("レア度一覧", 24, 436, 20, Gold, -1);
            Label("上から強い順", 408, 436, 15, Mist, 1);
            for (int i = 0; i < 8; i++)
            {
                int rank = 7 - i;
                float y = 473 + i * (26 + 0.17f * menuPad);
                Rounded(25, y - 11, 94, 22, 6, swatch[rank]);
                Label(rarity[rank], 72, y, 15, Navy);
                Rounded(132, y - 4, 228, 8, 4, 0x263a50);
                Rounded(132, y - 4, 28.5f * (rank + 1), 8, 4, swatch[rank]);
                Label("" + (rank + 1), 387, y, 15, swatch[rank]);
            }
            uiSlide += 1.34f * menuPad;
            Button(CloseGear, "一覧に戻る", 123, 667, 186, 47, 2, 16);
        }

        private void GearDetails()
        {
            uiSlide += 0.24f * menuPad;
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
            float entry = save.simpleArt ? 1 : EaseOut(gearAge / 0.32f);
            ItemArt(item, 72, 470 + 5 * (1 - entry), 74 + 14 * entry + pulse * 7);
            if (!save.simpleArt && !save.reduceFlash && gearAge < 0.74f)
            {
                float glint = Smooth((gearAge - 0.18f) / 0.56f);
                Tile(37, 96, 454 - 20 * glint, 22, 22, Paper, Mathf.Sin(glint * Mathf.PI));
            }
            if (mergeTime > 0 && !save.simpleArt && !save.reduceFlash) StarBurst(72, 469, 1.28f - mergeTime, Gold);
            BadgeText(parts[item], 130, 444, 22, Paper, -1, 220, 1.75f);
            Rounded(131, 463, 71, 26, 6, swatch[rank]);
            Label(rarity[rank], 166, 476, 16, Navy, 0, 65);
            Label("Lv." + (level + 1), 210, 476, 15, White, -1, 56);
            Label(!ArmorSlot(item) ? armNotes[CombatIndex(item)] : "防具  ・  " + slotNames[item], 395, 476, 14, Mist, 1, 124);
            Tile(34, 389, 440, 34, 34, 0x304968);
            Tile(CloseArt, 389, 440, 33, 33);
            Zone(CloseGear, 364, 416, 50, 48);
            string attribute = attack ? "攻撃力" : "最大HP";
            int current = attack ? Attack() : Health();
            if (!worn) current += stat - Bonus(save.weapon);
            Label("強化で  " + attribute + "  " + current + "  →  " + (current + 4 * multiplier), 131, 508, 15, Aqua, -1, 258);
            uiSlide += 0.28f * menuPad;
            Line(26, 536, 406, 536, 1, Rim);
            uiSlide += 0.28f * menuPad;
            Tile(22, 45, 567, 27, 27);
            BadgeText("" + price, 66, 567, 15, save.gold >= price ? Gold : Coral, -1, 64, 1.15f);
            Tile(TomeArt, 152, 567, 27, 27);
            BadgeText("×" + books, 173, 567, 15, save.books >= books ? Paper : Coral, -1, 40, 1.15f);
            string need = (!ArmorSlot(item) ? "同じ武器 N  " : "素材  ") + FreeCopies(item, gearCopy) + " / " + (1 << rank);
            if (donor >= 0 || donor == Primary) need = "同じ武器 " + rarity[rank] + " ×1";
            Label(rank == 7 ? "最高レアリティ" : need, 314, 567, 15, donor != Missing ? Aqua : Mist, 0, 182);
            uiSlide += 0.25f * menuPad;
            Button(Upgrade, "強化", 21, 587, 189, 60, CanEnhance(item, gearCopy) ? 0 : 2, 18);
            if (rank < 7) Button(Merge, "合成  →  " + rarity[rank + 1], 222, 587, 189, 60, donor != Missing ? 1 : 2, 17);
            else Label("LR", 316, 617, 21, Gold);
            uiSlide += 0.32f * menuPad;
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
