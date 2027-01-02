using Mathf = DeepRelic.Calc;

namespace DeepRelic
{
    public sealed partial class Expedition
    {
        private const int OpenLanguage = 720, OpenDisplay = 721, OpenStorage = 722, ClosePreference = 723,
            SlideMusic = 724, SlideEffects = 725, SelectLanguage = 730, ToggleQuality = 740,
            ToggleRate = 741, ToggleFlash = 742, ToggleText = 743, ToggleNumbers = 744, ToggleStick = 745,
            SetSensitivity = 750, AskBackup = 755, AskRestore = 756, AskReset = 757, AcceptSetting = 758;
        private const int LanguageView = 1, DisplayView = 2, StorageView = 3,
            BackupPrompt = 4, RestorePrompt = 5, ResetPrompt = 6;
        private string[] languages = new string[] { "日本語", "English", "한국어", "简体中文", "繁體中文" };
        private int audioPointer = -1, audioRow = 0;
        public int preferenceView = 0, storageRequest = 0;
        public int backupDepth = 0, backupLevel = 0, backupGold = 0;
        public bool storageError = false;
        public const int WriteSnapshot = 1, SwapSnapshot = 2;

        // The mixer follows the thumb. Persist once when the gesture ends.
        private void SlideVolume(float x)
        {
            int level = Mathf.Clamp(Mathf.RoundToInt((x - 50) * 100 / 210), 0, 100);
            if (audioRow == SlideMusic)
            {
                save.musicMuted = level == 0;
                if (level > 0) save.musicLevel = level;
            }
            else
            {
                save.sound = level > 0;
                if (level > 0) save.effectsLevel = level;
                else ClearSounds();
            }
        }

        private void EndVolume(bool preview)
        {
            if (audioPointer == -1) return;
            audioPointer = -1;
            changed = true;
            if (preview && audioRow == SlideEffects) Sound(3);
        }

        private void ShowPreference(int view)
        {
            preferenceView = view;
            hitCount = 0;
            layoutPage = -1;
            toast = 0;
        }

        private bool PreferenceAction(int action)
        {
            if (action < OpenLanguage || action > AcceptSetting) return false;
            if (action == ClosePreference)
            {
                if (page == Story) reading = 0;
                ShowPreference(preferenceView >= BackupPrompt ? StorageView : 0);
                return true;
            }
            if (action == OpenLanguage) { ShowPreference(LanguageView); return true; }
            if (preferenceView == LanguageView && action >= SelectLanguage && action < SelectLanguage + 5)
            {
                save.language = action - SelectLanguage;
                changed = true;
                if (page == Story) reading = 0;
                ShowPreference(0);
                return true;
            }
            if (page != Options) return true;
            if (action == OpenDisplay) ShowPreference(DisplayView);
            if (action == OpenStorage) ShowPreference(StorageView);
            if (preferenceView == DisplayView && action >= ToggleQuality && action <= SetSensitivity + 2)
            {
                if (action == ToggleQuality) save.simpleArt = !save.simpleArt;
                if (action == ToggleRate) save.economy = !save.economy;
                if (action == ToggleFlash) save.reduceFlash = !save.reduceFlash;
                if (action == ToggleText) save.largeText = !save.largeText;
                if (action == ToggleNumbers) save.hideNumbers = !save.hideNumbers;
                if (action == ToggleStick) save.hideStick = !save.hideStick;
                if (action >= SetSensitivity) save.sensitivity = action - SetSensitivity;
                changed = true;
            }
            if (preferenceView == StorageView)
            {
                if (action == AskBackup) ShowPreference(BackupPrompt);
                if (action == AskRestore && backupDepth > 0) ShowPreference(RestorePrompt);
                if (action == AskReset) ShowPreference(ResetPrompt);
            }
            if (action == AcceptSetting && preferenceView >= BackupPrompt)
            {
                if (preferenceView == ResetPrompt)
                {
                    int language = save.language;
                    save.CopyPreferences(new Journal());
                    save.language = language;
                    changed = true;
                    ShowPreference(0);
                    Tell("設定を戻しました");
                }
                else
                {
                    storageRequest = preferenceView == BackupPrompt ? WriteSnapshot : SwapSnapshot;
                    ShowPreference(StorageView);
                }
            }
            return true;
        }

        public void ReportBackup(Journal copy)
        {
            backupDepth = copy == null ? 0 : copy.depth;
            backupLevel = copy == null ? 0 : copy.playerLv;
            backupGold = copy == null ? 0 : copy.gold;
        }

