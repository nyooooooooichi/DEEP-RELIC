using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int CardIcon(int id)
        {
            if (id >= 24) return id == 24 ? PotionArt : id == 25 ? 22 : TomeArt;
            if (id >= 12) return FirstSkillTile + id - 12;
            return id < 6 ? 24 + id : SupportArt + id - 6;
        }

        private string Seconds(float value)
        {
            int ticks = Mathf.RoundToInt(value * 100);
            return "" + Mathf.FloorToInt(ticks / 100f) + "." + Pair(ticks % 100) + "秒";
        }

        // Show actual cast intervals or cumulative passive bonuses, before and after.
        private string Growth(int id, int next)
        {
            if (id < 6 || id >= 12)
            {
                string delay = Seconds(CastDelay(id, next));
                if (next > 1) return "間隔  " + Seconds(CastDelay(id, next - 1)) + " → " + delay;
                return "攻撃間隔  " + delay;
            }
            int step = id == 9 ? 15 : id == 8 ? 8 : id == 11 ? 1 : id == 10 ? 10 : 18;
            string stat = id == 6 ? "攻撃力" : id == 7 ? "攻撃速度" : id == 8 ? "会心率" :
                id == 9 ? "最大HP" : id == 10 ? "移動速度" : "毎秒回復";
            int baseValue = id == 8 ? BaseCrit() : id == 10 && Wearing(5) ? 7 : 0;
            string sign = id == 8 ? "" : "+";
            return stat + "  " + (next == 1 ? "" : sign) + (baseValue + (next - 1) * step) + "% → " + sign + (baseValue + next * step) + "%";
        }

        private void SkillRow(int pos)
        {
            int id = cards[pos];
            bool extra = id >= 24, attack = id < 6 || id >= 12;
            int rank = extra ? 1 : abilities[id] + 1;
            bool evolution = attack && rank == 5;
            int border = evolution ? 0xff5543 : extra ? Sun : attack ? 0x54bfff : 0x50e6ad;
            int edge = evolution ? 0xa32438 : extra ? 0xa15e28 : attack ? 0x1163ae : 0x117567;
            float t = EaseOut((uiAge - 0.25f - pos * 0.11f) / 0.47f);
            float y = 180 + pos * 162 + (1 - t) * 36 + PressDepth(SelectCard + pos) * 4;
            float opacity = uiAlpha;
            uiAlpha *= t;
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
            Label(extra ? bonusTitle[id - 24] : skill[id], 142, y + 26, 21, Outline, -1, 158);
            Rounded(309, y + 12, 90, 27, 8, edge);
            Pop(extra ? "ボーナス" : evolution ? "Lv.5 進化" : rank == 1 ? (attack ? "攻撃" : "補助") : "Lv." + rank, 354, y + 25, 15, Paper, 84, 1.15f);
            if (extra) Label("探索ボーナス", 142, y + 76, 16, 0x694422, -1);
            else
            {
                Label(notes[id], 142, y + 55, 15, 0x394561, -1, 254);
                Label(Growth(id, rank), 142, y + 81, 16, edge, -1, 254);
                int partner = Partner(id);
                int owned = abilities[partner];
                bool ready = attack ? rank == 4 && owned > 0 : owned == 4 && rank == 1;
                string hint = (attack ? "進化条件  " : "進化例  ") + skill[partner];
                string state = owned > 0 ? "Lv." + owned : "未獲得";
                if (ready) state = "進化へ";
                int comboWith = Link(id);

                if (attack && comboWith >= 0 && abilities[comboWith] > 0)
                {
                    Rounded(32, y + 78, 92, 21, 5, Navy, 0.93f);
                    Label("連携 " + skill[comboWith], 78, y + 88, 12, Sun, 0, 86);
                }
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
            if (choiceLock <= 0) Zone(SelectCard + pos, 18, y, 396, 147);
            uiAlpha = opacity;
        }

        private void Cards()
        {
            Pollen(26, Gold);
            float t = EaseOut(uiAge / 0.56f);
            float burst = Mathf.Clamp(uiAge / 0.95f, 0, 1);
            float cy = 73 + 285 * (1 - t);
            Tile(35, 216, cy, 380, 240, 0xffb738, 0.46f);
            for (int k = 0; k < 18; k++)
            {
                float a = k * 0.349066f + burst * 0.21f;
                float r = 25 + 227 * EaseOut(burst);
                Tile(32, 216 + r * Mathf.Cos(a), cy + r * Mathf.Sin(a), 80 * (1 - burst), 4, Sun, 1 - burst, a);
                Tile(37, 216 + r * Mathf.Cos(a), cy + r * Mathf.Sin(a), 24, 24, Gold, 1 - burst, a);
            }
            StarBurst(216, cy, uiAge, Gold);
            Pop("LEVEL UP", 216, cy, 25 + 15 * t + 13 * Mathf.Sin(t * Mathf.PI), Sun, 342, 2.5f);
            Ornament(127, 142);
            Label("Lv." + (level - 1) + "  →  Lv." + level + (StrataMode() ? "   次は " + needed + " XP" : "     強化を選択"), 216, 127, 18, White, 0, 262, t);
            for (int i = 0; i < 3; i++) SkillRow(i);
            bool lesson = trainingRun && level == 2;
            if (CanRedraw())
            {
                Label(lesson ? "好きなカードをタップ" : "スキルを1つ選択", 126, 682, 16, Gold);
                Button(Redraw, "引き直す  1回", 241, 656, 163, 52, 1, 16);
            }
            else Label(lesson ? "好きなカードをタップしよう" : "探索スキルを1つ選択", 216, 684, 17, Gold);
            SkillStrip(737, false);
        }

        // Separate rows avoid implying that a support is paired with the slot above.
        private void SkillStrip(float y, bool detailed)
        {
            for (int row = 0; row < 2; row++)
            {
                float cy = y + row * (detailed ? 60 : 45) - (detailed ? 0 : 11);
                Label(row == 0 ? "攻撃" : "補助", 51, cy, 14, row == 0 ? 0x78caff : Aqua);
                for (int i = 0; i < 6; i++)
                {
                    int id = row == 0 ? SlotSkill(i) : 6 + i;
                    int rank = id < 0 ? 0 : abilities[id];
                    float x = 98 + i * 57;
                    int tint = rank == 0 ? Rim : rank == 5 ? Coral : row == 0 ? 0x5abeff : Aqua;
                    Rounded(x - 23, cy - 20, 46, 40, 8, tint);
                    Rounded(x - 21, cy - 18, 42, 36, 6, Navy);
                    if (rank > 0) Tile(CardIcon(id), x, cy, 34, 34);
                    else Medal(x, cy, 8, Rim);
                    if (detailed && rank > 0) Label("Lv." + rank, x, cy + 28, 13, tint);
                }
            }
        }

        private void Paused()
        {
            if (statsOpen) { Ranking(); return; }
            bool leaving = page == Retreat;
            if (!leaving) Button(ToggleStats, "ダメージ記録", 124, 65, 184, 52, 2, 16);
            if (leaving) DismissOutside(CancelRetreat, 29, 133, 374, 584);
            Pop(leaving ? "ここで帰還しますか？" : "一時停止", 216, 167, 28, Paper, 341, 2.25f);
            Label(mode == Escort ? routes[railLine] : mode == Gates ? GateTitle() + "    " + gateNames[gateKind] : IsTrial() ? TrialGoal(mode, trialDay) : modes[mode] + "    ・    地下 " + floor + " 階", 216, 220, 17, White);
            Panel(25, 250, 382, 270);
            Label("討伐 " + down + (mode == Gates ? "    星石 " + gateStones : IsTrial() ? "   鉱脈 " + runVeins + "   結晶 " + recovered : "     採掘 " + (runIron + runOther + runCores)) + "     " + Timer(elapsed), 216, 278, 17, Aqua, 0, 347);
            SkillStrip(331, true);
            if (save.spirit > 0)
            {
                int pet = save.spirit - 1;
                Tile(176 + pet, 66, 451, 36, 36);
                Label(petNames[pet] + "    Lv." + BondLevel(pet) + "    発動 " + casts + "回", 93, 451, 15, Gold, -1, 236);
                Label(spiritPower + "%", 378, 451, 15, petTint[pet], 1, 48);
            }
            else Label("技 Lv.4  +  対応能力  →  進化", 216, 451, 15, Gold);
            Label(mode == Escort ? "終点の守護者を倒すと積荷を獲得" : mode == Gates ? "突破した門の報酬は保存済みです" : IsTrial() ? "限定挑戦の報酬は任務から受け取れます" : mode == Practice ? "訓練では報酬はありません" : "帰還しても獲得済みの素材は残ります", 216, 489, 15, White, 0, 337);
            Button(Resume, "探索を続ける", 74, 554, 284, 72);
            Button(leaving ? Leave : GiveUp, leaving ? "帰還を確定" : "帰還する", 74, 648, 284, 65, 2);
        }

        private void Summary()
        {
            if (statsOpen) { Ranking(); return; }
            if (mode == Escort) { FreightSummary(); return; }
            if (mode == Gates) { GateSummary(); return; }
            if (IsTrial()) { TrialSummary(); return; }
            bool training = mode == Practice;
            bool cleared = success && (mode == Normal || mode == Hard);
            Pollen(25, Gold);
            Tile(35, 216, 183, 321, 261, success ? 0xffab37 : 0x4c7db7, 0.51f);
            float pop = EaseOut(uiAge / 0.78f);
            float chest = 70 + 78 * pop + 45 * Mathf.Sin(pop * Mathf.PI);
            if (success)
            {
                StarBurst(216, 177, uiAge - 0.08f, Gold);
                RewardRays(216, 179, uiAge - 0.45f);
            }
            float reveal = runKeys > 0 ? EaseOut((uiAge - 0.62f) / 0.63f) : 0;
            Tile(success ? ChestArt : 1, 216, 179, chest, chest, White, 1 - reveal, 0.14f * Mathf.Sin(2 * Mathf.PI * pop));
            if (reveal > 0)
            {
                float size = 68 + 63 * reveal + 32 * Mathf.Sin(reveal * Mathf.PI);
                Tile(OpenArt, 216, 212, 120, 120, White, reveal);
                Tile(KeyArt, 216, 145 + 35 * (1 - reveal), size, size, White, reveal, -0.35f * (1 - reveal));
                StarBurst(216, 164, uiAge - 0.63f, Sun);
            }
            bool graduation = trainingRun && cleared;
            Pop(graduation ? "チュートリアル完了" : training ? "訓練終了" : mode == Mine ? "採掘完了" : success ? "探索成功" : "探索終了", 216, 66, graduation ? 26 : 30, Gold, 383, 2.45f);
            Ornament(66, graduation ? 144 : 92);
            Label(modes[mode] + "   ・   地下 " + (completed > 0 ? "" + (floor - completed) + " - " : "") + floor + " 階", 216, 278, 18, White);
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
                Tile(i == 0 ? 22 : i == 1 ? 621 : i == 2 ? OreBag : TomeArt, x, 397 + 10 * (1 - t), iconSize, iconSize, White, t);
                Label(i == 0 ? "ゴールド" : i == 1 ? "鉄鉱石" : i == 2 ? "他の鉱石" : "強化本", x, 440, 13, Mist);
                int amount = i == 0 ? runGold : i == 1 ? runIron : i == 2 ? runOther : runBooks;
                BadgeText("+" + Mathf.RoundToInt(amount * t), x, 471, 18, Paper, 0, 83, 1.55f, t);
            }
            Line(51, 497, 381, 497, 1, Rim);
            if (runKeys > 0 || runCores > 0)
            {
                Tile(runKeys > 0 ? KeyArt : OreArt + 15, 65, 535, 44, 44);
                Label((runKeys > 0 ? "装備ガシャのカギ  +" + runKeys : "") + (runCores > 0 ? "    専用素材 +" + runCores : ""), 100, 534, 16, Aqua, -1, 287);
            }
            else if (save.spirit > 0 && !training) Label(petNames[save.spirit - 1] + "    発動 " + casts + "回    絆 +" + bondGain, 216, 535, 16, Aqua);
            else Label(training ? "訓練のため報酬なし" : "獲得した素材を持ち帰りました", 216, 535, 16, Aqua);
            if (returningHome) { Homecoming(); return; }
            if (graduation) GlowText("青い灯が、さらに下の階を指している。", 216, 599, 15, Aqua);
            if (cleared) Label("次の階へ進むと技を引き継ぎ、HPが25%回復", 216, graduation ? 625 : 612, 14, Mist);
            Button(Continue, cleared ? "地下 " + pendingFloor + " 階へ" : "もう一度", 71, 646, 290, 72, 0, 21);
            Button(GoHome, "ホームへ", 124, 737, 185, 59, 2, 17);
            Button(ToggleStats, "記録", 317, 737, 91, 59, 1, 16);
        }
    }
}
