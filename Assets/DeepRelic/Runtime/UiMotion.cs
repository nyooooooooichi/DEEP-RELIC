using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Effects have their own clock. They never consume combat RNG or trigger rewards.
        private float lobbyScale = 0;
        private float routeAge = 1, routeSide = 1;
        private int shownPage = -1;
        public float uiAge = 0;
        private float uiSlide = 0, uiAlpha = 1;
        private float touchX = 0, touchY = 0, touchAge = 1;
        private float trail = 1, xpFill = 0, moneyPulse = 0, xpPulse = 0;
        private int lastGold = 0, lastXp = 0, lastLevel = 1;
        private int rewardIcon = 0, boostId = -1;
        private float rewardAge = 1, rewardY = 0;

        private float EaseOut(float t)
        {
            float q = 1 - Mathf.Clamp(t, 0, 1);
            return 1 - q * q * q;
        }

        private float Smooth(float t)
        {
            t = Mathf.Clamp(t, 0, 1);
            return t * t * (3 - 2 * t);
        }

        private void SyncPage()
        {
            if (shownPage == page) return;
            shownPage = page;
            uiAge = 0;
        }

        private void ResetMeters()
        {
            lastGold = runGold;
            lastXp = xp;
            lastLevel = level;
            xpFill = Mathf.Min(1, 1f * xp / needed);
            trail = hp / maximum;
            moneyPulse = xpPulse = 0;
            rewardAge = 1;
        }

        private void MotionStep(float dt)
        {
            SyncPage();
            uiAge += dt;
            routeAge = Mathf.Min(1, routeAge + dt);
            touchAge += dt;
            if (page != Field || maximum <= 0) return;
            rewardAge += dt;
            float life = hp / maximum;
            trail = Mathf.Max(life, trail - dt * 0.36f);
            if (lastGold != runGold) moneyPulse = 0.34f;
            if (lastLevel != level) xpFill = 0;
            if (lastXp != xp) xpPulse = 0.42f;
            lastGold = runGold;
            lastLevel = level;
            lastXp = xp;
            xpFill += (Mathf.Min(1, 1f * xp / needed) - xpFill) * Mathf.Min(1, dt * 14);
            moneyPulse = Mathf.Max(0, moneyPulse - dt);
            xpPulse = Mathf.Max(0, xpPulse - dt);
        }

        // All quads in a moving menu, including type, share the same translation as the hit areas.
        private void UiQuad(float sx, float sy, float sw, float sh, float cx, float cy, float w, float h,
            float angle, int rgb, float alpha)
        {
            if (liftScale > 0)
            {
                cx = liftX + (cx - px) * liftScale;
                cy = liftY + (cy - py) * liftScale;
                w *= liftScale;
                h *= liftScale;
            }
            else if (idleScale > 0)
            {
                cx = idleX + (cx - px) * idleScale;
                cy = idleY + (cy - py) * idleScale;
                w *= idleScale;
                h *= idleScale;
            }
            else if (lobbyScale > 0)
            {
                cx = (page == Gear ? 206 : 207) + (cx - px) * lobbyScale;
                cy = (page == Gear ? 280 : 406) + (cy - py - 24) * lobbyScale;
                w *= lobbyScale;
                h *= lobbyScale;
            }
            if (worldPass)
            {
                cx = ScreenX(cx);
                cy = ScreenY(cy);
                w *= zoom;
                h *= zoom;
                float ext = (Mathf.Abs(w) + Mathf.Abs(h)) * 0.55f;
                if (cx < -ext || cx > 432 + ext || cy < -ext || cy > 820 + ext) return;
            }
            ink.Quad(sx, sy, sw, sh, cx, cy + uiSlide, w, h, angle, rgb, alpha * uiAlpha);
        }

        private void FloatIn()
        {
            float t = 1 - Mathf.Pow(1 - Mathf.Clamp(uiAge / 0.42f, 0, 1), 2);
            uiAlpha = 0.18f + 0.82f * t;
            uiSlide = 14 * (1 - t);
        }

        private void EndFloat()
        {
            uiAlpha = 1;
            uiSlide = 0;
        }

        private void TouchLight()
        {
            if (touchAge >= 0.49f) return;
            float t = touchAge / 0.49f;
            float d = 16 + 57 * EaseOut(t);
            Tile(36, touchX, touchY, d, d, Gold, 0.52f * (1 - t));
            Tile(35, touchX, touchY, 90, 90, Aqua, 0.28f * (1 - t));
            for (int i = 0; i < 5; i++)
            {
                float a = 0.54f + i * 1.25664f + t * 0.28f;
                Tile(37, touchX + 0.6f * d * Mathf.Cos(a), touchY + 0.6f * d * Mathf.Sin(a),
                    8, 10, White, 1 - t, a);
            }
        }

        private void StarBurst(float x, float y, float age, int color)
        {
            if (age < 0 || age >= 1.12f) return;
            float t = age / 1.12f;
            for (int i = 0; i < 16; i++)
            {
                float angle = i * 0.3927f;
                float r = (58 + i * 31 % 94) * EaseOut(t);
                float s = 7 + i * 17 % 13;
                float dx = r * Mathf.Cos(angle), dy = r * Mathf.Sin(angle) + t * t * 25;
                Tile(37, x + dx, y + dy, s, s, color, Mathf.Sin(t * Mathf.PI), 2 * t + angle);
            }
        }

        // Reflected light follows the rim of the platform. Keep the shadow under the boots.
        private void Dais(float x, float y, float radius)
        {
            Tile(35, x, y - 24, radius * 2.7f, 120, 0x467fff, 0.45f);
            Tile(36, x, y - 4, radius * 2, radius * 0.46f, 0x52dcff, 0.63f);
            if (save.simpleArt) return;
            for (int i = 0; i < 8; i++)
            {
                float a = time * 0.46f + i * 0.7854f;
                float dx = Mathf.RoundToInt(Mathf.Cos(a) * radius * 0.5f) * 2;
                float dy = Mathf.RoundToInt(Mathf.Sin(a) * radius * 0.115f) * 2;
                float shine = 0.6f + 0.4f * Mathf.Cos(time * 3 + i);
                Medal(x + dx, y - 4 + dy, i % 2 == 0 ? 6 : 4, i % 2 == 0 ? Gold : White, shine);
                if (i % 2 == 0)
                    Tile(35, x + dx, y - 4 + dy, 33, 19, Aqua, shine);
            }
        }

        private float TabRise()
        {
            if (save.simpleArt) return 1;
            float t = Mathf.Clamp(uiAge / 0.46f, 0, 1);
            return EaseOut(t) + 0.10f * Mathf.Sin(Mathf.PI * t);
        }

        private void TabShine(int tab, float x, float y)
        {
            if (save.simpleArt || save.reduceFlash) return;
            float t = (time * 0.34f + tab * 0.2f) % 1;
            if (t > 0.27f) return;
            float gleam = Mathf.Sin(t * Mathf.PI / 0.27f);
            float sx = x + 15 - t * 18;
            Tile(35, sx, y - 13, 39, 36, Gold, gleam * 0.45f);
            Tile(37, sx, y - 12 - t * 28, 17, 17, White, gleam, t * 3);
        }

        private void EquipEffect()
        {
            if (rewardAge >= 0.85f) return;
            float t = Smooth(rewardAge / 0.4f);
            if (t < 1)
            {
                float x = 78 + (ScreenX(px) - 78) * t + 136 * t * (1 - t);
                float y = rewardY + (ScreenY(py) - rewardY) * t - 195 * t * (1 - t);
                float size = 84 - 65 * t;
                Tile(35, x, y, 1.8f * size, 1.8f * size, boostId >= 0 ? BoostColor() : Gold, 0.79f);
                Tile(rewardIcon, x, y, size, size, 0xffffff, 1 - t * t, 0.13f * Mathf.Sin(t * Mathf.PI));
            }
            if (boostId >= 0 || save.simpleArt || save.reduceFlash) return;
            float p = Mathf.Clamp((rewardAge - 0.34f) / 0.51f, 0, 1);
            if (p <= 0) return;
            float ring = 48 + EaseOut(p) * 101;
            Tile(36, ScreenX(px), ScreenY(py), ring, ring, Gold, (1 - p) * 0.62f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4 + p;
                Tile(37, ScreenX(px) + ring * 0.41f * Mathf.Cos(a), ScreenY(py) + ring * 0.41f * Mathf.Sin(a),
                    16, 22, i % 2 == 0 ? Gold : Aqua, Mathf.Sin(p * Mathf.PI), a);
            }
        }

        // Currency and ore trails are decorative. Crystals are handled by Collect.
        private void LootTrail(float x, float y, bool experience)
        {
            Fx(4, ScreenX(x), ScreenY(y), 0, 0, 18, Gold, 0.55f);
            if (experience) Fx(5, ScreenX(x), ScreenY(y), 0, 0, 8, Aqua, 0.45f);
        }

        private void DrawLoot(Effect f)
        {
            bool coin = f.type == 4;
            float t = Mathf.Clamp(1 - f.left / f.duration, 0, 1);
            float goalX = coin ? 288 : 87 + 271 * Mathf.Clamp(xpFill, 0, 1);
            float goalY = coin ? 28 : 52;
            float a = Mathf.Min(1, t * 14);
            for (int j = 2; j >= 0; j--)
            {
                float p = Mathf.Max(0, t - 0.035f * j);
                float arc = 4 * p * (1 - p);
                float x = f.x + (goalX - f.x) * Smooth(p) + arc * (coin ? 37 : -37);
                float y = f.y + (goalY - f.y) * p * p - 78 * arc;
                if (j != 0) { Medal(x, y, 6 - j, f.color, a * 0.45f); continue; }
                Tile(35, x, y, 48, 48, f.color, a * 0.66f);
                if (coin) Tile(22, x, y, f.size * (0.65f + 0.35f * Mathf.Cos(12 * t)), f.size, White, a);
                else Tile(37, x, y, f.size * 2, f.size * 2, White, a, t);
            }
        }

        // Compact world-space overlay. HP has a short damage trail; the weapon
        // bar refills from the actual shot's interval.
        private void HeroMeters()
        {
            if (maximum <= 0) return;
            float x = ScreenX(px) - 23;
            float y = ScreenY(py) - 51 * zoom;
            if (save.shake)
            {
                x += zoom * quake * Mathf.Cos(boardTime * 103);
                y += zoom * quake * Mathf.Sin(boardTime * 147) * 0.73f;
            }
            float life = Mathf.Clamp(hp / maximum, 0, 1);
            Rect(x, y, 46, 7, 0x07121c, 0.97f);
            Rect(x + 1, y + 1, 44 * Mathf.Clamp(Mathf.Max(life, trail), 0, 1), 5, 0xf7b264);
            Rect(x + 1, y + 1, 44 * life, 5, life > 0.25f ? 0x38df91 : 0xff535b);
            if (life > 0.04f) Rect(x + 1, y + 1, 44 * life, 1, White, 0.34f);

            // The mining-only mode has no automatic weapon attacks.
            if (cave != 3)
            {
                float ready = reloadDuration > 0 ? Mathf.Clamp(1 - reload / reloadDuration, 0, 1) : 1;
                Rect(x, y + 9, 46, 4.5f, 0x07121c, 0.97f);
                Rect(x + 1, y + 10, 44 * ready, 2.5f, 0xffd065);
            }
        }

        private void ExperienceMeter()
        {
            Meter(85, 47, 275, 10, xpFill, 0x5aaeff);
            if (xpPulse > 0)
            {
                float x = 87 + 271 * Mathf.Clamp(xpFill, 0, 1);
                Tile(35, x, 52, 39, 30, Aqua, xpPulse * 2);
                Tile(37, x, 52, 16, 16, White, xpPulse * 2);
            }
        }
    }
}