        public void FinishSnapshot(bool ok, Journal copy)
        {
            bool restore = storageRequest == SwapSnapshot;
            storageRequest = 0;
            if (!ok) { Tell("保存先を確認してください"); return; }
            ReportBackup(copy);
            if (restore)
            {
                page = Home;
                preferenceView = 0;
                layoutPage = -1;
                hitCount = 0;
            }
            Tell(restore ? "データを復元しました" : "バックアップを保存しました");
        }

        private void SettingPlate(float y, float h)
        {
            Rounded(22, y + 4, 388, h, 12, 0x0c1031);
            Rounded(22, y, 388, h, 12, 0x697ac6);
            Rounded(24, y + 2, 384, h - 4, 10, 0x283770);
            Rect(32, y + 3, 368, 2, 0x405698);
        }

        private void VolumeBar(bool music, float y)
        {
            bool on = music ? !save.musicMuted : save.sound;
            int level = on ? music ? save.musicLevel : save.effectsLevel : 0;
            int tint = on ? music ? Aqua : Gold : Mist;
            float x = 50 + level * 2.1f;
            SettingPlate(y, 68);
            Label(music ? "BGM" : "効果音", 46, y + 20, 17, White, -1, 140);
            Label("" + level + "%", 265, y + 20, 17, tint, 1, 71);
            Rounded(44, y + 39, 222, 14, 6, 0x0e163f);
            Rounded(48, y + 43, x - 46, 6, 3, tint);
            for (int i = 1; i < 4; i++) Rect(49 + i * 52.5f, y + 41, 2, 10, White, 0.5f);
            Medal(x, y + 46, 17, 0x0c1031);
            Medal(x, y + 46, 13, tint);
            Medal(x, y + 46, 6, White);
            Zone(music ? SlideMusic : SlideEffects, 31, y + 24, 247, 44);
            Button(music ? ChangeMusic : ChangeSound, on ? "ON" : "OFF", 289, y + 9, 105, 52, on ? 1 : 2, 17);
        }

        private void Settings()
        {
            if (preferenceView == LanguageView) { LanguageMenu(); return; }
            if (preferenceView == DisplayView) { DisplayMenu(); return; }
            if (preferenceView == StorageView) { StorageMenu(); return; }
            if (preferenceView >= BackupPrompt) { ConfirmSetting(); return; }
            Header("設定");
            VolumeBar(true, 84);
            VolumeBar(false, 160);
            SettingPlate(236, 64);
            Label("画面の揺れ", 46, 268, 17, White, -1, 218);
            Button(ChangeShake, save.shake ? "ON" : "OFF", 289, 243, 105, 52, save.shake ? 1 : 2, 17);
            MenuRow(OpenProfile, save.portrait, "プロフィール設定", 315);
            MenuRow(OpenRecord, BookArt, "探索記録", 397);
            SettingPlate(482, 70);
            Label("Language", 44, 517, 18, Gold, -1, 123);
            Label(languages[save.language], 341, 517, 19, White, 1, 152);
            Tile(Chevron, 373, 517, 21, 21);
            Zone(OpenLanguage, 22, 482, 388, 70);
            Button(OpenDisplay, "画面・操作", 22, 568, 189, 64, 1, 18);
            Button(OpenStorage, "セーブ管理", 221, 568, 189, 64, 1, 18);
            Button(OpenCloud, "アカウント連携", 22, 643, 388, 51, 1, 17);
            Button(ReadStory, "序章を読む", 22, 704, 189, 63, 2, 17);
            Button(BrowseHints, "探索のヒント", 221, 704, 189, 63, 2, 17);
            Label("NOVA studios    /    DEEP RELIC", 216, 792, 13, Mist);
        }

        private void LanguageMenu()
        {
            if (page == Story) Rect(0, 0, 432, 820, Dark, 0.84f);
            Header("Language");
            DismissOutside(ClosePreference, 22, 189, 388, 602);
            Tile(TomeArt, 216, 141, 86, 86);
            Label("言語を選択", 216, 211, 21, Gold, 0, 380);
            for (int i = 0; i < 5; i++)
            {
                float y = 247 + i * 92;
                bool on = i == save.language;
                SettingPlate(y, 78);
                Medal(61, y + 39, 11, on ? Gold : Rim);
                Label(languages[i], 101, y + 39, 23, on ? Gold : White, -1, 212);
                Tile(on ? CheckArt : Chevron, 366, y + 39, on ? 41 : 23, on ? 41 : 23);
                Zone(SelectLanguage + i, 22, y, 388, 78);
            }
            Button(ClosePreference, "戻る", 105, 726, 222, 60, 2);
        }

