using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public int[] draft = new int[12];
        public float elapsed = 0;
        public int gateAt = 0;

        private void Offer()
        {
            int count = 0;
            int guaranteed = -1;
            for (int i = 0; i < 6; i++)
            {
                if (abilities[i] == 4 && abilities[i + 6] > 0) { guaranteed = i; break; }
            }
            for (int i = 0; i < 12; i++)
            {
                if (i == guaranteed || abilities[i] >= (i >= 6 ? 4 : 5)) continue;
                if (i < 6 && abilities[i] == 4 && abilities[i + 6] == 0) continue;
                draft[count++] = i;
            }
            xp -= needed;
            level++;
            needed = Mathf.Min(34, 2 + level * 2);
            for (int i = 0; i < 3; i++)
            {
                if (i == 0 && guaranteed >= 0) { cards[i] = guaranteed; continue; }
                if (count == 0) { cards[i] = 12 + i; continue; }
                int p = Roll(count);
                cards[i] = draft[p];
                draft[p] = draft[--count];
            }
            Sound(11);
            page = Choice;
            choiceLock = 0.26f;
            stick = false;
            axisX = axisY = 0;
        }

        public void Pick(int index)
        {
            if (page != Choice || index < 0 || index >= 3 || choiceLock > 0) return;
            int c = cards[index];
            if (c < 12) abilities[c]++;
            if (c == 9)
            {
                maximum += Health() * 0.15f;
                hp = Mathf.Min(maximum, hp + maximum * 0.35f);
            }
            if (c == 12) hp = maximum;
            if (c == 13) runGold += 50;
            if (c == 14) runBooks += 2;
            if (c < 6) recharge[c] = 0;
            rewardIcon = CardIcon(c);
            rewardY = 237 + index * 162;
            rewardAge = 0;
            page = Field;
            safe = Mathf.Max(safe, 0.6f);
            Sound(15);
            Fx(2, px, py, 0, 0, 85, 0xffdd66, 0.4f);
        }

        private void MineStep(float dt)
        {
            int found = -1;
            float best = 55;
            for (int i = 0; i < veinCount; i++)
            {
                respawn[i] -= dt;
                if (respawn[i] > 0) continue;
                float d = Dist(px, py, veinsX[i], veinsY[i]);
                if (d <= best) { found = i; best = d; }
            }
            if (found != mining) progress = 0;
            mining = found;
            if (found < 0) return;
            face = px < veinsX[found] ? 1 : -1;
            int kind = rock[found];
            float previousProgress = progress;
            progress += dt * (kind >= 15 ? 0.5f : 0.84f);
            if (Mathf.FloorToInt(previousProgress * 4) != Mathf.FloorToInt(progress * 4) && progress < 1) Sound(24);
            if (progress < 1) return;
            bag[kind]++;
            if (kind == 1) runIron++;
            else if (kind >= 15) { runCores++; rock[found] = 1; }
            else runOther++;
            respawn[found] = cave == 3 ? 7 : 12;
            runGold += (12 + floor) * (1 + Mathf.FloorToInt(kind / 3f));
            LootTrail(veinsX[found], veinsY[found], false);
            Sound(kind >= 15 ? 23 : 13);
            int color = kind >= 15 ? Coral : kind == 1 ? White : Gold;
            Burst(veinsX[found], veinsY[found], color, 14);
            Fx(0, Mathf.Clamp(px, 100, 332), py - 32, 0, -53, 17, color, 1, oreNames[kind] + " +1");
            progress = 0;
            mining = -1;
        }

        public float danger = 0, dangerX = 0, dangerY = 0, collapse = 0;

        private void Rockfall(float dt)
        {
            if (danger > 0)
            {
                danger -= dt;
                if (danger > 0) return;
                if (Dist(dangerX, dangerY, px, py) < 57) Hurt(215);
                Sound(35);
                Burst(dangerX, dangerY, 0xff9673, 14);
                Nova(dangerX, dangerY, 57, Attack() * 2, 80, 0xff7e57);
                quake = Mathf.Max(quake, 3);
                return;
            }
            collapse -= dt;
            if (collapse > 0) return;
            collapse = bossOut ? 2.65f : Mathf.Max(3.2f, 5.5f - 0.12f * floor);
            danger = 1.18f;
            dangerX = px;
            dangerY = py;
        }

        private void Progress(float dt)
        {
            if (cave > 0)
            {
                caveTime -= dt;
                if (caveTime <= 0) { LeaveCave(); return; }
                MineStep(dt);
                if (cave == 3) return;
            }
            else
            {
                clock += dt;
                if (mode == Rush)
                {
                    if (bossDead)
                    {
                        phase++;
                        if (phase == 6) { Finish(true); return; }
                        ClearField();
                        bossDead = false;
                        hp = Mathf.Min(maximum, hp + maximum * 0.18f);
                        Spawn(true);
                    }
                    return;
                }
                if (mode != Practice)
                {
                    if (bossDead) { EnterCave(2); return; }
                    if (bossOut) return;
                    if (floorKills >= quota)
                    {
                        if (floor % 5 == 0)
                        {
                            ClearField();
                            portal = 0;
                            Spawn(true);
                        }
                        else Finish(true);
                        return;
                    }
                    if (!offered && floorKills >= gateAt)
                    {
                        offered = true;
                        if (floor == 1 || Roll(100) < 56)
                        {
                            portal = 14;
                            Sound(36);
                            Tell(trainingRun ? "青い灯の先に洞窟がある。採掘しよう！" : "洞窟を発見！ 採掘に行けます");
                        }
                    }
                    portal = Mathf.Max(0, portal - dt);
                }
            }
            spawn -= dt;
            if (spawn > 0) return;
            int alive = 0;
            for (int i = 0; i < enemies.Length; i++) if (enemies[i].hp > 0) alive++;
            if (alive < (cave > 0 ? 4 : 12 + Mathf.Min(20, floor)))
            {
                Spawn(false);
                if (floor >= 4 && cave == 0 && wave % 4 == 0) Spawn(false);
            }
            spawn = cave > 0 ? 3.3f : Mathf.Max(0.48f, 1.23f - floor * 0.050f);
        }

        public void Tick(float dt)
        {
            if (launching) { LoadingStep(dt); return; }
            reveal = Mathf.Max(0, reveal - dt * 4);
            time += dt;
            MotionStep(dt);
            if (page == Offline) IdleStep(dt);
            if (page == Workshop) { smithAge += dt; recipeAge += dt; }
            if (page == Gear) gearAge += dt;
            pressTime -= dt;
            if (pressTime <= 0 && menuAction < 0) contact = -1;
            mergeTime = Mathf.Max(0, mergeTime - dt);
            toast = Mathf.Max(0, toast - dt);
            choiceLock -= dt;
            if (page == Story) { StoryStep(dt); return; }
            if (page != Field) return;
            if (openingLesson)
            {
                if (Dist(0, 0, axisX, axisY) <= 0.09f) return;
                openingLesson = false;
                save.prologuePending = false;
                changed = true;
                hitCount = 0;
                layoutPage = -1;
            }
            if (hitStop > 0) { hitStop -= dt; return; }
            elapsed += dt;
            if (cave == 0) Rockfall(dt);
            if (hp <= 0) { Finish(false); return; }
            boardTime += dt;
            safe -= dt;
            cool = Mathf.Max(0, cool - dt);
            hurt -= dt;
            reload -= dt;
            slash -= dt;
            strike -= dt;
            chain -= dt;
            quake = Mathf.Max(0, quake - dt * 23);
            intro -= dt;
            for (int i = 0; i < effects.Length; i++)
            {
                Effect f = effects[i];
                if (f.left <= 0) continue;
                f.left -= dt;
                if (f.type == 3) continue;
                f.x += f.dx * dt;
                f.y += f.dy * dt;
            }
            float distance = Dist(0, 0, axisX, axisY);
            float speed = (171 + abilities[10] * 17) * (mining < 0 ? 1 : 0.54f);
            moving = distance > 0.09f;
            float beforeX = px, beforeY = py;
            bool evading = dash > 0;
            if (evading)
            {
                dash -= dt;
                Fx(1, px, py, 0, 0, 12, 0x69eeff, 0.19f);
                px += dashX * dt * 652;
                py += dashY * dt * 652;
            }
            else if (moving)
            {
                px += axisX * dt * speed / Mathf.Max(1, distance);
                py += axisY * dt * speed / Mathf.Max(1, distance);
                if (Mathf.Abs(axisX) > 0.05f) face = axisX > 0 ? 1 : -1;
            }
            px = Mathf.Clamp(px, 34, 398);
            py = Mathf.Clamp(py, 149, 696);
            Travel(px - beforeX, py - beforeY, dt, evading);
            hp = Mathf.Min(maximum, hp + abilities[11] * dt * maximum * 0.01f);
            Progress(dt);
            if (page != Field) return;
            float power = Attack() * (1 + 0.18f * abilities[6]);
            if (reload <= 0 && cave != 3) Swing(power);
            for (int i = 0; i < 6; i++)
            {
                recharge[i] -= dt;
                if (abilities[i] == 0 || recharge[i] > 0) continue;
                int t = Closest(px, py, i == 1 ? 95 + 7 * abilities[i] : (i == 5 ? 180 : 530));
                if (t >= 0) Cast(i, abilities[i], power, t);
            }
            AdvanceShots(dt);
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0) StepEnemy(e, i, dt);
            }
            if (hp <= 0) { Finish(cave == 2); return; }
            if (xp >= needed) Offer();
        }
    }
}
