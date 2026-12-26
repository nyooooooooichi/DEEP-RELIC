using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void Arena()
        {
            if (fall >= 0.48f) { FreeFall(); return; }
            int tone = (Mathf.FloorToInt((floor - 1) / 5f) + 1) % 6;
            if (cave > 0 || tone != 1)
                Rect(0, 0, 432, 820, cave > 0 ? (cave == 2 ? 0x691060 : 0x007b8b) : elements[tone], 0.16f);
            worldPass = true;
            Ground();
            if (StrataMode() && cave == 0) SeamField();
            FieldArt();
            if (save.shake)
            {
                offsetX = quake * Mathf.Cos(boardTime * 103);
                offsetY = quake * Mathf.Sin(boardTime * 147) * 0.73f;
            }
            for (int i = 0; i < effects.Length; i++)
                if (effects[i].left > 0 && effects[i].type >= Impact && effects[i].type < 10) Shockwave(effects[i]);
            if (cave > 0) { CaveLight(); Deposits(); }
            if (danger > 0)
            {
                float t = 1 - danger / 1.18f;
                Tile(34, dangerX, dangerY, 114, 114, 0xffb538, 0.22f);
                Tile(34, dangerX, dangerY, 114 * t, 114 * t, 0xffb732, 0.31f);
                Tile(36, dangerX, dangerY, 118, 118, 0xffc353);
                GlowText("!", dangerX, dangerY - 49, 24, Gold);
            }
            int boss = -1;
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp <= 0) continue;
                if (e.boss) boss = i;
                if (e.wind <= 0 || (!e.boss && !e.captain)) continue;
                bool charge = e.kind == 7 || e.kind == 8;
                float d = Mathf.Max(1, Dist(e.x, e.y, e.aimX, e.aimY));
                float len = charge ? (e.boss ? 200 : 150) : d;
                float endX = e.x + len * (e.aimX - e.x) / d;
                float endY = e.y + len * (e.aimY - e.y) / d;
                Line(e.x, e.y, endX, endY, charge ? e.radius * 2 : 8, 0xfa344b, 0.28f);
                Line(e.x, e.y, endX, endY, 2, 0xff8860, 0.94f);
                Tile(36, endX, endY, charge ? 30 : 17, charge ? 30 : 17, Coral);
            }
            for (int i = 0; i < enemies.Length; i++) if (enemies[i].hp > 0 && Visible(enemies[i].x, enemies[i].y, 99)) Monster(enemies[i], i);
            Hero();
            // Keep the name outside both the character silhouette and the deposit.
            if (mining >= 0)
            {
                float x = Mathf.Clamp(veinsX[mining], 85, 347);
                float y = Mathf.Min(py, veinsY[mining]) - 73;
                if (y < 157) y = Mathf.Max(py, veinsY[mining]) + 59;
                Rounded(x - 77, y - 16, 154, 35, 12, Dark, 0.91f);
                Meter(x - 64, y + 7, 128, 8, progress, Gold);
                Label(oreNames[rock[mining]], x, y - 4, 14, Gold, 0, 142);
            }
            for (int i = 0; i < shots.Length; i++)
            {
                Shot b = shots[i];
                if (b.age <= 0 || !Visible(b.x, b.y, 50)) continue;
                if (b.style > 0)
                {
                    int toneB = b.style == 3 ? 0xca72ff : b.style == 4 ? 0xff6b28 : Gold;
                    Line(b.x - b.dx * 0.065f, b.y - b.dy * 0.065f, b.x, b.y, 4, toneB, 0.72f);
                    Tile(35, b.x, b.y, 38, 38, toneB);
                    Tile(37, b.x, b.y, 18, 18, White);
                    continue;
                }
                if (b.shard)
                {
                    float angle = Mathf.Atan2(b.dy, b.dx) + Mathf.PI * 0.25f;
                    Line(b.x - b.dx * 0.09f, b.y - b.dy * 0.09f, b.x, b.y, 6, 0xb250ff, 0.75f);
                    Tile(35, b.x, b.y, 47, 47, 0xd085ff, 0.87f);
                    Tile(32, b.x, b.y, 10, 10, 0xc478ff, 1, angle);
                    Tile(32, b.x, b.y, 6, 6, White, 1, angle);
                    continue;
                }
                int c = b.hostile ? 0xff983d : WeaponId() == 2 ? 0xffbf45 : 0x46eeff;
                Line(b.x - b.dx * 0.047f, b.y - b.dy * 0.047f, b.x, b.y, b.radius, c, 0.74f);
                Tile(35, b.x, b.y, 38, 38, c, 0.96f);
                Tile(34, b.x, b.y, b.radius * 2.3f, b.radius * 2.3f, c);
                Tile(34, b.x, b.y, b.radius * 1.3f, b.radius * 1.3f, White);
            }
            for (int i = 0; i < effects.Length; i++)
                if (effects[i].left > 0)
                {
                    if (effects[i].type < 4) Particles(effects[i]);
                    else if (effects[i].type >= 10) CombatFx(effects[i]);
                }
            worldPass = false;
            offsetX = offsetY = 0;
            if (fall > 0) { Fracture(); return; }
            if (cave > 0 && haulAge < 0.98f) HaulSpark();
            if (landing > 0)
            {
                float t = landing / 0.72f;
                Tile(35, 216, 440, 790, 790, 0xffd782, t * t);
                Rect(0, 0, 432, 820, 0xfff1c5, t * t * t * 0.76f);
            }
            if (hurt > 0)
            {
                Tile(33, 216, 116, 432, -235, 0xff2b18, hurt * 2);
                Tile(33, 216, 704, 432, 235, 0xff2b18, hurt * 2);
            }
            // Leave the frozen arena behind modal pages without a second layer of instructions.
            if (page != Field) return;
            Hud(boss);
            if (StrataMode() && cave == 0 && !openingLesson) Bearing();
            if (magnet > 0 && !openingLesson) GlowText("結晶回収", 216, 670, 16, Aqua);
            if (endSlow > 0) VictoryCut();
            int n = 0;
            for (int i = 0; i < oreBuff.Length; i++)
                if (oreBuff[i] > 0) Label(oreSpells[i], 42 + 68 * n++, 129, 14, oreTints[i]);
            for (int i = 0; i < effects.Length; i++)
                if (effects[i].left > 0 && effects[i].type >= 4 && effects[i].type <= 5) DrawLoot(effects[i]);
            EquipEffect();
        }

        private void Deposits()
        {
            for (int i = 0; i < veinCount; i++)
            {
                float x = veinsX[i], y = veinsY[i];
                int c = rock[i] >= 15 ? 0xff5686 : rock[i] == 0 ? Gold : Aqua;
                if (exhausted[i])
                {
                    Tile(34, x, y + 12, 63, 23, Dark, 0.69f);
                    for (int k = 0; k < 5; k++)
                    {
                        float a = i + k * 1.2566f;
                        Tile(56, x + 23 * Mathf.Cos(a), y + 12 + 9 * Mathf.Sin(a), 14 + k, 11, Rim, 0.88f, a);
                    }
                    continue;
                }
                Tile(35, x, y, 104, 95, c, 0.6f);
                Tile(34, x, y + 22, 61, 19, Dark, 0.64f);
                float spark = mining == i ? 1 - ((progress * 4) % 1) : 0;
                float bob = Mathf.Sin(boardTime * 2.9f + i * 2.4f);
                OreIcon(rock[i], x, y - 4 + 3 * bob, 67 + 9 * spark * spark);
                Tile(37, x + 7, y - 20, 21, 21, White, 0.55f + Mathf.Sin(time * 3 + i) * 0.42f);
                if (mining == i)
                {
                    Tile(36, x, y, 111, 111, c, 0.64f);
                    Tile(37, x + face * 11, y - 20, 64, 64, Gold, spark * spark, boardTime);
                }
                if (rock[i] >= 15 && mining != i && Dist(px, py, x, y - 11) > 63) GlowText(oreNames[rock[i]], Mathf.Clamp(x, 73, 359), y - 51, 14, c);
            }
        }

        private void Monster(Enemy e, int id)
        {
            float bob = Mathf.Sin(boardTime * (e.kind == 5 ? 10 : 5) + id);
            float size = e.radius * (e.boss ? 3.55f : 3.22f);
            float y = e.y + bob * (e.kind == 5 ? 5 : 1.8f);
            bool warn = e.wind > 0 && (e.boss || e.captain);
            int color = e.chill > 0 ? 0x81edff : e.burn > 0 ? 0xffaf61 : e.venom > 0 ? 0x9dff8d :
                e.elite ? 0xffc585 : e.breed >= 12 ? 0xc1acff : 0xffffff;
            if (e.boss) color = e.stage == 2 ? 0xff744d : e.stage == 1 ? 0xffafef : e.pattern >= 6 ? Aqua : White;
            if (e.arrival > 0) size *= 1.0f + 0.19f * Mathf.Sin(e.arrival * 2.212f);
            int art = MonsterArt(e);
            Tile(34, e.x, e.y + 1.02f * e.radius, size * 0.8f, size * 0.29f, Dark, 0.56f);
            if (e.boss || e.elite) Tile(35, e.x, y, size * 1.6f, size * 1.6f, e.boss ? 0xff3738 : 0xffb333, 0.66f);
            Tile(art, e.x, y, (e.x < px ? 1 : -1) * size, size * (1 + 0.04f * bob), warn ? 0xff9e8d : color, 1, 0.055f * bob + Mathf.Max(0, e.flash) * 1.6f);
            if (e.flash > 0) Tile(37, e.x, y, size, size, White, e.flash * 7);
            if (!e.boss && (e.elite || e.hp < e.maxHp))
                Meter(e.x - 20, y - size * 0.56f, 40, 7, e.hp / e.maxHp, e.elite ? Gold : Coral);
            if (e.boss)
                for (int k = 0; k < e.plates; k++)
                    Tile(56, e.x + (k == 0 ? -45 : 45), y + 9, 44, 46, Gold);
            if (e.captain) Pop("中ボス", e.x, y - size * 0.79f, 14, Gold, 72);
            if (warn) GlowText("!", e.x, y - size * 0.59f, 22, Coral);
        }

        private void Particles(Effect f)
        {
            float a = f.left / f.duration;
            if (f.type == 0) GlowText(f.label, f.x, f.y, f.size * (1 + 0.15f * a), f.color, Mathf.Min(1, a * 3.6f));
            if (f.type == 1) Medal(f.x, f.y, f.size * (0.5f + a), f.color, a);
            if (f.type == 2)
            {
                float size = f.size * 2 * (1 - a * a);
                Tile(35, f.x, f.y, size, size, f.color, a * 0.65f);
                Tile(36, f.x, f.y, size, size, f.color, a);
            }
            if (f.type == 3)
            {
                float x = f.x, y = f.y;
                for (int i = 1; i <= 5; i++)
                {
                    float tx = f.x + (f.dx - f.x) * i / 5 + (i == 5 ? 0 : Mathf.Sin(i * 13 + 35 * a) * 13);
                    float ty = f.y + (f.dy - f.y) * i / 5 + (i == 5 ? 0 : Mathf.Cos(i * 19 + 35 * a) * 13);
                    Line(x, y, tx, ty, f.size + 4, f.color, a * 0.5f);
                    Line(x, y, tx, ty, f.size, White, a);
                    x = tx;
                    y = ty;
                }
                Tile(37, f.dx, f.dy, 55, 55, f.color, a);
            }
        }

        // These transients use the simulation clock, never the combat random stream.
        // Draw them on the floor so enemy wind-ups, the hero and loot remain readable.
        private void Shockwave(Effect f)
        {
            float a = f.left / f.duration, t = 1 - a;
            float r = f.size * (1 - a * a * a);
            if (f.type == Blades || f.type == Vortex)
            {
                bool blade = f.type == Blades;
                int count = blade ? 4 : 3;
                float spin = t * (blade ? 3.8f : -4.8f);
                float reach = blade ? r : f.size * (1 - 0.64f * t);
                for (int k = 0; k < count; k++)
                {
                    float head = spin + k * 2 * Mathf.PI / count;
                    float lx = f.x + Mathf.Cos(head) * reach, ly = f.y + Mathf.Sin(head) * reach;
                    for (int i = 1; i <= 8; i++)
                    {
                        float angle = head + (blade ? -0.15f : 0.24f) * i;
                        float distance = reach * (1 - i * (blade ? 0.026f : 0.10f));
                        float x = f.x + Mathf.Cos(angle) * distance;
                        float y = f.y + Mathf.Sin(angle) * distance;
                        float width = (10 - i) * a;
                        Line(lx, ly, x, y, width * 1.9f, f.color, a * 0.5f);
                        Line(lx, ly, x, y, width, i < 5 ? White : f.color, a);
                        if (i == 1) Tile(37, lx, ly, 25, 25, White, a, head);
                        lx = x;
                        ly = y;
                    }
                }
                if (!blade) Tile(35, f.x, f.y, reach * 2, reach * 2, f.color, a);
                return;
            }
            Tile(35, f.x, f.y, r * 2, r * 2, f.color, a * 0.74f);
            Tile(36, f.x, f.y, r * 2, r * 2, f.color, a);
            if (f.type == Sunburst) Tile(36, f.x, f.y, r * 1.62f, r * 1.62f, White, a * 0.8f);
            int rays = f.type == Sunburst ? 16 : 9;
            for (int i = 0; i < rays; i++)
            {
                float angle = i * 2 * Mathf.PI / rays + 0.12f;
                float radius = r * (0.66f + (i * 3 % 5) * 0.09f);
                float x = f.x + Mathf.Cos(angle) * radius;
                float y = f.y + Mathf.Sin(angle) * radius;
                Tile(32, x, y, a * (f.type == Sunburst ? 0.33f : 0.17f) * r, 4 * a, Sun, a, angle);
                Tile(37, x, y, 12, 15, White, a, angle);
            }
            if (f.type == Impact)
            {
                // The impact is instantaneous. Its hot trail collapses toward the crater.
                float tail = a * a;
                Line(f.x - 62 * tail, f.y - 146 * tail, f.x, f.y, 23 * a, 0xff5132, a * 0.64f);
                Line(f.x - 43 * tail, f.y - 103 * tail, f.x, f.y, 11 * a, Sun, a);
                Tile(35, f.x, f.y, 109 * a, 109 * a, 0xff6632, a);
                Tile(37, f.x, f.y, 87 * a, 82 * a, White, a, t);
            }
        }

        private void SkillMeter(int id)
        {
            float x = 130 + id * 32;
            int active = SlotSkill(id);
            int rank = active >= 0 ? abilities[active] : 0;
            float y = 750;
            if (rank == 0)
            {
                Tile(34, x, y, 30, 30, Dark, 0.73f);
                Medal(x, y, 6, Rim);
                return;
            }
            float charged = Mathf.Clamp(1 - recharge[id] / CastDelay(active, rank), 0, 1);
            int tint = rank == 5 ? Coral : SkillTint(active);
            Tile(34, x, y, 32, 32, tint);
            Tile(34, x, y, 29, 29, Dark);
            Tile(CardIcon(active), x, y, 28, 28, active >= 12 ? tint : 0xffffff, 0.48f + charged * 0.52f);
            Rect(x - 14, y + 18, 28, 5, Outline);
            Rect(x - 13, y + 19, charged * 26, 3, tint);
            Pop("" + rank, x + 9, y + 10, 11, White, 12, 1);
        }

        private void Hud(int boss)
        {
            Tile(33, 216, 48, 432, -96, Dark);
            Rounded(12, 10, 408, 55, 14, Dark, 0.88f);
            Tile(0, 48, 37, 45, 45);
            Label("Lv." + level, 76, 28, 15, Gold, -1, 46);
            Label(cave > 0 ? bgNames[cave] : StrataMode() && intro <= 0 ? "地下 " + floor + " 階" : modes[mode], StrataMode() ? 219 : 205, 28, 15, White, 0, StrataMode() ? 100 : 121);
            float bounce = Mathf.Sin(moneyPulse * Mathf.PI / 0.34f);
            Tile(35, 288, 28, 58, 53, Gold, bounce * 0.7f);
            Tile(22, 288, 28, 22 + bounce * 6, 22 + bounce * 6);
            Label("" + runGold, 356, 28, 14 + 2 * bounce, Gold, 1, 52);
            if (StrataMode()) Label("" + xp + "/" + needed, 148, 28, 12, Aqua, 0, 53);
            ExperienceMeter();
            if (openingLesson) { MovementLesson(); return; }
            Tile(34, 389, 37, 36, 36, 0x28435a);
            Rect(381, 29, 5, 16, Gold);
            Rect(392, 29, 5, 16, Gold);
            Zone(Stop, 360, 10, 62, 55);
            if (boss >= 0)
            {
                Enemy b = enemies[boss];
                Rounded(37, 68, 358, 24, 7, Dark, 0.90f);
                Label(bossNames[b.pattern] + (mode == Rush ? "   " + (phase + 1) + " / 6" : ""), 216, 75, 12, Gold);
                Meter(54, 81, 324, 7, b.hp / b.maxHp, 0xfc565d);
            }
            else if (cave > 0) CaveHud();
            else if (StrataMode()) FaultHud();
            else if (intro > 0 && cave == 0 && mode != Rush) Arrival();
            else
            {
                string task = "討伐  " + down;
                Rounded(84, 68, 264, 24, 12, Dark, 0.84f);
                Label(task, 216, 80, 13, White, 0, 245);
            }
            if (boss >= 0 && enemies[boss].arrival > 0) GuardianIntro(enemies[boss]);
            if (chain > 0 && combo > 2 && cave == 0 && endSlow <= 0)
            {
                float beat = Mathf.Clamp((chain - 2.22f) / 0.28f, 0, 1);
                if (combo >= 20)
                    Tile(35, 345, 177, 167, 72, 0xff811d, 0.42f * beat);
                GlowText(combo + "  COMBO", 345, 178 - beat * 2, (combo >= 20 ? 22 : 17) + 2 * beat,
                    combo >= 20 ? Sun : Gold, Mathf.Min(1, chain * 2));
            }
            Tile(33, 216, 750, 432, 140, Dark);
            if (stick)
            {
                Tile(34, stickX, stickY, 101, 101, Dark, 0.46f);
                Tile(36, stickX, stickY, 97, 97, Aqua, 0.5f);
                Tile(34, stickX + axisX * 34, stickY + axisY * 34, 39, 39, White, 0.67f);
            }
            else
            {
                Tile(36, 66, 759, 74, 74, Mist, 0.47f);
                Tile(34, 66, 759, 33, 33, Mist, 0.52f);
            }
            Radar();
            if (cave == 0 && portal > 0 && fuse < 0) PortalFlare();
            if (trainingRun && portal > 0 && cave == 0 && fuse < 0)
            {
                float hint = 712 + 5 * Mathf.Sin(5 * boardTime);
                Tile(35, 216, hint, 79, 63, Aqua, 0.62f);
                Line(207, hint - 5, 216, hint + 4, 3, Aqua);
                Line(225, hint - 5, 216, hint + 4, 3, Aqua);
            }
            if ((portal > 0 && fuse < 0) || cave > 0)
                Button(Visit, cave == 1 ? "探索に戻る" : cave > 0 ? "帰還する" : "洞窟へ  " + Mathf.CeilToInt(portal), 126, 731, 180, 58, 0, 17);
            else if (elapsed < 6 || (danger > 0 && floor == 1))
            {
                GlowText(danger > 0 ? "落石の円から離れよう" : "ドラッグで移動", 216, 746, 16, danger > 0 ? Gold : White);
                GlowText(danger > 0 ? "敵を巻き込もう" : StrataMode() ? "敵の撃破と鉱脈の破壊で XP 獲得" : "攻撃は自動", 216, 772, 13, Mist);
            }
            else
            {
                for (int i = 0; i < 6; i++) SkillMeter(i);
                GlowText(Timer(elapsed), 216, 790, 14, Mist);
            }
        }
    }
}
