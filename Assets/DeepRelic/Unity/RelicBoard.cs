using UnityEngine;
using UnityEngine.UI;

namespace DeepRelic
{
    // One atlas and a single UI mesh for sprites, effects and multilingual lettering.
    public sealed class RelicBoard : MaskableGraphic, IRelicInk
    {
        private const int AtlasWidth = 2048 + Expedition.StarWidth, AtlasHeight = Expedition.TrayTop + Expedition.TrayCell * 3;
        private Expedition model;
        private Texture atlas;
        private VertexHelper mesh;
        public override Texture mainTexture => atlas ? atlas : base.mainTexture;

        public void Attach(Expedition state, Texture sheet, Texture2D skills, Texture2D art, Texture2D guardians, Texture2D treasury, Texture2D ores, Texture2D stars,
            Texture2D logo, Texture2D rider)
        {
            model = state;
            // UVs count from the top. ReadPixels and SetPixels32 count from the bottom.
            Texture2D letters = Resources.Load<Texture2D>("DeepRelic/RelicType");
            Texture2D combined = new Texture2D(AtlasWidth, AtlasHeight, TextureFormat.RGBA32, false);
            RenderTexture previous = RenderTexture.active;
            RenderTexture copy = RenderTexture.GetTemporary(2048, 2048, 0, RenderTextureFormat.ARGB32);
            try
            {
                Graphics.Blit(sheet, copy);
                RenderTexture.active = copy;
                combined.ReadPixels(new Rect(0, 0, 2048, 2048), 0, AtlasHeight - 2048, false);
                int rows = (Glyphs.Characters.Length + Glyphs.Columns - 1) / Glyphs.Columns;
                if (!letters || !letters.isReadable || letters.width != Glyphs.Cell * Glyphs.Columns ||
                    letters.height != Glyphs.Cell * rows || Glyphs.Top + letters.height > 1808)
                    throw new System.InvalidOperationException("Invalid interface glyph sheet");
                combined.SetPixels32(0, AtlasHeight - Glyphs.Top - letters.height,
                    letters.width, letters.height, letters.GetPixels32());
                combined.SetPixels32(0, 0, treasury.width, treasury.height, treasury.GetPixels32());
                combined.SetPixels32(0, treasury.height, guardians.width, guardians.height, guardians.GetPixels32());
                combined.SetPixels32(0, guardians.height + treasury.height, art.width, art.height, art.GetPixels32());
                combined.SetPixels32(0, art.height + guardians.height + treasury.height, skills.width, skills.height, skills.GetPixels32());
                combined.SetPixels32(Expedition.OreLeft, AtlasHeight - Expedition.ArtTop - ores.height, ores.width, ores.height, ores.GetPixels32());
                combined.SetPixels32(2048, AtlasHeight - stars.height, stars.width, stars.height, stars.GetPixels32());
                InstallPixels(combined);
                InstallLanguages(combined);
                // The former 1000 × 238 title area is clear of the glyph rows and hero parts.
                combined.SetPixels32(2, AtlasHeight - 773 - logo.height, logo.width, logo.height, logo.GetPixels32());
                combined.SetPixels32(194, AtlasHeight - 773 - rider.height, rider.width, rider.height, rider.GetPixels32());
                Texture2D town = Resources.Load<Texture2D>("DeepRelic/Outpost");
                if (town == null || town.width != 480 || town.height != 576 || 3500 + town.height > AtlasHeight)
                    throw new System.InvalidOperationException("Invalid Outpost atlas");
                combined.SetPixels32(2048, AtlasHeight - 3500 - town.height, town.width, town.height, town.GetPixels32());
                Resources.UnloadAsset(town);
                combined.Apply(false, true);
                atlas = combined;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(copy);
                if (letters) Resources.UnloadAsset(letters);
            }
            raycastTarget = false;
            SetAllDirty();
        }

        [System.Serializable]
        private sealed class PixelArea
        {
            // Both rectangles start at the top left. Keep native UVs and combat pivots.
            public int x = 0, y = 0, w = 0, h = 0;
            public int u = 0, v = 0, dw = 0, dh = 0;
        }

