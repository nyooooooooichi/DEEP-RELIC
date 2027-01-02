using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Journal
    {
        // One best clear per region and technique. Older clears have no known loadout.
        public int[] artTimes = new int[18];
        public int lodgeSky = 0;

        public void InitArts()
        {
            if (artTimes == null || artTimes.Length != 18) artTimes = new int[18];
            for (int i = 0; i < 18; i++)
                artTimes[i] = (relicFull & (1 << Mathf.FloorToInt(i / 6f))) != 0 ?
                    Mathf.Clamp(artTimes[i], 0, 999999) : 0;
            if (!hasLodge || lodgeSky < 1 || lodgeSky > 3 || (relicFull & (1 << (lodgeSky - 1))) == 0) lodgeSky = 0;
        }
    }

    public sealed partial class Expedition
    {
        private const int ArtBook = 1000, ArtChoose = 1001, ArtPlan = 1007, ArtRegion = 1008;
        private int previewArt = 0, previewRegion = 0, plannedArt = -1;
        private int artUsed = -1, activeArt = -1, artBeat = 0;
        private float artDelay = 0, artX = 0, artY = 0, artRadius = 0, artStrength = 0;
        private bool artBest = false, newSky = false;
        private string[] artNames = new string[] { "氷輪三連", "炎の双輪", "凍雷の檻", "紅蓮雷", "氷山落とし", "流星砲" };
        private string[] artNotes = new string[] {
            "自分を中心に氷の輪が3回広がる", "炎の刃が回転し、移動しながら敵を斬る",
            "狙った場所に氷の雷を4回落とす", "敵を追って雷が5回連鎖する",
            "敵を引き寄せ、大きな氷の塊を落とす", "敵を狙って5発の隕石を降らせる" };
        private int[] artCount = new int[] { 3, 5, 4, 5, 1, 5 };
        private float[] artPeriod = new float[] { 0.39f, 0.36f, 0.45f, 0.31f, 1.1f, 0.42f };

        private int BoundArt()
        {
            return save.relicTool * 2 + (Rune(3) ? 1 : 0);
        }

        private int BookCount(int z)
        {
            int count = 0;
            for (int i = 0; i < 6; i++) if (save.artTimes[z * 6 + i] > 0) count++;
            return count;
        }

        private bool BookInput(int action)
        {
            if (action == ArtBook && relicPanel == 0)
            {
                previewRegion = region;
                previewArt = plannedArt >= 0 ? plannedArt : save.relicTool * 2;
                relicPanel = 5;
                return true;
            }
            if (relicPanel != 5 || action == RelicBack) return false;
            if (action >= ArtChoose && action < ArtChoose + 6) previewArt = action - ArtChoose;
            if (action >= ArtRegion && action < ArtRegion + 3) previewRegion = action - ArtRegion;
            if (action == ArtPlan && previewRegion < OpenRegions())
            {
                plannedArt = previewArt;
                save.relicTool = Mathf.FloorToInt(previewArt / 2f);
                region = previewRegion;
                changed = true;
                relicPanel = 0;
            }
            return true;
        }

        private void RememberArt(int seconds)
        {
            if (artUsed < 0 || seals != 3) return;
            int at = region * 6 + artUsed;
            artBest = save.artTimes[at] == 0 || seconds < save.artTimes[at];
            if (artBest) save.artTimes[at] = seconds;
        }

        private void StartArt(bool inDuel)
        {
            activeArt = BoundArt();
            if (inDuel) artUsed = activeArt;
            artBeat = 0;
            artStrength = Attack() * (1 + save.relicRanks[save.relicTool] * 0.08f) * (Rune(1) ? 1.4f : 1);
            artX = impactX;
            artY = impactY;
            AimArt();
        }

        private void AimArt()
        {
            artDelay = artPeriod[activeArt];
            if (activeArt < 2) { artX = px; artY = py; }
            else if (activeArt == 3 || activeArt == 5)
            {
                int mark = RelicTarget(px, py, 478, 0);
                if (mark >= 0) { artX = enemies[mark].x; artY = enemies[mark].y; }
            }
            artRadius = activeArt == 0 ? 129 + 54 * artBeat : activeArt == 1 ? 145 :
                activeArt == 2 ? 176 : activeArt == 3 ? 175 : activeArt == 4 ? 212 : 91;
            if (Rune(1)) artRadius *= 1.4f;
        }

        // Fire lightning re-acquires the closest live targets between strikes.
        private void ArcBeat()
        {
            float x = px, y = py;
            for (int n = 0; n < 3; n++)
            {
                int id = RelicTarget(x, y, n == 0 ? 478 : artRadius, n);
                if (id < 0) break;
                Enemy e = enemies[id];
                arcVictims[n] = id;
                Fx(3, x, y - 17, e.x, e.y, 5, 0xff9c41, 0.22f);
                RelicHit(id, artStrength * 0.74f);
                x = e.x; y = e.y;
            }
        }

        private void ArtStep(float dt)
        {
            if (activeArt < 0 || bossDead) return;
            if (activeArt < 2) { artX = px; artY = py; }
            artDelay -= dt;
            if (activeArt == 4 && artDelay > 0)
            {
                for (int j = 0; j < enemies.Length; j++)
                {
                    Enemy e = enemies[j];
                    if (e.hp <= 0 || e.boss || e.captain || Sheltered(e)) continue;
                    float d = Dist(e.x, e.y, artX, artY);
                    if (d <= 16 || d > artRadius * 1.35f) continue;
                    float pull = Mathf.Min(1, dt * 182 / d);
                    e.x += (artX - e.x) * pull;
                    e.y += (artY - e.y) * pull;
                }
            }
            if (artDelay > 0) return;
            int prior = sourceId;
            sourceId = RelicDamage;
            int tint = activeArt % 2 == 0 ? 0x68faff : 0xff9357;
            if (activeArt == 3) ArcBeat();
            else
            {
                float hit = activeArt == 0 ? 2.1f : activeArt == 1 ? 0.82f :
                    activeArt == 2 ? 1.65f : activeArt == 4 ? 8.4f : 1.1f;
                for (int j = 0; j < enemies.Length; j++)
                {
                    Enemy e = enemies[j];
                    if (e.hp > 0 && Dist(e.x, e.y, artX, artY) <= artRadius + e.radius)
                        RelicHit(j, hit * artStrength);
                }
                if (activeArt == 2) Fx(3, artX + 41, artY - 370, artX, artY, 8, tint, 0.23f);
                Fx(activeArt < 2 ? Blades : Impact, artX, artY, 0, 0, artRadius, tint, 0.28f);
                Burst(artX, artY, tint, activeArt == 4 ? 22 : 7);
            }
            sourceId = prior;
            if (artBeat == 0 || activeArt == 4) Sound(activeArt == 2 || activeArt == 3 ? 23 : 30);
            artBeat++;
            if (artBeat == artCount[activeArt] || bossDead) activeArt = -1;
            else AimArt();
        }
    }
}
