using UnityEngine;
using UnityEngine.UI;

namespace DeepRelic
{
    // One atlas and a single UI mesh for sprites, effects and Japanese lettering.
    public sealed class RelicBoard : MaskableGraphic, IRelicInk
    {
        private Expedition model;
        private Texture atlas;
        private VertexHelper mesh;
        public override Texture mainTexture => atlas ? atlas : base.mainTexture;

        public void Attach(Expedition state, Texture sheet)
        {
            model = state;
            atlas = sheet;
            raycastTarget = false;
            SetAllDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (model == null || !atlas) return;
            mesh = vh;
            model.Paint(this);
            mesh = null;
        }

        public void Quad(float sx, float sy, float sw, float sh, float cx, float cy,
            float w, float h, float angle, int rgb, float opacity)
        {
            int start = mesh.currentVertCount;
            Color32 c = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb,
                (byte)(Mathf.Clamp01(opacity) * 255 + 0.5f));
            float co = Mathf.Cos(angle) * 0.5f;
            float si = Mathf.Sin(angle) * 0.5f;
            Vector3 center = new Vector3(cx - 216, 410 - cy, 0);
            Vector3 right = new Vector3(co * w, -si * w, 0);
            Vector3 down = new Vector3(-si * h, -co * h, 0);
            float left = sx / 2048, top = 1 - sy / 2048;
            float end = (sx + sw) / 2048, bottom = 1 - (sy + sh) / 2048;
            mesh.AddVert(center - right - down, c, new Vector2(left, top));
            mesh.AddVert(center + right - down, c, new Vector2(end, top));
            mesh.AddVert(center + right + down, c, new Vector2(end, bottom));
            mesh.AddVert(center - right + down, c, new Vector2(left, bottom));
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start + 2, start + 3, start);
        }
    }
}
