using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int RingPage = 17;
        private const int ChooseRings = 401, RingAt = 402, MakeRing = 411, WearRing = 412, TakeOff = 413;
        private const int Ingredient = 414, CancelSwap = 417, SwapAt = 418;
        private int ringChoice = 0, materialHint = 2;
        private bool replacingRing = false;
        private float smithAge = 2;
        private string[] jewelNames = new string[] { "蒼晶", "新緑", "鉱夫", "幻影", "雷光", "紅翼", "深淵", "白翼", "王冠" };
        private int[] jewelArt = new int[] { 1, 2, 3, 4, 6, 7, 9, 10, 11 };
        private int[] jewelAtk = new int[] { 12, 0, 0, 12, 5, 0, 12, 0, 10 };
        private int[] jewelHP = new int[] { 0, 120, 50, 0, 0, 80, 0, 200, 100 };
        private string[] jewelExtra = new string[] { "", "", "採掘速度 +12%", "結晶回収 +40", "会心率 +5%", "移動速度 +7%", "会心率 +2%", "", "" };
        // Two named ores and one specific vault material per recipe. Never spend a different core.
        private int[] materials = new int[] {
            0, 1, 15,   0, 2, 15,   1, 3, 15,
            4, 8, 16,   5, 6, 16,   7, 9, 17,
            13, 10, 18, 12, 11, 18, 14, 9, 19
        };
        private int[] quantities = new int[] {
            2, 5, 1,  2, 1, 1,  3, 1, 1,
            2, 2, 1,  2, 2, 1,  2, 1, 1,
            2, 2, 2,  2, 2, 2,  2, 2, 2
        };

        private bool Wearing(int i)
        {
            return (save.wornRings & (1 << i)) != 0;
        }

        private int BaseCrit()
        {
            return 5 + (Wearing(4) ? 5 : 0) + (Wearing(6) ? 2 : 0);
        }

        private int RingStat(bool attack)
        {
            int total = 0;
            for (int i = 0; i < 9; i++)
                if (Wearing(i)) total += attack ? jewelAtk[i] : jewelHP[i];
            return total;
        }

        private string RingEffect(int i)
        {
            string benefit = jewelAtk[i] > 0 ? "攻撃力 +" + jewelAtk[i] : "";
            if (jewelHP[i] > 0) benefit += (benefit.Length > 0 ? "   " : "") + "最大HP +" + jewelHP[i];
            return benefit + "   " + jewelExtra[i];
        }

        private bool CanMake(int i)
        {
            if ((save.ringBook & (1 << i)) != 0) return false;
            for (int k = i * 3; k < i * 3 + 3; k++)
                if (save.stock[materials[k]] < quantities[k]) return false;
            return true;
        }

        public int ReservedOre(int ore)
        {
            if (save.pinned <= 0) return 0;
            int start = (save.pinned - 1) * 3;
            for (int i = start; i < start + 3; i++)
                if (materials[i] == ore) return quantities[i];
            return 0;
        }

        private void OpenRings()
        {
            ringsFromHome = page == Home;
            page = RingPage;
            materialHint = 2;
            replacingRing = false;
            smithAge = 2;
            if (save.pinned > 0) { ringChoice = save.pinned - 1; return; }
            for (int i = 0; i < 9; i++)
                if (CanMake(i)) { ringChoice = i; break; }
        }

        private bool RingAction(int action)
        {
            if (replacingRing)
            {
                int old = action - SwapAt;
                if (old >= 0 && old < 9 && Wearing(old) && !Wearing(ringChoice) &&
                    (save.ringBook & (1 << ringChoice)) != 0)
                {
                    save.wornRings = (save.wornRings & ~(1 << old)) | (1 << ringChoice);
                    changed = true;
                    smithAge = 0;
                    Sound(15);
                    Tell(jewelNames[ringChoice] + "の指輪を装備しました");
                }
                replacingRing = false;
                hitCount = 0;
                return true;
            }
            if (action >= Ingredient && action < Ingredient + 3)
            {
                materialHint = action - Ingredient;
                toast = 0;
                return true;
            }
            if (action >= RingAt && action < RingAt + 9)
            {
                ringChoice = action - RingAt;
                materialHint = 2;
                toast = 0;
                smithAge = 2;
                hitCount = 0;
                return true;
            }
            if (action == PinRing && (save.ringBook & (1 << ringChoice)) == 0)
            {
                save.pinned = save.pinned == ringChoice + 1 ? 0 : ringChoice + 1;
                changed = true;
                Tell(save.pinned > 0 ? "素材に星印を付け、必要な数の売却を防ぎます" : "追跡を解除しました");
                return true;
            }
            if (action != MakeRing && action != WearRing && action != TakeOff) return false;
            int i = ringChoice, mask = 1 << i;
            bool full = save.RingCount(save.wornRings) >= 3;
            if (action == MakeRing)
            {
                if (!CanMake(i)) { Tell("必要な素材が足りません"); return true; }
                for (int k = i * 3; k < i * 3 + 3; k++) save.stock[materials[k]] -= quantities[k];
                save.ringBook |= mask;
                if (save.pinned == i + 1) save.pinned = 0;
                if (!full) save.wornRings |= mask;
                smithAge = 0;
                Sound(21);
                Tell(full ? "作製完了！  指輪を入れ替えられます" : "作製完了！  指輪を装備しました");
            }
            else
            {
                if ((save.ringBook & mask) == 0 || smithAge < 0.62f) return true;
                if (action == WearRing && full) { replacingRing = true; toast = 0; hitCount = 0; return true; }
                if (action == WearRing) save.wornRings |= mask;
                else save.wornRings &= ~mask;
                Sound(15);
                Tell(action == WearRing ? "指輪を装備しました" : "指輪を外しました");
            }
            changed = true;
            hitCount = 0;
            return true;
        }

        private void SwapPanel()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.84f);
            DismissOutside(CancelSwap, 23, 118, 386, 563);
            Panel(23, 118, 386, 563, Gold);
            NavKey(true, 373, 154);
            Label("外す指輪を選択", 216, 160, 23, Gold, 0, 241);
            Tile(RingArt + jewelArt[ringChoice], 85, 227, 73, 73);
            Label(jewelNames[ringChoice] + "の指輪を装備", 137, 208, 18, White, -1, 244);
            Label(RingEffect(ringChoice), 137, 241, 15, Aqua, -1, 244);
            int pos = 0;
            for (int i = 0; i < 9; i++)
            {
                if (!Wearing(i)) continue;
                float y = 318 + 99 * pos + 3 * PressDepth(SwapAt + i);
                pos++;
                Panel(44, y - 44, 344, 88, Rim, 0x183553);
                Tile(RingArt + jewelArt[i], 88, y, 66, 66);
                Label(jewelNames[i] + "の指輪", 134, y - 14, 17, White, -1);
                Label(RingEffect(i), 134, y + 15, 14, Mist, -1, 212);
                Tile(Chevron, 363, y, 19, 19);
                Zone(SwapAt + i, 44, y - 44, 344, 88);
            }
            Button(CancelSwap, "キャンセル", 107, 590, 218, 62, 2);
        }

        private void RingScreen()
        {
            Header("指輪工房");
            Label("指輪を選択", 23, 103, 18, White, -1);
            Label("所持 " + save.RingCount(save.ringBook) + "/9     装備 " + save.RingCount(save.wornRings) + "/3", 406, 103, 15, Gold, 1);
            for (int i = 0; i < 9; i++)
            {
                int tier = 1 + Mathf.FloorToInt(i / 3f);
                int tint = swatch[tier];
                bool current = i == ringChoice, owned = (save.ringBook & (1 << i)) != 0;
                float x = 85 + i % 3 * 131, y = 172 + (tier - 1) * 105 + 3 * PressDepth(RingAt + i);
                Rounded(x - 62, y - 49, 124, 98, 12, current ? Sun : tint, current ? 1 : 0.62f);
                float inset = current ? 4 : 2;
                Rounded(x - 62 + inset, y - 49 + inset, 124 - 2 * inset, 98 - 2 * inset, 10, current ? 0x492b25 : Navy);
                Tile(35, x, y - 9, 124, 90, current ? Gold : tint, current ? 0.86f : 0.54f);
                float pulse = current ? 1 - EaseOut(smithAge / 0.57f) : 0;
                float size = 59 + (current ? 4 : 0) + 11 * pulse;
                Tile(RingArt + jewelArt[i], x, y - 9, size, size);
                Label(rarity[tier], x - 53, y - 34, 12, tint, -1, 25);
                if (Wearing(i)) Tile(CheckArt, x + 43, y - 31, 24, 24);
                else if (owned) Label("所持", x + 42, y - 31, 12, Aqua);
                else if (save.pinned == i + 1) Tile(179, x + 42, y - 30, 26, 26);
                else if (CanMake(i)) Ping(x + 44, y - 31);
                Label(jewelNames[i] + "の指輪", x, y + 31, 15, current ? Sun : White);
                Zone(RingAt + i, x - 62, y - 49, 124, 98);
            }
            int id = ringChoice, hint = materials[id * 3 + materialHint];
            bool have = (save.ringBook & (1 << id)) != 0;
            Panel(19, 442, 394, 217, Rim, 0x10243e);
            Label(jewelNames[id] + "の指輪", 37, 467, 20, Gold, -1);
            if (!have)
            {
                bool tracking = save.pinned == id + 1;
                Rounded(173, 449, 108, 35, 11, tracking ? 0x755328 : 0x1b4e78);
                Tile(179, 194, 466, 27, 27);
                Label(tracking ? "追跡中" : "追跡", 240, 466, 15, tracking ? Sun : White);
                Zone(PinRing, 169, 443, 116, 46);
            }
            Label(Wearing(id) ? "装備中" : have ? "作製済み" : "所持 / 必要", 392, 467, 14, Mist, 1);
            Label(RingEffect(id), 37, 496, 16, Aqua, -1, 357);
            Line(37, 515, 392, 515, 1, Rim);
            if (!have)
            {
                for (int j = 0; j < 3; j++)
                {
                    int k = id * 3 + j;
                    int ore = materials[k], amount = save.stock[ore];
                    float x = 44 + j * 124;
                    if (materialHint == j) Rounded(x - 20, 520, 118, 53, 8, Rim, 0.74f);
                    Zone(Ingredient + j, x - 20, 520, 118, 53);
                    OreIcon(ore, x, 549, 34);
                    Label(oreNames[ore], x + 20, 539, 13, White, -1, 82);
                    Label("" + amount + " / " + quantities[k], x + 20, 560, 16, amount >= quantities[k] ? Aqua : Coral, -1, 79);
                }
                Label(oreNames[hint] + "の入手先", 38, 599, 13, Mist, -1, 173);
                string source = hint < 2 ? "すべての洞窟" : hint < 15 ? "地下" + (hint - 1) + "階の洞窟など" : "地下" + ((hint - 14) * 5) + "階の宝窟など";
                Label(source, 38, 623, 15, Gold, -1, 168);
                Button(MakeRing, "作製する", 222, 580, 174, 62, CanMake(id) ? 0 : 2);
            }
            else
            {
                Tile(RingArt + jewelArt[id], 95, 582, 96, 96);
                StarBurst(95, 582, smithAge, Gold);
                Label("同時に3個まで装備できます", 281, 549, 15, Mist, 0, 223);
                Button(Wearing(id) ? TakeOff : WearRing, Wearing(id) ? "外す" : save.RingCount(save.wornRings) >= 3 ? "入れ替える" : "装備する", 178, 576, 215, 60, Wearing(id) ? 2 : 0);
            }
            if (toast <= 0) Label(have ? "チェックは装備中の指輪" : "素材をタップして入手先を確認", 216, 686, 14, Mist);
        }
    }
}
