using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int[] bossIcons = new int[] { 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83 };
        private string[] bossNames = new string[] { "晶石の守護者", "深淵の魔王", "黄金の甲虫王", "氷獄の竜", "古樹の王", "虚空の三頭竜", "蒼炎の竜王", "灰燼の古樹", "幻影の魔王", "雷獄の三頭竜", "星夜の守護者", "深淵の甲虫王" };
        public string[] oreNames = new string[] { "銅鉱石", "鉄鉱石", "銀鉱石", "金鉱石", "プラチナ", "ルビー", "サファイア", "エメラルド", "アメジスト", "ダイヤモンド鉱石", "ミスリル", "オリハルコン", "スターダスト", "ヴォイド鉱石", "神秘結晶", "魔力結晶", "古代の破片", "深淵結晶", "ボスコア", "魔獣鉱石" };
        private int[] specimens = new int[] { 11, 56, 56, 11, 56, 58, 10, 10, 59, 57, 56, 11, 57, 59, 10, 58, 11, 59, 58, 56 };
        private int[] mineralColors = new int[] { 0xff9558, 0xffffff, 0xadfaff, 0xffffff, 0xffefc5, 0xff92af, 0x869cff, 0x48ff9b, 0xffffff, 0xffffff, 0x8293ff, 0xff624c, 0xffabfa, 0x9973ff, 0xf8f9ff, 0xff62ff, 0xf79773, 0xcaadff, 0xffffff, 0xff657a };
        private string[] grades = new string[] { "通常", "上質", "希少", "特級", "神秘", "専用素材" };
        private int[] sale = new int[] { 1000, 1500, 2500, 5000, 10000 };

        public int RequiredXP()
        {
            return 700 + 300 * (save.playerLv - 1);
        }

        private float FloorScale()
        {
            // Track the same depth curve as the recommendation, never the player's gear.
            // The extra guardian warning is a margin, not another enemy multiplier.
            float regular = Suggested(floor, false) - (floor % 5 == 0 ? 100 : 0);
            return 1 + (regular - 1000) * 0.00087f;
        }

        private int FirstCore()
        {
            for (int i = 15; i < 20; i++) if (save.stock[i] > 0) return i;
            return -1;
        }

        private int CoreCount()
        {
            int count = 0;
            for (int i = 15; i < 20; i++) count += save.stock[i];
            return count;
        }

        private void OreIcon(int i, float x, float y, float size)
        {
            Tile(specimens[i], x, y, size, size, mineralColors[i]);
        }

        private void Exchange()
        {
            if (specimen >= 15) return;
            if (save.stock[specimen] <= 0) { Tell("この鉱石を持っていません"); return; }
            int value = sale[Mathf.FloorToInt(specimen / 3f)];
            if (save.gold > 2000000000 - value) { Tell("ゴールドの所持上限です"); return; }
            save.stock[specimen]--;
            save.gold += value;
            changed = true;
            Sound(31);
            Tell(oreNames[specimen] + "を売却    +" + value + " G");
        }

        private void Encyclopedia()
        {
            Header("鉱石図鑑", catalogFromRecords ? OpenRecord : catalogFromWorkshop ? OpenForge : GoHome);
            Label("鉱石と専用素材", 25, 111, 16, Mist, -1);
            Currency(22, save.gold, 225, 110, 183);
            for (int i = 0; i < 20; i++)
            {
                float x = 22 + i % 5 * 79;
                float y = 149 + Mathf.FloorToInt(i / 5f) * 87;
                bool active = i == specimen;
                Panel(x, y, 71, 79, active ? Gold : Rim, active ? 0x47321e : 0x11263f, 9);
                OreIcon(i, x + 35.5f, y + 29, 50);
                Label("" + save.stock[i], x + 35, y + 64, 13, save.stock[i] > 0 ? White : Mist, 0, 60);
                Zone(Inspect + i, x, y, 71, 79);
            }
            int grade = Mathf.Min(5, Mathf.FloorToInt(specimen / 3f));
            Panel(22, 515, 388, 170);
            OreIcon(specimen, 81, 573, 82);
            Label(oreNames[specimen], 137, 552, 20, Gold, -1, 247);
            Label(grades[grade] + "  ・  " + (grade == 5 ? "守護者の宝窟限定" : "洞窟で採掘"), 137, 590, 15, Mist, -1, 245);
            string use = specimen == 0 ? "強化本・指輪" : specimen == 1 ? "防具素材・指輪" : grade == 5 ? "指輪を作製" : "換金用";
            Label(use, 46, 644, 15, Aqua, -1);
            if (grade < 5) Button(Trade, "1個売却  " + sale[grade] + " G", 202, 617, 187, 53, 0, 15);
            Button(OpenForge, "鍛冶へ", 101, 747, 230, 57, 2);
        }
    }
}
