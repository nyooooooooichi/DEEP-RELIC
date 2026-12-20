using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeepRelic
{
    public sealed class RelicHost : MonoBehaviour
    {
        private const string Key = "NOVA.DeepRelic.Playtest.v1";
        private const string Backup = Key + ".backup";
        private readonly Expedition model = new Expedition();
        private RectTransform playArea;
        private RelicBoard surface;
        private RawImage backdrop;
        private Texture arena, home, mine;
        private RelicSounds sounds;
        private float scale, accumulator;
        private Vector2 topLeft;
        private bool ready;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartGame()
        {
            string scene = SceneManager.GetActiveScene().name;
            if (scene != "MainGame" && scene != "SampleScene" && !string.IsNullOrEmpty(scene)) return;
            if (FindFirstObjectByType<RelicHost>() != null) return;
            new GameObject("DEEP RELIC", typeof(RectTransform), typeof(Canvas), typeof(RelicHost));
        }

        private static RectTransform Child(Transform parent, string title)
        {
            RectTransform r = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
            r.SetParent(parent, false);
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return r;
        }

        private static Journal Restore(string key)
        {
            if (!PlayerPrefs.HasKey(key)) return null;
            try
            {
                Journal data = JsonUtility.FromJson<Journal>(PlayerPrefs.GetString(key));
                return data != null && data.Valid() ? data : null;
            }
            catch (ArgumentException) { return null; }
        }

        private void Save()
        {
            if (!ready) return;
            model.save.savedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            if (Restore(Key) != null) PlayerPrefs.SetString(Backup, PlayerPrefs.GetString(Key));
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(model.save));
            PlayerPrefs.Save();
            model.changed = false;
        }

        private void Awake()
        {
            mine = Resources.Load<Texture2D>("DeepRelic/Cavern");
            home = Resources.Load<Texture2D>("DeepRelic/Sanctuary");
            arena = Resources.Load<Texture2D>("DeepRelic/Vault");
            Texture sheet = Resources.Load<Texture2D>("DeepRelic/Relics");
            if (!sheet || !home || !arena || !mine)
            {
                Debug.LogError("Missing DEEP RELIC texture(s) under Assets/Resources/DeepRelic.");
                enabled = false;
                return;
            }
            Canvas canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            Image margin = Child(transform, "Margins").gameObject.AddComponent<Image>();
            margin.color = new Color32(3, 11, 27, 255);
            margin.raycastTarget = false;
            playArea = Child(transform, "Portrait");
            playArea.anchorMin = playArea.anchorMax = new Vector2(0.5f, 0.5f);
            playArea.sizeDelta = new Vector2(432, 820);
            // Clip overshooting spell and particle effects to the playfield in landscape Game views.
            playArea.gameObject.AddComponent<RectMask2D>();
            backdrop = Child(playArea, "Location").gameObject.AddComponent<RawImage>();
            backdrop.raycastTarget = false;
            surface = Child(playArea, "Expedition").gameObject.AddComponent<RelicBoard>();
            sounds = gameObject.AddComponent<RelicSounds>();

            Journal data = Restore(Key) ?? Restore(Backup) ?? new Journal();
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int away = data.savedAt <= 0 ? 0 : (int)Math.Max(0L, Math.Min(1440L, (now - data.savedAt) / 60));
            model.Init(data, (int)(DateTime.UtcNow.Ticks % 2147483646L) + 1, away);
            surface.Attach(model, sheet);
            ready = true;
            if (model.changed || data.savedAt == 0) Save();
            Layout();
            Draw();
        }

        private void Layout()
        {
            Rect safe = Screen.safeArea;
            if (safe.width < 1 || safe.height < 1) safe = new Rect(0, 0, Screen.width, Screen.height);
            scale = Mathf.Max(0.01f, Mathf.Min(safe.width / 432, safe.height / 820));
            playArea.anchoredPosition = safe.center - new Vector2(Screen.width, Screen.height) * 0.5f;
            playArea.localScale = new Vector3(scale, scale, 1);
            topLeft = safe.center + new Vector2(-216, 410) * scale;
        }

        private void Pointer(int id, Vector2 pos, bool first, bool last)
        {
            float x = (pos.x - topLeft.x) / scale;
            float y = (topLeft.y - pos.y) / scale;
            if (first) model.Down(id, x, y);
            else if (last) model.Up(id);
            else model.Drag(id, x, y);
        }

        private void InputFrame()
        {
            if (Input.GetKeyDown(KeyCode.Escape)) model.Back();
            if (Input.touchCount > 0)
            {
                for (int i = 0; i < Input.touchCount; i++)
                {
                    Touch t = Input.GetTouch(i);
                    Pointer(t.fingerId, t.position, t.phase == TouchPhase.Began,
                        t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled);
                }
            }
            else if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
                Pointer(-2, Input.mousePosition, Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0));
#if UNITY_EDITOR
            if (model.page != Expedition.Field) return;
            if (!model.stick)
            {
                model.axisX = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
                model.axisY = (Input.GetKey(KeyCode.S) ? 1 : 0) - (Input.GetKey(KeyCode.W) ? 1 : 0);
            }
            if (Input.GetKeyDown(KeyCode.Space)) model.Dodge();
#endif
        }

        private void Draw()
        {
            backdrop.texture = model.IsBoard() ? (model.cave > 0 ? mine : arena) : home;
            surface.SetVerticesDirty();
        }

        private void Update()
        {
            Layout();
            InputFrame();
            accumulator += Mathf.Min(Time.unscaledDeltaTime, 0.12f);
            while (accumulator >= 1f / 60)
            {
                model.Tick(1f / 60);
                accumulator -= 1f / 60;
            }
            if (model.changed) Save();
            if (model.cue > 0 && model.save.sound) sounds.Play(model.cue);
            model.cue = 0;
            Draw();
        }

        private void OnApplicationPause(bool paused)
        {
            if (!ready || !paused) return;
            model.PauseGame();
            Save();
        }

        private void OnApplicationFocus(bool focus)
        {
            if (ready && !focus) model.PauseGame();
        }

        private void OnApplicationQuit() => Save();
    }
}
