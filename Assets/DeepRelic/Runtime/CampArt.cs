using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void CampShortcut(int action, int art, string title, float x, float y)
        {
            float rise = 3 * PressDepth(action);
            Panel(x - 44, y - 25 + rise, 88, 65, art == 610 ? 0x68cbea : Gold, 0x303879, 9);
            Tile(art, x, y - 8 + rise, 51, 51);
            Pop(title, x, y + 26 + rise, 16, White, 77, 1.2f);
            Zone(action, x - 44, y - 26, 88, 67);
        }

        private void CampScreen()
        {
            Header("星灯基地");
            Tile(600, 216, 175, 432, 192);
            Rounded(143, 87, 146, 32, 9, Dark, 0.85f);
            Label("基地  Lv." + CampLevel(), 216, 103, 17, Gold, 0, 137);
            for (int i = 0; i < 3; i++)
            {
                float x = 80 + 136 * i;
                int rank = save.buildings[i];
                if (i == house) Tile(35, x, 185, 210, 173, railColor[i], 0.72f);
                Tile(601 + 3 * i + (rank == 0 ? 0 : rank < 3 ? 1 : 2), x, 177 + PressDepth(SelectHouse + i) * 3, 120, 120);
                if (rank > 0)
                {
                    float spark = (time * 0.78f + 0.3f * i) % 1;
                    Rect(x - 23 + Mathf.Sin(9 * spark) * 4, 131 - spark * 36, 4, 4, railColor[i], 1 - spark);
                    Tile(35, x, 201, 82, 72, railColor[i], 0.41f + 0.11f * Mathf.Sin(time * 5));
                }
                Zone(SelectHouse + i, x - 64, 122, 128, 140);
                Panel(x - 64, 272, 128, 60, house == i ? Gold : Rim, house == i ? 0x574594 : 0x263560, 8);
                Label(houses[i], x, 290, 18, house == i ? Gold : White, 0, 118);
                Label("Lv." + rank, x, 315, 15, house == i ? White : Mist);
                Zone(SelectHouse + i, x - 64, 272, 128, 60);
            }
            Tile(610, (time * 47 % 500) - 34, 237, 48, 48);
            Panel(16, 344, 400, 342, 0x7476bc, 0x202c5c);
            int slots = house == 0 ? 2 : house == 1 ? 3 : 0;
            float width = 380f / (slots + 1);
            for (int j = 0; j <= slots; j++)
            {
                int job = j == 0 ? -1 : (house == 0 ? 0 : 2) + j - 1;
                int action = job < 0 ? CampBuild : SelectLesson + job;
                float mid = 26 + (j + 0.5f) * width;
                int art = job < 0 ? 603 + house * 3 : 174 + job;
                string name = job < 0 ? "施設" : job == 0 ? "武器" : job == 1 ? "防具" : petRole[job - 2];
                Panel(mid - width * 0.5f + 3, 358, width - 6, 82, job == lesson ? Gold : Rim, job == lesson ? 0x504398 : 0x192244, 7);
                float cy = 383 + 3 * PressDepth(action);
                if (job == 0 || job == 1) ItemArt(job == 0 ? save.weapon : 4, mid, cy, 46);
                else Tile(art, mid, cy, 48, 48);
                Label(name + " " + (job < 0 ? save.buildings[house] : save.lessons[job]), mid, 421, 15, White, 0, width - 14);
                if (job >= 2 && save.spirit == job - 1) Tile(CheckArt, mid + 26, 372, 22, 22);
                Zone(action, mid - width * 0.5f + 3, 358, width - 6, 82);
            }
            int next = Mathf.Min(5, CraftRank() + 1);
            string title = lesson < 0 ? houses[house] : lesson == 0 ? "武器鍛錬" : lesson == 1 ? "防具鍛錬" : petNames[lesson - 2];
            Label(title + "  Lv." + CraftRank() + (CraftRank() < 5 ? " → " + next : " MAX"), 216, 466, 20, Gold, 0, 352);
            string effect = house == 2 ? "鉱車耐久" + " " + FullHull() + (CraftRank() < 5 ? " → " + (100 + 15 * next) : "") :
                lesson < 0 ? (house == 0 ? "装備の鍛錬上限" : "精霊の鍛錬上限") + "  Lv." + next :
                lesson == 0 ? "攻撃力  +" + 4 * next : lesson == 1 ? "最大HP  +" + 40 * next :
                petSkills[lesson - 2] + "  Lv." + (BondLevel(lesson - 2) + next);
            Label(effect, 216, 496, 17, Aqua, 0, 365);
            Line(34, 515, 398, 515, 1, 0x61689c);
            if (RoomToGrow())
            {
                int free = Mathf.Max(0, save.stock[Supply()] - ReservedOre(Supply()));
                OreIcon(Supply(), 57, 553, 44);
                Label(oreNames[Supply()], 86, 541, 14, Mist, -1, 121);
                Label(free + " / " + OreCost(), 86, 565, 18, free < OreCost() ? Coral : White, -1, 121);
                Tile(611, 251, 553, 43, 43);
                Label("星火", 280, 541, 14, Mist, -1, 111);
                Label(save.embers + " / " + EmberCost(), 280, 565, 18, save.embers < EmberCost() ? Coral : White, -1, 111);
            }
            else Label(CraftRank() >= 5 ? "最大レベルです" : "先に施設を強化しよう", 216, 552, 17, Mist, 0, 351);
            bool partner = lesson >= 2;
            Button(Improve, lesson < 0 ? (CraftRank() == 0 ? "建設" : "施設強化") : "鍛錬", 31, 597, partner ? 181 : 370, 67, CanGrow() ? 0 : 2, 20);
            if (partner) Button(JoinSpirit, save.spirit == lesson - 1 ? "同行中" : "同行させる", 220, 597, 181, 67, 1, 17);
            Label("護衛で鉱石と星火を集めよう", 216, 709, 15, Mist, 0, 375);
            Button(OpenDepot, "鉱車護衛", 49, 732, 334, 66, 1, 21);
            Tile(610, 87, 760, 54, 54);
        }

        private void FreightBundle(float y, bool paid)
        {
            for (int i = 0; i < 5; i++)
            {
                float x = 70 + 73 * i;
                if (i < 3) OreIcon(i, x, y, 46);
                else Tile(i == 3 ? 611 : TomeArt, x, y, 46, 46);
                int count = i < 3 ? (paid ? bag[i] : FreightOre(i)) : i == 3 ? (paid ? delivered : FreightEmbers()) : (paid ? runBooks : (express ? 2 : 1) + railLine);
                Label("+" + count, x, y + 37, 18, i == 3 ? Gold : White);
            }
        }

        private void DepotScreen()
        {
            Header("鉱車護衛", OpenCamp);
            Tile(600, 216, 176, 432, 192, White, 0.52f);
            for (int i = 0; i < 3; i++)
            {
                float y = 94 + 92 * i;
                int target = PickLine + i;
                bool chosen = i == railLine;
                bool clear = (save.railStars & (1 << (i + (express ? 3 : 0)))) != 0;
                Panel(22, y, 388, 82, chosen ? Gold : Rim, chosen ? 0x3b397e : 0x18234c, 10);
                if (chosen) Rect(24, y + 9, 4, 64, Gold);
                Tile(35, 72, y + 39, 114, 102, railColor[i], 0.47f);
                Tile(bossIcons[railBoss[i]], 72, y + 41 + PressDepth(target) * 3, 77, 77);
                Label(routes[i], 122, y + 25, 20, chosen ? Gold : White, -1, 222);
                Label(RouteOpen(i) ? bossNames[railBoss[i]] : "前の路線クリア＋基地Lv." + (i * 2), 122, y + 56, 15, RouteOpen(i) ? railColor[i] : Mist, -1, 227);
                if (clear) Tile(CheckArt, 372, y + 41, 38, 38);
                else if (RouteOpen(i)) Tile(KeyArt, 372, y + 41, 38, 38);
                else Label("Lv." + CampLevel(), 370, y + 41, 15, Mist, 0, 60);
                Zone(target, 22, y, 388, 82);
            }
            Button(SwitchRisk, express ? "急行   90秒   報酬増加" : "通常便   無制限", 22, 376, 388, 57, express ? 0 : 1, 18);
            Label(express ? "敵が強化・鉱石と星火が2倍" : "タップで急行に切替", 216, 455, 15, express ? Coral : Mist, 0, 380);
            Panel(22, 478, 388, 140, 0x6765a6, 0x252953);
            Label((save.railStars & (1 << (railLine + (express ? 3 : 0)))) == 0 ? "初回は鍵も獲得" : "護衛報酬", 216, 500, 17, Gold, 0, 350);
            FreightBundle(548, false);
            Label("鉱車と進み、鉱脈を3本壊そう", 216, 650, 17, White, 0, 382);
            Label("汽笛で修理と範囲攻撃。終点の守護者を倒そう", 216, 682, 15, Aqua, 0, 393);
            Button(Dispatch, RouteOpen(railLine) ? "出発" : "未解放", 46, 722, 340, 72, RouteOpen(railLine) ? 0 : 2, 21);
        }

        private void RailTrack()
        {
            for (int i = 0; i < 36; i++)
            {
                float d = 32 * i;
                float x = TrackX(d), y = 520 - d, ex = TrackX(d + 32);
                if (!Visible(x, y, 130)) continue;
                Line(x - 30, y, x + 30, y, 11, 0x141733);
                Line(x - 29, y, x + 29, y, 6, i % 9 == 0 ? Gold : railLine == 1 ? 0x435d90 : 0x925553);
                if (i % 3 == 0)
                {
                    float post = x + (i % 6 == 0 ? -39 : 39);
                    Rect(post - 4, y - 12, 8, 14, Outline);
                    Rect(post - 2, y - 10, 4, 7, railColor[railLine]);
                    if (!save.simpleArt) Tile(35, post, y - 8, 36, 34, railColor[railLine], 0.6f);
                }
                for (int side = -17; side <= 17; side += 34)
                {
                    Line(x + side, y, ex + side, y - 33, 7, 0x151736);
                    Line(x + side, y, ex + side, y - 33, 4, railLine == 1 ? 0xabeeff : railLine == 2 ? 0xf6ae88 : 0xa1acda);
                }
            }
        }

        private void RailCart()
        {
            if (!bossOut) Tile(36, cartX, cartY, 357, 357, Aqua, 0.13f);
            if (whistleTime > 0)
            {
                float t = whistleTime / 0.62f;
                Tile(36, cartX, cartY, 610 * (1 - t), 610 * (1 - t), Sun, t);
                Tile(35, cartX, cartY, 300, 300, Gold, t);
            }
            Tile(34, cartX, cartY + 21, 97, 31, Dark, 0.68f);
            Tile(610, cartX, cartY - 11 + 1.5f * Mathf.Sin(travelled * 0.22f), 84, 84);
            Meter(cartX - 35, cartY + 29, 70, 8, hull / FullHull(), urgent ? Coral : Aqua);
        }

        private void RailTime(float x, float y)
        {
            Label(Timer(Mathf.CeilToInt(express ? Mathf.Max(0, 90 - clock) : clock)), x, y, 18, express && clock > 75 ? Coral : Gold, 0, 83);
        }

        private void RailHud()
        {
            Rounded(48, 72, 336, 49, 9, Dark, 0.88f);
            string task = AtStation() ? "近くの鉱脈を壊そう" : brakeTime > 0.2f ? "鉱車に戻ろう" : "鉱車を護衛";
            Label(task, 68, 88, 16, Gold, -1, 217);
            Label(broken + " / 3", 362, 88, 16, White, 1);
            Meter(66, 103, 299, 9, travelled / RailLength, Aqua);
        }

        private void RailControl()
        {
            if (bossDead) return;
            uiSlide = menuPad;
            bool ready = steam >= 100;
            Panel(108, 652, 216, 66, ready ? Sun : Rim, ready ? 0x794035 : 0x202b58, 9);
            Tile(610, 139, 681, 51, 51);
            Label(ready ? "汽笛発動！" : "汽笛  " + steam + "%", 234, 670, 16, ready ? Sun : White, 0, 131);
            Meter(172, 683, 127, 8, steam / 100f, Gold);
            Label("HP " + Mathf.CeilToInt(hull) + "/" + FullHull(), 235, 704, 14, urgent ? Coral : Aqua);
            if (ready) Zone(Whistle, 102, 641, 228, 87);
            uiSlide = 0;
        }

        private void FreightSummary()
        {
            if (success) Pollen(22, Gold);
            Label(success ? "護衛成功" : "護衛失敗", 216, 116, 32, success ? Gold : Coral);
            Label(routes[railLine] + (express ? "   急行" : "   通常便"), 216, 166, 19, White, 0, 365);
            Panel(23, 205, 386, 309, 0x807bb6, 0x242857);
            Tile(610, 88, 278, 112, 112);
            Label("鉱車耐久  " + Mathf.CeilToInt(hull) + " / " + FullHull(), 264, 253, 18, Aqua, 0, 227);
            Label(Timer(elapsed) + "     討伐 " + down, 264, 298, 17, White, 0, 217);
            Line(48, 344, 384, 344, 1, Rim);
            if (success)
            {
                FreightBundle(391, true);
                if (runKeys > 0) Tile(KeyArt, 109, 477, 35, 35);
                Label(runKeys > 0 ? "初回報酬   鍵 +1" : "護衛報酬", 223, 478, 17, Gold, 0, 187);
            }
            else
            {
                Label(hull <= 0 ? "鉱車が壊れました" : express && clock >= 90 ? "時間切れ" : "積荷を届けられませんでした", 216, 407, 18, Coral, 0, 340);
                Label("汽笛で修理と範囲攻撃。終点の守護者を倒そう", 216, 465, 14, White, 0, 346);
            }
            Button(ToggleStats, "ダメージ記録", 117, 539, 198, 53, 2, 16);
            Button(OpenCamp, "星灯基地", 23, 618, 188, 70, 0, 20);
            Button(RailAgain, "鉱車護衛", 222, 618, 187, 70, 1, 20);
            Button(GoHome, "ホーム", 99, 716, 234, 60, 2, 18);
        }
    }
}
