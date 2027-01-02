using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int Story = 14;
        private const int ReadStory = 230, AdvanceStory = 231, SkipStory = 232, TurnBack = 233, ToggleAuto = 234;
        private const float PageDuration = 5.6f;
        private string[] titles = new string[] { "真夜中の車輪", "師匠のランタン", "三度の合図" };
        private string[] script = new string[] {
            "「……こんな夜中に？」",
            "三年前に師匠が消えた坑道から、",
            "無人のトロッコが戻ってきた。",
            "荷台に残っていたのは、師匠のランタン。",
            "手に取ると、青い火がまたたいた。",
            "一度、二度……三度。",
            "三度は「ここにいる」の合図だ。",
            "師匠は、まだあの奥にいる。",
            "「待ってて。今、迎えに行くよ」"
        };
        public int storyIndex = 0, previousArt = -1;
        public bool replay = false, automatic = true;
        public float storyAge = 0;
        private float reading = 0;

        // Backgrounds are separate textures. Only the two involved in a dissolve are drawn.
        public float PreviousOpacity()
        {
            return page == Story && previousArt >= 0 ? 1 - Smooth(storyAge / 0.46f) : 0;
        }

        private void OpenStory(bool fromMenu)
        {
            replay = fromMenu;
            page = Story;
            automatic = true;
            previousArt = -1;
            storyIndex = fromMenu ? 0 : Mathf.Clamp(save.introStep, 0, titles.Length - 1);
            storyAge = reading = 0;
            reveal = 1;
            toast = 0;
            stick = false;
            holding = -1;
            axisX = axisY = 0;
            layoutPage = -1;
            hitCount = 0;
            if (!fromMenu && save.introStep >= titles.Length) CloseStory();
        }

        private void TurnPage(int next)
        {
            if (next < 0 || next >= titles.Length)
            {
                CloseStory();
                return;
            }
            previousArt = storyIndex;
            storyIndex = next;
            if (!replay) { save.introStep = next; changed = true; }
            storyAge = reading = 0;
            Sound(14);
        }

        private void CloseStory()
        {
            hitCount = 0;
            layoutPage = -1;
            previousArt = -1;
            reveal = 1;
            if (replay)
            {
                page = Options;
                replay = false;
                return;
            }
            if (save.introStep != titles.Length)
            {
                save.introStep = titles.Length;
                changed = true;
            }
            BoardLift(Normal, 1, false, true);
        }

        private void StoryInput(int action)
        {
            if (action == SkipStory) { CloseStory(); return; }
            if (action == ToggleAuto)
            {
                automatic = !automatic;
                if (automatic) reading = 0;
                return;
            }
            if (storyAge < 0.25f) return;
            if (action == TurnBack) TurnPage(storyIndex - 1);
            if (action == AdvanceStory) TurnPage(storyIndex + 1);
        }

        private void StoryStep(float dt)
        {
            if (preferenceView == LanguageView) return;
            storyAge += dt;
            if (storyIndex == 1)
            {
                for (int i = 0; i < 3; i++)
                {
                    float when = 1.55f + i * 0.78f;
                    if (storyAge >= when && storyAge - dt < when) Sound(9);
                }
            }
            if (!automatic) return;
            reading += dt;
            if (reading >= PageDuration) TurnPage(storyIndex + 1);
        }

        private void Signal(float x, float y)
        {
            float baseGlow = 0.33f + 0.08f * Mathf.Sin(storyAge * 4);
            Tile(35, x, y, 104, 104, 0x00eaff, baseGlow);
            for (int i = 0; i < 3; i++)
            {
                float t = (storyAge - 1.55f - i * 0.78f) / 0.76f;
                if (t <= 0 || t >= 1) continue;
                float p = Mathf.Sin(t * Mathf.PI);
                float d = 42 + EaseOut(t) * 223;
                Tile(35, x, y, 224, 221, 0x39eaff, 0.72f * p);
                Tile(36, x, y, d, d, 0x9ffffa, 0.33f * p * (1 - t));
                Tile(37, x, y, 96 * p, 111 * p, White, p, 0.23f * t);
                for (int j = 0; j < 8; j++)
                {
                    float a = j * Mathf.PI / 4 + i * 0.33f;
                    float r = (0.42f + 0.07f * (j % 3)) * d;
                    Medal(x + r * Mathf.Cos(a), y + r * Mathf.Sin(a), 4, Aqua, p);
                }
            }
        }

        private void StoryBook()
        {
            if (preferenceView == LanguageView) { LanguageMenu(); return; }
            float blend = 1 - PreviousOpacity();
            float lightX = storyIndex == 0 ? 223 : storyIndex == 1 ? 272 : 263;
            float lightY = storyIndex == 0 ? 322 : storyIndex == 1 ? 358 : 442;
            if (storyIndex == 1 && !save.reduceFlash) Signal(lightX, lightY);
            else
            {
                float glow = 0.42f + 0.16f * Mathf.Sin(3.8f * time);
                Tile(35, lightX, lightY, 95, 104, 0x23efff, blend * glow);
                Tile(37, lightX, lightY, 28, 31, White, blend * glow);
            }
            // Motes drift upwards around the light without consuming gameplay random numbers.
            for (int i = 0; i < (save.simpleArt ? 6 : 25); i++)
            {
                float t = (i * 0.137f + storyAge * (0.12f + (i % 4) * 0.028f)) % 1;
                float x = lightX + (i * 97 % 287 - 143) * (0.16f + 1.55f * t) + 10 * Mathf.Sin(i + storyAge * 1.8f);
                float y = lightY - t * (74 + i * 39 % 208);
                float a = blend * Mathf.Sin(t * Mathf.PI);
                Tile(35, x, y, 17, 17, Aqua, 0.58f * a);
                Tile(i % 5 == 0 ? 37 : 34, x, y, i % 5 == 0 ? 10 : 3, i % 5 == 0 ? 10 : 3, White, a);
            }
            Tile(33, 216, 64, 432, -128, Dark, 0.79f);
            Tile(33, 216, 544, 432, 262, Dark);
            Tile(33, 216, 584, 432, 182, Dark, 0.72f);
            Rect(0, 674, 432, 146, Dark);

            // Buttons take precedence over the rest of the page when their zones overlap.
            Zone(AdvanceStory, 0, 85, 432, 735);
            Rounded(19, 21, 99, 39, 18, Dark, 0.8f);
            Medal(37, 40, 8, automatic ? Aqua : Mist);
            Label(automatic ? "自動送り" : "手動送り", 77, 40, 14, automatic ? Aqua : White);
            Zone(ToggleAuto, 12, 12, 112, 58);
            Rounded(151, 21, 130, 39, 18, Dark, 0.8f);
            Label("Language", 216, 40, 15, Gold);
            Zone(OpenLanguage, 141, 12, 150, 58);
            Rounded(317, 21, 96, 39, 18, Dark, 0.8f);
            Label(replay ? "閉じる" : "スキップ", 365, 40, 15, White);
            Zone(SkipStory, 309, 12, 112, 58);

            float title = EaseOut((storyAge - 0.07f) / 0.47f);
            float lift = 14 * (1 - title);
            for (int side = -1; side <= 1; side += 2)
            {
                float x = 216 + side * 40;
                Line(x, 514, x + side * (1 + 61 * title), 514, 1, Gold, 0.7f * title);
                Medal(x, 514, 5, Gold, title);
            }
            GlowText("序  章", 216, 514, 16, Gold, title);
            GlowText(titles[storyIndex], 216, 555 + lift, 27, Gold, title);
            for (int i = 0; i < 3; i++)
            {
                float t = EaseOut((storyAge - 0.23f - i * 0.22f) / 0.4f);
                Label(script[storyIndex * 3 + i], 216, 606 + 32 * i + 12 * (1 - t), 18,
                    storyIndex == 2 && i == 2 ? Aqua : White, 0, 389, t);
            }

            for (int i = 0; i < 3; i++)
            {
                float x = 173 + i * 43;
                if (i < 2) Line(x, 714, x + 43, 714, 1, Rim);
                if (storyIndex == i) Tile(35, x, 714, 45, 45, Aqua, 0.65f);
                Medal(x, 714, i == storyIndex ? 11 : 7, i == storyIndex ? Aqua : i < storyIndex ? Gold : Rim);
                if (i == storyIndex) Medal(x, 714, 5, White);
            }
            if (!replay && save.prologuePending)
            {
                Rounded(332, 735, 92, 59, 9, 0x273463);
                Tile(612, 378, 750, 35, 35);
                Label("引き継ぎ", 378, 780, 14, Gold, 0, 80);
                Zone(OpenCloud, 330, 730, 98, 69);
            }
            if (storyIndex > 0) Arrow(TurnBack, 48, 765, -1, true);
            string step = storyIndex != 2 ? "次へ" : replay ? "設定に戻る" : "地下1階へ";
            Button(AdvanceStory, step, 110, 732, 212, 65, storyIndex == 2 ? 0 : 1, 19);
            if (automatic)
            {
                Rounded(121, 803, 190, 3, 1.5f, Rim);
                Rounded(121, 803, 190 * Mathf.Clamp(reading / PageDuration, 0, 1), 3, 1.5f, Aqua);
                if (storyIndex == 2) Rect(0, 0, 432, 820, Dark, Smooth((reading - PageDuration + 0.24f) / 0.24f));
            }
        }
    }
}
