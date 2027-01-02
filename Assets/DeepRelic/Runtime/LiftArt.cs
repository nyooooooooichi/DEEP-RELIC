using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private int LiftTint()
        {
            if (mode == RelicHunt) return ruinColors[region];
            if (mode == Gates) return fierce ? Coral : gateTint[gateKind];
            if (IsTrial()) return mode == Weekly ? 0xd3a4ff : Gold;
            if (mode == Rush || mode == Hard) return Coral;
            if (mode == Mine) return Gold;
            if (mode == Practice) return 0xb0a0ff;
            int area = Mathf.FloorToInt((floor - 1) / 5f) % 6;
            return area == 0 ? Aqua : elements[area - 1];
        }

        // The same steel shutters meet over the source screen and open onto the shaft.
        private void ShaftGate(float closure)
        {
            float gap = (1 - closure) * (452 + menuPad);
            for (int side = -1; side <= 1; side += 2)
            {
                float edge = 410 + side * gap;
                float top = side < 0 ? edge - 456 - menuPad : edge;
                Rect(0, top, 432, 456 + menuPad, Dark);
                for (int j = 0; j < 5; j++)
                {
                    float band = edge + side * (60 + 99 * j);
                    Tile(32, 216, band, 432, 95, Navy);
                    for (int k = 0; k < 4; k++)
                    {
                        float beam = 54 + k * 108;
                        Line(beam - 50, band + 46, beam + 50, band - 46, 11, Rim, 0.28f);
                        Tile(34, beam, band + 40, 6, 6, Rim);
                    }
                }
                Tile(32, 216, edge + side * 10, 432, 18, Rim);
                Tile(32, 216, edge + side * 11, 432, 10, Outline);
                for (int k = 0; k < 9; k++) Medal(24 + k * 48, edge + side * 11, 5, Gold);
                Line(0, edge, 432, edge, 3, Gold);
                Tile(35, 216, edge, 550, 60, Gold, closure * 0.77f);
                Medal(216, edge + side * 8, 42, Gold);
                Medal(216, edge + side * 9, 36, Dark);
                Medal(216, edge + side * 9, 22, Aqua);
            }
        }

        private void MineShaft(float travel, float speed, int tint)
        {
            Rect(0, 0, 432, 820, Navy);
            Tile(35, 216, 374, 475, 1080, tint, 0.32f);
            for (int j = 0; j < 6; j++)
            {
                float y = 1020 - (j * 204 + travel * 0.42f) % 1224;
                Line(0, y, 432, y, 11, Dark, 0.59f);
                Line(0, y - 6, 432, y - 6, 2, tint, 0.15f);
                Line(0, y - 138, 147, y, 12, Dark, 0.55f);
                Line(432, y - 138, 285, y, 12, Dark, 0.55f);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                for (int i = 0; i < 9; i++)
                {
                    float x = 216 + side * (209 + 25 * Mathf.Sin(i * 13 + side));
                    float y = 1010 - (i * 139 + travel + 87 * side + 90) % 1251;
                    Tile(56, x, y, 183, 225, 0x607bb1, 1, i * 1.63f);
                    if (i % 3 != 0) continue;
                    Tile(35, x - side * 55, y, 181, 163, tint, 0.56f);
                    Tile(mode == Rush || mode == Hard ? 58 : mode == Practice ? 59 : 10, x - side * 44, y, 86, 82, White, 0.83f, -side * 0.90f);
                }
                float rail = 216 + side * 181;
                Rect(rail - 9, 0, 18, 820, Dark);
                Rect(rail - 6, 0, 12, 820, Rim);
                Rect(rail - 3, 0, 7, 820, Navy);
                Rect(rail - side * 7, 0, 2, 820, tint, 0.42f);
                for (int j = 0; j < 6; j++)
                {
                    float y = 950 - (travel * 1.21f + 182 * j) % 1092;
                    Tile(32, rail, y, 29, 16, Dark);
                    Tile(32, rail, y, 25, 10, Rim);
                    Medal(rail, y, 6, Gold);
                }
            }
            for (int j = 0; j < 46; j++)
            {
                float x = (j * 139 + 11) % 432;
                float y = 980 - (j * 107 + travel * (0.73f + j % 7 * 0.16f) + ride * 40) % 1030;
                int c = j % 3 == 0 ? Gold : tint;
                Line(x, y, x, y - 1 - speed * (12 + j % 7 * 10), 1 + j % 2, c, 0.44f);
                if (j % 2 == 0) Tile(37, x, y, 10, 10, c, 0.85f);
            }
        }

        private void LiftWheel(float x, float y, float a)
        {
            Tile(34, x, y, 54, 54, Dark);
            Tile(36, x, y, 46, 46, Gold);
            for (int i = 0; i < 3; i++)
                Tile(32, x, y, 36, 4, 0xb17444, 1, a + i * 1.0472f);
            Tile(34, x, y, 17, 17, Gold);
            Tile(34, x, y, 9, 9, Dark);
        }

        private void ShaftLamp(float x, float y, float swing)
        {
            float bob = x + Mathf.Sin(swing) * 7;
            Line(x, y - 41, bob, y - 13, 4, Dark);
            Tile(35, bob, y, 148, 160, 0xff8f28, 0.78f);
            Rounded(bob - 13, y - 18, 26, 36, 7, Dark);
            Rounded(bob - 10, y - 15, 20, 30, 6, 0xff972b);
            Tile(34, bob, y + 2, 15, 25, 0xffffb9);
            Tile(32, bob, y - 15, 25, 5, 0xad6230);
            Tile(32, bob, y + 15, 25, 5, 0xad6230);
            Tile(35, bob, y, 78, 96, Gold, 0.73f);
        }

        private void LiftDeck(float deck, float travel, float speed, int tint)
        {
            Tile(35, 216, deck - 100, 391, 382, tint, 0.48f);
            Line(77, deck - 53, 355, deck - 53, 7, Dark);
            Line(77, deck - 56, 355, deck - 56, 2, Gold, 0.73f);
            for (int side = -1; side <= 1; side += 2)
            {
                float post = 216 + side * 143;
                Line(post, 0, post, deck, 10, Dark);
                Line(post, 0, post, deck, 4, 0x9d6f46);
                for (int j = 0; j < 26; j++)
                {
                    float y = deck - 15 - j * 21;
                    Tile(32, post, y, 8, 4, Gold, 0.82f);
                }
                Line(post, deck - 30, post - side * 39, deck + 2, 13, Dark);
                Line(post, deck - 30, post - side * 39, deck + 2, 8, Rim);
                Line(post, deck - 202, post - side * 33, deck - 202, 8, Dark);
                Line(post, deck - 225, post - side * 29, deck - 202, 5, Dark);
                ShaftLamp(post - side * 31, deck - 161, ride * 6 + side);
                for (int j = 0; j < 9; j++)
                {
                    float t = (ride * 2.7f + j * 0.381f) % 1;
                    float sy = deck + 22 - t * (28 + j * 8);
                    float sx = post + side * (35 - t * (6 + j * 7));
                    Line(sx, sy, sx - side * 4, sy - 10, 2, Gold, (1 - t) * speed);
                    Tile(35, sx, sy, 19, 23, 0xff802c, (1 - t) * speed);
                }
            }
            Rect(39, deck + 3, 354, 49, Dark);
            for (int k = 0; k < 9; k++)
            {
                float x = 49 + k * 38;
                Rect(x, deck + 7, 35, 32, 0x75442e);
                Line(x + 2, deck + 13, x + 32, deck + 13, 4, 0xc47b39);
                Line(x + 2, deck + 25, x + 29, deck + 25, 3, 0x532d27);
            }
            for (int side = -1; side <= 1; side += 2)
            {
                float post = 216 + side * 142;
                Line(post, deck + 38, 216 + side * 72, deck + 70, 16, Dark);
                Line(post, deck + 38, 216 + side * 72, deck + 70, 8, Rim);
                LiftWheel(216 + side * 171, deck + 27, travel * side * 0.038f);
            }
            Rect(50, deck - 4, 332, 12, Dark);
            Rect(51, deck - 2, 330, 6, Gold);
            Rect(82, deck + 40, 268, 6, Rim);
            Rect(105, deck + 60, 222, 15, Dark);
            Rect(107, deck + 64, 218, 4, tint);
            for (int k = 0; k < 5; k++)
            {
                float x = 96 + k * 60;
                Rect(x - 7, deck + 3, 14, 40, Dark);
                Rect(x - 4, deck + 3, 8, 40, Rim);
                Tile(34, x, deck + 18, 6, 6, Gold);
            }
            Medal(216, deck + 43, 49, Dark);
            Medal(216, deck + 43, 41, Gold);
            Medal(216, deck + 43, 36, Navy);
            Medal(216, deck + 43, 21, tint);
            Medal(216, deck + 41, 10, White);
            Tile(35, 216, deck + 43, 142, 92, tint, 0.65f);
            liftX = 204 + Mathf.Sin(ride * 5) * 2;
            liftScale = 2.82f;
            liftY = deck - 24 * liftScale - 4;
            Hero();
            liftScale = 0;
        }

        private void DepthPath(int depth, float y, int tint, float progress)
        {
            int stop = (depth - 1) % 5;
            Line(108, y, 324, y, 6, Dark);
            Line(108, y, 324, y, 2, Rim);
            if (stop > 0) Line(108, y, 108 + 54 * stop * progress, y, 3, tint);
            for (int j = 0; j < 5; j++)
            {
                float x = 108 + j * 54;
                int c = j == stop ? Gold : j < stop ? tint : Rim;
                Medal(x, y, j == stop ? 25 : 17, Dark);
                Medal(x, y, j == stop ? 20 : 13, c);
                Medal(x, y, j == stop ? 14 : 9, j < stop ? tint : Navy);
                if (j == stop)
                {
                    Tile(35, x, y, 70, 64, Gold, 0.73f);
                    Medal(x, y, 8, White);
                }
                if (j == 4) Tile(9, x, y, 35, 35, j == stop ? White : Mist, j == stop ? 1 : 0.86f);
            }
        }

        private void LiftTitle(int tint, float age)
        {
            bool route = mode == Normal || mode == Hard;
            string stage = (floor > 30 ? "無限 " : "地下 ") + floor + " 階";
            string title = trainingRun ? "チュートリアル" : route ? ZoneName() : mode == Mine ? bgNames[3] : modes[mode];
            string caption = IsTrial() ? (mode == Weekly ? "週間   ・   150秒" : "本日   ・   90秒") : route ? (mode == Hard ? "高難易度   ・   " : "") + stage : mode == Mine ? modes[mode] : ZoneName();
            string goal = IsTrial() ? TrialGoal(mode, trialDay) : trainingRun ? "移動と採掘を覚えよう" : mode == Mine ? "鉱石 7 か所   ・   制限 5 分" :
                mode == Rush ? "守護者 6 体を倒せ" : mode == Practice ? "武器と技を試そう" :
                floor % 5 == 0 ? "地層を破り、守護者を倒せ" : "鉱脈を" + required + "本破壊せよ";
            if (mode == RelicHunt)
            {
                title = ruinNames[region];
                caption = "遺物探査   ・   " + relicNames[save.relicTool];
                goal = "祭壇を2つ巡り、中央の門へ";
            }
            if (mode == Escort)
            {
                title = routes[railLine];
                caption = express ? "急行   90秒" : "鉱車護衛";
                goal = "鉱車と進み、鉱脈を3本壊そう";
            }
            if (mode == Gates)
            {
                caption = GateTitle() + (fierce ? "   ・   " + GateSeconds() + "秒" : "   ・   無制限");
                title = gateKind == 3 ? bossNames[save.gateBoss] : gateNames[gateKind];
                goal = GateHint(gateKind);
            }
            float enter = EaseOut((age - 0.07f) / 0.48f);
            float y = 164 - 26 * (1 - enter);
            Tile(35, 216, y, 646, 356, Dark, 1);
            Tile(35, 216, y, 587, 295, Dark, 0.96f);
            uiAlpha = enter;
            Pop(caption, 216, y - 50, 22, Gold, 312);
            Pop(title, 216, y, 39, White, 355, 2.6f);
            float span = 137 * enter;
            Line(216 - span, y + 41, 216 + span, y + 41, 2, tint);
            Medal(216 - span, y + 41, 8, tint);
            Medal(216 + span, y + 41, 8, tint);
            Tile(35, 216, y + 41, 247, 42, tint, 0.54f);
            float shine = Smooth((age - 0.22f) / 0.90f);
            Tile(37, 79 + 274 * shine, y + 41, 34, 34, White, Mathf.Sin(shine * Mathf.PI), age * 4);
            float focusIn = EaseOut((age - 0.23f) / 0.51f);
            uiAlpha = focusIn;
            float baseY = 662 + 21 * (1 - focusIn);
            Tile(35, 216, baseY, 664, 313, Dark);
            Tile(35, 216, baseY, 592, 317, Dark);
            if (route) DepthPath(floor, baseY - 38, tint, focusIn);
            else Tile(mode == RelicHunt ? 760 + save.relicTool : mode == Gates ? GateIcon(gateKind) : IsTrial() ? 189 : mode == Mine ? GearPick : mode == Rush ? 9 : GearBlade, 216, baseY - 45, 58, 58);
            Pop(goal, 216, baseY + 6, 19, White, 358);
            uiAlpha = Smooth((age - 0.55f) / 0.22f) * (1 - Smooth((ride - BrakeTime) / 0.15f));
            GlowText("タップでスキップ", 216, 766, 14, Mist);
            uiAlpha = 1;
        }

        private void DrawRide()
        {
            if (ride < SealTime) { ShaftGate(Smooth(ride / SealTime)); return; }
            int tint = LiftTint();
            float age = ride - SealTime;
            float u = Mathf.Clamp(age / (BrakeTime - SealTime), 0, 1);
            float speed = 4 * u * (1 - u);
            float travel = (Smooth(u) - skippedTravel) * 1100;
            float brake = Smooth((ride - BrakeTime) / 0.30f);
            if (ride < RideEnd - 0.40f)
            {
                float deck = 496 - 14 * speed + 2 * speed * Mathf.Sin(age * 34) + 10 * Mathf.Sin(brake * Mathf.PI);
                MineShaft(travel, speed, tint);
                LiftDeck(deck, travel, speed, tint);
                LiftTitle(tint, age);
                if (age < 0.35f) ShaftGate(1 - EaseOut(age / 0.35f));
                if (ride >= BrakeTime)
                {
                    Rect(0, 0, 432, 820, Dark, brake);
                    Tile(35, 216, 455, 610, 598, tint, 0.8f * brake);
                    Tile(35, 216, 455, 350, 350, Gold, brake);
                }
                return;
            }
            float open = Smooth((ride - RideEnd + 0.40f) / 0.40f);
            Rect(0, 0, 432, 820, Dark, 1 - open);
            Tile(35, 216, 455, 610, 598, tint, 0.8f * (1 - open));
            Tile(35, 216, 455, 350, 350, Gold, 1 - open);
            Tile(36, 216, 455, 75 + 456 * open, 41 + 197 * open, tint, 1 - open);
            for (int j = 0; j < 18; j++)
            {
                float a = j * 2.4f;
                float reach = (32 + 17 * (j % 8)) * open;
                Tile(37, 216 + Mathf.Cos(a) * reach, 454 + Mathf.Sin(a) * reach - 45 * open,
                    19, 19, j % 2 == 0 ? Gold : tint, 1 - open, a + open);
            }
        }
    }
}
