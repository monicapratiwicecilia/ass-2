using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Splash Screen")]
    public GameObject splashScreenPanel;

    [Header("Panel UI")]
    public GameObject panelMenu;
    public GameObject panelManual;
    public GameObject panelAbout;
    public GameObject panelKasus;
    public GameObject panelPairing;

    [Header("Workstation Pairing (PWI Web Sync)")]
    public TMP_InputField roomCodeInput;
    public TMP_Text workstationStatusText;
    public Image workstationStatusDot;

    [Header("Berkas Kasus (1 - 7)")]
    public List<Image> caseCardImages = new List<Image>();
    public List<Image> caseActionIcons = new List<Image>();
    public List<Image> caseActionBgImages = new List<Image>();
    public Sprite cardDefaultSprite;
    public Sprite cardSelectedSprite;
    public Sprite iconCheckSprite;
    public Sprite iconArrowSprite;

    [Header("Konfigurasi Scene")]
    public string gameScene = "ASS 2";

    // Static flag: jika bernilai true (misal saat kembali dari scene AR ASS 2), splash screen akan dilewati dan langsung ke Menu Utama
    public static bool skipSplashOnNextLoad = false;

    private const string PrefKeyCase = "PMI_ACTIVE_CASE";
    private const string PrefKeyRoom = "PMI_ROOM_KEY";

    private void Start()
    {
        EnsureCenterContainerActive();
        WebTelemetryClient.Instance.OnRemoteCaseChanged += HandleRemoteCaseChanged;
        WebTelemetryClient.Instance.OnConnectionStateChanged += HandleConnectionStateChanged;
        WebTelemetryClient.Instance.EnsurePollingStarted();

        RefreshWorkstationDisplay();
        RefreshCaseSelectionUI();

        if (skipSplashOnNextLoad)
        {
            skipSplashOnNextLoad = false;
            if (splashScreenPanel != null) splashScreenPanel.SetActive(false);
            ShowMenu();
        }
        else if (splashScreenPanel != null)
        {
            splashScreenPanel.SetActive(true);
            HideAllPanels();
        }
        else
        {
            ShowMenu();
        }
    }

    private void OnDestroy()
    {
        var net = FindAnyObjectByType<WebTelemetryClient>();
        if (net != null)
        {
            net.OnRemoteCaseChanged -= HandleRemoteCaseChanged;
            net.OnConnectionStateChanged -= HandleConnectionStateChanged;
        }
    }

    private void HandleRemoteCaseChanged(int caseNumOneBased)
    {
        RefreshCaseSelectionUI();
    }

    private void HandleConnectionStateChanged(bool linked, string stateLabel)
    {
        RefreshWorkstationDisplay();
    }

    private void EnsureCenterContainerActive()
    {
        if (panelMenu != null)
        {
            var cc = panelMenu.transform.Find("CenterContainer");
            if (cc != null && !cc.gameObject.activeSelf)
            {
                cc.gameObject.SetActive(true);
            }
        }
    }

    private void HideAllPanels()
    {
        SetActiveSafe(panelMenu, false);
        SetActiveSafe(panelManual, false);
        SetActiveSafe(panelAbout, false);
        SetActiveSafe(panelKasus, false);
        SetActiveSafe(panelPairing, false);
    }

    private void HideAllModalsOnly()
    {
        SetActiveSafe(panelManual, false);
        SetActiveSafe(panelAbout, false);
        SetActiveSafe(panelKasus, false);
        SetActiveSafe(panelPairing, false);
    }

    public void ShowMenu()
    {
        if (splashScreenPanel != null) splashScreenPanel.SetActive(false);
        EnsureCenterContainerActive();
        SetActiveSafe(panelMenu, true);
        HideAllModalsOnly();
        RefreshWorkstationDisplay();
    }

    public void ShowManual()
    {
        if (splashScreenPanel != null) splashScreenPanel.SetActive(false);
        EnsureCenterContainerActive();
        SetActiveSafe(panelMenu, true);
        HideAllModalsOnly();
        SetActiveSafe(panelManual, true);

        if (panelManual != null)
        {
            var mb = panelManual.GetComponentInChildren<ManualBook>(true);
            if (mb != null)
            {
                mb.ShowPage(0);
            }
        }
    }

    public void ShowAbout()
    {
        if (splashScreenPanel != null) splashScreenPanel.SetActive(false);
        EnsureCenterContainerActive();
        SetActiveSafe(panelMenu, true);
        HideAllModalsOnly();
        SetActiveSafe(panelAbout, true);
    }

    public void ShowKasus()
    {
        if (splashScreenPanel != null) splashScreenPanel.SetActive(false);
        EnsureCenterContainerActive();
        SetActiveSafe(panelMenu, true);
        HideAllModalsOnly();
        RefreshCaseSelectionUI();
        SetActiveSafe(panelKasus, true);
    }

    public void ShowPairing()
    {
        if (splashScreenPanel != null) splashScreenPanel.SetActive(false);
        EnsureCenterContainerActive();
        SetActiveSafe(panelMenu, true);
        HideAllModalsOnly();

        if (roomCodeInput != null)
        {
            string savedRoom = PlayerPrefs.GetString(PrefKeyRoom, "");
            if (!string.IsNullOrEmpty(savedRoom))
            {
                roomCodeInput.text = savedRoom;
            }
        }

        SetActiveSafe(panelPairing, true);
    }

    public void SelectCase(int caseNumOneBased)
    {
        int clamped = Mathf.Clamp(caseNumOneBased, 1, 7);
        WebTelemetryClient.Instance.MarkLocalCaseSelected(clamped, broadcastToWeb: true);
        RefreshCaseSelectionUI();
    }

    public void RefreshCaseSelectionUI()
    {
        int activeIdx = Mathf.Clamp(PlayerPrefs.GetInt(PrefKeyCase, 1), 1, 7) - 1;
        Color blueCircle = new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f);
        Color darkCircle = new Color(22f / 255f, 32f / 255f, 50f / 255f, 1f);
        Color mutedIcon  = new Color(148f / 255f, 163f / 255f, 184f / 255f, 1f);

        for (int i = 0; i < caseCardImages.Count; i++)
        {
            bool isSelected = (i == activeIdx);
            if (caseCardImages[i] != null)
            {
                Sprite target = isSelected ? cardSelectedSprite : cardDefaultSprite;
                if (target != null) caseCardImages[i].sprite = target;
                caseCardImages[i].color = Color.white;
            }
            if (i < caseActionBgImages.Count && caseActionBgImages[i] != null)
            {
                caseActionBgImages[i].color = isSelected ? blueCircle : darkCircle;
            }
            if (i < caseActionIcons.Count && caseActionIcons[i] != null)
            {
                Sprite ic = isSelected ? iconCheckSprite : iconArrowSprite;
                if (ic != null) caseActionIcons[i].sprite = ic;
                caseActionIcons[i].color = isSelected ? Color.white : mutedIcon;
            }
        }
    }

    public void ConnectPairing()
    {
        string code = roomCodeInput != null ? roomCodeInput.text.Trim().ToUpperInvariant() : "";
        if (string.IsNullOrEmpty(code))
        {
            code = "PMI-55NV";
            if (roomCodeInput != null) roomCodeInput.text = code;
        }

        WebTelemetryClient.Instance.PairRoom(code);
        RefreshWorkstationDisplay();
        ShowMenu();
    }

    public void UseLocalBroadcastBus()
    {
        string code = "LOCAL-BUS";
        if (roomCodeInput != null) roomCodeInput.text = code;
        WebTelemetryClient.Instance.DisconnectLocalOnly();
        RefreshWorkstationDisplay();
        ShowMenu();
    }

    public void RefreshWorkstationDisplay()
    {
        string room = PlayerPrefs.GetString(PrefKeyRoom, "").Trim().ToUpperInvariant();
        Color colAmber = new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f);
        Color colGreen = new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f);
        Color colCyan  = new Color(56f / 255f, 189f / 255f, 248f / 255f, 1f);

        Color statusCol;
        string statusMsg;

        if (string.IsNullOrEmpty(room))
        {
            statusMsg = "BELUM PAIRING // SIAP LINK";
            statusCol = colAmber;
        }
        else if (room == "LOCAL-BUS")
        {
            statusMsg = "MODE LOKAL // LOCAL-BUS";
            statusCol = colCyan;
        }
        else if (WebTelemetryClient.Instance.IsHandshakeAccepted)
        {
            statusMsg = $"TERHUBUNG // {room}";
            statusCol = colGreen;
        }
        else if (WebTelemetryClient.Instance.IsRelayReachable)
        {
            statusMsg = $"MENUNGGU LAPTOP // {room}";
            statusCol = colCyan;
        }
        else
        {
            statusMsg = $"ROOM SIAP // {room}";
            statusCol = colCyan;
        }

        if (workstationStatusText != null)
        {
            workstationStatusText.text = statusMsg;
            workstationStatusText.color = statusCol;
        }

        if (workstationStatusDot != null)
        {
            workstationStatusDot.color = statusCol;
        }
    }

    public void Play()
    {
        if (!string.IsNullOrEmpty(gameScene))
        {
            SceneManager.LoadScene(gameScene);
        }
        else
        {
            Debug.LogWarning("[MainMenu] Nama gameScene kosong! Pastikan diisi 'ASS 2'.");
        }
    }

    public void Quit()
    {
        Debug.Log("[MainMenu] Menutup aplikasi...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetActiveSafe(GameObject go, bool active)
    {
        if (go != null)
        {
            go.SetActive(active);
        }
    }
}
