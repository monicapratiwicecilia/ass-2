using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Client HTTP Relay untuk sinkronisasi live dua arah antara Unity AR dan Dashboard Web
/// (http://kelompok32.202.10.47.91.sslip.io/pmi/telemetry.php).
/// Tidak mengirim angka suhu rektal maupun hasil klinis agar mode Hardcore Deduction tetap terjaga.
/// </summary>
public class WebTelemetryClient : MonoBehaviour
{
    public const string TelemetryBaseUrl = "http://kelompok32.202.10.47.91.sslip.io/pmi/telemetry.php";
    private const string PrefKeyRoom = "PMI_ROOM_KEY";
    private const string PrefKeyCase = "PMI_ACTIVE_CASE";
    private const float PollIntervalSeconds = 1.2f;

    private static WebTelemetryClient instance;
    public static WebTelemetryClient Instance
    {
        get
        {
            if (instance == null)
            {
                var existing = FindAnyObjectByType<WebTelemetryClient>();
                if (existing != null)
                {
                    instance = existing;
                }
                else
                {
                    var go = new GameObject("[WebTelemetryClient]");
                    instance = go.AddComponent<WebTelemetryClient>();
                    DontDestroyOnLoad(go);
                }
            }
            return instance;
        }
    }

    [Serializable]
    private class ConnectRequestPayload
    {
        public string tipe;
        public string room;
    }

    [Serializable]
    private class CaseChangePayload
    {
        public string tipe;
        public int kasus;
    }

    [Serializable]
    private class SlotInspectedPayload
    {
        public string tipe;
        public int kasus;
        public string slot;
        public long time;
    }

    [Serializable]
    private class TelemetryEventData
    {
        public string tipe;
        public string room;
        public int kasus;
        public string slot;
        public long time;
    }

    [Serializable]
    private class TelemetryEventItem
    {
        public long id;
        public long ts;
        public string dir;
        public TelemetryEventData data;
    }

    [Serializable]
    private class TelemetryPollResponse
    {
        public string status;
        public long now;
        public TelemetryEventItem[] events;
    }

    public string RoomKey { get; private set; } = "";
    public bool HasValidRoom => !string.IsNullOrEmpty(RoomKey) && !string.Equals(RoomKey, "LOCAL-BUS", StringComparison.OrdinalIgnoreCase);
    public bool IsHandshakeAccepted { get; private set; }
    public bool IsRelayReachable { get; private set; }
    public int SyncedCaseOneBased { get; private set; } // 0 = belum diset eksplisit, 1..7 = aktif

    public event Action<int> OnRemoteCaseChanged;
    public event Action<bool, string> OnConnectionStateChanged;

    private Coroutine pollCoroutine;
    private long lastSinceTs = -1;
    private long serverClockOffsetMs = 0;
    private readonly Dictionary<string, float> slotDebounce = new Dictionary<string, float>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void AutoBootstrap()
    {
        _ = Instance;
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        RoomKey = PlayerPrefs.GetString(PrefKeyRoom, "").Trim().ToUpperInvariant();
        if (HasValidRoom)
        {
            EnsurePollingStarted();
        }
    }

    public void EnsurePollingStarted()
    {
        RoomKey = PlayerPrefs.GetString(PrefKeyRoom, "").Trim().ToUpperInvariant();
        if (!HasValidRoom)
        {
            StopPolling();
            return;
        }

        if (pollCoroutine == null)
        {
            pollCoroutine = StartCoroutine(ConnectAndPollRoutine(sendConnectHandshake: false));
        }
    }

    public void PairRoom(string roomCode)
    {
        string normalized = (roomCode ?? "").Trim().ToUpperInvariant();
        RoomKey = normalized;
        PlayerPrefs.SetString(PrefKeyRoom, normalized);
        PlayerPrefs.Save();

        IsHandshakeAccepted = false;
        IsRelayReachable = false;
        lastSinceTs = -1;
        slotDebounce.Clear();

        if (pollCoroutine != null)
        {
            StopCoroutine(pollCoroutine);
            pollCoroutine = null;
        }

        if (!HasValidRoom)
        {
            OnConnectionStateChanged?.Invoke(false, "BELUM PAIRING");
            return;
        }

        OnConnectionStateChanged?.Invoke(false, "MENYAMBUNG...");
        pollCoroutine = StartCoroutine(ConnectAndPollRoutine(sendConnectHandshake: true));
    }