        private void SettingChoice(int action, float y, string title, string value, bool active)
        {
            SettingPlate(y, 69);
            Label(title, 46, y + 34, 17, White, -1, 194);
            Rounded(254, y + 11, 139, 47, 9, active ? 0x155f98 : 0x202858);
            Label(value, 323, y + 34, 17, active ? Aqua : Mist, 0, 121);
            Zone(action, 22, y, 388, 69);
        }

        private void DisplayMenu()
        {
            Header("画面・操作");
            SettingChoice(ToggleQuality, 92, "画質", save.simpleArt ? "軽量" : "標準", !save.simpleArt);
            SettingChoice(ToggleRate, 173, "フレームレート", save.economy ? "30 FPS" : "60 FPS", !save.economy);
            SettingChoice(ToggleFlash, 254, "点滅を抑える", save.reduceFlash ? "ON" : "OFF", save.reduceFlash);
            SettingChoice(ToggleText, 335, "文字サイズ", save.largeText ? "大きめ" : "標準", save.largeText);
            SettingChoice(ToggleNumbers, 416, "ダメージ表示", save.hideNumbers ? "OFF" : "ON", !save.hideNumbers);
            SettingChoice(ToggleStick, 497, "スティック表示", save.hideStick ? "OFF" : "ON", !save.hideStick);
            Label("移動感度", 216, 609, 19, Gold);
            Ornament(609, 72);
            for (int i = 0; i < 3; i++)
                Button(SetSensitivity + i, i == 0 ? "低速" : i == 1 ? "標準" : "高速",
                    22 + 132 * i, 644, 124, 61, save.sensitivity == i ? 0 : 2, 17);
            Label("軽量では装飾や光の粒を減らします", 216, 749, 15, Mist, 0, 380);
            Label("変更は自動で保存されます", 216, 781, 15, Aqua, 0, 375);
        }

        private void StorageMenu()
        {
            Header("セーブ管理");
            for (int i = 0; i < 2; i++)
            {
                bool manual = i == 1;
                float y = 102 + i * 151;
                SettingPlate(y, 134);
                Tile(manual ? ChestArt : save.portrait, 77, y + 68, 76, 76);
                Label(manual ? "バックアップ" : "現在のデータ", 135, y + 29, 18, Gold, -1, 247);
                if (manual && backupDepth == 0) Label("未作成", 135, y + 82, 17, Mist, -1);
                else
                {
                    Label("Lv." + (manual ? backupLevel : save.playerLv) + "   /   " + "地下 " + (manual ? backupDepth : save.depth) + " 階", 135, y + 66, 18, White, -1, 247);
                    Tile(22, 148, y + 101, 26, 26);
                    Label("" + (manual ? backupGold : save.gold), 169, y + 101, 16, Gold, -1, 204);
                }
            }
            Label(storageError ? "保存先を確認してください" : "この端末内に保存", 216, 424, 17, storageError ? Coral : Aqua, 0, 379);
            Button(AskBackup, "バックアップを作成", 31, 468, 370, 66, 1);
            if (backupDepth > 0) Button(AskRestore, "バックアップを復元", 31, 550, 370, 66, 0);
            else Label("バックアップはまだありません", 216, 580, 16, Mist, 0, 377);
            Line(38, 648, 394, 648, 2, Rim);
            Button(AskReset, "設定だけを初期化", 57, 681, 318, 60, 2, 17);
            Label("言語とゲームの進行はそのままです", 216, 770, 15, Mist, 0, 381);
        }

        private void ConfirmSetting()
        {
            bool reset = preferenceView == ResetPrompt, restore = preferenceView == RestorePrompt;
            Header("確認");
            DismissOutside(ClosePreference, 22, 326, 388, 380);
            Tile(reset ? AnvilArt : restore ? OpenArt : ChestArt, 216, 224, 150, 150);
            SettingPlate(326, 163);
            Label(reset ? "設定を初期化しますか？" : restore ? "データを復元しますか？" :
                backupDepth > 0 ? "バックアップを上書きしますか？" : "バックアップを作成しますか？", 216, 378, 20, Gold, 0, 362);
            Label(reset ? "言語とゲームの進行はそのままです" : restore ? "現在の進行とバックアップを交換します" :
                "現在の進行を端末内に保存します", 216, 439, 15, White, 0, 358);
            Button(AcceptSetting, reset ? "初期化" : restore ? "復元する" : "保存する", 62, 546, 308, 67, 0);
            Button(ClosePreference, "キャンセル", 62, 635, 308, 63, 2);
        }
    }
}
