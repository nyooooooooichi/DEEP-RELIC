using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private float relicRest = 0, echoDelay = 0, relicPower = 0, relicGuardTime = 0;
        private bool relicGuard = false, relicNova = false;
        private float relicTrail = 0, impactX = 0, impactY = 0, impactRadius = 0;
        private float pulseRest = 0, pulseWarn = 0, pulseX = 0, pulseY = 0, pulseAngle = 0;
        private int pulseIndex = 0;
        private bool crossfire = false;
        private int[] arcVictims = new int[12];

        private void ResetRelic()
        {
            relicGuard = relicNova = false;
            relicRest = 0.55f;
            echoDelay = relicGuardTime = relicTrail = pulseWarn = 0;
            relicPower = 45;
            pulseRest = 3.8f;
            crossfire = false;
            pulseIndex = 0;
        }

        private bool Rune(int k)
        {
            return (runeMask & (1 << k)) != 0;
        }

        private void RelicHit(int i, float damage)
        {
            Enemy e = enemies[i];
            if (e.hp <= 0 || Sheltered(e)) return;
            if (Rune(2))
            {
                if (e.boss) damage *= 1.3f;
                else e.chill = Mathf.Max(e.chill, 0.87f);
            }
            if (Rune(3))
            {
                if (e.burn > 0) damage *= 2;
                e.burn = 3.5f;
            }
            Hit(i, damage, save.relicTool == 0 ? 136 : 32);
        }

        private int RelicTarget(float x, float y, float range, int avoid)
        {
            int victim = -1;
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0 || Sheltered(e)) continue;
                float d = Dist(x, y, e.x, e.y);
                if (d > range) continue;
                bool seen = false;
                for (int k = 0; k < avoid; k++) if (arcVictims[k] == i) seen = true;
                if (seen) continue;
                if (e.boss) return i;
                range = d;
                victim = i;
            }
            return victim;
        }

        // Each pulse takes one health sample, even if it hits an entire horde.
        private bool CastRelic(bool special, bool echo)
        {
            int tool = save.relicTool;
            float scale = (Rune(1) ? 1.4f : 1) * (seals == 3 ? 1.28f : 1);
            float r = (tool == 0 ? 156 : 118) * scale * (special ? 1.72f : 1);
            int targetId = RelicTarget(px, py, tool == 0 ? r + 13 : 460, 0);
            if (targetId < 0) return false;
            int previous = sourceId;
            sourceId = RelicDamage;
            int before = dealt[RelicDamage], tint = toolColors[tool];
            float power = Attack() * (1 + save.relicRanks[tool] * 0.08f) * (tool == 0 ? 1.7f : tool == 1 ? 2.25f : 3.1f);
            power *= (Rune(1) ? 1.4f : 1) * (seals == 3 ? 1.48f : 1) * (special ? 4.8f : echo ? 0.65f : 1);
            float x = px, y = py;
            if (tool == 1)
            {
                int count = special ? 12 : seals == 3 ? 8 : 5;
                for (int n = 0; n < count && targetId >= 0; n++)
                {
                    Enemy e = enemies[targetId];
                    Fx(3, x, y, e.x, e.y, special ? 8 : 5, tint, 0.24f);
                    x = e.x; y = e.y;
                    arcVictims[n] = targetId;
                    RelicHit(targetId, power);
                    targetId = RelicTarget(x, y, 195 * scale, n + 1);
                }
                r = special ? 94 : 38;
            }
            else
            {
                if (tool == 2)
                {
                    x = enemies[targetId].x; y = enemies[targetId].y;
                    Fx(3, px, py - 24, x, y, special ? 7 : 4, tint, 0.18f);
                }
                for (int j = 0; j < enemies.Length; j++)
                {
                    Enemy e = enemies[j];
                    if (e.hp > 0 && Dist(x, y, e.x, e.y) <= r + e.radius) RelicHit(j, power);
                }
                Fx(tool == 2 ? Impact : Blades, x, y, 0, 0, r, tint, 0.43f);
            }
            sourceId = previous;
            if (Rune(4) && dealt[RelicDamage] > before) hp = Mathf.Min(maximum, hp + maximum * 0.03f);
            if (!echo && !special && Rune(0)) echoDelay = 0.29f;
            if (!echo) Sound(special ? 61 : tool == 1 ? 23 : 30);
            relicTrail = 0.42f;
            relicNova = special;
            impactX = x; impactY = y; impactRadius = r;
            if (special)
            {
                safe = Mathf.Max(0.6f, safe);
                Fx(Sunburst, x, y, 0, 0, r, tint, 0.47f);
                Burst(x, y, tint, 24);
            }
            return true;
        }

        private void Unleash()
        {
            if (relicPower < 100 || bossDead || hp <= 0) return;
            if (activeArt >= 0) return;
            bool duel = bossOut;
            if (CastRelic(true, false))
            {
                relicPower = 0;
                if (seals == 3) StartArt(duel);
            }
            else Tell("敵に近づいてから発動しよう");
        }

        private void RelicStep(float dt)
        {
            relicTrail = Mathf.Max(0, relicTrail - dt);
            if (bossDead) return;
            ArtStep(dt);
            if (bossDead) return;
            relicPower = Mathf.Min(100, relicPower + 6 * dt);
            if (Rune(5) && !relicGuard)
            {
                relicGuardTime -= dt;
                if (relicGuardTime <= 0) relicGuard = true;
            }
            relicRest -= dt;
            if (echoDelay > 0)
            {
                echoDelay -= dt;
                if (echoDelay <= 0) CastRelic(false, true);
            }
            if (relicRest > 0) return;
            if (CastRelic(false, false)) relicRest = save.relicTool == 0 ? 1.36f : save.relicTool == 1 ? 1.82f : 2.17f;
            else relicRest = 0.12f;
        }

        // Render and collision share the same origin, angle, length and width.
        private int PulseLines()
        {
            return region + 1;
        }

        private float PulseAxis(int i)
        {
            return pulseAngle + i * Mathf.PI / PulseLines();
        }

        private bool InPulse(float x, float y)
        {
            float dx = x - pulseX, dy = y - pulseY;
            for (int i = 0; i < PulseLines(); i++)
            {
                float a = PulseAxis(i), cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                if (Mathf.Abs(dx * sn - dy * cs) <= 25 && Mathf.Abs(dx * cs + dy * sn) <= 345) return true;
            }
            return false;
        }

        private void WardenPulse(float dt)
        {
            if (pulseWarn > 0)
            {
                pulseWarn = Mathf.Max(0, pulseWarn - dt);
                if (pulseWarn > 0) return;
                for (int i = 0; i < PulseLines(); i++)
                {
                    float a = PulseAxis(i);
                    float dx = 345 * Mathf.Cos(a), dy = 345 * Mathf.Sin(a);
                    Fx(3, pulseX - dx, pulseY - dy, pulseX + dx, pulseY + dy, 9, Coral, 0.25f);
                }
                if (InPulse(px, py)) Hurt(72 + 18 * region);
                // A second, rotated sweep has its own warning and a fixed origin.
                if (crossfire)
                {
                    crossfire = false;
                    pulseAngle += Mathf.PI / (PulseLines() * 2);
                    pulseWarn = 1.28f;
                }
                Sound(30);
                return;
            }
            pulseRest -= dt;
            if (pulseRest > 0) return;
            pulseRest = seals == 3 ? 3.2f : 4.5f;
            pulseX = px; pulseY = py;
            pulseAngle = 0.62f * pulseIndex++;
            crossfire = region > 0 && seals == 3 && (region == 2 || pulseIndex % 2 == 0);
            pulseWarn = 1.28f;
            Sound(36);
        }
    }
}
