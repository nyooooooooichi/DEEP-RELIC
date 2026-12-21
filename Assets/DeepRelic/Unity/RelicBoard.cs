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
            // Compose the original sprite sheet and the extra font strip once, even for
            // non-readable imported textures. The source texture remains untouched.
            Texture2D extra = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            extra.LoadImage(System.Convert.FromBase64String(Glyphs.BattleType));
            Texture2D combined = new Texture2D(2048, 2192, TextureFormat.RGBA32, false);
            RenderTexture previous = RenderTexture.active;
            RenderTexture copy = RenderTexture.GetTemporary(2048, 2048, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(sheet, copy);
                RenderTexture.active = copy;
                combined.ReadPixels(new Rect(0, 0, 2048, 2048), 0, 144, false);
                combined.SetPixels32(0, 0, 2048, 144, extra.GetPixels32());
                combined.Apply(false, true);
                atlas = combined;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(copy);
                Destroy(extra);
            }
            raycastTarget = false;
            SetAllDirty();
        }

        protected override void OnDestroy()
        {
            if (atlas) Destroy(atlas);
            base.OnDestroy();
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
            float left = sx / 2048, top = 1 - sy / 2192;
            float end = (sx + sw) / 2048, bottom = 1 - (sy + sh) / 2192;
            mesh.AddVert(center - right - down, c, new Vector2(left, top));
            mesh.AddVert(center + right - down, c, new Vector2(end, top));
            mesh.AddVert(center + right + down, c, new Vector2(end, bottom));
            mesh.AddVert(center - right + down, c, new Vector2(left, bottom));
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start + 2, start + 3, start);
        }
    }
}
