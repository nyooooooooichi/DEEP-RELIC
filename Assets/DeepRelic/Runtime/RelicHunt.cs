using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Journal
    {
        public int relicDust = 0, relicWins = 0, relicFull = 0, relicSeen = 0, relicTool = 0;
        public int[] relicRanks = new int[3], relicTimes = new int[3];

        public bool OwnsPrize(int k)
        {
            if (k == 4) return relicFull == 7;
            if (k == 3) return relicFull != 0;
            return (relicWins & (1 << k)) != 0;
        }

        public void InitRelics()
        {
            if (relicRanks == null || relicRanks.Length != 3) relicRanks = new int[3];
            if (relicTimes == null || relicTimes.Length != 3) relicTimes = new int[3];
            relicDust = Mathf.Clamp(relicDust, 0, 99999999);
            relicFull &= 7;
            relicWins = (relicWins & 7) | relicFull;
            relicSeen = Mathf.Clamp(relicSeen, 0, 3);
            relicTool = Mathf.Clamp(relicTool, 0, 2);
            InitArts();
            for (int i = 0; i < 3; i++)
            {
                relicRanks[i] = Mathf.Clamp(relicRanks[i], 0, 5);
                relicTimes[i] = Mathf.Clamp(relicTimes[i], 0, 999999);
            }
        }
    }

    public sealed partial class Expedition
    {
        public const int RelicHunt = 9, RelicHall = 29;
        private const int ToRelics = 970, RelicBack = 971, RelicForge = 972, RelicPay = 973,
            RelicStart = 974, RelicRetry = 975, RelicGuide = 976, RelicBurst = 977, RelicCall = 978,
            RelicRegion = 980, RelicSelect = 983, RelicPick = 986, RelicPin = 990;
        private const int RelicDamage = 34;
        private int[] regionsAt = new int[] { 5, 10, 15 };
        private string[] ruinNames = new string[] { "深緑の神殿", "溶岩の砦", "星の天文台" };
        private string[] wardenNames = new string[] { "森の番人", "溶岩の魔獣", "星を喰う竜" };
        private string[] relicNames = new string[] { "月輪刃", "雷の杖", "火竜砲" };
        private string[] relicNotes = new string[] { "周囲を斬り、敵を押し返す", "敵を渡る稲妻で最大5体を撃つ", "敵の足元で砲弾が爆発する" };
        private string[] shrineNames = new string[] { "剣の祭壇", "氷炎の祭壇", "命の祭壇", "封印の門" };
        private string[] runeNames = new string[] { "追撃", "強撃", "凍結", "火傷", "吸血", "防壁" };
        private string[] runeNotes = new string[] {
            "少し遅れて威力65%の追撃", "威力と攻撃範囲が40%アップ",
            "ザコを凍らせ、ボスに30%追加ダメージ", "敵を燃やし、燃えている敵には威力2倍",
            "遺物の攻撃が当たるとHPを3%回復", "8秒ごとに攻撃を1回防ぐ" };
        private string[] prizeNames = new string[] { "森の王冠", "火竜の角", "星の砂時計", "金の羅針盤", "天球儀" };
        private int[] ruinColors = new int[] { 0x61ffc0, 0xff9763, 0xd29aff };
        private int[] toolColors = new int[] { 0x6cffec, 0xc6a3ff, 0xff9856 };
        private int[] shrineColors = new int[] { 0xffb852, 0x6bdfff, 0x90ff99, 0xf8d4ff };
        private int region = 0, relicPanel = 0, relicPrize = 0, relicFirst = 0;
        private bool relicBest = false;
        private int shrineMask = 0, seals = 0, runeMask = 0, routePin = -1, nearShrine = -1;
        private int cacheMask = 0, caches = 0, altarPick = -1;
        private float[] shrX = new float[7], shrY = new float[7];
        private float sealCharge = 0;
        private int buried = -1, extraPrize = -1;

        private int OpenRegions()
        {
            int open = 0;
            for (int i = 0; i < 3; i++) if (save.depth > regionsAt[i]) open++;
            return open;
        }

        private bool HasPrize(int k)
        {
            return save.OwnsPrize(k);
        }

        private int DustCost()
        {
            return 3 + save.relicRanks[save.relicTool] * 2;
        }

        private bool InRelicPopup()
        {
            return page == Pause && mode == RelicHunt && relicPanel >= 3;
        }

        private void ReturnHunt()
        {
            relicPanel = 0;
            page = Field;
            stick = false;
            axisX = axisY = 0;
            holding = -1;
            hitCount = 0;
            layoutPage = -1;
        }

        private bool RelicInput(int action)
        {
            if (action == ToRelics && (page == Modes || (page == Result && mode == RelicHunt)))
            {
                if (OpenRegions() == 0) { Tell("地下5階をクリアすると解放されます"); return true; }
                if (page == Result) floor = pendingFloor;
                else { region = Mathf.Min(region, OpenRegions() - 1); plannedArt = -1; }
                if (save.relicSeen < OpenRegions())
                {
                    region = save.relicSeen;
                    save.relicSeen = OpenRegions();
                    changed = true;
                }
                relicPanel = 0;
                page = RelicHall;
                return true;
            }
            if (action == RelicRetry && page == Result && mode == RelicHunt && region < OpenRegions())
            {
                BoardLift(RelicHunt, pendingFloor, false);
                return true;
            }
            if (page == RelicHall)
            {
                toast = 0;
                if (BookInput(action)) return true;
                if (action == RelicBack)
                {
                    if (relicPanel == 0) page = Modes;
                    relicPanel = 0;
                    return true;
                }
                if (relicPanel != 0)
                {
                    if (action == RelicPay && relicPanel == 1 && save.relicRanks[save.relicTool] < 5 && save.relicDust >= DustCost())
                    {
                        save.relicDust -= DustCost();
                        save.relicRanks[save.relicTool]++;
                        relicPanel = 0;
                        changed = true;
                        Sound(5);
                    }
                    return true;
                }
                if (action >= RelicRegion && action < RelicRegion + 3) { region = action - RelicRegion; return true; }
                if (action >= RelicSelect && action < RelicSelect + 3)
                {
                    save.relicTool = action - RelicSelect;
                    plannedArt = -1;
                    changed = true;
                    return true;
                }
                if (action == RelicGuide) { relicPanel = 2; return true; }
                if (action == RelicForge) { relicPanel = 1; return true; }
                if (action == RelicStart)
                {
                    if (region < OpenRegions()) BoardLift(RelicHunt, floor, false);
                    else Tell("地下" + regionsAt[region] + "階クリアで解放");
                    return true;
                }
            }
            if (mode != RelicHunt) return false;
            if (InRelicPopup())
            {
                if (action == RelicBack) { ReturnHunt(); return true; }
                if (relicPanel == 3 && action >= RelicPin && action < RelicPin + 7 && RouteAvailable(action - RelicPin))
                {
                    routePin = action - RelicPin;
                    ReturnHunt();
                }
                if (relicPanel == 4 && action >= RelicPick && action < RelicPick + 2 && altarPick >= 0 && uiAge >= 0.2f)
                    BindRune(action - RelicPick);
                return true;
            }
            if (page != Field || bossDead) return false;
            if (action == OpenChart && !bossOut)
            {
                PauseGame();
                relicPanel = 3;
                return true;
            }
            if (action == RelicBurst) { Unleash(); return true; }
            if (action == RelicCall && !bossOut && nearShrine >= 0 && sealCharge >= 1)
            {
                if (nearShrine == 3) WakeWarden();
                else OpenAltar(nearShrine);
                return true;
            }
            return false;
        }

        // The golden seam pays once on break. Do not change the main combat RNG.
        private void PlaceCache()
        {
            buried = -1;
            if ((mode != Normal && mode != Hard) || floor < 6) return;
            for (int j = 0; j < 72; j++)
            {
                int i = (floor * 13 % 72 + j) % 72;
                if (twins[i] < 0 && SeamKind(i) == 0 && !StarSeam(i) && Dist(px, py, seamX[i], seamY[i]) > 330)
                { buried = i; return; }
            }
        }

        private void StartHunt()
        {
            shrineMask = runeMask = cacheMask = seals = caches = 0;
            altarPick = routePin = nearShrine = -1;
            sealCharge = 0;
            ResetRelic();
            relicFirst = relicPrize = 0;
            extraPrize = -1;
            relicBest = newSky = artBest = false;
            artUsed = activeArt = -1;
            shrX[3] = 216; shrY[3] = 440;
            float angle = Roll(360) * 0.0174533f;
            for (int i = 0; i < 3; i++)
            {
                float a = angle + i * 2.094395f;
                float length = 490 + 53 * region + Roll(118);
                shrX[i] = 216 + Mathf.Cos(a) * length;
                shrY[i] = 440 + Mathf.Sin(a) * length;
                shrX[4 + i] = 216 + Mathf.Cos(a + 1.0472f) * (680 + 55 * region);
                shrY[4 + i] = 440 + Mathf.Sin(a + 1.0472f) * (680 + 55 * region);
            }
            for (int k = 0; k < props.Length; k++)
                for (int j = 0; j < 7; j++)
                    if (Dist(propX[k], propY[k], shrX[j], shrY[j]) < 118) props[k] = 0;
        }

        private bool RouteAvailable(int i)
        {
            if (i >= 4) return !bossOut && i < 7 && (cacheMask & (1 << (i - 4))) == 0;
            return !bossOut && (i == 3 ? seals >= 2 : (shrineMask & (1 << i)) == 0);
        }

        private int HuntTarget()
        {
            if (routePin >= 0 && RouteAvailable(routePin)) return routePin;
            // Following a plan favors the elemental altar, then the remaining
            // shrines. A manually placed pin always takes priority.
            if (plannedArt >= 0 && RouteAvailable(1)) return 1;
            int pick = -1;
            float best = 99999;
            for (int i = 0; i < 4; i++)
            {
                if (!RouteAvailable(i) || (plannedArt >= 0 && i == 3 && seals < 3)) continue;
                float d = Dist(px, py, shrX[i], shrY[i]);
                if (d < best) { best = d; pick = i; }
            }
            return pick;
        }

        private void OpenAltar(int i)
        {
            altarPick = i;
            PauseGame();
            relicPanel = 4;
            toast = 0;
            hitCount = 0;
            layoutPage = -1;
            CancelPress();
            Sound(23);
        }

        private void BindRune(int choice)
        {
            int i = altarPick;
            if (i < 0 || i >= 3 || !RouteAvailable(i)) return;
            runeMask |= 1 << (i * 2 + choice);
            shrineMask |= 1 << i;
            seals++;
            if (routePin == i) routePin = -1;
            altarPick = nearShrine = -1;
            sealCharge = 0;
            ReturnHunt();
            safe = Mathf.Max(safe, 1.25f);
            hp = Mathf.Min(maximum, hp + maximum * 0.12f);
            relicPower = 100;
            if (Rune(5)) relicGuard = true;
            xp += 45;
            Fx(Sunburst, px, py, 0, 0, 155, shrineColors[i], 0.49f);
            Burst(px, py, shrineColors[i], 24);
            Sound(5);
            Tell(seals == 3 ? artNames[BoundArt()] + "  覚醒！ 中央の門へ" : seals == 2 ? "中央の門が開いた！ 残る祭壇はあと1つ" : "祭壇をもう1つ探そう");
        }

        private void WakeWarden()
        {
            if (bossOut || seals < 2 || Dist(px, py, shrX[3], shrY[3]) > 104) return;
            ClearField();
            danger = sealCharge = 0;
            nearShrine = routePin = -1;
            captainSent = true;
            relicPower = 100;
            echoDelay = 0;
            relicTrail = 0;
            activeArt = -1;
            Spawn(true);
            hp = Mathf.Min(maximum, hp + maximum * 0.25f);
        }

        private bool HuntStep(float dt)
        {
            if (bossDead) { Finish(true); return true; }
            if (bossOut) { WardenPulse(dt); if (hp <= 0) Finish(false); return hp <= 0; }
            for (int k = 0; k < 3; k++)
            {
                if ((cacheMask & (1 << k)) != 0 || Dist(px, py, shrX[4 + k], shrY[4 + k]) > 72) continue;
                caches++;
                cacheMask |= 1 << k;
                if (routePin == k + 4) routePin = -1;
                hp = Mathf.Min(maximum, hp + maximum * 0.22f);
                relicPower = 100;
                Sound(22);
                Burst(shrX[4+k], shrY[4+k], Gold, 14);
                Tell("宝箱を発見！ 遺晶 +1  HP回復");
            }
            int close = -1;
            for (int i = 0; i < 4; i++)
                if (RouteAvailable(i) && Dist(px, py, shrX[i], shrY[i]) < 104) close = i;
            if (nearShrine != close) sealCharge = 0;
            nearShrine = close;
            if (close < 0 || sealCharge >= 1) return false;
            sealCharge = Mathf.Min(1, sealCharge + dt * 1.35f);
            if (sealCharge == 1 && close < 3) { OpenAltar(close); return true; }
            return false;
        }

        private void SettleHunt(bool won)
        {
            pendingFloor = trialOrigin;
            relicPrize = caches;
            runKeys = runBooks = runGold = 0;
            if (won)
            {
                int bit = 1 << region;
                relicFirst = (save.relicWins & bit) == 0 ? 1 : 0;
                save.relicWins |= bit;
                if (seals == 3)
                {
                    int prior = save.relicFull;
                    newSky = (prior & bit) == 0;
                    save.relicFull |= bit;
                    if (prior == 0) extraPrize = 3;
                    if (prior != 7 && save.relicFull == 7) extraPrize = 4;
                }
                int seconds = Mathf.Clamp(Mathf.CeilToInt(elapsed), 1, 999999);
                RememberArt(seconds);
                relicBest = save.relicTimes[region] == 0 || seconds < save.relicTimes[region];
                if (relicBest) save.relicTimes[region] = seconds;
                relicPrize += 3 + 2 * region + (seals == 3 ? 3 : 0);
                runKeys = Mathf.Min(relicFirst, 2147483647 - save.keys);
                runBooks = Mathf.Min(2 + region + (seals == 3 ? 2 : 0), 2147483647 - save.books);
                runGold = Mathf.Min(150 + region * 100, 2147483647 - save.gold);
                save.keys += runKeys;
                save.books += runBooks;
                save.gold += runGold;
            }
            save.kills += Mathf.Min(down, 2147483647 - save.kills);
            relicPrize = Mathf.Min(relicPrize, 99999999 - save.relicDust);
            save.relicDust += relicPrize;
            changed = true;
        }
    }
}
