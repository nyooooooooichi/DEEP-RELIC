using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int GoHome = 100, StartRun = 101, Previous = 102, Next = 103,
            OpenGear = 104, OpenForge = 105, OpenModes = 106, OpenRecord = 107,
            OpenSettings = 108, ChangeSound = 109, ChangeShake = 110, Upgrade = 111,
            Merge = 112, Slot = 118, Craft = 130, PlayMode = 140, SelectCard = 150,
            Stop = 160, Resume = 161, GiveUp = 162, Leave = 163, Continue = 164,
            Visit = 165, OpenChest = 169, Catalog = 170, Inspect = 180, Trade = 201;
        public int holding = -1;
        private int floorPointer = -1;
        private float floorStartX = 0, floorStartY = 0;
        private bool swipingFloor = false, hintsFromHome = false;

        private int menuPointer = -1, menuPage = -1, menuAction = -1;
        private float menuLeft = 0, menuTop = 0, menuRight = 0, menuBottom = 0;
        private const float ReleaseTime = 0.22f;
        private const int CancelRetreat = 294;
        private int outsideAction = -1;
        private float panelLeft = 0, panelTop = 0, panelRight = 0, panelBottom = 0;
        private bool outsidePress = false, catalogFromWorkshop = false;

        // An overlay opts in each frame. Real buttons always win the hit test.
        private void DismissOutside(int action, float x, float y, float w, float h)
        {
            outsideAction = action;
            panelLeft = x;
            panelTop = y + uiSlide;
            panelRight = x + w;
            panelBottom = panelTop + h;
        }

        private bool OutsidePanel(float x, float y)
        {
            return x < panelLeft || x > panelRight || y < panelTop || y > panelBottom;
        }

        private void BeginPress(int pointer, int action, float x, float y, bool outside)
        {
            menuPointer = pointer;
            menuAction = action;
            menuPage = page;
            outsidePress = outside;
            contact = outside ? -1 : action;
            touchX = x;
            touchY = y;
            touchAge = 0;
        }

        private void Perform(int action)
        {
            int beforeSound = cue;
            int beforeCount = soundCount;
            int previousPage = page;
            Act(action);
            if (soundCount == beforeCount && cue == beforeSound) Sound(page != previousPage ? 14 : 3);
            if (page != previousPage)
            {
                layoutPage = -1;
                toast = page == Field ? toast : 0;
                holding = -1;
                stick = false;
                axisX = axisY = 0;
            }
        }

        public void CancelPress()
        {
            EndVolume(false);
            menuAction = menuPage = -1;
            contact = -1;
            pressTime = 0;
            swipingFloor = false;
            rackPointer = -1;
            rackSpeed = 0;
        }

        public void CancelPointer(int pointer)
        {
            if (pointer == audioPointer) EndVolume(false);
            if (pointer == rackPointer || (menuAction >= 0 && pointer == menuPointer)) CancelPress();
            if (pointer == holding || pointer == floorPointer) Up(pointer);
        }

        // Gestures are owned by one pointer.
        public void Down(int pointer, float x, float y)
        {
            if (ride > 0 && page != Pause && page != Retreat) { SkipRide(); return; }
            if (launching) { LoadingTap(x, y); return; }
            if ((fall > 0 || passage > 0 || harvestTime > 0) && page == Field) return;
            if (returningHome && page == Result) return;
            if (page != layoutPage || x < 0 || y < -menuPad || x > 432 || y > 820 + menuPad) return;
            if (audioPointer != -1 || rackPointer != -1) return;
            if (InRack(x, y))
            {
                if (menuAction >= 0 || pressTime > 0.08f || StartRackTouch(pointer, x, y)) return;
            }
            if (swipingFloor) return;
            if (page == Home && x >= 68 && x <= 364 && y >= 522 + RouteOffset() && y <= 582 + RouteOffset())
            {
                if (menuAction >= 0) return;
                floorPointer = pointer;
                floorStartX = x;
                floorStartY = y;
                swipingFloor = true;
            }
            for (int i = hitCount - 1; i >= 0; i--)
            {
                if (x < hotX[i] || y < hotY[i] || x > hotX[i] + hotW[i] || y > hotY[i] + hotH[i]) continue;
                if (page != Field && (menuAction >= 0 || pressTime > 0.08f)) return;
                if (page == Field)
                {
                    if (actions[i] == OpenChart)
                    {
                        if (stick || menuAction >= 0) return;
                        BeginPress(pointer, OpenChart, x, y, false);
                        menuLeft = x - 10;
                        menuRight = x + 10;
                        menuTop = y - 10;
                        menuBottom = y + 10;
                        return;
                    }
                    contact = actions[i];
                    touchX = x;
                    touchY = y;
                    touchAge = 0;
                    pressTime = ReleaseTime;
                    Perform(contact);
                    return;
                }
                if (actions[i] == SlideMusic || actions[i] == SlideEffects)
                {
                    audioPointer = pointer;
                    audioRow = actions[i];
                    SlideVolume(x);
                    return;
                }
                // Menus commit on release. A finger can slide clear to cancel.
                BeginPress(pointer, actions[i], x, y, false);
                if (actions[i] == PointAtVein) chartPressY = y - hotY[i] + ChartTop;
                menuLeft = hotX[i] - 5;
                menuRight = hotX[i] + hotW[i] + 5;
                menuTop = hotY[i] - 5;
                menuBottom = hotY[i] + hotH[i] + 5;
                return;
            }
            if (outsideAction >= 0 && menuAction < 0 && pressTime <= 0.08f && OutsidePanel(x, y))
            {
                BeginPress(pointer, outsideAction, x, y, true);
                menuLeft = x - 12;
                menuRight = x + 12;
                menuTop = y - 12;
                menuBottom = y + 12;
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
            if (pointer == audioPointer && audioPointer != -1) { SlideVolume(x); return; }
            if (swipingFloor && pointer == floorPointer)
            {
                if (page != Home || Mathf.Abs(y - floorStartY) > 36) { CancelPress(); return; }
                if (Mathf.Abs(x - floorStartX) < 36) return;
                CancelPress();
                int previousFloor = floor;
                Act(x < floorStartX ? Next : Previous);
                if (previousFloor != floor) { toast = 0; Sound(3); }
                return;
            }
            if (pointer == rackPointer)
            {
                DragRack(x, y);
                return;
            }
            if (menuAction >= 0 && pointer == menuPointer)
            {
                if (x < menuLeft || x > menuRight || y < menuTop || y > menuBottom ||
                    (outsidePress && !OutsidePanel(x, y)))
                {
                    // A swipe starting on the mini-map is ordinary movement.
                    bool steering = menuAction == OpenChart && page == Field && !stick;
                    CancelPress();
                    if (steering)
                    {
                        stick = true;
                        holding = pointer;
                        stickX = touchX;
                        stickY = touchY;
                        Drag(pointer, x, y);
                    }
                }
                return;
            }
            if (!stick || page != Field || pointer != holding) return;
            float dx = x - stickX, dy = y - stickY;
            float distance = Dist(0, 0, dx, dy);
            float d = Mathf.Max(save.sensitivity == 0 ? 64 : save.sensitivity == 2 ? 28 : 44, distance);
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
            if (pointer == audioPointer && audioPointer != -1) { EndVolume(true); return; }
            if (pointer == floorPointer) swipingFloor = false;
            if (pointer == rackPointer)
            {
                rackPointer = -1;
                if (time - rackMovedAt > 0.09f) rackSpeed = 0;
            }
            if (menuAction >= 0 && pointer == menuPointer)
            {
                int action = menuAction;
                bool valid = menuPage == page && layoutPage == page &&
                    (!outsidePress || (outsideAction == action && OutsidePanel(touchX, touchY)));
                menuAction = menuPage = -1;
                if (valid)
                {
                    pressTime = ReleaseTime;
                    Perform(action);
                }
                else CancelPress();
                return;
            }
            if (pointer != holding) return;
            holding = -1;
            stick = false;
            axisX = axisY = 0;
        }

        public void Back()
        {
            CancelPress();
            if (ride > 0 && page != Pause && page != Retreat) { SkipRide(); return; }
            if (launching || (page == Result && returningHome)) return;
            if ((page == Options || page == Story) && preferenceView != 0)
            {
                PreferenceAction(ClosePreference);
                return;
            }
            if (page == Pause && chartOpen) { CloseChart(); return; }
            if ((page == Result || page == Pause) && statsOpen) { statsOpen = false; return; }
            if (page == Shop && drawCount > 0) { ShopDraw(CloseFind); return; }
            if (page == Shop && confirmFive) { confirmFive = false; return; }
            if (page == RingPage && replacingRing) { replacingRing = false; hitCount = 0; return; }
            if (page == Cloud) { CloudInput(CloseCloud); return; }
            if (page == Depot) { page = Camp; return; }
            if (page == RingPage) { OpenSmithy(); return; }
            if (page == GatePath) { LeaveGatePath(); return; }
            if (GateMenu()) { page = page == GateHall ? Modes : GateHall; return; }
            if (page == Trials) { page = Modes; return; }
            if (page == Shop && buyingKey) { buyingKey = false; return; }
            if (page == Collection && catalogFromRecords) { page = Records; return; }
            if (page == Collection && catalogFromWorkshop) { page = Workshop; return; }
            if (page == Records || page == Profile) { page = page == Profile && profileFromHome ? Home : Options; return; }
            if (page == Gear && (gearDetail || rankGuide)) { ShowRack(); return; }
            if (page == Offline && idleView != 0) { CloseIdleOverlay(); return; }
            if (page == Story) { TurnPage(storyIndex - 1); return; }
            if (openingLesson) { Act(GoHome); return; }
            if (page == Guide) page = hintsFromHome ? Home : Options;
            else if (page == Field) PauseGame();
            else if (page == Retreat) page = Pause;
            else if (page == Pause) page = Field;
            else if (page != Choice && page != Home) Act(GoHome);
        }

        private void SelectDepth(int next)
        {
            toast = 0;
            if (next == floor) return;
            routeSide = next > floor ? 1 : -1;
            routeAge = 0;
            floor = next;
        }

        private void Act(int action)
        {
            if (ChartInput(action)) return;
            if ((page == Options || page == Story) && PreferenceAction(action)) return;
            if (CloudInput(action) || CampInput(action)) return;
            if (GateInput(action) || StarAction(action)) return;
            if (action == ToggleStats) { statsOpen = !statsOpen; return; }
            if (page == Shop && ShopDraw(action)) return;
            if (page == Workshop && action == Craft) { Forge(0); smithAge = 0; return; }
            if (page == Workshop && action == ChooseRings) { OpenRings(); return; }
            if (page == RingPage && RingAction(action)) return;
            if (page == Home && action == ViewWeapon) { InspectBase(save.weapon); return; }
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
                if (page == Result) { floor = pendingFloor; reveal = 1; }
                page = Home;
                return;
            }
            if (page == Home && action >= FloorSlot && action < FloorSlot + 5)
            {
                int chosen = floor - (floor - 1) % 5 + action - FloorSlot;
                if (chosen > save.depth) Tell("地下" + save.depth + "階を突破しよう");
                else SelectDepth(chosen);
                return;
            }
            if (action == Previous) SelectDepth(Mathf.Max(1, floor - 1));
            if (action == Next) SelectDepth(Mathf.Min(save.depth, floor + 1));
            if (action == StartRun) BoardLift(Normal, floor, false);
            if (action == OpenGear) { page = Gear; gearFilter = 0; rackScroll = 0; ShowRack(); }
            if (action == OpenForge) OpenSmithy();
            if (action == OpenShop) { OpenMarket(); return; }
            if (action == OpenProfile)
            {
                profileFromHome = page == Home;
                portraitChoice = save.portrait;
                page = Profile;
                return;
            }
            if (page == Profile && action >= ChoosePortrait && action < ChoosePortrait + 8)
            {
                portraitChoice = action - ChoosePortrait;
                return;
            }
            if (page == Profile && action == SavePortrait)
            {
                save.portrait = portraitChoice;
                changed = true;
                page = profileFromHome ? Home : Options;
                return;
            }
            if (page == Shop && KeyOrder(action)) return;
            if (action == OpenRecord) page = Records;
            if (action == OpenSettings) { preferenceView = 0; page = Options; }
            if (action == BrowseHints) { hintsFromHome = page == Home; hintIndex = firstHint; page = Guide; }
            if (action == PrevHint) hintIndex = (hintIndex + entryHints.Length - 1) % entryHints.Length;
            if (action == NextHint) hintIndex = (hintIndex + 1) % entryHints.Length;
            if (action == OpenModes) page = Modes;
            if (action == ChangeShake) { save.shake = !save.shake; changed = true; }
            if (action == ChangeMusic) { save.musicMuted = !save.musicMuted; changed = true; }
            if (action == ChangeSound) { save.sound = !save.sound; ClearSounds(); changed = true; }
            if (page == Gear && GearAction(action)) return;
            if (action >= PlayMode + 1 && action <= PlayMode + 4) BoardLift(action - PlayMode, floor, false);
            if (action >= SelectCard && action < SelectCard + 3) Pick(action - SelectCard);
            if (action == Stop) PauseGame();
            if (action == Resume) page = Field;
            if (action == GiveUp) page = Retreat;
            if (action == CancelRetreat && page == Retreat) page = Pause;
            if (action == Leave) Finish(cave == 2 || mode == Mine);
            if (action == Continue && mode != Gates && !returningHome) BoardLift(mode, pendingFloor, success && (mode == Normal || mode == Hard));
            if (action == Visit)
            {
                if (cave > 0) LeaveCave();
                else if (portal > 0) EnterCave(1);
            }

            if (action == Catalog)
            {
                catalogFromRecords = page == Records;
                catalogFromWorkshop = page == Workshop;
                page = Collection;
            }
            if (action >= Inspect && action < Inspect + 20) specimen = action - Inspect;
            if (action == Trade) Exchange();
        }
    }
}
