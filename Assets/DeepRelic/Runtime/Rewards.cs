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

        // The lower edge of the last card stays fixed. Spend extra vertical
        // space on the other gaps. Pick() also uses this origin for the flight.
        private float CardTop(int pos)
        {
            return 158 + pos * 162 - (2 - pos) * menuPad * 0.22f;
        }

        private void SkillRow(int pos)
        {
            int id = cards[pos];
            bool extra = id >= 24, attack = id < 6 || id >= 12;
            int rank = extra ? 1 : abilities[id] + 1;
            bool evolution = attack && rank == 5;
            int border = evolution ? 0xff7a52 : extra ? Sun : attack ? 0x69caff : 0x52efba;
            int shade = evolution ? 0xa12d50 : extra ? 0x99512c : attack ? 0x2754aa : 0x126966;
            int face = evolution ? 0x511c43 : extra ? 0x42244c : attack ? 0x23295c : 0x163753;
            float t = save.simpleArt ? 1 : EaseOut((uiAge - (redrawnHand ? 0 : 0.13f) - pos * 0.085f) / 0.35f);
            float push = PressDepth(SelectCard + pos);
            float y = CardTop(pos) + Mathf.RoundToInt((1 - t) * 29 + push * 3);
            float opacity = uiAlpha;
            uiAlpha *= t;
            if (push > 0) border = Gold;

            // A recessed image window and a colored top edge separate the
            // three choices without obscuring the type or their touch areas.
            Rounded(14, y + 2, 404, 148, 14, 0x080d29);
            Rounded(17, y, 398, 146, 13, shade);
            Rounded(17, y, 398, 141, 13, border);
            Rounded(20, y + 3, 392, 135, 10, face);
            Rect(26, y + 4, 380, 4, border, 0.20f);
            Rect(129, y + 8, 278, 33, border, 0.09f + 0.11f * push);
            Rect(130, y + 41, 277, 1, border, 0.33f);
            Rounded(26, y + 10, 104, 121, 9, shade);
            Rounded(28, y + 11, 100, 117, 8, 0x10163d);
            int glow = evolution ? 0xff4935 : extra ? Gold : attack ? SkillTint(id) : border;
            Tile(35, 78, y + 57, 106, 104, glow, 0.52f + 0.23f * push);
            float size = (extra ? 88 : 80) * (0.78f + 0.22f * t + 0.10f * Mathf.Sin(Mathf.PI * t) - 0.055f * push);
            Tile(CardIcon(id), 78, y + (extra ? 70 : 57), size, size);
            int combo = !extra && attack ? Link(id) : -1;
            bool linked = combo >= 0 && abilities[combo] > 0;
            if (!extra)
            {
                int steps = attack ? 5 : 4;
                for (int j = 0; j < steps; j++)
                {
                    float x = 78 + 18 * (j - (steps - 1) * 0.5f);
                    bool next = j + 1 == rank;
                    Medal(x, y + 112, 10, next ? White : j < rank ? 0xff941a : 0x485686);
                    Medal(x, y + 112, 7, j < rank ? Sun : 0x1b2350);
                    if (next && !save.simpleArt && !save.reduceFlash)
                        Tile(37, x, y + 111, 18, 18, White, 0.50f + 0.35f * Mathf.Sin(3 * time));
                }
            }

            BadgeText(extra ? bonusTitle[id - 24] : skill[id], 141, y + 25, 21, Paper, -1, 159, 1.25f);
            Rounded(305, y + 11, 97, 27, 7, shade);
            string kind = extra ? "ボーナス" : evolution ? "Lv.5 進化" : (attack ? "攻撃" : "補助") + (rank == 1 ? "" : " Lv." + rank);
            Pop(kind, 353, y + 24, 15, Paper, 89, 1.10f);
            if (extra) Label("探索ボーナス", 141, y + 81, 17, Gold, -1, 256);
            else
            {
                Label(notes[id], 141, y + 58, 15.5f, 0xe2eaff, -1, 260);
                Label(Growth(id, rank), 141, y + 82, 17, evolution ? Gold : border, -1, 260);
                int partner = Partner(id);
                int owned = abilities[partner];
                bool ready = attack ? rank == 4 && owned > 0 : owned == 4 && rank == 1;
                string hint = (attack ? "進化条件  " : "進化例  ") + skill[partner];
                string state = owned > 0 ? "Lv." + owned : "未獲得";
                if (ready) state = "進化へ";
                if (evolution) { hint = "奥義を解放"; state = "MAX"; }
                Rounded(137, y + 99, 266, 31, 7, ready || evolution ? 0x862339 : 0x101639);
                Tile(CardIcon(partner), 155, y + 114, 26, 26);
                Label(hint, 174, y + 114, 14, White, -1, 156);
                Label(state, 394, y + 114, 14, ready || evolution ? Sun : owned > 0 ? Aqua : Mist, 1, 59);
                if (linked)
                {
                    Rounded(30, y + 80, 96, 21, 4, 0x101431, 0.95f);
                    Label("連携 " + skill[combo], 78, y + 90, 12, Sun, 0, 90);
                }
            }
            if (evolution && !save.simpleArt && !save.reduceFlash)
            {
                float sweep = (time * 0.40f) % 1;
                Tile(37, 28 + 375 * sweep, y + 2, 29, 26, Gold, Mathf.Sin(sweep * Mathf.PI));
                Tile(37, 403 - 375 * sweep, y + 139, 23, 22, White, Mathf.Sin(sweep * Mathf.PI));
            }
            if (choiceLock <= 0) Zone(SelectCard + pos, 17, CardTop(pos), 398, 146);
            uiAlpha = opacity;
        }

        private void Cards()
        {
            bool spark = !save.simpleArt && !save.reduceFlash;
            if (spark) Pollen(14, Gold);
            float t = save.simpleArt || redrawnHand ? 1 : EaseOut(uiAge / 0.46f);
            float cy = 64 - 0.56f * menuPad + 62 * (1 - t);
            Tile(35, 216, cy, 315, 130, 0xffad21, 0.31f);
            if (spark && !redrawnHand) StarBurst(216, cy, uiAge, Gold);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 216 + side * (110 + 20 * t);
                for (int i = 0; i < 3; i++)
                {
                    float len = 47 - 10 * i;
                    float sy = cy - 13 + 10 * i;
                    Line(x, sy, x + side * len, sy - 7, 7, 0xad531c);
                    Line(x, sy - 2, x + side * len, sy - 9, 5, i == 0 ? 0xfff7ac : Sun);
                }
                Medal(x - side * 6, cy - 1, 12, 0x47294a);
                Medal(x - side * 6, cy - 1, 9, Gold);
                Medal(x - side * 6, cy - 2, 5, Aqua);
            }
            Pop("LEVEL UP", 216, cy, 28 + 12 * t + 7 * Mathf.Sin(t * Mathf.PI), 0xffe057, 222, 2.6f);
            float caption = 116 - 0.50f * menuPad;
            Ornament(caption, 142);
            Label("Lv." + (level - 1) + "  →  Lv." + level + (StrataMode() ? "   次は " + needed + " XP" : "     強化を選択"), 216, caption, 18, White, 0, 262, t);
            for (int i = 0; i < 3; i++) SkillRow(i);
            bool lesson = trainingRun && level == 2;
            float footer = 667 + menuPad * 0.26f;
            SkillStrip(726 + menuPad * 0.52f, false);
            // Show the instruction once its final position is known. Redraw
            // is unavailable during the input lock, even on the first hand.
            if (choiceLock > 0) return;
            if (!save.simpleArt) uiAlpha *= EaseOut((uiAge - 0.60f) / 0.17f);
            if (CanRedraw())
            {
                Label("スキルを1つ選択", 122, footer, 17, Gold, 0, 202);
                Button(Redraw, "引き直す  1回", 236, footer - 25, 173, 50, 1, 17);
            }
            else Label(lesson ? "好きなカードをタップしよう" : "探索スキルを1つ選択", 216, footer, 17, Gold, 0, 380);
        }

        // Preview a held card in its real destination. Dragging off the card
        // clears menuAction and the preview, with no changes to the build.
        private void SkillStrip(float y, bool detailed)
        {
            int held = !detailed && menuAction >= SelectCard && menuAction < SelectCard + 3 ? cards[menuAction - SelectCard] : -1;
            if (held >= 24) held = -1;
            bool spell = held >= 0 && (held < 6 || held >= 12);
            int slot = spell ? SkillDestination(held) : -1;
            for (int row = 0; row < 2; row++)
            {
                float cy = y + row * (detailed ? 60 : 49);
                int color = row == 0 ? 0x79cbff : Aqua;
                Label(row == 0 ? "攻撃" : "補助", 46, cy, 14, color, 0, 54);
                for (int i = 0; i < 6; i++)
                {
                    int id = row == 0 ? SlotSkill(i) : 6 + i;
                    bool preview = held >= 0 && (row == 0 ? slot == i : held == id);
                    if (preview) id = held;
                    int rank = id < 0 ? 0 : abilities[id] + (preview ? 1 : 0);
                    bool match = held >= 0 && (spell ? row == 1 && held % 6 == i :
                        row == 0 && id >= 0 && id % 6 == held - 6 && rank < 5);
                    float x = 99 + i * 56;
                    int tint = preview || match ? Gold : rank == 0 ? 0x475989 : rank == 5 ? Coral : color;
                    Rounded(x - 23, cy - 20, 46, 40, 8, tint);
                    Rounded(x - 21, cy - 18, 42, 36, 6, preview ? 0x63385c : 0x121941);
                    if (rank > 0 || match) Tile(CardIcon(id), x, cy, 34, 34, 0xffffff, rank > 0 ? 1 : 0.50f);
                    else Medal(x, cy, 7, 0x394576);
                    if (detailed && rank > 0) Label("Lv." + rank, x, cy + 28, 13, tint);
                    if (!detailed && rank > 0) Pop("" + rank, x + 14, cy + 11, 13, preview ? Gold : White, 13, 1.1f);
                }
            }
        }

        private void Paused()
        {
            if (InRelicPopup()) { HuntOverlay(); return; }
            if (chartOpen) { VeinChart(); return; }
            if (statsOpen) { Ranking(); return; }
            bool leaving = page == Retreat;
            if (!leaving) Button(ToggleStats, "ダメージ記録", 124, 65, 184, 52, 2, 16);
            if (leaving) DismissOutside(CancelRetreat, 29, 133, 374, 584);
            NavKey(true, 384, 92);
            Pop(leaving ? "ここで帰還しますか？" : "一時停止", 216, 167, 28, Paper, 341, 2.25f);
            Label(mode == RelicHunt ? ruinNames[region] + "  ・  " + relicNames[save.relicTool] : mode == Escort ? routes[railLine] : mode == Gates ? GateTitle() + "    " + gateNames[gateKind] : IsTrial() ? TrialGoal(mode, trialDay) : modes[mode] + "    ・    地下 " + floor + " 階", 216, 220, 17, White);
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
            Label(mode == RelicHunt ? "帰還しても宝箱の遺晶は残ります" : mode == Escort ? "終点の守護者を倒すと積荷を獲得" : mode == Gates ? "突破した門の報酬は保存済みです" : IsTrial() ? "限定挑戦の報酬は任務から受け取れます" : mode == Practice ? "訓練では報酬はありません" : "帰還しても獲得済みの素材は残ります", 216, 489, 15, White, 0, 337);
            Button(Resume, "探索を続ける", 74, 554, 284, 72);
            Button(leaving ? Leave : GiveUp, leaving ? "帰還を確定" : "帰還する", 74, 648, 284, 65, 2);
        }

        private void Summary()
        {
            if (statsOpen) { Ranking(); return; }
            if (mode == RelicHunt) { HuntSummary(); return; }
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
