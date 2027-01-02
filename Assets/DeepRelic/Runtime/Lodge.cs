using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Journal
    {
        // 36 floor cells then two runs of six wall panels. Furnishings are
        // one-based recipe IDs. Bit 4 mirrors floor items, keeping all journal
        // values non-negative for both local saves and the cloud vault.
        public bool hasLodge = false;
        public int[] furnishings = new int[48], finishes = new int[48];
        // Loose furniture and wall hangings (0–14), reusable finishes (15–24).
        public int[] cupboard = new int[25];

        public void InitLodge()
        {
            if (furnishings == null || furnishings.Length != 48) furnishings = new int[48];
            if (finishes == null || finishes.Length != 48) finishes = new int[48];
            if (cupboard == null || cupboard.Length != 25) cupboard = new int[25];
            for (int k = 0; k < 25; k++)
                cupboard[k] = hasLodge ? Mathf.Clamp(cupboard[k], 0, k < 15 ? 48 : 1) : 0;
            if (hasLodge) { cupboard[15] = 1; cupboard[20] = 1; }
            int displayed = 0;
            for (int i = 0; i < 48; i++)
            {
                int item = furnishings[i];
                bool floorItem = (item >= 0 && item <= 10) || (item >= 17 && item <= 26);
                // IDs 11–15 on the floor display one earned trophy each.
                // The same IDs on a wall remain ordinary wall hangings.
                int prize = (item & 15) - 11;
                if (hasLodge && i < 36 && item <= 31 && item >= 11 && prize >= 0 && OwnsPrize(prize) && (displayed & (1 << prize)) == 0)
                {
                    floorItem = true;
                    displayed |= 1 << prize;
                }
                if (!hasLodge || (i < 36 ? !floorItem : item < 11 || item > 15)) furnishings[i] = 0;
                int skin = finishes[i];
                if (!hasLodge || skin < 0 || skin > 4 || cupboard[(i < 36 ? 15 : 20) + skin] == 0) finishes[i] = 0;
            }
        }
    }

    public sealed partial class Expedition
    {
        public const int Lodge = 28;
        private const int EnterLodge = 900, LeaveLodge = 901, TouchLodge = 902, LodgeUndo = 903,
            LodgeTurn = 904, LodgeStore = 905, LodgeApply = 906, LodgeYes = 907, LodgeNo = 908,
            LodgeClear = 909, LodgeView = 910, LodgeAll = 911, LodgeCell = 912,
            LodgePlan = 915, LodgeGroup = 920, LodgePick = 930, PrizeHint = 960;
        private string[] roomPlans = new string[] { "山小屋", "青の城", "森の家" };
        private string[] roomGroups = new string[] { "家具", "小物", "壁飾り", "床", "壁", "記念品" };
        private string[] recipeNames = new string[] {
            "ベッド", "テーブル", "イス", "本棚", "暖炉",
            "ランプ", "植木鉢", "水槽", "結晶灯", "宝箱",
            "星の窓", "花かご", "赤い旗", "時計", "月の絵",
            "板の間", "石の床", "大理石", "じゅうたん", "ヒスイの床",
            "木の壁", "石の壁", "赤レンガ", "緑の壁", "星の壁" };
        private int[] decorOre = new int[] { 0,0,1,2,1, 0,0,6,8,3, 2,7,5,1,4, 0,1,2,5,7, 0,1,0,7,12 };
        private int[] decorCost = new int[] { 2,1,1,2,3, 1,1,1,1,1, 1,1,1,2,1, 1,2,3,1,1, 1,2,3,1,1 };
        private int roomPlan = 0, roomGroup = 0, decor = -1, fromSpot = -1, atSpot = -1;
        private bool offCatalog = false, mirrored = false, paintAll = false, roomView = false, roomDragging = false;
        private int roomPrompt = 0;
        private float decoratedAt = -5;
        private int litSpot = -1;

        private int RoomBack()
        {
            if (roomPhoto) return ShowRoomUI;
            if (roomPrompt != 0) return LodgeNo;
            return decor >= 0 || roomView ? LodgeUndo : LeaveLodge;
        }

        private void ClearDraft()
        {
            decor = fromSpot = atSpot = -1;
            roomPhoto = mirrored = paintAll = roomView = roomDragging = false;
            roomPrompt = 0;
            toast = 0;
        }

        // A plan is a read-only sample until the player confirms construction.
        private int PlanDecor(int pos)
        {
            if (pos == 36 + 1 || pos == 42 + 1) return 11;
            if (pos == 36 + 4) return 13;
            if (pos == 42 + 4) return 15;
            if (pos == 6) return 1;
            if (pos == 18) return 16 + 6;
            if (pos == 4) return 16 + 7;
            if (pos == 15) return 2;
            if (pos == 21) return 16 + 3;
            return 0;
        }

        private int PlanFinish(int pos)
        {
            if (pos >= 36) return roomPlan == 2 ? 3 : roomPlan;
            if (pos == 14 || pos == 15 || pos == 20 || pos == 21) return 3;
            return roomPlan == 2 ? 0 : roomPlan;
        }

        private int FreeStone(int ore)
        {
            return Mathf.Max(0, save.stock[ore] - ReservedOre(ore));
        }

        private bool CanBuildLodge()
        {
            return !save.hasLodge && FreeStone(0) >= 2 && FreeStone(1) >= 1;
        }

        private void BuildLodge()
        {
            if (!CanBuildLodge()) return;
            save.stock[0] -= 2;
            save.stock[1]--;
            save.hasLodge = true;
            save.cupboard[15] = save.cupboard[20] = 1;
            for (int i = 0; i < 48; i++)
            {
                save.furnishings[i] = PlanDecor(i);
                save.finishes[i] = PlanFinish(i);
                save.cupboard[(i < 36 ? 15 : 20) + save.finishes[i]] = 1;
            }
            changed = true;
            ClearDraft();
            Sound(5);
            Tell("マイホームが完成！");
        }

        private int DecorId(int pos)
        {
            int id = (save.furnishings[pos] & 15) - 1;
            return pos < 36 && id >= 10 ? id + 15 : id;
        }

        private bool FinishRecipe(int kind)
        {
            return kind >= 15 && kind < 25;
        }

        private int PrizeSpot(int kind)
        {
            for (int i = 0; i < 36; i++) if (DecorId(i) == kind) return i;
            return -1;
        }

        private string DecorName(int kind)
        {
            return kind >= 25 ? prizeNames[kind - 25] : recipeNames[kind];
        }

        private bool WallRecipe(int kind)
        {
            return (kind >= 10 && kind < 15) || (kind >= 20 && kind < 25);
        }

        private bool CanPlace(int pos)
        {
            if (decor < 0 || pos < 0 || pos >= 48 || WallRecipe(decor) != (pos >= 36)) return false;
            return FinishRecipe(decor) || pos == fromSpot || save.furnishings[pos] == 0;
        }

        private int FirstSpot()
        {
            int a = WallRecipe(decor) ? 36 : 0;
            int count = WallRecipe(decor) ? 12 : 36;
            for (int j = 0; j < count; j++)
            {
                int pos = a + (j + (a == 36 ? 2 : 14)) % count;
                if (CanPlace(pos)) return pos;
            }
            return -1;
        }

        private bool NeedsOre()
        {
            return decor >= 0 && decor < 25 && fromSpot < 0 && save.cupboard[decor] == 0;
        }

        private int PlacedValue()
        {
            return (decor >= 25 ? decor - 14 : decor + 1) + (mirrored ? 16 : 0);
        }

        private bool Covers(int pos)
        {
            return FinishRecipe(decor) && WallRecipe(decor) == (pos >= 36) && (paintAll || pos == atSpot);
        }

        private bool CanApply()
        {
            if (!save.hasLodge || !CanPlace(atSpot)) return false;
            if (decor >= 25 && (!HasPrize(decor-25) || PrizeSpot(decor) != fromSpot)) return false;
            if (fromSpot >= 0 && DecorId(fromSpot) != decor) return false;
            return !NeedsOre() || FreeStone(decorOre[decor]) >= decorCost[decor];
        }

        private void ApplyDecor(bool paid)
        {
            // Recheck the complete transaction on release, including any ring reservation.
            if (!CanApply() || paid != NeedsOre()) return;
            if (paid) save.stock[decorOre[decor]] -= decorCost[decor];
            if (FinishRecipe(decor))
            {
                save.cupboard[decor] = 1;
                for (int i = 0; i < 48; i++) if (Covers(i)) save.finishes[i] = decor % 5;
            }
            else
            {
                if (fromSpot >= 0) save.furnishings[fromSpot] = 0;
                else if (!paid && decor < 25) save.cupboard[decor]--;
                save.furnishings[atSpot] = PlacedValue();
            }
            litSpot = atSpot;
            decoratedAt = time;
            changed = true;
            ClearDraft();
            Sound(paid ? 5 : 14);
        }

        private void StoreDecor(int pos)
        {
            int kind = DecorId(pos);
            if (kind < 0) return;
            if (kind < 25) save.cupboard[kind]++;
            save.furnishings[pos] = 0;
            changed = true;
        }

        private void PickDecor(int kind, int source)
        {
            ClearDraft();
            if (kind >= 25) source = PrizeSpot(kind);
            decor = kind;
            roomGroup = Mathf.FloorToInt(kind / 5f);
            fromSpot = source;
            atSpot = source >= 0 ? source : FirstSpot();
            mirrored = source >= 0 && (save.furnishings[source] & 16) != 0;
            paintAll = FinishRecipe(kind);
        }

        // The floor is a diamond of six by six tiles. Use the inverse projection
        // for picking. A wall face owns only the area above its floor edge.
        private int FloorAt(float x, float y)
        {
            float u = (x - 216) / 64, v = (y - RoomTop()) / 32;
            int col = Mathf.FloorToInt(v + u), row = Mathf.FloorToInt(v - u);
            return col < 0 || col >= 6 || row < 0 || row >= 6 ? -1 : row * 6 + col;
        }

        private int WallAt(float x, float y)
        {
            float d = Mathf.Abs(x - 216);
            float h = RoomTop() + d / 2 - y;
            if (d >= 192 || h < 0 || h > 116) return -1;
            return (x < 216 ? 36 : 42) + Mathf.FloorToInt(d / 32);
        }

        private int FindDecor(float x, float y)
        {
            int pos = FloorAt(x, y);
            if (pos >= 0 && save.furnishings[pos] != 0) return pos;
            // Tall furniture can also be picked on the visible face of the sprite.
            for (int i = 35; i >= 0; i--)
            {
                int kind = DecorId(i);
                if (kind < 0 || Mathf.Abs(SpotX(i) - x) > 21) continue;
                float rise = SpotY(i) - y;
                if (rise >= 0 && rise < IconRise(kind) * 3.3f) return i;
            }
            return WallAt(x, y);
        }

        private void AimDecor(float x, float y)
        {
            int pos = WallRecipe(decor) ? WallAt(x, y) : FloorAt(x, y);
            if (pos < 0) return;
            atSpot = pos;
            paintAll = false;
            toast = 0;
        }

        // A drag from a catalog card previews one target. Lifting the finger
        // never spends ore. Keep the original button active until it leaves the row.
        private void CatalogDrag(float x, float y)
        {
            if (x < 10 || x > 422 || y > menuBottom || y < RoomTop() - 127) { CancelPress(); return; }
            offCatalog = x < menuLeft || x > menuRight || y < menuTop;
            if (y > RoomTop() + 199) return;
            int kind = menuAction - LodgePick;
            int pos = WallRecipe(kind) ? WallAt(x, y) : FloorAt(x, y);
            if (pos < 0) return;
            PickDecor(kind, -1);
            offCatalog = false;
            menuAction = TouchLodge;
            menuBack = RoomBack();
            menuLeft = 10;
            menuRight = 422;
            menuTop = RoomTop() - 127;
            menuBottom = RoomTop() + 204;
            RoomDrag(x, y);
        }

        private void RoomDrag(float x, float y)
        {
            if (Dist(x, y, touchX, touchY) < 7 && !roomDragging) return;
            if (decor < 0)
            {
                int source = FindDecor(touchX, touchY);
                if (source < 0 || DecorId(source) < 0) return;
                PickDecor(DecorId(source), source);
                menuBack = RoomBack();
            }
            roomDragging = true;
            AimDecor(x, y);
        }

        private bool LodgeInput(int action)
        {
            if (action == EnterLodge && page == Camp)
            {
                ClearDraft();
                roomGroup = roomPlan = 0;
                page = Lodge;
                return true;
            }
            if (page != Lodge) return false;
            if (VistaInput(action)) return true;
            if (action == LodgeNo) { roomPrompt = 0; return true; }
            if (roomPrompt != 0)
            {
                if (action != LodgeYes) return true;
                int answer = roomPrompt;
                roomPrompt = 0;
                if (answer == 1) BuildLodge();
                if (answer == 2) ApplyDecor(true);
                if (answer == 3)
                {
                    for (int i = 0; i < 48; i++) StoreDecor(i);
                    ClearDraft();
                    Tell("家具と壁飾りをしまいました");
                }
                return true;
            }
            if (action == LeaveLodge) { ClearDraft(); page = Camp; return true; }
            if (action == LodgeUndo) { ClearDraft(); return true; }
            if (!save.hasLodge)
            {
                if (action >= LodgePlan && action < LodgePlan + 3) roomPlan = action - LodgePlan;
                if (action == LodgeApply)
                {
                    if (CanBuildLodge()) { toast = 0; roomPrompt = 1; }
                    else Tell("採掘や鉱車護衛で鉱石を集めよう");
                }
                return true;
            }
            if (action == LodgeView) { ClearDraft(); roomView = true; return true; }
            if (action == LodgeClear) { toast = 0; roomPrompt = 3; return true; }
            if (action >= LodgeGroup && action < LodgeGroup + (OpenRegions() > 0 ? 6 : 5)) { ClearDraft(); roomGroup = action - LodgeGroup; return true; }
            if (action >= PrizeHint && action < PrizeHint + 5)
            {
                int k = action - PrizeHint;
                Tell(k < 3 ? ruinNames[k] + "  ・  " + wardenNames[k] + "を倒そう" :
                    k == 3 ? "どれか1つの遺跡を完全制覇しよう" : "3つの遺跡をすべて完全制覇しよう");
                return true;
            }
            if (action >= LodgePick && action < LodgePick + 30)
            {
                if (decor == action - LodgePick && fromSpot < 0) ClearDraft();
                else PickDecor(action - LodgePick, -1);
                return true;
            }
            if (action == TouchLodge)
            {
                if (!roomDragging)
                {
                    if (decor < 0)
                    {
                        int pos = FindDecor(touchX, touchY);
                        if (pos >= 0 && DecorId(pos) >= 0) PickDecor(DecorId(pos), pos);
                    }
                    else AimDecor(touchX, touchY);
                }
                roomDragging = false;
                return true;
            }
            if (decor < 0) return true;
            if (action == LodgeTurn && (decor < 10 || decor >= 25)) mirrored = !mirrored;
            if (action == LodgeAll && FinishRecipe(decor)) paintAll = true;
            if (action == LodgeCell && FinishRecipe(decor)) paintAll = false;
            if (action == LodgeStore && fromSpot >= 0)
            {
                StoreDecor(fromSpot);
                ClearDraft();
                Tell("収納しました");
            }
            if (action == LodgeApply)
            {
                if (!CanPlace(atSpot)) Tell("空いている場所を選ぼう");
                else if (!CanApply()) Tell("使える鉱石が足りません");
                else if (NeedsOre()) { toast = 0; roomPrompt = 2; }
                else ApplyDecor(false);
            }
            return true;
        }
    }
}