        [System.Serializable]
        private sealed class PixelMap
        {
            public PixelArea[] tiles = null;
        }

        // Stamp once at startup. Upscale each sprite independently so the bilinear UI
        // sampler keeps the silhouettes crisp without changing how type is filtered.
        private static void InstallPixels(Texture2D combined)
        {
            Texture2D sheet = Resources.Load<Texture2D>("DeepRelic/PixelKit");
            TextAsset layout = Resources.Load<TextAsset>("DeepRelic/PixelLayout");
            try
            {
                PixelMap map = layout ? JsonUtility.FromJson<PixelMap>(layout.text) : null;
                if (!sheet || !sheet.isReadable || map?.tiles == null)
                {
                    Debug.LogWarning("Missing PixelKit or PixelLayout. Using the base sprites.");
                    return;
                }
                int width = sheet.width, height = sheet.height;
                foreach (PixelArea r in map.tiles)
                {
                    if (r == null || r.x < 0 || r.y < 0 || r.w < 1 || r.h < 1 ||
                        r.x > width - r.w || r.y > height - r.h ||
                        r.u < 0 || r.v < 0 || r.dw < 1 || r.dh < 1 ||
                        r.u > AtlasWidth - r.dw || r.v > AtlasHeight - r.dh)
                    {
                        Debug.LogWarning("Invalid PixelKit bounds. Using the base sprites.");
                        return;
                    }
                }
                Color32[] pixels = sheet.GetPixels32();
                var buffers = new System.Collections.Generic.Dictionary<int, Color32[]>();
                foreach (PixelArea r in map.tiles)
                {
                    int count = r.dw * r.dh;
                    if (!buffers.TryGetValue(count, out Color32[] stamp))
                    {
                        stamp = new Color32[count];
                        buffers.Add(count, stamp);
                    }
                    for (int j = 0; j < r.dh; j++)
                    {
                        int row = height - r.y - r.h + (2 * j + 1) * r.h / (2 * r.dh);
                        int start = row * width + r.x;
                        for (int i = 0; i < r.dw; i++)
                            stamp[j * r.dw + i] = pixels[start + (2 * i + 1) * r.w / (2 * r.dw)];
                    }
                    combined.SetPixels32(r.u, AtlasHeight - r.v - r.dh, r.dw, r.dh, stamp);
                }
            }
            finally
            {
                if (layout) Resources.UnloadAsset(layout);
                if (sheet) Resources.UnloadAsset(sheet);
            }
        }

        // The lower right of the combined texture is reserved for Hangul and
        // additional Han glyphs. This also works on phones without a CJK font.
        private static void InstallLanguages(Texture2D combined)
        {
            TextAsset words = Resources.Load<TextAsset>("DeepRelic/Words");
            TextAsset alphabet = Resources.Load<TextAsset>("DeepRelic/Alphabet");
            Texture2D font = Resources.Load<Texture2D>("DeepRelic/LanguageType");
            try
            {
                string chars = alphabet ? alphabet.text.TrimEnd('\r', '\n') : "";
                if (!words || chars.Length == 0 || !font || !font.isReadable || font.width > Expedition.StarWidth ||
                    font.width != TextCatalog.Columns * TextCatalog.Cell ||
                    font.height != (chars.Length + TextCatalog.Columns - 1) / TextCatalog.Columns * TextCatalog.Cell ||
                    font.height > 3500 - Expedition.StarHeight)
                {
                    Debug.LogError("Missing or invalid DEEP RELIC language resources.");
                    return;
                }
                TextCatalog.Load(words.text, chars);
                combined.SetPixels32(2048, AtlasHeight - Expedition.StarHeight - font.height,
                    font.width, font.height, font.GetPixels32());
            }
            finally
            {
                if (words) Resources.UnloadAsset(words);
                if (alphabet) Resources.UnloadAsset(alphabet);
                if (font) Resources.UnloadAsset(font);
            }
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
