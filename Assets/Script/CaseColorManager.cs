using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum BodyRegion { Kepala, Dada, Perut, Pelvis, Punggung, Tungkai }
public enum LivorCondition { Memudar, Menetap, UjungTungkai }

[System.Serializable]
public class WoundSpot
{
    public Vector2 uv;
    [Range(0.005f, 0.5f)] public float radius = 0.03f;
    [Range(0f, 1f)] public float intensity = 0.9f;
    public bool useCustomColor = false;
    public Color customPrimary = new Color(0.4f, 0.1f, 0.4f);
    public Color customSecondary = new Color(0.9f, 0.7f, 0.6f);
    public int count = 1;                                  // jumlah titik
    [Range(0f, 0.3f)] public float scatter = 0f;           // luas area sebaran
    public BodyRegion region;

    [Header("Mode urat / pembuluh (marbling)")]
    public bool isVein = false;                            // centang untuk membuat jaring urat
    [Range(1, 12)] public int branches = 6;                // jumlah urat utama dari titik awal
    [Range(0.02f, 0.4f)] public float veinLength = 0.1f;   // panjang tiap urat
    [Range(0f, 1.5f)] public float veinWiggle = 0.8f;      // seberapa berkelok
    [Range(0f, 0.15f)] public float forkChance = 0.06f;    // peluang bercabang
}

// Gambar PNG transparan hasil lukisan (urat, keriput, kerak garam, dll)
[System.Serializable]
public class RegionOverlay
{
    public Texture2D texture;                 // PNG transparan, ukuran sama dengan Base Texture
    public BodyRegion region;                 // dibuka oleh kartu bagian ini
    [Range(0f, 1f)] public float opacity = 1f;
}

// Teks temuan per bagian tubuh (dipakai popup AR dan dashboard)
[System.Serializable]
public class RegionText
{
    public BodyRegion region;
    public string title;
    [TextArea(2, 6)] public string body;      // boleh pakai {temp} untuk suhu tubuh
}

[System.Serializable]
public class ForensicCase
{
    public string caseName;
    public Color primaryColor = new Color(0.4f, 0.1f, 0.4f);
    public Color secondaryColor = new Color(0.9f, 0.7f, 0.6f);
    public List<WoundSpot> spots = new List<WoundSpot>();
    public List<RegionOverlay> overlays = new List<RegionOverlay>();
    public bool useSkinTint = false;
    public Color skinTint = new Color(0.65f, 0.68f, 0.7f);
    [Range(0f, 1f)] public float tintStrength = 0.35f;
    public float bodyTemp = 37f;                           // suhu tubuh untuk termometer

    [TextArea(2, 6)] public string narrative;              // narasi TKP untuk kartu kasus
    public List<RegionText> texts = new List<RegionText>();
}

public class CaseColorManager : MonoBehaviour
{
    public Renderer bodyRenderer;
    public Texture2D baseTexture;       // harus Read/Write enabled
    public List<ForensicCase> forensicCases;

    [Header("Termometer")]
    public GameObject thermometer;      // objek Termometer (nonaktif di awal)
    public TMP_Text tempText;           // teks Angka (TextMeshPro 3D)
    public float startTemp = 37f;
    public float tempAnimSeconds = 2f;

    Material mat;
    Texture2D runtimeTex;
    int texId;

    int activeCase = -1;
    bool tintApplied;
    bool suppressRemoteSync;
    HashSet<BodyRegion> revealed = new HashSet<BodyRegion>();
    HashSet<BodyRegion> physicalScannedRegions = new HashSet<BodyRegion>();

    Color32[] paleSkinPixels;
    Color32[] preBlanchPixels;
    bool isDirectBlanchHolding;
    int directBx, directBy, directBw, directBh;
    float lastDirectAmount;
    float lastAppliedDirectAmount;
    Coroutine refillCoroutine;

    public int ActiveCase { get { return activeCase; } }

