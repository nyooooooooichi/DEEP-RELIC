using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private void Arena()
        {
            if (fall >= 0.48f) { FreeFall(); return; }
            if (mode == Gates && fierce) Rect(0, -menuPad, 432, 820 + menuPad * 2, 0x7c193c, 0.12f);
            if (cave == 0 && !save.simpleArt) RoomLights();
            worldPass = true;
            Ground();
            if (mode == RelicHunt) { ArtField(); DrawRuins(); }
            if (mode == Escort) RailTrack();
            if (StrataMode() && cave == 0) SeamField();
            if (save.shake)
            {
                offsetX = quake * Mathf.Cos(boardTime * 103);
                offsetY = quake * Mathf.Sin(boardTime * 147) * 0.73f;
            }
            FieldArt();
            for (int i = 0; i < effects.Length; i++)
                if (effects[i].left > 0)
                {
                    Effect f = effects[i];
                    if (f.type >= Impact && f.type < 10) Shockwave(f);
                    else if (f.type == 13 || f.type == 14 || f.type == 16 || f.type == 17) GroundStrike(f);
                }
            DomainArt();
            if (mode == Gates && fierce && !bossDead && arcClock != 0) DrawGateSurge();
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
                if (e.boss) { GuardianWarning(e); continue; }
                bool charge = e.kind == 7;
                float d = Mathf.Max(1, Dist(e.x, e.y, e.aimX, e.aimY));
                float len = charge ? (e.boss ? 200 : 150) : d;
                float endX = e.x + len * (e.aimX - e.x) / d;
                float endY = e.y + len * (e.aimY - e.y) / d;
                Line(e.x, e.y, endX, endY, charge ? e.radius * 2 : 8, 0xfa344b, 0.28f);
                Line(e.x, e.y, endX, endY, 2, 0xff8860, 0.94f);
                Tile(36, endX, endY, charge ? 30 : 17, charge ? 30 : 17, Coral);
            }
            for (int i = 0; i < enemies.Length; i++) if (enemies[i].hp > 0 && Visible(enemies[i].x, enemies[i].y, 99)) Monster(enemies[i], i);
            // Paint skill paths below the hero. Enemy bullets and damage numbers stay in front.
            for (int i = 0; i < effects.Length; i++)
            {
                Effect f = effects[i];
                if (f.left <= 0) continue;
                if (f.type == 3) Lightning(f);
                if (f.type == 10 || f.type == 11 || f.type == 12 || f.type == 15) CombatFx(f);
            }
            BoostArt();
            DrawShots(false);
            AttackEffects();
            if (blind > 0)
            {
                worldPass = false;
                EclipseArt();
                worldPass = true;
            }
            if (mode == Escort) RailCart();
            if (mode == RelicHunt) DrawRelic();
            SpiritArt();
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
            for (int i = 0; i < effects.Length; i++)
                if (effects[i].left > 0 && effects[i].type < 3) Particles(effects[i]);
            DrawShots(true);
            worldPass = false;
            offsetX = offsetY = 0;
            if (fall > 0) { Fracture(); return; }
            if (cave > 0 && haulAge < 0.98f) HaulSpark();
            if (landing > 0 && !save.reduceFlash)
            {
                float t = landing / 0.72f;
                Tile(35, 216, 440, 790, 790, 0xffd782, t * t);
                Rect(0, 0, 432, 820, 0xfff1c5, t * t * t * 0.76f);
            }
            if (hurt > 0 && !save.reduceFlash)
            {
                Tile(33, 216, 116, 432, -235, 0xff2b18, hurt * 2);
                Tile(33, 216, 704, 432, 235, 0xff2b18, hurt * 2);
            }
            // Leave the frozen arena behind modal pages without a second layer of instructions.
            if (page != Field) return;
            Hud(boss);
            if (boss >= 0)
            {
                TargetMarker(enemies[boss].x, enemies[boss].y, mode == RelicHunt ? WardenTile(enemies[boss]) : bossIcons[enemies[boss].pattern], Coral);
                if (pinnedSeam >= 0 && CanSurvey()) Bearing();
            }
            else if (mode == Escort) TargetMarker(AtStation() ? seamX[broken] : cartX, AtStation() ? seamY[broken] : cartY, AtStation() ? 21 : 610, Gold);
            else if (mode == Gates && gateKind == 2 && broken >= required) CrystalBearing();
            else if (mode == Daily && broken >= required && trialDay % 3 == 2 && recovered < DailyCrystals) CrystalBearing();
            else if (StrataMode() && cave == 0 && !openingLesson) Bearing();
            if (mode == RelicHunt) HuntControl();
            else if (mode == Escort) RailControl();
            else if (mode == Gates) GateControl();
            else if (cave == 3 && gust > 0) GlowText("精霊の採掘加速   " + Mathf.CeilToInt(gust), 216, 670, 16, Aqua);
            else if (cave != 3 && magnet > 0 && !openingLesson) GlowText(gust > 0 || (StrataMode() && chargeTime > 0 && cave == 0) ? "結晶回収  +  採掘加速" : "結晶回収", 216, 670, 16, Aqua);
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
                if (ReservedOre(rock[i]) > save.stock[rock[i]] + bag[rock[i]]) Tile(179, x + 28, y - 31, 29, 29);
                Tile(37, x + 7, y - 20, 21, 21, White, 0.55f + Mathf.Sin(time * 3 + i) * 0.42f);
                if (mining == i)
                {
                    Tile(36, x, y, 111, 111, c, 0.64f);
                    if (!save.simpleArt) Tile(636 + Mathf.FloorToInt(progress * 16) % 4, x, y, 102, 90, c, 0.88f);
                    Tile(37, x + face * 11, y - 20, 64, 64, Gold, spark * spark, boardTime);
                }
                if (rock[i] >= 15 && mining != i && Dist(px, py, x, y - 11) > 63) GlowText(oreNames[rock[i]], Mathf.Clamp(x, 73, 359), y - 51, 14, c);
            }
        }

        private void Monster(Enemy e, int id)
        {
            float bob = Mathf.Sin(boardTime * (e.kind == 5 ? 10 : 5) + id);
            float size = e.radius * (e.boss ? 3.55f : 3.22f);
            float y = e.y + bob * (e.kind == 5 ? 4 : 1.4f);
            bool warn = e.wind > 0 && (e.boss || e.captain);
            int color = e.chill > 0 ? 0x81edff : e.burn > 0 ? 0xffaf61 : e.venom > 0 ? 0x9dff8d :
                e.elite ? 0xffc585 : e.breed >= 12 ? 0xc1acff : 0xffffff;
            if (e.arrival > 0) size *= 1.0f + 0.19f * Mathf.Sin(e.arrival * 2.212f);
            if (e.boss) GuardianBody(e, y, size);
            else
            {
                Tile(34, e.x, e.y + 1.02f * e.radius, size * 0.8f, size * 0.29f, Dark, 0.56f);
                if (e.elite) Tile(35, e.x, y, size * 1.6f, size * 1.6f, 0xffb333, 0.66f);
                if (e.echo) Tile(103, e.x, y - 6, size * 1.5f, size * 1.5f, White, 0.88f);
                // Sample the existing simulation clock. Pausing also freezes the pose.
                int family = e.variant * 4 + e.kind - 4;
                float hz = e.kind == 5 ? 13 : e.kind == 7 ? 9 : 7;
                int pose = Mathf.FloorToInt(boardTime * hz + id * 1.37f) % 4;
                if (warn) pose = 1;
                int tile = save.simpleArt || pose % 2 == 0 || family < 0 || family >= 12 ? MonsterArt(e) : 640 + family * 2 + (pose == 3 ? 1 : 0);
                float hit = Mathf.Clamp(e.flash / 0.115f, 0, 1);
                float recoil = hit * hit * (e.x < px ? -3 : 3);
                float sign = e.x < px ? 1 : -1;
                Tile(tile, e.x + recoil, y - 2 * hit, sign * size, size, warn ? 0xff9e8d : color, 1, hit * sign * 0.14f);
                if (hit > 0.5f && !save.simpleArt && !save.reduceFlash)
                    Tile(37, e.x - sign * size * 0.21f, y - 3, size * 0.66f, size * 0.75f, White, hit * 0.9f, 0.33f);
            }
            if (e.boss && e.pattern == Burrow && e.wind > 0) return;
            if (e.chill > 0) Brush(Frost, e.x, y + size * 0.21f, size * 0.91f, size * 0.7f, 0, Mathf.Min(0.79f, e.chill * 3));
            else if (e.burn > 0 || e.venom > 0)
            {
                float lift = (boardTime * 2.4f + id * 0.17f) % 1;
                Brush(e.burn > 0 ? Ember : Fumes, e.x - size * 0.24f, y - size * lift * 0.53f,
                    size * 0.46f, size * 0.44f, 1.57f, 0.84f * (1 - lift));
            }
            if (!e.boss && (e.elite || e.hp < e.maxHp))
                Meter(e.x - 20, y - size * 0.56f, 40, 7, e.hp / e.maxHp, e.elite ? Gold : Coral);
            if (e.captain) Pop("中ボス", e.x, y - size * 0.79f, 14, Gold, 72);
            if (warn && !e.boss) GlowText("!", e.x, y - size * 0.59f, 22, Coral);
        }

        private void Particles(Effect f)
        {
            float a = f.left / f.duration;
            if (f.type == HitText && save.hideNumbers) return;
            if ((f.type == 1 || f.type == 2) && save.simpleArt) return;
            if (f.type == 0 || f.type == HitText) GlowText(f.label, f.x, f.y, f.size * (1 + 0.15f * a), f.color, Mathf.Min(1, a * 3.6f));
            if (f.type == 1) Medal(f.x, f.y, f.size * (0.5f + a), f.color, a);
            if (f.type == 2)
            {
                float size = f.size * 2 * (1 - a * a);
                Tile(35, f.x, f.y, size, size, f.color, a * 0.65f);
                Tile(36, f.x, f.y, size, size, f.color, a);
            }
        }

        private void SkillMeter(int id)
        {
            float x = 126 + id * 34;
            int active = SlotSkill(id);
            int rank = active >= 0 ? abilities[active] : 0;
            float y = 747;
            if (rank == 0)
            {
                Rounded(x - 14, y - 14, 28, 28, 5, 0x344169, 0.71f);
                Rounded(x - 13, y - 13, 26, 26, 4, Dark, 0.83f);
                Medal(x, y, 6, 0x5269a4);
                return;
            }
            float charged = Mathf.Clamp(1 - recharge[id] / CastDelay(active, rank), 0, 1);
            int tint = rank == 5 ? Coral : SkillTint(active);
            Rounded(x - 16, y - 16, 32, 32, 6, tint, 0.60f + charged * 0.40f);
            Rounded(x - 15, y - 15, 30, 30, 5, 0x0e1538);
            Tile(CardIcon(active), x, y - 1, 28, 28, 0xffffff, 0.68f + charged * 0.32f);
            Rect(x - 15, y + 18, 30, 6, 0x080a20);
            Rect(x - 14, y + 19, 28, 4, 0x3b4468);
            Rect(x - 14, y + 19, charged * 28, 4, tint);
            if (charged > 0.08f) Rect(x - 16 + charged * 28, y + 19, 2, 4, Paper);
            Rounded(x + 3, y + 3, 12, 12, 3, 0x0b0e2a, 0.92f);
            Pop("" + rank, x + 9, y + 9, 12, rank == 5 ? Sun : Paper, 11, 1);
        }

        private void Hud(int boss)
        {
            Tile(33, 216, 48, 432, -96, Dark);
            Rounded(12, 10, 408, 55, 14, Dark, 0.88f);
            Tile(0, 48, 37, 45, 45);
            BadgeText("Lv." + level, 76, 28, 15, Lavender, -1, 46, 1.2f);
            Label(mode == RelicHunt ? ruinNames[region] : mode == Escort ? routes[railLine] : mode == Gates ? GateTitle() : cave > 0 ? bgNames[cave] : !IsTrial() && StrataMode() && intro <= 0 ? "地下 " + floor + " 階" : modes[mode], StrataMode() ? 219 : 205, 28, 15, White, 0, StrataMode() ? 100 : 121);
            if (mode == RelicHunt) HuntTime(318, 28);
            else if (mode == Escort) RailTime(318, 28);
            else if (mode == Gates) GateTime(318, 28);
            else if (IsTrial())
            {
                float left = Mathf.Max(0, (mode == Daily ? 90 : 150) - elapsed);
                Pop(Timer(Mathf.CeilToInt(left)), 319, 28, 18, left < 15 ? Coral : Paper, 80);
            }
            else
            {
                float bounce = Mathf.Sin(moneyPulse * Mathf.PI / 0.34f);
                Tile(35, 288, 28, 58, 53, Gold, bounce * 0.7f);
                Tile(22, 288, 28, 22 + bounce * 6, 22 + bounce * 6);
                BadgeText("" + runGold, 356, 28, 14 + 2 * bounce, Paper, 1, 52, 1.25f);
            }
            if (StrataMode()) Label("" + xp + "/" + needed, 148, 28, 12, Aqua, 0, 53);
            ExperienceMeter();
            if (openingLesson) { MovementLesson(); return; }
            Tile(34, 389, 37, 36, 36, 0x28435a);
            Rect(381, 29, 5, 16, Gold);
            Rect(392, 29, 5, 16, Gold);
            Zone(Stop, 360, 10, 62, 55);
            if (boss >= 0) GuardianBar(enemies[boss]);
            else if (cave > 0) CaveHud();
            else if (mode == RelicHunt) HuntHud();
            else if (mode == Gates) GateHud();
            else if (mode == Escort) RailHud();
            else if (IsTrial()) TrialHud();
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
            if (stick && !save.hideStick)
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
            if (mode == RelicHunt) { RelicDeck(); return; }
            if (cave == 0 && portal > 0 && fuse < 0) PortalFlare();
            if (trainingRun && portal > 0 && cave == 0 && fuse < 0)
            {
                float hint = 712 + 5 * Mathf.Sin(5 * boardTime);
                Tile(35, 216, hint, 79, 63, Aqua, 0.62f);
                Tile(Chevron, 216, hint, 19, 19, White, 1, 1.5708f);
            }
            if ((portal > 0 && fuse < 0) || cave > 0)
                Button(Visit, cave == 1 ? "探索に戻る" : cave > 0 ? "帰還する" : "洞窟へ  " + Mathf.CeilToInt(portal), 126, 731, 180, 58, 0, 17);
            else if (elapsed < 6 || (danger > 0 && floor == 1))
            {
                GlowText(danger > 0 ? "落石の円から離れよう" : "ドラッグで移動", 216, 746, 16, danger > 0 ? Gold : White);
                GlowText(danger > 0 ? "敵を巻き込もう" : StrataMode() ? "結晶の回収と鉱脈の破壊で XP 獲得" : "攻撃は自動", 216, 772, 13, Mist);
            }
            else
            {
                for (int i = 0; i < 6; i++) SkillMeter(i);
                GlowText(Timer(elapsed), 216, 790, 14, Mist);
            }
        }
    }
}
