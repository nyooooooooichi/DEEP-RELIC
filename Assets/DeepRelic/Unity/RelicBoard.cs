using UnityEngine;
using UnityEngine.UI;

namespace DeepRelic
{
    // One atlas and a single UI mesh for sprites, effects and Japanese lettering.
    public sealed class RelicBoard : MaskableGraphic, IRelicInk
    {
        private const int AtlasWidth = 2048 + Expedition.StarWidth, AtlasHeight = Expedition.TrayTop + Expedition.TrayCell * 3;
        private Expedition model;
        private Texture atlas;
        private VertexHelper mesh;
        public override Texture mainTexture => atlas ? atlas : base.mainTexture;

        public void Attach(Expedition state, Texture sheet, Texture2D skills, Texture2D art, Texture2D guardians, Texture2D treasury, Texture2D ores, Texture2D stars)
        {
            model = state;
            // UVs count from the top. ReadPixels and SetPixels32 count from the bottom.
            Texture2D extra = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            extra.LoadImage(System.Convert.FromBase64String(Glyphs.BattleType));
            Texture2D combined = new Texture2D(AtlasWidth, AtlasHeight, TextureFormat.RGBA32, false);
            RenderTexture previous = RenderTexture.active;
            RenderTexture copy = RenderTexture.GetTemporary(2048, 2048, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(sheet, copy);
                RenderTexture.active = copy;
                combined.ReadPixels(new Rect(0, 0, 2048, 2048), 0, extra.height + skills.height + art.height + guardians.height + treasury.height, false);
                combined.SetPixels32(0, skills.height + art.height + guardians.height + treasury.height, extra.width, extra.height, extra.GetPixels32());
                combined.SetPixels32(0, 0, treasury.width, treasury.height, treasury.GetPixels32());
                combined.SetPixels32(0, treasury.height, guardians.width, guardians.height, guardians.GetPixels32());
                combined.SetPixels32(0, guardians.height + treasury.height, art.width, art.height, art.GetPixels32());
                combined.SetPixels32(0, art.height + guardians.height + treasury.height, skills.width, skills.height, skills.GetPixels32());
                combined.SetPixels32(Expedition.OreLeft, AtlasHeight - Expedition.ArtTop - ores.height, ores.width, ores.height, ores.GetPixels32());
                combined.SetPixels32(2048, AtlasHeight - stars.height, stars.width, stars.height, stars.GetPixels32());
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

        private float clipTop, clipBottom;

        public void ClipY(float top, float bottom)
        {
            clipTop = top;
            clipBottom = bottom;
        }

        public void Quad(float sx, float sy, float sw, float sh, float cx, float cy,
            float w, float h, float angle, int rgb, float opacity)
        {
            if (clipBottom > clipTop)
            {
                // Inventory tiles are axis-aligned. Trim both the geometry and its atlas coordinates.
                float y = cy - h * 0.5f;
                float first = Mathf.Max(y, clipTop), last = Mathf.Min(y + h, clipBottom);
                if (last <= first) return;
                sy += (first - y) * sh / h;
                sh *= (last - first) / h;
                h = last - first;
                cy = (first + last) * 0.5f;
            }
            int start = mesh.currentVertCount;
            Color32 c = new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb,
                (byte)(Mathf.Clamp01(opacity) * 255 + 0.5f));
            float co = Mathf.Cos(angle) * 0.5f;
            float si = Mathf.Sin(angle) * 0.5f;
            Vector3 center = new Vector3(cx - 216, 410 - cy, 0);
            Vector3 right = new Vector3(co * w, -si * w, 0);
            Vector3 down = new Vector3(-si * h, -co * h, 0);
            float left = sx / AtlasWidth, top = 1 - sy / AtlasHeight;
            float end = (sx + sw) / AtlasWidth, bottom = 1 - (sy + sh) / AtlasHeight;
            mesh.AddVert(center - right - down, c, new Vector2(left, top));
            mesh.AddVert(center + right - down, c, new Vector2(end, top));
            mesh.AddVert(center + right + down, c, new Vector2(end, bottom));
            mesh.AddVert(center - right + down, c, new Vector2(left, bottom));
            mesh.AddTriangle(start, start + 1, start + 2);
            mesh.AddTriangle(start + 2, start + 3, start);
        }
    }
}
