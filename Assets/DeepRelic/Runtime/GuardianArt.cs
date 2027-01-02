using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Two forms and one signature effect per guardian. Coordinates are shared by both renderers.
        public const int GuardianTop = 2928, GuardianCell = 224;
        private int[] guardianColor = new int[] { 0x68eaff, 0xc778ff, 0xffcd45, 0xaddeff, 0xabf845,
            0xea56ff, 0x52bcff, 0xff7822, 0xff7acf, 0xffda46, 0x9e91ff, 0xff615b };
        private string[] guardianHint = new string[] {
            "水晶の列から横へ移動", "闇の中で光る弾を回避", "突進を金の鉱脈に誘導",
            "氷の上は滑る　早めに旋回", "根の囲いから抜け出す", "三つの頭から弾と隕石",
            "蒼炎の道を横切らない", "倒した敵が炎をまとい復活", "分身の弾を回避　本体を自動攻撃",
            "足跡に落雷　引き返さない", "引力に逆らい星から離れる", "地中から急襲　赤い円を回避" };
        private string[] guardianMove = new string[] {
            "晶石の槍", "暗黒領域", "黄金突進", "凍結地帯", "根の牢獄", "三重の息吹",
            "蒼炎突進", "灰燼の復活", "幻影分身", "追跡落雷", "星の引力", "地中急襲" };
        private int fallenArt = 0;
        private float fallenX = 0, fallenY = 0;

        private void GuardianBody(Enemy e, float y, float size)
        {
            if (mode == RelicHunt) { WardenBody(e, y, size); return; }
            int k = e.pattern, tint = guardianColor[k];
            float pulse = 0.5f + 0.5f * Mathf.Sin(boardTime * 8);
            float warning = e.wind > 0 ? Mathf.Clamp(1 - e.wind / (0.99f - 0.085f * attackRank), 0, 1) : 0;
            if (k == Burrow && e.wind > 0)
            {
                Tile(107, e.x, e.y, size * (1 - warning), size * (0.73f - 0.72f * warning), White, 1 - warning);
                return;
            }
            float appear = e.arrival > 0 ? EaseOut((1.42f - e.arrival) / 0.46f) : 1;
            float glow = 0.56f + 0.18f * pulse;
            float hit = Mathf.Clamp(e.flash / 0.115f, 0, 1);
            size *= 0.94f + (e.stage > 0 ? 0.11f : 0);
            float radius = size * (1.37f + 0.18f * pulse);
            float baseY = e.y + size * 0.28f;
            Tile(34, e.x, baseY, size * 0.81f, size * 0.27f, Dark, 0.65f);
            if (e.arrival > 0)
            {
                Tile(107, e.x, baseY, 181 * appear, 75 * appear, White, Mathf.Min(1, e.arrival * 2));
                Brush(Rubble, e.x, baseY - 35 * appear, 200 * appear, 125, 0, 1 - appear);
            }
            Tile(35, e.x, y, radius, radius, tint, glow);
            if (e.stage == 2)
            {
                for (int i = 0; i < 6; i++)
                {
                    float a = i * 1.0472f + boardTime * 1.82f;
                    Brush(Ember, e.x + 57 * Mathf.Cos(a), y + 51 * Mathf.Sin(a), 52, 32, a - 1.38f, glow);
                }
            }
            if (dashTime > 0)
            {
                for (int i = 2; i > 0; i--)
                    Tile(MonsterArt(e), e.x - dashX * i * 0.046f, y - dashY * i * 0.046f, size, size, White, 0.22f / i);
            }
            if (e.wind > 0)
                Tile(36, e.x, baseY, size * 1.05f, size * 0.39f, Coral, 0.89f);
            float tiltNow = stagger > 0 ? 0.21f : hit * 0.072f - 0.1f * warning;
            float lift = k == Mirage || k == Eclipse || k == Gravity ? 6 + 4 * pulse : 0;
            Tile(MonsterArt(e), e.x, y + (1 - appear) * 49 - lift, size, size, White, appear, tiltNow);
            if (hit > 0) Brush(Glint, e.x + 21, y + 12, 62 * hit, 42 * hit, 0.43f, hit * 0.79f);
            if (stagger > 0)
            {
                for (int j = 0; j < 3; j++)
                {
                    float a = boardTime * 5 + j * 2.0944f;
                    Tile(37, e.x + 35 * Mathf.Cos(a), y - 66 + 10 * Mathf.Sin(a), 28, 28, Sun, 1, a);
                }
                Meter(e.x - 43, y - 85, 86, 7, stagger / 3, Gold);
            }
            else if (e.wind > 0)
            {
                Tile(35, e.x, y - 35, 67 + 58 * warning, 67, tint);
                Tile(37, e.x, y - 35, 39, 48, White, 1, -warning * 3);
            }
        }

        private void GuardianWarning(Enemy e)
        {
            int k = e.pattern;
            if (k != Scarab && k != Cinder && k != Eclipse && k != Hydra && k != Mirage) return;
            float a = Mathf.Atan2(e.aimY - e.y, e.aimX - e.x);
            bool rush = k == Scarab || k == Cinder;
            float length = rush ? 0.49f * ((k == Scarab ? 610 : 527) + attackRank * 55) : 280;
            float endX = e.x + length * Mathf.Cos(a), endY = e.y + length * Mathf.Sin(a);
            Line(e.x, e.y, endX, endY, rush ? 91 : 8, 0xfe2945, 0.26f);
            Line(e.x, e.y, endX, endY, 2.5f, Coral, 0.87f);
            if (rush)
            {
                for (int i = 0; i < 4; i++)
                {
                    float d = (0.22f + 0.19f * (i + 1 - e.wind)) * length;
                    float x = e.x + d * Mathf.Cos(a), y = e.y + d * Mathf.Sin(a);
                    Tile(Chevron, x, y, 24, 24, White, 1, a);
                }
            }
        }

        private void DomainArt()
        {
            if (endSlow > 0 && fallenArt > 0)
            {
                float t = 1 - endSlow / 0.68f, size = 144 * (1 - t * t);
                Tile(fallenArt, fallenX, fallenY - 32 * t, size, size, White, 1 - t, -0.34f * t);
                Brush(Rubble, fallenX, fallenY, 79 + t * 245, 93 + t * 189, t, 1 - t);
                Brush(Glint, fallenX, fallenY, 292 * (1 - t), 111, -0.38f, 1 - t);
            }
            if (!bossOut || bossDead || cave != 0) return;
            for (int i = 0; i < hazards.Length; i++)
            {
                GuardianZone s = hazards[i];
                if (s.left <= 0 || !Visible(s.x, s.y, 255)) continue;
                int k = s.kind, tint = guardianColor[k];
                float x = s.x, y = s.y, r = s.radius;
                float fade = Mathf.Min(1, s.left * 4), pulse = 0.5f + 0.5f * Mathf.Sin(boardTime * 9);
                if (s.wait > 0)
                {
                    float p = 1 - s.wait / s.warning;
                    if (k == Gravity)
                    {
                        Tile(106, x, y, r * 2.7f, r * 2.7f, White, 0.93f, -p * 6);
                        for (int j = 0; j < 15; j++)
                        {
                            float a = j * 2.4f + p * 3;
                            float d = 52 + 208 * (1 - (j * 0.321f + p * 2) % 1);
                            Tile(37, x + d * Mathf.Cos(a), y + d * Mathf.Sin(a), 34, 9, 0x9cdcfc, 0.81f, a);
                        }
                    }
                    if (k == Mirage || k == Revenant || k == Burrow)
                    {
                        Tile(96 + k, x, y, 2.18f * r, 1.8f * r, White, 0.81f, k == Burrow ? 0 : -p * 2);
                        if (k == Mirage) Tile(80 + (s.rank > 0 ? 12 : 0), x, y - 31, 125, 125, White, 0.77f + 0.16f * pulse);
                    }
                    if (k != Mirage && k != Revenant) Tile(34, x, y, 2 * r, 2 * r, 0xf42846, 0.22f + p * 0.19f);
                    Tile(36, x, y, 2 * r, 2 * r, 0xff5163, 0.94f);
                    Tile(36, x, y, 2 * r * p, 2 * r * p, 0xffdb96, 0.9f);
                    if (k == Storm) Tile(105, x, y - 23, 29, 45, White, 0.57f + 0.38f * p);
                    continue;
                }
                float t = 1 - s.left / s.span;
                float rise = EaseOut(t * 5);
                if (k == Scarab)
                {
                    // The active guardian is spawned first after clearing the arena.
                    bool locked = dashTime <= 0 && stagger <= 0 && LinedUp(enemies[0], s);
                    if (locked)
                    {
                        Tile(35, x, y, 158, 151, Aqua);
                        Tile(36, x, y, 101, 101, Aqua);
                        Tile(36, x, y, 112 + pulse * 17, 112 + pulse * 17, Aqua, 0.54f);
                    }
                    Tile(35, x, y, 131, 115, Gold, 0.68f);
                    Tile(36, x, y, 76 + 8 * pulse, 68 + 8 * pulse, Gold, 0.82f);
                    Tile(98, x, y - 7, 74, 74);
                    Tile(37, x - 21, y - 33, 24, 29, White, pulse, boardTime);
                }
                else if (k == Storm)
                {
                    Tile(105, x, y - 98, 102, 232, White, fade);
                    Brush(Glint, x, y, 141, 82, 0, fade);
                }
                else if (k == Crystal || k == Briar)
                {
                    float h = r * (k == Crystal ? 2.85f : 2.27f) * rise;
                    Tile(96 + k, x, y - h * 0.26f, 2.44f * r, h, White, fade);
                    if (k == Crystal) Brush(Rubble, x, y, 99, 74, t, (1 - t) * fade);
                }
                else if (k == Cinder)
                    Tile(102, x, y - 16, 77, 71 + 14 * pulse, White, 0.87f * fade, 0.13f * Mathf.Sin(15 * boardTime + i));
                else if (k == Hydra) Brush(FireBloom, x, y, r * rise * 2, r * rise * 2, 0, fade);
                else Tile(96 + k, x, y, 2.21f * r, 2.08f * r, White, fade * 0.84f, k == Gravity ? -t * 2 : 0);
            }
        }

        private void EclipseArt()
        {
            if (blind <= 0) return;
            float a = Mathf.Min(1, blind * 3);
            // Dim the periphery before the hero, damage numbers and hostile projectiles.
            Rect(-5, -5, 442, 830, 0x0c0328, 0.28f * a);
            for (int i = -1; i <= 1; i += 2)
            {
                Tile(33, 216, 440 + i * 313, 486, 418 * i, 0x100729, 0.97f * a);
                Tile(33, 216 + i * 193, 440, 940, 157 * i, 0x100729, 0.84f * a, -1.5708f);
                Tile(97, 216 + i * 278, 440, 319, 455, White, 0.64f * a, boardTime * 0.55f);
            }
        }

        private void GuardianBar(Enemy e)
        {
            float health = e.hp / e.maxHp;
            bool raging = e.stage == 2;
            Rounded(26, 66, 380, 49, 12, Dark, 0.91f);
            string name = mode == RelicHunt ? wardenNames[region] : mode == Rush ? (phase + 1) + "/6 " + bossNames[e.pattern] : bossNames[e.pattern];
            Label(name, 40, 73, 16, White, -1, 184);
            int tint = guardianColor[e.pattern];
            string move = mode == RelicHunt && pulseWarn > 0 ? "光線注意" : stagger > 0 ? "激突！ ×1.5" : e.wind > 0 ? guardianMove[e.pattern] :
                raging ? "激怒" : e.stage == 1 ? "第二形態" : "守護者";
            Label(move, 332, 74, 14, e.wind > 0 || raging ? Coral : Gold, 1, 125);
            Label(Mathf.CeilToInt(health * 100) + "%", 390, 74, 14, White, 1, 50);
            Meter(40, 95, 352, 12, health, raging ? 0xff4954 : tint);
            for (int i = 0; i < 2; i++) Rect(41 + (i == 0 ? 0.2f : 0.50f) * 348, 95, 2, 12, Dark);
        }
    }
}
