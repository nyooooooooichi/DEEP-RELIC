using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Smooth the late rarity curve. The material requirements are unchanged.
        private int[] rankBonus = new int[] { 0, 3, 9, 21, 38, 60, 88, 124 };

        private bool ArmorSlot(int item)
        {
            return item >= 3 && item < 8;
        }

        private int WeaponSlot(int combatId)
        {
            return combatId < 3 ? combatId : combatId + 5;
        }

        private int CombatIndex(int item)
        {
            return item < 3 ? item : item - 5;
        }

        // Floor rewards never roll gear. Repeat clears pay keys only for guardians.
        private int AwardKeys()
        {
            if (mode != Rush && floor < save.depth && floor % 5 != 0) return 0;
            int count = Mathf.Min(mode == Hard ? 2 : 1, 2147483647 - save.keys);
            save.keys += count;
            runKeys += count;
            return count;
        }

        private void ItemArt(int item, float x, float y, float size, float opacity = 1, float angle = 0)
        {
            if (item < 8) Tile(icons[item], x, y, size, size, 0xffffff, opacity, angle);
            else
            {
                float oldAlpha = uiAlpha;
                uiAlpha *= opacity;
                WeaponIcon(CombatIndex(item), x, y, size);
                uiAlpha = oldAlpha;
            }
        }

        // Permanent attack and life only. Temporary skill bonuses never inflate this rating.
        public int Power()
        {
            return Attack() * 5 + Health() / 2;
        }

        public int Suggested(int depth, bool hard)
        {
            int tier = Mathf.FloorToInt((depth - 1) / 5f);
            int step = (depth - 1) % 5;
            int target = 1000 + tier * 420 + step * 50 + (step == 4 ? 100 : 0);
            return hard ? Mathf.RoundToInt(target * 1.6f) : target;
        }

        private void PowerStrip(float y)
        {
            int rating = Power(), target = Suggested(floor, false);
            int status = rating >= target ? Aqua : Coral;
            Rounded(93, y - 17, 246, 34, 15, Dark, 0.91f);
            Medal(110, y, 10, Gold);
            Medal(110, y, 5, 0xe48225);
            Label("戦力", 136, y, 14, Lavender);
            Pop("" + rating, 183, y, 18, 0xeab2ff, 56, 1.45f);
            Line(216, y - 10, 216, y + 10, 1, Rim);
            Label("推奨", 244, y, 14, Mist);
            Pop("" + target, 295, y, 18, status, 64, 1.45f);
        }
    }
}
