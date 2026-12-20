using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int GoHome = 100, StartRun = 101, Previous = 102, Next = 103,
            OpenGear = 104, OpenForge = 105, OpenModes = 106, OpenRecord = 107,
            OpenSettings = 108, ChangeSound = 109, ChangeShake = 110, Upgrade = 111,
            Merge = 112, Slot = 120, Craft = 130, PlayMode = 140, SelectCard = 150,
            Stop = 160, Resume = 161, GiveUp = 162, Leave = 163, Continue = 164,
            Visit = 165, RollAway = 166, PrevItem = 167, NextItem = 168, OpenChest = 169, Catalog = 170, Inspect = 180, Trade = 201;
        public int holding = -1;
        private int floorPointer = -1;
        private float floorStartX = 0, floorStartY = 0;
        private bool swipingFloor = false, hintsFromHome = false;

        // Gestures are owned by one pointer. A second finger can dodge without stealing it.
        public void Down(int pointer, float x, float y)
        {
            if (launching) { LoadingTap(x, y); return; }
            if (page != layoutPage || x < 0 || y < 0 || x > 432 || y > 820) return;
            if (page == Home && save.depth > 1 && x >= 90 && x <= 342 && y >= 534 && y < 615)
            {
                floorPointer = pointer;
                floorStartX = x;
                floorStartY = y;
                swipingFloor = true;
                return;
            }
            for (int i = hitCount - 1; i >= 0; i--)
            {
                if (x < hotX[i] || y < hotY[i] || x > hotX[i] + hotW[i] || y > hotY[i] + hotH[i]) continue;
                if (page != Field && pressTime > 0) return;
                contact = actions[i];
                pressTime = 0.115f;
                touchX = x;
                touchY = y;
                touchAge = 0;
                int beforeSound = cue;
                int beforeCount = soundCount;
                Act(contact);
                if (soundCount == beforeCount && cue == beforeSound) Sound(page != layoutPage ? 14 : 3);
                if (page != layoutPage)
                {
                    layoutPage = -1;
                    toast = page == Field ? toast : 0;
                    holding = -1;
                    stick = false;
                    axisX = axisY = 0;
                }
                return;
            }
            if (page != Field || stick) return;
            holding = pointer;
            stick = true;
            stickX = x;
            stickY = y;
            axisX = axisY = 0;
        }

        public void Drag(int pointer, float x, float y)
        {
            if (swipingFloor && pointer == floorPointer)
            {
                if (page != Home || Mathf.Abs(y - floorStartY) > 36) { swipingFloor = false; return; }
                if (Mathf.Abs(x - floorStartX) < 36) return;
                swipingFloor = false;
                int previousFloor = floor;
                Act(x < floorStartX ? Next : Previous);
                if (previousFloor != floor) Sound(3);
                return;
            }
            if (!stick || page != Field || pointer != holding) return;
            float dx = x - stickX, dy = y - stickY;
            float d = Mathf.Max(44, Dist(0, 0, dx, dy));
            axisX = dx / d;
            axisY = dy / d;
            if (d > 72)
            {
                stickX = x - axisX * 72;
                stickY = y - axisY * 72;
            }
        }

        public void Up(int pointer)
        {
            if (pointer == floorPointer) swipingFloor = false;
            if (pointer != holding) return;
            holding = -1;
            stick = false;
            axisX = axisY = 0;
        }

        public void Back()
        {
            if (launching) return;
            if (page == Offline && idleView != 0) { CloseIdleOverlay(); return; }
            if (page == Story) { TurnPage(storyIndex - 1); return; }
            if (openingLesson) { Act(GoHome); return; }
            if (page == Guide) page = hintsFromHome ? Home : Options;
            else if (page == Field) PauseGame();
            else if (page == Pause || page == Retreat) page = Field;
            else if (page != Choice && page != Home) Act(GoHome);
        }

        private void Act(int action)
        {
            if (action == OpenIdle) { page = Offline; idleView = 0; idleAge = 0; return; }
            if (page == Offline && action != GoHome) { IdleAction(action); return; }
            if (page == Story) { StoryInput(action); return; }
            if (page == Guide && action == OpenSettings && hintsFromHome) { page = Home; return; }
            if (action == ReadStory) { OpenStory(true); return; }
            if (action == GoHome)
            {
                if (openingLesson)
                {
                    Up(holding);
                    save.prologuePending = false;
                    changed = true;
                }
                openingLesson = trainingRun = false;
                if (page == Result) floor = pendingFloor;
                page = Home;
                return;
            }
            if (action == Previous) floor = Mathf.Max(1, floor - 1);
            if (action == Next) floor = Mathf.Min(save.depth, floor + 1);
            if (action == StartRun) Begin(Normal, floor, false);
            if (action == OpenGear) { selected = save.weapon; page = Gear; }
            if (action == OpenForge) page = Workshop;
            if (action == OpenRecord) page = Records;
            if (action == OpenSettings) page = Options;
            if (action == BrowseHints) { hintsFromHome = page == Home; hintIndex = firstHint; page = Guide; }
            if (action == PrevHint) hintIndex = (hintIndex + entryHints.Length - 1) % entryHints.Length;
            if (action == NextHint) hintIndex = (hintIndex + 1) % entryHints.Length;
            if (action == OpenModes) page = Modes;
            if (action == ChangeShake) { save.shake = !save.shake; changed = true; }
            if (action == ChangeSound) { save.sound = !save.sound; ClearSounds(); changed = true; }
            if (action >= Slot && action < Slot + 8)
            {
                selected = action - Slot;
                if (selected < 3) { save.weapon = selected; changed = true; }
            }
            if (action == Upgrade) Enhance();
            if (action == Merge)
            {
                int before = save.ranks[selected];
                Fuse();
                if (before != save.ranks[selected]) mergeTime = 0.85f;
            }
            if (action == PrevItem) selected = (selected + 7) % 8;
            if (action == NextItem) selected = (selected + 1) % 8;
            if (action >= Craft && action < Craft + 3) Forge(action - Craft);
            if (action >= PlayMode + 1 && action <= PlayMode + 4) Begin(action - PlayMode, floor, false);
            if (action >= SelectCard && action < SelectCard + 3) Pick(action - SelectCard);
            if (action == Stop) PauseGame();
            if (action == Resume) page = Field;
            if (action == GiveUp) page = Retreat;
            if (action == Leave) Finish(cave == 2 || mode == Mine);
            if (action == Continue) Begin(mode, pendingFloor, success && (mode == Normal || mode == Hard));
            if (action == Visit)
            {
                if (cave > 0) LeaveCave();
                else if (portal > 0) EnterCave(1);
            }
            if (action == RollAway) Dodge();
            if (action == Catalog) page = Collection;
            if (action >= Inspect && action < Inspect + 20) specimen = action - Inspect;
            if (action == Trade) Exchange();
            if (action == OpenChest)
            {
                if (save.keys <= 0) { Tell("階を突破してカギを集めよう"); return; }
                save.keys--;
                int item = Roll(8);
                save.copies[item]++;
                Tell("宝箱から " + parts[item] + "  +1");
                changed = true;
                Sound(22);
            }
        }
    }
}
