using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    // A three-room run shares the combat board but owns its routes and rewards.
    // gateIndex counts cleared rooms. Only an actual transition can bank a reward.
    public sealed partial class Expedition
    {
        public const int Gates = 7, GateHall = 21, GateForge = 22, GateBook = 23, GatePath = 24;
        private const int OpenGates = 650, GateUpgrades = 651, GateTargets = 652, PlanGates = 653,
            GateQuiet = 654, GateFierce = 655, LightGate = 656, GateExit = 657, GateStay = 658,
            GateReturn = 659, GateBuy = 660, GateSelect = 670;
        public int gateIndex = 0, gateKind = 0, gateMarks = 0, gateStones = 0, gateBursts = 0;
        public bool fierce = false;
        public float lantern = 0;
        private int gatePair = 0, gateCrystals = 0, gateDanger = 0;
        private bool gateConfirm = false, gateTimeout = false;
        private float gateFlash = 0, gateSeal = 0;
        private const int LanternDamage = 33;
        private string[] gateNames = new string[] { "雷晶の坑道", "焔の祭壇", "翠星の回廊", "守護者の間" };
        private string[] gateSigns = new string[] { "雷の印", "焔の印", "翠の印" };
        private string[] gateGifts = new string[] { "星灯の攻撃力 +50%", "攻撃力 +15%", "星灯でHPを15%回復" };
        private int[] gateTint = new int[] { 0x84eaff, 0xff9966, 0x80ffaf, 0xffda72 };
        private int[] gateIcons = new int[] { 10, 176, 178 };
        private int[] gateEmblems = new int[] { 26, 148, 145 };

        private bool GateMenu()
        {
            return page == GateHall || page == GateBook || page == GateForge;
        }

        private int GateCost(int branch)
        {
            return 4 + 4 * save.gateRanks[branch];
        }

        private void UpgradeGate(int branch)
        {
            if (save.gateRanks[branch] >= 5) return;
            int cost = GateCost(branch);
            if (save.starStones < cost) { Tell("星石が足りません"); return; }
            save.starStones -= cost;
            save.gateRanks[branch]++;
            Sound(5);
            changed = true;
        }

        private bool GateInput(int action)
        {
            if (action == OpenGates && (page == Modes || GateMenu() || (page == Result && mode == Gates)))
            {
                if (page == Result) floor = pendingFloor;
                page = GateHall;
                return true;
            }
            if (page == GateHall)
            {
                if (action == GateUpgrades) { page = GateForge; return true; }
                if (action == GateTargets) { page = GateBook; return true; }
                if (action == PlanGates)
                {
                    gateIndex = gateStones = gateMarks = gateDanger = 0;
                    gatePair = Roll(3);
                    gateConfirm = false;
                    page = GatePath;
                    return true;
                }
            }
            if (page == GateForge && action >= GateBuy && action < GateBuy + 3)
            {
                UpgradeGate(action - GateBuy);
                return true;
            }
            if (page == GateBook && action >= GateSelect && action < GateSelect + 12)
            {
                save.gateBoss = action - GateSelect;
                changed = true;
                Sound(23);
                return true;
            }
            if (page == GatePath)
            {
                if (ride > 0) return true;
                if (gateConfirm)
                {
                    if (action == GateStay) gateConfirm = false;
                    if (action == GateReturn) { gateConfirm = false; Finish(false); }
                }
                else if (action == GateExit) LeaveGatePath();
                else if (action == GateQuiet || action == GateFierce)
                {
                    fierce = action == GateFierce;
                    gateKind = PathKind(fierce);
                    BoardLift(Gates, gateIndex == 0 ? floor : trialOrigin, gateIndex > 0);
                }
                hitCount = 0;
                return true;
            }
            if (action == LightGate && mode == Gates && page == Field)
            {
                IgniteLantern();
                return true;
            }
            return false;
        }

        private void LeaveGatePath()
        {
            if (gateIndex == 0) page = GateHall;
            else gateConfirm = !gateConfirm;
            hitCount = 0;
        }

        // Each fork offers different gifts, and a gift cannot appear twice in one run.
        private int PathKind(bool hard)
        {
            return gateIndex == 2 ? 3 : (gatePair + (hard ? 1 : 0)) % 3;
        }

        private int GateQuota(int kind)
        {
            return kind == 0 ? 10 + 3 * gateIndex : kind == 3 ? 1 : 6 + 2 * gateIndex;
        }

        private int GateGoal(int kind)
        {
            return kind == 1 ? 52 + gateIndex * 16 : kind == 2 ? 38 + gateIndex * 12 : 0;
        }

        private int GateSeconds()
        {
            return gateIndex >= 2 ? 90 : 60;
        }

        private int GatePrize(bool hard)
        {
            return (gateIndex == 2 ? 6 : 3 + gateIndex) * (hard ? 2 : 1);
        }

        private int GateKeys(bool hard)
        {
            int bit = 1 << save.gateBoss;
            return ((save.gateWins & bit) == 0 ? 1 : 0) + (hard && (save.gateCrowns & bit) == 0 ? 1 : 0);
        }

        // A fixed strip of ground is marked first. Move clear or use the lantern
        // during the warning. Only fierce gates replace ordinary rockfalls.
        private const float ArcHalf = 60, ArcNotice = 1.65f;
        private float arcWait = 0, arcClock = 0, arcX = 0, arcY = 0;
        private int arcNumber = 0, arcMask = 0;

        private void ResetArcs()
        {
            arcWait = 4.5f;
            arcNumber = arcMask = 0;
            arcClock = 0;
        }

        private void GateSurge(float dt)
        {
            if (arcClock > 0)
            {
                arcClock = Mathf.Max(0, arcClock - dt);
                if (arcClock > 0) return;
                bool hitX = (arcMask & 1) != 0 && Mathf.Abs(px - arcX) <= ArcHalf;
                bool hitY = (arcMask & 2) != 0 && Mathf.Abs(py - arcY) <= ArcHalf;
                if (hitX || hitY) Hurt(238);
                Sound(35);
                quake = Mathf.Max(3, quake);
                arcClock = -0.25f;
                return;
            }
            if (arcClock < 0) arcClock = Mathf.Min(0, arcClock + dt);
            arcWait -= dt;
            if (arcWait > 0) return;
            arcX = px;
            arcY = py;
            arcNumber++;
            arcMask = arcNumber % 3 == 0 ? 3 : arcNumber % 2 == 1 ? 1 : 2;
            arcClock = ArcNotice;
            arcWait = bossOut ? 6.5f : 4.8f;
            Sound(36);
        }

        private void BeginGates()
        {
            gateIndex = gateStones = gateMarks = gateDanger = gateBursts = 0;
            gateTimeout = gateConfirm = false;
            gateSeal = gateFlash = 0;
            ResetArcs();
            lantern = 25;
            floor = 1;
        }

        private void EnterGateRoom()
        {
            // No call to ResetRun between gates. Keep skills, HP, XP, bonds and the damage report.
            ClearField();
            page = Field;
            floor = gateIndex + 1;
            px = 216;
            py = 440;
            ResetArcs();
            gateCrystals = recovered;
            bossOut = bossDead = false;
            portal = strike = toast = reload = hitStop = gateSeal = gateFlash = 0;
            wave = 0;
            collapse = 5.5f;
            intro = 1.4f;
            safe = 1.6f;
            ResetStage();
            if (gateKind == 3) Spawn(true);
            else for (int i = 0; i < 12; i++) Spawn(false);
            ResetMeters();
        }

        private void ChargeLantern(float gain)
        {
            if (lantern >= 100) return;
            lantern = Mathf.Min(100, lantern + gain);
            if (lantern >= 100) Sound(23);
        }

        private void IgniteLantern()
        {
            if (lantern < 100 || hp <= 0 || bossDead || gateSeal > 0 || ride > 0) return;
            lantern = 0;
            if (arcClock > 0)
            {
                arcClock = 0;
                Fx(0, px, py - 62, 19, -33, 19, Aqua, 0.9f, "雷撃を無効化！");
            }
            gateBursts++;
            gateFlash = 0.52f;
            safe = Mathf.Max(1.1f, safe);
            magnet = Mathf.Max(3, magnet);
            if ((gateMarks & 4) != 0) hp = Mathf.Min(maximum, hp + maximum * 0.15f);
            sourceId = LanternDamage;
            Nova(px, py, 310, Attack() * ((gateMarks & 1) != 0 ? 12 : 8), 205, 0x6affff, Sunburst);
            Burst(px, py, Gold, 26);
            Sound(30);
        }

        private bool GateObjective()
        {
            if (gateKind == 3) return bossDead;
            if (broken < required || fuse >= 0 || shockAge < 0.48f) return false;
            if (gateKind == 1) return floorKills >= GateGoal(1);
            return gateKind != 2 || recovered - gateCrystals >= GateGoal(2);
        }

        // A clear freezes the room before the collection animation. The timer
        // cannot expire behind a menu, a level-up, the lift or the victory cut.
        private bool GateStep(float dt)
        {
            gateFlash = Mathf.Max(0, gateFlash - dt);
            if (GateObjective())
            {
                if (gateKind == 3) { Finish(true); return true; }
                BankGate();
                arcClock = 0;
                gateSeal = 0.48f;
                safe = 1;
                Sound(62);
                return true;
            }
            if (fierce && clock >= GateSeconds())
            {
                gateTimeout = true;
                Finish(false);
                return true;
            }
            ChargeLantern(dt * (bossOut ? 4 : 2));
            return bossOut;
        }

        private void GateCrossing(float dt)
        {
            Collect(dt, true);
            gateSeal -= dt;
            if (gateSeal > 0) return;
            gateMarks |= 1 << gateKind;
            gatePair = (gateKind + 1) % 3;
            hp = Mathf.Min(maximum, hp + maximum * 0.20f);
            stick = false;
            holding = -1;
            axisX = axisY = toast = 0;
            CancelPress();
            hitCount = 0;
            layoutPage = -1;
            page = GatePath;
            Sound(21);
        }

        // Credit cleared gates immediately. A defeat or a reload may lose the
        // uncompleted room, never a banked room, and cannot replay its payout.
        private void BankGate()
        {
            if (gateIndex >= floor || gateIndex >= 3) return;
            int stones = GatePrize(fierce);
            int coins = stones * 20;
            int books = (gateIndex == 2 ? 2 : 1) * (fierce ? 2 : 1);
            int keys = gateIndex == 2 ? GateKeys(fierce) : 0;
            stones = Mathf.Min(stones, 2147483647 - save.starStones);
            coins = Mathf.Min(coins, 2147483647 - save.gold);
            books = Mathf.Min(books, 2147483647 - save.books);
            keys = Mathf.Min(keys, 2147483647 - save.keys);
            save.starStones += stones;
            save.gold += coins;
            save.books += books;
            save.keys += keys;
            gateStones += stones;
            runGold += coins;
            runBooks += books;
            runKeys += keys;
            if (fierce) gateDanger++;
            if (gateIndex == 2)
            {
                int bit = 1 << save.gateBoss;
                save.gateWins |= bit;
                if (fierce) save.gateCrowns |= bit;
                save.gateClears = Mathf.Min(2147483646, save.gateClears) + 1;
                save.bestGates = Mathf.Max(save.bestGates, gateDanger);
            }
            gateIndex++;
            changed = true;
        }

        private void SettleGates(bool won)
        {
            if (won) BankGate();
            pendingFloor = trialOrigin;
            save.kills += Mathf.Min(down, 2147483647 - save.kills);
            save.streak = Mathf.Max(save.streak, record);
            changed = true;
        }
    }
}
