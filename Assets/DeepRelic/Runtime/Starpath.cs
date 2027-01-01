using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int Spirits = 18, Missions = 19, Trials = 20;
        public const int Daily = 5, Weekly = 6;
        private const int OpenSpirits = 620, OpenTasks = 621, ShowDaily = 622, ShowWeekly = 623, ToTrials = 624,
            StartDaily = 625, StartWeekly = 626, CollectTasks = 627, BindPet = 628, Redraw = 629, PetChoice = 630, PinRing = 633, SingleBox = 634;
        public int petIndex = 0, trialDay = 0, runVeins = 0, casts = 0, runPicks = 0, runGuardians = 0;
        private float prizeAge = 2;
        private int prizeBits = 0;
        public bool weekView = false, rerolled = false, newBest = false, staleTrial = false;
        private int trialOrigin = 1, bondGain = 0;
        private const int DailyHunt = 110, DailyCrystals = 95, WeeklySeams = 16;
        private int[] milestones = new int[] { 15,45,60,100,50,100,200,300 };
        private int[] goals = new int[] { 25,30,10,5,2,2,1,1,0,0,450,300,80,28,15,25,8,3,2,1 };
        private int[] values = new int[] { 10,10,15,10,10,10,15,20,0,0,25,25,30,25,20,20,35,35,35,50 };
        private string[] duties = new string[] { "魔物を倒す","結晶を拾う","鉱脈を壊す","洞窟で鉱石を掘る","スキルを選ぶ","精霊の技を使う","探索でフロアをクリア","日替わり鉱山をクリア","守護者を倒す","星門の試練をクリア" };
        private int[] dutyArt = new int[] { 4,120,187,138,60,179,189,183,9,191 };
        private string[] prizes = new string[] { "金貨 100", "強化本 2", "金貨 200", "カギ 1", "金貨 300", "強化本 6", "金貨 600", "カギ 2" };

        private int WeekOf(int day)
        {
            // The Unix epoch began on a Thursday. The hosts already supply a JST day.
            return Mathf.FloorToInt((day + 3) / 7f);
        }

        private void SyncMissions(int day)
        {
            if (day <= save.missionDay) return;
            bool resetWeek = WeekOf(day) != WeekOf(save.missionDay);
            for (int i = 0; i < (resetWeek ? 20 : 10); i++) save.tasks[i] = 0;
            save.bestDay = save.dailyMask = 0;
            if (resetWeek) save.bestWeek = save.weeklyMask = 0;
            save.missionDay = day;
            changed = true;
        }

        public int Points(bool week)
        {
            int sum = 0;
            for (int i = week ? 10 : 0; i < (week ? 20 : 8); i++)
                if (save.tasks[i] >= goals[i]) sum += values[i];
            return sum;
        }

        private bool ReadyBox(bool week, int box)
        {
            return ((week ? save.weeklyMask : save.dailyMask) & (1 << box)) == 0 &&
                Points(week) >= milestones[(week ? 4 : 0) + box];
        }

        private bool CanClaim(bool week)
        {
            for (int i = 0; i < 4; i++) if (ReadyBox(week, i)) return true;
            return false;
        }

        private void CollectRewards(int box)
        {
            int coins = 0, tomes = 0, keys = 0, bits = 0;
            for (int i = 0; i < 4; i++)
            {
                if ((box >= 0 && i != box) || !ReadyBox(weekView, i)) continue;
                bits |= 1 << i;
                if (i == 3) keys += weekView ? 2 : 1;
                else if (i == 1) tomes += weekView ? 6 : 2;
                else coins += (i == 0 ? 100 : 200) * (weekView ? 3 : 1);
            }
            if (bits == 0) return;
            if (save.gold > 2147483647 - coins || save.books > 2147483647 - tomes || save.keys > 2147483647 - keys)
            { Tell("持ち物が上限です"); return; }
            if (weekView) save.weeklyMask |= bits;
            else save.dailyMask |= bits;
            save.gold += coins;
            save.books += tomes;
            save.keys += keys;
            prizeAge = 0;
            prizeBits = bits;
            changed = true;
            Sound(21);
            Tell("獲得" + (coins > 0 ? "    金貨 +" + coins : "") + (tomes > 0 ? "    強化本 +" + tomes : "") + (keys > 0 ? "    カギ +" + keys : ""));
        }

        private void AdvanceDuty(int id, int amount)
        {
            if (id < 8) save.tasks[id] = Mathf.Min(goals[id], save.tasks[id] + amount);
            save.tasks[id + 10] = Mathf.Min(goals[id + 10], save.tasks[id + 10] + amount);
        }

        private void BeginStars()
        {
            trialDay = save.missionDay;
            trialOrigin = floor;
            if (IsTrial()) floor = 1;
            rerolled = newBest = staleTrial = false;
            runVeins = casts = runPicks = runGuardians = bondGain = spiritPower = 0;
            petRest = flourish = 0;
        }

        // One settlement per run. Ordinary goals use the date of return. Time trials
        // crossing their own rotation cannot set records or grant the next clear.
        private void SettleStars(bool won)
        {
            int stones = runIron + runOther + runCores;
            AdvanceDuty(0, down);
            AdvanceDuty(1, recovered);
            AdvanceDuty(2, runVeins);
            AdvanceDuty(3, stones);
            AdvanceDuty(4, runPicks);
            AdvanceDuty(5, casts);
            if (mode == Normal || mode == Hard) AdvanceDuty(6, completed + (won ? 1 : 0));
            AdvanceDuty(8, runGuardians);
            if (save.spirit > 0)
            {
                int p = save.spirit - 1;
                bondGain = Mathf.Min(200 - save.bonds[p], stones + runVeins);
                save.bonds[p] += bondGain;
            }
            if (!IsTrial()) return;
            staleTrial = mode == Daily ? trialDay != save.missionDay : WeekOf(trialDay) != WeekOf(save.missionDay);
            if (staleTrial || !won) return;
            int score = Mathf.Max(1, Mathf.CeilToInt(elapsed * 100));
            int best = mode == Daily ? save.bestDay : save.bestWeek;
            if (best == 0) AdvanceDuty(mode == Daily ? 7 : 9, 1);
            newBest = best == 0 || score < best;
            if (mode == Daily && newBest) save.bestDay = score;
            if (mode == Weekly && newBest) save.bestWeek = score;
        }

        public bool IsTrial()
        {
            return mode == Daily || mode == Weekly;
        }

        private int TrialSeams()
        {
            return mode == Weekly ? WeeklySeams : trialDay % 3 == 0 ? 18 : 12;
        }

        private string TrialGoal(int kind, int day)
        {
            if (kind == Weekly) return "鉱脈を" + WeeklySeams + "個壊し、守護者を倒す";
            return day % 3 == 0 ? "鉱脈を18個壊す" : day % 3 == 1 ? "鉱脈12個と魔物" + DailyHunt + "体" : "鉱脈12個と結晶" + DailyCrystals + "個を回収";
        }

        private bool TrialStep()
        {
            if (bossDead) { elapsed = Mathf.Min(elapsed, 150); Finish(true); return true; }
            if (elapsed >= (mode == Daily ? 90 : 150)) { Finish(false); return true; }
            if (bossOut) return true;
            if (broken < required || fuse >= 0 || shockAge < 0.48f) return false;
            if (mode == Daily)
            {
                if ((trialDay % 3 == 1 && down < DailyHunt) || (trialDay % 3 == 2 && recovered < DailyCrystals)) return false;
                Finish(true);
                return true;
            }
            ClearField();
            Spawn(true);
            return true;
        }

        private bool StarAction(int action)
        {
            if (page == Home && action == OpenSpirits) { page = Spirits; petIndex = Mathf.Max(0, save.spirit - 1); return true; }
            if (page == Home && action == OpenTasks) { page = Missions; prizeAge = 2; weekView = !CanClaim(false) && CanClaim(true); return true; }
            if (page == Missions && (action == ShowDaily || action == ShowWeekly)) { prizeAge = 2; weekView = action == ShowWeekly; toast = 0; return true; }
            if (page == Missions && action == CollectTasks) { CollectRewards(-1); return true; }
            if (page == Missions && action >= SingleBox && action < SingleBox + 4) { CollectRewards(action - SingleBox); return true; }
            if ((page == Home || page == Modes || page == Missions) && action == ToTrials)
            {
                trialsBack = page == Home ? GoHome : page == Missions ? OpenTasks : OpenModes;
                page = Trials;
                return true;
            }
            if (page == Trials && action == OpenTasks) { page = Missions; return true; }
            if (page == Trials && (action == StartDaily || action == StartWeekly)) { BoardLift(action == StartDaily ? Daily : Weekly, floor, false); return true; }
            if (page == Spirits && action >= PetChoice && action < PetChoice + 3) { petIndex = action - PetChoice; toast = 0; return true; }
            if (page == Spirits && action == BindPet)
            {
                save.spirit = save.spirit == petIndex + 1 ? 0 : petIndex + 1;
                changed = true;
                Sound(save.spirit == 0 ? 3 : 23);
                Tell(save.spirit == 0 ? "同行を解除しました" : petNames[petIndex] + " が仲間になった！");
                return true;
            }
            if (page == Choice && action == Redraw && CanRedraw())
            {
                rerolled = true;
                Deal(true);
                uiAge = 0;
                return true;
            }
            return false;
        }
    }
}
