using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Primary retains the original per-type stats used by combat. Plain is one N/Lv.1 copy.
        // Nonnegative handles point to a type/rank/level triple in the save.
        private const int Primary = -1, Plain = -2, Missing = -3;
        private int gearCopy = Primary;
        private const int RackColumns = 5, RackStride = 84, RackStart = 458;
        // At most six rows intersect the viewport, even on tall screens.
        public int[] rackItems = new int[30], rackCopies = new int[30];
        public int rackCount = 0;
        public float rackScroll = 0, rackLimit = 0;
        private float rackTop = 0, rackBottom = 0, rackInset = 0;
        private long rackFirst = 0, rackEnd = 0, listed = 0;

        private int rackPointer = -1;
        private bool rackDragging = false, rackThumb = false;
        private float rackStartX = 0, rackStartY = 0, rackLastY = 0, rackMovedAt = 0;
        private float rackSpeed = 0, thumbGrab = 0;

        private bool InRack(float x, float y)
        {
            return page == Gear && layoutPage == Gear && !gearDetail && !rankGuide &&
                x >= 0 && x <= 432 && y >= rackTop && y <= rackBottom;
        }

        private float ThumbHeight()
        {
            float h = rackBottom - rackTop;
            return Mathf.Max(34, h * h / (h + rackLimit));
        }

        private void SeekRack(float y)
        {
            float travel = rackBottom - rackTop - ThumbHeight();
            rackScroll = Mathf.Clamp((y - rackTop - thumbGrab) / travel, 0, 1) * rackLimit;
        }

        // Track the entire viewport, including the spaces between cards.
        // A tap on a moving list stops the flick without selecting an item.
        private bool StartRackTouch(int pointer, float x, float y)
        {
            rackPointer = pointer;
            rackStartX = x;
            rackStartY = rackLastY = y;
            rackMovedAt = time;
            rackDragging = false;
            rackThumb = rackLimit > 0 && x >= 415;
            bool braking = Mathf.Abs(rackSpeed) > 50;
            rackSpeed = 0;
            if (rackThumb)
            {
                float thumb = ThumbHeight();
                float bar = rackTop + (rackBottom - rackTop - thumb) * rackScroll / rackLimit;
                thumbGrab = y >= bar && y <= bar + thumb ? y - bar : thumb / 2;
                SeekRack(y);
            }
            return rackThumb || braking;
        }

        private void DragRack(float x, float y)
        {
            if (rackThumb) { SeekRack(y); return; }
            if (!rackDragging)
            {
                if (Mathf.Abs(y - rackStartY) < 8 && Mathf.Abs(x - rackStartX) < 12) return;
                // Cancel only the pending item tap. Keep ownership until release or cancel.
                menuAction = menuPage = contact = -1;
                touchAge = 1;
                rackDragging = true;
            }
            if (y == rackLastY) return;
            float old = rackScroll;
            rackScroll = Mathf.Clamp(old + rackLastY - y, 0, rackLimit);
            float elapsedTouch = Mathf.Max(1f / 60, time - rackMovedAt);
            float speed = Mathf.Clamp((rackScroll - old) / elapsedTouch, -1850, 1850);
            rackSpeed = speed * rackSpeed <= 0 ? speed : speed * 0.5f + rackSpeed * 0.5f;
            rackMovedAt = time;
            rackLastY = y;
        }

        private void ScrollStep(float dt)
        {
            if (rackPointer != -1 || rackSpeed == 0 || gearDetail || rankGuide) return;
            rackScroll = Mathf.Clamp(rackScroll + rackSpeed * dt, 0, rackLimit);
            rackSpeed *= Mathf.Max(0, 1 - 7.5f * dt);
            if (rackScroll <= 0 || rackScroll >= rackLimit || Mathf.Abs(rackSpeed) < 8) rackSpeed = 0;
        }

        public void ScrollRack(float x, float y, float delta)
        {
            if (!InRack(x, y) || rackPointer != -1 || menuAction >= 0) return;
            rackSpeed = 0;
            rackScroll = Mathf.Clamp(rackScroll + delta, 0, rackLimit);
        }

        private int ItemRank(int item, int handle)
        {
            return handle == Primary ? save.ranks[item] : handle == Plain ? 0 : save.spares[handle + 1];
        }

        private int ItemLevel(int item, int handle)
        {
            return handle == Primary ? save.levels[item] : handle == Plain ? 0 : save.spares[handle + 2];
        }

        private void CustomizeCopy()
        {
            if (gearCopy != Plain) return;
            int newSize = save.spares.Length + 3;
            int[] next = new int[newSize];
            for (int i = 0; i < save.spares.Length; i++) next[i] = save.spares[i];
            gearCopy = save.spares.Length;
            next[gearCopy] = selected;
            save.spares = next;
            save.copies[selected]--;
        }

        private void RemoveSpare(int handle)
        {
            int newSize = save.spares.Length - 3;
            int[] next = new int[newSize];
            for (int i = 0; i < newSize; i++) next[i] = save.spares[i < handle ? i : i + 3];
            save.spares = next;
            if (gearCopy > handle) gearCopy -= 3;
        }

        private void EquipCopy()
        {
            if (gearCopy != Primary)
            {
                CustomizeCopy();
                int rank = save.ranks[selected], level = save.levels[selected];
                save.ranks[selected] = save.spares[gearCopy + 1];
                save.levels[selected] = save.spares[gearCopy + 2];
                if (rank == 0 && level == 0)
                {
                    RemoveSpare(gearCopy);
                    save.copies[selected]++;
                }
                else
                {
                    save.spares[gearCopy + 1] = rank;
                    save.spares[gearCopy + 2] = level;
                }
                gearCopy = Primary;
            }
            save.weapon = selected;
        }

        private int FreeCopies(int item, int handle)
        {
            return save.copies[item] - (handle == Plain ? 1 : 0);
        }

        private int MergeSource(int item, int handle)
        {
            int rank = ItemRank(item, handle);
            if (rank == 7) return Missing;
            // Never spend an equipped item, the selected item, or any item with level investment.
            if (!ArmorSlot(item) && rank > 0)
            {
                for (int i = 0; i < save.spares.Length; i += 3)
                    if (i != handle && save.spares[i] == item && save.spares[i + 1] == rank && save.spares[i + 2] == 0) return i;
            }
            if (FreeCopies(item, handle) >= (1 << rank)) return Plain;
            if (!ArmorSlot(item) && item != save.weapon && handle != Primary &&
                save.ranks[item] == rank && save.levels[item] == 0) return Primary;
            return Missing;
        }

        // Intersect a run of identical items with the visible rows. Never expand an N stack.
        private void ListCopies(int item, int handle, int count)
        {
            long last = listed + count;
            long pos = listed < rackFirst ? rackFirst : listed;
            while (pos < last && pos < rackEnd)
            {
                rackItems[rackCount] = item;
                rackCopies[rackCount] = handle;
                rackCount++;
                pos++;
            }
            listed = last;
        }

        private void FillRack()
        {
            rackTop = RackStart + uiSlide;
            float height = 710 - RackStart + 0.86f * menuPad + GearLift();
            // Avoid showing a sliver of a rarity label below the last full row.
            float remainder = height % RackStride;
            if (remainder < 18) height -= remainder;
            rackBottom = RackStart - GearLift() + height;
            long total = gearFilter == 1 ? 0 : 5;
            if (gearFilter != 2)
            {
                total += save.spares.Length / 3;
                for (int w = 0; w < 7; w++)
                {
                    int item = WeaponSlot(w);
                    if (save.Owns(item)) total += 1L + save.copies[item];
                }
            }
            long lastRow = total - 1 - (total - 1) % RackColumns;
            rackLimit = Mathf.Max(0, (lastRow / RackColumns + 1) * RackStride - height);
            rackScroll = Mathf.Clamp(rackScroll, 0, rackLimit);
            // Anchor the final row to the bottom even when a huge stack exceeds float pixel precision.
            if (rackLimit > 0 && rackScroll == rackLimit)
            {
                int rows = Mathf.CeilToInt(height / RackStride);
                rackFirst = lastRow - (rows - 1) * RackColumns;
                rackInset = rows * RackStride - height;
            }
            else
            {
                rackFirst = Mathf.FloorToInt(rackScroll / RackStride) * 5L;
                rackInset = rackScroll % RackStride;
            }
            int visible = Mathf.CeilToInt((rackBottom - rackTop + rackInset) / RackStride);
            rackEnd = rackFirst + Mathf.Min(rackItems.Length, visible * RackColumns);
            listed = rackCount = 0;
            // Rank the whole inventory together. Slot order only breaks ties.
            for (int rank = rarity.Length - 1; rank >= 0 && listed < rackEnd; rank--)
            {
                if (gearFilter != 2)
                {
                    for (int w = 0; w < 7 && listed < rackEnd; w++)
                    {
                        int item = WeaponSlot(w);
                        if (!save.Owns(item)) continue;
                        if (save.ranks[item] == rank) ListCopies(item, Primary, 1);
                        for (int i = 0; i < save.spares.Length; i += 3)
                            if (save.spares[i] == item && save.spares[i + 1] == rank) ListCopies(item, i, 1);
                        if (rank == 0) ListCopies(item, Plain, save.copies[item]);
                    }
                }
                if (gearFilter != 1)
                {
                    for (int item = 3; item < 8 && listed < rackEnd; item++)
                        if (save.ranks[item] == rank) ListCopies(item, Primary, 1);
                }
            }
        }
    }
}
