using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Primary retains the original per-type stats used by combat. Plain is one N/Lv.1 copy.
        // Nonnegative handles point to a type/rank/level triple in the save.
        private const int Primary = -1, Plain = -2, Missing = -3;
        private int gearCopy = Primary;
        public int gearPage = 0, gearPages = 1, rackCount = 0;
        public int[] rackItems = new int[8], rackCopies = new int[8];
        private long listed = 0;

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

        // Only materialize the eight visible cells, even for a large legacy stack.
        private void ListCopies(int item, int handle, int count)
        {
            long first = gearPage * 8L;
            long last = listed + count;
            long pos = listed < first ? first : listed;
            while (pos < last && pos < first + 8)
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
            listed = rackCount = 0;
            if (gearFilter != 2)
            {
                for (int rank = 7; rank >= 0; rank--)
                {
                    for (int w = 0; w < 7; w++)
                    {
                        int item = WeaponSlot(w);
                        if (!save.Owns(item)) continue;
                        if (save.ranks[item] == rank) ListCopies(item, Primary, 1);
                        for (int i = 0; i < save.spares.Length; i += 3)
                            if (save.spares[i] == item && save.spares[i + 1] == rank) ListCopies(item, i, 1);
                        if (rank == 0) ListCopies(item, Plain, save.copies[item]);
                    }
                }
            }
            // The current armor catalog has one piece per slot, already in body order.
            if (gearFilter != 1)
                for (int i = 3; i < 8; i++) ListCopies(i, Primary, 1);
            gearPages = Mathf.CeilToInt(listed / 8f);
            if (gearPage >= gearPages && gearPage > 0)
            {
                gearPage = Mathf.Max(0, gearPages - 1);
                FillRack();
            }
        }
    }
}
