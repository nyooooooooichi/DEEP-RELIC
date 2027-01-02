using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void GroundStrike(Effect f)
        {
            float a = f.left / f.duration, t = 1 - a, x = f.x, y = f.y;
            float dir = Mathf.Atan2(f.dy, f.dx);
            float r = f.size * EaseOut(t);
            if (f.type == 13)
            {
                // A short, broad cone with two offset tongues and a trailing spray of sparks.
                float reach = f.size * (0.62f + 0.38f * EaseOut(Mathf.Min(1, t * 2.8f)));
                float fade = Mathf.Min(1, a * 1.9f);
                for (int i = -1; i <= 1; i++)
                {
                    float theta = dir + i * (0.43f + 0.045f * Mathf.Sin(19 * t));
                    float d = reach * (i == 0 ? 0.54f : 0.495f);
                    Brush(FlameFan, x + d * Mathf.Cos(theta), y + d * Mathf.Sin(theta),
                        d * 2.05f, d * (1.92f - t * 0.34f) * (i < 0 ? -1 : 1), theta - 0.05f, fade * (i == 0 ? 0.93f : 0.65f));
                }
                for (int j = 0; j < 12; j++)
                {
                    float theta = dir + 0.81f * Mathf.Sin(j * 2.3f);
                    float d = reach * (0.58f + t * 0.45f + (j % 3) * 0.061f);
                    Tile(37, x + d * Mathf.Cos(theta), y + d * Mathf.Sin(theta), 16 + 9 * a, 6, Sun, fade, theta);
                }
                return;
            }
            if (f.type == 14)
            {
                float d = f.size * t * 0.62f;
                for (int k = -1; k <= 1; k += 2)
                {
                    float ox = f.x - f.dy * 12 * k, oy = f.y + f.dx * 12 * k;
                    Line(ox, oy, ox + d * f.dx, oy + d * f.dy, 5 * a, f.color, a);
                }
                Brush(Rubble, x, y, 40 + r * 0.55f, 56, dir, a);
                return;
            }
            if (f.type == 16)
            {
                Brush(FireBloom, x, y, r * 1.71f, r * 1.71f, x % 4, Mathf.Min(1, a * 1.6f));
                Brush(Glint, x, y, f.size * 2.2f, f.size, -0.22f, a * a);
            }
            else
            {
                Tile(36, x, y, r * 3, r * 3, Coral, a);
                Brush(BurstStar, x, y, r * 3.5f, r * 3.5f, -t, a);
            }
        }

        private void FractureWave(Effect f, float t)
        {
            float r = f.size, x = f.x, y = f.y;
            bool frozen = f.source == 19;
            float envelope = Mathf.Min(1, (1 - t) * 2.7f);
            int count = frozen ? 9 : 11;
            for (int i = 0; i < count; i++)
            {
                float theta = i * 6.28318f / count + 0.25f;
                if (!frozen) theta += 0.13f * Mathf.Sin(i * 3.9f);
                float u = Mathf.Cos(theta), v = Mathf.Sin(theta);
                float q = Mathf.Clamp((t - 0.045f * (i % 3)) * 2.65f, 0, 1);
                float d = r * (0.22f + 0.63f * EaseOut(q));
                if (!frozen) d *= 0.89f + 0.14f * Mathf.Sin(4.2f * i);
                float cx = x + u * d, cy = y + v * d;
                float size = (0.33f + 0.047f * (i % 3)) * r;
                if (frozen)
                {
                    Brush(Frost, cx, cy, size, size * q * 1.14f, theta + 1.57f, envelope * 0.92f);
                    Tile(37, cx + u * 14, cy + v * 14, 24, 24, White, envelope * q, -theta);
                }
                else
                {
                    float ax = x + u * 26, ay = y + v * 26;
                    for (int j = 1; j <= 5; j++)
                    {
                        float len = 26 + (d - 26) * j * 0.2f;
                        float off = j == 5 ? 0 : 15 * Mathf.Sin(i * 4.43f + j * 2.76f);
                        float bx = x + u * len - v * off, by = y + v * len + u * off;
                        Line(ax, ay, bx, by, 9 - j, 0x34191d, envelope);
                        Line(ax, ay, bx, by, 3.5f - 0.4f * j, j < 3 ? Sun : 0xff862d, envelope);
                        if (j == 3) Line(ax, ay, ax + u * 24 + v * off * 2, ay + v * 24 - u * off * 2, 3, 0xff9126, envelope);
                        ax = bx; ay = by;
                    }
                    Brush(Crag, cx, cy, size, size * q, theta + 1.57f, envelope * 0.94f);
                    Brush(Rubble, cx, cy - 29 * Mathf.Sin(t * Mathf.PI), size, size, theta + t, envelope);
                }
            }
        }

        private void Shockwave(Effect f)
        {
            float a = f.left / f.duration, t = 1 - a;
            float x = f.x, y = f.y, r = f.size * EaseOut(t);
            if (!Visible(x, y, f.size + 205)) return;
            if (f.type == Blades)
            {
                float reach = 0.37f * f.size + 0.63f * r;
                for (int k = 0; k < 4; k++)
                {
                    float angle = t * 4.6f + k * 1.5708f;
                    float bx = x + Mathf.Cos(angle) * reach, by = y + Mathf.Sin(angle) * reach;
                    SwordTrail(x, y, reach, angle, 1.15f, 9, 0x68caff, a);
                    Tile(25, bx, by, 49, 49, 0xffffff, Mathf.Min(1, a * 2.2f), t * 10 + angle);
                }
                return;
            }
            if (f.type == Vortex)
            {
                float swell = Mathf.Min(1, 0.28f + t * 4.6f), fade = Mathf.Min(1, a * 2.4f);
                float scale = f.size * (1.19f + 0.13f * Mathf.Sin(t * 21)) * swell;
                Brush(Cyclone, x, y - scale * 0.24f, scale, scale * 1.35f, 0.1f * Mathf.Sin(t * 18), fade);
                for (int i = 0; i < 6; i++)
                {
                    float angle = i * 1.0472f + t * 7.8f, len = f.size * (1 - t * 0.83f);
                    Brush(f.color == 0xff7638 ? Ember : Slipstream, x + len * Mathf.Cos(angle),
                        y - t * 61 + len * Mathf.Sin(angle) * 0.82f, 60, 38, angle + 1.95f, fade);
                }
                return;
            }
            if (f.type == Impact)
            {
                // The damage is immediate. Start with a contact flare, then dissipate the tail.
                if (f.source == 7)
                {
                    float trail = Mathf.Max(0, 1 - t * 3.25f);
                    Brush(FireRock, x + 23 * trail, y - 89 * trail, 104 + 36 * trail, 156, 0.16f, Mathf.Min(1, trail * 2.4f));
                    Brush(Rubble, x, y, 2.27f * r, 2.13f * r, t * 1.2f, a);
                }
                Brush(FireBloom, x, y, 1.68f * r, 1.62f * r, 0.22f * t, Mathf.Min(0.96f, a * 1.93f));
                Brush(Glint, x, y, 222 * a, 78 * a, -0.16f, a);
                Tile(36, x, y, 2 * r, 2 * r, f.color, a);
                return;
            }
            if (f.source == 19 || f.source == 28)
            {
                FractureWave(f, t);
                Brush(PulseRing, x, y, r * 2.55f, r * 2.55f, t * 0.73f, a);
                return;
            }
            if (f.source == 4)
            {
                Brush(Crag, x, y + 16, r * 1.37f, r, 0, a);
                Brush(Rubble, x, y, r * 2, r * 1.8f, -t * 0.39f, a);
            }
            // The golden supernova has two advancing fronts. Preserve the mine and boss palettes.
            bool solar = f.source == 12;
            Tile(35, x, y, 2 * r, 2 * r, f.color, a * 0.74f);
            Tile(36, x, y, 2 * r, 2 * r, f.color, a);
            if (solar)
            {
                Brush(BurstStar, x, y, r * 1.75f, r * 1.75f, 0.78f * t, a * 0.85f);
                Brush(FireBloom, x, y, r * 0.79f, r * 0.79f, -0.22f, a * 0.86f);
                Brush(Glint, x, y, r * 2.1f, r * 0.85f, 0, a);
            }
            else Tile(36, x, y, r * 1.62f, r * 1.62f, White, a * 0.8f);
            for (int k = 0; k < 16; k++)
            {
                float angle = k * 0.3927f + 0.12f;
                float d = r * (0.66f + (k * 3 % 5) * 0.09f);
                float sx = x + d * Mathf.Cos(angle), sy = y + d * Mathf.Sin(angle);
                if (solar)
                {
                    Brush(HeavyArc, sx, sy, 31, 0.44f * r, angle, a);
                    Brush(Glint, sx, sy, 88 * a, 24, angle, a);
                }
                else
                {
                    Tile(32, sx, sy, a * 0.33f * r, 4 * a, Sun, a, angle);
                    Tile(37, sx, sy, 12, 15, White, a, angle);
                }
            }
        }

        private int BoostColor()
        {
            if (boostId == 6) return 0xff923d;
            if (boostId == 7) return 0x57ceff;
            if (boostId == 8) return 0xffda64;
            if (boostId == 9) return 0x51ffa0;
            return boostId == 10 ? 0x76efef : 0x9cff6b;
        }

        // Support picks resolve at the feet when the card has finished travelling.
        private void BoostArt()
        {
            if (boostId < 0 || rewardAge <= 0.34f || rewardAge >= 0.85f) return;
            float t = (rewardAge - 0.34f) / 0.51f, f = EaseOut(t);
            float a = Mathf.Sin(t * Mathf.PI), y = py + 21;
            int tint = BoostColor();
            Tile(35, px, y, 150, 53, tint, a * 0.81f);
            for (int i = -1; i <= 1; i += 2)
            {
                float x = px + i * 42;
                if (boostId == 6)
                {
                    for (int j = 0; j < 3; j++)
                        Brush(Ember, x + i * 13 * j, y - 69 * f + j * 16, 73 - j * 10, 32, -1.57f, a);
                }
                if (boostId == 7)
                    Brush(BladeArc, px, py, 126, 110, t * 5 + i * 1.57f, a);
                if (boostId == 8)
                {
                    float d = 51 + 52 * (1 - f);
                    Brush(BurstStar, px + i * d, py, 85 * a, 83 * a, i * t, a);
                    Brush(Glint, x, py, 98 * a, 28, -0.77f, a);
                }
                if (boostId == 9)
                {
                    float r = 74 + 73 * f;
                    Tile(36, px, y - f * (i > 0 ? 65 : 25), r, 36, tint, a);
                    Brush(PulseRing, px, y - f * (i > 0 ? 65 : 25), r * 1.23f, 44, 0, a);
                }
                if (boostId == 10)
                    Brush(Slipstream, px + i * 65 * f, y, 120, 45, i > 0 ? 0 : Mathf.PI, a);
                if (boostId == 11)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        float u = x + i * 18 * Mathf.Sin(j * 2 + 6 * t);
                        float v = y + 16 * j - t * 90;
                        Tile(35, u, v, 37, 37, tint, a);
                        Rect(u - 7, v - 2, 14, 4, tint, a);
                        Rect(u - 2, v - 7, 4, 14, tint, a);
                        Brush(Glint, u, v, 16, 16, 0, a);
                    }
                }
            }
        }

        private void FieldArt()
        {
            for (int id = 12; id < life.Length; id++)
            {
                if (life[id] <= 0) continue;
                float x = fieldX[id], y = fieldY[id], radius = 95 + abilities[id] * 9;
                float age = (id == 16 ? 1.45f : 2.25f) - life[id];
                float fade = Mathf.Min(1, life[id] * 3.8f);
                float opening = EaseOut(Mathf.Min(1, age * 5.5f));
                float beat = Mathf.Clamp(tick[id] / (id == 16 ? 0.16f : 0.38f), 0, 1);
                float strength = fade * (0.5f + 0.5f * opening);
                if (id == 18)
                {
                    float cx = x - 55, cy = y - 28 + 4 * Mathf.Sin(age * 6);
                    Tile(35, cx, cy, 76 + 26 * beat, 76 + 26 * beat, 0x68ffc5, fade);
                    Tile(FirstSkillTile + 6, cx, cy, 47 + 8 * beat, 43 + 8 * beat, White, fade, 0.11f * Mathf.Sin(age * 12));
                    Tile(36, cx, cy, 28 + 36 * (1 - beat), 28 + 36 * (1 - beat), 0x80ffce, beat * fade);
                    continue;
                }
                float d = radius * (0.65f + 0.35f * opening);
                if (id == 13)
                {
                    Tile(35, x, y, d * 2.55f, d * 2.55f, 0x74df39, strength * 0.7f);
                    for (int i = 0; i < 7; i++)
                    {
                        float angle = i * 2.4f + age * 0.49f;
                        float rad = i == 0 ? 0 : d * 0.59f, size = d * (1.12f + 0.09f * Mathf.Sin(i * 5 + age * 6));
                        float cx = x + rad * Mathf.Cos(angle), cy = y + rad * Mathf.Sin(angle);
                        Brush(Fumes, cx, cy, size, size, 0.28f * Mathf.Sin(age * 3 + i), strength * (i == 0 ? 0.59f : 0.43f));
                        float p = (age + i * 0.63f) % 1;
                        Tile(36, cx + 12, cy - 59 * p, 9 + 9 * p, 9 + 9 * p, 0xc9ff68, (1 - p) * fade);
                    }
                    Tile(36, x, y, 2 * d, 2 * d, 0x8be047, fade * (0.19f + 0.17f * beat));
                }
                if (id == 15)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        float theta = age * 4.85f + j * 1.5708f;
                        float cx = x + d * 0.86f * Mathf.Cos(theta), cy = y + d * 0.86f * Mathf.Sin(theta);
                        SwordTrail(x, y, d * 0.86f, theta, 1.12f, 10, 0xce79ff, strength);
                        Brush(OrbitSword, cx, cy, 44, 52, theta + 1.77f, strength);
                        if (!save.simpleArt && !save.reduceFlash)
                            Tile(37, cx, cy, 21, 21, White, beat * fade);
                    }
                }
                if (id == 16)
                {
                    Brush(Singularity, x, y, 2 * d, 2 * d, -age * 3.6f, strength);
                    Brush(PulseRing, x, y, 2.5f * d, 2.5f * d, -age * 5, strength * 0.43f);
                    for (int k = 0; k < 10; k++)
                    {
                        float q = (age * 1.43f + k * 0.31f) % 1;
                        float theta = k * 2.4f - age * 4.8f + 1.7f * (1 - q);
                        float len = 41 + 173 * (1 - q);
                        Brush(Amethyst, x + len * Mathf.Cos(theta), y + len * Mathf.Sin(theta),
                            28 - 17 * q, 21, theta - 2.19f, strength * Mathf.Sin(q * Mathf.PI));
                    }
                }
                if (id == 23)
                {
                    // Keep the seal's range visible while the core and its four
                    // gold nodes rotate at different speeds between pulses.
                    float shine = save.reduceFlash ? 0.24f : beat;
                    Brush(Sigil, x, y, 1.14f * d, 1.14f * d, -age * 0.61f, strength * (0.44f + 0.24f * shine));
                    Tile(36, x, y, 2 * d, 2 * d, 0xb889ff, fade * 0.52f);
                    for (int i = 0; i < 4; i++)
                    {
                        float a = i * 1.5708f + age * 0.87f;
                        float xx = x + d * Mathf.Cos(a), yy = y + d * Mathf.Sin(a);
                        Line(xx, yy, x - d * Mathf.Sin(a), y + d * Mathf.Cos(a), 2, 0xf4b3ff, 0.58f * strength);
                        Medal(xx, yy, 15, 0x662992, strength);
                        Medal(xx, yy, 10, Gold, strength);
                        Medal(xx, yy, 5, 0xfa57e3, strength);
                        if (save.simpleArt) continue;
                        Tile(37, xx, yy, 19, 23 + 28 * shine, White, shine * fade);
                        Tile(37, x + d * 0.73f * Mathf.Cos(a), y + d * 0.73f * Mathf.Sin(a),
                            14, 17, Gold, strength * 0.83f, a);
                    }
                }
            }
        }
    }
}