    public void DisconnectLocalOnly()
    {
        RoomKey = "LOCAL-BUS";
        PlayerPrefs.SetString(PrefKeyRoom, RoomKey);
        PlayerPrefs.Save();
        StopPolling();
        IsHandshakeAccepted = false;
        IsRelayReachable = false;
        OnConnectionStateChanged?.Invoke(false, "LOCAL-BUS");
    }

    public void StopPolling()
    {
        if (pollCoroutine != null)
        {
            StopCoroutine(pollCoroutine);
            pollCoroutine = null;
        }
    }

    public void MarkLocalCaseSelected(int caseNumOneBased, bool broadcastToWeb)
    {
        int clamped = Mathf.Clamp(caseNumOneBased, 1, 7);
        SyncedCaseOneBased = clamped;
        PlayerPrefs.SetInt(PrefKeyCase, clamped);
        PlayerPrefs.Save();

        if (broadcastToWeb && HasValidRoom)
        {
            string json = JsonUtility.ToJson(new CaseChangePayload
            {
                tipe = "GANTI_KASUS",
                kasus = clamped
            });
            StartCoroutine(PostTelemetryJson(json));
        }
    }

    public void SendSlotInspected(BodyRegion region, int caseNumOneBased)
    {
        string slot = MapRegionToWebSlot(region);
        SendSlotInspected(slot, caseNumOneBased);
    }

    public void SendSlotInspected(string webSlot, int caseNumOneBased)
    {
        if (!HasValidRoom || string.IsNullOrEmpty(webSlot)) return;

        float nowUnscaled = Time.unscaledTime;
        if (slotDebounce.TryGetValue(webSlot, out float lastSentAt) && (nowUnscaled - lastSentAt) < 0.6f)
        {
            return;
        }
        slotDebounce[webSlot] = nowUnscaled;

        int kasus = Mathf.Clamp(caseNumOneBased > 0 ? caseNumOneBased : PlayerPrefs.GetInt(PrefKeyCase, 1), 1, 7);
        long epochMs = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() + serverClockOffsetMs;

        string json = JsonUtility.ToJson(new SlotInspectedPayload
        {
            tipe = "SLOT_INSPECTED",
            kasus = kasus,
            slot = webSlot,
            time = epochMs
        });
        StartCoroutine(PostTelemetryJson(json));
    }

    public static string MapRegionToWebSlot(BodyRegion region)
    {
        switch (region)
        {
            case BodyRegion.Kepala:
                return "KEPALA";
            case BodyRegion.Perut:
                return "ABDOMEN";
            case BodyRegion.Pelvis:
                return "PELVIS";
            case BodyRegion.Dada:
            case BodyRegion.Punggung:
            case BodyRegion.Tungkai:
            default:
                return "DADA";
        }
    }

    private IEnumerator ConnectAndPollRoutine(bool sendConnectHandshake)
    {
        // Poll awal dengan since=0 untuk sinkronisasi waktu server & melewati event lama sebelum sesi ini
        yield return StartCoroutine(PollOnceCoroutine(isInitialSync: true));

        if (sendConnectHandshake && HasValidRoom)
        {
            string connectJson = JsonUtility.ToJson(new ConnectRequestPayload
            {
                tipe = "CONNECT_REQUEST",
                room = RoomKey
            });
            yield return StartCoroutine(PostTelemetryJson(connectJson));
        }

        while (HasValidRoom)
        {
            yield return new WaitForSecondsRealtime(PollIntervalSeconds);
            if (!HasValidRoom) break;
            yield return StartCoroutine(PollOnceCoroutine(isInitialSync: false));
        }

        pollCoroutine = null;
    }

