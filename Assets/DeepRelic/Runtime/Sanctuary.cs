using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public void Paint(IRelicInk canvas)
        {
            ink = canvas;
            layoutPage = page;
            outsideAction = -1;
            hitCount = 0;
            if (launching)
            {
                layoutPage = -1;
                LaunchScreen();
                ink = null;
                return;
            }
            SyncPage();
            if (ride >= SealTime && ride < RideEnd - 0.40f && page == Field)
            {
                DrawRide();
                ink = null;
                return;
            }
            if (page == Story) StoryBook();
            else if (page == Guide) LaunchScreen();
            else if (IsBoard())
            {
                Arena();
                if (page != Field)
                {
                    hitCount = 0;
                    Rect(0, 0, 432, 820, Dark, (page == Choice ? 0.80f : 0.86f) * (0.25f + EaseOut(uiAge / 0.36f) * 0.75f));
                    FloatIn();
                    if (page == Choice) Cards();
                    if (page == Pause || page == Retreat) Paused();
                    if (page == Result) Summary();
                    EndFloat();
                }
            }
            else if (page == Home) Front();
            else if (page == DepthMap) DrawDepths();
            else if (page == Gear) Outfit();
            else if (page == Lodge) LodgeScreen();
            else if (page == RelicHall) RelicScreen();
            else
            {
                Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, (page == Offline ? 0.16f : 0.58f) + 0.28f * EaseOut(uiAge / 0.35f));
                FloatIn();
                if (page == Camp) CampScreen();
                if (page == Depot) DepotScreen();
                if (page == Cloud) CloudScreen();
                if (page == Workshop) Smith();
                if (page == RingPage) RingScreen();
                if (page == Modes) Challenges();
                if (page == GateHall) DrawGateHall();
                if (page == GateBook) DrawGateBook();
                if (page == GateForge) DrawGateForge();
                if (page == GatePath) DrawGatePath();
                if (page == Spirits) SpiritHall();
                if (page == Missions) TaskHall();
                if (page == Trials) TrialHall();
                if (page == Options) Settings();
                if (page == Profile) ProfileScreen();
                if (page == Shop) Market();
                if (page == Records) Log();
                if (page == Offline) Earnings();
                if (page == Collection) Encyclopedia();
                EndFloat();
                if (page == Workshop || page == RingPage) Navigation(1);
                if (page == Modes || page == Trials || GateMenu()) Navigation(3);
                if (page == Spirits || page == Missions) Navigation(-1);
                if (page == RingPage && replacingRing) SwapPanel();
            }
            if (toast > 0 && page != RelicHall && page != Modes && (page == Field || !IsBoard()))
            {
                float y = page == Home ? 444 : page == Lodge ? (roomView ? 590 + menuPad*0.6f : 465) : page == Camp ? 248 - menuPad * 0.52f : page == Depot ? 698 + menuPad * 0.57f : page == Cloud ? 415 : page == Options ? (preferenceView == StorageView ? 641 : 652) : page == Field ? (bossOut && cave == 0 ? 165 : 143) : page == Gear ? 377 - GearLift() : page == Shop ? 685 + menuPad * 0.62f : page == Missions ? 150 : page == Spirits ? 602 : page == Workshop ? 685 + menuPad * 0.58f : page == RingPage ? 685 : 721;
                float fade = EaseOut(Mathf.Min(2.8f - toast, toast) / 0.36f);
                y += (1 - fade) * (toast < 1 ? -9 : 9);
                Rounded(47, y - 19, 338, 38, 19, Dark, 0.93f * fade);
                Label(notice, 216, y, 15, Gold, 0, 312, fade);
            }
            TouchLight();
            // Draw over combat effects and transient notices, never under an enemy.
            if (page == Field && fall <= 0)
            {
                HeroMeters();
                if (passage > 0 || harvestTime > 0)
                {
                    hitCount = 0;
                    if (passage > 0) DrawPassage();
                    else DrawHarvest();
                }
            }
            if (page == Result && returningHome)
                Rect(0, 0, 432, 820, Navy, Smooth((homeTime - 4.75f) / 0.45f));
            if (reveal > 0) Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, reveal * reveal);
            if (ride > 0 && page != Pause && page != Retreat)
            {
                hitCount = 0;
                DrawRide();
            }
            ink = null;
        }

        private void Pollen(int count, int color)
        {
            if (save.simpleArt) return;
            for (int i = 0; i < count; i++)
            {
                float x = 15 + i * 137 % 395 + 9 * Mathf.Sin(i + time * 0.7f);
                float y = 710 - (i * 257 + time * (8 + i % 11)) % 645;
                float a = 0.5f + 0.4f * Mathf.Sin(i * 103 + time * 1.5f);
                Tile(35, x, y, 13, 13, color, a * 0.6f);
                Tile(i % 4 == 0 ? 37 : 34, x, y, i % 4 == 0 ? 10 : 2, i % 4 == 0 ? 10 : 2, color, a);
            }
        }

        private void Ornament(float y, float space)
        {
            for (int i = -1; i <= 1; i += 2)
            {
                float x = 216 + i * space;
                Line(x, y, x + i * 42, y, 1, Gold, 0.62f);
                Medal(x, y, 5, Gold);
                Medal(x + i * 10, y, 3, Gold);
            }
        }

        // Short, static labels on solid panels need just a single lower shadow.
        private void Relief(string text, float x, float y, float size, int color, float limit)
        {
            Label(text, x, y + Mathf.Max(1, size * 0.105f), size, 0x140d2b, 0, limit, 0.83f);
            Label(text, x, y, size, color, 0, limit);
        }

        private string Grouped(int amount)
        {
            if (amount < 1000) return "" + amount;
            int tail = amount % 1000;
            return Grouped((amount - tail) / 1000) + (tail < 10 ? ",00" : tail < 100 ? ",0" : ",") + tail;
        }

        private string ShortCount(int amount)
        {
            bool japanese = save.language == 0;
            if (amount < (japanese ? 10000 : 1000000)) return Grouped(amount);
            int unit = japanese ? (amount >= 100000000 ? 100000000 : 10000)
                                : (amount >= 1000000000 ? 1000000000 : 1000000);
            string suffix = japanese ? (unit == 10000 ? "万" : "億") : (unit == 1000000 ? "M" : "B");
            // Discard the partial tenth before dividing. Both hosts must truncate
            // the same way, even just below a unit boundary.
            int step = unit / 10;
            int left = amount % unit;
            int whole = (amount - left) / unit;
            int fraction = (left - left % step) / step;
            return "" + whole + (fraction == 0 ? "" : "." + fraction) + suffix;
        }

        private string HomeNumber(int amount)
        {
            return amount >= 1000000 ? ShortCount(amount) : Grouped(amount);
        }

        private void Currency(int icon, int amount, float x, float y, float w)
        {
            Rounded(x, y - 15, w, 30, 14, 0x5f7794, 0.65f);
            Rounded(x + 1, y - 14, w - 2, 28, 13, Dark, 0.92f);
            Tile(icon, x + 13, y, 33, 33);
            Pop(HomeNumber(amount), x + (w + 25) / 2, y, 17.5f, Paper, w - 32, 1.3f);
        }

        private string ZoneName()
        {
            return zones[Mathf.FloorToInt((floor - 1) / 5f) % 6];
        }

        private const int Outline = 0x10162a, Sun = 0xffdf42;
        private const int FloorSlot = 310;
        // Centered coordinates let both hosts extend the menus without scaling sprites or combat.
        public float menuPad = 0;
        public float MenuPadding(float height)
        {
            if (!launching && (page != Guide && page != Home && page != DepthMap && page != Gear && page != Shop && page != Modes && page != RingPage && page != Spirits && page != Missions && page != Trials && page != Workshop && page != Camp && page != Lodge && page != RelicHall && page != Depot && !GateMenu() && page != GatePath)) return 0;
            return Mathf.Clamp((height - 820) / 2, 0, 100);
        }

        private float RouteOffset()
        {
            return menuPad * 0.55f;
        }

        // Only accent text gets an outline. The browser strokes the same roles directly on canvas.
        private void Pop(string text, float x, float y, float size, int color, float limit, float rim = 1.6f)
        {
            BadgeText(text, x, y, size, color, 0, limit, rim);
        }

        private void BadgeText(string text, float x, float y, float size, int color, int align, float limit, float rim = 1.4f, float opacity = 1)
        {
            rim = Mathf.Min(rim, size * 0.095f);
            int edge = 0x0b0613;
            if (rim >= 1.75f)
            {
                float d = 0.72f * rim;
                Label(text, x - d, y - d, size, edge, align, limit, opacity);
                Label(text, x + d, y - d, size, edge, align, limit, opacity);
                Label(text, x - d, y + d, size, edge, align, limit, opacity);
                Label(text, x + d, y + d, size, edge, align, limit, opacity);
            }
            Label(text, x, y + rim + Mathf.Min(1.15f, size * 0.05f), size, edge, align, limit, opacity);
            Label(text, x - rim, y, size, edge, align, limit, opacity);
            Label(text, x + rim, y, size, edge, align, limit, opacity);
            Label(text, x, y - rim, size, edge, align, limit, opacity);
            Label(text, x, y + rim, size, edge, align, limit, opacity);
            Label(text, x, y, size, color, align, limit, opacity);
        }

        private float PressDepth(int action)
        {
            if (contact != action) return 0;
            return menuAction >= 0 ? 0.4f + 0.6f * Smooth(touchAge / 0.12f) : Smooth(pressTime / ReleaseTime);
        }

        // Several home shortcuts share a destination with a tab.
        private float PressAt(int action, float x, float y, float w, float h)
        {
            if (Mathf.Abs(touchX - x) > w * 0.5f || Mathf.Abs(touchY - y - uiSlide) > h * 0.5f) return 0;
            return PressDepth(action);
        }

        private void DepthShortcut(float x, float y)
        {
            float cy = y + 2 * PressDepth(JumpDeepest);
            Rounded(x - 76, cy - 16, 152, 34, 10, Outline);
            Rounded(x - 74, cy - 14, 148, 29, 9, Gold);
            Rounded(x - 72, cy - 12, 144, 25, 8, 0x243876);
            Rect(x - 65, cy - 11, 130, 2, 0x526fbb);
            Label("最深到達階", x - 29, cy, 14, White, 0, 78);
            Pop("" + save.depth, x + 31, cy, 18, Gold, 36);
            Tile(Chevron, x + 58, cy, 18, 18);
            Zone(JumpDeepest, x - 82, y - 22, 164, 44);
        }

        private void FloorFeedback(float y)
        {
            if (!swipingFloor || !floorMoved || Mathf.Abs(floorDrag) < 32 || save.depth < 2) return;
            int dir = floorDrag < 0 ? 1 : -1;
            float x = 216 + dir * 179;
            bool enabled = dir < 0 ? floor > 1 : floor < save.depth;
            Tile(35, x, y, 69, 65, enabled ? Gold : Coral, 0.85f);
            Tile(Chevron, x, y, dir * 42, 42, White, enabled ? 1 : 0.48f);
        }

        private void Ping(float x, float y)
        {
            Tile(34, x, y + 1, 24, 24, Outline);
            Tile(34, x, y, 22, 22, White);
            Tile(34, x, y, 19, 19, 0xf63222);
            Label("!", x, y - 1, 16, White);
        }

        private void Shortcut(int action, int icon, string title, float x, float y, bool ready)
        {
            float press = PressAt(action, x, y, 82, 86);
            float s = 62 - 5 * press;
            float cy = y - 6 + 4 * press;
            Tile(icon, x, cy + 3, s, s, Outline, 0.85f);
            Tile(icon, x, cy, s, s);
            Pop(title, x, cy + 34, 15.5f, Lilac, 78, 1.23f);
            if (ready) Ping(x + 23, cy - 20);
            Zone(action, x - 41, y - 41, 82, 84);
        }

        private void Balance(int icon, string amount, float x, float w)
        {
            Rounded(x, 19, w, 30, 9, 0x4e6d8d);
            Rounded(x, 17, w, 30, 9, Outline);
            if (icon == -1) Tile(EnergyArt, x + 14, 32, 36, 36);
            else Tile(icon, x + 14, 32, 38, 38);
            Pop(amount, x + w / 2 + 14, 32, 16.5f, Paper, w - 41, 1.35f);
        }

        private void HomeBar()
        {
            Rect(0, 0, 432, 66, Outline);
            Rect(0, 0, 432, 62, 0x254870);
            Rect(0, 0, 432, 30, 0x305883);
            Rect(0, 59, 432, 3, 0x467199);
            Rounded(8, 5, 57, 55, 12, Outline);
            Rounded(11, 8, 51, 48, 10, 0x5db9f7);
            Tile(save.portrait, 36, 29, 48, 48);
            Pop("Lv." + save.playerLv, 37, 50, 14, Paper, 52, 1.3f);
            Meter(13, 60, 47, 6, save.playerLv == 100 ? 1 : 1f * save.playerXP / RequiredXP(), Aqua);
            Zone(OpenProfile, 0, 0, 71, 69);
            Balance(-1, save.energy + "/" + DailyEnergy, 77, 91);
            Balance(22, HomeNumber(save.gold), 177, 100);
            Balance(57, HomeNumber(save.gems), 287, 86);
            Zone(OpenIdle, 72, 3, 99, 58);
            float y = 21 + 3 * PressDepth(OpenSettings);
            for (int i = 0; i < 3; i++)
            {
                Rounded(386, y + i * 10 - 3, 32, 9, 4, Outline);
                Rounded(388, y + i * 10 - 1, 28, 4, 2, White);
            }
            Zone(OpenSettings, 377, 2, 55, 60);
        }

        private void FloorArrow(float x, int dir, bool enabled)
        {
            int action = dir < 0 ? Previous : Next;
            float y = 552 + 4 * PressDepth(action);
            Tile(Chevron, x, y, dir * 41, 41, White, enabled ? 1 : 0.27f);
            if (enabled) Zone(action, x - 32, 520, 64, 64);
        }

        private void FloorRoute()
        {
            int first = floor - (floor - 1) % 5;
            Rect(96, 547, 240, 10, Outline);
            Rect(96, 550, 240, 4, 0x7592ad);
            Rect(96, 550, 60 * Mathf.Clamp(save.depth - first, 0, 4), 4, Sun);
            for (int i = 0; i < 5; i++)
            {
                int n = first + i;
                bool active = floor == n, open = n <= save.depth;
                float x = 96 + i * 60, y = 552 + 3 * PressDepth(FloorSlot + i);
                float s = active ? 49 : 37;
                if (active)
                {
                    float pick = Smooth(routeAge / 0.46f);
                    s += 5 * Mathf.Sin(pick * Mathf.PI);
                    float q = (uiAge * 0.54f) % 1;
                    if (pick < 1)
                    {
                        Tile(36, x, y, 43 + 45 * pick, 43 + 45 * pick, White, 1 - pick);
                        Tile(35, x, y, 140, 108, Gold, 1 - pick);
                    }
                    float d = 50 + 31 * q;
                    Tile(36, x, y, d, d, Gold, 0.65f * (1 - q));
                    if (homeTime >= 5.2f) StarBurst(x, y, uiAge - 0.12f, Gold);
                }
                Tile(34, x, y + 2, s + 6, s + 6, Outline);
                Tile(34, x, y, s, s, active ? Sun : open ? 0x6bdfee : 0x546785);
                Tile(34, x, y + 1, s - 7, s - 7, active ? 0xffaf20 : 0x203555);
                if (i == 4)
                {
                    Tile(bossIcons[Mathf.FloorToInt((n - 1) / 5f) % 12], x, y - 6, s + 2, s + 2, White, open ? 1 : 0.75f);
                    Pop("" + n, x, y + 15, 15, White, 44);
                }
                else Pop("" + n, x, y - 1, active ? 23 : 17, open ? White : Mist, s - 6);
                Zone(FloorSlot + i, x - 30, 522, 60, 60);
            }
            if (save.depth > 1)
            {
                FloorArrow(35, -1, floor > 1);
                FloorArrow(397, 1, floor < save.depth);
                FloorFeedback(552);
            }
        }

        private void Depart()
        {
            float y = 606 + 6 * PressDepth(StartRun);
            Rounded(124, 610, 288, 91, 20, Outline, 0.78f);
            Rounded(124, y, 288, 698 - y, 20, Outline);
            Rounded(127, y + 3, 282, 692 - y, 16, 0x943eac);
            Rounded(130, y + 6, 276, 78, 14, 0xffbd51);
            Rounded(132, y + 8, 272, 74, 12, 0x352037);
            Rounded(132, y + 48, 272, 34, 12, 0x653322);
            Rect(132, y + 47, 272, 2, 0xac5d2a);
            Medal(166, y + 26, 6, 0xffb849);
            Medal(370, y + 26, 6, 0xffb849);
            Pop("探索開始", 268, y + 26, 24, Paper, 186, 2);
            Relief((floor > 30 ? "無限 " : "地下 ") + floor + " 階", 268, y + 64, 16, 0xffdf93, 234);
            float glint = Mathf.Max(0, Mathf.Sin(time * 1.7f));
            Tile(37, 391, y + 13, 33 * glint, 33 * glint, White, glint, time * 0.52f);
            Zone(StartRun, 122, 600, 292, 103);
        }

        private void Front()
        {
            Tile(33, 216, 113 - menuPad, 432, -246, Dark);
            Rect(0, -menuPad, 432, 0.15f * menuPad + 1, 0x305883);
            uiSlide = -0.85f * menuPad;
            HomeBar();
            uiSlide = -0.63f * menuPad;
            float sweep = 1 - EaseOut(routeAge / 0.44f);
            uiAlpha = 1 - 0.54f * sweep;
            Pop((floor > 30 ? "無限 " : "地下 ") + floor + " 階", (floor < save.depth ? 154 : 216) + routeSide * 24 * sweep, 94, 20, Sun, 176);
            Pop(ZoneName() + (floor % 5 == 0 ? " ・ 守護者" : ""), 200 + routeSide * 23 * sweep, 130, 24, Paper, 230, 2.2f);
            MapKey(344,135);
            uiAlpha = 1;
            if (floor < save.depth) DepthShortcut(345, 91);
            uiSlide = -0.45f * menuPad;
            PowerStrip(181);
            Shortcut(OpenShop, ChestArt, "ガシャ", 47, 182, save.keys > 0);
            Shortcut(Catalog, 10, "図鑑", 47, 276, false);
            Shortcut(PlayMode + Mine, GearPick, "採掘", 385, 182, false);
            Shortcut(BrowseHints, BookArt, "ヒント", 385, 276, false);
            Shortcut(OpenTasks, 188, "任務", 47, 365, CanClaim(false) || CanClaim(true));
            Shortcut(OpenSpirits, save.spirit == 0 ? 176 : 179, "精霊", 385, 365, false);
            uiSlide = 0;
            for (int j = 0; j < 12; j++)
            {
                float u = (time * 0.23f + j * 0.373f) % 1;
                float x = 216 + (j % 2 == 0 ? 1 : -1) * (64 + 46 * Mathf.Sin(j + u * 2));
                Tile(37, x, 442 - 228 * u, 9, 12, j % 3 == 0 ? Gold : Aqua, 0.67f * Mathf.Sin(u * Mathf.PI), j + u);
            }
            Dais(216, 408, 120);
            lobbyScale = 2.76f - 0.24f * (1 - EaseOut(uiAge / 0.62f)) - 0.05f * PressAt(OpenGear, 216, 347, 242, 230);
            Hero();
            lobbyScale = 0;
            if (save.spirit > 0)
            {
                Tile(35, 135, 372, 119, 119, petTint[save.spirit - 1], 0.57f);
                Tile(175 + save.spirit, 135, 372 + 6 * Mathf.Sin(time * 3), 79, 79);
            }
            Zone(OpenGear, 95, 232, 242, 230);
            if (save.spirit > 0) Zone(OpenSpirits, 95, 332, 79, 81);
            Tile(33, 216, 527 + menuPad * 0.5f, 432, 182 + menuPad, Dark);
            Rect(0, 618 + menuPad, 432, 202, Dark);
            uiSlide = 0.30f * menuPad;
            int item = save.weapon, rank = save.ranks[item];
            bool merge = MergeSource(item, Primary) != Missing;
            float y = 486 + 3 * PressDepth(ViewWeapon);
            Rounded(53, y - 23, 326, 47, 12, Outline, 0.89f);
            Rounded(57, y - 19, 39, 39, 8, swatch[rank]);
            Rounded(59, y - 17, 35, 35, 7, Navy);
            WeaponIcon(WeaponId(), 76, y, 37);
            Label(armNames[WeaponId()], 107, y - 9, 16, White, -1, 120);
            Label(rarity[rank] + "   Lv." + (save.levels[item] + 1), 107, y + 10, 13, swatch[rank], -1, 122);
            Label("攻撃力", 238, y, 14, Lavender, -1, 45);
            BadgeText(Grouped(Attack()), 337, y, 17, Gold, 1, 52, 1.1f);
            if (merge || CanEnhance(item, Primary)) UpgradeMarker(354, y, merge);
            else
            {
                Tile(Chevron, 351, y, 19, 19);
            }
            Zone(ViewWeapon, 52, 463, 328, 50);
            uiSlide = 0;
            CampShortcut(OpenCamp, 603, "基地", 48, 422);
            CampShortcut(OpenDepot, 610, "護衛", 384, 422);
            uiSlide = RouteOffset();
            FloorRoute();
            uiSlide = menuPad * 0.78f;
            IdleShortcut();
            Depart();
            uiSlide = 0;
            Navigation(2);
        }

        private void Navigation(int current)
        {
            uiSlide = menuPad * 0.86f;
            Rect(0, 725, 432, 95 + menuPad, Outline);
            for (int i = 0; i < 5; i++)
            {
                float x = 44 + 86 * i;
                bool active = i == current;
                int action = i == 4 ? OpenShop : i == 2 ? GoHome : i == 3 ? OpenModes : OpenGear + i;
                float enter = active ? TabRise() : 1;
                bool close = i == 0 && active && (gearDetail || rankGuide);
                if (close) action = CloseGear;
                bool clickable = !active || close || (i == 1 && page == RingPage) || (i == 3 && (page == Trials || page == RelicHall || GateMenu()));
                float push = clickable ? PressAt(action, x, 774, 86, 108 + menuPad) : 0;
                float top = 729 - (active ? 13 * enter : 0);
                if (active) Rounded(x - 44, top - 4, 88, 64, 12, Outline);
                Rounded(x - 42, top, 84, 828 + menuPad - top, active ? 10 : 2, active ? 0x561891 : 0x221c38);
                Rounded(x - 42, top, 84, 39, active ? 10 : 2, active ? 0x782cb8 : 0x312650);
                Rect(x - 42, top + 7, 84, 32, active ? 0x782cb8 : 0x312650);
                Rect(x - 38, top + 1, 76, 3, active ? 0xd499ff : 0x625083);
                if (active && !save.simpleArt && !save.reduceFlash && uiAge < 0.85f)
                {
                    float sweep = Smooth((uiAge - 0.14f) / 0.70f);
                    Tile(37, x - 35 + 70 * sweep, top + 2, 25, 25, White, Mathf.Sin(sweep * Mathf.PI), sweep * 2);
                }
                float size = (active ? 52 + 10 * enter : 51) - 4 * push;
                float y = 759 - (active ? 8 * enter : 0) + 3 * push;
                Tile(badges[i], x, y, size, size);
                if (active) TabShine(i, x, y);
                if (i == 3 && !active && OpenRegions() > save.relicSeen) Tile(769, x + 27, y - 18, 28, 28);
                if (active) Pop(bottom[i], x, 797, 18, Paper, 77, 1.65f);
                else Relief(bottom[i], x, 798, 14.5f, Lavender, 77);
                if (clickable) Zone(action, x - 43, 728, 86, 92 + menuPad);
            }
            uiSlide = 0;
        }

        private void Header(string title)
        {
            // The caption sits in a short raised plaque. Reserve the sides for
            // the back and close keys, including the workshop catalog shortcut.
            float half = save.language == 0 ? Mathf.Clamp(title.Length * 10.5f + 19, 62, 125) : 124;
            if (page == Workshop) half = 67;
            Rect(0, 20, 432, 39, 0x110d26);
            Rect(0, 22, 432, 33, 0x36325b);
            Rect(0, 22, 432, 3, 0x716b9e);
            Rect(0, 52, 432, 3, 0x272344);
            Rounded(214 - half, 11, 4 + 2 * half, 55, 10, 0x100b22);
            Rounded(217 - half, 13, 2 * half - 2, 49, 8, 0x655d97);
            Rounded(220 - half, 16, 2 * half - 8, 42, 6, 0x211d40);
            Rect(223 - half, 20, 2 * half - 14, 34, 0x41396d);
            Rect(223 - half, 16, 2 * half - 14, 3, 0x9a91cd);
            Rect(223 - half, 54, 2 * half - 14, 3, 0x786daa);
            if (page != Cloud || !cloudBusy)
            {
                NavKey(false, 40, 37);
                // Side margins and the space around short sheets are safe to tap.
                // The fork screen needs an explicit decision before leaving a run.
                if (page != GatePath)
                {
                    float bottom = page == Profile ? 761 : page == Missions || page == Trials || page == Spirits ||
                        page == RingPage || page == GateBook || page == GateForge ? 708 : 805 + 2 * menuPad;
                    DismissOutside(BackTarget(), 16, 7, 400, bottom - 7);
                    if (page != Workshop && page != Modes && page != Shop && !GateMenu())
                        NavKey(true, 392, 37);
                }
            }
            Relief(title, 216, 36, 21.5f, 0xe3dfff, 2 * half - 23);
        }

        private void Challenges()
        {
            float slide = uiSlide;
            uiSlide = slide - menuPad;
            Header("挑戦");
            uiSlide = slide - menuPad * 0.79f;
            GateEntrances();
            for (int i = 1; i <= 4; i++)
            {
                float y = 181 + 122 * (i - 1);
                int color = i == 1 ? Aqua : i == 2 ? Coral : i == 3 ? Gold : 0xcb93ff;
                uiSlide = slide + (i * 0.33f - 0.90f) * menuPad;
                float down = PressDepth(PlayMode + i);
                y += down * 3;
                int shade = i == 1 ? 0x234773 : i == 2 ? 0x532e5b : i == 3 ? 0x3b3765 : 0x442866;
                Panel(23, y, 386, 112, color, shade, 10);
                Rect(128, y + 7, 274, 98, Navy, 0.26f);
                Rect(125, y + 16, 2, 80, color, 0.54f);
                Medal(126, y + 56, 7, color);
                Tile(35, 76, y + 59, 102, 107, color, 0.59f);
                float settle = 1 - EaseOut((uiAge - i * 0.07f) / 0.44f);
                float iconSize = 86 - 25 * settle - 3 * down;
                float lift = save.simpleArt ? 0 : 2.5f * Mathf.Sin(time * 2.9f + i);
                Tile(34, 76, y + 88, 74, 17, Navy, 0.58f);
                Tile(i == Mine ? GearPick : i == Rush ? bossIcons[0] : i == Practice ? 142 : 9, 76, y + 55 + 10 * settle + lift,
                    iconSize, iconSize, 0xffffff, 1, -0.18f * settle);
                BadgeText(modes[i], 143, y + 35, 22, color, -1, 214, 1.7f);
                Label(submode[i], 143, y + (i == Hard ? 64 : 78), 15, White, -1, 246);
                if (i == Hard) Label("推奨戦力 " + Suggested(floor, true), 143, y + 90, 14, Gold, -1, 247);
                Tile(Chevron, 380, y + 35, 20, 20);
                Zone(PlayMode + i, 23, y, 386, 112);
            }
            uiSlide = slide + 0.65f * menuPad;
            RelicEntrance();
        }

        private void Log()
        {
            Header("探索記録");
            Tile(35, 216, 179, 218, 196, 0xffd37a, 0.32f);
            Tile(save.portrait, 216, 174, 149, 149);
            Label("プレイヤー  Lv." + save.playerLv + "     " + save.playerXP + " / " + RequiredXP() + " XP", 216, 270, 17, Gold);
            Meter(80, 289, 272, 9, save.playerLv == 100 ? 1 : 1f * save.playerXP / RequiredXP(), Aqua);
            Panel(27, 314, 378, 406);
            for (int i = 0; i < 6; i++)
            {
                float y = 350 + i * 66;
                int n = i == 0 ? save.depth : i == 1 ? save.kills : i == 2 ? save.streak : i == 3 ? save.mined : i == 4 ? save.gold : save.books;
                Label(stats[i], 57, y, 16, Mist, -1);
                BadgeText("" + n, 375, y, 21, i == 0 ? Gold : Paper, 1, 165, 1.7f);
                if (i < 5) Line(57, y + 33, 375, y + 33, 1, Rim);
            }
            Button(Catalog, "鉱石図鑑", 101, 747, 230, 57, 1);
        }
    }
}