    // Untuk dashboard / script lain
    public event System.Action<int> OnCaseSelected;                          // indeks kasus
    public event System.Action<int, BodyRegion, string, string> OnFinding;   // kasus, bagian, judul, isi
    public event System.Action<int, BodyRegion> OnRegionInspected;           // kasus, bagian (termasuk re-inspeksi)
    public event System.Action<int, BodyRegion> OnPhysicalActionCardScanned; // kartu fisik tindakan discan Vuforia
    public event System.Action<float> OnDirectBlanchProgress;                // 0..1 saat menekan body 3D
    public event System.Action<LivorCondition, bool> OnDirectBlanchEnded;    // kondisi, selesai 3 detik

    public static BodyRegion NormalizeScanRegion(BodyRegion region)
    {
        if (region == BodyRegion.Punggung || region == BodyRegion.Tungkai) return BodyRegion.Dada;
        return region;
    }

    public void NotifyPhysicalActionCardScanned(BodyRegion region)
    {
        if (activeCase < 0) return;
        BodyRegion norm = NormalizeScanRegion(region);
        physicalScannedRegions.Add(norm);
        if (OnPhysicalActionCardScanned != null) OnPhysicalActionCardScanned(activeCase, norm);
    }

    public bool IsRegionPhysicallyScanned(BodyRegion region)
    {
        return activeCase >= 0 && physicalScannedRegions.Contains(NormalizeScanRegion(region));
    }

    public LivorCondition GetLivorCondition(int caseIndex)
    {
        switch (caseIndex)
        {
            case 1: // CS-02 Gudang Pabrik (> 8 jam)
            case 2: // CS-03 Kebun Terbuka (> 18-24 jam)
                return LivorCondition.Menetap;
            case 5: // CS-06 Gantung Diri (ujung tungkai)
                return LivorCondition.UjungTungkai;
            default: // CS-01, CS-04, CS-05, CS-07 (< 8 jam)
                return LivorCondition.Memudar;
        }
    }

    public LivorCondition CurrentLivorCondition
    {
        get { return activeCase >= 0 ? GetLivorCondition(activeCase) : LivorCondition.Memudar; }
    }

    public string GetCaseName()
    {
        return activeCase >= 0 ? forensicCases[activeCase].caseName : "";
    }

    public string GetNarrative()
    {
        return activeCase >= 0 ? forensicCases[activeCase].narrative : "";
    }

    public bool TryGetText(BodyRegion region, out string title, out string body)
    {
        title = ""; body = "";
        if (activeCase < 0) return false;
        var c = forensicCases[activeCase];
        foreach (var t in c.texts)
        {
            if (t.region != region) continue;
            title = t.title;
            body = (t.body ?? "").Replace("{temp}", c.bodyTemp.ToString("F1"));
            return true;
        }
        return false;
    }

    // Klik titik tiga di komponen ini > "Isi teks contoh Kasus 2 dan 3" (di Edit mode)
    [ContextMenu("Isi teks contoh Kasus 2 dan 3")]
    void FillSampleTexts()
    {
        if (forensicCases == null || forensicCases.Count < 3) return;

        var k2 = forensicCases[1];
        k2.narrative = "Gudang pabrik tua. Suhu ruangan 33 °C. Korban memakai jaket tebal, berat badan 55 kg.";
        SetText(k2, BodyRegion.Kepala, "Pemeriksaan Kepala",
            "Wajah tampak merah gelap kusam dan sedikit bengkak (kongesti vena) akibat darah menumpuk di area kepala.");
        SetText(k2, BodyRegion.Dada, "Pemeriksaan Dada",
            "Lebam ungu pekat di dada depan. Saat ditekan, lebam tetap menetap.");
        SetText(k2, BodyRegion.Perut, "Pemeriksaan Perut",
            "Lebam ungu pekat di perut depan, searah dengan posisi telungkup.");
        SetText(k2, BodyRegion.Pelvis, "Suhu Tubuh",
            "Suhu tubuh {temp} °C. Penurunan suhu lambat karena jaket tebal menahan panas.");

        var k3 = forensicCases[2];
        k3.narrative = "Kebun terbuka. Suhu lingkungan 24 °C. Korban berbaju normal, berat badan 75 kg. Perkiraan kematian sekitar 24 jam.";
        SetText(k3, BodyRegion.Kepala, "Pemeriksaan Kepala",
            "Wajah tampak mulai mengalami perubahan warna akibat pembusukan awal.");
        SetText(k3, BodyRegion.Dada, "Pemeriksaan Dada",
            "Pola pembuluh vena hijau kehitaman (marbling) menyebar di dada. Lebam punggung ungu gelap kehitaman.");
        SetText(k3, BodyRegion.Perut, "Pemeriksaan Perut",
            "Bercak hijau lumut di perut kanan bawah (area sekum), tanda pembusukan awal.");
        SetText(k3, BodyRegion.Pelvis, "Suhu Tubuh",
            "Suhu tubuh {temp} °C, sudah mendekati suhu lingkungan.");

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }

