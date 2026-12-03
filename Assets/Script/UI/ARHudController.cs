using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ARHudController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject quickManualModal;
    public GameObject reticleHUD;

    [Header("Buttons (Core Navigation)")]
    public Button backToMenuButton;
    public Button openManualButton;
    public Button closeManualButton;

    [Header("Top Header Bar (Figma AR)")]
    public TMP_Text roomLabelText;
    public TMP_Text connectionBadgeText;
    public Image connectionBadgeDot;
    public Image connectionBadgeBg;
    public TMP_Text activeCaseBarText;

    [Header("Reticle Telemetry & Action (Figma AR)")]
    public TMP_Text reticleModeLabel;
    public TMP_Text reticleBusLabel;
    public TMP_Text reticleStatusLabel;
    public Button reticleActionButton;
    public Image reticleActionBtnImage;
    public TMP_Text reticleActionBtnText;
    public Image reticleActionBtnIcon;

    [Header("Bottom 4-Slot Probe Selector (Figma AR)")]
    public TMP_Text activeSlotIndicator;
    public Button btnSlotCrn;
    public Button btnSlotThx;
    public Button btnSlotAbd;
    public Button btnSlotPlv;
    public Image imgSlotCrn;
    public Image imgSlotThx;
    public Image imgSlotAbd;
    public Image imgSlotPlv;

    [Header("Visual Sprites")]
    public Sprite slotDefaultSprite;
    public Sprite slotSelectedSprite;
    public Sprite actionPrimarySprite;
    public Sprite actionOutlineSprite;
    public Sprite iconCheckSprite;
    public Sprite iconTargetSprite;

    [Header("Screenshot Capture (Figma AR)")]
    public Button screenshotButton;
    public GameObject screenshotToast;
    public TMP_Text screenshotToastText;
    public Image screenshotFlashOverlay;

    [Header("Photo Frame Overlay (3 Choices)")]
    public Button frameSelectButton;
    public TMP_Text frameSelectButtonText;
    public GameObject photoFrameOverlay;
    public Image photoFrameImage;
    public TMP_Text photoFrameHeaderText;
    public TMP_Text photoFrameFooterText;
    public Sprite[] photoFrameSprites;

    private CaseColorManager caseManager;
    private string currentSlot = "CRN";
    private Coroutine actionCoroutine;
    private Coroutine toastCoroutine;
    private bool isBusy = false;
    private bool isCapturing = false;
    private int activeFrameIndex = 0; // 0: Off, 1..3: Frame 1..3

    private static readonly string[] FigmaCaseLabels = new string[]
    {
        "[CS-01] BATHROOM AC // 20°C",
        "[CS-02] WAREHOUSE HEAT // 33°C",
        "[CS-03] OPEN ORCHARD // 24°C",
        "[CS-04] FRESHWATER SUBMERSION // 22°C",
        "[CS-05] SALTWATER SUBMERSION // 26°C",
        "[CS-06] MECHANICAL ASPHYXIA // 18°C",
        "[CS-07] METHANOL TOXICITY // 24°C"
    };

    private void Start()
    {
        if (backToMenuButton != null)
        {
            backToMenuButton.onClick.RemoveAllListeners();
            backToMenuButton.onClick.AddListener(OnClickBackToMenu);
        }
        if (openManualButton != null)
        {
            openManualButton.onClick.RemoveAllListeners();
            openManualButton.onClick.AddListener(OnClickOpenManual);
        }
        if (closeManualButton != null)
        {
            closeManualButton.onClick.RemoveAllListeners();
            closeManualButton.onClick.AddListener(OnClickCloseManual);
        }

        if (btnSlotCrn != null) { btnSlotCrn.onClick.RemoveAllListeners(); btnSlotCrn.onClick.AddListener(() => SelectProbeSlot("CRN")); }
        if (btnSlotThx != null) { btnSlotThx.onClick.RemoveAllListeners(); btnSlotThx.onClick.AddListener(() => SelectProbeSlot("THX")); }
        if (btnSlotAbd != null) { btnSlotAbd.onClick.RemoveAllListeners(); btnSlotAbd.onClick.AddListener(() => SelectProbeSlot("ABD")); }
        if (btnSlotPlv != null) { btnSlotPlv.onClick.RemoveAllListeners(); btnSlotPlv.onClick.AddListener(() => SelectProbeSlot("PLV")); }

        if (reticleActionButton != null)
        {
            reticleActionButton.onClick.RemoveAllListeners();
            reticleActionButton.onClick.AddListener(OnClickReticleAction);
        }

        if (screenshotButton != null)
        {
            screenshotButton.onClick.RemoveAllListeners();
            screenshotButton.onClick.AddListener(OnClickScreenshot);
        }

        if (frameSelectButton != null)
        {
            frameSelectButton.onClick.RemoveAllListeners();
            frameSelectButton.onClick.AddListener(OnClickCyclePhotoFrame);
        }

        if (quickManualModal != null) quickManualModal.SetActive(false);
        if (reticleHUD != null) reticleHUD.SetActive(true);
        if (screenshotToast != null) screenshotToast.SetActive(false);
        if (screenshotFlashOverlay != null)
        {
            screenshotFlashOverlay.gameObject.SetActive(false);
            screenshotFlashOverlay.raycastTarget = false;
        }
        ApplyPhotoFrame(0);

        caseManager = FindAnyObjectByType<CaseColorManager>();
        if (caseManager != null)
        {
            caseManager.OnCaseSelected += HandleCaseSelected;
            caseManager.OnFinding += HandleFindingRevealed;
            caseManager.OnRegionInspected += HandleRegionInspected;
            caseManager.OnPhysicalActionCardScanned += HandlePhysicalActionCardScanned;
            caseManager.OnDirectBlanchProgress += HandleDirectBlanchProgress;
            caseManager.OnDirectBlanchEnded += HandleDirectBlanchEnded;
        }

        var net = WebTelemetryClient.Instance;
        net.OnConnectionStateChanged += HandleConnectionStateChanged;
        net.EnsurePollingStarted();

        RefreshRoomStatus();
        RefreshActiveCaseDisplay();
        SelectProbeSlot("CRN");
    }

    private void OnDestroy()
    {
        if (caseManager != null)
        {
            caseManager.OnCaseSelected -= HandleCaseSelected;
            caseManager.OnFinding -= HandleFindingRevealed;
            caseManager.OnRegionInspected -= HandleRegionInspected;
            caseManager.OnPhysicalActionCardScanned -= HandlePhysicalActionCardScanned;
            caseManager.OnDirectBlanchProgress -= HandleDirectBlanchProgress;
            caseManager.OnDirectBlanchEnded -= HandleDirectBlanchEnded;
        }

        var net = FindAnyObjectByType<WebTelemetryClient>();
        if (net != null)
        {
            net.OnConnectionStateChanged -= HandleConnectionStateChanged;
        }
    }

    private void HandleConnectionStateChanged(bool linked, string label)
    {
        RefreshRoomStatus();
    }

    private void HandleRegionInspected(int caseIndex, BodyRegion region)
    {
        WebTelemetryClient.Instance.SendSlotInspected(region, caseIndex + 1);
    }

    private void HandlePhysicalActionCardScanned(int caseIndex, BodyRegion norm)
    {
        if (isBusy) return;
        string slot = MapRegionToSlotCode(norm);
        SelectProbeSlot(slot);
        SetStatus("STATUS: KARTU ALAT TERBUKA", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
    }

    private void HandleCaseSelected(int caseIndex)
    {
        RefreshActiveCaseDisplay();
        UpdatePhotoFrameLabels();
        SelectProbeSlot(currentSlot);
        SetStatus("STATUS: KASUS AKTIF (SCAN ALAT)", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
    }

    private void HandleFindingRevealed(int caseIndex, BodyRegion region, string title, string body)
    {
        if (!isBusy)
        {
            switch (region)
            {
                case BodyRegion.Kepala:
                    SelectProbeSlot("CRN");
                    break;
                case BodyRegion.Dada:
                case BodyRegion.Punggung:
                case BodyRegion.Tungkai:
                    SelectProbeSlot("THX");
                    break;
                case BodyRegion.Perut:
                    SelectProbeSlot("ABD");
                    break;
                case BodyRegion.Pelvis:
                    SelectProbeSlot("PLV");
                    break;
            }
            SetStatus("STATUS: TERCATAT", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
        }
    }

    public void RefreshRoomStatus()
    {
        string room = PlayerPrefs.GetString("PMI_ROOM_KEY", "").Trim().ToUpperInvariant();
        bool hasRoom = !string.IsNullOrEmpty(room);
        bool isLocal = room == "LOCAL-BUS";
        var net = WebTelemetryClient.Instance;

        if (roomLabelText != null)
        {
            roomLabelText.text = hasRoom ? $"ROOM: {room}" : "ROOM: OFFLINE";
        }

        Color colAmber = new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f);
        Color colGreen = new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f);
        Color colCyan  = new Color(56f / 255f, 189f / 255f, 248f / 255f, 1f);

        Color statusCol;
        string badgeLabel;
        string busLabel;

        if (!hasRoom)
        {
            statusCol = colAmber;
            badgeLabel = "WAITING";
            busLabel = "BUS: OFFLINE";
        }
        else if (isLocal)
        {
            statusCol = colCyan;
            badgeLabel = "LOCAL";
            busLabel = "BUS: LOCAL";
        }
        else if (net.IsHandshakeAccepted)
        {
            statusCol = colGreen;
            badgeLabel = "LINKED";
            busLabel = "BUS: HTTP RELAY";
        }
        else
        {
            statusCol = colCyan;
            badgeLabel = "SYNCING";
            busLabel = "BUS: HTTP RELAY";
        }

        Color bgCol = new Color(statusCol.r, statusCol.g, statusCol.b, 0.16f);

        if (connectionBadgeText != null)
        {
            connectionBadgeText.text = badgeLabel;
            connectionBadgeText.color = statusCol;
        }
        if (connectionBadgeDot != null) connectionBadgeDot.color = statusCol;
        if (connectionBadgeBg != null) connectionBadgeBg.color = bgCol;
        if (reticleBusLabel != null) reticleBusLabel.text = busLabel;
    }

    public void RefreshActiveCaseDisplay()
    {
        if (activeCaseBarText == null) return;

        int activeIdx = caseManager != null ? caseManager.ActiveCase : -1;
        if (activeIdx >= 0 && activeIdx < FigmaCaseLabels.Length)
        {
            activeCaseBarText.text = FigmaCaseLabels[activeIdx];
            activeCaseBarText.color = Color.white;
        }
        else
        {
            activeCaseBarText.text = "[MENUNGGU SCAN KARTU KASUS 1 - 7]";
            activeCaseBarText.color = new Color(148f / 255f, 163f / 255f, 184f / 255f, 1f);
        }
    }

    private static BodyRegion GetRegionForSlot(string slot)
    {
        switch (slot)
        {
            case "THX": return BodyRegion.Dada;
            case "ABD": return BodyRegion.Perut;
            case "PLV": return BodyRegion.Pelvis;
            default:    return BodyRegion.Kepala;
        }
    }

    private static string MapRegionToSlotCode(BodyRegion region)
    {
        switch (region)
        {
            case BodyRegion.Dada:
            case BodyRegion.Punggung:
            case BodyRegion.Tungkai:
                return "THX";
            case BodyRegion.Perut:
                return "ABD";
            case BodyRegion.Pelvis:
                return "PLV";
            default:
                return "CRN";
        }
    }

    private static string GetCardPromptForSlot(string slot)
    {
        switch (slot)
        {
            case "THX": return "SCAN KARTU UJI LEBAM DAHULU";
            case "ABD": return "SCAN KARTU ABDOMEN DAHULU";
            case "PLV": return "SCAN KARTU TERMOMETER DAHULU";
            default:    return "SCAN KARTU KACA PEMBESAR DAHULU";
        }
    }

    public void SelectProbeSlot(string slot)
    {
        if (isBusy && actionCoroutine != null)
        {
            StopCoroutine(actionCoroutine);
            isBusy = false;
        }

        currentSlot = slot.ToUpperInvariant();

        SetSlotVisual(imgSlotCrn, currentSlot == "CRN");
        SetSlotVisual(imgSlotThx, currentSlot == "THX");
        SetSlotVisual(imgSlotAbd, currentSlot == "ABD");
        SetSlotVisual(imgSlotPlv, currentSlot == "PLV");

        switch (currentSlot)
        {
            case "CRN":
                if (reticleModeLabel != null) reticleModeLabel.text = "[PROBE: KEPALA & LEHER // CRN-01]";
                if (activeSlotIndicator != null) activeSlotIndicator.text = "[CRN-01] AKTIF";
                break;

            case "THX":
                if (reticleModeLabel != null) reticleModeLabel.text = "[PROBE: LEBAM MAYAT DADA // THX-02]";
                if (activeSlotIndicator != null) activeSlotIndicator.text = "[THX-02] AKTIF";
                break;

            case "ABD":
                if (reticleModeLabel != null) reticleModeLabel.text = "[PROBE: DINDING PERUT // ABD-03]";
                if (activeSlotIndicator != null) activeSlotIndicator.text = "[ABD-03] AKTIF";
                break;

            case "PLV":
            default:
                if (reticleModeLabel != null) reticleModeLabel.text = "[PROBE: SUHU INTI REKTAL // PLV-04]";
                if (activeSlotIndicator != null) activeSlotIndicator.text = "[PLV-04] AKTIF";
                break;
        }

        if (caseManager == null) caseManager = FindAnyObjectByType<CaseColorManager>();
        bool hasCase = caseManager != null && caseManager.ActiveCase >= 0;
        bool cardScanned = hasCase && caseManager.IsRegionPhysicallyScanned(GetRegionForSlot(currentSlot));

        if (!hasCase)
        {
            UpdateActionButton("SCAN KARTU KASUS DAHULU", false, null);
            SetStatus("SCAN KARTU KASUS DAHULU!", new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f));
        }
        else if (!cardScanned)
        {
            UpdateActionButton(GetCardPromptForSlot(currentSlot), false, null);
            SetStatus("MENUNGGU SCAN KARTU TINDAKAN", new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f));
        }
        else
        {
            switch (currentSlot)
            {
                case "CRN": UpdateActionButton("PERIKSA KEPALA & LEHER", true, iconCheckSprite); break;
                case "THX": UpdateActionButton("+ UJI TEKAN LEBAM (3.0 DETIK)", false, null); break;
                case "ABD": UpdateActionButton("PERIKSA DINDING PERUT", true, iconCheckSprite); break;
                default:    UpdateActionButton("UKUR SUHU TUBUH (REKTAL)", true, iconTargetSprite); break;
            }
            SetStatus("STATUS: SIAP (TERBUKA)", new Color(148f / 255f, 163f / 255f, 184f / 255f, 1f));
        }
    }

    private void SetSlotVisual(Image img, bool selected)
    {
        if (img == null) return;
        Sprite s = selected ? slotSelectedSprite : slotDefaultSprite;
        if (s != null) img.sprite = s;
        img.color = Color.white;
    }

    private void UpdateActionButton(string label, bool primaryStyle, Sprite icon)
    {
        if (reticleActionBtnText != null) reticleActionBtnText.text = $"<b>{label}</b>";
        if (reticleActionBtnImage != null)
        {
            Sprite s = primaryStyle ? actionPrimarySprite : actionOutlineSprite;
            if (s != null) reticleActionBtnImage.sprite = s;
            reticleActionBtnImage.color = Color.white;
        }
        if (reticleActionBtnIcon != null)
        {
            reticleActionBtnIcon.gameObject.SetActive(icon != null);
            if (icon != null) reticleActionBtnIcon.sprite = icon;
        }
    }

    public void OnClickReticleAction()
    {
        if (isBusy) return;

        if (caseManager == null) caseManager = FindAnyObjectByType<CaseColorManager>();
        if (caseManager == null || caseManager.ActiveCase < 0)
        {
            SetStatus("SCAN KARTU KASUS DAHULU!", new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f));
            return;
        }

        if (!caseManager.IsRegionPhysicallyScanned(GetRegionForSlot(currentSlot)))
        {
            SetStatus(GetCardPromptForSlot(currentSlot) + "!", new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f));
            return;
        }

        if (currentSlot == "THX")
        {
            actionCoroutine = StartCoroutine(RunBlanchingRoutine());
        }
        else if (currentSlot == "PLV")
        {
            actionCoroutine = StartCoroutine(RunThermalRoutine());
        }
        else if (currentSlot == "CRN")
        {
            caseManager.RevealRegion(BodyRegion.Kepala);
            SetStatus("STATUS: KEPALA DICATAT", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
        }
        else if (currentSlot == "ABD")
        {
            caseManager.RevealRegion(BodyRegion.Perut);
            SetStatus("STATUS: PERUT DICATAT", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
        }
    }

    private IEnumerator RunBlanchingRoutine()
    {
        isBusy = true;
        caseManager.PrepareRegionalBlanch();
        SetStatus("STATUS: UJI LEBAM 3.0s...", new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f));

        float left = 3.0f;
        float texTick = 0f;
        while (left > 0f)
        {
            if (reticleActionBtnText != null)
                reticleActionBtnText.text = $"<b>UJI TEKAN LEBAM ({left:F1}s)...</b>";
            left -= Time.deltaTime;
            texTick += Time.deltaTime;
            if (texTick >= 0.06f)
            {
                texTick = 0f;
                caseManager.SetRegionalBlanchAmount(Mathf.Clamp01(1f - (left / 3.0f)));
            }
            yield return null;
        }

        caseManager.SetRegionalBlanchAmount(1f);
        caseManager.FinishRegionalBlanchAndRefill(2.4f);
        ShowBlanchResultText(caseManager.CurrentLivorCondition);
        isBusy = false;
    }

    private void HandleDirectBlanchProgress(float norm)
    {
        if (currentSlot != "THX")
        {
            currentSlot = "THX";
            SetSlotVisual(imgSlotCrn, false);
            SetSlotVisual(imgSlotThx, true);
            SetSlotVisual(imgSlotAbd, false);
            SetSlotVisual(imgSlotPlv, false);
            if (reticleModeLabel != null) reticleModeLabel.text = "[PROBE: LEBAM MAYAT DADA // THX-02]";
            if (activeSlotIndicator != null) activeSlotIndicator.text = "[THX-02] AKTIF";
        }
        float left = Mathf.Max(0f, 3.0f * (1f - norm));
        if (norm >= 1f)
        {
            if (reticleActionBtnText != null)
                reticleActionBtnText.text = "<b>✓ 3.0s TERCAPAI — LEPAS JARI</b>";
            SetStatus("STATUS: LEPAS UNTUK RE-FILL", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
        }
        else
        {
            if (reticleActionBtnText != null)
                reticleActionBtnText.text = $"<b>TEKAN 3D BODY ({left:F1}s)...</b>";
            SetStatus("STATUS: MENEKAN 3D...", new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f));
        }
    }

    private void HandleDirectBlanchEnded(LivorCondition cond, bool completed)
    {
        if (completed)
        {
            ShowBlanchResultText(cond);
        }
        else
        {
            UpdateActionButton("+ UJI TEKAN LEBAM (3.0 DETIK)", false, null);
            SetStatus("STATUS: TAHAN 3.0s DI 3D", new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f));
        }
    }

    private void ShowBlanchResultText(LivorCondition cond)
    {
        switch (cond)
        {
            case LivorCondition.Memudar:
                if (reticleActionBtnText != null)
                    reticleActionBtnText.text = "<b>✓ MEMUDAR: AMATI RE-FILL 3D</b>";
                SetStatus("STATUS: RE-FILL KAPILER", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
                break;

            case LivorCondition.Menetap:
                if (reticleActionBtnText != null)
                    reticleActionBtnText.text = "<b>✓ MENETAP: WARNA TETAP PEKAT</b>";
                SetStatus("STATUS: LEBAM MENETAP", new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f));
                break;

            case LivorCondition.UjungTungkai:
                if (reticleActionBtnText != null)
                    reticleActionBtnText.text = "<b>✓ DADA PUCAT: CEK TUNGKAI 3D</b>";
                SetStatus("STATUS: CEK UJUNG TUNGKAI", new Color(34f / 255f, 211f / 255f, 238f / 255f, 1f));
                break;
        }
    }

    private IEnumerator RunThermalRoutine()
    {
        isBusy = true;
        caseManager.RevealRegion(BodyRegion.Pelvis);
        SetStatus("STATUS: MENGUKUR SUHU...", new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f));

        float dur = 1.6f;
        float el = 0f;
        while (el < dur)
        {
            el += Time.deltaTime;
            if (reticleActionBtnText != null)
                reticleActionBtnText.text = $"<b>MENGUKUR SUHU ({Mathf.RoundToInt(el / dur * 100f)}%)...</b>";
            yield return null;
        }

        float temp = caseManager.CurrentBodyTemp;
        if (reticleActionBtnText != null)
            reticleActionBtnText.text = $"<b>✓ SUHU REKTAL: {temp:F1} °C (CATAT)</b>";
        SetStatus($"STATUS: {temp:F1} °C DICATAT", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
        isBusy = false;
    }

    private void SetStatus(string msg, Color col)
    {
        if (reticleStatusLabel != null)
        {
            reticleStatusLabel.text = msg;
            reticleStatusLabel.color = col;
        }
    }

    public void OnClickBackToMenu()
    {
        MainMenu.skipSplashOnNextLoad = true;
        SceneManager.LoadScene("MainMenu");
    }

    public void OnClickOpenManual()
    {
        if (quickManualModal != null) quickManualModal.SetActive(true);
    }

    public void OnClickCloseManual()
    {
        if (quickManualModal != null) quickManualModal.SetActive(false);
    }

    public void OnClickCyclePhotoFrame()
    {
        int totalFrames = photoFrameSprites != null ? photoFrameSprites.Length : 0;
        int cycleCount = totalFrames + 1;
        activeFrameIndex = (activeFrameIndex + 1) % Mathf.Max(1, cycleCount);
        ApplyPhotoFrame(activeFrameIndex);
    }

    private void ApplyPhotoFrame(int frameIdx)
    {
        activeFrameIndex = frameIdx;
        int spriteIdx = frameIdx - 1;
        bool hasFrame = spriteIdx >= 0 && photoFrameSprites != null && spriteIdx < photoFrameSprites.Length && photoFrameSprites[spriteIdx] != null;

        if (photoFrameOverlay != null)
        {
            photoFrameOverlay.SetActive(hasFrame);
        }
        if (hasFrame && photoFrameImage != null)
        {
            photoFrameImage.sprite = photoFrameSprites[spriteIdx];
            photoFrameImage.color = Color.white;
        }

        if (frameSelectButtonText != null)
        {
            switch (frameIdx)
            {
                case 1: frameSelectButtonText.text = "<b>FRAME: BUKTI TKP</b>"; break;
                case 2: frameSelectButtonText.text = "<b>FRAME: OTOPSI</b>"; break;
                case 3: frameSelectButtonText.text = "<b>FRAME: FK TEL-U</b>"; break;
                default: frameSelectButtonText.text = "<b>FRAME: OFF</b>"; break;
            }
        }

        UpdatePhotoFrameLabels();

        if (hasFrame)
        {
            SetStatus($"STATUS: FRAME {frameIdx} AKTIF", new Color(34f / 255f, 211f / 255f, 238f / 255f, 1f));
        }
        else if (caseManager != null && caseManager.ActiveCase >= 0)
        {
            SetStatus("STATUS: FRAME NONAKTIF", new Color(148f / 255f, 163f / 255f, 184f / 255f, 1f));
        }
    }

    private void UpdatePhotoFrameLabels()
    {
        if (activeFrameIndex <= 0) return;

        if (photoFrameHeaderText != null)
        {
            switch (activeFrameIndex)
            {
                case 1:
                    photoFrameHeaderText.text = "<b>EVIDENCE LOG // TKP FORENSIK</b>";
                    photoFrameHeaderText.color = new Color(251f / 255f, 191f / 255f, 36f / 255f, 1f);
                    break;
                case 2:
                    photoFrameHeaderText.text = "<b>A.U.T.O.P.S.Y. // MEDICOLEGAL REPORT</b>";
                    photoFrameHeaderText.color = new Color(34f / 255f, 211f / 255f, 238f / 255f, 1f);
                    break;
                default:
                    photoFrameHeaderText.text = "<b>FK TELKOM UNIVERSITY // FORENSIC LAB</b>";
                    photoFrameHeaderText.color = new Color(248f / 255f, 250f / 255f, 252f / 255f, 1f);
                    break;
            }
        }

        if (photoFrameFooterText != null)
        {
            string shortCase = (caseManager != null && caseManager.ActiveCase >= 0)
                ? $"CS-0{caseManager.ActiveCase + 1}"
                : "NO CASE";
            string shortTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            photoFrameFooterText.text = $"<b>{shortCase}  •  {shortTime}</b>";
        }
    }

    public void OnClickScreenshot()
    {
        if (isCapturing) return;
        StartCoroutine(CaptureScreenshotRoutine());
    }

    private IEnumerator CaptureScreenshotRoutine()
    {
        isCapturing = true;
        UpdatePhotoFrameLabels();

        bool prevBtnActive = screenshotButton != null && screenshotButton.gameObject.activeSelf;
        bool prevFrameBtnActive = frameSelectButton != null && frameSelectButton.gameObject.activeSelf;
        bool prevToastActive = screenshotToast != null && screenshotToast.activeSelf;

        if (screenshotButton != null) screenshotButton.gameObject.SetActive(false);
        if (frameSelectButton != null) frameSelectButton.gameObject.SetActive(false);
        if (screenshotToast != null) screenshotToast.SetActive(false);
        if (screenshotFlashOverlay != null) screenshotFlashOverlay.gameObject.SetActive(false);

        string savedLabel = "";
        bool savedOk = false;
        byte[] pngBytes = null;

        try
        {
            yield return new WaitForEndOfFrame();

            Texture2D tex = ScreenCapture.CaptureScreenshotAsTexture();
            if (tex != null)
            {
                pngBytes = tex.EncodeToPNG();
                Destroy(tex);
            }
        }
        finally
        {
            if (screenshotButton != null) screenshotButton.gameObject.SetActive(prevBtnActive);
            if (frameSelectButton != null) frameSelectButton.gameObject.SetActive(prevFrameBtnActive);
        }

        if (pngBytes != null && pngBytes.Length > 0)
        {
            if (caseManager == null) caseManager = FindAnyObjectByType<CaseColorManager>();
            string caseTag = (caseManager != null && caseManager.ActiveCase >= 0)
                ? $"CS0{caseManager.ActiveCase + 1}"
                : "TKP";
            string fileName = $"ForensicAR_{caseTag}_{DateTime.Now:yyyyMMdd_HHmmss}.png";

#if UNITY_ANDROID && !UNITY_EDITOR
            if (SavePngToAndroidGallery(pngBytes, fileName))
            {
                savedOk = true;
                savedLabel = $"Tersimpan di Galeri ({fileName})";
            }
#endif
            if (!savedOk)
            {
                try
                {
#if UNITY_EDITOR
                    string folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Screenshots");
#else
                    string folder = Path.Combine(Application.persistentDataPath, "Screenshots");
#endif
                    if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                    string fullPath = Path.Combine(folder, fileName);
                    File.WriteAllBytes(fullPath, pngBytes);
                    savedOk = true;
                    savedLabel = $"Tersimpan: Screenshots/{fileName}";
                    Debug.Log($"[ARHudController] Screenshot disimpan ke: {fullPath}");
                }
                catch (Exception e)
                {
                    Debug.LogError("[ARHudController] Gagal menyimpan screenshot: " + e.Message);
                    savedLabel = "Gagal menyimpan screenshot!";
                }
            }
        }
        else
        {
            if (prevToastActive && screenshotToast != null) screenshotToast.SetActive(true);
            savedLabel = "Gagal mengambil tangkapan layar!";
        }

        if (savedOk)
        {
            StartCoroutine(PlayShutterFlash());
            SetStatus("STATUS: SNAPSHOT SAVED", new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f));
        }
        else
        {
            SetStatus("STATUS: SNAPSHOT FAILED", new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f));
        }

        ShowScreenshotToast(savedLabel, savedOk);
        isCapturing = false;
    }

    private IEnumerator PlayShutterFlash()
    {
        if (screenshotFlashOverlay == null) yield break;
        screenshotFlashOverlay.gameObject.SetActive(true);
        float dur = 0.25f;
        float el = 0f;
        while (el < dur)
        {
            el += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(0.65f, 0f, el / dur);
            screenshotFlashOverlay.color = new Color(1f, 1f, 1f, alpha);
            yield return null;
        }
        screenshotFlashOverlay.gameObject.SetActive(false);
    }

    private void ShowScreenshotToast(string msg, bool success)
    {
        if (screenshotToast == null || screenshotToastText == null) return;
        screenshotToastText.text = msg;
        screenshotToastText.color = success
            ? new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f)
            : new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f);

        if (toastCoroutine != null) StopCoroutine(toastCoroutine);
        toastCoroutine = StartCoroutine(HideToastAfterDelay(2.8f));
    }

    private IEnumerator HideToastAfterDelay(float seconds)
    {
        screenshotToast.SetActive(true);
        yield return new WaitForSecondsRealtime(seconds);
        if (screenshotToast != null) screenshotToast.SetActive(false);
        toastCoroutine = null;
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private bool SavePngToAndroidGallery(byte[] pngBytes, string fileName)
    {
        try
        {
            using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
            using (var resolver = activity.Call<AndroidJavaObject>("getContentResolver"))
            using (var values = new AndroidJavaObject("android.content.ContentValues"))
            using (var mediaImages = new AndroidJavaClass("android.provider.MediaStore$Images$Media"))
            using (var externalUri = mediaImages.GetStatic<AndroidJavaObject>("EXTERNAL_CONTENT_URI"))
            {
                values.Call("put", "_display_name", fileName);
                values.Call("put", "mime_type", "image/png");
                values.Call("put", "relative_path", "Pictures/PMI-Forensic-AR");

                using (var imageUri = resolver.Call<AndroidJavaObject>("insert", externalUri, values))
                {
                    if (imageUri == null) return false;
                    using (var outputStream = resolver.Call<AndroidJavaObject>("openOutputStream", imageUri))
                    {
                        if (outputStream == null) return false;
                        outputStream.Call("write", pngBytes);
                        outputStream.Call("flush");
                        outputStream.Call("close");
                    }
                }
            }
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("[ARHudController] MediaStore save fallback: " + e.Message);
            return false;
        }
    }
#endif
}
