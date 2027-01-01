using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Six units for decoded artwork. The host resolves the final unit after initialization.
        // The host owns I/O. Animation can catch up with the host but never run ahead of it.
        private string[] entryHints = new string[] {
            "攻撃は自動。鉱脈を壊して地層を崩そう。",
            "鉱石に近づくと採掘が始まり、離れると止まる。",
            "守護者の攻撃は赤い予告が目印。すぐに離れよう。",
            "地下5階ごとに守護者が待ち受けている。",
            "ショップでカギを使って装備ガシャを引こう。",
            "技をLv.4にして、進化に必要な能力をそろえよう。",
            "連れていく精霊はホームで選べる。",
            "紫と金の星脈を壊すと精霊の力が満タン！",
            "指輪工房で追跡すると、必要な鉱石に星がつく。",
            "限定挑戦の報酬はホームの「任務」で受け取れる。"
        };
        public bool launching = false, launchFailed = false, retryLaunch = false;
        public float loadTarget = 0, loadShown = 0, reveal = 0;
        public const int Guide = 13;
        private const int BrowseHints = 220, PrevHint = 221, NextHint = 222;
        private int hintIndex = 0;
        private float loadTime = 0, curtain = 0;
        private int firstHint = 0;
        private bool firstVisit = false;
        public bool openingLesson = false, trainingRun = false;

        public void StartLoading(int hint)
        {
            launching = true;
            firstVisit = false;
            launchFailed = retryLaunch = false;
            loadTarget = loadShown = loadTime = curtain = reveal = 0;
            hitCount = 0;
            layoutPage = -1;
            firstHint = Mathf.Max(0, hint) % entryHints.Length;
        }

        public void ReportLoad(int completed, float fraction)
        {
            if (!launching || launchFailed) return;
            float next = (Mathf.Clamp(completed, 0, 6) + Mathf.Clamp(fraction, 0, 1)) / 7;
            loadTarget = Mathf.Max(loadTarget, Mathf.Min(0.99f, next));
        }

        public void FinishLoading(bool ok)
        {
            if (!launching || launchFailed || loadTarget >= 1) return;
            if (ok) loadTarget = 1;
            else launchFailed = true;
        }

        private void ShowDestination(bool fade)
        {
            launching = false;
            if (firstVisit && page == Home) OpenStory(false);
            reveal = fade ? 1 : 0;
            hitCount = 0;
            layoutPage = -1;
        }

        private void LoadingTap(float x, float y)
        {
            if (launchFailed)
            {
                if (x >= 98 && x <= 334 && y >= RetryTop() && y <= RetryTop() + 70) retryLaunch = true;
                return;
            }
            // Once resources are available a tap can skip the entire visual transition.
            if (loadTarget >= 1) ShowDestination(false);
        }

        private void LoadingStep(float dt)
        {
            loadTime += dt;
            if (launchFailed) return;
            loadShown = Mathf.Min(loadTarget, loadShown + dt * 1.1f);
            if (loadShown < 1) return;
            curtain += dt * 3;
            if (curtain >= 1) ShowDestination(true);
        }

        // Both clients use the same vanishing point and idle animation in the hint viewer.
        private void RailScene(float t)
        {
            float horizon = 528 + 0.288f * menuPad;
            float title = 126 - 0.56f * menuPad;
            bool moving = !save.simpleArt && !launchFailed;
            bool glints = moving && !save.reduceFlash;
            float pulse = glints ? 0.5f + 0.5f * Mathf.Sin(t * 5) : 0.5f;
            float enter = launching && moving ? EaseOut(t / 0.58f) : 1;
            float size = Mathf.RoundToInt((320 + 0.21f * menuPad) * (0.67f + enter * 0.33f));
            float center = 216 + size * 0.03125f;
            float bounce = moving ? Mathf.RoundToInt(2 * Mathf.Sin(t * 19) + Mathf.Sin(t * 30)) : 0;
            float y = horizon - 0.295f * size + bounce;
            float floorY = horizon + 0.185f * size;
            Tile(35, 216, title, 510, 303, 0x2e53ff, 0.37f);
            Tile(43, 216, title, 344, 190);
            if (save.language != 1)
            {
                float sub = title + 119;
                for (int i = -1; i <= 1; i += 2)
                {
                    Rect(i < 0 ? 85 : 299, sub - 1, 48, 2, 0x6479d7);
                    Medal(216 + i * 83, sub, 6, Gold);
                }
                Pop("ディープレリック", 216, sub, 16, 0xffeeac, 145, 1.25f);
            }
            if (glints)
            {
                float star = 0.5f + 0.5f * Mathf.Sin(t * 6 + 1);
                Tile(37, 108, title - 61, 12 + 27 * star, 13 + 29 * star, White, star);
                Tile(37, 353, title + 5, 40 - 26 * star, 42 - 30 * star, White, 1 - star);
                Tile(35, 216, title + 79, 76, 60, 0x39fbff, 0.2f + 0.25f * pulse);
                Tile(35, 55, 322 - 0.215f * menuPad, 85, 85, 0xffa536, 0.29f + pulse * 0.25f);
                Tile(35, 398, 403 - 0.017f * menuPad, 65, 65, 0xff9133, 0.56f - pulse * 0.16f);
                for (int i = 0; i < 16; i++)
                {
                    float age = (i * 0.271f + t * 0.64f) % 1;
                    float dx = (i % 2 == 0 ? -1 : 1) * (14 + (i * 47 % 157) + 63 * age);
                    float light = Mathf.Sin(age * Mathf.PI);
                    Tile(37, 216 + dx, horizon - (64 + (i * 67 % 176)) * age, 11, 13, White, light * 0.76f);
                }
            }
            Tile(34, 216, floorY - 3, size * 0.78f, size * 0.15f, 0x090d36, 0.85f);
            // The track opens out from the centre. Highlights accelerate towards the camera.
            if (moving)
            {
                for (int i = 0; i < 6; i++)
                {
                    float d = (i / 6f + t * 0.87f) % 1;
                    float r = 28 + d * d * 202;
                    for (int side = -1; side <= 1; side += 2)
                    {
                        float slope = 0.75f + 0.0018f * menuPad;
                        float tail = r - 8 - 34 * d;
                        Line(216 + side * tail, horizon + tail * slope, 216 + side * r, horizon + r * slope,
                            1 + 4 * d, 0xfff8aa, 0.74f * Mathf.Sin(d * Mathf.PI));
                    }
                }
            }
            int frame = moving ? Mathf.FloorToInt(t * 12) % 4 : 0;
            if (moving && t % 3.8f > 3.68f) frame = 4;
            Tile(670 + frame, center, y, size, size);
            if (glints)
            {
                Tile(35, center + size * 0.25f, y + size * 0.23f, 111, 109, 0xffa321, 0.43f + pulse * 0.22f);
                Tile(35, center, y + size * 0.23f, 92, 92, 0x41faff, 0.48f - pulse * 0.19f);
                Tile(37, center + 0.235f * size, y - 0.408f * size, 17 + pulse * 29, 18 + pulse * 32, White, pulse);
                for (int i = 0; i < 20; i++)
                {
                    int sign = i % 2 == 0 ? 1 : -1;
                    float age = (i * 0.377f + t * (1.7f + (i % 4) * 0.29f)) % 1;
                    float x = 216 + sign * (size * 0.233f + age * (52 + i * 37 % 87));
                    float sy = floorY - (18 + i * 17 % 66) * age + 56 * age * age;
                    float light = 1 - age;
                    Tile(35, x, sy, 27, 23, 0xff7429, 0.84f * light);
                    Tile(32, x, sy, 4 + 11 * light, 3, 0xffe785, light, sign * (age - 0.44f));
                }
            }
        }

        private void RailMeter(float bar)
        {
            bool ready = loadShown >= 1;
            int tint = ready ? 0x73ffcc : 0x77faff;
            string state = ready ? "準備完了" : "読み込み中";
            string percent = Mathf.FloorToInt(loadShown * 100) + "%";
            BadgeText(state, 37, bar - 30, 18, Paper, -1, 235, 1.5f);
            BadgeText(percent, 394, bar - 31, 22, tint, 1, 95, 1.85f);
            Rounded(32, bar - 11, 368, 25, 9, 0x080a2c);
            Rounded(32, bar - 11, 368, 22, 9, 0x809ef9);
            Rounded(34, bar - 9, 364, 18, 7, 0x171c58);
            float width = 350 * loadShown;
            if (width > 0)
            {
                Rect(41, bar - 6, width, 12, ready ? 0x12bfa1 : 0x1877ff);
                Rect(41, bar - 6, width, 8, ready ? 0x49f7b1 : 0x23d8ff);
                Rect(41, bar - 6, width, 3, 0xd1ffff);
            }
            for (int i = 1; i < 7; i++) Rect(40 + i * 50, bar - 6, 2, 12, 0x182559, 0.85f);
            float x = 41 + width;
            Tile(35, x, bar, 79, 60, tint, 0.55f);
            Medal(x, bar, 22, 0x1a1b49);
            Medal(x, bar, 18, Gold);
            Medal(x, bar, 14, 0x1665b7);
            Medal(x, bar, 10, tint);
            Medal(x - 1, bar - 2, 5, White);
        }

        private void LaunchScreen()
        {
            float t = launching ? loadTime : time;
            RailScene(t);
            float bar = 663 + menuPad * 0.60f;
            Tile(33, 216, bar - 41, 432, 76, 0x090d33);
            Rect(0, bar - 3, 432, 823 + menuPad - bar, 0x090d33);
            if (!launching)
            {
                NavKey(true, 389, 40 - menuPad);
                DismissOutside(BackTarget(), 15, 100 - menuPad, 402, 712 + 2 * menuPad);
                float line = 659 + menuPad * 0.58f;
                Arrow(PrevHint, 47, line, -1, true);
                Arrow(NextHint, 385, line, 1, true);
                Pop("探索のヒント    " + (hintIndex + 1) + " / " + entryHints.Length, 216, line, 19, Lavender, 275);
                Label(entryHints[hintIndex], 216, 705 + menuPad * 0.70f, 17, White, 0, 390);
                Button(OpenSettings, hintsFromHome ? "ホームへ" : "設定に戻る", 92, 742 + 0.84f * menuPad, 248, 59, 1);
                return;
            }
            if (launchFailed)
            {
                Label("読み込めませんでした", 216, bar, 20, White, 0, 390);
                Button(0, "再試行", 98, RetryTop(), 236, 70);
                return;
            }
            RailMeter(bar);
            float hint = 722 + menuPad * 0.80f;
            for (int d = -1; d <= 1; d += 2)
            {
                Rect(d < 0 ? 42 : 298, hint - 1, 92, 2, 0x465799);
                Medal(216 + d * 79, hint, 6, 0x88acec);
            }
            Pop("探索のヒント", 216, hint, 15, Lavender, 135, 1.15f);
            int index = (firstHint + Mathf.FloorToInt(t / 6)) % entryHints.Length;
            Label(entryHints[index], 216, hint + 38, 17, White, 0, 388);
            if (curtain > 0) Rect(0, -menuPad, 432, 820 + 2 * menuPad, 0x090d33, curtain * curtain);
        }

        private float RetryTop()
        {
            return 704 + 0.79f * menuPad;
        }

        private void MovementLesson()
        {
            // The marker demonstrates the gesture. A drag anywhere on the field works.
            float sweep = 0.5f - 0.5f * Mathf.Cos(time * 3.9f);
            float x = 155 + 122 * sweep;
            Tile(33, 216, 745, 432, 184, Dark);
            float appear = EaseOut(uiAge / 0.46f);
            Rounded(82, 73, 268, 34, 16, Dark, 0.91f);
            Label("地下1階   ・   チュートリアル", 216, 90, 16, Gold);
            Rounded(47, 112, 338, 110, 18, Dark, 0.92f * appear);
            GlowText("画面をドラッグして移動", 216, 140 + 10 * (1 - appear), 22, Gold, appear);
            Label("光る鉱脈に近づくと自動で採掘", 216, 174, 16, White, 0, 319, appear);
            Label("敵が落とす結晶を拾うと XP 獲得！", 216, 200, 14, Aqua, 0, 319, appear);
            Rounded(114, 641, 204, 64, 32, Dark, 0.79f);
            Line(149, 673, 283, 673, 2, Aqua, 0.5f);
            for (int i = -1; i <= 1; i += 2)
            {
                Tile(Chevron, 216 + i * 74, 673, i * 20, 20);
            }
            Tile(35, x, 673, 70, 70, Aqua, 0.8f);
            Tile(36, x, 673, 44, 44, Aqua);
            Tile(34, x, 673, 29, 29, White);
            Button(GoHome, "ホームへ", 134, 734, 164, 56, 2, 16);
        }

        private void Arrival()
        {
            // These assets are already in memory. Announce the location without delaying play.
            float enter = Mathf.Clamp((1.4f - intro) * 5, 0, 1);
            float a = Mathf.Min(enter, Mathf.Clamp(intro * 3, 0, 1));
            float width = 202 + 116 * enter;
            Rounded(216 - width / 2, 68, width, 24, 10, Dark, 0.9f * a);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 216 + side * (width / 2 - 18);
                Medal(x, 80, 5, Gold, a);
                Line(x, 80, x - side * 18, 80, 1, Gold, a * 0.72f);
            }
            string title = trainingRun ? "地下1階   ・   チュートリアル" : mode == Practice ? modes[mode] : (floor > 30 ? "無限 " : "地下 ") + floor + " 階   ・   " + ZoneName();
            Label(title, 216, 80, 13, Gold, 0, width - 74, a);
        }
    }
}
