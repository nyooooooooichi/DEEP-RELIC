using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // CombatArt.png follows the skills strip. All brush coordinates are world units.
        public const int ArtTop = 2352, ArtCell = 192;
        private const int BladeArc = 0, BurstStar = 1, FireBloom = 2, FlameFan = 3,
            Frost = 4, Fumes = 5, FireRock = 6, Cyclone = 7,
            Singularity = 8, Sigil = 9, Crag = 10, ArrowHead = 11,
            Rocket = 12, Plasma = 13, Thunderhead = 14, OrbitSword = 15,
            HeavyArc = 16, TwinArc = 17, Ember = 18, PulseRing = 19,
            Amethyst = 20, Slipstream = 21, Rubble = 22, Glint = 23;
        private int handSign = 1;

        private void Brush(int shape, float x, float y, float width, float height, float angle = 0, float alpha = 1)
        {
            if (alpha < 0.009f || width == 0 || height == 0) return;
            UiQuad(shape % 8 * ArtCell + 1, ArtTop + Mathf.FloorToInt(shape / 8f) * ArtCell + 1,
                ArtCell - 2, ArtCell - 2, x + offsetX, y + offsetY, width, height, angle,
                0xffffff, Mathf.Min(1, alpha));
        }

        private void DrawShots(bool hostile)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                Shot b = shots[i];
                if (b.age > 0 && b.hostile == hostile && Visible(b.x, b.y, 70)) ProjectileArt(b);
            }
        }

        // Each trailing point follows the last. Nothing in this file advances combat state.
        private void ProjectileArt(Shot b)
        {
            float angle = Mathf.Atan2(b.dy, b.dx);
            float u = Mathf.Cos(angle), v = Mathf.Sin(angle);
            float x = b.x, y = b.y;
            if (b.hostile)
            {
                if (b.style >= 11 && b.style <= 13)
                {
                    int sprite = b.style == 11 ? 97 : b.style == 12 ? 101 : 104;
                    Tile(34, x, y, 22, 22, 0x260921);
                    if (b.style == 12) Tile(sprite, x - u * 12, y - v * 12, 52, 29, White, 1, angle);
                    else Tile(sprite, x, y, 37, 37, White, 1, boardTime * 4);
                    Tile(34, x, y, 10, 10, Coral);
                    Tile(34, x, y, 6, 6, Sun);
                    return;
                }
                // A dark outline keeps hostile shots distinct even over a white impact.
                Tile(34, x, y, 18, 18, 0x540923);
                Brush(Ember, x - u * 8, y - v * 8, 33, 23, angle);
                Tile(34, x, y, 7, 7, 0xffed98);
                return;
            }
            if (b.style == 3 || b.style == 4)
            {
                bool rocket = b.style == 4;
                int tint = rocket ? 0xff902e : 0xc677ff;
                Line(b.tailX, b.tailY, b.wakeX, b.wakeY, 3, tint, 0.45f);
                Line(b.wakeX, b.wakeY, x, y, 5, tint, 0.73f);
                Tile(35, x, y, 48, 48, tint, 0.82f);
                if (rocket)
                    Brush(Rocket, x - 12 * u, y - 12 * v, 46, 43, angle);
                else
                    Brush(Plasma, x, y, 31, 31, boardTime * 6);
                return;
            }
            if (b.shard)
            {
                if (b.source == 25)
                {
                    Brush(Slipstream, x - u * 18, y - v * 18, 46, 35, angle);
                    Tile(35, x, y, 37, 37, 0x40ffbc);
                    Brush(Glint, x, y, 20, 24, angle);
                }
                else
                {
                    int tint = b.source == 10 ? 0xcd69ff : 0x8299ff;
                    Line(x - u * 40, y - v * 40, x, y, 4, tint, 0.56f);
                    Tile(35, x, y, 42, 42, tint, 0.78f);
                    Brush(b.source == 10 ? Amethyst : TwinArc, x, y, 29, 32, angle);
                }
                return;
            }
            if (b.source == 1)
            {
                Line(x - u * 65, y - v * 65, x, y, 2.5f, 0x9effe7, 0.78f);
                Brush(ArrowHead, x - 13 * u, y - 13 * v, 51, 35, angle);
                return;
            }
            // Pellets are short brass tracers. Awakened pellets have a burning tip.
            Line(x - u * 19, y - v * 19, x, y, 5, 0xff792d, 0.75f);
            Line(x - u * 13, y - v * 13, x, y, 2.4f, 0xfff4a3);
            Brush(b.style == 2 ? Ember : Glint, x, y, 18, 17, angle);
        }

        // Follow the blade along a circular path. A strip tangent to the
        // midpoint of each chord keeps the inside clear at every zoom level.
        private void SwordTrail(float x, float y, float radius, float tip, float sweep,
            float width, int tint, float fade)
        {
            if (fade <= 0.01f || radius < 1) return;
            int count = Mathf.CeilToInt(Mathf.Abs(sweep) * (save.simpleArt ? 3.5f : 6.5f));
            float step = sweep / count;
            float chord = 2 * radius * Mathf.Sin(Mathf.Abs(step) * 0.5f);
            float mid = radius * Mathf.Cos(step * 0.5f);
            float alpha = fade * (save.reduceFlash ? 0.58f : 1);
            for (int i = 0; i < count; i++)
            {
                float angle = tip - step * (i + 0.5f);
                float u = Mathf.Cos(angle), v = Mathf.Sin(angle);
                float q = (i + 0.5f) / count;
                float weight = width * (1 - q) * Mathf.Min(1, 0.24f + q * 6);
                float a = alpha * (1 - q * q);
                float r = mid - weight * 0.5f;
                Tile(32, x + r * u, y + r * v, weight, chord + 1, tint, a * 0.80f, angle);
                if (save.simpleArt || q >= 0.86f) continue;
                r = mid - weight * 0.35f;
                Tile(32, x + r * u, y + r * v, weight * 0.38f, chord + 1, 0xfffaff, a, angle);
            }
        }

        private void AttackEffects()
        {
            int weapon = WeaponId();
            float u = Mathf.Cos(tilt), v = Mathf.Sin(tilt);
            if (slash > 0)
            {
                float t = 1 - slash / 0.19f, p = EaseOut(t);
                float r = (reaches[weapon] + (level >= 6 ? 48 : 3)) * (0.82f + 0.18f * p);
                float a = tilt + handSign * (0.24f + 1.59f * p);
                float fade = 1 - t * t;
                float tx = px + Mathf.Cos(a) * r, ty = py + Mathf.Sin(a) * r;
                int arc = weapon == 4 ? HeavyArc : weapon == 3 ? TwinArc : BladeArc;
                float width = weapon == 4 ? 24 : weapon == 3 ? 12 : 17;
                SwordTrail(px, py, r, a, handSign * (2.05f + p * 1.04f), width, weaponTint[weapon], fade);
                // A compact head keeps the native pixel pattern instead of
                // stretching one 39-pixel effect to cover the full strike.
                Brush(arc, tx - 13 * Mathf.Cos(a), ty - 13 * Mathf.Sin(a), 48, 55, a, fade);
                if (weapon == 3)
                {
                    float second = Mathf.Clamp((t - 0.18f) * 1.24f, 0, 1);
                    SwordTrail(px, py, r * 0.74f, tilt - handSign * (0.15f + 1.7f * second),
                        -handSign * 2.37f, 10, 0xaa7bff, Mathf.Sin(second * Mathf.PI));
                }
                else if (weapon == 4)
                {
                    Brush(Rubble, px + u * r * p, py + v * r * p, 101, 94, tilt, 0.91f * fade);
                }
                else if (!save.simpleArt && !save.reduceFlash)
                    Brush(Glint, tx, ty, 42, 25, a + 1.57f, fade);
                if (level >= 6)
                    SwordTrail(px, py, r, a - handSign * 3.09f, handSign * 3.20f, width * 0.67f, weaponTint[weapon], fade * 0.72f);
            }
            if (strike <= 0 || weapon == 0 || weapon == 3 || weapon == 4) return;
            float alpha = strike / 0.15f, reach = 38 + 14 * (1 - alpha);
            float x = px + u * reach, y = py + v * reach + 3;
            if (weapon == 2)
            {
                Brush(FlameFan, x + 16 * u, y + 16 * v, 68, 59, tilt, alpha);
                Brush(BurstStar, x, y, 62, 53, tilt, alpha);
            }
            else
            {
                Brush(weapon == 5 ? Plasma : Glint, x, y, 47, 46, tilt + (weapon == 5 ? alpha * 2 : 0), alpha);
                Tile(36, x, y, 41 - alpha * 24, 41 - alpha * 24, weaponTint[weapon], alpha);
            }
        }

        private void Lightning(Effect f)
        {
            float a = f.left / f.duration, dx = f.dx - f.x, dy = f.dy - f.y;
            float length = Mathf.Max(1, Dist(f.x, f.y, f.dx, f.dy));
            float x = f.x, y = f.y;
            float phase = Mathf.FloorToInt((1 - a) * 5) * 2.4f + f.x;
            for (int i = 1; i <= 7; i++)
            {
                float n = i == 7 ? 0 : Mathf.Sin(i * 4.15f + phase) * Mathf.Min(0.15f, 14 / length);
                float ex = f.x + dx * i / 7 - n * dy, ey = f.y + dy * i / 7 + n * dx;
                Line(x, y, ex, ey, f.size * 3, 0xff9a15, a * 0.42f);
                Line(x, y, ex, ey, f.size * 1.6f, f.color, a);
                Line(x, y, ex, ey, f.size * 0.72f, 0xffffff, Mathf.Min(1, a * 2));
                if (i == 3 || i == 6)
                    Line(ex, ey, ex + dx * 0.09f - dy * n * 2, ey + dy * 0.09f + dx * n * 2, 1.8f, Sun, a);
                x = ex;
                y = ey;
            }
            Brush(BurstStar, f.dx, f.dy, 26 + a * 26, 36 + a * 24, phase * 0.14f, a);
        }

        private void BeamArt(Effect f, float a)
        {
            float t = 1 - a;
            float dir = Mathf.Atan2(f.dy - f.y, f.dx - f.x);
            float u = Mathf.Cos(dir), v = Mathf.Sin(dir);
            float dist = Dist(f.x, f.y, f.dx, f.dy);
            float front = dist * EaseOut(Mathf.Min(1, t * 3.6f + 0.34f));
            float x = f.x + front * u, y = f.y + front * v;
            bool spear = f.source == 27, reflected = f.source == 26;
            if (spear || f.source == 0)
            {
                Brush(spear ? Thunderhead : Slipstream, x - u * 67, y - v * 67,
                    spear ? 188 : 200, 82, dir, Mathf.Min(1, 2 * a));
                if (!spear) Brush(BladeArc, x - 8 * u, y - 8 * v, 60, 87, dir, a);
            }
            int col = spear ? 0xffad21 : reflected ? 0x4ba4ff : 0x14f8ee;
            float k = (spear ? 7 : f.size) * (0.3f + a * 0.7f);
            Line(f.x, f.y, x, y, k * 2.6f, col, 0.21f * a);
            Line(f.x, f.y, x, y, k * 1.23f, col, 0.84f * a);
            Line(f.x, f.y, x, y, k * 0.52f, 0xffffff, Mathf.Min(1, 1.8f * a));
            if (reflected)
            {
                Brush(Glint, x, y, 50, 46, dir + 0.4f, a);
                Tile(36, f.x, f.y, 25, 25, Aqua, a);
            }
            else if (!spear && f.source != 0)
            {
                float s = (0.09f + 0.79f * t) * dist;
                Brush(Slipstream, f.x + u * s, f.y + v * s, 169, k * 4, dir, a);
                for (int i = 0; i < 3; i++)
                {
                    float d = (i + t) * front * 0.33f;
                    Tile(36, f.x + u * d, f.y + v * d, k * 0.66f, k * 1.9f, White, a * 0.69f, dir);
                }
            }
        }

        private void CombatFx(Effect f)
        {
            float a = f.left / f.duration, t = 1 - a;
            if (f.type == 10) BeamArt(f, a);
            if (f.type == 11)
            {
                float scale = 3 * f.size * (1 - t * t);
                Tile(f.color, f.x + f.dx * 0.45f * t, f.y + f.dy * 0.37f * t, scale, scale, White, a, 1.3f * t);
            }
            if (f.type == 12)
            {
                float x = f.x - f.dx * t * 14, y = f.y - 19 * t;
                Brush(Plasma, x, y, 64, 64, -t * 4, a * 0.66f);
                Tile(0, x - f.dx * 13, y, f.dx * 52, 52, 0x907bff, a * 0.55f);
                Tile(0, x, y, f.dx * f.size, f.size, 0x9be4ff, a);
            }
            if (f.type == 15)
            {
                float d = f.size * (0.59f + 0.48f * Mathf.Sin(Mathf.PI * t));
                Brush(f.dy > 0 ? BurstStar : Glint, f.x, f.y, d * 1.21f, d, f.dx + 0.45f, a);
                if (f.dy > 0) Brush(Glint, f.x, f.y, d * 1.6f, d * 0.65f, -0.27f, a);
            }
        }
    }
}
