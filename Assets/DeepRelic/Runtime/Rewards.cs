using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void Cards()
        {
            Pollen(24, Gold);
            StarBurst(216, 89, uiAge, Gold);
            Ornament(91, 117);
            float flare = EaseOut(uiAge / 0.52f);
            GlowText("LEVEL UP", 216, 89, 26 + 9 * flare + 9 * Mathf.Sin(flare * Mathf.PI), Gold);
            Label("Lv." + level + "    強化を1つ選択", 216, 141, 18, White);
            for (int i = 0; i < 3; i++)
            {
                int id = cards[i];
                bool ability = id < 6;
                bool fallback = id >= 12;
                int n = fallback ? 1 : abilities[id] + 1;
                int color = n == 5 ? 0xff4b50 : ability ? elements[id] : Aqua;
                float t = EaseOut((uiAge - i * 0.085f) / 0.37f);
                float y = 194 + 162 * i + 31 * (1 - t);
                float opacity = uiAlpha;
                uiAlpha *= 0.08f + t * 0.92f;
                Panel(20, y, 392, 145, color, n == 5 ? 0x47131f : 0x0b2039);
                Rect(24, y + 34, 3, 78, color);
                Tile(35, 80, y + 70, 121, 121, color, 0.54f);
                float size = 62 + 23 * t + 16 * Mathf.Sin(t * Mathf.PI);
                Tile(fallback ? (id == 12 ? 31 : id == 13 ? 22 : 30) : ability ? 24 + id : 16 + id - 6, 80, y + 71, size, size);
                Label(fallback ? bonusTitle[id - 12] : skill[id], 141, y + 36, 21, White, -1, 171);
                if (!fallback)
                {
                    Rounded(315, y + 22, 78, 27, 8, color, 0.18f);
                    Label(n == 5 ? "Lv.5 進化" : n == 1 ? "新規" : "Lv." + n, 354, y + 35, 14, color);
                    Label(notes[id], 141, y + 75, 15, Mist, -1, 251);
                    Label(ability ? (n == 5 ? "奥義を解放" : "進化条件   " + skill[id + 6]) : "対応技   " + skill[id - 6], 141, y + 110, 14, color, -1, 246);
                }
                else Label("探索ボーナス", 141, y + 82, 15, Gold, -1);
                Zone(SelectCard + i, 20, y, 392, 145);
                uiAlpha = opacity;
            }
            bool lesson = trainingRun && level == 2;
            Label(lesson ? "敵を倒すと青い経験値ゲージがたまります" : "技をLv.4まで育て、対応する能力を取ると", 216, 735, 15, Mist);
            Label(lesson ? "好きなカードをタップしよう" : "次の選択で進化が出現", 216, 766, 16, Gold);
        }

        private void Paused()
        {
            bool leaving = page == Retreat;
            if (leaving) DismissOutside(CancelRetreat, 29, 133, 374, 584);
            Label(leaving ? "ここで帰還しますか？" : "一時停止", 216, 167, 28, Gold);
            Label(modes[mode] + "    ・    地下 " + floor + " 階", 216, 220, 17, White);
            Panel(29, 277, 374, 233);
            Label("討伐 " + down + "     採掘 " + (runIron + runOther + runCores) + "     " + Timer(elapsed), 216, 318, 17, Aqua);
            for (int i = 0; i < 6; i++)
            {
                float x = 79 + 55 * i;
                int n = abilities[i];
                Tile(24 + i, x, 381, 45, 45, White, n == 0 ? 0.2f : 1);
                Label(n == 0 ? "-" : "Lv." + n, x, 419, 12, n == 5 ? Gold : Mist);
            }
            Label(mode == Practice ? "訓練では報酬はありません" : "帰還しても獲得済みの素材は残ります", 216, 465, 15, White, 0, 337);
            Button(Resume, "探索を続ける", 74, 554, 284, 72);
            Button(leaving ? Leave : GiveUp, leaving ? "帰還を確定" : "帰還する", 74, 648, 284, 65, 2);
        }

        private void Summary()
        {
            bool training = mode == Practice;
            bool cleared = success && (mode == Normal || mode == Hard);
            Pollen(25, Gold);
            Tile(35, 216, 183, 321, 261, success ? 0xffab37 : 0x4c7db7, 0.51f);
            float pop = EaseOut(uiAge / 0.78f);
            float chest = 70 + 78 * pop + 45 * Mathf.Sin(pop * Mathf.PI);
            if (success) StarBurst(216, 177, uiAge - 0.08f, Gold);
            Tile(success ? 15 : 1, 216, 179, chest, chest, White, 1, 0.14f * Mathf.Sin(2 * Mathf.PI * pop));
            bool graduation = trainingRun && cleared;
            Label(graduation ? "チュートリアル完了" : training ? "訓練終了" : mode == Mine ? "採掘完了" : success ? "探索成功" : "探索終了", 216, 66, graduation ? 26 : 30, Gold);
            Ornament(66, graduation ? 144 : 92);
            Label(modes[mode] + "   ・   地下 " + floor + " 階", 216, 278, 18, White);
            Label("討伐 " + down + "   /   " + record + " COMBO   /   " + Timer(elapsed) + "   /   +" + earnedXP + " XP", 216, 315, 16, Mist);
            Panel(25, 353, 382, 222);
            for (int i = 0; i < 4; i++)
            {
                float x = 83 + i * 89;
                float t = EaseOut((uiAge - 0.16f - 0.11f * i) / 0.57f);
                float iconSize = 23 + 31 * t + 20 * Mathf.Sin(t * Mathf.PI);
                Tile(i == 0 ? 22 : i == 1 ? 56 : i == 2 ? 59 : 30, x, 397 + 10 * (1 - t), iconSize, iconSize, White, t);
                Label(i == 0 ? "ゴールド" : i == 1 ? "鉄鉱石" : i == 2 ? "他の鉱石" : "強化本", x, 440, 13, Mist);
                int amount = i == 0 ? runGold : i == 1 ? runIron : i == 2 ? runOther : runBooks;
                Label("+" + Mathf.RoundToInt(amount * t), x, 471, 17, Gold, 0, 83, t);
            }
            Line(51, 497, 381, 497, 1, Rim);
            if (rewardSlot >= 0)
            {
                Tile(icons[rewardSlot], 65, 535, 44, 44);
                Label(parts[rewardSlot] + (mode == Hard ? " ×2" : " ×1") + "    カギ +1" + (runCores > 0 ? "    専用素材 +1" : ""), 100, 534, 16, Aqua, -1, 287);
            }
            else Label(training ? "訓練のため報酬なし" : "獲得した素材を持ち帰りました", 216, 535, 16, Aqua);
            if (graduation) GlowText("青い灯が、さらに下の階を指している。", 216, 599, 15, Aqua);
            if (cleared) Label("次の階へ進むと技を引き継ぎ、HPが25%回復", 216, graduation ? 625 : 612, 14, Mist);
            Button(Continue, cleared ? "地下 " + pendingFloor + " 階へ" : "もう一度", 71, 646, 290, 72, 0, 21);
            Button(GoHome, "ホームへ", 95, 737, 242, 59, 2, 17);
        }
    }
}
