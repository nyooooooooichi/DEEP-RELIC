using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Networking;

namespace DeepRelic
{
    public sealed partial class RelicHost
    {
        private const string VaultUrl = "https://pomtaedcrzxbgpidmgic.supabase.co/functions/v1/relic-vault";

        [Serializable]
        private sealed class VaultMessage
        {
            public string op = "", key = "";
            public int revision = 0;
            public Journal progress = null;
            public bool deleted = false;
        }

        private static bool CodeFormat(string code)
        {
            return !string.IsNullOrEmpty(code) && Regex.IsMatch(code, "^[2-9A-HJ-NP-Z]{32}$");
        }

        private IEnumerator VaultRequest()
        {
            int action = model.cloudRequest;
            model.cloudRequest = 0;
            if (action == Expedition.CopyCode)
            {
                try
                {
                    GUIUtility.systemCopyBuffer = model.cloudCode;
                    model.VaultDone(200);
                }
                catch (Exception) { model.VaultDone(403); }
                yield break;
            }
            bool creating = action == Expedition.NewVault;
            string code = model.cloudCode;
            // Access the clipboard only in response to the explicit paste button.
            if (action == Expedition.ReadVault)
            {
                try { code = Regex.Replace(GUIUtility.systemCopyBuffer ?? "", @"[\s-]", "").ToUpperInvariant(); }
                catch (Exception) { code = ""; }
            }
            if (!creating && !CodeFormat(code)) { model.VaultDone(401); yield break; }
            var message = new VaultMessage
            {
                op = creating ? "create" : action == Expedition.WriteVault ? "write" : action == Expedition.EraseVault ? "delete" : "read",
                key = code, revision = model.cloudRevision
            };
            if (creating || action == Expedition.WriteVault)
            {
                if (!model.save.Valid() || model.save.prologuePending) { model.VaultDone(422); yield break; }
                model.save.savedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
                message.progress = model.save;
            }
            try
            {
                using (var request = new UnityWebRequest(VaultUrl, "POST"))
                {
                    request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(message)));
                    request.downloadHandler = new DownloadHandlerBuffer();
                    request.SetRequestHeader("Content-Type", "application/json");
                    request.timeout = 25;
                    request.redirectLimit = 0;
                    yield return request.SendWebRequest();
                    if (request.result != UnityWebRequest.Result.Success)
                    {
                        int status = (int)request.responseCode;
                        model.VaultDone(status >= 400 && status != 403 ? status : 503);
                        yield break;
                    }
                    VaultMessage response = null;
                    try { response = JsonUtility.FromJson<VaultMessage>(request.downloadHandler.text); }
                    catch (ArgumentException) { }
                    if (action == Expedition.EraseVault && response != null && response.deleted)
                    {
                        model.VaultClosed(true);
                        yield break;
                    }
                    if (response == null || response.revision < 1 || response.progress == null ||
                        response.progress.prologuePending || !response.progress.Valid() || (creating && !CodeFormat(response.key)))
                    {
                        model.VaultDone(422);
                        yield break;
                    }
                    if (action == Expedition.LoadVault)
                    {
                        if (response.revision != model.cloudRevision) { model.VaultDone(409); yield break; }
                        model.VaultDone(0);
                        model.storageRequest = Expedition.SwapSnapshot;
                        Snapshot(response.progress);
                    }
                    else model.VaultReady(creating ? response.key : code, response.revision, response.progress, creating);
                }
            }
            finally { if (model.cloudBusy) model.VaultDone(503); }
        }
    }
}
