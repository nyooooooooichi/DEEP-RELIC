using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private string[] petNames = new string[] { "焔竜  フレア", "雪狐  リン", "森梟  コノハ" };
        private string[] petRole = new string[] { "攻撃", "防御", "採掘" };
        private string[] petSkills = new string[] { "流星の火球", "氷晶の盾", "翠風の導き" };
        private int[] petTint = new int[] { 0xff925f, 0x77dfff, 0x9cec78 };
        private int[] bondAt = new int[] { 0,12,40,100,200 };
        public int spiritPower = 0;
        public float flight = 0, shield = 0, gust = 0;
        private float fromX = 0, fromY = 0, toX = 0, toY = 0, petRest = 0, flourish = 0;

        public int BondLevel(int id)
        {
            for (int i = 4; i > 0; i--) if (save.bonds[id] >= bondAt[i]) return i + 1;
            return 1;
        }

        public bool StarSeam(int i)
        {
            return i >= 0 && i < twins.Length && (i + floor + 5 * Mathf.FloorToInt(i / 9f)) % 9 == 5 && twins[i] < 0 && SeamKind(i) == 0;
        }

        private void ChargeSpirit(int amount)
        {
            if (save.spirit > 0) spiritPower = Mathf.Min(100, spiritPower + amount);
        }

        private void SpiritStep(float dt)
        {
            if (save.spirit == 0) return;
            int pet = save.spirit - 1, tier = BondLevel(pet) + save.lessons[pet + 2];
            shield = Mathf.Max(0, shield - dt);
            gust = Mathf.Max(0, gust - dt);
            petRest -= dt;
            flourish -= dt;
            if (flight > 0)
            {
                flight -= dt;
                if (flight <= 0)
                {
                    sourceId = 32;
                    Nova(toX, toY, 148 + 6 * tier, Attack() * (3 + tier), 108, 0xff8337, Sunburst);
                    Burst(toX, toY, 0xff8337, 14);
                    Sound(60);
                }
            }
            if (spiritPower < 100 || petRest > 0 || bossDead || shield > 0 || gust > 0) return;
            if (cave == 3 || pet == 2)
            {
                gust = 3 + tier;
                if (cave != 3) magnet = Mathf.Max(magnet, gust);
                if (cave == 0) chargeTime = Mathf.Max(chargeTime, gust);
            }
            else if (pet == 1)
            {
                shield = 7 + tier;
                for (int i = 0; i < enemies.Length; i++)
                {
                    Enemy e = enemies[i];
                    if (e.hp > 0 && !e.boss && Dist(px, py, e.x, e.y) < 170)
                        e.chill = Mathf.Max(e.chill, 1 + 0.2f * tier);
                }
            }
            else
            {
                int prey = Closest(px, py, 450);
                if (prey < 0) return;
                fromX = px - 63 * face;
                fromY = py - 20;
                toX = enemies[prey].x;
                toY = enemies[prey].y;
                flight = 0.36f;
            }
            casts++;
            spiritPower = 0;
            petRest = 3;
            flourish = 0.82f;
            Sound(23);
            Burst(px, py, petTint[pet], 8);
        }

        private void SpiritArt()
        {
            if (save.spirit == 0) return;
            int pet = save.spirit - 1;
            float bob = Mathf.Sin(boardTime * 4);
            float reach = 63 + 3 * Mathf.Sin(boardTime * 2.3f);
            float x = px - face * reach, y = py - 20 + 4 * bob;
            float glow = Mathf.Clamp(flourish / 0.82f, 0, 1);
            float size = 43 + 17 * Mathf.Sin(glow * Mathf.PI);
            Tile(35, x, y, size * 1.85f, size * 1.85f, petTint[pet], 0.37f + glow * 0.52f);
            Tile(176 + pet + (glow > 0 || moving ? 4 : 0), x, y, face * size, size, White, 1, 0.07f * bob);
            Meter(x - 16, y + size * 0.52f, 32, 5, spiritPower / 100f, petTint[pet]);
            if (flight > 0)
            {
                float u = 1 - flight / 0.36f;
                float dx = toX - fromX, dy = toY - fromY;
                float cx = fromX + u * dx, cy = fromY + u * dy - 196 * u * (1 - u);
                Tile(35, cx, cy, 106, 106, 0xff8225, 0.84f);
                Tile(184, cx, cy, 66, 51, White, 1, Mathf.Atan2(dy - 196 + 392 * u, dx));
            }
            if (shield > 0 || gust > 0)
            {
                float aura = 95 + bob * 4;
                if (shield > 0) Tile(36, px, py - 12, aura, aura, 0x80edff, 0.8f);
                else Tile(186, px, py + 8, aura * 1.4f, aura, White, 0.43f, 2 * boardTime);
                Tile(shield > 0 ? 185 : 186, x, y - 28, 25, 25);
            }
        }

        private void SpiritHall()
        {
            Header("星脈の精霊");
            int p = petIndex, levelPet = BondLevel(p), color = petTint[p];
            bool bound = save.spirit == p + 1;
            StarBanner(0, 165, 432, 162);
            float bob = 5 * Mathf.Sin(time * 3);
            Tile(34, 216, 188, 99, 21, Dark, 0.44f);
            Tile(35, 216, 145, 220, 183, color, 0.72f);
            Tile(176 + p + (time % 5 > 3.55f ? 4 : 0), 216, 143 + bob, 123, 123);
            Tile(33, 216, 214, 432, 66, Dark);
            Pop(petNames[p], 216, 222, 22, White, 230);
            for (int i = 0; i < 3; i++)
            {
                float x = 81 + 135 * i;
                bool chosen = i == p;
                Panel(x - 61, 251, 122, 112, chosen ? Sun : Rim, chosen ? 0x47311f : 0x0e243e, 12);
                Tile(35, x, 295, 112, 100, petTint[i], chosen ? 0.65f : 0.26f);
                Tile(176 + i, x, 293 + 3 * PressDepth(PetChoice + i), 76, 76);
                Label(petRole[i] + "  Lv." + BondLevel(i), x, 342, 16, chosen ? Sun : White);
                if (save.spirit == i + 1) Tile(CheckArt, x + 43, 269, 26, 26);
                Zone(PetChoice + i, x - 61, 251, 122, 112);
            }
            Panel(19, 375, 394, 191, Rim, 0x0e2138);
            Tile(184 + p, 64, 417, 67, 67);
            Label(petSkills[p], 107, 402, 20, color, -1);
            Label("自動発動", 389, 402, 14, Mist, 1);
            int skillLevel = levelPet + save.lessons[p + 2];
            string effect = p == 0 ? "攻撃力の" + (3 + skillLevel) + "倍で範囲攻撃" : p == 1 ?
                (7 + skillLevel) + "秒間、被弾を1回防ぎ周囲を冷却" : (3 + skillLevel) + "秒間、結晶回収と移動・採掘を加速";
            Label(effect, 107, 433, 15, White, -1, 286);
            Line(38, 457, 394, 457, 1, Rim);
            Label("絆  Lv." + levelPet, 39, 479, 16, Gold, -1);
            int ceiling = bondAt[Mathf.Min(4, levelPet)];
            Label(levelPet == 5 ? "MAX" : save.bonds[p] + " / " + ceiling, 392, 479, 15, White, 1);
            Meter(39, 496, 354, 10, 1f * save.bonds[p] / ceiling, color);
            Label("一緒に鉱脈を壊すか鉱石を掘ると絆が育つ", 216, 535, 15, Mist, 0, 350);
            if (toast <= 0) Label("結晶や鉱脈で力をためる。紫と金の星脈で満タン！", 216, 590, 15, Aqua, 0, 391);
            if (toast <= 0) Label("採掘専門では全員が採掘をサポート", 216, 615, 14, Mist);
            Button(BindPet, bound ? "同行を解除" : save.spirit > 0 ? "精霊を交代" : "一緒に探索する", 71, 638, 290, 67, bound ? 2 : 0, 20);
        }
    }
}
