using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Deterministic jagged seams. Age changes the exposed length, never the path.
        private void Fissure(float x, float y, float angle, float length, float width, float growth, int salt, float glow)
        {
            float u = Mathf.Cos(angle), v = Mathf.Sin(angle);
            float span = Mathf.Clamp(growth, 0, 1) * 7;
            float ax = x, ay = y;
            for (int k = 0; k < 7; k++)
            {
                if (k >= span) break;
                float jitter = k == 6 ? 0 : 0.32f * Mathf.Sin(8.03f * k + salt * 2.11f);
                float d = length * (k + 1 + jitter) / 7;
                float n = length * (0.055f * Mathf.Sin(salt * 9.32f + k * 2.29f) + 0.033f * Mathf.Cos(11.7f * k + salt));
                float f = Mathf.Min(1, span - k);
                float bx = ax + (x + d * u - n * v - ax) * f;
                float by = ay + (y + d * v + n * u - ay) * f;
                float w = width * (1 - k * 0.127f);
                Line(ax, ay + 1, bx, by + 1, w + 2, 0x93b7c9, 0.37f);
                Line(ax, ay, bx, by, w + 1, 0x070f20);
                if (glow > 0)
                {
                    Line(ax, ay, bx, by, w * 2.4f, 0xff7418, glow * 0.28f);
                    Line(ax, ay, bx, by, w * 0.52f, 0xffb341, glow);
                    if (width > 6) Line(ax, ay, bx, by, w * 0.19f, 0xfff9b7, glow);
                }
                if (k == 2 || k == 5)
                {
                    float s = k == 2 ? 1 : -1;
                    float tx = bx + (u - v * s) * length * 0.11f * f;
                    float ty = by + (v + u * s) * length * 0.11f * f;
                    Line(bx, by, tx, ty, w * 0.47f, 0x091022);
                    Line(tx, ty, tx + u * length * 0.09f * f, ty + v * length * 0.09f * f, 1.3f, Dark);
                }
                ax = bx; ay = by;
            }
        }

        private void SeamField()
        {
            float stress = Mathf.Min(1, 1f * broken / required);
            for (int i = 0; i < (mode == Escort ? required : integrity.Length); i++)
            {
                float x = seamX[i], y = seamY[i];
                if (integrity[i] <= 0)
                {
                    if (!Visible(x, y, 348)) continue;
                    float age = boardTime - splitAt[i];
                    float heat = Mathf.Clamp(1 - age * 0.58f, 0.16f + stress * 0.46f, 1);
                    for (int k = 0; k < 5; k++)
                        Fissure(x, y, i * 1.73f + k * 1.25664f, 105 + 168 * stress + 68 * Mathf.Cos(i + k * 14),
                            4.5f + stress * 4, age * 2.9f, 7 * i + k, heat);
                    Tile(34, x, y, 89, 43, Dark, 0.78f);
                    Tile(VeinFrame(i), x, y - 38, 122, 118);
                    Tile(35, x, y, 146, 89, 0xff6713, heat * 0.75f);
                    if (age < 0.52f && !save.simpleArt)
                        Shards(x, y - 21, SeamColor(i), age / 0.52f, 8);
                    continue;
                }
                int other = twins[i];
                if (other < 0 || (i > other && fuse != i) || !Visible(x, y, 435)) continue;
                float ox = seamX[other], oy = seamY[other];
                if (integrity[other] <= 0 && fuse != i) continue;
                Line(ox, oy, x, y, 7, 0x40232a, 0.65f);
                Line(ox, oy, x, y, 2, 0xffbe4f, 0.92f);
                for (int k = 0; k < 6; k++)
                {
                    float t = (k + boardTime * 1.75f) % 6 / 6;
                    Medal(x + (ox - x) * t, y + (oy - y) * t, 6, Sun);
                }
                if (i == fuse)
                {
                    float t = fuseTime / 0.48f;
                    float xx = x + (ox - x) * t, yy = y + (oy - y) * t;
                    Line(ox, oy, xx, yy, 6, 0xfff8b4);
                    Tile(35, xx, yy, 145, 145, 0xff9824);
                    Tile(37, xx, yy, 49, 49, White, 1, 13 * boardTime);
                }
            }
            for (int i = 0; i < (mode == Escort ? required : integrity.Length); i++)
            {
                if (integrity[i] <= 0 || !Visible(seamX[i], seamY[i], 141)) continue;
                SeamBody(i);
            }
        }

        private void Shards(float x, float y, int color, float t, int count)
        {
            for (int k = 0; k < count; k++)
            {
                float sign = (k % 2 == 0 ? 1 : -1);
                float dx = sign * (23 + 10 * k) * t;
                float dy = 21 * t - (34 + 11 * (k % 4)) * 4 * t * (1 - t);
                float angle = k + sign * t * 5, fade = 1 - t * t;
                Tile(32, x + dx, y + dy + 2, 7, 11, Navy, fade, angle);
                Tile(32, x + dx, y + dy, 5, 9, color, fade, angle);
                Tile(32, x + dx - 1, y + dy - 2, 2, 4, Paper, fade, angle);
            }
        }

        private void SeamBody(int i)
        {
            float x = seamX[i], y = seamY[i];
            if (i == buried)
            {
                Tile(35, x, y - 86, 100, 104, Gold, 0.66f);
                Tile(769, x, y - 105 + (save.simpleArt ? 0 : 4 * Mathf.Sin(boardTime * 3)), 49, 49);
            }
            bool active = drilling == i;
            float beat = active ? Mathf.Clamp((pulseTime - 0.38f) / 0.19f, 0, 1) : 0;
            float pulse = (1 + Mathf.Sin(boardTime * 4 + i * 3)) * 0.5f;
            int tint = SeamColor(i);
            int kind = SeamKind(i);
            bool guided = pinnedSeam == i;
            bool target = guided || (pinnedSeam < 0 && focus == i);
            if (active || target)
            {
                float r = active ? 227 : 209 + pulse * 13;
                Tile(36, x, y, r, r, guided ? Gold : tint, active ? 0.46f : guided ? 0.36f : 0.14f);
                if (active)
                {
                    Line(px, py, x, y, 9, 0x17253d, 0.52f);
                    Line(px, py, x, y, 3, tint);
                    float a = 1 - pulseTime / 0.57f;
                    Tile(37, px + (x - px) * a, py + (y - py) * a, 23, 23, White, 1, boardTime);
                }
            }
            Tile(34, x, y + 6, 112, 53, Dark, 0.73f);
            Tile(36, x, y + 5, 112, 56, tint, 0.86f);
            Tile(35, x, y - 21, 191, 165, tint, 0.43f + pulse * 0.19f + beat * 0.28f);
            float size = 89 + beat * 7;
            // All four frames share a baseline at row 48. Only the top chips away.
            Tile(VeinFrame(i), x, y + 20 - size * 0.46f, size, size);
            if (!save.simpleArt && active && pulseTime > 0.28f && integrity[i] < 1)
                Shards(x, y - 23, tint, (0.57f - pulseTime) / 0.29f, 4);
            if (!save.simpleArt && active && beat > 0)
            {
                int frame = Mathf.Min(3, Mathf.FloorToInt((1 - beat) * 4));
                Tile(636 + frame, x, y - 25, 115, 95, tint, 0.8f);
            }
            if (kind > 0)
            {
                Medal(x - 36, y - 42, 26, Navy);
                Medal(x - 36, y - 42, 22, tint);
                Label(kind == 1 ? "速" : kind == 2 ? "硬" : "爆", x - 36, y - 42, 14, Dark);
            }
            if (integrity[i] < 1)
                for (int k = 0; k < 4; k++)
                    Fissure(x, y + 5, k * 1.57f + 0.21f, 106 * (1 - integrity[i]), 3.6f, 1, k + i, 0.8f);
            if (!save.simpleArt) for (int k = 0; k < 4; k++)
            {
                float a = k * 1.57f + boardTime * 0.6f;
                float bx = x + 54 * Mathf.Cos(a), by = y + 23 * Mathf.Sin(a);
                Medal(bx, by + 4, 9, Dark);
                Medal(bx, by + 4, 6, tint);
                float t = (k + boardTime * 1.45f) % 4;
                Tile(37, x + 32 * Mathf.Sin(3.4f * k + boardTime), y - 9 - 17 * t, 9, 9, tint, 1 - t / 4, a);
            }
            if (active)
            {
                Tile(21, x + 26, y - 53 - 22 * (1 - beat), 51, 51, White, 1, -0.98f + pulseTime * 2.8f);
                if (beat > 0) Tile(37, x + 7, y - 36, 49, 49, White, beat, boardTime);
            }
            if (active || integrity[i] < 1)
            {
                Rect(x - 32, y + 32, 64, 12, Navy);
                int hits = SeamHits(i);
                float width = 60f / hits;
                for (int k = 0; k < hits; k++)
                    Rect(x - 30 + width * k, y + 34, width - 1, 8, integrity[i] * hits > k + 0.01f ? tint : Rim);
            }
            if (target && !active)
            {
                float top = y - (guided ? 98 : 86) + pulse * 7;
                if (guided)
                {
                    Rounded(x - 42, top - 32, 84, 26, 6, Navy);
                    Label("追跡中", x, top - 19, 15, Gold, 0, 77);
                    Tile(35, x, top, 66, 50, Gold, 0.8f);
                }
                Tile(Chevron, x, top + 3, 21, 21, White, 1, 1.5708f);
            }
        }

        private void FaultHud()
        {
            int left = Mathf.Max(0, required - broken);
            int layer = (floor - 1) % 5;
            int c = 3 * left <= required ? Gold : roomGlow[layer];
            Rounded(31, 69, 370, 50, 11, 0x0c1434, 0.95f);
            Tile(VeinTile + layer, 57, 93, 38, 38);
            Label(strataNames[layer], 82, 85, 14, c, -1, 79);
            Label("残り " + left, 208, 85, 14, Mist, 0, 80);
            Label("鉱脈  " + Mathf.Min(broken, required) + " / " + required, 385, 85, 14, White, 1, 129);
            float unit = 304f / required;
            for (int j = 0; j < required; j++)
            {
                float x = 81 + j * unit;
                Rect(x, 100, unit - 1.5f, 9, j < broken ? c : 0x394873);
                Rect(x, 100, unit - 1.5f, 2, White, j < broken ? 0.65f : 0.12f);
            }
            if (!save.simpleArt && !save.reduceFlash && broken > 0 && shockAge < 0.5f)
                Tile(37, 79 + Mathf.Min(broken, required) * unit, 104, 23, 23, White, 1 - 2 * shockAge);
            if (toast > 0) return;
            if (chargeTime > 0) GlowText("採掘加速  " + Mathf.CeilToInt(chargeTime), 77, 153, 14, Gold);
            if (lastBlast >= 3 && shockAge < 1.08f)
                GlowText("巻き込み " + lastBlast + " 体", 216, 226 - 22 * shockAge, 20, Sun, Mathf.Min(1, 3 * (1.08f - shockAge)));
            else if (pinnedSeam >= 0 && drilling < 0 && chargeTime <= 0)
            {
                Rounded(145, 139, 142, 32, 10, Dark, 0.82f);
                Tile(pinnedSeam == buried ? 769 : VeinFrame(pinnedSeam), 169, 154, 29, 29);
                Label("追跡中", 232, 155, 15, Gold, 0, 93);
            }
            else if (!bossOut && StarSeam(focus) && chargeTime <= 0)
                GlowText(save.spirit > 0 ? "星脈で結晶回収と精霊の力をチャージ" : "星脈を壊すと結晶を回収", 216, 154, 15, 0xffccff);
            else if (!bossOut && focus >= 0 && SeamKind(focus) > 0 && chargeTime <= 0)
            {
                int kind = SeamKind(focus);
                Rounded(103, 139, 226, 32, 12, Dark, 0.82f);
                GlowText(kind == 1 ? "緑の鉱脈で採掘加速" : kind == 2 ? "硬晶は6打で 24 XP" : "赤い鉱脈で広範囲を爆破", 216, 155, 15, SeamColor(focus));
            }
            else if (broken == 0 && drilling >= 0 && twins[drilling] >= 0)
                GlowText("金の線で連鎖破壊！", 216, 155, 17, Sun);
            else if (broken == 0 && drilling < 0 && clock < 12)
                GlowText("光る鉱脈に近づこう", 216, 155, 17, White);
            else if (left == 1 && !bossOut && fuse < 0 && chargeTime <= 0) GlowText(floor % 5 == 0 ? "あと1つで守護者出現" : "あと1つで地層崩壊", 216, 151, 16, Sun);
        }

        private void TargetMarker(float tx, float ty, int art, int tint)
        {
            float dx = ScreenX(tx) - 216, dy = ScreenY(ty) - 440;
            if (Mathf.Abs(dx) < 192 && dy > -295 && dy < 242) return;
            float k = Mathf.Min(166 / Mathf.Max(1, Mathf.Abs(dx)), (dy < 0 ? 242 : 207) / Mathf.Max(1, Mathf.Abs(dy)));
            float x = 216 + dx * k, y = 440 + dy * k;
            float a = Mathf.Atan2(dy, dx), r = 31 + 3 * Mathf.Sin(boardTime * 5);
            Tile(34, x, y, 50, 50, Dark, 0.87f);
            Tile(36, x, y, 50, 50, tint);
            Tile(art, x, y, 40, 40);
            Tile(DirectionArt, x + r * Mathf.Cos(a), y + r * Mathf.Sin(a), 21, 21, White, 1, a + 1.5708f);
        }

        private void CrystalBearing()
        {
            int pick = -1;
            float best = 1000000;
            for (int i = 0; i < drops.Length; i++)
            {
                if (drops[i] == 0 || drops[i] == 5 || attracted[i]) continue;
                float distance = Dist(px, py, dropX[i], dropY[i]);
                if (distance < best) { pick = i; best = distance; }
            }
            if (pick >= 0) TargetMarker(dropX[pick], dropY[pick], drops[pick] == 4 ? GoldGem : GemArt + drops[pick] - 1, Aqua);
        }

        private void Bearing()
        {
            int target = pinnedSeam >= 0 ? pinnedSeam : focus;
            if (target < 0 || drilling == target || (pinnedSeam < 0 && (drilling >= 0 || fuse >= 0)) || broken >= required && !bossOut) return;
            float dx = ScreenX(seamX[target]) - 216, dy = ScreenY(seamY[target]) - 440;
            if (Mathf.Abs(dx) < 178 && dy > -235 && dy < 247) return;
            float d = Mathf.Max(1, Dist(0, 0, dx, dy));
            float a = Mathf.Atan2(dy, dx), r = 106 + 5 * Mathf.Sin(boardTime * 5);
            float x = 216 + r * dx / d, y = 440 + r * dy / d;
            if (pinnedSeam >= 0)
            {
                float u = dx / d, v = dy / d;
                Tile(34, x, y, 46, 46, Navy);
                Tile(36, x, y, 46, 46, Gold);
                Tile(target == buried ? 769 : VeinFrame(target), x, y, 37, 37);
                x += 30 * u;
                y += 30 * v;
            }
            Tile(35, x, y, 58, 58, 0xffaa20, 0.72f);
            Tile(DirectionArt, x, y, 33, 33, White, 1, a + 1.5708f);
        }
    }
}
