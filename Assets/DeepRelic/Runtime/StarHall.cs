using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int StarWidth = 512, StarHeight = 1430;
        public const string StarGlyphs = "やろウノ交付仲任冷利務印可員己御曜更梟森流満焔物狐球盾絆緒翠被象貨週除雪";

        private void StarBanner(int kind, float y, float w, float h)
        {
            float srcW = Mathf.Min(510, 112 * w / h);
            float srcH = Mathf.Min(112, 510 * h / w);
            UiQuad(2304 - srcW * 0.5f, 569 + 114 * kind - srcH * 0.5f, srcW, srcH, 216, y, w, h, 0, 0xffffff, 1);
        }

        private void TaskHall()
        {
            Header("探索任務");
            int pts = Points(weekView);
            bool ready = CanClaim(weekView);
            for (int j = 0; j < 2; j++)
            {
                float x = 23 + 196 * j;
                bool active = weekView == (j == 1);
                Rounded(x, 88, 190, 44, 10, active ? 0x1f70ae : 0x17314c);
                if (active) Rounded(x + 33, 128, 124, 4, 2, Aqua);
                Label(j == 0 ? "デイリー" : "ウィークリー", x + 95, 109, 18, active ? White : Mist);
                if (CanClaim(j == 1)) Ping(x + 167, 103);
                Zone(j == 0 ? ShowDaily : ShowWeekly, x, 86, 190, 48);
            }
            Panel(20, 143, 392, 129, 0x587291, 0x10243c);
            Tile(191, 44, 163, 29, 29);
            Label(pts + (weekView ? " / 300 pt" : " / 100 pt"), 65, 163, 16, Sun, -1);
            Label(weekView ? "月曜 0時 更新" : "毎日 0時 更新", 393, 163, 14, Mist, 1);
            Meter(45, 206, 342, 11, pts / (weekView ? 300f : 100f), Gold);
            for (int i = 0; i < 4; i++)
            {
                int k = (weekView ? 4 : 0) + i;
                float x = 73 + 95 * i;
                bool taken = ((weekView ? save.weeklyMask : save.dailyMask) & (1 << i)) != 0;
                bool lit = ReadyBox(weekView, i);
                float y = 205 + (lit ? Mathf.Sin(time * 4) * 3 : 0);
                if (lit) Tile(35, x, y, 84, 74, Sun, 0.82f);
                Tile(taken ? CheckArt : lit ? OpenArt : ChestArt, x, y, 47, 47, White, taken || lit ? 1 : 0.74f);
                Label(milestones[k] + "pt", x, 235, 13, pts >= milestones[k] ? Sun : Mist);
                Label(taken ? "受取済" : prizes[k], x, 254, 13, taken ? Aqua : White, 0, 84);
                if (taken && prizeAge < 1 && (prizeBits & (1 << i)) != 0) StarBurst(x, 205, prizeAge, Gold);
                if (lit) Zone(SingleBox + i, x - 41, 182, 82, 83);
            }
            for (int i = 0; i < (weekView ? 10 : 8); i++)
            {
                int k = (weekView ? 10 : 0) + i;
                float step = weekView ? 35 : 43;
                float y = 278 + (i + 0.5f) * step;
                bool done = save.tasks[k] >= goals[k];
                Rounded(20, y - step * 0.5f + 1, 392, step - 2, 7, done ? 0x10443f : i % 2 == 0 ? 0x142d48 : 0x102541, 0.94f);
                Tile(done ? CheckArt : dutyArt[i], 43, y, 29, 29);
                Label(duties[i], 66, y, 15, done ? Aqua : White, -1, 172);
                Label(save.tasks[k] + "/" + goals[k], 310, y, 14, done ? Aqua : Mist, 1, 71);
                Label("+" + values[k] + "pt", 393, y, 14, Gold, 1, 68);
            }
            Button(ToTrials, "限定挑戦", 21, 642, 147, 61, 1, 17);
            if (ready) Button(CollectTasks, "まとめて受け取る", 174, 642, 238, 61, 0, 17);
            else Label(pts == (weekView ? 300 : 100) ? "報酬はすべて受け取り済み" : "帰還後にカウントされます", 293, 672, 16, Mist, 0, 228);
        }

        private string RecordTime(int ticks)
        {
            if (ticks <= 0) return "未クリア";
            return Mathf.FloorToInt(ticks / 100f) + "." + (ticks % 100 < 10 ? "0" : "") + (ticks % 100) + " 秒";
        }

        private void TrialHall()
        {
            Header("限定挑戦");
            int day = save.missionDay, bossId = WeekOf(day) % 12;
            for (int i = 0; i < 2; i++)
            {
                float y = 94 + i * 276;
                int kind = Daily + i, best = i == 0 ? save.bestDay : save.bestWeek;
                int tint = i == 0 ? Gold : 0xd6b0ff;
                Panel(18, y, 396, 260, tint, 0x0b2039, 13);
                StarBanner(i + 1, y + 57, 386, 101);
                Tile(33, 216, y + 83, 386, 55, Dark);
                Pop(modes[kind], 126, y + 81, 23, White, 190);
                if (i == 1) Tile(bossIcons[bossId], 343, y + 62, 88, 88);
                else Tile(189, 343, y + 62, 80, 80);
                Label(i == 0 ? "毎日 0時 更新" : "月曜 0時 更新", 38, y + 126, 14, tint, -1);
                Label(i == 0 ? "90秒" : "150秒  ・  " + bossNames[bossId], 393, y + 126, 15, tint, 1, 209);
                Label(TrialGoal(kind, day), 38, y + 157, 18, White, -1, 352);
                Line(37, y + 180, 395, y + 180, 1, Rim);
                Label("自己ベスト", 44, y + 202, 14, Mist, -1);
                Label(RecordTime(best), 44, y + 231, 20, best > 0 ? Aqua : White, -1, 147);
                Button(i == 0 ? StartDaily : StartWeekly, best == 0 ? "挑戦する" : "再挑戦", 205, y + 187, 196, 65, i == 0 ? 0 : 1, 18);
            }
            Label("初回クリアで任務が進みます", 216, 654, 17, Sun);
            Label("装備はそのまま。階の進行と戦利品はありません", 216, 682, 14, Mist, 0, 381);
        }

        private void TrialHud()
        {
            Rounded(38, 70, 356, 43, 12, Dark, 0.91f);
            Label("鉱脈   " + Mathf.Min(broken, required) + " / " + required, 55, 85, 15, White, -1, 143);
            string targetText = mode == Weekly ? "守護者を倒せ" : trialDay % 3 == 0 ? "全力で採掘！" :
                trialDay % 3 == 1 ? "討伐   " + Mathf.Min(DailyHunt, down) + " / " + DailyHunt : "結晶   " + Mathf.Min(DailyCrystals, recovered) + " / " + DailyCrystals;
            Label(targetText, 375, 85, 15, mode == Weekly ? 0xe3bfff : Gold, 1, 155);
            Meter(55, 97, 322, 10, Mathf.Min(1, 1f * broken / required), mode == Weekly ? 0xc871fa : Gold);
        }

        private void TrialSummary()
        {
            Pollen(21, Gold);
            int best = mode == Daily ? save.bestDay : save.bestWeek;
            Pop(success ? "挑戦成功" : elapsed >= (mode == Daily ? 90 : 150) ? "時間切れ" : "挑戦終了", 216, 104, 32, Gold, 338);
            Panel(24, 158, 384, 430, Rim, 0x0a1c33);
            StarBanner(mode == Daily ? 1 : 2, 217, 372, 103);
            Tile(35, 216, 223, 220, 203, Gold, 0.78f);
            Tile(success ? 191 : 189, 216, 224, 114, 114);
            if (success) StarBurst(216, 224, uiAge, Gold);
            Label(modes[mode], 216, 311, 21, White);
            Label(RecordTime(Mathf.CeilToInt(elapsed * 100)), 216, 360, 31, Sun);
            Label(staleTrial ? "更新をまたいだため記録対象外" : newBest ? "自己ベスト更新！" : "自己ベスト   " + RecordTime(best), 216, 405, 17, Aqua);
            Line(52, 437, 380, 437, 1, Rim);
            Label("鉱脈 " + runVeins + "    討伐 " + down + "    結晶 " + recovered, 216, 466, 16, White);
            if (save.spirit > 0) Label(petNames[save.spirit - 1] + "    発動 " + casts + "回    絆 +" + bondGain, 216, 503, 15, Mist);
            Label(CanClaim(false) || CanClaim(true) ? "ホームの任務で報酬を受け取れます" : "デイリー " + Points(false) + "pt    ウィークリー " + Points(true) + "pt", 216, 550, 16, Gold);
            Button(Continue, "もう一度", 71, 622, 290, 70, 0, 20);
            Button(GoHome, "ホームへ", 75, 710, 177, 60, 2, 17);
            Button(ToggleStats, "記録", 256, 710, 100, 60, 1, 17);
        }
    }
}
