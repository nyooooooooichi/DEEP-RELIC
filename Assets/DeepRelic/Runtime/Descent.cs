using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public int[] draft = new int[24];
        public int[] slots = new int[6];
        public float elapsed = 0;
        private bool redrawnHand = false;

        private int SlotSkill(int pos)
        {
            if (slots[pos] >= 0 || abilities[pos] == 0) return slots[pos];
            for (int i = 0; i < slots.Length; i++) if (slots[i] == pos) return -1;
            return pos;
        }

        private int Partner(int id)
        {
            if (id >= 6 && id < 12)
            {
                // More than one spell can share this passive. Show the one that
                // is closest to evolving, even if it occupies a later slot.
                int best = -1;
                for (int i = 0; i < 6; i++)
                {
                    int active = SlotSkill(i);
                    if (active < 0 || active % 6 != id - 6) continue;
                    if (abilities[active] == 4) return active;
                    if (best < 0 || (abilities[active] < 5 &&
                        (abilities[best] == 5 || abilities[active] > abilities[best]))) best = active;
                }
                return best < 0 ? id - 6 : best;
            }
            return 6 + id % 6;
        }

        private void Offer()
        {
            xp -= needed;
            level++;
            needed = Milestone();
            Deal(false);
        }

        private bool CanRedraw()
        {
            if (rerolled || choiceLock > 0 || (trainingRun && level == 2)) return false;
            int free = 0;
            for (int i = 0; i < 6; i++) if (SlotSkill(i) < 0) free++;
            for (int i = 0; i < abilities.Length; i++)
            {
                if (i == cards[0] || i == cards[1] || i == cards[2] || abilities[i] >= 4) continue;
                if (free > 0 || abilities[i] > 0 || (i >= 6 && i < 12)) return true;
            }
            return false;
        }

        private void Deal(bool redraw)
        {
            redrawnHand = redraw;
            int count = 0, occupied = 0, guaranteed = -1, match = -1;
            for (int i = 0; i < 6; i++)
            {
                int s = SlotSkill(i);
                if (s < 0) continue;
                occupied++;
                if (abilities[s] == 4 && abilities[Partner(s)] > 0 && guaranteed < 0) guaranteed = s;
                if (abilities[s] == 4 && abilities[Partner(s)] == 0) match = Partner(s);
            }
            for (int i = 0; i < abilities.Length; i++)
            {
                bool passive = i >= 6 && i < 12;
                if (i == guaranteed || i == match || abilities[i] >= 4) continue;
                if (!passive && occupied == 6 && abilities[i] == 0) continue;
                draft[count++] = i;
            }
            if (redraw)
            {
                int left = 3 - (guaranteed >= 0 ? 1 : 0) - (match >= 0 ? 1 : 0);
                for (int i = 0; i < 3 && count > left; i++)
                    for (int j = 0; j < count; j++)
                        if (draft[j] == cards[i]) { draft[j] = draft[--count]; break; }
            }
            for (int i = 0; i < 3; i++)
            {
                if (i == 0 && guaranteed >= 0) { cards[i] = guaranteed; continue; }
                if (i == 1 && match >= 0) { cards[i] = match; continue; }
                if (count == 0) { cards[i] = mode == Gates || mode == RelicHunt ? 24 : 24 + i; continue; }
                int p = Roll(count);
                // Offer an upgrade regularly even while many new techniques are available.
                if (i == 0 || (i == 1 && level == 2))
                    for (int j = 0; j < count; j++)
                    {
                        int id = draft[(p + j) % count];
                        if ((level == 2 && (id < 6 || id >= 12)) || abilities[id] > 0)
                        { p = (p + j) % count; break; }
                    }
                cards[i] = draft[p];
                draft[p] = draft[--count];
            }
            Sound(11);
            page = Choice;
            choiceLock = 0.65f;
            stick = false;
            axisX = axisY = 0;
        }

        private int SkillDestination(int id)
        {
            int free = -1;
            for (int i = 0; i < 6; i++)
            {
                int current = SlotSkill(i);
                if (current == id) return i;
                if (current < 0 && free < 0) free = i;
            }
            return free;
        }

        public void Pick(int index)
        {
            if (page != Choice || index < 0 || index >= 3 || choiceLock > 0) return;
            int c = cards[index];
            if (c < 24 && (c < 6 || c >= 12))
            {
                int targetSlot = SkillDestination(c);
                if (targetSlot < 0) return;
                slots[targetSlot] = c;
                recharge[targetSlot] = 0;
            }
            runPicks++;
            if (c < 24) abilities[c]++;
            if (c == 9)
            {
                maximum += Health() * 0.15f;
                hp = Mathf.Min(maximum, hp + maximum * 0.35f);
            }
            if (c == 24) hp = maximum;
            if (c == 25) runGold += 50;
            if (c == 26) runBooks += 2;
            rewardIcon = CardIcon(c);
            boostId = c >= 6 && c < 12 ? c : -1;
            rewardY = CardTop(index) + (c >= 24 ? 70 : 57);
            rewardAge = 0;
            page = Field;
            safe = 1;
            levelRest = 6;
            axisX = axisY = 0;
            stick = false;
            if (level == 6) { Sound(39); Tell(awaken[WeaponId()] + "   覚醒！"); }
            else if (c < 24 && abilities[c] == 5) Sound(39);
            else Sound(15);
            Fx(2, px, py, 0, 0, 85, boostId >= 0 ? BoostColor() : 0xffdd66, 0.4f);
        }

        private void MineStep(float dt)
        {
            int found = -1;
            float best = 55;
            for (int i = 0; i < veinCount; i++)
            {
                if (exhausted[i]) continue;
                float d = Dist(px, py, veinsX[i], veinsY[i]);
                if (d <= best) { found = i; best = d; }
            }
            if (found != mining) progress = 0;
            mining = found;
            if (found < 0) return;
            face = px < veinsX[found] ? 1 : -1;
            int kind = rock[found];
            float previousProgress = progress;
            progress += dt * (gust > 0 ? 1.6f : 1) * (Wearing(2) ? 1.12f : 1) * (kind >= 15 ? 0.5f : 0.84f);
            if (Mathf.FloorToInt(previousProgress * 4) != Mathf.FloorToInt(progress * 4) && progress < 1)
            {
                Sound(24);
                Burst(veinsX[found], veinsY[found] - 5, mineralColors[kind], 6);
                quake = Mathf.Max(1.6f, quake);
            }
            if (progress < 1) return;
            bag[kind]++;
            ChargeSpirit(25);
            int affinity = kind % 5;
            if (mode != Mine && oreBuff[affinity] == 0)
            {
                oreBuff[affinity] = 1;
                Tell(oreNames[kind] + "   " + oreSpells[affinity] + "を獲得");
            }
            if (kind == 1) runIron++;
            else if (kind >= 15) runCores++;
            else runOther++;
            exhausted[found] = true;
            remaining--;
            haul = found;
            haulAge = 0;
            quake = kind >= 15 ? 5 : 3;
            if (remaining == 0)
            {
                harvestTime = 0.001f;
                StopForPassage();
            }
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
                if (harvestTime > 0 || cave == 3) return;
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
                if (mode == RelicHunt)
                {
                    if (HuntStep(dt)) return;
                }
                else if (mode == Escort)
                {
                    if (FreightStep(dt)) return;
                }
                else if (mode == Gates)
                {
                    if (GateStep(dt)) return;
                }
                else if (IsTrial())
                {
                    if (TrialStep()) return;
                }
                else if (mode != Practice)
                {
                    if (bossDead) { StartFall(); return; }
                    if (bossOut) return;
                    if (broken >= required && fuse < 0 && shockAge >= 0.48f)
                    {
                        if (floor % 5 == 0) NextStage();
                        else StartFall();
                        return;
                    }
                    if (!offered && broken < required && (clock > 18 || (trainingRun && broken >= 3)))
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
            Horde();
        }

        public void Tick(float dt)
        {
            if (launching) { LoadingStep(dt); return; }
            reveal = Mathf.Max(0, reveal - dt * 4);
            time += dt;
            MotionStep(dt);
            if (page == Offline) IdleStep(dt);
            if (page == Missions && prizeAge < 2) prizeAge += dt;
            if (page == Workshop || page == RingPage || page == Shop) smithAge += dt;
            if (page == Gear) { gearAge += dt; ScrollStep(dt); }
            pressTime -= dt;
            if (pressTime <= 0 && menuAction < 0) contact = -1;
            mergeTime = Mathf.Max(0, mergeTime - dt);
            toast = Mathf.Max(0, toast - dt);
            choiceLock -= dt;
            if (ride > 0)
            {
                if (page != Pause && page != Retreat) LiftStep(dt);
                return;
            }
            if (page == Result && returningHome) { HomecomingStep(dt); return; }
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
            if (mode == Gates && gateSeal > 0) { GateCrossing(dt); return; }
            if (passage > 0) { PassageStep(dt); return; }
            if (haulAge < 2) haulAge += dt;
            if (harvestTime > 0) { HarvestStep(dt); return; }
            if (fall > 0) { FallStep(dt); return; }
            if (hitStop > 0) { hitStop -= dt; return; }
            if (endSlow > 0)
            {
                Collect(dt, true);
                endSlow -= dt;
                boardTime += dt * 0.24f;
                for (int i = 0; i < effects.Length; i++)
                {
                    Effect f = effects[i];
                    f.left -= dt * 0.24f;
                    if (f.type == 1) { f.x += f.dx * dt * 0.24f; f.y += f.dy * dt * 0.24f; }
                }
                return;
            }
            levelRest -= dt;
            shockAge += dt;
            landing -= dt;
            if (cave == 0) chargeTime -= dt;
            elapsed += dt;
            if (mode == Gates && fierce && !bossDead) GateSurge(dt);
            else if (mode != RelicHunt && cave == 0 && !bossDead && !bossOut && (!StrataMode() || broken < required)) { sourceId = 31; Rockfall(dt); }
            if (hp <= 0) { Finish(false); return; }
            boardTime += dt;
            safe -= dt;
            beamTime -= dt;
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
                if (f.type == 3 || f.type >= 10) continue;
                f.x += f.dx * dt;
                f.y += f.dy * dt;
            }
            float distance = Dist(0, 0, axisX, axisY);
            float speed = (171 + (gust > 0 ? 28 : 0) + abilities[10] * 17 + (Wearing(5) ? 12 : 0)) * (mining < 0 ? 1 : 0.54f);
            moving = distance > 0.09f;
            float beforeX = px, beforeY = py;
            float vx = moving ? axisX * speed / Mathf.Max(1, distance) : 0;
            float vy = moving ? axisY * speed / Mathf.Max(1, distance) : 0;
            if (bossOut && !bossDead && cave == 0) TerrainStep(dt, vx, vy);
            else { px += vx * dt; py += vy * dt; }
            if (moving && Mathf.Abs(axisX) > 0.05f) face = axisX > 0 ? 1 : -1;
            WalkMap();
            px = Mathf.Clamp(px, cave > 0 ? 34 : -1004, cave > 0 ? 398 : 1436);
            py = Mathf.Clamp(py, cave > 0 ? 149 : -880, cave > 0 ? 696 : 1760);
            Travel(px - beforeX, py - beforeY, dt);
            hp = Mathf.Min(maximum, hp + abilities[11] * dt * maximum * 0.01f);
            Progress(dt);
            if (page != Field || fall > 0 || passage > 0 || harvestTime > 0 || (mode == Gates && gateSeal > 0)) return;
            CutSeam(dt);
            float power = Attack() * (1 + 0.18f * abilities[6]);
            IndexEnemies();
            SpiritStep(dt);
            if (mode == RelicHunt) RelicStep(dt);
            sourceId = WeaponId();
            if (reload <= 0 && cave != 3) Swing(power);
            if (cave == 3) return;
            ActiveFields(dt, power);
            for (int i = 0; i < 6; i++)
            {
                recharge[i] -= dt;
                int id = SlotSkill(i);
                if (id < 0 || abilities[id] == 0 || recharge[i] > 0) continue;
                int t = Closest(px, py, id == 1 ? 95 + 7 * abilities[id] : (id == 5 ? 180 : 470));
                if (t >= 0) Cast(id, abilities[id], power, t, i);
            }
            AdvanceShots(dt);
            for (int i = 0; i < enemies.Length; i++)
            {
                Enemy e = enemies[i];
                if (e.hp > 0) StepEnemy(e, i, dt);
            }
            if (hp <= 0) { Finish(cave == 2); return; }
            Collect(dt, bossDead || (StrataMode() && !bossOut && broken >= required && mode != Daily && mode != Gates && mode != Escort));
            if (xp >= needed && levelRest <= 0 && !bossDead && hp > 0 &&
                (!StrataMode() || (fuse < 0 && shockAge >= 0.68f && (broken < required || bossOut || mode == Daily || mode == Gates || mode == Escort)))) Offer();
        }
    }
}