    void SetText(ForensicCase c, BodyRegion region, string title, string body)
    {
        foreach (var t in c.texts)
            if (t.region == region) { t.title = title; t.body = body; return; }
        c.texts.Add(new RegionText { region = region, title = title, body = body });
    }
    public float CurrentBodyTemp
    {
        get { return activeCase >= 0 ? forensicCases[activeCase].bodyTemp : startTemp; }
    }

    void Awake()
    {
        mat = bodyRenderer.material; // instance material
        texId = mat.HasProperty("_BaseMap")
            ? Shader.PropertyToID("_BaseMap")    // URP
            : Shader.PropertyToID("_MainTex");   // Built-in
        EnsureBodyCollider();
        ResetSkin();
        if (thermometer) thermometer.SetActive(false);
    }

    void Start()
    {
        var net = WebTelemetryClient.Instance;
        net.OnRemoteCaseChanged += HandleRemoteCaseChanged;
        net.EnsurePollingStarted();
        // Sengaja tidak langsung mengaktifkan kasus saat Start():
        // Pemain tetap harus scan Kartu Kasus fisik di AR terlebih dahulu.
    }

    void OnDestroy()
    {
        var net = FindAnyObjectByType<WebTelemetryClient>();
        if (net != null)
        {
            net.OnRemoteCaseChanged -= HandleRemoteCaseChanged;
        }
    }

    void HandleRemoteCaseChanged(int caseNumOneBased)
    {
        // Hanya ikut ganti kasus dari web jika sesi kasus sudah dimulai lewat scan kartu fisik
        if (activeCase < 0) return;
        int idx = caseNumOneBased - 1;
        if (idx >= 0 && idx < forensicCases.Count)
        {
            SetActiveCaseFromRemote(idx);
        }
    }

    public void SetActiveCaseFromRemote(int index)
    {
        suppressRemoteSync = true;
        try
        {
            SetActiveCase(index);
        }
        finally
        {
            suppressRemoteSync = false;
        }
    }

    void EnsureBodyCollider()
    {
        if (bodyRenderer == null) return;
        if (bodyRenderer.GetComponent<Collider>() != null) return;

        var mf = bodyRenderer.GetComponent<MeshFilter>();
        if (mf != null && mf.sharedMesh != null)
        {
            var mc = bodyRenderer.gameObject.AddComponent<MeshCollider>();
            mc.sharedMesh = mf.sharedMesh;
            mc.convex = false;
        }
        else
        {
            bodyRenderer.gameObject.AddComponent<BoxCollider>();
        }
    }

    public void ResetSkin()
    {
        runtimeTex = new Texture2D(baseTexture.width, baseTexture.height,
                                   TextureFormat.RGBA32, false);
        runtimeTex.SetPixels32(baseTexture.GetPixels32());
        runtimeTex.Apply();
        paleSkinPixels = runtimeTex.GetPixels32();
        preBlanchPixels = null;
        isDirectBlanchHolding = false;
        mat.SetTexture(texId, runtimeTex);
    }

    // Tampilkan semua temuan satu kasus sekaligus (untuk tes cepat)
    public void ShowCase(int index)
    {
        if (index < 0 || index >= forensicCases.Count) return;
        ResetSkin();
        var c = forensicCases[index];
        if (c.useSkinTint) ApplyTint(c.skinTint, c.tintStrength);
        foreach (var o in c.overlays) ApplyOverlay(o);
        foreach (var s in c.spots) PaintScattered(s, c);
        runtimeTex.Apply();
    }

