using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int CardIcon(int id)
        {
            if (id >= 12) return id == 12 ? 31 : id == 13 ? 22 : 30;
            return id < 6 ? 24 + id : 16 + id - 6;
        }

        private string Seconds(float value)
        {
            int ticks = Mathf.RoundToInt(value * 100);
            return "" + Mathf.FloorToInt(ticks / 100f) + "." + Pair(ticks % 100) + "秒";
        }

        // Show actual cast intervals or cumulative passive bonuses, before and after.
        private string Growth(int id, int next)
        {
            if (id < 6)
            {
                string delay = Seconds(CastDelay(id, next));
                if (next > 1) return "間隔  " + Seconds(CastDelay(id, next - 1)) + " → " + delay;
                return "攻撃間隔  " + delay;
            }
            int step = id == 9 ? 15 : id == 8 ? 8 : id == 11 ? 1 : id == 10 ? 10 : 18;
            string stat = id == 6 ? "攻撃力" : id == 7 ? "攻撃速度" : id == 8 ? "会心率" :
                id == 9 ? "最大HP" : id == 10 ? "移動速度" : "毎秒回復";
            int baseValue = id == 8 ? 5 : 0;
            string sign = id == 8 ? "" : "+";
            return stat + "  " + (next == 1 ? "" : sign) + (baseValue + (next - 1) * step) + "% → " + sign + (baseValue + next * step) + "%";
        }

        private void SkillRow(int pos)
        {
            int id = cards[pos];
            bool extra = id >= 12, attack = id < 6;
            int rank = extra ? 1 : abilities[id] + 1;
            bool evolution = attack && rank == 5;
            int border = evolution ? 0xff5543 : extra ? Sun : attack ? 0x54bfff : 0x50e6ad;
            int edge = evolution ? 0xa32438 : extra ? 0xa15e28 : attack ? 0x1163ae : 0x117567;
            float t = EaseOut((uiAge - pos * 0.075f) / 0.4f);
            float y = 180 + pos * 162 + (1 - t) * 20 + PressDepth(SelectCard + pos) * 4;
            float opacity = uiAlpha;
            uiAlpha *= 0.15f + t * 0.85f;
            Rounded(15, y + 2, 402, 151, 17, Outline);
            Rounded(18, y, 396, 147, 15, edge);
            Rounded(18, y, 396, 141, 15, border);
            Rounded(22, y + 4, 388, 133, 12, evolution ? 0xffebc0 : 0xfff6dc);
            Rounded(28, y + 10, 101, 121, 10, Outline);
            Rounded(31, y + 13, 95, 115, 8, edge);
            Tile(35, 78, y + 60, 112, 120, border, 0.94f);
            float size = (extra ? 88 : 81) * (0.75f + 0.25f * t + 0.15f * Mathf.Sin(Mathf.PI * t));
            Tile(CardIcon(id), 78, y + (extra ? 70 : 57), size, size);
            if (!extra)
            {
                int steps = attack ? 5 : 4;
                for (int j = 0; j < steps; j++)
                {
                    float x = 78 + 17 * (j - (steps - 1) * 0.5f);
                    Medal(x, y + 111, 11, Outline);
                    Medal(x, y + 111, 8, j < rank ? Sun : 0x425476);
                    if (j + 1 == rank) Tile(37, x, y + 110, 15, 15, White, 0.5f + 0.45f * Mathf.Sin(3 * time));
                }
            }
            Label(extra ? bonusTitle[id - 12] : skill[id], 142, y + 26, 21, Outline, -1, 158);
            Rounded(309, y + 12, 90, 27, 8, edge);
            Label(extra ? "ボーナス" : evolution ? "Lv.5 進化" : rank == 1 ? "新規" : "Lv." + rank, 354, y + 25, 15, White, 0, 84);
            if (extra) Label("探索ボーナス", 142, y + 76, 16, 0x694422, -1);
            else
            {
                Label(notes[id], 142, y + 55, 15, 0x394561, -1, 254);
                Label(Growth(id, rank), 142, y + 81, 16, edge, -1, 254);
                int partner = attack ? id + 6 : id - 6;
                int owned = abilities[partner];
                bool ready = attack ? rank == 4 && owned > 0 : owned == 4 && rank == 1;
                string hint = (attack ? "進化条件  " : "対応技  ") + skill[partner];
                string state = owned > 0 ? "Lv." + owned : "未獲得";
                if (ready) state = "進化へ";
                if (evolution) { hint = "奥義を解放"; state = "MAX"; }
                Rounded(139, y + 99, 262, 31, 8, ready || evolution ? 0x872536 : 0x213958);
                Tile(CardIcon(partner), 157, y + 114, 28, 28);
                Label(hint, 176, y + 114, 13, White, -1, 157);
                Label(state, 392, y + 114, 13, ready || evolution ? Sun : owned > 0 ? Aqua : Mist, 1, 57);
            }
            if (evolution)
            {
                Tile(37, 32, y + 13, 28, 28, White, 0.8f, time);
                Tile(37, 401, y + 129, 22, 22, White, 0.8f, -time);
            }
            Zone(SelectCard + pos, 18, y, 396, 147);
            uiAlpha = opacity;
        }

        private void Cards()
        {
            Pollen(18, Gold);
            StarBurst(216, 80, uiAge, Gold);
            float t = EaseOut(uiAge / 0.58f);
            Pop("LEVEL UP!", 216, 78, 33 + 9 * t + 6 * Mathf.Sin(t * Mathf.PI), Sun, 342, 2.5f);
            Ornament(127, 122);
            Pop("Lv." + level + "    強化を1つ選択", 216, 127, 18, White, 232);
            for (int i = 0; i < 3; i++) SkillRow(i);
            bool lesson = trainingRun && level == 2;
            Label(lesson ? "好きなカードをタップしよう" : "技 Lv.4  +  対応能力  →  進化", 216, 690, 16, Gold);
            SkillStrip(737, false);
        }

        // One column per skill and its partner. Dim missing halves of a pair.
        private void SkillStrip(float y, bool detailed)
        {
            for (int i = 0; i < 6; i++)
            {
                int levelA = abilities[i], levelB = abilities[i + 6];
                float x = 71 + i * 58;
                int tint = levelA == 5 ? Coral : levelA >= 4 && levelB > 0 ? Sun : levelA > 0 ? 0x5abeff : Rim;
                Rounded(x - 25, y - 22, 50, detailed ? 117 : 77, 9, tint);
                Rounded(x - 23, y - 20, 46, detailed ? 113 : 73, 8, Navy);
                Tile(24 + i, x, y, 36, 36, White, levelA > 0 ? 1 : 0.31f);
                Tile(16 + i, x, y + (detailed ? 57 : 37), 31, 31, White, levelB > 0 ? 1 : 0.25f);
                if (detailed)
                {
                    Label(levelA == 0 ? "-" : "Lv." + levelA, x, y + 27, 13, levelA == 5 ? Coral : White);
                    Label(levelB == 0 ? "-" : "Lv." + levelB, x, y + 83, 13, levelB > 0 ? Aqua : Mist);
                }
            }
        }

        private void Paused()
        {
            bool leaving = page == Retreat;
            if (leaving) DismissOutside(CancelRetreat, 29, 133, 374, 584);
            Label(leaving ? "ここで帰還しますか？" : "一時停止", 216, 167, 28, Gold);
            Label(modes[mode] + "    ・    地下 " + floor + " 階", 216, 220, 17, White);
            Panel(25, 250, 382, 270);
            Label("討伐 " + down + "     採掘 " + (runIron + runOther + runCores) + "     " + Timer(elapsed), 216, 278, 17, Aqua);
            SkillStrip(331, true);
            Label("技 Lv.4  +  対応能力  →  進化", 216, 451, 15, Gold);
            Label(mode == Practice ? "訓練では報酬はありません" : "帰還しても獲得済みの素材は残ります", 216, 489, 15, White, 0, 337);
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
            float reveal = rewardSlot >= 0 ? EaseOut((uiAge - 0.62f) / 0.63f) : 0;
            Tile(success ? 15 : 1, 216, 179, chest, chest, White, 1 - reveal, 0.14f * Mathf.Sin(2 * Mathf.PI * pop));
            if (reveal > 0)
            {
                float size = 68 + 63 * reveal + 32 * Mathf.Sin(reveal * Mathf.PI);
                Tile(icons[rewardSlot], 216, 176 + 22 * (1 - reveal), size, size, White, reveal, -0.35f * (1 - reveal));
                StarBurst(216, 177, uiAge - 0.63f, Sun);
            }
            bool graduation = trainingRun && cleared;
            Label(graduation ? "チュートリアル完了" : training ? "訓練終了" : mode == Mine ? "採掘完了" : success ? "探索成功" : "探索終了", 216, 66, graduation ? 26 : 30, Gold);
            Ornament(66, graduation ? 144 : 92);
            Label(modes[mode] + "   ・   地下 " + floor + " 階", 216, 278, 18, White);
            Label("討伐 " + down + "   /   " + record + " COMBO   /   " + Timer(elapsed) + "   /   +" + earnedXP + " XP", 216, 315, 16, Mist);
            if (!training)
            {
                bool capped = save.playerLv == 100;
                Label("Lv." + save.playerLv, 66, 336, 13, Gold);
                Meter(97, 332, 189, 8, capped ? 1 : 1f * save.playerXP / RequiredXP(), Aqua);
                Label(capped ? "MAX" : "" + save.playerXP + " / " + RequiredXP(), 345, 336, 13, White, 0, 98);
            }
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
