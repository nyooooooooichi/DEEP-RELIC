using UnityEngine;
using UnityEngine.UI;

namespace DeepRelic
{
    // Samples the exact UV region of the normal scrolling backdrop for each loose plate.
    public sealed class RelicRift : MaskableGraphic, IFloorInk
    {
        private Expedition model;
        private Texture field;
        private VertexHelper mesh;
        public override Texture mainTexture => field ? field : base.mainTexture;

        public void Sync(Expedition state, Texture image)
        {
            model = state;
            if (field != image)
            {
                field = image;
                SetMaterialDirty();
            }
            enabled = state.Shattering();
            if (enabled) SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (model == null || !field) return;
            mesh = vh;
            model.DrawRift(this);
            mesh = null;
        }

        public void Plate(float ax, float ay, float bx, float by, float cx, float cy,
            float x, float y, float rotation, float scaleX, float scaleY, float light)
        {
            Vector2 center = new Vector2((ax + bx + cx) / 3, (ay + by + cy) / 3);
            float co = Mathf.Cos(rotation), si = Mathf.Sin(rotation);
            Vector3 u = new Vector3(co, -si, 0) * scaleX;
            Vector3 v = new Vector3(-si, -co, 0) * scaleY;
            float chip = Mathf.Clamp01((1 - scaleX) * 9);
            Vector2 a = new Vector2(ax, ay), b = new Vector2(bx, by), c = new Vector2(cx, cy);
            for (int j = chip > 0 ? 0 : 1; j < 2; j++)
            {
                int start = mesh.currentVertCount;
                float tint = j == 0 ? .39f : 1;
                Color32 color = new Color(tint, tint, tint, light);
                Vector3 origin = new Vector3(x - 216, 410 - y - (j == 0 ? 10 * chip * scaleY : 0), 0);
                // Two points per corner. At rest adjacent vertices coincide.
                for (int i = 0; i < 6; i++)
                {
                    Vector2 pt = i == 0 ? Vector2.Lerp(a, b, .23f * chip) :
                                 i == 1 ? Vector2.Lerp(b, a, .12f * chip) :
                                 i == 2 ? Vector2.Lerp(b, c, .12f * chip) :
                                 i == 3 ? Vector2.Lerp(c, b, .29f * chip) :
                                 i == 4 ? Vector2.Lerp(c, a, .29f * chip) :
                                          Vector2.Lerp(a, c, .23f * chip);
                    float mx = Expedition.FloorInsetX, my = Expedition.FloorInsetY + model.menuPad;
                    Vector2 uv = new Vector2((pt.x - model.ParallaxX() + mx) / (432 + 2 * mx),
                        1 - (pt.y - model.ParallaxY() + my) / (820 + 2 * my));
                    mesh.AddVert(origin + (pt.x - center.x) * u + (pt.y - center.y) * v, color, uv);
                    if (i >= 2) mesh.AddTriangle(start, start + i - 1, start + i);
                }
            }
        }
    }
}