    // Dipanggil saat kartu KASUS discan
    public void SetActiveCase(int index)
    {
        if (index < 0 || index >= forensicCases.Count) return;
        if (index == activeCase) return;      // kasus sama, jangan reset

        activeCase = index;
        revealed.Clear();
        physicalScannedRegions.Clear();
        tintApplied = false;
        ResetSkin();

        StopAllCoroutines();
        refillCoroutine = null;
        preBlanchPixels = null;
        isDirectBlanchHolding = false;
        if (thermometer) thermometer.SetActive(false);

        // Pucat keseluruhan langsung terlihat begitu kasus dipilih
        var c = forensicCases[index];
        if (c.useSkinTint)
        {
            ApplyTint(c.skinTint, c.tintStrength);
            runtimeTex.Apply();
            tintApplied = true;
        }

        if (OnCaseSelected != null) OnCaseSelected(index);
        if (!suppressRemoteSync)
        {
            WebTelemetryClient.Instance.MarkLocalCaseSelected(index + 1, broadcastToWeb: true);
        }
    }

    // Dipanggil saat kartu TINDAKAN discan
    public void RevealRegion(BodyRegion region)
    {
        if (activeCase < 0) return;           // belum scan kasus

        var c = forensicCases[activeCase];

        // Kartu pelvis = termometer (selalu aktifkan & animasikan tiap discan)
        if (region == BodyRegion.Pelvis && thermometer)
        {
            thermometer.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(AnimateTemp(startTemp, c.bodyTemp));
        }

        if (OnRegionInspected != null) OnRegionInspected(activeCase, region);

        if (!revealed.Add(region)) return;    // bagian ini sudah dibuka teksturnya

        if (c.useSkinTint && !tintApplied)
        {
            ApplyTint(c.skinTint, c.tintStrength);
            tintApplied = true;
        }

        // Overlay lukisan dulu, bercak di atasnya
        foreach (var o in c.overlays)
            if (o.region == region || (region == BodyRegion.Dada && (o.region == BodyRegion.Punggung || o.region == BodyRegion.Tungkai))) ApplyOverlay(o);

        foreach (var s in c.spots)
            if (s.region == region || (region == BodyRegion.Dada && (s.region == BodyRegion.Punggung || s.region == BodyRegion.Tungkai))) PaintScattered(s, c);

        runtimeTex.Apply();

        string ft, fb;
        if (OnFinding != null && TryGetText(region, out ft, out fb))
            OnFinding(activeCase, region, ft, fb);
    }

    IEnumerator AnimateTemp(float from, float to)
    {
        float t = 0f;
        while (t < tempAnimSeconds)
        {
            t += Time.deltaTime;
            float v = Mathf.Lerp(from, to, t / tempAnimSeconds);
            if (tempText) tempText.text = v.ToString("F1") + " °C";
            yield return null;
        }
        if (tempText) tempText.text = to.ToString("F1") + " °C";
    }

    void ApplyOverlay(RegionOverlay o)
    {
        if (o == null || o.texture == null) return;

        if (o.texture.width != runtimeTex.width || o.texture.height != runtimeTex.height)
        {
            Debug.LogWarning("Overlay '" + o.texture.name + "' ukurannya (" + o.texture.width + "x" +
                o.texture.height + ") beda dengan Base Texture (" + runtimeTex.width + "x" +
                runtimeTex.height + "). Samakan ukurannya.");
            return;
        }

        var basePx = runtimeTex.GetPixels32();
        var ovPx = o.texture.GetPixels32();
        for (int i = 0; i < basePx.Length; i++)
        {
            float a = (ovPx[i].a / 255f) * o.opacity;
            if (a <= 0f) continue;
            basePx[i] = Color.Lerp((Color)basePx[i], (Color)ovPx[i], a);
        }
        runtimeTex.SetPixels32(basePx);
    }

