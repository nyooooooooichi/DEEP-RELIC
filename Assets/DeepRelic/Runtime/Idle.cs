using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int OpenIdle = 240, ClaimIdle = 241, QuickIdle = 242, AcceptQuick = 243, CloseIdle = 244;
        private const int QuickMinutes = 120, DailyEnergy = 30, Price = 15, AdLength = 8;
        private int initialAway = 0, idleSeconds = 0;
        private long idleNow = 0;
        public int idleView = 0;
        public bool idlePaused = false;
        private float adElapsed = 0, idleAge = 0, idleScale = 0, idleX = 0, idleY = 0, idleSwing = 0;
        private bool idleDigging = false;
        private int idleSide = 1, receiptMinutes = 0;
        private float receiptAge = 0;

        // Both hosts pass Unix seconds and the same JST calendar day, including after suspension.
        public void SyncIdle(long stamp, int day)
        {
            if (stamp <= 0 || day <= 0) return;
            if (save.quickDay < day)
            {
                save.quickDay = day;
                save.quickUsed = 0;
                save.energy = DailyEnergy;
                if (page == Offline) CloseIdleOverlay();
                changed = true;
            }
            if (save.prologuePending)
            {
                idleNow = 0;
                save.idleSince = 0;
                initialAway = 0;
                UpdateIdle(0);
                return;
            }
            if (idleNow == stamp) return;
            if (save.idleSince == 0)
            {
                save.idleSince = !firstVisit && save.savedAt > 0 ? save.savedAt : stamp - initialAway * 60;
                changed = true;
            }
            idleNow = stamp;
            long delta = stamp - save.idleSince;
            UpdateIdle(delta < 0 ? 0 : delta > 86400 ? 86400 : (int)delta);
        }

        private int EarnGold(int minutes)
        {
            return minutes * (2 + Mathf.Min(save.depth, 100));
        }

        private int EarnBooks(int minutes)
        {
            return minutes < 5 ? 0 : 1 + Mathf.FloorToInt(minutes / 30f);
        }

        private int EarnRank(int minutes)
        {
            return minutes < 60 ? -1 : minutes < 360 ? 0 : minutes < 720 ? 1 : 2;
        }

        private void UpdateIdle(int seconds)
        {
            idleSeconds = seconds;
            idleMinutes = Mathf.FloorToInt(seconds / 60f);
            idleGold = EarnGold(idleMinutes);
            idleBooks = EarnBooks(idleMinutes);
            idleGems = Mathf.FloorToInt(idleMinutes / 240f);
            idleRank = EarnRank(idleMinutes);
        }

        private void CloseIdleOverlay()
        {
            idleView = 0;
            adElapsed = 0;
            hitCount = 0;
            layoutPage = -1;
        }

        private void IdleAction(int action)
        {
            if (action == CloseIdle) { CloseIdleOverlay(); return; }
            if (idleView == 0 && action == ClaimIdle && idleMinutes >= 5) GrantIdle(false);
            else if (idleView == 0 && action == QuickIdle && save.quickUsed < 4)
            {
                idleView = 1;
                hitCount = 0;
            }
            else if (idleView == 1 && action == AcceptQuick && save.quickUsed < 4)
            {
                if (save.quickUsed < 2) GrantIdle(true);
                else { idleView = 2; adElapsed = 0; hitCount = 0; }
            }
        }

        private void GrantIdle(bool quick)
        {
            if (page != Offline || idleNow <= 0) return;
            if (quick)
            {
                if (save.quickUsed >= 4) return;
                if (save.quickUsed < 2)
                {
                    if (idleView != 1 || save.energy < Price) return;
                }
                else if (idleView != 2 || adElapsed < AdLength) return;
            }
            else if (idleView != 0 || idleMinutes < 5) return;
            int minutes = quick ? QuickMinutes : idleMinutes;
            int rank = EarnRank(minutes);
            int copies = rank < 0 ? 0 : 1 << rank;
            int gold = EarnGold(minutes);
            int books = EarnBooks(minutes);
            int iron = Mathf.FloorToInt(minutes / 15f);
            int gems = Mathf.FloorToInt(minutes / 240f);
            if (save.gold > 2147483647 - gold || save.books > 2147483647 - books ||
                save.stock[1] > 2147483647 - iron || save.gems > 2147483647 - gems ||
                save.copies[save.weapon] > 2147483647 - copies)
            {
                CloseIdleOverlay();
                Tell("所持上限です");
                return;
            }
            if (quick)
            {
                if (save.quickUsed < 2) save.energy -= Price;
                save.quickUsed++;
            }
            else
            {
                save.idleSince = idleNow;
                UpdateIdle(0);
            }
            save.gold += gold;
            save.books += books;
            save.stock[1] += iron;
            save.gems += gems;
            save.copies[save.weapon] += copies;
            changed = true;
            receiptMinutes = minutes;
            receiptAge = 0;
            idleView = 3;
            adElapsed = 0;
            hitCount = 0;
            Sound(22);
        }

        private void IdleStep(float dt)
        {
            if (idlePaused) return;
            idleAge += dt;
            if (idleView == 3) receiptAge += dt;
            if (idleView == 2)
            {
                adElapsed += dt;
                if (adElapsed >= AdLength) GrantIdle(true);
            }
        }

        private string Pair(int n)
        {
            return (n < 10 ? "0" : "") + n;
        }

        private string IdleTimer()
        {
            return Pair(Mathf.FloorToInt(idleMinutes / 60f)) + ":" + Pair(idleMinutes % 60) + ":" + Pair(idleSeconds % 60);
        }

        private void IdleShortcut()
        {
            bool ready = idleMinutes >= 5;
            float y = 119;
            Rounded(122, y - 33, 188, 70, 18, Dark, 0.75f);
            Rounded(122, y - 35, 188, 69, 18, ready ? Gold : 0x72cce0);
            Rounded(124, y - 33, 184, 65, 16, 0x0e253d);
            Tile(35, 154, y, 80, 70, ready ? Gold : Aqua, 0.48f);
            Tile(34, 155, y - 3, 41, 41, Navy);
            Tile(36, 155, y - 3, 40, 40, Gold);
            Line(155, y - 14, 155, y - 3, 3, White);
            Line(155, y - 3, 163, y + 1, 3, White);
            Tile(22, 142, y + 10, 24, 24);
            Label("放置報酬", 237, y - 11, 19, White);
            Label(ready ? "受け取る" : IdleTimer(), 237, y + 13, 15, ready ? Gold : Aqua);
            if (ready)
            {
                Tile(34, 301, y - 27, 22, 22, Gold);
                Tile(34, 301, y - 27, 19, 19, 0xce3625);
                Label("!", 301, y - 28, 14, White);
            }
            Zone(OpenIdle, 117, y - 39, 198, 78);
        }

        // Reuse the rig without changing movement, mining progress or the combat RNG.
        private void PitCrew(float y)
        {
            float cycle = idleAge % 6;
            float digTime = cycle - 1.6f;
            idleDigging = cycle >= 1.6f && cycle < 4.4f;
            idleSide = cycle >= 4.4f ? -1 : 1;
            float s = Mathf.Clamp((cycle < 4.4f ? cycle : 6 - cycle) / 1.6f, 0, 1);
            idleX = 86 + 149 * s;
            idleY = y;
            idleSwing = digTime * Cycle / 0.7f - Mathf.PI;
            float impact = idleDigging ? (digTime + 0.35f) % 0.7f : 1;
            float pop = idleDigging && digTime > 0.34f ? Mathf.Max(0, 1 - impact * 3.6f) : 0;
            Tile(34, 211, y + 47, 370, 43, Dark, 0.61f);
            Tile(35, 320, y + 12, 176, 164, Aqua, 0.6f + 0.35f * pop);
            Tile(10, 317 + pop * 4, y + 9, 98 + pop * 5, 98 + pop * 5);
            if (pop > 0)
            {
                Tile(37, 290, y - 7, 51 * pop, 51 * pop, White, pop);
                for (int j = 0; j < 8; j++)
                {
                    float a = 3.4f + j * 0.35f;
                    float d = (1 - pop) * (36 + 5 * j);
                    Medal(293 + d * Mathf.Cos(a), y - 7 + d * Mathf.Sin(a) + 14 * (1 - pop),
                        6 * pop, j % 2 == 0 ? Aqua : Gold);
                }
            }
            if (!idleDigging)
            {
                for (int i = 0; i < 3; i++)
                {
                    float t = (idleAge * 3 + i * 0.33f) % 1;
                    Tile(34, idleX - idleSide * (14 + 33 * t), y + 41 - 11 * t, 13 + 8 * t, 8 + 9 * t, Mist, 0.4f * (1 - t));
                }
            }
            idleScale = 1.78f;
            Hero();
            idleScale = 0;
        }

        private void IdleItem(int icon, int amount, float x, float y)
        {
            Rounded(x - 38, y - 33, 76, 83, 12, 0x183854);
            Tile(icon, x, y - 6, 46, 46, White, amount > 0 ? 1 : 0.54f);
            Label("+" + amount, x, y + 32, 16, amount > 0 ? White : Mist, 0, 70);
        }

        private void IdleLoot(int minutes, float y)
        {
            IdleItem(22, EarnGold(minutes), 81, y);
            IdleItem(30, EarnBooks(minutes), 171, y);
            IdleItem(56, Mathf.FloorToInt(minutes / 15f), 261, y);
            IdleItem(57, Mathf.FloorToInt(minutes / 240f), 351, y);
            int rank = EarnRank(minutes);
            if (rank >= 0)
            {
                Tile(icons[save.weapon], 81, y + 79, 37, 37);
                Label(weapons[save.weapon] + "   N ×" + (1 << rank), 226, y + 79, 16, Gold, 0, 245);
            }
            else Label("1時間で武器を獲得", 216, y + 79, 15, Mist);
        }

        private void Earnings()
        {
            if (idleView == 2) { HouseAd(); return; }
            Tile(33, 216, 72, 432, -144, Dark);
            Header("放置報酬");
            PitCrew(192);
            Panel(18, 270, 396, 323, 0x6589a8, 0x081c33, 19);
            Label("放置時間", 46, 307, 17, White, -1);
            Label(IdleTimer(), 253, 306, 24, Gold);
            Label("/ 24時間", 383, 308, 13, Mist, 1);
            Meter(43, 332, 346, 11, idleSeconds / 86400f, Aqua);
            IdleLoot(idleMinutes, 393);
            if (idleMinutes >= 5) Button(ClaimIdle, "受け取る", 70, 504, 292, 68, 0, 21);
            else
            {
                Rounded(70, 508, 292, 59, 15, 0x263b52);
                Label("受け取る", 216, 525, 18, Mist);
                Label("あと " + Timer(300 - idleSeconds), 216, 549, 14, White);
            }
            Panel(18, 608, 396, 196, 0x367082, 0x081c33, 19);
            Label("エナジー  " + save.energy + " / " + DailyEnergy, 42, 636, 16, Aqua, -1);
            Label("本日  " + save.quickUsed + " / 4 回", 389, 636, 16, Gold, 1);
            if (save.quickUsed < 4)
            {
                Button(QuickIdle, "クイック放置", 56, 658, 320, 69, 1, 21);
                Label("2時間分  ・  " + (save.quickUsed < 2 ? "エナジー 15 消費" : "広告を1回視聴"), 216, 747, 16, White);
            }
            else
            {
                Rounded(56, 661, 320, 62, 14, 0x22374e);
                Label("本日分は終了", 216, 692, 20, Mist);
                Label("クイック放置  4 / 4", 216, 747, 16, White);
            }
            Label("毎日 0:00 にリセット（日本時間）", 216, 779, 13, Mist);
            if (idleView == 0) return;
            hitCount = 0;
            Rect(0, 0, 432, 820, Dark, 0.83f);
            bool done = idleView == 3;
            bool ad = save.quickUsed >= 2;
            DismissOutside(CloseIdle, 15, 191, 402, 434);
            Panel(15, 191, 402, 434, done ? Gold : Aqua, 0x0c2039, 20);
            if (done) StarBurst(216, 246, receiptAge, Gold);
            Label(done ? "報酬を獲得！" : "クイック放置", 216, 244, 25, Gold);
            Label(done ? "放置 " + Mathf.FloorToInt(receiptMinutes / 60f) + "時間 " + receiptMinutes % 60 + "分" :
                "2時間分をすぐに獲得", 216, 285, 17, White);
            IdleLoot(done ? receiptMinutes : QuickMinutes, 353);
            if (done) Button(CloseIdle, "閉じる", 80, 510, 272, 74, 0, 20);
            else
            {
                Label(ad ? "ゲーム内広告を最後まで視聴（8秒）" : "エナジーを15消費  ・  残り " + Mathf.Max(0, save.energy - Price),
                    216, 480, 16, ad ? Gold : Aqua, 0, 348);
                Button(CloseIdle, "戻る", 39, 516, 143, 69, 2, 18);
                if (ad || save.energy >= Price) Button(AcceptQuick, ad ? "広告を見る" : "受け取る", 190, 516, 204, 69, 0, 18);
                else Label("エナジー不足", 290, 550, 16, Coral);
            }
        }

        // Original, non-monetized in-game promotions. Only foreground viewing time counts.
        private void HouseAd()
        {
            bool boss = save.quickUsed == 3;
            Rect(0, 0, 432, 820, Dark, 0.29f);
            Rounded(16, 19, 400, 52, 18, Dark, 0.9f);
            Label("ゲーム内広告", 38, 45, 16, Mist, -1);
            Label("あと " + Mathf.CeilToInt(AdLength - adElapsed) + " 秒", 390, 45, 16, Gold, 1);
            GlowText("DEEP RELIC", 216, 155, 29, Gold);
            GlowText(boss ? "ボスラッシュ" : "静寂の鉱床", 216, 214, 33, White);
            if (boss)
            {
                float size = 220 + Mathf.Sin(adElapsed * 3) * 14;
                Tile(35, 216, 390, 420, 400, Coral, 0.86f);
                Tile(bossIcons[Mathf.FloorToInt(adElapsed * 0.75f) % 6], 216, 388, size, size);
            }
            else PitCrew(409);
            Rounded(23, 543, 386, 110, 18, Dark, 0.86f);
            Label(boss ? "6体の守護者と連戦！" : "敵のいない鉱床で、5分間の採掘。", 216, 579, 19, Gold);
            Label(boss ? "装備を強化して挑もう" : "素材を集めて装備を強化しよう", 216, 618, 16, White);
            Meter(32, 682, 368, 12, adElapsed / AdLength, Aqua);
            Button(CloseIdle, "報酬を受け取らずに閉じる", 61, 722, 310, 65, 2, 16);
        }
    }
}
