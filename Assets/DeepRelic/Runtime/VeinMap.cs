using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int OpenChart = 890, PointAtVein = 891, ConfirmVein = 892, ExitChart = 893;
        private bool chartOpen = false;
        // Only an aid to navigation. FindSeam still picks the nearest deposit for mining.
        private int pinnedSeam = -1, chartChoice = -1;
        private const float ChartLeft = 19, ChartTop = 130;
        private float chartPressY = 0;

        private bool CanSurvey()
        {
            return (mode == Normal || mode == Hard) && cave == 0 && !openingLesson &&
                ride <= 0 && passage == 0 && fall <= 0 && !bossDead && endSlow <= 0 &&
                (broken < required || bossOut);
        }

        private bool ChartTarget(int index)
        {
            return index >= 0 && index < integrity.Length && integrity[index] > 0 && index != fuse;
        }

        private float ChartX(float x)
        {
            return 216 + (x - 216) * 0.154f;
        }

        private float ChartY(float y)
        {
            return 333 + (y - 440) * 0.147f;
        }

        private void CloseChart()
        {
            chartOpen = false;
            chartChoice = -1;
            page = Field;
            layoutPage = -1;
            hitCount = 0;
        }

        private bool ChartInput(int action)
        {
            if (action == OpenChart && page == Field)
            {
                if (!CanSurvey()) return true;
                PauseGame();
                chartOpen = true;
                chartChoice = ChartTarget(pinnedSeam) ? pinnedSeam : ChartTarget(focus) ? focus : -1;
                return true;
            }
            if (page != Pause || !chartOpen) return false;
            if (action == ExitChart) CloseChart();
            else if (action == ConfirmVein && ChartTarget(chartChoice))
            {
                pinnedSeam = pinnedSeam == chartChoice ? -1 : chartChoice;
                CloseChart();
            }
            else if (action == PointAtVein)
            {
                float closest = 29;
                for (int i = 0; i < integrity.Length; i++)
                {
                    if (!ChartTarget(i)) continue;
                    float d = Dist(touchX, chartPressY, ChartX(seamX[i]), ChartY(seamY[i]));
                    if (d >= closest) continue;
                    chartChoice = i;
                    closest = d;
                }
            }
            return true;
        }

        private int VeinFrame(int i)
        {
            int family = StarSeam(i) ? 4 : SeamKind(i);
            int damage = integrity[i] <= 0 ? 3 : integrity[i] <= 0.34f ? 2 : integrity[i] < 1 ? 1 : 0;
            return VeinTile + family + damage * 5;
        }

        private void VeinChart()
        {
            int glow = roomGlow[FloorScene()];
            Rounded(9, 20, 414, 773, 16, 0x030923);
            Rounded(11, 18, 410, 770, 15, 0x667ccb);
            Rounded(14, 21, 404, 764, 13, 0x101739);
            Rounded(19, 26, 394, 92, 10, 0x202d60);
            Tile(VeinTile + FloorScene(), 55, 65, 51, 51);
            BadgeText("鉱脈図", 92, 54, 24, Gold, -1, 181, 1.6f);
            Label("地下 " + floor + " 階   " + strataNames[(floor - 1) % 5], 92, 87, 15, White, -1, 175);
            Label("鉱脈", 305, 51, 14, Mist, 0, 79);
            Pop("" + Mathf.Min(broken, required) + " / " + required, 305, 84, 18, glow, 93, 1.2f);
            NavKey(true, 383, 67);
            DismissOutside(ExitChart, 9, 18, 414, 775);

            Rounded(18, 129, 396, 409, 11, 0x426293);
            Rounded(20, 131, 392, 405, 9, 0x080f29);
            for (int i = 0; i < 8; i++)
                Rect(22, 134 + i * 50, 388, 49, i % 2 == 0 ? 0x192b4a : 0x152344);
            for (int i = 1; i < 9; i++) Rect(22 + i * 43, 134, 1, 399, 0x314469, 0.6f);
            for (int i = 0; i < twins.Length; i++)
            {
                int mate = twins[i];
                if (mate <= i || !ChartTarget(i) || !ChartTarget(mate)) continue;
                Line(ChartX(seamX[i]), ChartY(seamY[i]), ChartX(seamX[mate]), ChartY(seamY[mate]), 3, Gold);
            }
            float cx = ChartX(px), cy = ChartY(py);
            if (ChartTarget(chartChoice))
            {
                float tx = ChartX(seamX[chartChoice]), ty = ChartY(seamY[chartChoice]);
                int steps = Mathf.Max(1, Mathf.FloorToInt(Dist(cx, cy, tx, ty) / 9));
                for (int k = 1; k < steps; k++)
                {
                    float p = 1f * k / steps;
                    Medal(cx + (tx - cx) * p, cy + (ty - cy) * p, 4, Gold);
                }
            }
            for (int i = 0; i < integrity.Length; i++)
            {
                float x = ChartX(seamX[i]), y = ChartY(seamY[i]);
                if (!ChartTarget(i))
                {
                    Medal(x, y, 5, Rim);
                    continue;
                }
                if (chartChoice == i)
                {
                    Rounded(x - 18, y - 18, 36, 36, 7, Gold);
                    Rounded(x - 16, y - 16, 32, 32, 6, 0x624628);
                }
                else if (pinnedSeam == i) Tile(36, x, y, 34, 34, Gold);
                if (i == buried) { Tile(769, x, y, 32, 32); continue; }
                bool special = StarSeam(i) || SeamKind(i) > 0;
                float size = chartChoice == i ? 32 : special ? 31 : 24;
                Tile(VeinFrame(i), x, y, size, size, 0xffffff, special || chartChoice == i ? 1 : 0.80f);
            }
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0 && (e.boss || e.captain)) Medal(ChartX(e.x), ChartY(e.y), e.boss ? 13 : 8, Coral);
            }
            Tile(34, cx, cy, 15, 15, Navy);
            Tile(34, cx, cy, 10, 10, White);
            Tile(36, cx, cy, 22, 22, Aqua);
            Zone(PointAtVein, ChartLeft, ChartTop, 394, 407);
            Tile(34, 39, 560, 10, 10, Paper);
            Tile(36, 39, 560, 19, 19, Aqua);
            Label("現在地", 56, 560, 14, White, -1, 110);
            Label("鉱脈をタップして選択", 402, 560, 15, Gold, 1, 230);

            Rounded(22, 588, 388, 104, 9, 0x243568);
            if (ChartTarget(chartChoice))
            {
                int i = chartChoice, kind = SeamKind(i);
                int hits = SeamHits(i), left = Mathf.RoundToInt(integrity[i] * hits);
                string name = i == buried ? "遺晶の鉱脈" : StarSeam(i) ? "星脈" : twins[i] >= 0 ? "連鎖破壊" : kind == 1 ? "採掘加速" :
                    kind == 2 ? "硬晶" : kind == 3 ? "爆裂" : "鉱脈";
                Tile(i == buried ? 769 : VeinFrame(i), 78, 638, 82, 82);
                BadgeText(name, 136, 617, 20, SeamColor(i), -1, 166, 1.1f);
                Label(kind == 2 ? "24 XP" : "10 XP", 386, 617, 16, Gold, 1, 78);
                for (int j = 0; j < hits; j++)
                    Rect(136 + j * 23, 655, 19, 10, j < left ? SeamColor(i) : Navy);
                Label("残り " + left + " / " + hits, 386, 660, 15, White, 1, 111);
                Button(ConfirmVein, pinnedSeam == i ? "追跡を解除" : "追跡する", 216, 711, 191, 58, 0, 17);
            }
            else Label("鉱脈をタップして選択", 216, 639, 18, Paper);
            Button(ExitChart, "探索に戻る", 25, 711, 176, 58, 2, 17);
        }
    }
}
