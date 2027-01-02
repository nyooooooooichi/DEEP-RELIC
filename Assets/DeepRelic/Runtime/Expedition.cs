using System;
using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    [Serializable]
    public sealed partial class Journal
    {
        public int version = 1;
        public int depth = 1;
        public int weapon = 0, form = 0;
        // Slots 0–7 keep their original meanings. Bits 0–3 record ownership of slots 8–11.
        public int discovered = 0;

        public bool Owns(int item)
        {
            if (item < 0 || item >= 12) return false;
            return item < 8 || (discovered & (1 << (item - 8))) != 0;
        }

        public void MigrateGear()
        {
            // A legacy cosmetic form was never a separate item. Keep the real equipped copy.
            form = 0;
            if (rings > 0 && ringBook == 0)
            {
                for (int i = 0; i < rings; i++) ringBook |= 1 << (3 * i);
                wornRings = ringBook;
                rings = 0;
            }
            if (ranks.Length != 8) return;
            int[] newRanks = new int[12];
            int[] newLevels = new int[12];
            int[] newCopies = new int[12];
            for (int i = 0; i < 8; i++)
            {
                newRanks[i] = ranks[i];
                newLevels[i] = levels[i];
                newCopies[i] = copies[i];
            }
            ranks = newRanks;
            levels = newLevels;
            copies = newCopies;
        }
        public int portrait = 0;
        public int gold = 0;
        public int books = 0;
        public int[] stock = new int[20];
        public int playerLv = 1;
        public int playerXP = 0;
        public int gems = 0;
        public int keys = 0;
        public int kills = 0;
        public int mined = 0;
        public int streak = 0;
        // rings is the old sequential unlock count, read only during migration.
        public int rings = 0, ringBook = 0, wornRings = 0;
        public int RingCount(int mask)
        {
            int n = 0;
            for (int i = 0; i < 9; i++) if ((mask & (1 << i)) != 0) n++;
            return n;
        }
        public int[] ranks = new int[12];
        public int[] copies = new int[12];
        // Untouched N weapons stay counted in copies. Each customized spare stores type, rank, level.
        public int[] spares = new int[0];
        public int[] levels = new int[12];
        public bool sound = true;
        public bool musicMuted = false;
        public bool shake = true;
        // Store the last audible levels independently of the two legacy mute switches.
        public int language = 0, musicLevel = 100, effectsLevel = 100, sensitivity = 1;
        public bool economy = false, simpleArt = false, reduceFlash = false, largeText = false;
        public bool hideNumbers = false, hideStick = false;

        public void CheckPreferences()
        {
            if (language < 0 || language > 4) language = 0;
            if (sensitivity < 0 || sensitivity > 2) sensitivity = 1;
            if (musicLevel < 1 || musicLevel > 100) musicLevel = 100;
            if (effectsLevel < 1 || effectsLevel > 100) effectsLevel = 100;
        }

        public void CopyPreferences(Journal source)
        {
            language = source.language;
            musicLevel = source.musicLevel;
            effectsLevel = source.effectsLevel;
            musicMuted = source.musicMuted;
            sound = source.sound;
            shake = source.shake;
            economy = source.economy;
            simpleArt = source.simpleArt;
            reduceFlash = source.reduceFlash;
            largeText = source.largeText;
            hideNumbers = source.hideNumbers;
            sensitivity = source.sensitivity;
            hideStick = source.hideStick;
        }
        // Old saves omit this flag, so existing explorers keep their regular home screen.
        public bool prologuePending = false;
        public int introStep = 0;
        public long savedAt = 0;
        public long idleSince = 0;
        public int quickDay = 0, quickUsed = 0, energy = 0;

        public int spirit = 0, pinned = 0, missionDay = 0, dailyMask = 0, weeklyMask = 0;
        public int bestDay = 0, bestWeek = 0;
        public int[] bonds = new int[3], tasks = new int[20];

        // Version 1 is additive. Missing values in a pre-gates journal mean no unlocks.
        public int starStones = 0, gateBoss = 0, gateWins = 0, gateCrowns = 0, gateClears = 0, bestGates = 0;
        public int[] gateRanks = new int[3];

        // Camp upgrades are permanent. Old v1 journals begin with level zero facilities.
        public int[] buildings = new int[3], lessons = new int[5];
        public int embers = 0, railWins = 0, railStars = 0;

        public void InitCamp()
        {
            InitRelics();
            InitLodge();
            if (buildings == null || buildings.Length != 3) buildings = new int[3];
            if (lessons == null || lessons.Length != 5) lessons = new int[5];
            for (int i = 0; i < 3; i++) buildings[i] = Mathf.Clamp(buildings[i], 0, 5);
            for (int i = 0; i < 5; i++) lessons[i] = Mathf.Clamp(lessons[i], 0, buildings[i < 2 ? 0 : 1]);
            embers = Mathf.Clamp(embers, 0, 10000000);
            railWins = Mathf.Clamp(railWins, 0, 10000000);
            railStars &= 63;
        }

        public void InitStars()
        {
            if (gateRanks == null || gateRanks.Length != 3) gateRanks = new int[3];
            for (int i = 0; i < 3; i++) gateRanks[i] = Mathf.Clamp(gateRanks[i], 0, 5);
            starStones = Mathf.Max(0, starStones);
            gateClears = Mathf.Max(0, gateClears);
            bestGates = Mathf.Clamp(bestGates, 0, 3);
            gateBoss = Mathf.Clamp(gateBoss, 0, 11);
            gateWins &= 4095;
            gateCrowns &= gateWins;
            if (bonds == null || bonds.Length != 3) bonds = new int[3];
            if (tasks == null || tasks.Length != 20) tasks = new int[20];
            if (spirit < 0 || spirit > 3) spirit = 0;
            if (pinned < 0 || pinned > 9 || (pinned > 0 && (ringBook & (1 << (pinned - 1))) != 0)) pinned = 0;
            if (missionDay < 0) missionDay = 0;
            for (int i = 0; i < 3; i++) bonds[i] = Mathf.Clamp(bonds[i], 0, 200);
            for (int i = 0; i < 20; i++) tasks[i] = Mathf.Clamp(tasks[i], 0, 450);
            dailyMask &= 15;
            weeklyMask &= 15;
            if (bestDay < 0 || bestDay > 9000) bestDay = 0;
            if (bestWeek < 0 || bestWeek > 15000) bestWeek = 0;
        }

        public bool Valid()
        {
            CheckPreferences();
            InitCamp();
            InitStars();
            if (portrait < 0 || portrait > 7) portrait = 0;
            if (version != 1 || depth < 1 || depth > 1000000 || !Owns(weapon) || (weapon >= 3 && weapon < 8) || discovered < 0 || discovered > 15 || rings < 0 || rings > 3) return false;
            if (ringBook < 0 || ringBook > 511 || wornRings < 0 || (wornRings & ~ringBook) != 0 ||
                RingCount(wornRings) > 3 || (ringBook != 0 && rings != 0)) return false;
            if (ranks == null || copies == null || levels == null || (ranks.Length != 8 && ranks.Length != 12) || copies.Length != ranks.Length || levels.Length != ranks.Length || (ranks.Length == 8 && discovered != 0)) return false;
            for (int i = 0; i < ranks.Length; i++)
            {
                if (!Owns(i) && (ranks[i] != 0 || levels[i] != 0 || copies[i] != 0)) return false;
                if (ranks[i] < 0 || ranks[i] > 7 || levels[i] < 0 || levels[i] > 1000000 || copies[i] < 0) return false;
            }
            if (spares == null) spares = new int[0];
            if (spares.Length % 3 != 0) return false;
            for (int i = 0; i < spares.Length; i += 3)
            {
                if (!Owns(spares[i]) || (spares[i] >= 3 && spares[i] < 8) || spares[i + 1] < 0 || spares[i + 1] > 7 ||
                    spares[i + 2] < 0 || spares[i + 2] > 1000000) return false;
            }
            if (stock == null || stock.Length != 20 || playerLv < 1 || playerLv > 100 || playerXP < 0) return false;
            for (int i = 0; i < stock.Length; i++) if (stock[i] < 0) return false;
            return gold >= 0 && books >= 0 && keys >= 0 && gems >= 0 && idleSince >= 0 &&
                quickDay >= 0 && quickUsed >= 0 && quickUsed <= 4 && energy >= 0;
        }
    }

    public sealed class Enemy
    {
        public float x, y, hp, maxHp, radius, speed, clock, flash, aimX, aimY, wind, dx, dy;
        public int kind, variant, pattern;
        public bool boss, elite, captain, echo;
        public int breed, stage;
        public float chill, burn, venom, pulse, arrival;
    }

    public sealed class Shot
    {
        public float x, y, dx, dy, age, power, radius;
        public bool hostile, shard;
        public int source, style;
        public float wakeX, wakeY, tailX, tailY;
        public int passes, last;
    }

    public sealed class Effect
    {
        public float x, y, dx, dy, left, duration, size;
        public int color, type, source;
        public string label;
    }

    // All positions are expressed in portrait design units. The simulation runs at 60 Hz.
    public sealed partial class Expedition
    {
        public const int Home = 0, Field = 1, Choice = 2, Pause = 3, Result = 4, Gear = 5,
            Workshop = 6, Records = 7, Options = 8, Offline = 9, Modes = 10, Retreat = 11, Collection = 12;
        public const int Normal = 0, Mine = 1, Rush = 2, Practice = 3, Hard = 4;
        public Journal save = new Journal();
        public int page = Home, mode = Normal, floor = 1, selected = 0;
        public int[] soundQueue = new int[40];
        public int soundCount = 0;
        public int cue = 0, runKeys = 0, combo = 0, level = 1, xp = 0, needed = 90;
        public int cave = 0, down = 0, floorKills = 0, phase = 0, target = -1;
        public int runGold = 0, runIron = 0, runOther = 0, runBooks = 0, runCores = 0;
        public int idleMinutes = 0, idleGold = 0, idleBooks = 0, idleGems = 0, idleKeys = -1;
        public int record = 0, mining = -1, face = 1, pendingFloor = 1;
        public float time = 0, clock = 0, caveTime = 0, px = 216, py = 423, hp = 0, maximum = 0;
        public float axisX = 0, axisY = 0;
        public float reloadDuration = 0;
        public float spawn = 0, reload = 0, safe = 0, quake = 0, progress = 0, slash = 0, tilt = 0;
        public float chain = 0, toast = 0, portal = 0, walk = 0, strike = 0, hurt = 0, intro = 0;
        public bool changed = false, success = false, bossOut = false, bossDead = false, offered = false;
        public bool moving = false, stick = false;
        public float stickX = 0, stickY = 0, returnX = 0, returnY = 0;
        public string notice = "";
        public int[] abilities = new int[24];
        public float[] recharge = new float[6];
        public int[] cards = new int[3];
        public Enemy[] enemies = new Enemy[288];
        public Shot[] shots = new Shot[240];
        public Effect[] effects = new Effect[384];
        public float[] veinsX = new float[7];
        public float[] veinsY = new float[7];
        public bool[] exhausted = new bool[7];
        public int remaining = 0;
        public int[] rock = new int[7];
        public int[] bag = new int[20];
        public int specimen = 1, earnedXP = 0;
        public int veinCount = 0, cursor = 0, seed = 1;
        public string[] weapons = new string[] { "風切の刀", "月影の弓", "散弾銃" };
        public string[] parts = new string[] { "風切の刀", "月影の弓", "散弾銃", "星夜のフード", "守護の鎧", "革のベルト", "真鍮の手甲", "旅人の靴", "双剣", "大剣", "魔法杖", "レーザー砲" };
        public string[] rarity = new string[] { "N", "R", "SR", "SSR", "SSR+1", "SSR+2", "SSR+3", "LR" };
        public string[] skill = new string[] { "隕石衝突", "刃の嵐", "連鎖雷撃", "晶石破裂", "疾風", "永劫の爆発", "剛力", "神速", "会心", "生命力", "俊足", "再生", "氷獄", "毒霧", "火炎放射", "旋回魔剣", "ブラックホール", "追尾ミサイル", "守護精霊", "反射レーザー", "雷神の槍", "地震", "分身", "巨大魔法陣" };
        public string[] notes = new string[] { "敵の頭上から隕石を落とす", "周囲を斬り払い、敵を押し戻す", "近くの敵に次々と雷を落とす", "全方位に鋭い結晶を放つ", "竜巻で敵を引き寄せる", "広範囲に光の衝撃波を放つ", "攻撃力が18%上昇", "攻撃の間隔を短縮", "会心率が8ポイント上昇", "最大HPが15%上昇し、HP回復", "移動速度が10%上昇", "毎秒、最大HPの1%を回復", "周囲の敵を凍らせる", "毒の霧で継続ダメージ", "前方を炎で焼き払う", "魔剣が周囲を斬る", "敵を一点に引き寄せる", "敵を追って爆発する", "精霊が近くの敵を攻撃", "壁で反射する光線", "雷の槍が敵を貫く", "地面を揺らして敵を止める", "分身が追撃する", "陣の中の敵に連続攻撃" };
        public string[] zones = new string[] { "蒼晶の回廊", "忘却の廃坑", "紫紺の祭壇", "黄金の裂け目", "灰燼の墓所", "深淵の門" };
        public string[] modes = new string[] { "地下探索", "採掘専門", "ボスラッシュ", "訓練場", "高難易度", "日替わり鉱山", "星門の試練", "深淵の三門", "鉱車護衛", "遺物探査" };

        public void Init(Journal data, int randomSeed, int away)
        {
            save = data;
            if (save.ranks.Length == 8 || save.form != 0 || save.rings > 0) changed = true;
            save.CheckPreferences();
            save.MigrateGear();
            save.InitStars();
            save.InitCamp();
            if (save.spares == null) save.spares = new int[0];
            gearCopy = Primary;
            // The host stamps savedAt before the curtain lifts. Capture the first visit here.
            if (launching && save.savedAt == 0 && save.depth == 1 && save.kills == 0 && away == 0)
                save.prologuePending = true;
            firstVisit = launching && save.prologuePending;
            seed = Mathf.Clamp(randomSeed, 1, 2147483646);
            floor = save.depth;
            selected = save.weapon;
            for (int i = 0; i < hazards.Length; i++) hazards[i] = new GuardianZone();
            for (int i = 0; i < enemies.Length; i++) enemies[i] = new Enemy();
            for (int i = 0; i < shots.Length; i++) shots[i] = new Shot();
            for (int i = 0; i < effects.Length; i++) effects[i] = new Effect();
            // The first real-time sync migrates older saves using their last timestamp.
            idleNow = 0;
            initialAway = firstVisit ? 0 : Mathf.Clamp(away, 0, 1440);
            UpdateIdle(initialAway * 60);
        }

        private int Roll(int n)
        {
            seed = (int)((seed * 48271L) % 2147483647L);
            return seed % n;
        }

        private float Dist(float x, float y, float x2, float y2)
        {
            return Mathf.Sqrt((x - x2) * (x - x2) + (y - y2) * (y - y2));
        }

        public int Bonus(int slot)
        {
            return EquipmentBonus(save.levels[slot], save.ranks[slot]);
        }

        private int EquipmentBonus(int level, int rank)
        {
            return level * 4 + rankBonus[rank];
        }

        public int Attack()
        {
            return 100 + save.playerLv - 1 + Bonus(save.weapon) + Bonus(5) + Bonus(6) + RingStat(true) + 4 * save.lessons[0];
        }

        public int Health()
        {
            return 1000 + 20 * (save.playerLv - 1) + (Bonus(3) + Bonus(4) + Bonus(7)) * 10 + RingStat(false) + 40 * save.lessons[1];
        }

        // One of each sound per drain, so area hits never pile up identical waves.
        public void Sound(int id)
        {
            if (!save.sound) return;
            cue = id;
            for (int i = 0; i < soundCount; i++) if (soundQueue[i] == id) return;
            if (soundCount < soundQueue.Length) soundQueue[soundCount++] = id;
        }

        public void ClearSounds()
        {
            cue = 0;
            soundCount = 0;
        }

        public void Tell(string s)
        {
            notice = s;
            toast = 2.8f;
        }

        public void Enhance()
        {
            if (!save.Owns(selected)) return;
            int level = ItemLevel(selected, gearCopy);
            if (level >= 1000000) { Tell("上限です"); return; }
            int cost = 100 + level * 50;
            int books = 1 + Mathf.FloorToInt(level / 10f);
            if (save.gold < cost || save.books < books) { Tell("ゴールドか強化本が足りません"); return; }
            save.gold -= cost;
            save.books -= books;
            CustomizeCopy();
            if (gearCopy == Primary) save.levels[selected]++;
            else save.spares[gearCopy + 2]++;
            changed = true;
            Sound(5);
            Tell(parts[selected] + "  Lv." + (level + 2));
        }

        public void Fuse()
        {
            if (!save.Owns(selected)) return;
            int rank = ItemRank(selected, gearCopy);
            if (rank >= 7) { Tell("最高レアリティです"); return; }
            int donor = MergeSource(selected, gearCopy);
            if (donor == Missing) { Tell("同じ装備を集めてください"); return; }
            if (donor == Plain) save.copies[selected] -= 1 << rank;
            else if (donor == Primary)
            {
                // Replace the unused base weapon with the selected spare.
                save.levels[selected] = ItemLevel(selected, gearCopy);
                if (gearCopy == Plain) save.copies[selected]--;
                else RemoveSpare(gearCopy);
                gearCopy = Primary;
            }
            else RemoveSpare(donor);
            CustomizeCopy();
            if (gearCopy == Primary) save.ranks[selected]++;
            else save.spares[gearCopy + 1]++;
            changed = true;
            Sound(6);
            Tell("合成成功   " + rarity[rank + 1] + "   " + parts[selected]);
        }

        public void Forge(int recipe)
        {
            if (recipe == 0)
            {
                if (save.stock[0] < 2) { Tell("銅鉱石が2個必要です"); return; }
                save.stock[0] -= 2;
                save.books += 3;
                Tell("強化本  +3");
            }
            else return;
            changed = true;
            Sound(21);
        }

        private void ClearField()
        {
            for (int i = 0; i < enemies.Length; i++) enemies[i].hp = 0;
            for (int i = 0; i < shots.Length; i++) shots[i].age = 0;
            for (int i = 0; i < effects.Length; i++) effects[i].left = 0;
            flight = shield = gust = 0;
            ResetMotion();
            ResetDomain();
            mining = -1;
            progress = 0;
            slash = 0;
            handSign = 1;
            ClearTransients();
            quake = 0;
            danger = 0;
            hurt = 0;
            safe = 1;
            spawn = 0;
            axisX = axisY = 0;
            stick = false;
        }

        public void Begin(int kind, int depth, bool carry)
        {
            ResetPassage();
            openingLesson = trainingRun = false;
            if (kind == Gates && carry && mode == Gates && page == GatePath && gateIndex > 0 && gateIndex < 3)
            {
                EnterGateRoom();
                return;
            }
            if (kind == RelicHunt && (region < 0 || region >= OpenRegions())) return;
            relicPanel = 0;
            mode = kind;
            floor = Mathf.Clamp(depth, 1, save.depth);
            BeginStars();
            if (mode == Gates) BeginGates();
            if (mode == Escort) floor = 1;
            if (mode == RelicHunt) floor = 2 + region * 4;
            if (!carry || mode == Gates)
            {
                ResetRun();
                fallen = 0;
                for (int i = 0; i < 6; i++) recharge[i] = 0;
                xp = 0;
                level = 1;
                needed = Milestone();
                maximum = Health();
                hp = maximum;
            }
            else
            {
                maximum = Health() * (1 + abilities[9] * 0.15f);
                hp = Mathf.Min(maximum, hp + maximum * 0.25f);
            }
            ClearField();
            page = Field;
            cave = 0;
            clock = 0;
            phase = 0;
            recovered = 0;
            runGold = runBooks = runIron = runOther = runCores = 0;
            down = floorKills = combo = record = earnedXP = 0;
            for (int i = 0; i < bag.Length; i++) bag[i] = 0;
            px = 216;
            py = 440;
            portal = chain = reload = reloadDuration = walk = strike = toast = 0;
            face = 1;
            success = bossOut = bossDead = offered = false;
            runKeys = 0;
            ResetStage();
            elapsed = boardTime = hitStop = 0;
            wave = 0;
            collapse = 5.5f;
            danger = 0;
            intro = 1.4f;
            pendingFloor = floor;
            completed = 0;
            if (mode == RelicHunt) StartHunt();
            if (mode == Escort) StartFreight();
            if (mode == Mine) { if (ride > 0) LoadCave(3); else EnterCave(3); intro = 0; }
            else if (mode == Rush) Spawn(true);
            else for (int i = 0; i < 12; i++) Spawn(false);
            if (ride <= 0 && mode != Mine && mode != Rush) Sound(33);
            ResetMeters();
        }

        private void LoadCave(int kind)
        {
            returnX = px;
            returnY = py;
            ClearField();
            portal = 0;
            cave = kind;
            zoom = 1;
            caveTime = kind == 3 ? 300 : (kind == 2 ? 180 : 120);
            px = 216;
            py = 440;
            remaining = veinCount = exhausted.Length;
            for (int i = 0; i < veinCount; i++)
            {
                veinsX[i] = i == 6 ? 216 : 88 + (i % 2) * 245 + Roll(39) - 19;
                veinsY[i] = i == 6 ? 352 : 220 + Mathf.FloorToInt(i / 2f) * 190 + Roll(30);
                rock[i] = i < 4 ? i % 2 : 2 + (floor - 1 + i - 4) % 13;
                if (i == 6 && kind == 2) rock[i] = 15 + (Mathf.FloorToInt(floor / 5f) - 1) % 5;
                exhausted[i] = false;
            }
            safe = 1.8f;
        }

        private void ReturnToFloor()
        {
            cave = 0;
            ClearField();
            zoom = 0.80f;
            px = returnX;
            py = returnY;
            safe = 1.8f;
            intro = 0;
        }

        public void Finish(bool won)
        {
            if (page != Field && page != Retreat && page != Pause && !(page == GatePath && mode == Gates && gateIndex > 0)) return;
            if (mode == Gates)
            {
                // Closing the run during the guardian animation still counts as a win.
                if (gateIndex == 3) won = true;
                else if (won && !(gateIndex == 2 && bossDead)) return;
            }
            if (mode == RelicHunt) won = bossDead;
            if (mode == Escort) won = FreightArrived();
            ride = 0;
            ResetPassage();
            statsOpen = false;
            fall = 0;
            success = won;
            page = Result;
            returningHome = won && mode != Gates && mode != Escort && StrataMode() && floor % 5 == 0;
            stick = false;
            toast = 0;
            pendingFloor = floor;
            Sound(won ? 16 : 17);
            if (mode == Practice) { runGold = runIron = runOther = runBooks = runCores = 0; return; }
            if (mode == Escort) PayFreight(won);
            SettleStars(won);
            if (mode == RelicHunt) { SettleHunt(won); return; }
            if (mode == Gates) { SettleGates(won); return; }
            if (IsTrial()) { pendingFloor = trialOrigin; runGold = runBooks = 0; save.kills += down; changed = true; return; }
            if (won && mode != Mine && mode != Escort)
            {
                runGold += 100 + 10 * floor;
                runBooks += mode == Hard ? 4 : 2;
                AwardKeys();
                if (mode == Normal || mode == Hard)
                {
                    pendingFloor = floor + 1;
                    save.depth = Mathf.Max(save.depth, pendingFloor);
                }
            }
            save.gold += runGold;
            for (int i = 0; i < bag.Length; i++) save.stock[i] += bag[i];
            save.books += runBooks;
            earnedXP = (recovered + runIron + runOther + runCores) * 4;
            if (save.playerLv < 100) save.playerXP += earnedXP;
            while (save.playerLv < 100 && save.playerXP >= RequiredXP())
            {
                save.playerXP -= RequiredXP();
                save.playerLv++;
            }
            if (save.playerLv == 100) save.playerXP = 0;
            save.kills += down;
            save.mined += runOther + runIron + runCores;
            save.streak = Mathf.Max(save.streak, record);
            changed = true;
        }

        public void PauseGame()
        {
            CancelPress();
            if (openingLesson) { Up(holding); return; }
            if (page == Field) { page = Pause; stick = false; axisX = axisY = 0; }
        }
    }
}
