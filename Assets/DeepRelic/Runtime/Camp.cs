using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int Camp = 25, Depot = 26, Escort = 8;
        private const int OpenCamp = 800, OpenDepot = 801, SelectHouse = 802, SelectLesson = 805,
            Improve = 810, PickLine = 811, SwitchRisk = 814, Dispatch = 815, Whistle = 816,
            JoinSpirit = 817, CampBuild = 818, RailAgain = 819;
        private string[] houses = new string[] { "鍛錬所", "精霊舎", "鉱車庫" };
        private string[] routes = new string[] { "灯火支線", "氷河鉄道", "熔岩環状線" };
        private int[] railBoss = new int[] { 2, 3, 6 };
        private int[] railColor = new int[] { 0xffc47d, 0x76eaff, 0xff8876 };
        private int house = 0, lesson = -1;
        public int railLine = 0, steam = 0, delivered = 0;
        public bool express = false;
        public float cartX = 0, cartY = 0, travelled = 0, hull = 0;
        private float whistleTime = 0, brakeTime = 0;
        private float builtAt = -5;
        private int builtHouse = -1;
        private bool urgent = false, firstDelivery = false;
        private const int RailLength = 1152;

        public int CampLevel()
        {
            return save.buildings[0] + save.buildings[1] + save.buildings[2];
        }

        private int CraftRank()
        {
            return lesson < 0 ? save.buildings[house] : save.lessons[lesson];
        }

        private int Supply()
        {
            return CraftRank() < 2 ? (lesson < 0 ? 0 : 1) : CraftRank() < 4 ? (lesson < 0 ? 1 : 0) : 2;
        }

        private int OreCost()
        {
            return (lesson < 0 ? 3 : 2) + CraftRank();
        }

        private int EmberCost()
        {
            return lesson < 0 ? CraftRank() : Mathf.FloorToInt(CraftRank() / 2f);
        }

        private bool RoomToGrow()
        {
            return CraftRank() < (lesson < 0 ? 5 : save.buildings[house]);
        }

        private bool CanGrow()
        {
            return RoomToGrow() && save.stock[Supply()] - ReservedOre(Supply()) >= OreCost() && save.embers >= EmberCost();
        }

        private void Grow()
        {
            if (!RoomToGrow()) { Tell(CraftRank() == 5 ? "最大レベルです" : "先に施設を強化しよう"); return; }
            if (!CanGrow())
            {
                Tell(save.stock[Supply()] >= OreCost() && save.stock[Supply()] - ReservedOre(Supply()) < OreCost() ?
                    "追跡中の指輪に必要な素材です" : "鉱車護衛で素材を集めよう");
                return;
            }
            save.stock[Supply()] -= OreCost();
            save.embers -= EmberCost();
            builtAt = time;
            builtHouse = house;
            if (lesson < 0) save.buildings[house]++;
            else save.lessons[lesson]++;
            Sound(5);
            Tell(lesson < 0 ? "施設を強化しました" : "鍛錬が完了しました");
            changed = true;
        }

        private bool RouteOpen(int line)
        {
            return line == 0 || (CampLevel() >= 2 * line && (save.railStars & (9 << (line - 1))) != 0);
        }

        private bool CampInput(int action)
        {
            if (action < OpenCamp || action > RailAgain) return false;
            if (action == Whistle)
            {
                if (mode == Escort && page == Field && ride == 0 && steam >= 100 && !bossDead)
                {
                    whistleTime = 0.62f;
                    hull = Mathf.Min(FullHull(), hull + 22);
                    sourceId = 31;
                    Nova(cartX, cartY, 310, Attack() * (6 + save.buildings[2]), 245, Gold, Sunburst);
                    // Kills from the horn cannot immediately refill the same blast.
                    steam = 0;
                    Sound(62);
                }
                return true;
            }
            if (page == Result && mode == Escort && (action == OpenCamp || action == RailAgain))
            {
                floor = pendingFloor;
                depotFromHome = false;
                page = action == OpenCamp ? Camp : Depot;
                lesson = -1;
                return true;
            }
            if (action == OpenCamp && (page == Home || page == Depot || page == Workshop))
            {
                if (page != Depot) lesson = -1;
                page = Camp;
                return true;
            }
            if (action == OpenDepot && (page == Home || page == Camp))
            {
                depotFromHome = page == Home;
                page = Depot;
                return true;
            }
            if (page == Camp)
            {
                if (action >= SelectHouse && action < SelectHouse + 3)
                {
                    house = action - SelectHouse;
                    lesson = -1;
                    toast = 0;
                }
                if (action == CampBuild) lesson = -1;
                if (action >= SelectLesson && action < SelectLesson + 5 &&
                    (action - SelectLesson < 2 ? house == 0 : house == 1)) lesson = action - SelectLesson;
                if (action == Improve) Grow();
                if (action == JoinSpirit && lesson >= 2)
                {
                    save.spirit = lesson - 1;
                    changed = true;
                    Tell("同行する精霊を変更しました");
                }
            }
            if (page == Depot)
            {
                if (action >= PickLine && action < PickLine + 3) railLine = action - PickLine;
                if (action == SwitchRisk) express = !express;
                if (action == Dispatch)
                {
                    if (!RouteOpen(railLine)) Tell("前の路線を踏破して基地を強化しよう");
                    else BoardLift(Escort, floor, false);
                }
            }
            return true;
        }

        // The cart follows a fixed track independent of the camera and combat RNG.
        private float TrackX(float distance)
        {
            return 216 + (56 + railLine * 33) * Mathf.Sin(distance * (railLine + 1) * Mathf.PI / RailLength);
        }

        private int FullHull()
        {
            return 100 + 15 * save.buildings[2];
        }

        private void StartFreight()
        {
            hull = FullHull();
            travelled = brakeTime = whistleTime = 0;
            firstDelivery = urgent = false;
            delivered = 0;
            steam = 45;
            cartX = 216;
            cartY = 520;
            required = 3;
            for (int i = 0; i < seamX.Length; i++)
            {
                int distance = 288 * (i + 1);
                twins[i] = -1;
                integrity[i] = i < required ? 1 : 0;
                seamX[i] = TrackX(distance) + (i % 2 == 0 ? 68 : -68);
                seamY[i] = 520 - distance - 24;
            }
            for (int i = 0; i < props.Length; i++)
                if (Mathf.Abs(propX[i] - 216) < 348) props[i] = 0;
            FindSeam();
        }

        public bool AtStation()
        {
            return broken < required && travelled >= (broken + 1) * 288;
        }

        private void LoadOre()
        {
            hull = Mathf.Min(FullHull(), hull + 12);
            steam = Mathf.Min(100, steam + 38);
            hp = Mathf.Min(maximum, hp + maximum * 0.08f);
            brakeTime = 0;
            Sound(31);
        }

        private bool FreightArrived()
        {
            return bossDead && travelled >= RailLength && broken >= required && hull > 0;
        }

        private bool FreightStep(float dt)
        {
            if (FreightArrived()) { Finish(true); return true; }
            whistleTime = Mathf.Max(0, whistleTime - dt);
            bool close = Dist(px, py, cartX, cartY) < 183;
            if (bossOut && !bossDead && Mathf.FloorToInt(clock * 4) > Mathf.FloorToInt((clock - dt) * 4)) steam = Mathf.Min(100, steam + 1);
            if (!bossOut && close && !AtStation())
            {
                travelled = Mathf.Min((broken + 1) * 288, travelled + dt * (express ? 54 : 44));
                cartX = TrackX(travelled);
                cartY = 520 - travelled;
                if (travelled >= RailLength) { Spawn(true); return true; }
                if (AtStation()) { Sound(33); Tell("光る鉱脈を壊して積み込もう"); }
            }
            int pressure = 0;
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0 && !e.echo && e.arrival <= 0 && Dist(e.x, e.y, cartX, cartY) < 82)
                    pressure += e.boss ? 2 : 1;
            }
            brakeTime = close ? 0 : brakeTime + dt;
            urgent = pressure > 0 || brakeTime > 4;
            if (urgent && whistleTime <= 0)
            {
                float rate = Mathf.Min(pressure, 5) * (1.3f + railLine * 0.35f) + (brakeTime > 4 ? 2 : 0);
                hull = Mathf.Max(0, hull - dt * rate * (express ? 1.5f : 1));
            }
            if (hull <= 0 || (express && clock >= 90)) { Finish(false); return true; }
            return bossOut;
        }

        private int FreightOre(int id)
        {
            int baseCount = id == 0 ? 4 : id == 1 ? 3 : 1;
            return (baseCount + railLine * 2) * (express ? 2 : 1);
        }

        private int FreightEmbers()
        {
            return (railLine + 1) * (express ? 2 : 1);
        }

        private void PayFreight(bool won)
        {
            pendingFloor = trialOrigin;
            runGold = runBooks = runKeys = 0;
            if (!won) return;
            int stamp = 1 << (railLine + (express ? 3 : 0));
            firstDelivery = (save.railStars & stamp) == 0;
            save.railStars |= stamp;
            save.railWins = Mathf.Min(10000000, save.railWins + 1);
            delivered = Mathf.Min(FreightEmbers(), 10000000 - save.embers);
            save.embers += delivered;
            runBooks = Mathf.Min((express ? 2 : 1) + railLine, 2147483647 - save.books);
            for (int i = 0; i < 3; i++) bag[i] = Mathf.Min(FreightOre(i), 2147483647 - save.stock[i]);
            runIron = bag[1];
            runOther = bag[0] + bag[2];
            if (firstDelivery && save.keys < 2147483647) { runKeys = 1; save.keys++; }
        }
    }
}