    private IEnumerator PollOnceCoroutine(bool isInitialSync)
    {
        if (!HasValidRoom) yield break;

        long sinceParam = (isInitialSync || lastSinceTs < 0) ? 0 : lastSinceTs;
        string url = $"{TelemetryBaseUrl}?action=poll&target=mobile&room={UnityWebRequest.EscapeURL(RoomKey)}&since={sinceParam}";

        using (UnityWebRequest req = UnityWebRequest.Get(url))
        {
            req.timeout = 8;
            req.SetRequestHeader("Cache-Control", "no-store, no-cache");
            yield return req.SendWebRequest();

            if (req.result != UnityWebRequest.Result.Success)
            {
                IsRelayReachable = false;
                OnConnectionStateChanged?.Invoke(false, "OFFLINE // RETRY");
                yield break;
            }

            IsRelayReachable = true;
            string raw = req.downloadHandler != null ? req.downloadHandler.text : "";
            if (string.IsNullOrEmpty(raw)) yield break;

            TelemetryPollResponse resp = null;
            try
            {
                resp = JsonUtility.FromJson<TelemetryPollResponse>(raw);
            }
            catch (Exception e)
            {
                Debug.LogWarning("[WebTelemetryClient] JSON poll parse error: " + e.Message);
                yield break;
            }

            if (resp == null) yield break;

            if (resp.now > 0)
            {
                serverClockOffsetMs = resp.now - DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
            }

            if (isInitialSync)
            {
                long maxTs = resp.now;
                bool hadAccept = false;

                if (resp.events != null)
                {
                    foreach (var ev in resp.events)
                    {
                        if (ev == null) continue;
                        if (ev.ts > maxTs) maxTs = ev.ts;
                        if (ev.dir == "d2m" && ev.data != null && ev.data.tipe == "CONNECT_ACCEPT")
                        {
                            hadAccept = true;
                        }
                    }
                }

                lastSinceTs = maxTs > 0 ? maxTs : DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                if (hadAccept)
                {
                    IsHandshakeAccepted = true;
                    OnConnectionStateChanged?.Invoke(true, "TERHUBUNG");
                }
                else
                {
                    OnConnectionStateChanged?.Invoke(false, "SIAP RELAY");
                }
                yield break;
            }

            if (resp.events == null || resp.events.Length == 0)
            {
                yield break;
            }

            foreach (var ev in resp.events)
            {
                if (ev == null) continue;
                if (ev.ts > lastSinceTs) lastSinceTs = ev.ts;

                if (!string.Equals(ev.dir, "d2m", StringComparison.OrdinalIgnoreCase) || ev.data == null)
                    continue;

                if (ev.data.tipe == "CONNECT_ACCEPT")
                {
                    IsHandshakeAccepted = true;
                    OnConnectionStateChanged?.Invoke(true, "TERHUBUNG");
                }
                else if (ev.data.tipe == "GANTI_KASUS")
                {
                    IsHandshakeAccepted = true;
                    if (ev.data.kasus >= 1 && ev.data.kasus <= 7)
                    {
                        ApplyRemoteCase(ev.data.kasus);
                    }
                    OnConnectionStateChanged?.Invoke(true, "TERHUBUNG");
                }
            }
        }
    }

    private void ApplyRemoteCase(int caseNumOneBased)
    {
        int clamped = Mathf.Clamp(caseNumOneBased, 1, 7);
        SyncedCaseOneBased = clamped;
        PlayerPrefs.SetInt(PrefKeyCase, clamped);
        PlayerPrefs.Save();
        OnRemoteCaseChanged?.Invoke(clamped);
    }

    private IEnumerator PostTelemetryJson(string jsonBody)
    {
        if (!HasValidRoom || string.IsNullOrEmpty(jsonBody)) yield break;

        string url = $"{TelemetryBaseUrl}?room={UnityWebRequest.EscapeURL(RoomKey)}&dir=m2d";
        byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

        using (UnityWebRequest req = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST))
        {
            req.uploadHandler = new UploadHandlerRaw(bodyRaw);
            req.downloadHandler = new DownloadHandlerBuffer();
            req.timeout = 8;
            req.SetRequestHeader("Content-Type", "application/json");
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                IsRelayReachable = true;
                if (!IsHandshakeAccepted)
                {
                    OnConnectionStateChanged?.Invoke(false, "MENUNGGU LAPTOP");
                }
            }
            else
            {
                IsRelayReachable = false;
                Debug.LogWarning($"[WebTelemetryClient] POST gagal ({req.error}): {jsonBody}");
                OnConnectionStateChanged?.Invoke(false, "OFFLINE // GAGAL KIRIM");
            }
        }
    }
}
