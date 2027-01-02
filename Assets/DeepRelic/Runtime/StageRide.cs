using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Leave the source screen intact until the shaft doors completely cover it.
        // Simulations may still call Begin directly without a presentation step.
        public float ride = 0;
        private const float SealTime = 0.36f, BrakeTime = 1.94f, RideEnd = 2.64f;
        private int rideKind = 0, rideDepth = 1;
        private bool rideCarry = false, rideLesson = false;
        private float skippedTravel = 0;
        private float liftScale = 0, liftX = 0, liftY = 0;

        private void BoardLift(int kind, int depth, bool carry, bool lesson = false)
        {
            if (ride > 0) return;
            rideKind = kind;
            rideDepth = depth;
            rideCarry = carry;
            rideLesson = lesson;
            skippedTravel = 0;
            ride = 0.001f;
            CancelPress();
            holding = -1;
            stick = false;
            axisX = axisY = toast = reveal = 0;
            hitCount = 0;
            layoutPage = -1;
            Sound(33);
        }

        private void SkipRide()
        {
            // Ignore double taps from the initiating button. Keep the landing wipe.
            if (ride < 0.55f || ride >= BrakeTime) return;
            skippedTravel = 1 - Smooth((ride - SealTime) / (BrakeTime - SealTime));
            Sound(70);
            ride = BrakeTime;
        }

        private void LiftStep(float dt)
        {
            float prevRide = ride;
            ride += dt;
            if (prevRide < SealTime && ride >= SealTime)
            {
                Begin(rideKind, rideDepth, rideCarry);
                openingLesson = trainingRun = rideLesson;
                Sound(68);
            }
            for (int i = 0; i < 4; i++)
            {
                float clack = 0.73f + 0.27f * i;
                if (prevRide < clack && ride >= clack) Sound(69);
            }
            if (prevRide < BrakeTime && ride >= BrakeTime) Sound(70);
            if (ride < RideEnd) return;
            ride = uiAge = axisX = axisY = 0;
            layoutPage = -1;
            hitCount = 0;
            if (mode == Rush) Sound(20);
            if (!openingLesson)
            {
                Fx(2, px, py + 20, 0, 0, 75, LiftTint(), 0.46f);
                Burst(px, py + 20, Gold, 14);
            }
        }
    }
}
