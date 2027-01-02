using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void LodgeLink(int action, float x, float w, int art, string name, bool residence)
        {
            float y = 714 + 3 * PressDepth(action);
            Panel(x, y, w, 78, residence ? Gold : 0x78eefe, residence ? 0x672e7b : 0x243e80, 10);
            Rect(x + 5, y + 5, w - 10, 33, residence ? 0x82369b : 0x3158aa);
            if (residence) Tile(art, x + 36, y + 29, 65, 93);
            else Tile(art, x + 37, y + 36, 55, 55);
            Pop(name, x + 67 + (w - 77) / 2, y + 37, 18, Paper, w - 77, 1.6f);
            Zone(action, x, 711, w, 85);
        }

        private float RoomTop()
        {
            return roomView ? 312 : 217 - menuPad * 0.27f;
        }

        private float SpotX(int pos)
        {
            if (pos < 36) return 216 + 32 * (pos % 6 - Mathf.FloorToInt(pos / 6f));
            return 216 + (pos < 42 ? -1 : 1) * (pos % 6 * 32 + 16);
        }

        private float SpotY(int pos)
        {
            if (pos < 36) return RoomTop() + 16 * (pos % 6 + Mathf.FloorToInt(pos / 6f) + 1);
            return RoomTop() + 16 * (pos % 6) + 8;
        }

        private float IconRise(int kind)
        {
            if (kind >= 25) return 13;
            if (kind == 3 || kind == 4 || kind == 5 || kind == 8) return 15;
            if (kind == 6 || kind == 7) return 12;
            if (kind == 2 || kind == 9) return 8;
            return 6;
        }

        // The stamp anchor is the contact point at (25,62). A mirrored wall
        // shares the same seam as the unmirrored wall, even on tall displays.
        private void Stamp(int kind, float x, float y, float zoom = 2, bool flip = false, float opacity = 1)
        {
            Tile(720 + kind, x, y - zoom * 26, (flip ? -50 : 50) * zoom, 72 * zoom, Paper, opacity);
        }

        private void RoomSky()
        {
            float horizon = RoomTop() + 23;
            Rect(0, -menuPad, 432, 820 + menuPad * 2, 0x131031);
            Rect(0, horizon - 144, 432, 268, 0x241953);
            Rect(0, horizon - 97, 432, 180, 0x392671);
            Rect(0, horizon - 53, 432, 76, 0x533379);
            Rect(0, horizon - 22, 432, 62, 0x734583);
            if (roomView)
                for (int star = 0; star < 6; star++)
                    Tile(757, 32 + star * 82, 203 + star % 2 * 29, 92, 157, Paper, 0.72f);
            for (int s = 0; s < 6; s++)
                Tile(757, 40 + s * 82, 119 - 0.53f * menuPad + s % 2 * 29, 92, 157, Paper, 0.74f);
            Tile(35, 351, horizon - 101, 160, 154, 0xffc17f, 0.42f);
            Tile(751, 351, horizon - 101, 69, 99);
            float drift = save.simpleArt ? 0 : 7 * Mathf.Sin(time * 0.2f);
            Tile(754, 320 + drift, horizon - 90, 117, 96, Paper, 0.82f);
            Tile(754, 57 - drift, horizon - 88, 147, 105, Paper, 0.58f);
            for (int i = 0; i < 6; i++)
                Tile(752, 15 + i * 82, horizon + 31 + i % 3 * 20, 134, 224, Paper, 0.85f);
            Rect(0, horizon + 50, 432, 62, 0x36235b);
            for (int j = 0; j < 5; j++) Tile(753, 47 + j * 94, horizon + 8, 101, 208, Paper);
            Rect(0, horizon + 106, 432, 108, 0x201637);
            for (int k = 0; k < 14; k++)
            {
                float t = save.simpleArt ? 0 : time * 0.76f + k;
                float px1 = 7 + (k * 223) % 413;
                float py1 = 93 - menuPad * 0.65f + k * 41 % 135;
                Tile(37, px1, py1, 9, 10, 0xffe9a0, 0.65f + 0.29f * Mathf.Sin(t));
            }
        }

        private int SeenItem(int pos)
        {
            if (!save.hasLodge) return PlanDecor(pos);
            if (decor >= 0 && !FinishRecipe(decor))
            {
                if (pos == atSpot && CanPlace(pos)) return PlacedValue();
                if (pos == fromSpot && CanPlace(atSpot)) return 0;
            }
            return save.furnishings[pos];
        }

        private int SeenFinish(int pos)
        {
            if (!save.hasLodge) return PlanFinish(pos);
            return Covers(pos) ? decor % 5 : save.finishes[pos];
        }

        private void SparkAt(float x, float y, int kind)
        {
            float flicker = save.reduceFlash || save.simpleArt ? 0 : 0.09f * Mathf.Sin(time * 4 + x);
            int shade = kind == 8 ? 0xd465ff : kind == 7 ? 0x39efff : 0xff9a35;
            Tile(35, x, y, 107, 92, shade, 0.47f + flicker);
            if (save.simpleArt || save.reduceFlash) return;
            for (int j = 0; j < 3; j++)
            {
                float t = (time * 0.57f + j * 0.33f + x * 0.011f) % 1;
                Tile(37, x + Mathf.Sin(j * 10 + t * 6) * 10, y - t * 33, 7, 7, shade, 1 - t);
            }
        }

        private void RoomWall(int pos)
        {
            bool left = pos < 42;
            float x = SpotX(pos) + (left ? 16 : -16), y = SpotY(pos) - 8;
            Stamp(20 + SeenFinish(pos), x, y, 2, left);
            int item = SeenItem(pos);
            if (item > 0) Stamp(item - 1, x, y, 2, left);
            if (pos % 6 == 0 || pos % 6 == 5) Stamp(36, x, y, 2, left);
            if (item == 11) Tile(35, SpotX(pos), y - 47, 75, 99, 0xffc86c, 0.24f);
            if (WallRecipe(decor) && !paintAll && pos == atSpot) Stamp(28, x, y, 2, left, CanPlace(pos) ? 1 : 0.5f);
        }

        private void RoomArt()
        {
            float y = RoomTop();
            Tile(35, 216, y + 143, 490, 191, 0x7c3fe3, 0.55f);
            for (int s = -1; s <= 1; s += 2)
            {
                Tile(755, 216 + s * 139, y + 162, s * 70, 101, Paper, 0.85f);
                for (int j = 0; j < 6; j++)
                    Tile(745, 216 + s * (192 - j * 32), y + 88 + j * 16, -s * 100, 144);
            }
            // Drop a solid diamond under the seams for fractional phone pixel ratios.
            for (int i = 0; i < 6; i++)
            {
                float d = 16 * i;
                Line(216 - d * 2, y + d + 16, 378 - d * 2, y + d + 97, 32, 0x43263e);
            }
            for (int pos = 0; pos < 36; pos++)
            {
                Stamp(15 + SeenFinish(pos), SpotX(pos), SpotY(pos));
                if (decor >= 0 && !WallRecipe(decor) && !paintAll)
                {
                    bool here = pos == atSpot;
                    if (here || CanPlace(pos))
                        Stamp(here && !CanPlace(pos) ? 38 : 27, SpotX(pos), SpotY(pos), 2, false, here ? 1 : 0.32f);
                }
            }
            for (int w = 36; w < 48; w++) RoomWall(w);
            Stamp(26, 216, y);
            Stamp(26, 24, y + 96);
            Stamp(26, 408, y + 96);
            // Both axes increase towards the viewer. Draw the far diagonals first.
            for (int depth = 0; depth <= 10; depth++)
                for (int u = Mathf.Max(0, depth - 5); u <= Mathf.Min(5, depth); u++)
                {
                    int p = u + 6 * (depth - u);
                    int entry = SeenItem(p);
                    if (entry == 0) continue;
                    int kind = (entry & 15) - 1;
                    float cx = SpotX(p), cy = SpotY(p);
                    Tile(34, cx, cy + 2, 54, 22, 0x230a22, 0.58f);
                    if (kind == 4 || kind == 5 || kind == 7 || kind == 8)
                        SparkAt(cx, cy - (kind == 5 ? 43 : 24), kind);
                    float bob = !save.simpleArt && p == litSpot && time - decoratedAt < 0.3f ?
                        5 * Mathf.Sin((time - decoratedAt) * 10.47f) : 0;
                    if (kind >= 10)
                    {
                        Tile(35, cx, cy - 28, 95, 89, Gold, 0.55f);
                        Tile(780 + kind - 10, cx, cy - 26 - bob, (entry & 16) != 0 ? -64 : 64, 64);
                    }
                    else Stamp(kind, cx, cy - bob, 2, (entry & 16) != 0, p == atSpot && decor < 10 ? 0.91f : 1);
                }
            if (decor >= 0 && atSpot >= 0 && !paintAll)
            {
                float markerY = SpotY(atSpot) - (WallRecipe(decor) ? 119 : (decor < 10 || decor >= 25) ? IconRise(decor) * 4 + 23 : 20);
                if (!save.simpleArt) markerY += 3 * Mathf.Sin(time * 4);
                Tile(759, SpotX(atSpot), markerY, 76, 109);
            }
            if (litSpot >= 0 && time - decoratedAt < 0.52f && !save.simpleArt && !save.reduceFlash)
                StarBurst(SpotX(litSpot), SpotY(litSpot) - (litSpot >= 36 ? 60 : 19), time - decoratedAt, Gold);
        }

        private void DecorIcon(int kind, float x, float y)
        {
            if (kind >= 25) Tile(780 + kind - 25, x, y, 64, 64, Paper, HasPrize(kind - 25) ? 1 : 0.43f);
            else if (kind >= 20) Stamp(kind, x - 9, y + 30, 1.2f);
            else if (kind >= 15) Stamp(kind, x, y, 1.94f);
            else if (kind >= 10) Stamp(kind, x - 12, y + 40, 1.6f);
            else
            {
                float z = kind <= 2 || kind == 9 ? 1.86f : 1.48f;
                Stamp(kind, x, y + IconRise(kind) * z, z);
            }
        }

        private void CostStrip(int ore, int amount, float x, float y)
        {
            int count = FreeStone(ore);
            OreIcon(ore, x + 26, y, 47);
            Label(oreNames[ore], x + 54, y - 12, 14, Lavender, -1, 118);
            BadgeText(count + " / " + amount, x + 54, y + 11, 18, count >= amount ? Aqua : 0xff9b88, -1, 116, 1.15f);
        }

        private void RoomOption(int action, float x, float y, float w, string caption, bool on)
        {
            float v = y + PressDepth(action) * 3;
            Panel(x, v, w, 46, on ? 0xeb9fff : 0x625789, on ? 0x7337aa : 0x2c254d, 8);
            if (on) Rect(x + 12, v + 41, w - 24, 3, 0xf8d385);
            Relief(caption, x + w / 2, v + 22, 16, on ? Paper : Lavender, w - 10);
            Zone(action, x, y - 3, w, 54);
        }

        private void Foundation()
        {
            float m = menuPad;
            if (toast <= 0) Relief("内装を選ぼう", 216, 465, 19, Gold, 348);
            for (int i = 0; i < 3; i++)
                RoomOption(LodgePlan + i, 17 + 134 * i, 498 + m * 0.07f, 129, roomPlans[i], roomPlan == i);
            Label("家具付きです。内装は後から変えられます", 216, 570 + m * 0.28f, 15, Lavender, 0, 396);
            float y = 596 + m * 0.52f;
            Panel(19, y, 394, 108, 0x74619d, 0x282247);
            Rect(22, y + 3, 388, 30, 0x483367);
            Relief(save.pinned > 0 ? "使える鉱石  /  必要数" : "所持数  /  必要数", 216, y + 18, 15, 0xffdc9e, 365);
            CostStrip(0, 2, 35, y + 70);
            CostStrip(1, 1, 231, y + 70);
            Rect(215, y + 41, 2, 57, 0x625789);
            Button(LodgeApply, "家を建てる", 54, 728 + m * 0.84f, 324, 66, CanBuildLodge() ? 0 : 2, 21);
        }

        private void Workbench()
        {
            float m = menuPad;
            string hint = decor < 0 ? "下の一覧か部屋の家具をタップ" :
                !paintAll && !CanPlace(atSpot) ? "空いている場所を選ぼう" :
                paintAll ? "部屋全体に使う" : WallRecipe(decor) ? "壁の好きな場所をタップ" : "置きたい場所をタップ";
            if (toast <= 0) Relief(hint, 216, 465, 15.5f, !paintAll && decor >= 0 && !CanPlace(atSpot) ? Coral : 0xffdf9b, 391);
            int groups = OpenRegions() > 0 ? 6 : 5;
            float step = 410f / groups;
            for (int j = 0; j < groups; j++)
                RoomOption(LodgeGroup + j, 13 + step * j, 493 + 0.08f * m, step - 4, roomGroups[j], roomGroup == j);
            for (int i = 0; i < 5; i++)
            {
                float x = 13 + i * 82;
                int kind = roomGroup * 5 + i;
                bool selectedIcon = kind == decor;
                float cardY = 553 + m * 0.19f, h = 95 + m * 0.14f;
                Panel(x, cardY, 78, h, selectedIcon ? Gold : 0x62568d, selectedIcon ? 0x713968 : 0x332b57, 7);
                Rect(x + 3, cardY + h - 28, 72, 25, selectedIcon ? 0x542641 : 0x221a3d);
                DecorIcon(kind, x + 39, cardY + (h - 27) / 2 + 2 * PressDepth(LodgePick + kind));
                Relief(DecorName(kind), x + 39, cardY + h - 16, 13, selectedIcon ? Gold : Paper, 72);
                if (kind >= 25)
                {
                    if (!HasPrize(i))
                    {
                        Tile(LockArt, x + 39, cardY + 34, 35, 35);
                        Zone(PrizeHint + i, x, cardY, 78, h);
                    }
                    else
                    {
                        if (PrizeSpot(kind) >= 0) Tile(CheckArt, x + 64, cardY + 13, 22, 22);
                        Zone(LodgePick + kind, x, cardY, 78, h);
                    }
                    continue;
                }
                int count = save.cupboard[kind];
                if (count > 0 && kind >= 15) Tile(CheckArt, x + 64, cardY + 13, 22, 22);
                else if (count > 0)
                {
                    Rounded(x + 43, cardY + 3, 32, 19, 5, 0x112334);
                    Pop("×" + count, x + 59, cardY + 12, 13, Aqua, 29, 1);
                }
                else OreIcon(decorOre[kind], x + 64, cardY + 14, 24);
                Zone(LodgePick + kind, x, cardY, 78, h);
            }
            float info = 691 + m * 0.57f, by = 735 + m * 0.85f;
            Panel(14, info - 30, 404, 61, 0x5c4b77, 0x201a39, 8);
            if (decor < 0)
            {
                Label(roomGroup == 5 ? "遺跡の討伐で3種、完全制覇で残り2種" : "家具をドラッグして移動できます", 216, info, 15, Lavender, 0, 384);
                Button(LodgeClear, "すべてしまう", 16, by, 177, 64, 2, 17);
                Button(LodgeView, "部屋を見る", 204, by, 211, 64, 1, 18);
                return;
            }
            Relief(DecorName(decor), 110, info, 18, Paper, 166);
            Rect(197, info - 19, 2, 38, 0x574975);
            if (NeedsOre()) CostStrip(decorOre[decor], decorCost[decor], 216, info);
            else Label(FinishRecipe(decor) ? "作成済み" : fromSpot < 0 ? "収納から出す" : "移動中", 306, info, 15, Aqua, 0, 193);
            if (FinishRecipe(decor))
            {
                RoomOption(LodgeCell, 14, by + 7, 87, "1マス", !paintAll);
                RoomOption(LodgeAll, 105, by + 7, 87, "全体", paintAll);
            }
            else
            {
                bool turn = decor < 10 || decor >= 25;
                Button(fromSpot >= 0 ? LodgeStore : LodgeUndo, fromSpot >= 0 ? "しまう" : "やめる", 14, by, turn ? 88 : 180, 64, 2, 16);
                if (turn) Button(LodgeTurn, "反転", 108, by, 86, 64, 1, 16);
            }
            string label = NeedsOre() ? (FinishRecipe(decor) ? "作って使う" : "作って置く") : FinishRecipe(decor) ? "決定" : "ここに置く";
            Button(LodgeApply, label, 203, by, 214, 64, CanApply() ? 0 : 2, 18);
        }

        private void RoomConfirmation()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + menuPad * 2, 0x09051e, 0.81f);
            DismissOutside(LodgeNo, 28, 239, 376, 331);
            Panel(28, 239, 376, 331, 0xe4a0ff, 0x302754, 12);
            NavKey(true, 372, 271);
            Relief(roomPrompt == 1 ? "家を建てる" : roomPrompt == 3 ? "すべてしまう" : DecorName(decor), 210, 285, 21, Paper, 256);
            if (roomPrompt == 1)
            {
                Tile(749, 216, 356, 106, 153);
                Label("銅鉱石 ×2   鉄鉱石 ×1", 216, 449, 18, Gold, 0, 338);
            }
            else if (roomPrompt == 2)
            {
                DecorIcon(decor, 216, 353);
                OreIcon(decorOre[decor], 130, 417, 39);
                Label(oreNames[decorOre[decor]] + " ×" + decorCost[decor], 157, 417, 18, Gold, -1, 205);
                Label(FinishRecipe(decor) ? "一度作ると何度でも使えます" : "鉱石を使って作ります", 216, 457, 15, Lavender, 0, 341);
            }
            else
            {
                Tile(PackArt, 216, 371, 87, 87);
                Label("床と壁を残して、家具と壁飾りを収納します", 216, 454, 15, Lavender, 0, 340);
            }
            Button(LodgeNo, "やめる", 47, 486, 150, 61, 2, 17);
            Button(LodgeYes, roomPrompt == 1 ? "建設" : roomPrompt == 2 ? "作る" : "しまう", 211, 486, 174, 61, 0, 18);
        }

        private void LodgeScreen()
        {
            RoomSky();
            RoomArt();
            if (roomView)
            {
                Button(LodgeUndo, "模様替え", 120, 721 + menuPad * 0.85f, 192, 62, 1, 17);
                DismissOutside(LodgeUndo, 0, 0, 0, 0);
                return;
            }
            uiSlide = -menuPad;
            Header("マイホーム");
            uiSlide = 0;
            Rect(0, 487, 432, 333 + menuPad, 0x16112b);
            Rect(0, 485, 432, 2, 0x705288);
            if (!save.hasLodge) Foundation();
            else
            {
                Zone(TouchLodge, 15, RoomTop() - 122, 402, 321);
                Workbench();
            }
            if (roomPrompt != 0) RoomConfirmation();
        }
    }
}
