using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using TMPro;

public static class ARHudBuilder
{
    private static readonly Color ColorPanel       = new Color(10f / 255f, 15f / 255f, 26f / 255f, 0.94f);  // #0A0F1A
    private static readonly Color ColorBorder      = new Color(30f / 255f, 41f / 255f, 59f / 255f, 1f);     // #1E293B
    private static readonly Color ColorBlueAccent  = new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f);  // #3B82F6
    private static readonly Color ColorCyanAccent  = new Color(34f / 255f, 211f / 255f, 238f / 255f, 1f);  // #22D3EE
    private static readonly Color ColorSkyText     = new Color(96f / 255f, 165f / 255f, 250f / 255f, 1f);  // #60A5FA
    private static readonly Color ColorEmerald     = new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f);  // #10B981
    private static readonly Color ColorAmber       = new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f);  // #F59E0B
    private static readonly Color ColorTextWhite   = new Color(248f / 255f, 250f / 255f, 252f / 255f, 1f); // #F8FAFC
    private static readonly Color ColorTextBody    = new Color(203f / 255f, 213f / 255f, 225f / 255f, 1f); // #CBD5E1
    private static readonly Color ColorTextMuted   = new Color(148f / 255f, 163f / 255f, 184f / 255f, 1f); // #94A3B8
    private static readonly Color ColorTextDim     = new Color(100f / 255f, 116f / 255f, 139f / 255f, 1f); // #64748B

    [MenuItem("Tools/Build AR HUD (Figma Design)")]
    [MenuItem("Tools/Build AR HUD")]
    public static void BuildARHud()
    {
        string scenePath = "Assets/Scenes/ASS 2.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid())
        {
            Debug.LogError($"[ARHudBuilder] Gagal membuka scene '{scenePath}'");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        Debug.Log("[ARHudBuilder] Membangun AR HUD sesuai desain Figma di ASS 2.unity...");

        var canvasGo = GameObject.Find("AR_HUD_Canvas");
        if (canvasGo == null)
        {
            Debug.LogError("[ARHudBuilder] Objek 'AR_HUD_Canvas' tidak ditemukan!");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
        }

        var hudController = canvasGo.GetComponent<ARHudController>();
        if (hudController == null) hudController = canvasGo.AddComponent<ARHudController>();

        for (int i = canvasGo.transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(canvasGo.transform.GetChild(i).gameObject);
        }

        TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        Sprite sprCard         = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/FigmaCard_9Slice.png");
        Sprite sprCardSelected = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/FigmaCardSelected_9Slice.png");
        Sprite sprModal        = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/FigmaModal_9Slice.png");
        Sprite sprInnerBox     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/FigmaInnerBox_9Slice.png");
        Sprite sprBtnDark      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/FigmaBtnDark_9Slice.png");
        Sprite sprBtnBlue      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/FigmaBtnBlue_9Slice.png");
        Sprite sprPill         = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Sprites/FigmaPill_9Slice.png");

        Sprite logoAutopsy = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Logos/logo-team-autopsy.png");
        Sprite icCheck     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Icons/icon_check.png");
        Sprite icTarget    = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Icons/icon_target.png");
        Sprite icClose     = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Icons/icon_close.png");
        Sprite icDot       = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Icons/icon_dot.png");
        Sprite icInfo      = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/Icons/icon_info.png");
        Sprite icCamera    = EnsureSpriteAsset("Assets/UI/Icons/icon_camera.png");
        Sprite icFrame     = EnsureSpriteAsset("Assets/UI/Icons/icon_frame.png");

        Sprite sprFrameEvidence = EnsureFrameSpriteAsset("Assets/UI/Frames/frame_evidence.png");
        Sprite sprFrameAutopsy  = EnsureFrameSpriteAsset("Assets/UI/Frames/frame_autopsy.png");
        Sprite sprFrameTelkom   = EnsureFrameSpriteAsset("Assets/UI/Frames/frame_telkom.png");

        Sprite cardKasus1      = EnsureCardSpriteAsset("Assets/UI/Cards/card_kasus_1.jpg");
        Sprite cardBlueprint   = EnsureCardSpriteAsset("Assets/UI/Cards/card_blueprint.jpg");
        Sprite cardMagnifier   = EnsureCardSpriteAsset("Assets/UI/Cards/card_magnifier.jpg");
        Sprite cardLebam       = EnsureCardSpriteAsset("Assets/UI/Cards/card_lebam.jpg");
        Sprite cardAbdomen     = EnsureCardSpriteAsset("Assets/UI/Cards/card_abdomen.jpg");
        Sprite cardThermometer = EnsureCardSpriteAsset("Assets/UI/Cards/card_thermometer.jpg");

        // =====================================================================
        // 1. TOP HEADER BAR (LEGA & BERJARAK)
        // =====================================================================
        var topBarGo = CreateUIObject("TopBar", canvasGo.transform);
        var tbRect = topBarGo.GetComponent<RectTransform>();
        tbRect.anchorMin = new Vector2(0f, 1f);
        tbRect.anchorMax = new Vector2(1f, 1f);
        tbRect.pivot = new Vector2(0.5f, 1f);
        tbRect.sizeDelta = new Vector2(0f, 198f);
        tbRect.anchoredPosition = Vector2.zero;

        var tbImg = topBarGo.AddComponent<Image>();
        tbImg.color = ColorPanel;
        tbImg.raycastTarget = true;

        var tbVlg = topBarGo.AddComponent<VerticalLayoutGroup>();
        tbVlg.padding = new RectOffset(32, 32, 22, 20);
        tbVlg.spacing = 18;
        tbVlg.childControlWidth = true;
        tbVlg.childControlHeight = false;

        // Row 1 TopBar (pakai flexible spacer antara kiri dan kanan agar tidak mepet)
        var row1 = CreateUIObject("TopRow1", topBarGo.transform);
        row1.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 64f);
        var r1Hlg = row1.AddComponent<HorizontalLayoutGroup>();
        r1Hlg.spacing = 14;
        r1Hlg.childControlWidth = true;
        r1Hlg.childControlHeight = false;
        r1Hlg.childForceExpandWidth = false;
        r1Hlg.childForceExpandHeight = false;
        r1Hlg.childAlignment = TextAnchor.MiddleLeft;

        var btnBackGo = CreateSpriteBox("BtnBackToMenu", row1.transform, 56f, new Color(23f / 255f, 38f / 255f, 64f / 255f, 1f), sprBtnDark);
        AddFixedSize(btnBackGo, 148f, 56f);
        btnBackGo.GetComponent<Image>().raycastTarget = true;
        var btnBack = btnBackGo.AddComponent<Button>();
        btnBack.targetGraphic = btnBackGo.GetComponent<Image>();
        var bbTxt = CreateTmpText("Label", btnBackGo.transform, font, 20f, TextAlignmentOptions.Center, ColorCyanAccent, "<b><- MENU</b>");
        SetStretch(bbTxt.GetComponent<RectTransform>());

        var logoImgGo = CreateUIObject("AutopsyMiniLogo", row1.transform);
        AddFixedSize(logoImgGo, 38f, 38f);
        var lImg = logoImgGo.AddComponent<Image>();
        lImg.sprite = logoAutopsy;
        lImg.preserveAspect = true;
        lImg.raycastTarget = false;

        var probeTxt = CreateTmpText("ProbeTitle", row1.transform, font, 22f, TextAlignmentOptions.MidlineLeft, ColorTextWhite, "<b>PROBE</b>");
        AddFixedSize(probeTxt.gameObject, 84f, 44f);

        var pipeTxt = CreateTmpText("Pipe", row1.transform, font, 22f, TextAlignmentOptions.Center, ColorTextDim, "|");
        AddFixedSize(pipeTxt.gameObject, 14f, 44f);

        var roomTxt = CreateTmpText("RoomLabel", row1.transform, font, 21f, TextAlignmentOptions.MidlineLeft, ColorSkyText, "<b>ROOM: OFFLINE</b>");
        AddFixedSize(roomTxt.gameObject, 240f, 44f);

        // Flexible spacer
        var r1Spacer = CreateUIObject("Spacer", row1.transform);
        var r1SpLe = r1Spacer.AddComponent<LayoutElement>();
        r1SpLe.flexibleWidth = 1f;
        r1SpLe.preferredHeight = 40f;

        // Tombol Panduan
        var btnGuideGo = CreateSpriteBox("BtnGuide", row1.transform, 54f, Color.white, sprBtnDark);
        AddFixedSize(btnGuideGo, 166f, 54f);
        btnGuideGo.GetComponent<Image>().raycastTarget = true;
        var btnGuide = btnGuideGo.AddComponent<Button>();
        btnGuide.targetGraphic = btnGuideGo.GetComponent<Image>();
        var bgHlg = btnGuideGo.AddComponent<HorizontalLayoutGroup>();
        bgHlg.spacing = 8;
        bgHlg.childControlWidth = false;
        bgHlg.childControlHeight = false;
        bgHlg.childForceExpandWidth = false;
        bgHlg.childForceExpandHeight = false;
        bgHlg.childAlignment = TextAnchor.MiddleCenter;
        CreateIconImage("GuideIcon", btnGuideGo.transform, icInfo, 24f, ColorCyanAccent);
        var gt = CreateTmpText("GuideLabel", btnGuideGo.transform, font, 18f, TextAlignmentOptions.Left, ColorTextBody, "<b>PANDUAN</b>");
        gt.GetComponent<RectTransform>().sizeDelta = new Vector2(98f, 36f);

        // Badge Status WAITING / LINKED
        var statusPillGo = CreateSpriteBox("ConnectionBadge", row1.transform, 54f, new Color(245f / 255f, 158f / 255f, 11f / 255f, 0.16f), sprPill);
        AddFixedSize(statusPillGo, 186f, 54f);
        var spHlg = statusPillGo.AddComponent<HorizontalLayoutGroup>();
        spHlg.spacing = 10;
        spHlg.childControlWidth = false;
        spHlg.childControlHeight = false;
        spHlg.childForceExpandWidth = false;
        spHlg.childForceExpandHeight = false;
        spHlg.childAlignment = TextAnchor.MiddleCenter;
        var badgeDot = CreateIconImage("StatusDot", statusPillGo.transform, icDot, 16f, ColorAmber);
        var badgeTxt = CreateTmpText("StatusText", statusPillGo.transform, font, 19f, TextAlignmentOptions.Left, ColorAmber, "<b>WAITING</b>");
        badgeTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(112f, 36f);

        // Row 2 TopBar: CASE: [ ... ]
        var row2 = CreateUIObject("TopRow2", topBarGo.transform);
        row2.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 68f);
        var r2Hlg = row2.AddComponent<HorizontalLayoutGroup>();
        r2Hlg.spacing = 16;
        r2Hlg.childControlWidth = true;
        r2Hlg.childControlHeight = true;
        r2Hlg.childForceExpandWidth = false;
        r2Hlg.childForceExpandHeight = false;
        r2Hlg.childAlignment = TextAnchor.MiddleLeft;

        var caseTag = CreateTmpText("CaseTag", row2.transform, font, 21f, TextAlignmentOptions.MidlineLeft, ColorTextDim, "<b>CASE:</b>");
        AddFixedSize(caseTag.gameObject, 78f, 64f);

        var caseBarGo = CreateSpriteBox("CaseDisplayBar", row2.transform, 68f, Color.white, sprInnerBox);
        var cbLe = caseBarGo.AddComponent<LayoutElement>();
        cbLe.flexibleWidth = 1f;
        cbLe.preferredHeight = 68f;
        var caseBarTxt = CreateTmpText("CaseBarText", caseBarGo.transform, font, 23f, TextAlignmentOptions.MidlineLeft, ColorTextMuted,
            "[MENUNGGU SCAN KARTU KASUS 1 - 7]");
        var cbtRect = caseBarTxt.GetComponent<RectTransform>();
        SetStretch(cbtRect);
        cbtRect.offsetMin = new Vector2(24f, 0f);
        cbtRect.offsetMax = new Vector2(-24f, 0f);

        // Garis bawah TopBar
        var topBorder = CreateUIObject("TopBorder", canvasGo.transform);
        var tbrRect = topBorder.GetComponent<RectTransform>();
        tbrRect.anchorMin = new Vector2(0f, 1f);
        tbrRect.anchorMax = new Vector2(1f, 1f);
        tbrRect.pivot = new Vector2(0.5f, 1f);
        tbrRect.sizeDelta = new Vector2(0f, 2f);
        tbrRect.anchoredPosition = new Vector2(0f, -198f);
        var tbrImg = topBorder.AddComponent<Image>();
        tbrImg.color = ColorBorder;
        tbrImg.raycastTarget = false;

        // =====================================================================
        // 2. CENTRAL RETICLE VIEWPORT (BERJARAK NYAMAN DARI TOPBAR & BOTTOMBAR)
        // =====================================================================
        var reticleGo = CreateUIObject("ScanningReticleHUD", canvasGo.transform);
        var rRect = reticleGo.GetComponent<RectTransform>();
        rRect.anchorMin = new Vector2(0f, 0f);
        rRect.anchorMax = new Vector2(1f, 1f);
        rRect.offsetMin = new Vector2(56f, 294f);   // jarak 50px di atas ProbeBottomBar (244)
        rRect.offsetMax = new Vector2(-56f, -242f); // jarak 44px di bawah TopBar (198)

        var frameBg = reticleGo.AddComponent<Image>();
        frameBg.color = new Color(30f / 255f, 58f / 255f, 138f / 255f, 0.04f);
        frameBg.raycastTarget = false;

        CreateReticleEdge("EdgeTop", reticleGo.transform, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 2f));
        CreateReticleEdge("EdgeBot", reticleGo.transform, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 2f));
        CreateReticleEdge("EdgeLeft", reticleGo.transform, new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(2f, 0f));
        CreateReticleEdge("EdgeRight", reticleGo.transform, new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(2f, 0f));

        CreateCornerBracket("TopLeft", reticleGo.transform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f), 42f, 42f, true, true);
        CreateCornerBracket("TopRight", reticleGo.transform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f), 42f, 42f, false, true);
        CreateCornerBracket("BottomLeft", reticleGo.transform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(0f, 0f), 42f, 42f, true, false);
        CreateCornerBracket("BottomRight", reticleGo.transform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f), 42f, 42f, false, false);

        // Reticle Top Bar
        var retTop = CreateUIObject("ReticleTopHeader", reticleGo.transform);
        var rtRect = retTop.GetComponent<RectTransform>();
        rtRect.anchorMin = new Vector2(0f, 1f);
        rtRect.anchorMax = new Vector2(1f, 1f);
        rtRect.pivot = new Vector2(0.5f, 1f);
        rtRect.sizeDelta = new Vector2(-52f, 48f);
        rtRect.anchoredPosition = new Vector2(0f, -20f);

        var rthHlg = retTop.AddComponent<HorizontalLayoutGroup>();
        rthHlg.childControlWidth = true;
        rthHlg.childControlHeight = true;
        rthHlg.childForceExpandWidth = false;
        rthHlg.childForceExpandHeight = false;
        rthHlg.childAlignment = TextAnchor.MiddleLeft;

        var retModeLbl = CreateTmpText("ModeLabel", retTop.transform, font, 21f, TextAlignmentOptions.Left, ColorSkyText,
            "<b>[PROBE: KEPALA & LEHER // CRN-01]</b>");
        var rmlLe = retModeLbl.gameObject.AddComponent<LayoutElement>();
        rmlLe.flexibleWidth = 1f;

        var fovLbl = CreateTmpText("FovLabel", retTop.transform, font, 20f, TextAlignmentOptions.Right, ColorTextDim,
            "FOV 78° // f/1.8");
        AddFixedSize(fovLbl.gameObject, 220f, 44f);

        var retTopDiv = CreateUIObject("RetTopDiv", reticleGo.transform);
        var rtdRect = retTopDiv.GetComponent<RectTransform>();
        rtdRect.anchorMin = new Vector2(0f, 1f);
        rtdRect.anchorMax = new Vector2(1f, 1f);
        rtdRect.pivot = new Vector2(0.5f, 1f);
        rtdRect.sizeDelta = new Vector2(-52f, 2f);
        rtdRect.anchoredPosition = new Vector2(0f, -76f);
        var rtdImg = retTopDiv.AddComponent<Image>();
        rtdImg.color = new Color(30f / 255f, 41f / 255f, 59f / 255f, 0.7f);
        rtdImg.raycastTarget = false;

        // Laser ScanLine
        var scanLineGo = CreateUIObject("ScanLine", reticleGo.transform);
        var slRect = scanLineGo.GetComponent<RectTransform>();
        slRect.anchorMin = new Vector2(0f, 0.5f);
        slRect.anchorMax = new Vector2(1f, 0.5f);
        slRect.sizeDelta = new Vector2(-12f, 4f);
        slRect.anchoredPosition = Vector2.zero;
        var slImg = scanLineGo.AddComponent<Image>();
        slImg.color = new Color(59f / 255f, 130f / 255f, 246f / 255f, 0.75f);
        slImg.raycastTarget = false;

        var reticleScript = reticleGo.AddComponent<ARScanReticle>();
        reticleScript.scanLine = slRect;
        reticleScript.scanSpeed = 240f;
        reticleScript.scanHeight = 1000f;

        // Tombol Aksi di bagian bawah reticle (berjarak rapi dari footer reticle)
        var actionBtnGo = CreateSpriteBox("BtnReticleAction", reticleGo.transform, 84f, Color.white, sprBtnBlue);
        var abRect = actionBtnGo.GetComponent<RectTransform>();
        abRect.anchorMin = new Vector2(0.5f, 0f);
        abRect.anchorMax = new Vector2(0.5f, 0f);
        abRect.pivot = new Vector2(0.5f, 0f);
        abRect.sizeDelta = new Vector2(880f, 84f);
        abRect.anchoredPosition = new Vector2(0f, 94f);
        var abImg = actionBtnGo.GetComponent<Image>();
        abImg.raycastTarget = true;
        var actionBtn = actionBtnGo.AddComponent<Button>();
        actionBtn.targetGraphic = abImg;

        var abHlg = actionBtnGo.AddComponent<HorizontalLayoutGroup>();
        abHlg.spacing = 14;
        abHlg.childControlWidth = true;
        abHlg.childControlHeight = true;
        abHlg.childForceExpandWidth = false;
        abHlg.childForceExpandHeight = false;
        abHlg.childAlignment = TextAnchor.MiddleCenter;

        var abIcon = CreateIconImage("ActionIcon", actionBtnGo.transform, icCheck, 28f, Color.white);
        AddFixedSize(abIcon.gameObject, 28f, 28f);
        var abText = CreateTmpText("ActionText", actionBtnGo.transform, font, 23f, TextAlignmentOptions.Center, Color.white,
            "<b>PERIKSA KEPALA & LEHER</b>");
        abText.textWrappingMode = TextWrappingModes.NoWrap;

        // Overlay Bingkai Foto Forensik (3 Pilihan: Bukti TKP, Otopsi, Lab FK Tel-U)
        var photoFrameGo = CreateUIObject("PhotoFrameOverlay", reticleGo.transform);
        var pfRect = photoFrameGo.GetComponent<RectTransform>();
        SetStretch(pfRect);
        pfRect.offsetMin = new Vector2(8f, 184f);
        pfRect.offsetMax = new Vector2(-8f, -80f);
        var pfImg = photoFrameGo.AddComponent<Image>();
        pfImg.sprite = sprFrameEvidence;
        pfImg.type = Image.Type.Sliced;
        pfImg.color = Color.white;
        pfImg.raycastTarget = false;

        var pfHeader = CreateTmpText("FrameHeaderText", photoFrameGo.transform, font, 20f, TextAlignmentOptions.MidlineRight, ColorAmber,
            "<b>EVIDENCE LOG // TKP FORENSIK</b>");
        var pfhRect = pfHeader.GetComponent<RectTransform>();
        pfhRect.anchorMin = new Vector2(0f, 1f);
        pfhRect.anchorMax = new Vector2(1f, 1f);
        pfhRect.pivot = new Vector2(0.5f, 1f);
        pfhRect.sizeDelta = new Vector2(0f, 76f);
        pfhRect.anchoredPosition = Vector2.zero;
        pfhRect.offsetMin = new Vector2(220f, -76f);
        pfhRect.offsetMax = new Vector2(-42f, 0f);
        pfHeader.textWrappingMode = TextWrappingModes.NoWrap;

        var pfFooter = CreateTmpText("FrameFooterText", photoFrameGo.transform, font, 16f, TextAlignmentOptions.Center, ColorTextBody,
            "<b>TKP BELUM DIPILIH</b>");
        var pffRect = pfFooter.GetComponent<RectTransform>();
        pffRect.anchorMin = new Vector2(0.32f, 0f);
        pffRect.anchorMax = new Vector2(0.72f, 0f);
        pffRect.pivot = new Vector2(0.5f, 0f);
        pffRect.sizeDelta = new Vector2(0f, 84f);
        pffRect.anchoredPosition = Vector2.zero;
        pffRect.offsetMin = new Vector2(0f, 0f);
        pffRect.offsetMax = new Vector2(0f, 84f);
        pfFooter.textWrappingMode = TextWrappingModes.NoWrap;
        photoFrameGo.SetActive(false);

        // Tombol Pilih Frame di sisi kiri (simetris terhadap BtnScreenshot di kanan)
        var frameBtnGo = CreateSpriteBox("BtnFrameSelect", reticleGo.transform, 62f, Color.white, sprBtnDark);
        var fbRect = frameBtnGo.GetComponent<RectTransform>();
        fbRect.anchorMin = new Vector2(0f, 0f);
        fbRect.anchorMax = new Vector2(0f, 0f);
        fbRect.pivot = new Vector2(0f, 0f);
        fbRect.sizeDelta = new Vector2(268f, 62f);
        fbRect.anchoredPosition = new Vector2(44f, 198f);
        var fbImg = frameBtnGo.GetComponent<Image>();
        fbImg.raycastTarget = true;
        var fbBtn = frameBtnGo.AddComponent<Button>();
        fbBtn.targetGraphic = fbImg;

        var fbHlg = frameBtnGo.AddComponent<HorizontalLayoutGroup>();
        fbHlg.spacing = 10;
        fbHlg.childControlWidth = true;
        fbHlg.childControlHeight = true;
        fbHlg.childForceExpandWidth = false;
        fbHlg.childForceExpandHeight = false;
        fbHlg.childAlignment = TextAnchor.MiddleCenter;

        var fbIcon = CreateIconImage("FrameIcon", frameBtnGo.transform, icFrame, 24f, ColorCyanAccent);
        AddFixedSize(fbIcon.gameObject, 24f, 24f);
        var fbText = CreateTmpText("FrameLabel", frameBtnGo.transform, font, 19f, TextAlignmentOptions.Center, ColorTextWhite,
            "<b>FRAME: OFF</b>");
        fbText.textWrappingMode = TextWrappingModes.NoWrap;

        // Tombol Screenshot tepat di atas sisi kanan BtnReticleAction (mudah dijangkau ibu jari)
        var ssBtnGo = CreateSpriteBox("BtnScreenshot", reticleGo.transform, 62f, Color.white, sprBtnDark);
        var ssRect = ssBtnGo.GetComponent<RectTransform>();
        ssRect.anchorMin = new Vector2(1f, 0f);
        ssRect.anchorMax = new Vector2(1f, 0f);
        ssRect.pivot = new Vector2(1f, 0f);
        ssRect.sizeDelta = new Vector2(236f, 62f);
        ssRect.anchoredPosition = new Vector2(-44f, 198f);
        var ssImg = ssBtnGo.GetComponent<Image>();
        ssImg.raycastTarget = true;
        var ssBtn = ssBtnGo.AddComponent<Button>();
        ssBtn.targetGraphic = ssImg;

        var ssHlg = ssBtnGo.AddComponent<HorizontalLayoutGroup>();
        ssHlg.spacing = 10;
        ssHlg.childControlWidth = true;
        ssHlg.childControlHeight = true;
        ssHlg.childForceExpandWidth = false;
        ssHlg.childForceExpandHeight = false;
        ssHlg.childAlignment = TextAnchor.MiddleCenter;

        var ssIcon = CreateIconImage("CameraIcon", ssBtnGo.transform, icCamera, 26f, ColorCyanAccent);
        AddFixedSize(ssIcon.gameObject, 26f, 26f);
        var ssText = CreateTmpText("ScreenshotLabel", ssBtnGo.transform, font, 20f, TextAlignmentOptions.Center, ColorTextWhite,
            "<b>SCREENSHOT</b>");
        ssText.textWrappingMode = TextWrappingModes.NoWrap;

        // Notifikasi Toast setelah screenshot berhasil disimpan
        var toastGo = CreateSpriteBox("ScreenshotToast", reticleGo.transform, 54f, new Color(10f / 255f, 15f / 255f, 26f / 255f, 0.94f), sprPill);
        var toastRect = toastGo.GetComponent<RectTransform>();
        toastRect.anchorMin = new Vector2(0.5f, 1f);
        toastRect.anchorMax = new Vector2(0.5f, 1f);
        toastRect.pivot = new Vector2(0.5f, 1f);
        toastRect.sizeDelta = new Vector2(820f, 54f);
        toastRect.anchoredPosition = new Vector2(0f, -172f);
        var toastTxt = CreateTmpText("ToastText", toastGo.transform, font, 20f, TextAlignmentOptions.Center, ColorEmerald,
            "Tersimpan");
        toastTxt.textWrappingMode = TextWrappingModes.NoWrap;
        SetStretch(toastTxt.GetComponent<RectTransform>());
        toastGo.SetActive(false);

        // Reticle Bottom Footer
        var retBotDiv = CreateUIObject("RetBotDiv", reticleGo.transform);
        var rbdRect = retBotDiv.GetComponent<RectTransform>();
        rbdRect.anchorMin = new Vector2(0f, 0f);
        rbdRect.anchorMax = new Vector2(1f, 0f);
        rbdRect.pivot = new Vector2(0.5f, 0f);
        rbdRect.sizeDelta = new Vector2(-52f, 2f);
        rbdRect.anchoredPosition = new Vector2(0f, 70f);
        var rbdImg = retBotDiv.AddComponent<Image>();
        rbdImg.color = new Color(30f / 255f, 41f / 255f, 59f / 255f, 0.7f);
        rbdImg.raycastTarget = false;

        var retBot = CreateUIObject("ReticleBottomFooter", reticleGo.transform);
        var rbRect = retBot.GetComponent<RectTransform>();
        rbRect.anchorMin = new Vector2(0f, 0f);
        rbRect.anchorMax = new Vector2(1f, 0f);
        rbRect.pivot = new Vector2(0.5f, 0f);
        rbRect.sizeDelta = new Vector2(-52f, 44f);
        rbRect.anchoredPosition = new Vector2(0f, 18f);

        var rbfHlg = retBot.AddComponent<HorizontalLayoutGroup>();
        rbfHlg.childControlWidth = true;
        rbfHlg.childControlHeight = true;
        rbfHlg.childForceExpandWidth = false;
        rbfHlg.childForceExpandHeight = false;
        rbfHlg.childAlignment = TextAnchor.MiddleLeft;

        var busLbl = CreateTmpText("BusLabel", retBot.transform, font, 20f, TextAlignmentOptions.Left, ColorTextDim, "BUS: MULTI-CHANNEL");
        busLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        var statusLbl = CreateTmpText("StatusLabel", retBot.transform, font, 20f, TextAlignmentOptions.Right, ColorTextMuted, "STATUS: STANDBY");
        statusLbl.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        // =====================================================================
        // 3. BOTTOM ACTIVE PROBE SELECTOR BAR (244PX, LEGA & BERJARAK)
        // =====================================================================
        var botBorder = CreateUIObject("BottomBorder", canvasGo.transform);
        var bb2Rect = botBorder.GetComponent<RectTransform>();
        bb2Rect.anchorMin = new Vector2(0f, 0f);
        bb2Rect.anchorMax = new Vector2(1f, 0f);
        bb2Rect.pivot = new Vector2(0.5f, 0f);
        bb2Rect.sizeDelta = new Vector2(0f, 2f);
        bb2Rect.anchoredPosition = new Vector2(0f, 244f);
        var bb2Img = botBorder.AddComponent<Image>();
        bb2Img.color = ColorBorder;
        bb2Img.raycastTarget = false;

        var bottomBarGo = CreateUIObject("ProbeBottomBar", canvasGo.transform);
        var pbbRect = bottomBarGo.GetComponent<RectTransform>();
        pbbRect.anchorMin = new Vector2(0f, 0f);
        pbbRect.anchorMax = new Vector2(1f, 0f);
        pbbRect.pivot = new Vector2(0.5f, 0f);
        pbbRect.sizeDelta = new Vector2(0f, 244f);
        pbbRect.anchoredPosition = Vector2.zero;

        var pbbImg = bottomBarGo.AddComponent<Image>();
        pbbImg.color = ColorPanel;
        pbbImg.raycastTarget = true;

        var pbbVlg = bottomBarGo.AddComponent<VerticalLayoutGroup>();
        pbbVlg.padding = new RectOffset(32, 32, 20, 24);
        pbbVlg.spacing = 14;
        pbbVlg.childControlWidth = true;
        pbbVlg.childControlHeight = false;

        var pbbTopRow = CreateUIObject("SelectorHeaderRow", bottomBarGo.transform);
        pbbTopRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 36f);
        var ptrHlg = pbbTopRow.AddComponent<HorizontalLayoutGroup>();
        ptrHlg.childControlWidth = true;
        ptrHlg.childControlHeight = true;
        ptrHlg.childForceExpandWidth = false;
        ptrHlg.childForceExpandHeight = false;

        var selTitle = CreateTmpText("SelectorTitle", pbbTopRow.transform, font, 20f, TextAlignmentOptions.Left, ColorTextDim,
            "<b>PILIH PROBE PEMERIKSAAN:</b>");
        selTitle.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        var slotInd = CreateTmpText("ActiveSlotIndicator", pbbTopRow.transform, font, 20f, TextAlignmentOptions.Right, ColorBlueAccent,
            "<b>[CRN-01] AKTIF</b>");
        slotInd.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

        var slotsRow = CreateUIObject("SlotsRow", bottomBarGo.transform);
        slotsRow.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 140f);
        var srHlg = slotsRow.AddComponent<HorizontalLayoutGroup>();
        srHlg.spacing = 18;
        srHlg.childControlWidth = true;
        srHlg.childControlHeight = true;
        srHlg.childForceExpandWidth = true;
        srHlg.childForceExpandHeight = false;
        srHlg.childAlignment = TextAnchor.MiddleCenter;

        var slotCrn = CreateProbeSlotButton("BtnSlot_CRN", slotsRow.transform, font, sprCardSelected, "[CRN-01]", "KEPALA");
        var slotThx = CreateProbeSlotButton("BtnSlot_THX", slotsRow.transform, font, sprCard, "[THX-02]", "DADA (LEBAM)");
        var slotAbd = CreateProbeSlotButton("BtnSlot_ABD", slotsRow.transform, font, sprCard, "[ABD-03]", "PERUT");
        var slotPlv = CreateProbeSlotButton("BtnSlot_PLV", slotsRow.transform, font, sprCard, "[PLV-04]", "SUHU REKTAL");

        // =====================================================================
        // 4. QUICK MANUAL MODAL & SCREENSHOT FLASH OVERLAY
        // =====================================================================
        var modalGo = SetupQuickManualModal(
            canvasGo, font, sprModal, sprInnerBox, sprBtnDark, icClose, icDot, hudController,
            cardKasus1, cardBlueprint, cardMagnifier, cardLebam, cardAbdomen, cardThermometer);

        var flashGo = CreateUIObject("ScreenshotFlashOverlay", canvasGo.transform);
        SetStretch(flashGo.GetComponent<RectTransform>());
        var flashImg = flashGo.AddComponent<Image>();
        flashImg.color = new Color(1f, 1f, 1f, 0f);
        flashImg.raycastTarget = false;
        flashGo.SetActive(false);

        // =====================================================================
        // 5. WIRE-UP PERSISTENT & SERIALIZED KE ARHudController
        // =====================================================================
        hudController.quickManualModal = modalGo;
        hudController.reticleHUD = reticleGo;
        hudController.backToMenuButton = btnBack;
        hudController.openManualButton = btnGuide;

        hudController.roomLabelText = roomTxt;
        hudController.connectionBadgeText = badgeTxt;
        hudController.connectionBadgeDot = badgeDot;
        hudController.connectionBadgeBg = statusPillGo.GetComponent<Image>();
        hudController.activeCaseBarText = caseBarTxt;

        hudController.reticleModeLabel = retModeLbl;
        hudController.reticleBusLabel = busLbl;
        hudController.reticleStatusLabel = statusLbl;
        hudController.reticleActionButton = actionBtn;
        hudController.reticleActionBtnImage = abImg;
        hudController.reticleActionBtnText = abText;
        hudController.reticleActionBtnIcon = abIcon;

        hudController.activeSlotIndicator = slotInd;
        hudController.btnSlotCrn = slotCrn.button;
        hudController.btnSlotThx = slotThx.button;
        hudController.btnSlotAbd = slotAbd.button;
        hudController.btnSlotPlv = slotPlv.button;
        hudController.imgSlotCrn = slotCrn.image;
        hudController.imgSlotThx = slotThx.image;
        hudController.imgSlotAbd = slotAbd.image;
        hudController.imgSlotPlv = slotPlv.image;

        hudController.slotDefaultSprite = sprCard;
        hudController.slotSelectedSprite = sprCardSelected;
        hudController.actionPrimarySprite = sprBtnBlue;
        hudController.actionOutlineSprite = sprCardSelected;
        hudController.iconCheckSprite = icCheck;
        hudController.iconTargetSprite = icTarget;

        hudController.screenshotButton = ssBtn;
        hudController.screenshotToast = toastGo;
        hudController.screenshotToastText = toastTxt;
        hudController.screenshotFlashOverlay = flashImg;

        hudController.frameSelectButton = fbBtn;
        hudController.frameSelectButtonText = fbText;
        hudController.photoFrameOverlay = photoFrameGo;
        hudController.photoFrameImage = pfImg;
        hudController.photoFrameHeaderText = pfHeader;
        hudController.photoFrameFooterText = pfFooter;
        hudController.photoFrameSprites = new Sprite[] { sprFrameEvidence, sprFrameAutopsy, sprFrameTelkom };

        var so = new SerializedObject(hudController);
        so.Update();
        so.FindProperty("quickManualModal").objectReferenceValue = modalGo;
        so.FindProperty("reticleHUD").objectReferenceValue = reticleGo;
        so.FindProperty("backToMenuButton").objectReferenceValue = btnBack;
        so.FindProperty("openManualButton").objectReferenceValue = btnGuide;
        so.FindProperty("closeManualButton").objectReferenceValue = hudController.closeManualButton;

        so.FindProperty("roomLabelText").objectReferenceValue = roomTxt;
        so.FindProperty("connectionBadgeText").objectReferenceValue = badgeTxt;
        so.FindProperty("connectionBadgeDot").objectReferenceValue = badgeDot;
        so.FindProperty("connectionBadgeBg").objectReferenceValue = statusPillGo.GetComponent<Image>();
        so.FindProperty("activeCaseBarText").objectReferenceValue = caseBarTxt;

        so.FindProperty("reticleModeLabel").objectReferenceValue = retModeLbl;
        so.FindProperty("reticleBusLabel").objectReferenceValue = busLbl;
        so.FindProperty("reticleStatusLabel").objectReferenceValue = statusLbl;
        so.FindProperty("reticleActionButton").objectReferenceValue = actionBtn;
        so.FindProperty("reticleActionBtnImage").objectReferenceValue = abImg;
        so.FindProperty("reticleActionBtnText").objectReferenceValue = abText;
        so.FindProperty("reticleActionBtnIcon").objectReferenceValue = abIcon;

        so.FindProperty("activeSlotIndicator").objectReferenceValue = slotInd;
        so.FindProperty("btnSlotCrn").objectReferenceValue = slotCrn.button;
        so.FindProperty("btnSlotThx").objectReferenceValue = slotThx.button;
        so.FindProperty("btnSlotAbd").objectReferenceValue = slotAbd.button;
        so.FindProperty("btnSlotPlv").objectReferenceValue = slotPlv.button;
        so.FindProperty("imgSlotCrn").objectReferenceValue = slotCrn.image;
        so.FindProperty("imgSlotThx").objectReferenceValue = slotThx.image;
        so.FindProperty("imgSlotAbd").objectReferenceValue = slotAbd.image;
        so.FindProperty("imgSlotPlv").objectReferenceValue = slotPlv.image;

        so.FindProperty("slotDefaultSprite").objectReferenceValue = sprCard;
        so.FindProperty("slotSelectedSprite").objectReferenceValue = sprCardSelected;
        so.FindProperty("actionPrimarySprite").objectReferenceValue = sprBtnBlue;
        so.FindProperty("actionOutlineSprite").objectReferenceValue = sprCardSelected;
        so.FindProperty("iconCheckSprite").objectReferenceValue = icCheck;
        so.FindProperty("iconTargetSprite").objectReferenceValue = icTarget;

        so.FindProperty("screenshotButton").objectReferenceValue = ssBtn;
        so.FindProperty("screenshotToast").objectReferenceValue = toastGo;
        so.FindProperty("screenshotToastText").objectReferenceValue = toastTxt;
        so.FindProperty("screenshotFlashOverlay").objectReferenceValue = flashImg;

        so.FindProperty("frameSelectButton").objectReferenceValue = fbBtn;
        so.FindProperty("frameSelectButtonText").objectReferenceValue = fbText;
        so.FindProperty("photoFrameOverlay").objectReferenceValue = photoFrameGo;
        so.FindProperty("photoFrameImage").objectReferenceValue = pfImg;
        so.FindProperty("photoFrameHeaderText").objectReferenceValue = pfHeader;
        so.FindProperty("photoFrameFooterText").objectReferenceValue = pfFooter;
        var framesProp = so.FindProperty("photoFrameSprites");
        framesProp.arraySize = 3;
        framesProp.GetArrayElementAtIndex(0).objectReferenceValue = sprFrameEvidence;
        framesProp.GetArrayElementAtIndex(1).objectReferenceValue = sprFrameAutopsy;
        framesProp.GetArrayElementAtIndex(2).objectReferenceValue = sprFrameTelkom;
        so.ApplyModifiedProperties();

        EditorUtility.SetDirty(hudController);
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("[ARHudBuilder] SUKSES! AR HUD di ASS 2.unity telah dirombak & dirapikan sesuai desain Figma.");
    }

    private static Sprite EnsureFrameSpriteAsset(string assetPath)
    {
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            Vector4 targetBorder = new Vector4(230f, 136f, 120f, 136f);
            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }
            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                changed = true;
            }
            if (importer.spriteBorder != targetBorder)
            {
                importer.spriteBorder = targetBorder;
                changed = true;
            }
            if (changed) importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static Sprite EnsureCardSpriteAsset(string assetPath)
    {
        if (!System.IO.File.Exists(assetPath)) return null;
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; }
            if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; }
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
            if (importer.maxTextureSize > 1024) { importer.maxTextureSize = 1024; changed = true; }
            if (changed) importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static Sprite EnsureSpriteAsset(string assetPath)
    {
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer != null)
        {
            bool changed = false;
            if (importer.textureType != TextureImporterType.Sprite)
            {
                importer.textureType = TextureImporterType.Sprite;
                changed = true;
            }
            if (importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.spriteImportMode = SpriteImportMode.Single;
                changed = true;
            }
            if (!importer.alphaIsTransparency)
            {
                importer.alphaIsTransparency = true;
                changed = true;
            }
            if (changed) importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static void AddFixedSize(GameObject go, float w, float h)
    {
        var le = go.AddComponent<LayoutElement>();
        le.minWidth = w;
        le.preferredWidth = w;
        le.minHeight = h;
        le.preferredHeight = h;
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(w, h);
    }

    private static (Button button, Image image) CreateProbeSlotButton(string name, Transform parent, TMP_FontAsset font, Sprite spr, string code, string sub)
    {
        var go = CreateSpriteBox(name, parent, 138f, Color.white, spr);
        go.AddComponent<LayoutElement>().preferredHeight = 138f;
        var img = go.GetComponent<Image>();
        img.raycastTarget = true;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(10, 10, 24, 24);
        vlg.spacing = 6;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childAlignment = TextAnchor.MiddleCenter;

        var cTxt = CreateTmpText("Code", go.transform, font, 24f, TextAlignmentOptions.Center, ColorTextWhite, $"<b>{code}</b>");
        cTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(210f, 34f);

        var sTxt = CreateTmpText("Sub", go.transform, font, 18f, TextAlignmentOptions.Center, ColorTextMuted, sub);
        sTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(210f, 28f);

        return (btn, img);
    }

    private static GameObject SetupQuickManualModal(
        GameObject canvasGo,
        TMP_FontAsset font,
        Sprite sprModal,
        Sprite sprInnerBox,
        Sprite sprBtnDark,
        Sprite icClose,
        Sprite icDot,
        ARHudController hudController,
        Sprite cardKasus,
        Sprite cardBlueprint,
        Sprite cardMagnifier,
        Sprite cardLebam,
        Sprite cardAbdomen,
        Sprite cardThermometer)
    {
        var modalGo = CreateUIObject("QuickManualModal", canvasGo.transform);
        SetStretch(modalGo.GetComponent<RectTransform>());
        var mImg = modalGo.AddComponent<Image>();
        mImg.color = new Color(4f / 255f, 7f / 255f, 13f / 255f, 0.90f);
        mImg.raycastTarget = true;

        var cardGo = CreateSpriteBox("ManualCard", modalGo.transform, 1580f, Color.white, sprModal);
        var cRect = cardGo.GetComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0.5f, 0.5f);
        cRect.anchorMax = new Vector2(0.5f, 0.5f);
        cRect.pivot = new Vector2(0.5f, 0.5f);
        cRect.sizeDelta = new Vector2(1000f, 1580f);
        cRect.anchoredPosition = Vector2.zero;
        cardGo.GetComponent<Image>().raycastTarget = true;

        var cVlg = cardGo.AddComponent<VerticalLayoutGroup>();
        cVlg.padding = new RectOffset(32, 32, 30, 30);
        cVlg.spacing = 20;
        cVlg.childControlWidth = true;
        cVlg.childControlHeight = false;

        // Header
        var hdr = CreateUIObject("HeaderBar", cardGo.transform);
        hdr.GetComponent<RectTransform>().sizeDelta = new Vector2(936f, 68f);
        var hHlg = hdr.AddComponent<HorizontalLayoutGroup>();
        hHlg.spacing = 16;
        hHlg.childControlWidth = true;
        hHlg.childControlHeight = false;
        hHlg.childForceExpandWidth = false;
        hHlg.childForceExpandHeight = false;
        hHlg.childAlignment = TextAnchor.MiddleLeft;

        var dot = CreateIconImage("Dot", hdr.transform, icDot, 20f, ColorEmerald);
        AddFixedSize(dot.gameObject, 20f, 20f);

        var hdrTitle = CreateTmpText("MainTitle", hdr.transform, font, 29f, TextAlignmentOptions.Left, ColorTextWhite,
            "<b>PANDUAN SCANNING AR</b>");
        var htLe = hdrTitle.gameObject.AddComponent<LayoutElement>();
        htLe.flexibleWidth = 1f;
        htLe.preferredHeight = 46f;

        var btnCloseGo = CreateSpriteBox("BtnCloseModal", hdr.transform, 60f, Color.white, sprBtnDark);
        AddFixedSize(btnCloseGo, 60f, 60f);
        btnCloseGo.GetComponent<Image>().raycastTarget = true;
        var btnClose = btnCloseGo.AddComponent<Button>();
        btnClose.targetGraphic = btnCloseGo.GetComponent<Image>();
        var closeIc = CreateIconImage("CloseIcon", btnCloseGo.transform, icClose, 28f, ColorTextMuted);
        CenterRect(closeIc.GetComponent<RectTransform>());

        // Divider
        var div = CreateUIObject("Div", cardGo.transform);
        div.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 2f);
        var dImg = div.AddComponent<Image>();
        dImg.color = ColorBorder;
        dImg.raycastTarget = false;

        // Scrollable Area
        var scrollGo = CreateUIObject("ScrollContainer", cardGo.transform);
        scrollGo.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, 1390f);

        var sr = scrollGo.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 35f;

        var vp = CreateUIObject("Viewport", scrollGo.transform);
        SetStretch(vp.GetComponent<RectTransform>());
        vp.AddComponent<RectMask2D>();
        sr.viewport = vp.GetComponent<RectTransform>();

        var cnt = CreateUIObject("Content", vp.transform);
        var cRectCnt = cnt.GetComponent<RectTransform>();
        cRectCnt.anchorMin = new Vector2(0f, 1f);
        cRectCnt.anchorMax = new Vector2(1f, 1f);
        cRectCnt.pivot = new Vector2(0.5f, 1f);
        cRectCnt.sizeDelta = new Vector2(0f, 1360f);
        sr.content = cRectCnt;

        var csf = cnt.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var vlg = cnt.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(4, 4, 8, 16);
        vlg.spacing = 22;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        CreateGuideStepCard(cnt.transform, font, sprInnerBox, "01", "SCAN KARTU KASUS TKP", "SKENARIO",
            "Arahkan kamera ke kartu kasus (1–7) untuk memuat kronologi TKP & suhu lingkungan.",
            cardKasus, false);

        CreateGuideStepCard(cnt.transform, font, sprInnerBox, "02", "SCAN BLUEPRINT TUBUH", "ANATOMI 3D",
            "Scan Blueprint Tubuh hingga model 3D muncul.\n• 1 jari geser: Putar 360°.\n• 2 jari cubit: Zoom detail.",
            cardBlueprint, true);

        CreateGuideToolsStepCard(cnt.transform, font, sprInnerBox,
            (cardMagnifier, "[CRN-01]\nKepala"),
            (cardLebam, "[THX-02]\nUji Lebam"),
            (cardAbdomen, "[ABD-03]\nAbdomen"),
            (cardThermometer, "[PLV-04]\nTermometer"));

        CreateGuideStepCard(cnt.transform, font, sprInnerBox, "04", "DEDUKSI & DASHBOARD WEB", "KALKULASI PMI",
            "Amati perubahan patologi 3D & suhu rektal dari layar HP, lalu hitung estimasi PMI pada Dashboard Web Laptop.",
            null, false);

        modalGo.SetActive(false);
        hudController.closeManualButton = btnClose;

        return modalGo;
    }

    private static void CreateGuideToolsStepCard(
        Transform parent,
        TMP_FontAsset font,
        Sprite sprite,
        params (Sprite thumb, string label)[] tools)
    {
        var card = CreateSpriteBox("StepCard", parent, 280f, Color.white, sprite);
        var vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 24, 26);
        vlg.spacing = 14;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var csf = card.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var row = CreateUIObject("Row", card.transform);
        var rowLe = row.AddComponent<LayoutElement>();
        rowLe.minHeight = 46f;
        rowLe.preferredHeight = 46f;
        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
        hlg.spacing = 12;
        hlg.childAlignment = TextAnchor.MiddleLeft;

        var numTxt = CreateTmpText("Num", row.transform, font, 24f, TextAlignmentOptions.MidlineLeft, ColorCyanAccent, "<b>[03]</b>");
        AddFixedSize(numTxt.gameObject, 64f, 44f);

        var tTxt = CreateTmpText("Title", row.transform, font, 25f, TextAlignmentOptions.MidlineLeft, Color.white, "<b>GUNAKAN KARTU TINDAKAN</b>");
        tTxt.textWrappingMode = TextWrappingModes.NoWrap;
        var titleLe = tTxt.gameObject.AddComponent<LayoutElement>();
        titleLe.flexibleWidth = 1f;
        titleLe.preferredHeight = 44f;

        var tgTxt = CreateTmpText("Tag", row.transform, font, 19f, TextAlignmentOptions.MidlineRight, ColorCyanAccent, "<b>[PEMERIKSAAN]</b>");
        tgTxt.textWrappingMode = TextWrappingModes.NoWrap;
        AddFixedSize(tgTxt.gameObject, 200f, 44f);

        var d = CreateUIObject("Div", card.transform);
        var dLe = d.AddComponent<LayoutElement>();
        dLe.minHeight = 2f; dLe.preferredHeight = 2f;
        var dImg = d.AddComponent<Image>();
        dImg.color = ColorBorder;
        dImg.raycastTarget = false;

        // Baris 4 Gambar Kartu Tindakan (Visual Probe Gallery)
        var galleryRow = CreateUIObject("ToolsGallery", card.transform);
        var grHlg = galleryRow.AddComponent<HorizontalLayoutGroup>();
        grHlg.spacing = 16;
        grHlg.childControlWidth = true;
        grHlg.childControlHeight = true;
        grHlg.childForceExpandWidth = true;
        grHlg.childForceExpandHeight = false;
        grHlg.childAlignment = TextAnchor.UpperCenter;

        foreach (var t in tools)
        {
            var col = CreateUIObject("ToolItem", galleryRow.transform);
            var colVlg = col.AddComponent<VerticalLayoutGroup>();
            colVlg.spacing = 8;
            colVlg.childControlWidth = true;
            colVlg.childControlHeight = true;
            colVlg.childForceExpandWidth = false;
            colVlg.childForceExpandHeight = false;
            colVlg.childAlignment = TextAnchor.UpperCenter;

            var picGo = CreateUIObject("ToolThumb", col.transform);
            AddFixedSize(picGo, 146f, 186f);
            var picImg = picGo.AddComponent<Image>();
            picImg.sprite = t.thumb;
            picImg.preserveAspect = true;
            picImg.raycastTarget = false;

            var lbl = CreateTmpText("ToolLabel", col.transform, font, 17f, TextAlignmentOptions.Center, ColorCyanAccent, $"<b>{t.label}</b>");
            lbl.textWrappingMode = TextWrappingModes.NoWrap;
            var lblLe = lbl.gameObject.AddComponent<LayoutElement>();
            lblLe.preferredHeight = 44f;
        }

        var dTxt = CreateTmpText("Desc", card.transform, font, 22f, TextAlignmentOptions.TopLeft, ColorTextBody,
            "Dekatkan kartu di atas ke tubuh jenazah (atau pilih slot probe di bar bawah / tahan lebam 3D selama 3 detik).");
        dTxt.textWrappingMode = TextWrappingModes.Normal;
        dTxt.lineSpacing = 6f;
    }

    private static void CreateGuideStepCard(Transform parent, TMP_FontAsset font, Sprite sprite, string number, string title, string tag, string desc, Sprite thumb, bool isWide)
    {
        var card = CreateSpriteBox("StepCard", parent, 180f, Color.white, sprite);
        var vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 24, 26);
        vlg.spacing = 14;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var csf = card.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var row = CreateUIObject("Row", card.transform);
        var rowLe = row.AddComponent<LayoutElement>();
        rowLe.minHeight = 46f;
        rowLe.preferredHeight = 46f;
        var hlg = row.AddComponent<HorizontalLayoutGroup>();
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = false;
        hlg.childForceExpandHeight = false;
        hlg.spacing = 12;
        hlg.childAlignment = TextAnchor.MiddleLeft;

        var numTxt = CreateTmpText("Num", row.transform, font, 24f, TextAlignmentOptions.MidlineLeft, ColorCyanAccent, $"<b>[{number}]</b>");
        AddFixedSize(numTxt.gameObject, 64f, 44f);

        var tTxt = CreateTmpText("Title", row.transform, font, 25f, TextAlignmentOptions.MidlineLeft, Color.white, $"<b>{title}</b>");
        tTxt.textWrappingMode = TextWrappingModes.NoWrap;
        var titleLe = tTxt.gameObject.AddComponent<LayoutElement>();
        titleLe.flexibleWidth = 1f;
        titleLe.preferredHeight = 44f;

        var tgTxt = CreateTmpText("Tag", row.transform, font, 19f, TextAlignmentOptions.MidlineRight, ColorCyanAccent, $"<b>[{tag}]</b>");
        tgTxt.textWrappingMode = TextWrappingModes.NoWrap;
        AddFixedSize(tgTxt.gameObject, 200f, 44f);

        var d = CreateUIObject("Div", card.transform);
        var dLe = d.AddComponent<LayoutElement>();
        dLe.minHeight = 2f;
        dLe.preferredHeight = 2f;
        var dImg = d.AddComponent<Image>();
        dImg.color = ColorBorder;
        dImg.raycastTarget = false;

        if (thumb != null)
        {
            var bodyRow = CreateUIObject("BodyRow", card.transform);
            var bodyHlg = bodyRow.AddComponent<HorizontalLayoutGroup>();
            bodyHlg.spacing = 22;
            bodyHlg.childControlWidth = true;
            bodyHlg.childControlHeight = true;
            bodyHlg.childForceExpandWidth = false;
            bodyHlg.childForceExpandHeight = false;
            bodyHlg.childAlignment = TextAnchor.MiddleLeft;

            float tw = isWide ? 204f : 132f;
            float th = isWide ? 134f : 172f;
            var picGo = CreateUIObject("Thumb", bodyRow.transform);
            AddFixedSize(picGo, tw, th);
            var picImg = picGo.AddComponent<Image>();
            picImg.sprite = thumb;
            picImg.preserveAspect = true;
            picImg.raycastTarget = false;

            var dTxt = CreateTmpText("Desc", bodyRow.transform, font, 23f, TextAlignmentOptions.MidlineLeft, ColorTextBody, desc);
            dTxt.textWrappingMode = TextWrappingModes.Normal;
            dTxt.lineSpacing = 7f;
            dTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;
        }
        else
        {
            var dTxt = CreateTmpText("Desc", card.transform, font, 23f, TextAlignmentOptions.TopLeft, ColorTextBody, desc);
            dTxt.textWrappingMode = TextWrappingModes.Normal;
            dTxt.lineSpacing = 7f;
        }
    }

    private static void CreateReticleEdge(string name, Transform parent, Vector2 min, Vector2 max, Vector2 size)
    {
        var go = CreateUIObject(name, parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;
        var img = go.AddComponent<Image>();
        img.color = new Color(30f / 255f, 58f / 255f, 138f / 255f, 0.45f);
        img.raycastTarget = false;
    }

    private static GameObject CreateSpriteBox(string name, Transform parent, float height, Color col, Sprite sprite)
    {
        var go = CreateUIObject(name, parent);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, height);
        var img = go.AddComponent<Image>();
        img.color = col;
        img.sprite = sprite;
        if (sprite != null) img.type = Image.Type.Sliced;
        img.raycastTarget = false;
        return go;
    }

    private static Image CreateIconImage(string name, Transform parent, Sprite sprite, float size, Color col)
    {
        var go = CreateUIObject(name, parent);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(size, size);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = col;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    private static TextMeshProUGUI CreateTmpText(string name, Transform parent, TMP_FontAsset font, float size, TextAlignmentOptions align, Color col, string content)
    {
        var go = CreateUIObject(name, parent);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.fontSize = size;
        tmp.alignment = align;
        tmp.color = col;
        tmp.text = content;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static GameObject CreateUIObject(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        if (parent != null) go.transform.SetParent(parent, false);
        return go;
    }

    private static void SetStretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static void CenterRect(RectTransform rt)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
    }

    private static void CreateCornerBracket(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, float w, float h, bool left, bool top)
    {
        var corner = CreateUIObject(name, parent);
        var cRect = corner.GetComponent<RectTransform>();
        cRect.anchorMin = anchorMin;
        cRect.anchorMax = anchorMax;
        cRect.pivot = pivot;
        cRect.sizeDelta = new Vector2(w, h);
        cRect.anchoredPosition = Vector2.zero;

        var hLine = CreateUIObject("HLine", corner.transform);
        var hRect = hLine.GetComponent<RectTransform>();
        hRect.anchorMin = new Vector2(left ? 0f : 1f, top ? 1f : 0f);
        hRect.anchorMax = hRect.anchorMin;
        hRect.pivot = new Vector2(left ? 0f : 1f, top ? 1f : 0f);
        hRect.sizeDelta = new Vector2(w, 5f);
        hRect.anchoredPosition = Vector2.zero;
        var hImg = hLine.AddComponent<Image>();
        hImg.color = ColorBlueAccent;
        hImg.raycastTarget = false;

        var vLine = CreateUIObject("VLine", corner.transform);
        var vRect = vLine.GetComponent<RectTransform>();
        vRect.anchorMin = new Vector2(left ? 0f : 1f, top ? 1f : 0f);
        vRect.anchorMax = vRect.anchorMin;
        vRect.pivot = new Vector2(left ? 0f : 1f, top ? 1f : 0f);
        vRect.sizeDelta = new Vector2(5f, h);
        vRect.anchoredPosition = Vector2.zero;
        var vImg = vLine.AddComponent<Image>();
        vImg.color = ColorBlueAccent;
        vImg.raycastTarget = false;
    }
}
