using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void CampShortcut(int action, int art, string title, float x, float y)
        {
            float rise = 3 * PressDepth(action);
            int shade = art == 610 ? 0x275689 : 0x654288;
            int accent = art == 610 ? 0x76ebff : 0xffda71;
            Panel(x - 44, y - 25 + rise, 88, 65, accent, shade, 9);
            Rect(x - 42, y + 12 + rise, 84, 22, Navy, 0.78f);
            Rect(x - 40, y + 11 + rise, 80, 2, accent, 0.68f);
            Tile(35, x, y - 7 + rise, 86, 62, accent, 0.26f);
            Tile(art, x, y - 9 + rise, 50, 50);
            if (!save.simpleArt && art == 610)
                Tile(37, x + 3, y - 24 + rise, 15, 15, White, Mathf.Max(0, Mathf.Sin(3 * time)), time);
            Pop(title, x, y + 26 + rise, 16, Lilac, 77, 1.5f);
            Zone(action, x - 44, y - 26, 88, 67);
        }

        private void CampScreen()
        {
            float slide = uiSlide;
            uiSlide = slide - menuPad;
            Header("星灯基地");
            float skyline = 192 + 0.48f * menuPad;
            Tile(600, 216, 79 + skyline / 2, 432, skyline);
            Rect(0, 79, 432, 0.75f * skyline, Navy, 0.19f);
            Rounded(143, 87, 146, 32, 9, Dark, 0.85f);
            Pop("基地  Lv." + CampLevel(), 216, 103, 17, Paper, 137, 1.5f);
            uiSlide = slide - menuPad * 0.52f;
            float age = time - builtAt;
            for (int i = 0; i < 3; i++)
            {
                float x = 80 + 136 * i;
                int rank = save.buildings[i];
                int hue = i == 0 ? 0xffb649 : i == 1 ? 0xef9bff : 0x64dcff;
                bool selectedHouse = i == house;
                float tap = PressDepth(SelectHouse + i);
                float jump = builtHouse == i && age < 0.46f && !save.simpleArt ? 8 * Mathf.Sin(age * 13.66f) * (1 - age / 0.46f) : 0;
                float y = 174 + tap * 3 - jump;
                Tile(34, x, 227, 127, 24, Dark, 0.71f);
                if (selectedHouse) Tile(35, x, y + 8, 191, 150, hue, 0.75f);
                Tile(601 + 3 * i + (rank == 0 ? 0 : rank < 3 ? 1 : 2), x, y, 120, 120, selectedHouse ? 0xffffff : 0xd8daf7);
                if (!save.simpleArt)
                {
                    if (rank > 0 || i == 1)
                    {
                        float light = y + (i == 1 ? (rank == 0 ? -8 : 18) : 30);
                        Tile(35, x, light, 80, 76, hue, 0.43f + 0.15f * Mathf.Sin(time * 5 + i));
                        for (int n = 0; n < 3; n++)
                        {
                            float t = (time * 0.69f + 0.3f * i + n / 3f) % 1;
                            float dx = i == 0 ? -38 : i == 2 ? 31 : 0;
                            Tile(37, x + dx + Mathf.Sin(9 * t + n) * 12, y - 43 * t, 9, 10, hue, 1 - t, t);
                        }
                    }
                    if (i == builtHouse) StarBurst(x, y + 10, age, hue);
                }
                Zone(SelectHouse + i, x - 64, 122, 128, 140);
                Panel(x - 64, 272, 128, 60, selectedHouse ? Gold : Rim, selectedHouse ? 0x50479b : 0x283667, 8);
                if (selectedHouse)
                {
                    Medal(x, 272, 12, Gold);
                    Medal(x, 272, 5, 0xcc7525);
                }
                Pop(houses[i], x, 290, 18, selectedHouse ? Paper : Lavender, 118, 1.5f);
                Label("Lv." + rank, x - 32, 313, 14, selectedHouse ? White : Mist, 0, 42);
                for (int k = 0; k < 5; k++)
                    Medal(x - 3 + k * 12, 314, 7, k < rank ? hue : 0x0d1b45);
                Zone(SelectHouse + i, x - 64, 272, 128, 60);
            }
            float cart = save.simpleArt ? 150 : (time * 47 % 500) - 34;
            Tile(34, cart, 258, 49, 10, Dark, 0.78f);
            Tile(610, cart, 240 + (save.simpleArt ? 0 : Mathf.Sin(cart * 0.22f)), 48, 48);
            uiSlide = slide - menuPad * 0.26f;
            Panel(16, 344, 400, 342 + 0.70f * menuPad, 0x808bd1, 0x262f65);
            Rect(20, 447, 392, 65 + 0.41f * menuPad, 0x343e80);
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
            uiSlide = slide - 0.06f * menuPad;
            int next = Mathf.Min(5, CraftRank() + 1);
            string title = lesson < 0 ? houses[house] : lesson == 0 ? "武器鍛錬" : lesson == 1 ? "防具鍛錬" : petNames[lesson - 2];
            Label(title + "  Lv." + CraftRank() + (CraftRank() < 5 ? " → " + next : " MAX"), 216, 466, 20, Gold, 0, 352);
            string effect = house == 2 ? "鉱車耐久" + " " + FullHull() + (CraftRank() < 5 ? " → " + (100 + 15 * next) : "") :
                lesson < 0 ? (house == 0 ? "装備の鍛錬上限" : "精霊の鍛錬上限") + "  Lv." + next :
                lesson == 0 ? "攻撃力  +" + 4 * next : lesson == 1 ? "最大HP  +" + 40 * next :
                petSkills[lesson - 2] + "  Lv." + (BondLevel(lesson - 2) + next);
            Label(effect, 216, 496, 17, Aqua, 0, 365);
            uiSlide = slide + 0.15f * menuPad;
            Line(24, 515, 408, 515, 1, 0x7483c2);
            Medal(216, 515, 8, Gold);
            if (RoomToGrow())
            {
                int free = Mathf.Max(0, save.stock[Supply()] - ReservedOre(Supply()));
                OreIcon(Supply(), 57, 553, 44);
                Label(oreNames[Supply()], 86, 541, 14, Mist, -1, 121);
                BadgeText(free + " / " + OreCost(), 86, 565, 18, free < OreCost() ? Coral : White, -1, 121);
                Tile(611, 251, 553, 43, 43);
                Label("星火", 280, 541, 14, Mist, -1, 111);
                int cost = EmberCost();
                if (cost > 0) BadgeText(save.embers + " / " + cost, 280, 565, 18, save.embers < cost ? Coral : White, -1, 111);
                else Label("所持  " + save.embers, 280, 565, 17, Gold, -1, 111);
            }
            else Label(CraftRank() >= 5 ? "最大レベルです" : "先に施設を強化しよう", 216, 552, 17, Mist, 0, 351);
            uiSlide = slide + 0.44f * menuPad;
            bool partner = lesson >= 2;
            Button(Improve, lesson < 0 ? (CraftRank() == 0 ? "建設" : "施設強化") : "鍛錬", 31, 597, partner ? 181 : 370, 67, CanGrow() ? 0 : 2, 20);
            if (partner) Button(JoinSpirit, save.spirit == lesson - 1 ? "同行中" : "同行させる", 220, 597, 181, 67, 1, 17);
            uiSlide = slide + 0.81f * menuPad;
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
                Pop("+" + count, x, y + 37, 18, i == 3 ? Gold : Paper, 73);
            }
        }

        private void DepotScreen()
        {
            float slide = uiSlide;
            uiSlide = slide - menuPad;
            Header("鉱車護衛", OpenCamp);
            Tile(600, 216, 176, 432, 192, White, 0.52f);
            for (int i = 0; i < 3; i++)
            {
                uiSlide = slide + (-0.85f + 0.23f * i) * menuPad;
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
            uiSlide = slide - 0.15f * menuPad;
            Button(SwitchRisk, express ? "急行   90秒   報酬増加" : "通常便   無制限", 22, 376, 388, 57, express ? 0 : 1, 18);
            Label(express ? "敵が強化・鉱石と星火が2倍" : "タップで急行に切替", 216, 455, 15, express ? Coral : Mist, 0, 380);
            uiSlide = slide + 0.14f * menuPad;
            Panel(22, 478, 388, 140, 0x6765a6, 0x252953);
            Label((save.railStars & (1 << (railLine + (express ? 3 : 0)))) == 0 ? "初回は鍵も獲得" : "護衛報酬", 216, 500, 17, Gold, 0, 350);
            FreightBundle(548, false);
            uiSlide = slide + 0.52f * menuPad;
            Label("鉱車と進み、鉱脈を3本壊そう", 216, 650, 17, White, 0, 382);
            Label("汽笛で修理と範囲攻撃。終点の守護者を倒そう", 216, 682, 15, Aqua, 0, 393);
            uiSlide = slide + 0.88f * menuPad;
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
            Pop(Timer(Mathf.CeilToInt(express ? Mathf.Max(0, 90 - clock) : clock)), x, y, 18, express && clock > 75 ? Coral : Gold, 83);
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
            if (ready) Tile(35, 139, 683, 90, 77, Gold, 0.45f);
            Tile(612, 139, 681, 51, 51);
            Label(ready ? "汽笛発動！" : "汽笛  " + steam + "%", 234, 670, 16, ready ? Sun : White, 0, 131);
            Meter(172, 683, 127, 8, steam / 100f, Gold);
            Label("HP " + Mathf.CeilToInt(hull) + "/" + FullHull(), 235, 704, 14, urgent ? Coral : Aqua);
            if (ready) Zone(Whistle, 102, 641, 228, 87);
            uiSlide = 0;
        }

        private void FreightSummary()
        {
            if (success) Pollen(22, Gold);
            Pop(success ? "護衛成功" : "護衛失敗", 216, 116, 32, success ? Gold : Coral, 344, 2.6f);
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
