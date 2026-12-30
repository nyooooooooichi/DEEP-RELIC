using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DeepRelic
{
    public sealed partial class RelicHost : MonoBehaviour
    {
        private const string Key = "NOVA.DeepRelic.Playtest.v1";
        private const string Backup = Key + ".backup";
        private const string Manual = Key + ".manual";
        private readonly Expedition model = new Expedition();
        private RectTransform playArea;
        private RelicBoard surface;
        private RelicRift rift;
        private RawImage backdrop, previous;
        private readonly Texture[] storyArt = new Texture[3];
        private Texture arena, home, mine, armory, amberMine, starGate;
        private RelicSounds sounds;
        private RelicMusic music;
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
                string json = PlayerPrefs.GetString(key);
                if (!json.Contains("\"version\"") || !json.Contains("\"depth\"")) return null;
                if (key == Manual && (!json.Contains("\"savedAt\"") || !json.Contains("\"stock\"") ||
                    !json.Contains("\"levels\"") || !json.Contains("\"copies\"") || !json.Contains("\"ranks\""))) return null;
                var data = new Journal();
                JsonUtility.FromJsonOverwrite(json, data);
                return data.Valid() ? data : null;
            }
            catch (ArgumentException) { return null; }
        }

        private void Save()
        {
            if (!ready) return;
            model.save.savedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            try
            {
                if (Restore(Key) != null) PlayerPrefs.SetString(Backup, PlayerPrefs.GetString(Key));
                PlayerPrefs.SetString(Key, JsonUtility.ToJson(model.save));
                PlayerPrefs.Save();
                model.storageError = false;
            }
            catch (PlayerPrefsException) { model.storageError = true; }
            model.changed = false;
        }

        private void Snapshot(Journal remote = null)
        {
            bool swap = model.storageRequest == Expedition.SwapSnapshot;
            Journal next = remote ?? (swap ? Restore(Manual) : null);
            if ((swap && (next == null || next.prologuePending)) || !model.save.Valid())
            {
                model.FinishSnapshot(false, null);
                return;
            }
            string previous = PlayerPrefs.GetString(Manual);
            string active = PlayerPrefs.GetString(Key);
            try
            {
                model.save.savedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                bool fresh = remote != null && model.save.prologuePending;
                if (!fresh) PlayerPrefs.SetString(Manual, JsonUtility.ToJson(model.save));
                Journal copy = Restore(Manual);
                if (copy == null && !fresh) throw new InvalidOperationException();
                if (swap)
                {
                    next.CopyPreferences(model.save);
                    next.idleSince = Math.Max(next.idleSince, model.save.idleSince);
                    next.savedAt = model.save.savedAt;
                    PlayerPrefs.SetString(Key, JsonUtility.ToJson(next));
                }
                PlayerPrefs.Save();
                if (swap)
                {
                    model.Init(next, model.seed, 0);
                    SyncClock();
                }
                model.storageError = false;
                model.FinishSnapshot(true, copy);
            }
            catch (Exception ex) when (ex is PlayerPrefsException || ex is InvalidOperationException)
            {
                try
                {
                    PlayerPrefs.SetString(Key, active);
                    if (previous.Length > 0) PlayerPrefs.SetString(Manual, previous);
                    else PlayerPrefs.DeleteKey(Manual);
                    PlayerPrefs.Save();
                }
                catch (PlayerPrefsException) { Debug.LogWarning("Unable to persist the previous save."); }
                model.storageError = true;
                model.FinishSnapshot(false, null);
            }
        }

        private Texture loadingArt;
        private bool sheetMissing;

        private void Awake()
        {
            Canvas canvas = GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            Image margin = Child(transform, "Margins").gameObject.AddComponent<Image>();
            margin.color = new Color32(3, 11, 27, 255);
            margin.raycastTarget = false;
            playArea = Child(transform, "Portrait");
            playArea.anchorMin = playArea.anchorMax = new Vector2(0.5f, 0.5f);
            playArea.sizeDelta = new Vector2(432, 820);
            playArea.gameObject.AddComponent<RectMask2D>();
            backdrop = Child(playArea, "Location").gameObject.AddComponent<RawImage>();
            backdrop.raycastTarget = false;
            rift = Child(playArea, "Splitting floor").gameObject.AddComponent<RelicRift>();
            rift.raycastTarget = false;
            rift.enabled = false;
            previous = Child(playArea, "Story dissolve").gameObject.AddComponent<RawImage>();
            previous.raycastTarget = false;
            previous.enabled = false;
            surface = Child(playArea, "Expedition").gameObject.AddComponent<RelicBoard>();
            music = gameObject.AddComponent<RelicMusic>();
            StartCoroutine(LoadGame());
        }

        private bool AttachArt()
        {
            Texture2D rail = Resources.Load<Texture2D>("DeepRelic/RailDepth");
            Texture2D logo = Resources.Load<Texture2D>("DeepRelic/RailLogo");
            Texture2D rider = Resources.Load<Texture2D>("DeepRelic/RailRider");
            Texture sheet = Resources.Load<Texture2D>("DeepRelic/Relics");
            Texture2D skills = Resources.Load<Texture2D>("DeepRelic/SkillIcons");
            Texture2D art = Resources.Load<Texture2D>("DeepRelic/CombatArt");
            Texture2D guardians = Resources.Load<Texture2D>("DeepRelic/Guardians");
            Texture2D treasury = Resources.Load<Texture2D>("DeepRelic/Treasury");
            Texture2D ores = Resources.Load<Texture2D>("DeepRelic/Ores");
            Texture2D stars = Resources.Load<Texture2D>("DeepRelic/Starfall");
            if (!rail || rail.width != 216 || rail.height != 432 ||
                !logo || !logo.isReadable || logo.width != 192 || logo.height != 106 ||
                !rider || !rider.isReadable || rider.width != 800 || rider.height != 160 ||
                !stars || !stars.isReadable || stars.width != Expedition.StarWidth || stars.height != Expedition.StarHeight ||
                !ores || !ores.isReadable || ores.width != Expedition.OreCell * 4 || ores.height != Expedition.OreCell * 5 ||
                !treasury || !treasury.isReadable || treasury.width != 2048 || treasury.height != Expedition.TrayCell * 3 ||
                !guardians || !guardians.isReadable || guardians.width != Expedition.GuardianCell * 9 ||
                guardians.height != Expedition.GuardianCell * 4 || !art || !art.isReadable || art.width != Expedition.ArtCell * 8 || art.height != Expedition.ArtCell * 3 ||
                !sheet || !skills || !skills.isReadable || skills.width != Expedition.SkillCell * Expedition.SkillCount ||
                skills.height != Expedition.SkillCell)
            {
                Debug.LogError("Check DeepRelic/Relics, RailDepth and readable RailLogo, RailRider, SkillIcons, CombatArt, Guardians, Ores, Treasury and Starfall textures.");
                sheetMissing = true;
                backdrop.enabled = false;
                return false;
            }
            sheetMissing = false;
            surface.Attach(model, sheet, skills, art, guardians, treasury, ores, stars, logo, rider);
            Resources.UnloadAsset(logo);
            Resources.UnloadAsset(rider);
            Resources.UnloadAsset(stars);
            Resources.UnloadAsset(ores);
            Resources.UnloadAsset(treasury);
            Resources.UnloadAsset(guardians);
            Resources.UnloadAsset(art);
            Resources.UnloadAsset(skills);
            loadingArt = rail;
            return true;
        }

        private System.Collections.IEnumerator LoadGame()
        {
            model.pasteLogin = true;
            model.StartLoading((int)(DateTime.UtcNow.Ticks % 3600));
            Layout();
            Journal data = Restore(Key) ?? Restore(Backup) ?? new Journal();
            model.save.CopyPreferences(data);
            model.ReportBackup(Restore(Manual));
            // A retry for a scene must not rebuild the full atlas or leave the old one on the GPU.
            if (!loadingArt && !AttachArt()) yield break;
            Draw();
            yield return null;

            string[] paths = { "DeepRelic/PixelTown", "DeepRelic/Vault", "DeepRelic/Cavern",
                "DeepRelic/Return", "DeepRelic/Lantern", "DeepRelic/Descent" };
            for (int i = 0; i < paths.Length; i++)
            {
                ResourceRequest request = Resources.LoadAsync<Texture2D>(paths[i]);
                while (!request.isDone)
                {
                    model.ReportLoad(i, request.progress);
                    yield return null;
                }
                Texture2D texture = request.asset as Texture2D;
                if (!texture)
                {
                    Debug.LogError("Missing DEEP RELIC texture at " + paths[i]);
                    model.FinishLoading(false);
                    yield break;
                }
                if (i == 0) home = texture;
                else if (i == 1) arena = texture;
                else if (i == 2) mine = texture;
                else storyArt[i - 3] = texture;
                model.ReportLoad(i + 1, 0);
            }

            ResourceRequest gearArt = Resources.LoadAsync<Texture2D>("DeepRelic/PixelForge");
            yield return gearArt;
            armory = gearArt.asset as Texture2D;
            ResourceRequest amber = Resources.LoadAsync<Texture2D>("DeepRelic/AmberMine");
            ResourceRequest gate = Resources.LoadAsync<Texture2D>("DeepRelic/StarGate");
            yield return amber;
            yield return gate;
            amberMine = amber.asset as Texture2D;
            starGate = gate.asset as Texture2D;
            if (!armory || !amberMine || !starGate)
            {
                model.FinishLoading(false);
                yield break;
            }
            // Do not touch the save until all required assets have been loaded.
            if (!sounds) sounds = gameObject.AddComponent<RelicSounds>();
            long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int away = data.savedAt <= 0 ? 0 : (int)Math.Max(0L, Math.Min(1440L, (now - data.savedAt) / 60));
            model.Init(data, (int)(DateTime.UtcNow.Ticks % 2147483646L) + 1, away);
            SyncClock();
            ready = true;
            if (model.changed || data.savedAt == 0) Save();
            model.FinishLoading(true);
        }

        // This fallback must not rely on the custom glyph atlas.
        private void OnGUI()
        {
            if (!sheetMissing) return;
            if (GUI.Button(new Rect(Screen.width / 2f - 120, Screen.height / 2f - 32, 240, 64),
                "DEEP RELIC  /  Retry loading")) StartCoroutine(LoadGame());
        }


        private void Layout()
        {
            Rect safe = Screen.safeArea;
            if (safe.width < 1 || safe.height < 1) safe = new Rect(0, 0, Screen.width, Screen.height);
            scale = Mathf.Max(0.01f, Mathf.Min(safe.width / 432, safe.height / 820));
            model.menuPad = model.MenuPadding(safe.height / scale);
            playArea.sizeDelta = new Vector2(432, 820 + 2 * model.menuPad);
            playArea.anchoredPosition = safe.center - new Vector2(Screen.width, Screen.height) * 0.5f;
            playArea.localScale = new Vector3(scale, scale, 1);
            topLeft = safe.center + new Vector2(-216, 410) * scale;
        }

        private void Pointer(int id, Vector2 pos, bool first, bool last)
        {
            float x = (pos.x - topLeft.x) / scale;
            float y = (topLeft.y - pos.y) / scale;
            if (first) model.Down(id, x, y);
            else if (last) { model.Drag(id, x, y); model.Up(id); }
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
                    if (t.phase == TouchPhase.Canceled) { model.CancelPointer(t.fingerId); continue; }
                    Pointer(t.fingerId, t.position, t.phase == TouchPhase.Began,
                        t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled);
                }
            }
            else if (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
                Pointer(-2, Input.mousePosition, Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0));
