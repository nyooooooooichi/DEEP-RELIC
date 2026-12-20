using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        // Atlas regions for hood, coat, collar, upper scarf, sleeve, glove,
        // trouser leg, boot and lower scarf. Each region has its own pivot.
        private int[] partLeft = new int[] { 1018, 1188, 1310, 1426, 1554, 1628, 1714, 1790, 1888 };
        private int[] partWidth = new int[] { 166, 118, 112, 124, 70, 82, 72, 93, 149 };
        private int[] partHeight = new int[] { 122, 124, 88, 73, 80, 66, 98, 84, 73 };

        // The pose has only one hand socket. Each attachment is defined by its image,
        // display size, normalized grip within that image and forward axis correction.
        private int[] heldArt = new int[] { 12, 13, 14, 21 };
        private float[] heldSize = new float[] { 38, 38, 36, 37 };
        private float[] gripU = new float[] { 0.277f, 0.360f, 0.215f, 0.335f };
        private float[] gripV = new float[] { 0.746f, 0.457f, 0.592f, 0.700f };
        private float[] gripRotation = new float[] { 0.79f, 2.73f, 0.13f, 1.067f };

        public float strideWeight = 0, forwardLean = 0, evadeTime = 0;
        private float aimTime = 0;
        private const float Cycle = 6.2831853f;

        private void ResetMotion()
        {
            walk = strideWeight = forwardLean = evadeTime = 0;
            strike = aimTime = 0;
            moving = false;
        }

        private void Travel(float dx, float dy, float dt, bool evading)
        {
            float distance = evading ? 0 : Dist(0, 0, dx, dy);
            float intensity = Mathf.Min(1, distance / (dt * 135));
            strideWeight += Mathf.Clamp(intensity - strideWeight, -dt * 10, dt * 12);
            forwardLean += Mathf.Clamp(Mathf.Clamp(dx / (dt * 145), -1, 1) - forwardLean, -dt * 12, dt * 12);
            // One pair of steps per 72 design units. A wall or a dodge contributes no stride.
            float direction = dx * VisualSide() < -Mathf.Abs(dy) * 0.5f ? -1 : 1;
            if (distance > 0) walk = (walk + Cycle + direction * distance * (Cycle / 72)) % Cycle;
            aimTime = Mathf.Max(0, aimTime - dt);
            evadeTime = Mathf.Max(0, evadeTime - dt);
        }

        private int VisualSide()
        {
            if (dash > 0 && Mathf.Abs(dashX) > 0.12f) return dashX > 0 ? 1 : -1;
            if ((strike > 0 || aimTime > 0) && mining < 0) return Mathf.Cos(tilt) >= 0 ? 1 : -1;
            return face;
        }

        private void Part(int id, int side, float x, float y, float w, float h, float angle, int color)
        {
            UiQuad(partLeft[id], 923, partWidth[id], partHeight[id],
                px + offsetX + side * x, py + offsetY + y, side * w, h, side * angle, color, 1);
        }

        // The upper arm and leg have their long axis along local +Y.
        private void Limb(int id, int side, float x, float y, float endX, float endY, float width, int color)
        {
            float length = Dist(x, y, endX, endY);
            float angle = Mathf.Atan2(x - endX, endY - y);
            Part(id, side, (x + endX) * 0.5f, (y + endY) * 0.5f, width, length + 5, angle, color);
        }

        private void Leg(int side, int layer, float phase, float weight, float rootY, float tuck, int color)
        {
            // Back foot lifts for the recovery half of the stride. Keep the loaded foot on the floor.
            float travel = Mathf.Cos(phase);
            float lift = Mathf.Max(0, -Mathf.Sin(phase));
            float hip = layer * 4.9f;
            float ankleX = layer * (6.8f - weight * 4.2f) + travel * 11.4f * weight + layer * tuck * 4;
            float ankleY = 21.4f - lift * 9 * weight - tuck * (layer > 0 ? 2 : 5);
            float kneeX = (ankleX + hip) * 0.5f + (1 + lift * 5 + travel * 2) * weight + tuck * 3;
            float kneeY = (ankleY + rootY + 11) * 0.5f;
            Limb(6, side, hip, rootY + 10, kneeX, kneeY + 3, 11, color);
            float pitch = (-travel * 0.39f + lift * 0.21f) * weight + tuck * 0.35f;
            Part(7, side, ankleX + 1.9f, ankleY + 1.4f, 15.3f, 12.7f, pitch, color);
        }

        private void Scarf(int id, int side, float x, float y, float length, float angle, int color)
        {
            // The attachment sits just inside the right edge of the cloth.
            float half = length * 0.437f;
            Part(id, side, x - half * Mathf.Cos(angle), y - half * Mathf.Sin(angle),
                length, length * (id == 3 ? 0.54f : 0.43f), angle, color);
        }

        private void Attach(int item, int side, float handX, float handY, float angle)
        {
            float rotation = angle + gripRotation[item];
            float size = heldSize[item];
            float dx = (0.5f - gripU[item]) * size;
            float dy = (0.5f - gripV[item]) * size;
            float x = handX + dx * Mathf.Cos(rotation) - dy * Mathf.Sin(rotation);
            float y = handY + dx * Mathf.Sin(rotation) + dy * Mathf.Cos(rotation);
            Tile(heldArt[item], px + side * x, py + y, side * size, size, 0xffffff, 1, side * rotation);
        }

        private void Hero()
        {
            // Only fixed-step simulation state drives the pose. Rendering, pause and card
            // selection cannot advance animation, consume random numbers or change hitboxes.
            bool lobby = lobbyScale > 0;
            bool demo = idleScale > 0;
            bool display = lobby || demo;
            bool digging = demo ? idleDigging : !lobby && mining >= 0;
            float impact = display ? 0 : Mathf.Clamp(hurt * 5, 0, 1);
            float tuck = display ? 0 : Mathf.Sin(Mathf.PI * Mathf.Clamp(evadeTime / 0.24f, 0, 1));
            float pace = demo ? (digging ? 0 : 1) : lobby ? 0 : strideWeight * (1 - tuck);
            float action = display ? 0 : Mathf.Clamp(strike / 0.15f, 0, 1);
            float aim = action * action * (3 - 2 * action);
            int side = demo ? idleSide : lobby ? 1 : VisualSide();
            float breath = Mathf.Sin((display ? time : boardTime) * 3.4f);
            float phase = demo ? idleAge * 13 : walk;
            float stride = Mathf.Cos(phase) * pace;
            float lift = Mathf.Sin(phase);
            float rootY = 0.9f * breath * (1 - pace) - lift * lift * pace * 3.5f + tuck * 3.2f + impact * 2;
            float lean = (demo ? (digging ? 0.25f : 0.85f) : forwardLean * side) * 0.17f + tuck * 0.43f + aim * 0.1f - impact * 0.26f;
            float rootX = 10 * lean;
            float neckX = rootX + 7 * lean;
            int front = impact > 0.52f ? 0xffa29d : 0xffffff;
            int back = impact > 0.52f ? 0xe28187 : 0xb6bcd9;

            Tile(34, px, py + 24, 50 - pace * 5, 15, Dark, 0.65f);
            Tile(36, px, py + 23, 57, 19, Aqua, 0.78f);
            Tile(35, px, py, 96, 96, 0x22fafa, 0.39f);
            if (!display && safe > 0) Tile(36, px, py, 72, 72, Aqua, 0.42f);

            float flutter = (display ? time : boardTime) * 6.5f + Mathf.Sin(phase) * 0.42f;
            float stream = pace * 0.57f + tuck * 0.81f;
            Scarf(8, side, neckX - 6, rootY + 1, 28, -0.64f + stream + 0.14f * Mathf.Sin(flutter - 1.4f), back);
            Scarf(3, side, neckX - 5, rootY, 27, -0.31f + stream * 0.77f + 0.15f * Mathf.Sin(flutter), front);

            Leg(side, 1, phase, pace, rootY, tuck, back);
            Leg(side, -1, phase + Mathf.PI, pace, rootY, tuck, front);
            Part(1, side, rootX, rootY + 7, 24, 23.5f, lean, front);

            float toolPhase = demo ? idleSwing : digging ? progress * Cycle * 3 : 0;
            float tool = digging ? 1 : 0;
            float pitch = Mathf.Atan2(Mathf.Sin(tilt), Mathf.Abs(Mathf.Cos(tilt)));
            float angle = -0.43f + 0.14f * stride + breath * 0.04f;
            angle += (pitch - angle) * aim;
            angle += 0.53f * tuck;
            if (digging) angle = -0.52f + 0.78f * Mathf.Cos(toolPhase);
            float handX = rootX + 18.2f + stride * 1.6f + 3.2f * aim - 2 * tuck;
            float handY = rootY + 8.4f + 1.2f * stride + 7 * Mathf.Sin(angle) - tool;
            Limb(4, side, rootX + 5, rootY + 3, handX - 1, handY, 10, back);

            Attach(digging ? 3 : save.weapon, side, handX, handY, angle);
            Part(5, side, handX, handY, 11.7f, 10.4f, angle + 0.24f, front);

            Part(2, side, neckX + 1, rootY - 0.8f, 25.5f, 13.6f, lean * 0.5f, front);
            float headNod = 0.035f * stride + 0.033f * breath + tool * 0.09f * Mathf.Cos(toolPhase);
            Part(0, side, neckX - 1.8f + lean * 4, rootY - 17.1f + 0.55f * breath,
                43, 31.6f, lean * 0.56f + headNod, front);

            // Counter-swing the free arm independently from the occupied hand.
            float elbowX = rootX - 11.5f + 5.6f * stride - 3 * tuck;
            float elbowY = rootY + 9.5f - 1.5f * pace;
            Limb(4, side, rootX - 7.3f, rootY + 2.4f, elbowX, elbowY, 10.3f, front);
            Part(5, side, elbowX + 0.8f + 4.2f * stride, elbowY + 3.3f - 2.7f * pace,
                11.7f, 10.8f, 0.87f - stride * 0.75f - aim * 0.5f, front);
            if (display) return;
            AttackEffects();
        }

        private void AttackEffects()
        {
            if (slash > 0)
            {
                float t = 1 - slash / 0.19f;
                Tile(39, px, py, 194, 189, 0x3ddcfe, 1 - t, tilt - 0.74f + t * 1.65f);
                Tile(39, px, py, 171, 164, 0xf7fff6, 1 - t, tilt - 0.49f + t * 1.41f);
            }
            if (strike > 0 && save.weapon > 0)
                Tile(37, px + 31 * Mathf.Cos(tilt), py + 31 * Mathf.Sin(tilt), 24, 24, Gold, strike * 5);
        }
    }
}
