using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Three locations, three story plates and one last step for local state and sound.
        // The host owns I/O. Animation can catch up with the host but never run ahead of it.
        private string[] entryHints = new string[] {
            "鉱脈を壊して地層を崩そう。攻撃は自動。",
            "鉱石に近づくと採掘開始。離れると中断。",
            "守護者の赤い攻撃予告から離れよう。",
            "地下5階ごとに守護者が待ち受けている。",
            "カギはショップの装備ガシャで使える。",
            "技をLv.4まで育て、対応する能力を取ると進化。",
            "ホームの精霊から仲間を選んで一緒に探索。",
            "紫と金の星脈を壊すと精霊の力が満タン！",
            "指輪工房で追跡すると必要な鉱石に星印。",
            "限定挑戦の報酬はホームの任務で受け取ろう。"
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
                if (x >= 98 && x <= 334 && y >= 704 && y <= 774) retryLaunch = true;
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

        private void LaunchScreen()
        {
            float sparkle = launching ? loadTime : time;
            Tile(33, 216, 65, 432, -130, Dark, 0.5f);
            Tile(35, 216, 93, 388, 185, 0x268ade, 0.26f);
            Tile(43, 216, 89, 379, 90);
            Ornament(151, 85);
            GlowText("ディープレリック", 216, 151, 16, 0xffe4a0);

            // Sparks from the rails, a glint on the pick and a pulse around the lamp.
            float pulse = 0.5f + 0.5f * Mathf.Sin(5 * sparkle);
            Tile(35, 350, 551, 116, 122, 0xffab3d, 0.10f + pulse * 0.24f);
            Tile(37, 360, 267, 18 + pulse * 26, 18 + pulse * 26, 0xfff5c2, pulse, sparkle * 0.32f);
            Tile(37, 215, 66, 12 + pulse * 9, 12 + pulse * 9, White, 0.38f + 0.58f * pulse);
            for (int i = 0; i < 28; i++)
            {
                float t = (i * 0.413f + sparkle * (0.32f + 0.061f * (i % 6))) % 1;
                float dir = i % 2 == 0 ? -1 : 1;
                float x = (dir > 0 ? 301 : 86) + dir * t * (46 + i * 19 % 110);
                float y = 657 - t * (98 + i * 113 % 405);
                float light = Mathf.Sin(t * 3.14159f);
                Tile(35, x, y, 15, 16, 0xffae35, light * 0.66f);
                Tile(32, x, y, 1.6f, 3 + i % 7, 0xffdf88, light, dir * 0.4f);
            }
            Tile(33, 216, 609, 432, 204, Dark);
            Rect(0, 709, 432, 111, Dark);
            if (!launching)
            {
                Arrow(PrevHint, 47, 659, -1, true);
                Arrow(NextHint, 385, 659, 1, true);
                GlowText("探索のヒント    " + (hintIndex + 1) + " / " + entryHints.Length, 216, 659, 18, Gold);
                Label(entryHints[hintIndex], 216, 704, 15, White, 0, 383);
                Button(OpenSettings, hintsFromHome ? "ホームへ" : "設定に戻る", 100, 742, 232, 59, 2);
                return;
            }
            if (launchFailed)
            {
                GlowText("読み込めませんでした", 216, 667, 20, White);
                Button(0, "再試行", 98, 704, 236, 70);
                return;
            }
            int percent = Mathf.FloorToInt(loadShown * 100);
            Label(loadShown >= 1 ? "準備完了" : "読み込み中", 40, 655, 16, White, -1);
            Label(percent + "%", 390, 655, 18, Gold, 1);
            Rounded(37, 677, 358, 16, 8, 0xeac570);
            Rounded(38.5f, 678.5f, 355, 13, 6.5f, 0x050f22);
            float length = 348 * loadShown;
            Rounded(42, 681, length, 8, 4, 0x0ebac9);
            if (length > 5) Rounded(43, 681, length - 2, 3, 1.5f, 0x8bfff2);
            float tip = 42 + length;
            Tile(35, tip, 685, 56, 56, 0x25eae4, 0.67f + pulse * 0.23f);
            Medal(tip, 685, 15, Gold);
            Medal(tip, 685, 11, 0x03617c);
            Medal(tip, 685, 8, 0x5bfff8);
            Tile(37, tip, 685, 13, 13, White, 0.94f);
            Ornament(733, 62);
            Label("探索のヒント", 216, 733, 14, Gold);
            int index = (firstHint + Mathf.FloorToInt(loadTime / 6)) % entryHints.Length;
            Label(entryHints[index], 216, 770, 15, White, 0, 385);
            if (curtain > 0) Rect(0, 0, 432, 820, Dark, curtain * curtain);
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
