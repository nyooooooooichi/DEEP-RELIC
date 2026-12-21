using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Extra weapon forms borrow the equipped item's progression. They never replace save slots.
        private const int ToggleForms = 360, PickForm = 361, ToggleStats = 370;
        private bool formsOpen = false, statsOpen = false;
        private string[] armNames = new string[] { "風切の刀", "月影の弓", "散弾銃", "双剣", "大剣", "魔法杖", "レーザー砲" };
        private string[] awaken = new string[] { "神速居合", "天弓の雨", "爆裂散弾", "分身乱舞", "地割れ", "魔力暴走", "極光レーザー" };
        private string[] armNotes = new string[] { "広範囲を斬る", "貫通する矢", "近くの敵に散弾", "素早い連続斬り", "重い衝撃波", "追尾する魔法弾", "一直線に貫通" };
        private float[] interval = new float[] { 0.43f, 0.36f, 0.80f, 0.19f, 0.88f, 0.52f, 0.62f };
        private int[] reaches = new int[] { 95, 430, 211, 81, 139, 385, 453 };
        private int[] weaponTint = new int[] { 0x75edff, 0x6ff9aa, 0xffbe52, 0xf692ff, 0xff8c4c, 0xad84ff, 0x69ffff };
        public float beamTime = 0;

        private int WeaponId()
        {
            return save.form > 0 ? 2 + save.form : save.weapon;
        }

        private bool FormAction(int action)
        {
            if (action == ToggleForms) { formsOpen = !formsOpen; hitCount = 0; return true; }
            if (!formsOpen) return false;
            if (action >= PickForm && action <= PickForm + 4)
            {
                save.form = action - PickForm;
                formsOpen = false;
                hitCount = 0;
                changed = true;
                Tell(armNames[WeaponId()] + "   装備中");
                Sound(15);
            }
            return true;
        }

        private void WeaponIcon(int w, float x, float y, float size)
        {
            if (w < 3) { Tile(icons[w], x, y, size, size); return; }
            int tint = weaponTint[w];
            Tile(35, x, y, size * 1.4f, size * 1.4f, tint, 0.68f);
            if (w == 3) Tile(12, x, y, -size * 0.88f, size * 0.88f, tint);
            if (w == 5)
            {
                Line(x - size * 0.26f, y + size * 0.35f, x + size * 0.22f, y - size * 0.25f, size * 0.094f, Gold);
                Tile(59, x + size * 0.2f, y - size * 0.2f, size * 0.62f, size * 0.62f);
            }
            else Tile(w == 6 ? 14 : 12, x, y, size, size * (w == 4 ? 1.2f : 1), tint);
        }

        private void Forms()
        {
            hitCount = 0;
            Rect(0, -menuPad, 432, 820 + 2 * menuPad, Dark, 0.88f);
            Panel(20, 102, 392, 602, 0xf9bf62, 0x0e203b, 18);
            DismissOutside(ToggleForms, 20, 102, 392, 602);
            Pop("戦闘武器", 216, 144, 26, Gold, 254);
            Label("装備中の攻撃力を引き継ぐ", 216, 183, 16, White);
            Label("探索 Lv.6 で覚醒", 216, 210, 15, Aqua);
            for (int i = 0; i < 5; i++)
            {
                int w = i == 0 ? save.weapon : i + 2;
                float y = 271 + i * 79;
                bool active = i == save.form;
                Rounded(36, y - 35, 360, 70, 11, active ? Gold : Rim);
                Rounded(38, y - 33, 356, 66, 9, active ? 0x624025 : 0x172f50);
                WeaponIcon(w, 77, y, 56);
                Label(armNames[w], 115, y - 12, 18, White, -1, 150);
                Label(armNotes[w], 115, y + 14, 13, Mist, -1, 145);
                Label(awaken[w], 380, y, 15, active ? Sun : Aqua, 1, 119);
                Zone(PickForm + i, 36, y - 36, 360, 72);
            }
            Button(ToggleForms, "戻る", 134, 633, 164, 53, 2, 16);
        }

        private void RelicWeapon(int side, float x, float y, float angle)
        {
            int w = WeaponId();
            float a = angle - 0.45f;
            float cx = px + side * x, cy = py + y;
            if (w == 5)
            {
                float ex = cx + side * 26 * Mathf.Cos(a), ey = cy + 26 * Mathf.Sin(a);
                Line(cx, cy, ex, ey, 4, Gold);
                Tile(35, ex, ey, 44, 44, weaponTint[w], 0.9f);
                Tile(59, ex, ey, 21, 21);
                return;
            }
            if (w == 3) Tile(12, px - side * 24, cy - 7, -side * 32, 32, weaponTint[w], 1, -side * (a + 0.74f));
            float length = w == 4 ? 56 : 36;
            Tile(w == 6 ? 14 : 12, cx + side * length * 0.27f * Mathf.Cos(a), cy + length * 0.27f * Mathf.Sin(a),
                side * length, length, weaponTint[w], 1, side * (a + 0.72f));
        }

        private void Ray(float x, float y, float a, float length, float width, float power, int color)
        {
            float u = Mathf.Cos(a), v = Mathf.Sin(a);
            Fx(10, x, y, x + length * u, y + length * v, width, color, 0.22f);
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0) continue;
                float dx = e.x - x, dy = e.y - y, l = dx * u + dy * v;
                if (l >= -e.radius && l <= length + e.radius && Mathf.Abs(dx * v - dy * u) <= width / 2 + e.radius) Hit(i, power, 0);
            }
        }

        private void Swing(float power)
        {
            int weapon = WeaponId();
            bool evolved = level >= 6;
            int t = Closest(px, py, reaches[weapon] + (evolved ? 44 : 0));
            if (t < 0) return;
            Enemy aim = enemies[t];
            if (mining < 0) face = aim.x > px ? 1 : -1;
            tilt = Mathf.Atan2(aim.y - py, aim.x - px);
            strike = 0.15f;
            float rate = (1 + abilities[7] * 0.18f) * (evolved ? 1.19f : 1);
            reloadDuration = interval[weapon] / rate;
            reload = reloadDuration;
            if (weapon == 0 || weapon == 3 || weapon == 4)
            {
                Sound(weapon == 0 ? 1 : weapon == 3 ? 55 : 56);
                slash = 0.19f;
                float range = reaches[weapon] + (evolved ? 48 : 3);
                int hits = 0;
                for (int j = 0; j < enemies.Length; j++)
                {
                    Enemy e = enemies[j];
                    if (e.hp <= 0) continue;
                    float d = Dist(px, py, e.x, e.y);
                    float dot = (e.x - px) * Mathf.Cos(tilt) + (e.y - py) * Mathf.Sin(tilt);
                    if (d >= range + e.radius || (!evolved && dot < -0.48f * d && d > 42)) continue;
                    Hit(j, power * (weapon == 0 ? 1.36f : weapon == 3 ? 0.93f : 2.5f), weapon == 4 ? 260 : 125);
                    hits++;
                }
                if (hits > 0 && weapon != 3) hitStop = Mathf.Max(hitStop, weapon == 4 ? 0.042f : 0.018f);
                if (evolved && weapon == 0) Ray(px, py, tilt, 285, 14, power * 1.6f, Aqua);
                if (evolved && weapon == 3) EchoStrike(power, 1);
                if (evolved && weapon == 4) Nova(px, py, 218, power * 2, 60, 0xffab41, Sunburst);
            }
            else if (weapon == 1)
            {
                Sound(2);
                Fire(px, py, tilt, 650, power * 1.31f, 0.79f, false, 4);
                if (evolved)
                    for (int k = -2; k <= 2; k++) Fire(aim.x + k * 24, aim.y - 116, 1.5708f, 565, power, 0.57f, false, 2, false, 1);
            }
            else if (weapon == 2)
            {
                Sound(8);
                for (int j = -2; j <= 2; j++) Fire(px, py, tilt + j * 0.16f, 525, power * 0.91f, 0.52f, false, 0, false, evolved ? 2 : 0);
                quake = 2.4f;
            }
            else if (weapon == 5)
            {
                Sound(57);
                for (int i = 0; i < (evolved ? 6 : 3); i++)
                    Fire(px, py, tilt - 0.45f + i * 0.38f, 385, power * 1.12f, 1.6f, false, 0, false, 3);
            }
            else
            {
                Sound(58);
                if (evolved) beamTime = 0.42f;
                Ray(px, py, tilt, 585, evolved ? 30 : 10, power * 1.76f, Aqua);
            }
            if (mining < 0) aimTime = Mathf.Min(0.5f, reload + 0.05f);
        }

        private void AdvanceShots(float dt)
        {
            for (int i = 0; i < shots.Length; i++)
            {
                Shot b = shots[i];
                if (b.age <= 0) continue;
                if (b.style == 3 || b.style == 4)
                {
                    int near = Closest(b.x, b.y, 431);
                    if (near >= 0)
                    {
                        Enemy aim = enemies[near];
                        float d = Mathf.Max(1, Dist(aim.x, aim.y, b.x, b.y));
                        b.dx += ((aim.x - b.x) * 420 / d - b.dx) * dt * 12;
                        b.dy += ((aim.y - b.y) * 420 / d - b.dy) * dt * 12;
                    }
                }
                b.x += b.dx * dt;
                b.y += b.dy * dt;
                b.age -= dt;
                if (b.hostile)
                {
                    if (Dist(b.x, b.y, px, py) < 12 + b.radius) { Hurt(b.power); b.age = 0; }
                    continue;
                }
                sourceId = b.source;
                int cell = Cell(b.x, b.y);
                for (int row = -1; row <= 1 && b.age > 0; row++)
                    for (int col = -1; col <= 1 && b.age > 0; col++)
                        for (int j = heads[cell + row * 34 + col]; j >= 0 && b.age > 0; j = links[j])
                        {
                            Enemy e = enemies[j];
                            if (e.hp <= 0 || j == b.last || Dist(b.x, b.y, e.x, e.y) > b.radius + e.radius) continue;
                            Hit(j, b.power, 65);
                            if (b.style == 2 || b.style == 4) Nova(b.x, b.y, b.style == 2 ? 58 : 85, b.power * 0.7f, 34, Gold);
                            b.last = j;
                            if (b.passes-- <= 0) b.age = 0;
                        }
            }
        }
    }
}