    void PaintSpot(WoundSpot s, ForensicCase c)
    {
        int w = runtimeTex.width, h = runtimeTex.height;
        int cx = Mathf.RoundToInt(s.uv.x * w);
        int cy = Mathf.RoundToInt(s.uv.y * h);
        int r = Mathf.RoundToInt(s.radius * w);

        Color p = s.useCustomColor ? s.customPrimary : c.primaryColor;
        Color sc = s.useCustomColor ? s.customSecondary : c.secondaryColor;

        for (int y = Mathf.Max(0, cy - r); y < Mathf.Min(h, cy + r); y++)
        for (int x = Mathf.Max(0, cx - r); x < Mathf.Min(w, cx + r); x++)
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
            if (d > r) continue;
            float t = d / r;                              // 0 tengah, 1 tepi
            Color wound = Color.Lerp(p, sc, t);
            float a = (1f - t) * (1f - t) * s.intensity;  // memudar halus
            runtimeTex.SetPixel(x, y, Color.Lerp(runtimeTex.GetPixel(x, y), wound, a));
        }
    }

    // ---------- Urat / pembuluh darah ----------
    void PaintVeins(WoundSpot s, ForensicCase c)
    {
        var rng = new System.Random(s.uv.GetHashCode()); // hasil selalu sama tiap scan
        const int steps = 40;
        for (int b = 0; b < s.branches; b++)
        {
            float startAng = (float)(rng.NextDouble() * Mathf.PI * 2);
            WalkVein(s, c, s.uv, startAng, steps, s.veinLength / steps, rng, 0);
        }
    }

    void WalkVein(WoundSpot s, ForensicCase c, Vector2 pos, float ang,
                  int steps, float stepLen, System.Random rng, int depth)
    {
        // Makin dalam cabangnya, makin tipis
        float rScale = depth == 0 ? 1f : (depth == 1 ? 0.65f : 0.4f);

        for (int i = 0; i < steps; i++)
        {
            ang += (float)(rng.NextDouble() - 0.5) * s.veinWiggle;
            pos += new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * stepLen;

            // Memudar di ujung urat
            float fade = 1f - (float)i / steps * 0.6f;

            PaintSpot(new WoundSpot
            {
                uv = pos,
                radius = Mathf.Max(0.0008f, s.radius * rScale),
                intensity = s.intensity * fade,
                useCustomColor = s.useCustomColor,
                customPrimary = s.customPrimary,
                customSecondary = s.customSecondary,
                region = s.region
            }, c);

            if (depth < 2 && rng.NextDouble() < s.forkChance)
            {
                float side = rng.NextDouble() < 0.5 ? -1f : 1f;
                float forkAng = ang + side * (0.5f + (float)rng.NextDouble() * 0.6f);
                WalkVein(s, c, pos, forkAng, steps / 2, stepLen, rng, depth + 1);
            }
        }
    }

    void ApplyTint(Color tint, float strength)
    {
        var px = runtimeTex.GetPixels32();
        for (int i = 0; i < px.Length; i++)
            px[i] = Color.Lerp((Color)px[i], tint, strength);
        runtimeTex.SetPixels32(px);
        paleSkinPixels = px;
    }

    // ---------- Simulasi Uji Tekan Lebam (Blanch Test 3D) ----------
    public void PrepareRegionalBlanch()
    {
        if (activeCase < 0 || runtimeTex == null) return;
        RestorePreBlanchSnapshotIfNeeded();
        RevealRegion(BodyRegion.Dada);
        preBlanchPixels = runtimeTex.GetPixels32();
    }

    public void SetRegionalBlanchAmount(float amount01)
    {
        if (activeCase < 0 || runtimeTex == null || preBlanchPixels == null || paleSkinPixels == null) return;
        if (GetLivorCondition(activeCase) != LivorCondition.Memudar) return;

        var c = forensicCases[activeCase];
        int w = runtimeTex.width;
        int h = runtimeTex.height;
        float amt = Mathf.Clamp01(amount01) * 0.88f;

        foreach (var s in c.spots)
        {
            if (s.isVein || s.useCustomColor) continue;
            if (s.region != BodyRegion.Dada && s.region != BodyRegion.Punggung) continue;

            int cx = Mathf.RoundToInt(s.uv.x * w);
            int cy = Mathf.RoundToInt(s.uv.y * h);
            int r = Mathf.Max(8, Mathf.RoundToInt(s.radius * w));
            ApplyBlanchDisk(cx, cy, r, w, h, amt);
        }
        runtimeTex.Apply(false);
    }

    public void FinishRegionalBlanchAndRefill(float duration = 2.6f)
    {
        if (activeCase < 0 || GetLivorCondition(activeCase) != LivorCondition.Memudar)
        {
            RestorePreBlanchSnapshotIfNeeded();
            return;
        }
        if (refillCoroutine != null) StopCoroutine(refillCoroutine);
        refillCoroutine = StartCoroutine(AnimateRegionalRefill(duration));
    }

    IEnumerator AnimateRegionalRefill(float duration)
    {
        if (activeCase < 0 || GetLivorCondition(activeCase) != LivorCondition.Memudar)
        {
            preBlanchPixels = null;
            refillCoroutine = null;
            yield break;
        }

        // Tahan kondisi pucat sejenak setelah uji tekan selesai agar terlihat jelas sebelum re-fill
        yield return new WaitForSeconds(0.9f);

        float el = 0f;
        float stepWait = 0.06f;
        while (el < duration && preBlanchPixels != null)
        {
            el += stepWait;
            float remaining = Mathf.Clamp01(1f - (el / duration));
            SetRegionalBlanchAmount(remaining);
            yield return new WaitForSeconds(stepWait);
        }
        RestorePreBlanchSnapshotIfNeeded();
    }

    public void BeginDirectBlanchHold(Vector2 uv)
    {
        if (activeCase < 0 || runtimeTex == null) return;
        RestorePreBlanchSnapshotIfNeeded();
        RevealRegion(BodyRegion.Dada);

        preBlanchPixels = runtimeTex.GetPixels32();
        isDirectBlanchHolding = true;
        lastDirectAmount = 0f;
        lastAppliedDirectAmount = -1f;

        int w = runtimeTex.width;
        int h = runtimeTex.height;
        int cx = Mathf.RoundToInt(uv.x * w);
        int cy = Mathf.RoundToInt(uv.y * h);
        int r = Mathf.Max(22, Mathf.RoundToInt(0.095f * w));

        directBx = Mathf.Max(0, cx - r);
        directBy = Mathf.Max(0, cy - r);
        int maxX = Mathf.Min(w, cx + r);
        int maxY = Mathf.Min(h, cy + r);
        directBw = Mathf.Max(0, maxX - directBx);
        directBh = Mathf.Max(0, maxY - directBy);
    }

    public void UpdateDirectBlanchHold(Vector2 uv, float progress01)
    {
        if (!isDirectBlanchHolding || activeCase < 0 || runtimeTex == null || preBlanchPixels == null || paleSkinPixels == null) return;

        float p = Mathf.Clamp01(progress01);
        lastDirectAmount = p;
        if (OnDirectBlanchProgress != null) OnDirectBlanchProgress(p);

        if (GetLivorCondition(activeCase) != LivorCondition.Memudar) return;
        if (lastAppliedDirectAmount >= 0f && p < 1f && Mathf.Abs(p - lastAppliedDirectAmount) < 0.04f) return;
        lastAppliedDirectAmount = p;

        int w = runtimeTex.width;
        int h = runtimeTex.height;
        int cx = Mathf.RoundToInt(uv.x * w);
        int cy = Mathf.RoundToInt(uv.y * h);
        int r = Mathf.Max(22, Mathf.RoundToInt(0.095f * w));

        ApplyBlanchDisk(cx, cy, r, w, h, p * 0.94f);
        runtimeTex.Apply(false);
    }

    public void EndDirectBlanchHold(Vector2 uv, bool completedThreeSeconds)
    {
        if (!isDirectBlanchHolding) return;
        isDirectBlanchHolding = false;

        LivorCondition cond = CurrentLivorCondition;
        if (OnDirectBlanchEnded != null) OnDirectBlanchEnded(cond, completedThreeSeconds);

        if (cond == LivorCondition.Memudar && lastDirectAmount > 0.05f && directBw > 0 && directBh > 0)
        {
            if (refillCoroutine != null) StopCoroutine(refillCoroutine);
            refillCoroutine = StartCoroutine(AnimateDirectRefill(uv, lastDirectAmount, 2.6f));
        }
        else
        {
            RestorePreBlanchSnapshotIfNeeded();
        }
    }

    IEnumerator AnimateDirectRefill(Vector2 uv, float startAmount, float duration)
    {
        int w = runtimeTex.width;
        int h = runtimeTex.height;
        int cx = Mathf.RoundToInt(uv.x * w);
        int cy = Mathf.RoundToInt(uv.y * h);
        int r = Mathf.Max(22, Mathf.RoundToInt(0.095f * w));

        yield return new WaitForSeconds(0.75f);

        float el = 0f;
        float stepWait = 0.06f;
        while (el < duration && preBlanchPixels != null)
        {
            el += stepWait;
            float remain = Mathf.Clamp01(1f - (el / duration)) * startAmount;
            ApplyBlanchDisk(cx, cy, r, w, h, remain * 0.94f);
            runtimeTex.Apply(false);
            yield return new WaitForSeconds(stepWait);
        }
        RestorePreBlanchSnapshotIfNeeded();
        refillCoroutine = null;
    }

    void ApplyBlanchDisk(int cx, int cy, int r, int texW, int texH, float strength)
    {
        int x0 = Mathf.Max(0, cx - r);
        int y0 = Mathf.Max(0, cy - r);
        int x1 = Mathf.Min(texW, cx + r);
        int y1 = Mathf.Min(texH, cy + r);
        int bw = x1 - x0;
        int bh = y1 - y0;
        if (bw <= 0 || bh <= 0) return;

        Color32 blanchWhite = new Color32(246, 240, 236, 255);
        Color32[] block = new Color32[bw * bh];
        for (int ly = 0; ly < bh; ly++)
        {
            int py = y0 + ly;
            int rowOff = py * texW;
            int outOff = ly * bw;
            for (int lx = 0; lx < bw; lx++)
            {
                int px = x0 + lx;
                int srcIdx = rowOff + px;
                Color32 orig = preBlanchPixels[srcIdx];
                float dx = px - cx;
                float dy = py - cy;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > r)
                {
                    block[outOff + lx] = orig;
                    continue;
                }
                float t = 1f - (d / r);
                float falloff = t * t * (3f - 2f * t); // smoothstep agar pinggir halus
                Color32 pale = Color32.Lerp(paleSkinPixels[srcIdx], blanchWhite, 0.55f);
                block[outOff + lx] = Color32.Lerp(orig, pale, strength * falloff);
            }
        }
        runtimeTex.SetPixels32(x0, y0, bw, bh, block);
    }

    void RestorePreBlanchSnapshotIfNeeded()
    {
        if (refillCoroutine != null)
        {
            StopCoroutine(refillCoroutine);
            refillCoroutine = null;
        }
        if (preBlanchPixels != null && runtimeTex != null)
        {
            runtimeTex.SetPixels32(preBlanchPixels);
            runtimeTex.Apply(false);
            preBlanchPixels = null;
        }
    }

    void PaintScattered(WoundSpot s, ForensicCase c)
    {
        if (s.isVein) { PaintVeins(s, c); return; }
        if (s.count <= 1) { PaintSpot(s, c); return; }

        var rng = new System.Random(s.uv.GetHashCode()); // hasil selalu sama tiap scan
        for (int i = 0; i < s.count; i++)
        {
            float ang = (float)(rng.NextDouble() * Mathf.PI * 2);
            float rad = Mathf.Sqrt((float)rng.NextDouble()) * s.scatter;
            var dot = new WoundSpot
            {
                uv = s.uv + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * rad,
                radius = s.radius,
                intensity = s.intensity,
                useCustomColor = s.useCustomColor,
                customPrimary = s.customPrimary,
                customSecondary = s.customSecondary,
                region = s.region
            };
            PaintSpot(dot, c);
        }
    }
}
