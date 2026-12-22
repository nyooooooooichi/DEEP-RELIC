using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int ViewWeapon = 320, CloseFind = 321, InspectFind = 322, SmithSlot = 330;
        private int smithItem = -1, lastRecipe = -1;
        private float smithAge = 1, recipeAge = 1;
        private bool fromChest = false;

        private void InspectBase(int item)
        {
            page = Gear;
            gearFilter = gearPage = 0;
            ShowRack();
            GearAction(Slot + item);
        }

        private void OpenSmithy()
        {
            if (page != Gear && page != Collection) selected = save.weapon;
            smithItem = lastRecipe = -1;
            page = Workshop;
        }

        // The inventory is credited once by Forge/OpenChest before any reveal starts.
        private void ShowFind(int item, bool chest)
        {
            smithItem = item;
            lastRecipe = -1;
            fromChest = chest;
            smithAge = toast = 0;
            hitCount = 0;
        }

        private void SmithAction(int action)
        {
            if (smithItem >= 0)
            {
                if (action == CloseFind || action == InspectFind)
                {
                    int item = smithItem;
                    smithItem = -1;
                    hitCount = 0;
                    if (action == InspectFind) InspectBase(item);
                }
                return;
            }
            if (action >= SmithSlot && action < SmithSlot + 8)
            {
                selected = action - SmithSlot;
                recipeAge = toast = 0;
                return;
            }
            if (action == OpenChest)
            {
                if (save.keys <= 0) { Tell("階を突破してカギを集めよう"); return; }
                save.keys--;
                int item = Roll(8);
                save.copies[item]++;
                changed = true;
                Sound(22);
                ShowFind(item, true);
                return;
            }
            if (action < Craft || action >= Craft + 3) return;
            int recipe = action - Craft;
            int previous = save.copies[selected];
            int oldBooks = save.books, oldRings = save.rings;
            Forge(recipe);
            if (recipe == 1 && save.copies[selected] > previous) ShowFind(selected, false);
            if (oldBooks != save.books || oldRings != save.rings)
            {
                lastRecipe = recipe;
                smithAge = 0;
            }
        }

        private void SmithPlate(float y, float h, int icon, int tint, int recipe)
        {
            Rounded(16, y + 3, 400, h, 14, Outline);
            Rounded(16, y, 400, h, 14, tint);
            Rounded(19, y + 3, 394, h - 6, 12, recipe == 3 ? 0x452538 : 0x132d48);
            Rounded(21, y + 5, 390, 44, 10, tint, 0.09f);
            float cy = y + 48;
            float pulse = recipe == lastRecipe ? 1 - EaseOut(smithAge / 0.65f) :
                recipe == 1 ? 1 - EaseOut(recipeAge / 0.48f) : 0;
            Tile(35, 68, cy, 116, 103, tint, 0.72f);
            float size = 76 + 13 * pulse;
            Tile(icon, 68, cy, size, size, 0xffffff, 1, -0.18f * pulse);
            if (recipe == lastRecipe) StarBurst(68, cy, smithAge, tint);
        }

        private void Ingredient(int icon, int have, int need, float x, float y)
        {
            Tile(icon, x, y, 26, 26, icon == 11 ? 0xff9558 : 0xffffff);
            Label("" + have + "/" + need, x + 17, y, 14, have >= need ? Aqua : Coral, -1, 49);
        }

        private void Smith()
        {
            Header("鍛冶");
            Rounded(307, 16, 109, 47, 14, 0x195069);
            Tile(10, 329, 39, 34, 34);
            Label("鉱石図鑑", 377, 39, 14, White);
            Zone(Catalog, 303, 13, 116, 53);

            int iron = save.stock[1], copper = save.stock[0], cores = CoreCount();
            Currency(56, iron, 22, 104, 117);
            Currency(11, copper, 157, 104, 117);
            Currency(58, cores, 291, 104, 117);
            Tile(11, 170, 104, 33, 33, 0xff9558);
            Label("鉄鉱石", 81, 132, 13, Mist);
            Label("銅鉱石", 216, 132, 13, Mist);
            Label("専用素材", 350, 132, 13, Mist);

            SmithPlate(154, 97, 30, 0x659fda, 0);
            Label("強化本  ×3", 115, 184, 19, White, -1);
            Ingredient(11, copper, 2, 129, 219);
            Label("銅鉱石", 233, 219, 14, Mist);
            Button(Craft, "作る", 289, 175, 113, 56, copper >= 2 ? 1 : 2, 17);

            SmithPlate(262, 165, icons[selected], Sun, 1);
            Label(parts[selected], 115, 286, 20, Gold, -1, 166);
            Label(selected < 3 ? "武器  N  Lv.1" : "防具の合成素材", 115, 313, 14, White, -1);
            Ingredient(56, iron, 3, 129, 340);
            Label("鉄鉱石", 233, 340, 14, Mist);
            Button(Craft + 1, "作る", 289, 279, 113, 56, iron >= 3 ? 0 : 2, 17);
            for (int i = 0; i < 8; i++)
            {
                float x = 48 + 48 * i, y = 387 + 3 * PressDepth(SmithSlot + i);
                bool on = selected == i;
                Rounded(x - 22, y - 25, 44, 54, 7, on ? Sun : Rim);
                Rounded(x - 20, y - 23, 40, 50, 6, on ? 0x874a15 : Navy);
                Tile(icons[i], x, y - 6, 36, 36);
                Label(slotNames[i], x, y + 17, 13, on ? Sun : White);
                Zone(SmithSlot + i, x - 23.5f, 355, 47, 68);
            }

            bool full = save.rings >= 3;
            bool enough = iron >= 5 && copper >= 2 && cores > 0;
            SmithPlate(439, 103, 31, 0xbd93ff, 2);
            Label(rings[Mathf.Min(2, save.rings)], 113, 462, 18, White, -1, 157);
            Label(full ? "作製済み  3/3" : "攻撃力 +12   " + save.rings + "/3", 113, 489, 14, Gold, -1);
            if (!full)
            {
                Ingredient(56, iron, 5, 127, 518);
                Ingredient(11, copper, 2, 216, 518);
                Ingredient(58, cores, 1, 305, 518);
                Button(Craft + 2, "作る", 289, 451, 113, 54, enough ? 1 : 2, 17);
            }
            else Label("完成", 344, 488, 20, Gold);

            SmithPlate(554, 105, 15, 0xffa84d, 3);
            Label("装備の宝箱", 115, 582, 19, Gold, -1);
            Ingredient(23, save.keys, 1, 129, 616);
            Label("カギ", 229, 616, 14, White);
            Label("武器か防具素材を1つ", 115, 641, 13, Mist, -1);
            Button(OpenChest, "開く", 289, 577, 113, 56, save.keys > 0 ? 0 : 2, 17);
            if (toast <= 0) GlowText("所持数 / 必要数", 216, 685, 14, Mist);
        }

        private void FindPanel()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.85f);
            DismissOutside(CloseFind, 28, 149, 376, 504);
            int item = smithItem;
            bool weapon = item < 3;
            int rank = save.ranks[item];
            bool fusion = MergeSource(item, Primary) != Missing;
            float t = EaseOut((smithAge - 0.16f) / 0.54f);
            float radius = 60 + t * 73 + 18 * Mathf.Sin(t * Mathf.PI);
            Panel(28, 149, 376, 504, 0xffbd56, 0x112342, 21);
            Tile(35, 216, 323, 373, 342, Gold, 0.57f);
            for (int i = 0; i < 12; i++)
            {
                float a = i * Mathf.PI / 6 + time * 0.24f;
                Tile(32, 216 + 101 * Mathf.Cos(a), 321 + 101 * Mathf.Sin(a), 78, 6, Gold, 0.19f * t, a);
            }
            if (t < 1) Tile(fromChest ? 15 : 21, 216, 323, 131, 131, 0xffffff, 1 - t, 0.18f * Mathf.Sin(smithAge * 30));
            StarBurst(216, 320, smithAge - 0.15f, Sun);
            RewardRays(216, 320, smithAge - 0.12f);
            Tile(icons[item], 216, 319, radius, radius, 0xffffff, t, -0.5f * (1 - t));
            Pop(fromChest ? "宝箱を開いた！" : "作製完了！", 216, 201, 28, Sun, 323, 2);
            Label(parts[item] + "  ×1", 216, 422, 23, White, 0, 335, t);
            Label(weapon ? "武器  N  Lv.1" : "防具の合成素材", 216, 458, 16, Mist, 0, 326, t);
            if (fusion) Label("合成  " + rarity[rank] + " → " + rarity[rank + 1], 216, 513, 19, Aqua, 0, 323, t);
            else Label(rank == 7 ? "最高レアリティ" : "合成素材   " + save.copies[item] + " / " + (1 << rank), 216, 513, 17, Gold, 0, 310, t);
            // Prevent the tap that opened the chest from skipping its reveal on a double tap.
            float opacity = uiAlpha;
            uiAlpha *= EaseOut((smithAge - 0.21f) / 0.35f);
            Button(CloseFind, "鍛冶に戻る", 43, 562, 160, 62, 2, 16);
            Button(InspectFind, fusion ? "合成先を見る" : "装備詳細へ", 212, 562, 176, 62, 0, 17);
            if (smithAge < 0.38f) hitCount = 0;
            uiAlpha = opacity;
        }
    }
}
