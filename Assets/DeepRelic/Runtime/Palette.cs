using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public interface IRelicInk
    {
        // Restrict the unrotated inventory quads to a vertical band. (0, 0) removes it.
        void ClipY(float top, float bottom);
        void Quad(float sx, float sy, float sw, float sh, float cx, float cy, float w, float h,
            float angle, int rgb, float opacity);
    }

    // All drawing and hit areas use the same 432 by 820 safe playfield.
    public sealed partial class Expedition
    {
        // SkillIcons.png is a strip beneath the sprite sheet and the extra glyphs.
        public const int SkillTop = 2192, SkillCell = 160, SkillCount = 12;
        private const int FirstSkillTile = 60;
        // Treasury.png occupies the last 270 pixels of the 4094px combined atlas.
        public const int TrayTop = 3824, TrayCell = 90, OreLeft = 1536, OreCell = 112;
        private const int OreArt = 156;
        private const int RingArt = 108, GemArt = 120, MagnetArt = 123,
            Chevron = 124, NavArrow = 125, UpgradeArt = 126, MergeArt = 127,
            DirectionArt = 128, CloseArt = 129, CheckArt = 130, LockArt = 131,
            KeyArt = 132, ChestArt = 133, OpenArt = 134, AnvilArt = 135,
            PackArt = 617, CushionArt = 628, OreBag = 138, TomeArt = 30,
            SupportArt = 140, ShopArt = 146, PotionArt = 619, BladeArt = 148,
            TwinArt = 152, GoldGem = 153, EnergyArt = 154, BookArt = 155;
        // Over art: white for actions and counts, lilac for shortcuts, lavender for secondary tabs.
        private const int Paper = 0xffffff, Lilac = 0xd3a3ff, Lavender = 0xd0c5f6;
        private const int White = 0xfff9eb, Gold = 0xffda82, Mist = 0xb5cee3, Aqua = 0x5cfae3,
            Navy = 0x071529, Rim = 0x385573, Dark = 0x030b1b, Coral = 0xff8c7f;
        private int[] swatch = new int[] { 0xc7d6e5, 0x57eca1, 0x60baff, 0xce94ff, 0xffdb54, 0xffa845, 0xff7944, 0xff5362 };
        private int[] elements = new int[] { 0xff9955, 0x87ccff, 0xffeb76, 0xd09afa, 0x76f4c1, 0xff755d };
        // Separate the inventory silhouettes from the rotated sprites in the character rig.
        private const int GearBlade = 680, GearPick = 687;
        private const int VeinTile = 700;
        private int[] icons = new int[] { 680, 681, 682, 16, 17, 18, 19, 20, 683, 684, 685, 686 };
        private int[] badges = new int[] { 17, AnvilArt, 0, 9, ShopArt };
        private string[] bottom = new string[] { "装備", "鍛冶", "ホーム", "挑戦", "ショップ" };
        private string[] bgNames = new string[] { "", "蒼晶洞窟", "守護者の宝窟", "静寂の鉱床" };
        private string[] stats = new string[] { "最深到達階", "討伐数", "最大連続撃破", "採掘数", "所持ゴールド", "強化本" };
        private string[] style = new string[] { "近距離・範囲斬り", "遠距離・貫通矢", "中距離・5発散弾" };
        private string[] submode = new string[] { "", "敵のいない鉱床で7か所を採掘。制限5分", "6体の守護者と連続で戦う", "倒れずに武器を試せる。報酬なし", "敵の強さが1.6倍。カギの報酬も倍" };
        private string[] bonusTitle = new string[] { "全回復", "ゴールド +50", "強化本 +2" };
        public IRelicInk ink;
        public float offsetX = 0, offsetY = 0;
        public int hitCount = 0, layoutPage = -1;
        public float[] hotX = new float[50], hotY = new float[50], hotW = new float[50], hotH = new float[50];
        public int[] actions = new int[50];
        public int contact = -1;
        public float pressTime = 0, mergeTime = 0;

        public bool IsBoard()
        {
            return page == Field || page == Choice || page == Pause || page == Retreat || page == Result;
        }

        private void Tile(int id, float x, float y, float w, float h, int color = 0xffffff,
            float a = 1, float angle = 0)
        {
            if (a <= 0 || w == 0 || h == 0) return;
            if (save.reduceFlash && (id == 35 || id == 37)) a *= 0.27f;
            // The shrine gallery sits below the supplemental font, above the camp.
            if (id >= 803 && id < 806)
                UiQuad(2049.5f + (id - 803) * 162, 2998.5f, 159, 175, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= 795 && id < 803)
                UiQuad(2049.5f + (id - 795) * 64, 2933.5f, 61, 61, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= 792 && id < 795)
                UiQuad(2049.5f + (id - 792) * 170, 3434.5f, 167, 63, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= 760 && id < 792)
                UiQuad(2049.5f + (id - 760) % 8 * 64, 3177.5f + Mathf.FloorToInt((id - 760) / 8f) * 64, 61, 61, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= 720 && id < 760)
                UiQuad(1.5f + (id - 720) * 51, 2102.5f, 49, 71, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= VeinTile && id < VeinTile + 20)
                UiQuad(1.5f + (id - VeinTile) * 52, 2049.5f, 49, 49, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= GearBlade && id <= GearPick)
                UiQuad(2 + (id - GearBlade) * 124, 935, 122, 122, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= 670 && id <= 674)
                UiQuad(194.5f + (id - 670) * 160, 773.5f, 159, 159, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= 600)
            {
                // Point-sampled town, facilities, shop scenes, props, dust and creature cels.
                int sx = 0, sy = 0, tw = 216, th = 96;
                if (id >= 640)
                {
                    sx = (id - 640) % 5 * 40;
                    sy = 352 + Mathf.FloorToInt((id - 640) / 5f) * 40;
                    tw = th = 40;
                }
                else if (id >= 616)
                {
                    sx = 224 + (id - 616) % 4 * 64;
                    sy = 192 + Mathf.FloorToInt((id - 616) / 4f) * 64;
                    tw = th = 64;
                }
                else if (id >= 613)
                {
                    sx = 224;
                    sy = (id - 613) * 64;
                    tw = 256;
                    th = 64;
                }
                else if (id > 600)
                {
                    sx = (id - 601) % 3 * 64;
                    sy = 96 + Mathf.FloorToInt((id - 601) / 3f) * 64;
                    tw = th = 64;
                }
                UiQuad(2048.5f + sx, 3500.5f + sy, tw - 1, th - 1, x + offsetX, y + offsetY, w, h, angle, color, a);
            }
            else if (id >= 176)
                UiQuad(2049 + (id - 176) % 4 * 128, 1 + Mathf.FloorToInt((id - 176) / 4f) * 128, 126, 126, x + offsetX, y + offsetY, w, h, angle, 0xffffff, a);
            else if (id < 32)
                UiQuad(id % 8 * 192 + 1, Mathf.FloorToInt(id / 8f) * 192 + 1, 190, 190, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id <= 39)
                UiQuad(1542 + (id - 32) % 4 * 128, id < 36 ? 6 : 134, 116, 116, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= OreArt)
            {
                int slot = id - OreArt;
                UiQuad(OreLeft + slot % 4 * OreCell + 1, ArtTop + Mathf.FloorToInt(slot / 4f) * OreCell + 1, OreCell - 2, OreCell - 2, x + offsetX, y + offsetY, w, h, angle, 0xffffff, a);
            }
            else if (id >= RingArt)
            {
                int cell = id - RingArt;
                UiQuad(cell % 16 * TrayCell + 1, TrayTop + Mathf.FloorToInt(cell / 16f) * TrayCell + 1,
                    TrayCell - 2, TrayCell - 2, x + offsetX, y + offsetY, w, h, angle, 0xffffff, a);
            }
            else if (id >= 72)
            {
                int sprite = id - 72;
                UiQuad(sprite % 9 * GuardianCell + 1, GuardianTop + Mathf.FloorToInt(sprite / 9f) * GuardianCell + 1,
                    GuardianCell - 2, GuardianCell - 2, x + offsetX, y + offsetY, w, h, angle, 0xffffff, a);
            }
            else if (id >= FirstSkillTile)
            {
                // Painted skills keep their own colors, including in the pickup animation.
                UiQuad((id - FirstSkillTile) * SkillCell + 1, SkillTop + 1, SkillCell - 2, SkillCell - 2,
                    x + offsetX, y + offsetY, w, h, angle, 0xffffff, a);
            }
            else if (id >= 52)
                UiQuad((id - 52) * 240 + 1, 1809, 238, 238, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id >= 44)
                UiQuad(1017 + (id - 44) * 128, 784, 126, 126, x + offsetX, y + offsetY, w, h, angle, color, a);
            else if (id == 43)
                UiQuad(2.5f, 773.5f, 191, 105, x + offsetX, y + offsetY, w, h, angle, color, a);
            else UiQuad(1536, 260 + 157 * (id - 40), 512, 142, x + offsetX, y + offsetY, w, h, angle, color, a);
        }

        private void Rect(float x, float y, float w, float h, int color, float a = 1)
        {
            Tile(32, x + w * 0.5f, y + h * 0.5f, w, h, color, a);
        }

        private void Line(float x, float y, float ex, float ey, float weight, int c, float a = 1)
        {
            Tile(32, (x + ex) * 0.5f, (y + ey) * 0.5f, Dist(x, y, ex, ey), weight, c, a, Mathf.Atan2(ey - y, ex - x));
        }

        private void Medal(float x, float y, float r, int c, float a = 1)
        {
            Tile(32, x, y, r, r, c, a, 0.7854f);
        }

        private void Rounded(float x, float y, float w, float h, float r, int c, float a = 1)
        {
            if (w <= 0 || h <= 0 || a <= 0) return;
            r = Mathf.Min(r, Mathf.Min(h, w) * 0.5f);
            if (r < 1) { Rect(x, y, w, h, c, a); return; }
            for (int iy = 0; iy < 3; iy++)
            {
                float sy = iy == 0 ? 132 : iy == 1 ? 157 : 228;
                float dy = iy == 0 ? y : iy == 1 ? y + r : y + h - r;
                float dh = iy == 1 ? h - 2 * r : r;
                for (int ix = 0; ix < 3; ix++)
                {
                    float sx = ix == 0 ? 1796 : ix == 1 ? 1821 : 1892;
                    float dx = ix == 0 ? x : ix == 1 ? x + r : x + w - r;
                    float dw = ix == 1 ? w - 2 * r : r;
                    if (dw > 0 && dh > 0) UiQuad(sx, sy, ix == 1 ? 70 : 24, iy == 1 ? 70 : 24,
                        dx + dw / 2 + offsetX, dy + dh / 2 + offsetY, dw, dh, 0, c, a);
                }
            }
        }

        private void Panel(float x, float y, float w, float h, int border = 0x476481, int fill = 0x0a1b31, float r = 13)
        {
            Rounded(x, y + 4, w, h, r, Dark, 0.77f);
            Rounded(x, y, w, h, r, border);
            Rounded(x + 1.25f, y + 1.25f, w - 2.5f, h - 2.5f, r - 1, fill);
        }

        private void Label(string s, float x, float y, float size, int color = 0xfff9eb,
            int align = 0, float limit = 422, float opacity = 1)
        {
            if (opacity <= 0 || s.Length == 0) return;
            s = TextCatalog.Translate(s, save.language);
            if (save.largeText && size < 22) size *= 1.14f;
            float width = 0;
            for (int i = 0; i < s.Length; i++)
            {
                int ix = Glyphs.Characters.IndexOf(s[i]);
                width += ix < 0 ? 1 : Glyphs.Advance[ix] * 0.01f;
            }
            size = Mathf.Min(size, limit / Mathf.Max(0.01f, width));
            if (align == 0) x -= width * size * 0.5f;
            if (align == 1) x -= width * size;
            for (int i = 0; i < s.Length; i++)
            {
                int ix = Glyphs.Characters.IndexOf(s[i]);
                if (ix < 0)
                {
                    int supplement = TextCatalog.Glyph(s[i]);
                    if (supplement >= 0)
                    {
                        float cell = TextCatalog.Cell;
                        UiQuad(2048.5f + supplement % TextCatalog.Columns * cell,
                            StarHeight + 0.5f + (supplement / TextCatalog.Columns) * cell, cell - 1, cell - 1,
                            x + offsetX + size / 2, y + offsetY, size * (cell - 1) / TextCatalog.Em,
                            size * (cell - 1) / TextCatalog.Em, 0, color, opacity);
                    }
                    x += size;
                    continue;
                }
                float adv = Glyphs.Advance[ix] * 0.01f * size;
                float side = size * (Glyphs.Cell - 1) / Glyphs.Em;
                if (ix != 0) UiQuad(ix % Glyphs.Columns * Glyphs.Cell + 0.5f, Glyphs.Top + 0.5f + ix / Glyphs.Columns * Glyphs.Cell,
                    Glyphs.Cell - 1, Glyphs.Cell - 1, x + offsetX + adv / 2, y + offsetY, side, side, 0, color, opacity);
                x += adv;
            }
        }

        private void GlowText(string s, float x, float y, float size, int color, float opacity = 1)
        {
            Label(s, x + 1, y + 2, size, Dark, 0, 408, opacity);
            Label(s, x, y, size, color, 0, 408, opacity);
        }

        private void Meter(float x, float y, float w, float h, float pct, int c)
        {
            Rounded(x, y, w, h, h / 2, 0x020b19);
            float len = (w - 4) * Mathf.Clamp(pct, 0, 1);
            Rounded(x + 2, y + 2, len, h - 4, (h - 4) / 2, c);
            if (len > 3) Rect(x + 3, y + 2, len - 2, 1, White, 0.45f);
        }

        private void Zone(int action, float x, float y, float w, float h)
        {
            int i = hitCount++;
            hotX[i] = x;
            hotY[i] = y + uiSlide;
            hotW[i] = w;
            hotH[i] = Mathf.Min(h, 820 + menuPad - hotY[i]);
            actions[i] = action;
        }

        private void Button(int action, string text, float x, float y, float w, float h, int theme = 0, float size = 18)
        {
            bool held = contact == action;
            float push = held ? (menuAction >= 0 ? 0.45f + 0.55f * Smooth(touchAge / 0.12f) : Smooth(pressTime / ReleaseTime)) : 0;
            float cy = y + h / 2 + 2 * push;
            float k = 1 - 0.052f * push;
            if (action == StartRun || action == Continue || action == AdvanceStory)
            {
                float pulse = (1 + Mathf.Sin(2.1f * time)) * 0.5f;
                Tile(35, x + w / 2, cy, w * 1.45f, h * 1.72f, theme == 0 ? Gold : Aqua, 0.22f + pulse * 0.22f);
                k += 0.014f * pulse;
            }
            Tile(theme + 40, x + w / 2, cy, w * k, h * k, held ? 0xcfdfed : 0xffffff);
            if (theme == 2) Relief(text, x + w / 2, cy - 1, size * k, 0xf1ecff, w * 0.83f);
            else Pop(text, x + w / 2, cy - 1, size * k, Paper, w * 0.83f, Mathf.Min(1.65f, size * 0.082f));
            if (theme == 0 && w > 210)
            {
                float glint = (time * 0.21f) % 1;
                if (glint < 0.32f)
                    Tile(37, x + w * (0.13f + 2.32f * glint), cy - h * 0.34f, 29, 23, White,
                        Mathf.Sin(glint * 9.8175f), glint * 2);
            }
            Zone(action, x, y, w, h);
        }

        // Both clients use the same bevel, shadow, glyph and 62-unit touch area.
        // Keep the key independent of other controls with the same destination.
        private void NavKey(bool close, float x, float y)
        {
            int action = close ? NavClose : NavBack;
            float push = PressDepth(action);
            float cy = y - 2 + 3 * push;
            int rim = close ? 0xffb1a2 : 0x93e9ff;
            int dark = close ? 0x7c1e44 : 0x18266b;
            int face = close ? 0xd83655 : 0x305dca;
            int light = close ? 0xf85b61 : 0x4285ee;
            Rounded(x - 24, y - 24, 48, 49, 9, 0x090d29);
            Rounded(x - 22, cy - 20, 44, 45 - 3 * push, 8, rim);
            Rounded(x - 20, cy - 18, 40, 41 - 3 * push, 6, dark);
            Rounded(x - 20, cy - 18, 40, 36, 6, face);
            Rounded(x - 19, cy - 17, 38, 17, 5, light);
            Rect(x - 14, cy - 16, 28, 2, rim, 0.78f);
            for (int layer = 0; layer < 2; layer++)
            {
                int tint = layer == 0 ? dark : White;
                float yy = cy + (layer == 0 ? 2 : 0);
                if (close)
                {
                    for (int d = -3; d <= 3; d++)
                    {
                        Rect(x - 3 + d * 3, yy - 3 + d * 3, 6, 6, tint);
                        if (d != 0) Rect(x - 3 - d * 3, yy - 3 + d * 3, 6, 6, tint);
                    }
                }
                else
                {
                    Rect(x - 12, yy - 3, 25, 6, tint);
                    for (int d = 1; d <= 3; d++)
                    {
                        Rect(x - 13 + d * 3, yy - 3 - d * 3, 7, 6, tint);
                        Rect(x - 13 + d * 3, yy - 3 + d * 3, 7, 6, tint);
                    }
                }
            }
            Zone(action, x - 31, y - 31, 62, 62);
        }

        private void Arrow(int action, float x, float y, int dir, bool enabled)
        {
            float size = (page == Home ? 52 : 41) - 3 * PressDepth(action);
            Tile(NavArrow, x, y, dir * size, size, White, enabled ? 1 : 0.32f);
            if (enabled && page == Home) Zone(action, x - 34, y - 34, 68, 68);
            else if (enabled) Zone(action, x - 23, y - 23, 46, 46);
        }

        private string Timer(float sec)
        {
            int seconds = Mathf.Max(0, Mathf.CeilToInt(sec));
            return "" + Mathf.FloorToInt(seconds / 60f) + ":" + (seconds % 60 < 10 ? "0" : "") + seconds % 60;
        }
    }
}