#if UNITY_EDITOR
            if (model.page == Expedition.Gear && Input.mouseScrollDelta.y != 0)
                model.ScrollRack((Input.mousePosition.x - topLeft.x) / scale, (topLeft.y - Input.mousePosition.y) / scale, -Input.mouseScrollDelta.y * 56);
            if (model.page != Expedition.Field) return;
            if (!model.stick)
            {
                model.axisX = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
                model.axisY = (Input.GetKey(KeyCode.S) ? 1 : 0) - (Input.GetKey(KeyCode.W) ? 1 : 0);
            }

#endif
        }

        private void Draw()
        {
            bool showArtwork = model.launching || model.page == Expedition.Guide;
            Texture next = showArtwork ? loadingArt : model.page == Expedition.Story ? storyArt[model.storyIndex]
                : model.page == Expedition.Offline ? (model.idleView == 2 && model.save.quickUsed == 3 ? arena : mine)
                : model.IsBoard() ? (model.cave > 0 ? mine : arena) : home;
            if (!showArtwork && model.IsBoard() && model.mode == Expedition.Escort)
            {
                Texture line = model.railLine == 1 ? starGate : model.railLine == 2 ? amberMine : arena;
                if (line) next = line;
            }
            if (!showArtwork && model.IsBoard() && model.mode == Expedition.Gates)
            {
                Texture chamber = model.gateKind == 3 ? starGate : model.gateKind == 2 ? mine : model.gateKind == 1 ? amberMine : arena;
                if (chamber) next = chamber;
            }
            if (!showArtwork && model.IsBoard() && model.IsTrial() && model.cave == 0)
            {
                Texture trial = model.mode == Expedition.Daily ? amberMine : starGate;
                if (trial) next = trial;
            }
            bool dressing = !model.launching && model.page == Expedition.Gear && armory != null;
            if (dressing) next = armory;
            float pad = model.menuPad;
            bool expand = !dressing && pad > 0;
            float crop = expand && !showArtwork ? 432 * pad / 820 : 0;
            float lift = dressing ? model.GearLift() : 0;
            backdrop.rectTransform.offsetMax = new Vector2(crop, expand ? 0 : -pad + lift);
            backdrop.rectTransform.offsetMin = new Vector2(-crop, expand ? 0 : pad + (dressing ? 388 : 0) + lift);
            if (model.IsBoard() && model.cave == 0)
            {
                Vector2 shift = new Vector2(model.ParallaxX(), -model.ParallaxY());
                backdrop.rectTransform.offsetMin += shift - new Vector2(89, 167);
                backdrop.rectTransform.offsetMax += shift + new Vector2(89, 167);
            }
            rift.Sync(model, arena);
            backdrop.enabled = next != null && !model.Shattering();
            backdrop.texture = next;
            float alpha = model.PreviousOpacity();
            previous.enabled = alpha > 0;
            if (alpha > 0)
            {
                previous.texture = storyArt[model.previousArt];
                previous.color = new Color(1, 1, 1, alpha);
            }
            surface.SetVerticesDirty();
        }

        private void SyncClock()
        {
            long stamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            model.SyncIdle(stamp, (int)((stamp + 32400L) / 86400L));
        }

        private void Update()
        {
            if (sheetMissing) return;
            if (ready) SyncClock();
            InputFrame();
            if (model.retryLaunch) StartCoroutine(LoadGame());
            accumulator += Mathf.Min(Time.unscaledDeltaTime, 0.12f);
            while (accumulator >= 1f / 60)
            {
                model.Tick(1f / 60);
                accumulator -= 1f / 60;
            }
            if (ready && model.cloudRequest != 0) StartCoroutine(VaultRequest());
            if (ready && model.storageRequest != 0) Snapshot();
            if (model.changed) Save();
            int target = model.save.economy ? 30 : 60;
            if (Application.targetFrameRate != target) Application.targetFrameRate = target;
            music.Sync(model);
            if (ready) sounds.Drain(model);
            else model.ClearSounds();
            Layout();
            Draw();
        }

        private void OnApplicationPause(bool paused)
        {
            model.idlePaused = paused || !Application.isFocused;
            if (!ready || !paused) return;
            model.PauseGame();
            Save();
        }

        private void OnApplicationFocus(bool focus)
        {
            model.idlePaused = !focus;
            if (ready && !focus) model.PauseGame();
        }

        private void OnApplicationQuit() => Save();
    }
}
