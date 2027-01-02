using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // 1–3 open a cave, 4 returns to the same floor, 5 settles the expedition.
        public int passage = 0;
        public float harvestTime = 0, homeTime = 0;
        public bool returningHome = false;
        private float gateAge = 0, haulAge = 2;
        private int haul = -1;
        private const float DoorClosed = 0.57f, DoorOpen = 1.72f;

        private void ResetPassage()
        {
            passage = 0;
            homeTime = gateAge = harvestTime = 0;
            returningHome = false;
            haul = -1;
            haulAge = 2;
        }

        private void StopForPassage()
        {
            CancelPress();
            holding = -1;
            stick = false;
            axisX = axisY = 0;
            toast = quake = 0;
            hitCount = 0;
            mining = -1;
            progress = 0;
        }

        public void EnterCave(int kind)
        {
            if (kind < 1 || kind > 3 || page != Field || cave != 0 || passage != 0 || fuse >= 0 || fall > 0) return;
            StopForPassage();
            drilling = -1;
            portal = 0;
            passage = kind;
            gateAge = 0;
            if (kind == 1)
            {
                offered = true;
                Sound(18);
            }
            else
            {
                // The falling sequence or the challenge menu already covers the old view.
                LoadCave(kind);
                gateAge = DoorClosed;
                Sound(64);
            }
        }

        public void LeaveCave()
        {
            if (page != Field || cave == 0 || passage != 0) return;
            StopForPassage();
            harvestTime = 0;
            passage = cave == 1 ? 4 : 5;
            gateAge = 0;
            Sound(19);
        }

        private void PassageStep(float dt)
        {
            if (gateAge < DoorClosed) Collect(dt, true);
            float previous = gateAge;
            gateAge += dt;
            if (previous < DoorClosed && gateAge >= DoorClosed)
            {
                if (passage == 1) LoadCave(1);
                else if (passage == 4) ReturnToFloor();
                Sound(64);
            }
            if (passage == 5 && gateAge >= 1.12f)
            {
                Finish(true);
                reveal = 1;
                return;
            }
            if (gateAge < DoorOpen) return;
            passage = 0;
            hitCount = 0;
            layoutPage = -1;
            if (cave == 2) Tell("中央の専用素材を採掘しよう");
        }

        private void HarvestStep(float dt)
        {
            float prev = harvestTime;
            harvestTime += dt;
            boardTime += dt;
            if (prev < 0.33f && harvestTime >= 0.33f) Sound(65);
            if (harvestTime >= 1.62f) LeaveCave();
        }

        private void HomecomingStep(float dt)
        {
            float prev = homeTime;
            homeTime += dt;
            if (prev < 0.63f && homeTime >= 0.63f) Sound(67);
            if (prev < 1.27f && homeTime >= 1.27f) Sound(66);
            if (homeTime < 5.2f) return;
            // Finish already settled loot and unlocked this floor. No new run until StartRun.
            returningHome = false;
            Act(GoHome);
            ClearField();
            cave = 0;
            hitCount = 0;
            layoutPage = -1;
            reveal = 1;
            Tell("地下 " + floor + " 階から探索できます");
        }
    }
}
