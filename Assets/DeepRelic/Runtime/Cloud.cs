namespace DeepRelic
{
    public sealed partial class Expedition
    {
        public const int Cloud = 27, NewVault = 830, ReadVault = 831, WriteVault = 832, LoadVault = 833,
            EraseVault = 834, CopyCode = 835, RefreshVault = 836;
        private const int OpenCloud = 837, CloseCloud = 838, SignOut = 839, ShowCode = 840, ConfirmCloud = 841;
        public int cloudRequest = 0, cloudRevision = 0;
        public bool cloudBusy = false, pasteLogin = false;
        // Only the active host session holds a code. No account data is serialized into Journal.
        public string cloudCode = "";
        private int cloudPrompt = 0, cloudDepth = 0, cloudGold = 0, cloudLevel = 0;
        private bool showCloudCode = false;

        public void VaultReady(string code, int revision, Journal progress, bool created)
        {
            cloudCode = code;
            cloudRevision = revision;
            cloudDepth = progress.depth;
            cloudGold = progress.gold;
            cloudLevel = progress.playerLv;
            showCloudCode = created;
            cloudBusy = false;
            cloudRequest = 0;
            if (!created) Tell("クラウドを更新しました");
        }

        public void VaultClosed(bool deleted)
        {
            cloudCode = "";
            cloudRevision = cloudDepth = cloudGold = cloudLevel = 0;
            showCloudCode = cloudBusy = false;
            cloudRequest = 0;
            Tell(deleted ? "クラウドのデータを削除しました" : "ログアウトしました");
        }

        public void VaultDone(int status)
        {
            cloudRequest = 0;
            cloudBusy = false;
            if (status == 0) return;
            if (status == 200) Tell("コードをコピーしました");
            else if (status == 401) Tell("コードを確認してください");
            else if (status == 409) Tell("別の端末で更新済みです。再読込してください");
            else if (status == 429) Tell("時間をおいて再試行してください");
            else if (status == 422) Tell("セーブを確認してください");
            else if (status == 403) Tell("コードを手元に控えてください");
            else Tell("通信に失敗しました");
        }

        private bool CloudInput(int action)
        {
            if (action == OpenCloud && (page == Options || (page == Story && !replay && save.prologuePending)))
            {
                if (page == Story) automatic = false;
                page = Cloud;
                showCloudCode = false;
                cloudPrompt = 0;
                toast = 0;
                return true;
            }
            if (page != Cloud) return false;
            if (cloudBusy) return true;
            toast = 0;
            if (action == CloseCloud)
            {
                if (cloudPrompt != 0) cloudPrompt = 0;
                else { page = save.prologuePending ? Story : Options; showCloudCode = false; }
                return true;
            }
            if (save.prologuePending && (action == NewVault || action == EraseVault || action == WriteVault)) return true;
            if (action == ShowCode) { showCloudCode = !showCloudCode; return true; }
            if (action == NewVault || action == WriteVault || action == LoadVault || action == EraseVault || action == SignOut)
            {
                showCloudCode = false;
                cloudPrompt = action;
                return true;
            }
            if (action == ConfirmCloud && cloudPrompt != 0)
            {
                action = cloudPrompt;
                cloudPrompt = 0;
                if (action == SignOut) { VaultClosed(false); return true; }
            }
            if (action >= NewVault && action <= RefreshVault)
            {
                cloudBusy = true;
                cloudRequest = action;
            }
            return true;
        }

        private void CloudRow(float y, string title, int depth, int lv, int gold)
        {
            Panel(24, y, 384, 93, 0x778bd7, 0x273463);
            Label(title, 46, y + 23, 17, Gold, -1, 334);
            Label("地下 " + depth + " 階    Lv." + lv, 46, y + 62, 17, White, -1, 183);
            Tile(22, 254, y + 61, 33, 33);
            Label("" + gold, 384, y + 62, 17, White, 1, 108);
        }

        private void CloudScreen()
        {
            Header("アカウント連携");
            bool linked = cloudRevision > 0;
            Tile(612, 77, 141, 96, 96);
            Label(linked ? "ログイン中" : "ゲストプレイ", 141, 122, 21, Aqua, -1, 256);
            Label("コード式・手動同期", 141, 159, 15, Mist, -1, 256);
            CloudRow(203, "この端末", save.depth, save.playerLv, save.gold);
            if (linked) CloudRow(308, "クラウド" + "   #" + cloudRevision, cloudDepth, cloudLevel, cloudGold);
            else
            {
                Label("別の端末に冒険を引き継げます", 216, 344, 18, White, 0, 387);
                Label("ログイン後にセーブを選べます", 216, 377, 16, Mist, 0, 370);
            }
            if (cloudBusy)
            {
                Label("通信中", 216, 557, 23, Gold);
                return;
            }
            if (cloudPrompt != 0)
            {
                DismissOutside(CloseCloud, 15, 424, 402, 358);
                string prompt = cloudPrompt == NewVault ? "クラウドに新規登録しますか？" : cloudPrompt == WriteVault ? "クラウドを上書きしますか？" :
                    cloudPrompt == LoadVault ? "この端末のセーブを置き換えますか？" : cloudPrompt == EraseVault ? "クラウドのデータを削除しますか？" : "ログアウトしますか？";
                Label(prompt, 216, 464, 19, cloudPrompt == EraseVault ? Coral : Gold, 0, 393);
                Label(cloudPrompt == NewVault ? "進行状況を送信し、コードを発行します" :
                    cloudPrompt == LoadVault ? (save.prologuePending ? "冒険の続きをこの端末に復元します" : "現在の冒険で手動バックアップを上書きします") :
                    cloudPrompt == WriteVault ? "この端末の進行状況を送信します" : "この端末のセーブは残ります", 216, 521, 16, White, 0, 382);
                Label(cloudPrompt == EraseVault || cloudPrompt == WriteVault ? "この操作は取り消せません" : cloudPrompt == LoadVault ?
                    "この端末の設定は維持されます" : "コードをなくすと再ログインできません", 216, 563, 16, Coral, 0, 379);
                Button(ConfirmCloud, cloudPrompt == EraseVault ? "削除する" : "決定", 52, 621, 328, 70);
                Button(CloseCloud, "キャンセル", 52, 714, 328, 63, 2, 18);
                return;
            }
            if (!linked)
            {
                if (save.prologuePending) Label("引き継ぎコード", 216, 510, 19, Aqua, 0, 344);
                else Button(NewVault, "新規登録", 41, 470, 350, 74, 0, 21);
                Button(ReadVault, pasteLogin ? "コードを貼り付けてログイン" : "コードでログイン", 41, 568, 350, 74, 1, 21);
                Label("コードは他人に教えないでください", 216, 696, 16, Gold, 0, 385);
                Label("ブラウザやアプリを閉じるとログアウトします", 216, 735, 15, Mist, 0, 379);
                return;
            }
            Label(showCloudCode ? cloudCode : "コードは他人に教えないでください", 216, 460, 17, Gold, 0, 399);
            Button(ShowCode, showCloudCode ? "コードを隠す" : "コードを表示", 23, 486, 188, 53, 2, 16);
            Button(CopyCode, "コピー", 220, 486, 189, 53, 2, 16);
            Label("コードをなくすと再ログインできません", 216, 562, 14, Coral, 0, 391);
            if (save.prologuePending) Button(LoadVault, "端末に復元", 23, 589, 386, 64, 0, 18);
            else
            {
                Button(WriteVault, "クラウドに保存", 23, 589, 188, 64, 0, 17);
                Button(LoadVault, "端末に復元", 220, 589, 189, 64, 1, 17);
            }
            Button(RefreshVault, "再読込", 23, 670, 188, 55, 2, 16);
            Button(SignOut, "ログアウト", 220, 670, 189, 55, 2, 16);
            if (save.prologuePending) return;
            Label("クラウドのデータを削除", 216, 770, 15, Coral, 0, 389);
            Zone(EraseVault, 38, 742, 356, 55);
        }
    }
}
