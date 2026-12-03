using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

public static class MainMenuBuilder
{
    // Palet Warna Desain Figma
    private static readonly Color ColorBgBase       = new Color(8f / 255f, 12f / 255f, 20f / 255f, 1f);      // #080C14
    private static readonly Color ColorTextWhite    = new Color(248f / 255f, 250f / 255f, 252f / 255f, 1f); // #F8FAFC
    private static readonly Color ColorTextBody     = new Color(203f / 255f, 213f / 255f, 225f / 255f, 1f); // #CBD5E1
    private static readonly Color ColorTextMuted    = new Color(148f / 255f, 163f / 255f, 184f / 255f, 1f); // #94A3B8
    private static readonly Color ColorTextDim      = new Color(100f / 255f, 116f / 255f, 139f / 255f, 1f); // #64748B
    private static readonly Color ColorCyanAccent   = new Color(34f / 255f, 211f / 255f, 238f / 255f, 1f);  // #22D3EE
    private static readonly Color ColorBlueAccent   = new Color(59f / 255f, 130f / 255f, 246f / 255f, 1f);  // #3B82F6
    private static readonly Color ColorSkyText      = new Color(186f / 255f, 230f / 255f, 253f / 255f, 1f); // #BAE6FD
    private static readonly Color ColorAmber        = new Color(245f / 255f, 158f / 255f, 11f / 255f, 1f);  // #F59E0B
    private static readonly Color ColorEmerald      = new Color(16f / 255f, 185f / 255f, 129f / 255f, 1f);  // #10B981
    private static readonly Color ColorPurple       = new Color(168f / 255f, 85f / 255f, 247f / 255f, 1f);  // #A855F7
    private static readonly Color ColorDangerText   = new Color(248f / 255f, 113f / 255f, 113f / 255f, 1f); // #F87171
    private static readonly Color ColorDangerDot    = new Color(239f / 255f, 68f / 255f, 68f / 255f, 1f);   // #EF4444
    private static readonly Color ColorDividerSlate = new Color(30f / 255f, 41f / 255f, 59f / 255f, 1f);    // #1E293B

    [MenuItem("Tools/Rebuild Main Menu (Figma Design)", false, 99)]
    [MenuItem("Tools/Reset & Rebuild Main Menu (Dangerous)", false, 100)]
    public static void BuildMainMenu()
    {
        if (!Application.isBatchMode)
        {
            if (!EditorUtility.DisplayDialog("Bangun Ulang Main Menu (Figma)",
                "Perintah ini akan membangun ulang Canvas di Assets/Scenes/MainMenu.unity sesuai desain Figma (Menu Awal, Berkas Kasus, Panduan Probe, Pairing Laptop, Tentang Tim).\n\nLanjutkan?",
                "Ya, Bangun Ulang", "Batal"))
            {
                return;
            }
        }

        BuildMainMenuDirect();
    }

    public static void BuildAllFigmaUI()
    {
        BuildMainMenuDirect();
        ARHudBuilder.BuildARHud();
        Debug.Log("[MainMenuBuilder] Seluruh UI MainMenu + AR HUD (ASS 2) selesai dibangun!");
    }

    public static void BuildMainMenuDirect()
    {
        string menuScenePath = "Assets/Scenes/MainMenu.unity";
        var activeScene = EditorSceneManager.OpenScene(menuScenePath, OpenSceneMode.Single);
        if (!activeScene.IsValid())
        {
            Debug.LogError($"[MainMenuBuilder] Gagal membuka scene {menuScenePath}");
            if (Application.isBatchMode) EditorApplication.Exit(1);
            return;
        }

        Debug.Log($"[MainMenuBuilder] Membangun Main Menu (Figma UI) di scene: {activeScene.name}...");

        EnsureAssetDirectories();
        EnsureLogosImported();
        EnsureBackgroundSprite();
        EnsureFigmaSpritesAndIconsImported();
        EnsureCardSpritesImported();
        AssetDatabase.Refresh();

        Sprite cardKasus1     = LoadSprite("Assets/UI/Cards/card_kasus_1.jpg");
        Sprite cardKasus2     = LoadSprite("Assets/UI/Cards/card_kasus_2.jpg");
        Sprite cardKasus3     = LoadSprite("Assets/UI/Cards/card_kasus_3.jpg");
        Sprite cardKasus4     = LoadSprite("Assets/UI/Cards/card_kasus_4.jpg");
        Sprite cardKasus5     = LoadSprite("Assets/UI/Cards/card_kasus_5.jpg");
        Sprite cardKasus6     = LoadSprite("Assets/UI/Cards/card_kasus_6.jpg");
        Sprite cardKasus7     = LoadSprite("Assets/UI/Cards/card_kasus_7.jpg");
        Sprite cardBlueprint  = LoadSprite("Assets/UI/Cards/card_blueprint.jpg");
        Sprite cardMagnifier  = LoadSprite("Assets/UI/Cards/card_magnifier.jpg");
        Sprite cardAbdomen    = LoadSprite("Assets/UI/Cards/card_abdomen.jpg");
        Sprite cardLebam      = LoadSprite("Assets/UI/Cards/card_lebam.jpg");
        Sprite cardThermometer = LoadSprite("Assets/UI/Cards/card_thermometer.jpg");

        Sprite logoTelkom  = FindSpriteByName("logo-telkom-university");
        Sprite logoFK      = FindSpriteByName("logo-fakultas-kedokteran");
        Sprite logoAutopsy = FindSpriteByName("logo-team-autopsy");
        Sprite bgSprite    = FindSpriteByName("background");

        Sprite sprCard         = LoadSprite("Assets/UI/Sprites/FigmaCard_9Slice.png");
        Sprite sprCardSelected = LoadSprite("Assets/UI/Sprites/FigmaCardSelected_9Slice.png");
        Sprite sprModal        = LoadSprite("Assets/UI/Sprites/FigmaModal_9Slice.png");
        Sprite sprInnerBox     = LoadSprite("Assets/UI/Sprites/FigmaInnerBox_9Slice.png");
        Sprite sprHeroGrad     = LoadSprite("Assets/UI/Sprites/FigmaHeroGrad_9Slice.png");
        Sprite sprQuit         = LoadSprite("Assets/UI/Sprites/FigmaQuit_9Slice.png");
        Sprite sprPill         = LoadSprite("Assets/UI/Sprites/FigmaPill_9Slice.png");
        Sprite sprBtnDark      = LoadSprite("Assets/UI/Sprites/FigmaBtnDark_9Slice.png");
        Sprite sprBtnBlue      = LoadSprite("Assets/UI/Sprites/FigmaBtnBlue_9Slice.png");
        Sprite sprWhitePlate   = LoadSprite("Assets/UI/Sprites/FigmaWhitePlate_9Slice.png");

        Sprite icTarget       = LoadSprite("Assets/UI/Icons/icon_target.png");
        Sprite icFolder       = LoadSprite("Assets/UI/Icons/icon_folder.png");
        Sprite icDoc          = LoadSprite("Assets/UI/Icons/icon_doc.png");
        Sprite icBolt         = LoadSprite("Assets/UI/Icons/icon_bolt.png");
        Sprite icInfo         = LoadSprite("Assets/UI/Icons/icon_info.png");
        Sprite icChevronRight = LoadSprite("Assets/UI/Icons/icon_chevron_right.png");
        Sprite icArrowRight   = LoadSprite("Assets/UI/Icons/icon_arrow_right.png");
        Sprite icCheck        = LoadSprite("Assets/UI/Icons/icon_check.png");
        Sprite icClose        = LoadSprite("Assets/UI/Icons/icon_close.png");
        Sprite icDot          = LoadSprite("Assets/UI/Icons/icon_dot.png");

        TMP_FontAsset font = GetPreferredFont();

        // 1. Setup EventSystem
        SetupEventSystem();

        // 2. Hapus Canvas lama jika ada
        CleanupOldObjects();

        // 3. Canvas Root (1080 x 1920 Portrait)
        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;

        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasGo.AddComponent<GraphicRaycaster>();

        // 4. Background Gelap Taktis + Subtle Grid Animasi
        var baseBg = CreateUIObject("SolidBackdrop", canvasGo.transform);
        SetStretch(baseBg.GetComponent<RectTransform>());
        var baseBgImg = baseBg.AddComponent<Image>();
        baseBgImg.color = ColorBgBase;
        baseBgImg.raycastTarget = false;

        var bgGo = CreateUIObject("Background", canvasGo.transform);
        SetStretch(bgGo.GetComponent<RectTransform>());
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = new Color(1f, 1f, 1f, 0.25f);
        bgImg.sprite = bgSprite;
        bgImg.raycastTarget = false;
        bgGo.AddComponent<AnimatedBackground>();

        var overlayGo = CreateUIObject("DarkOverlay", canvasGo.transform);
        SetStretch(overlayGo.GetComponent<RectTransform>());
        var overlayImg = overlayGo.AddComponent<Image>();
        overlayImg.color = new Color(7f / 255f, 11f / 255f, 19f / 255f, 0.72f);
        overlayImg.raycastTarget = false;

        // 5. MenuController Root
        var menuControllerGo = new GameObject("MenuController");
        var mainMenu = menuControllerGo.AddComponent<MainMenu>();

        // =====================================================================
        // PANEL 0: SPLASH SCREEN (SEQUENSIAL 3 LOGO HD)
        // =====================================================================
        var splashGo = CreateModalOverlay("SplashScreenPanel", canvasGo.transform);
        splashGo.GetComponent<Image>().color = ColorBgBase;
        var wholeSplashCg = splashGo.AddComponent<CanvasGroup>();
        var splashSeq = splashGo.AddComponent<SplashScreenSequence>();
        splashSeq.wholeSplashGroup = wholeSplashCg;
        splashSeq.mainMenu = mainMenu;

        var splashBtn = splashGo.AddComponent<Button>();
        splashBtn.targetGraphic = splashGo.GetComponent<Image>();

        var splashCenter = CreateUIObject("SplashCenter", splashGo.transform);
        var scRect = splashCenter.GetComponent<RectTransform>();
        scRect.anchorMin = new Vector2(0.5f, 0.5f);
        scRect.anchorMax = new Vector2(0.5f, 0.5f);
        scRect.pivot = new Vector2(0.5f, 0.5f);
        scRect.sizeDelta = new Vector2(940f, 160f);
        scRect.anchoredPosition = Vector2.zero;

        var plateCg = splashCenter.AddComponent<CanvasGroup>();
        splashSeq.plateGroup = plateCg;

        var splashPlate = CreateUIObject("SplashLogoPlate", splashCenter.transform);
        SetStretch(splashPlate.GetComponent<RectTransform>());
        var spImg = splashPlate.AddComponent<Image>();
        spImg.color = Color.white;
        spImg.sprite = sprWhitePlate;
        if (sprWhitePlate != null) spImg.type = Image.Type.Sliced;
        spImg.raycastTarget = false;

        var spHlg = splashPlate.AddComponent<HorizontalLayoutGroup>();
        spHlg.padding = new RectOffset(24, 24, 15, 15);
        spHlg.spacing = 24;
        spHlg.childControlWidth = false;
        spHlg.childControlHeight = false;
        spHlg.childForceExpandWidth = false;
        spHlg.childForceExpandHeight = false;
        spHlg.childAlignment = TextAnchor.MiddleCenter;

        var l1Go = CreateImageItem("LogoTelkom", splashPlate.transform, logoTelkom, 220f, 72f);
        splashSeq.logo1Group = l1Go.AddComponent<CanvasGroup>();
        var d1Go = CreateDivider("Div1", splashPlate.transform, new Color(203f / 255f, 213f / 255f, 225f / 255f), 2f, 55f);
        splashSeq.div1Group = d1Go.AddComponent<CanvasGroup>();
        var l2Go = CreateImageItem("LogoFK", splashPlate.transform, logoFK, 260f, 72f);
        splashSeq.logo2Group = l2Go.AddComponent<CanvasGroup>();
        var d2Go = CreateDivider("Div2", splashPlate.transform, new Color(203f / 255f, 213f / 255f, 225f / 255f), 2f, 55f);
        splashSeq.div2Group = d2Go.AddComponent<CanvasGroup>();
        var l3Go = CreateImageItem("LogoAutopsy", splashPlate.transform, logoAutopsy, 95f, 82f);
        splashSeq.logo3Group = l3Go.AddComponent<CanvasGroup>();

        var btnSkip = CreateTextButton("BtnSkipSplash", splashGo.transform, font, "LEWATI >", Color.clear, ColorCyanAccent, 180f, 50f, 20f);
        var skipRect = btnSkip.GetComponent<RectTransform>();
        skipRect.anchorMin = new Vector2(1f, 1f);
        skipRect.anchorMax = new Vector2(1f, 1f);
        skipRect.pivot = new Vector2(1f, 1f);
        skipRect.anchoredPosition = new Vector2(-40f, -55f);

        // =====================================================================
        // PANEL 1: MENU AWAL (SESUAI DESAIN FIGMA 153:2)
        // =====================================================================
        var panelMenuGo = CreateUIObject("PanelMenu", canvasGo.transform);
        SetStretch(panelMenuGo.GetComponent<RectTransform>());

        var centerContainer = CreateUIObject("CenterContainer", panelMenuGo.transform);
        var ccRect = centerContainer.GetComponent<RectTransform>();
        ccRect.anchorMin = new Vector2(0.5f, 0.5f);
        ccRect.anchorMax = new Vector2(0.5f, 0.5f);
        ccRect.pivot = new Vector2(0.5f, 0.5f);
        ccRect.sizeDelta = new Vector2(980f, 1860f);
        ccRect.anchoredPosition = Vector2.zero;

        var ccVlg = centerContainer.AddComponent<VerticalLayoutGroup>();
        ccVlg.padding = new RectOffset(0, 0, 24, 16);
        ccVlg.spacing = 0;
        ccVlg.childControlWidth = true;
        ccVlg.childControlHeight = false;
        ccVlg.childForceExpandWidth = true;
        ccVlg.childForceExpandHeight = false;
        ccVlg.childAlignment = TextAnchor.UpperCenter;

        // 1. Plat Putih 3 Logo
        var logoPlate = CreateSpriteBox("LogoPlate", centerContainer.transform, 126f, Color.white, sprWhitePlate);
        var lpHlg = logoPlate.AddComponent<HorizontalLayoutGroup>();
        lpHlg.padding = new RectOffset(24, 24, 14, 14);
        lpHlg.spacing = 26;
        lpHlg.childControlWidth = false;
        lpHlg.childControlHeight = false;
        lpHlg.childForceExpandWidth = false;
        lpHlg.childForceExpandHeight = false;
        lpHlg.childAlignment = TextAnchor.MiddleCenter;

        CreateImageItem("LogoTelkom", logoPlate.transform, logoTelkom, 185f, 76f);
        CreateDivider("Div1", logoPlate.transform, new Color(203f / 255f, 213f / 255f, 225f / 255f), 2f, 54f);
        CreateImageItem("LogoFK", logoPlate.transform, logoFK, 260f, 72f);
        CreateDivider("Div2", logoPlate.transform, new Color(203f / 255f, 213f / 255f, 225f / 255f), 2f, 54f);
        CreateImageItem("LogoAutopsy", logoPlate.transform, logoAutopsy, 90f, 80f);

        AddVerticalSpacer(centerContainer.transform, 28f);

        // 2. Identitas & Judul (Pill Badge + PMI FORENSIC CLOCK + Subtitle)
        var headerBox = CreateUIObject("HeaderIdentity", centerContainer.transform);
        headerBox.GetComponent<RectTransform>().sizeDelta = new Vector2(980f, 184f);
        var hbVlg = headerBox.AddComponent<VerticalLayoutGroup>();
        hbVlg.spacing = 10;
        hbVlg.childControlWidth = false;
        hbVlg.childControlHeight = false;
        hbVlg.childAlignment = TextAnchor.MiddleCenter;

        var pillWrap = CreateSpriteBox("IdentityPill", headerBox.transform, 50f, Color.white, sprPill);
        pillWrap.GetComponent<RectTransform>().sizeDelta = new Vector2(760f, 50f);
        var pwHlg = pillWrap.AddComponent<HorizontalLayoutGroup>();
        pwHlg.padding = new RectOffset(22, 22, 6, 6);
        pwHlg.spacing = 12;
        pwHlg.childControlWidth = false;
        pwHlg.childControlHeight = false;
        pwHlg.childForceExpandWidth = false;
        pwHlg.childForceExpandHeight = false;
        pwHlg.childAlignment = TextAnchor.MiddleCenter;

        var pillDot = CreateIconImage("PillDot", pillWrap.transform, icDot, 14f, ColorCyanAccent);
        var pillTxt = CreateText("PillText", pillWrap.transform, font, 20f, TextAlignmentOptions.Center, ColorCyanAccent,
            "<b>FK TELKOM UNIVERSITY × TIM A.U.T.O.P.S.Y.</b>");
        pillTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(660f, 36f);

        var mainTitleTxt = CreateText("MainTitle", headerBox.transform, font, 58f, TextAlignmentOptions.Center, ColorTextWhite,
            "<b>PMI FORENSIC CLOCK</b>");
        mainTitleTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(960f, 70f);

        var subTitleTxt = CreateText("SubTitle", headerBox.transform, font, 24f, TextAlignmentOptions.Center, ColorTextMuted,
            "Mobile AR Field Unit // Hardcore Deduction");
        subTitleTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(960f, 36f);

        AddVerticalSpacer(centerContainer.transform, 44f);

        // 3. Kartu Koneksi Workstation (KONEKSI WORKSTATION + PAIR ROOM)
        var wsCard = CreateSpriteBox("WorkstationCard", centerContainer.transform, 138f, Color.white, sprCard);
        var wsHlg = wsCard.AddComponent<HorizontalLayoutGroup>();
        wsHlg.padding = new RectOffset(28, 24, 18, 18);
        wsHlg.spacing = 18;
        wsHlg.childControlWidth = false;
        wsHlg.childControlHeight = true;
        wsHlg.childForceExpandWidth = false;
        wsHlg.childForceExpandHeight = false;
        wsHlg.childAlignment = TextAnchor.MiddleLeft;

        var wsDotBox = CreateUIObject("WsDotBox", wsCard.transform);
        wsDotBox.GetComponent<RectTransform>().sizeDelta = new Vector2(28f, 80f);
        var wsDot = CreateIconImage("WsDot", wsDotBox.transform, icDot, 22f, ColorEmerald);
        var wsDotRect = wsDot.GetComponent<RectTransform>();
        wsDotRect.anchorMin = new Vector2(0.5f, 0.5f);
        wsDotRect.anchorMax = new Vector2(0.5f, 0.5f);
        wsDotRect.pivot = new Vector2(0.5f, 0.5f);
        wsDotRect.anchoredPosition = Vector2.zero;

        var wsInfoCol = CreateUIObject("WsInfoCol", wsCard.transform);
        wsInfoCol.GetComponent<RectTransform>().sizeDelta = new Vector2(640f, 92f);
        var wicVlg = wsInfoCol.AddComponent<VerticalLayoutGroup>();
        wicVlg.spacing = 4;
        wicVlg.childControlWidth = true;
        wicVlg.childControlHeight = false;
        wicVlg.childAlignment = TextAnchor.MiddleLeft;

        var wsLabel = CreateText("WsLabel", wsInfoCol.transform, font, 19f, TextAlignmentOptions.Left, ColorTextDim,
            "<b>KONEKSI WORKSTATION:</b>");
        wsLabel.GetComponent<RectTransform>().sizeDelta = new Vector2(640f, 28f);

        var wsStatus = CreateText("WsStatusText", wsInfoCol.transform, font, 26f, TextAlignmentOptions.Left, ColorEmerald,
            "<b>BELUM PAIRING // SIAP LINK</b>");
        wsStatus.GetComponent<RectTransform>().sizeDelta = new Vector2(640f, 38f);

        var btnPairRoom = CreateStyledSpriteButton("BtnPairRoom", wsCard.transform, font, "<b>PAIR ROOM</b>",
            Color.white, new Color(96f / 255f, 165f / 255f, 250f / 255f, 1f), 220f, 74f, sprBtnDark, 21f);

        AddVerticalSpacer(centerContainer.transform, 58f);

        // 4. Hero CTA: MULAI INVESTIGASI AR
        var btnMulaiGo = CreateSpriteBox("BtnMulai", centerContainer.transform, 236f, Color.white, sprHeroGrad);
        var btnMulai = btnMulaiGo.AddComponent<Button>();
        var bmImg = btnMulaiGo.GetComponent<Image>();
        bmImg.raycastTarget = true;
        btnMulai.targetGraphic = bmImg;

        var bmHlg = btnMulaiGo.AddComponent<HorizontalLayoutGroup>();
        bmHlg.padding = new RectOffset(32, 32, 24, 24);
        bmHlg.spacing = 24;
        bmHlg.childControlWidth = false;
        bmHlg.childControlHeight = false;
        bmHlg.childForceExpandWidth = false;
        bmHlg.childForceExpandHeight = false;
        bmHlg.childAlignment = TextAnchor.MiddleLeft;

        // Icon kiri Hero
        var heroIconBox = CreateSpriteBox("HeroIconBox", btnMulaiGo.transform, 108f, new Color(1f, 1f, 1f, 0.16f), sprBtnDark);
        heroIconBox.GetComponent<RectTransform>().sizeDelta = new Vector2(108f, 108f);
        var hiCenter = CreateIconImage("IconTarget", heroIconBox.transform, icTarget, 58f, Color.white);
        CenterRect(hiCenter.GetComponent<RectTransform>());

        // Kolom Teks Hero
        var heroTextCol = CreateUIObject("HeroTextCol", btnMulaiGo.transform);
        heroTextCol.GetComponent<RectTransform>().sizeDelta = new Vector2(675f, 160f);
        var htcVlg = heroTextCol.AddComponent<VerticalLayoutGroup>();
        htcVlg.spacing = 6;
        htcVlg.childControlWidth = true;
        htcVlg.childControlHeight = false;
        htcVlg.childAlignment = TextAnchor.MiddleLeft;

        var hTop = CreateText("SubTop", heroTextCol.transform, font, 21f, TextAlignmentOptions.Left, ColorSkyText,
            "<b>INSTRUMEN FISIK</b>");
        hTop.GetComponent<RectTransform>().sizeDelta = new Vector2(675f, 30f);

        var hMain = CreateText("MainLabel", heroTextCol.transform, font, 37f, TextAlignmentOptions.Left, Color.white,
            "<b>MULAI INVESTIGASI AR</b>");
        hMain.GetComponent<RectTransform>().sizeDelta = new Vector2(675f, 48f);

        var hBot = CreateText("SubBot", heroTextCol.transform, font, 22f, TextAlignmentOptions.Left, new Color(224f / 255f, 242f / 255f, 254f / 255f, 0.92f),
            "Termometer Rektal • Lebam • Kepala • Abdomen");
        hBot.GetComponent<RectTransform>().sizeDelta = new Vector2(675f, 34f);

        // Panah kanan Hero
        var heroArrowCircle = CreateSpriteBox("HeroArrowCircle", btnMulaiGo.transform, 76f, new Color(1f, 1f, 1f, 0.18f), sprPill);
        heroArrowCircle.GetComponent<RectTransform>().sizeDelta = new Vector2(76f, 76f);
        var haImg = CreateIconImage("IconChevron", heroArrowCircle.transform, icChevronRight, 34f, Color.white);
        CenterRect(haImg.GetComponent<RectTransform>());

        AddVerticalSpacer(centerContainer.transform, 52f);

        // 5. Grid 2x2 Kartu Fitur (Berkas Kasus, Panduan Probe, Pairing Laptop, Tentang Tim)
        var gridContainer = CreateUIObject("MenuGrid2x2", centerContainer.transform);
        gridContainer.GetComponent<RectTransform>().sizeDelta = new Vector2(980f, 658f);
        var grid = gridContainer.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(472f, 312f);
        grid.spacing = new Vector2(36f, 34f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 2;
        grid.childAlignment = TextAnchor.UpperCenter;

        var btnBerkasKasus = CreateFigmaGridCard("BtnBerkasKasus", gridContainer.transform, font, sprCard, sprBtnDark,
            icFolder, ColorAmber, "7 KASUS", "Berkas Kasus", "Pilih skenario TKP");

        var btnPanduanProbe = CreateFigmaGridCard("BtnManualBook", gridContainer.transform, font, sprCard, sprBtnDark,
            icDoc, ColorEmerald, "HARDCORE", "Panduan Probe", "Cara uji fisik TKP");

        var btnPairingLaptop = CreateFigmaGridCard("BtnPairingLaptop", gridContainer.transform, font, sprCard, sprBtnDark,
            icBolt, ColorBlueAccent, "WEBRTC", "Pairing Laptop", "Koneksi Room Key");

        var btnTentangTim = CreateFigmaGridCard("BtnAbout", gridContainer.transform, font, sprCard, sprBtnDark,
            icInfo, ColorPurple, "KREDIT", "Tentang Tim", "FK Tel-U × A.U.T.O.P.S.Y.");

        AddVerticalSpacer(centerContainer.transform, 74f);

        // 6. Tombol KELUAR APLIKASI (Bawah)
        var btnQuitGo = CreateSpriteBox("BtnQuit", centerContainer.transform, 112f, Color.white, sprQuit);
        var btnQuit = btnQuitGo.AddComponent<Button>();
        var bqImg = btnQuitGo.GetComponent<Image>();
        bqImg.raycastTarget = true;
        btnQuit.targetGraphic = bqImg;

        var bqHlg = btnQuitGo.AddComponent<HorizontalLayoutGroup>();
        bqHlg.spacing = 14;
        bqHlg.childControlWidth = false;
        bqHlg.childControlHeight = false;
        bqHlg.childForceExpandWidth = false;
        bqHlg.childForceExpandHeight = false;
        bqHlg.childAlignment = TextAnchor.MiddleCenter;

        CreateIconImage("QuitDot", btnQuitGo.transform, icDot, 18f, ColorDangerDot);
        var quitTxt = CreateText("QuitLabel", btnQuitGo.transform, font, 26f, TextAlignmentOptions.Left, ColorDangerText,
            "<b>KELUAR APLIKASI</b>");
        quitTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(252f, 44f);

        AddVerticalSpacer(centerContainer.transform, 28f);

        // 7. Footer Halus
        var footerBox = CreateUIObject("FooterBox", centerContainer.transform);
        footerBox.GetComponent<RectTransform>().sizeDelta = new Vector2(980f, 52f);
        var footTxt = CreateText("FooterText", footerBox.transform, font, 17f, TextAlignmentOptions.Center, ColorTextDim,
            "PMI FORENSIC CLOCK AR • PROBE UNIT V4.8.2 • FK TELKOM UNIVERSITY");
        SetStretch(footTxt.GetComponent<RectTransform>());

        // =====================================================================
        // MODAL 1: BERKAS KASUS FORENSIK (1 - 7) (SESUAI FIGMA 157:2)
        // =====================================================================
        var panelKasusGo = CreateModalOverlay("PanelKasus", canvasGo.transform);
        var kasusCard = CreateModalCard("KasusModalCard", panelKasusGo.transform, 980f, 1520f, sprModal);
        var kcVlg = kasusCard.AddComponent<VerticalLayoutGroup>();
        kcVlg.padding = new RectOffset(28, 28, 26, 26);
        kcVlg.spacing = 18;
        kcVlg.childControlWidth = true;
        kcVlg.childControlHeight = false;

        // Header Modal Kasus
        var kasusHdr = CreateUIObject("Header", kasusCard.transform);
        kasusHdr.GetComponent<RectTransform>().sizeDelta = new Vector2(924f, 64f);
        var khHlg = kasusHdr.AddComponent<HorizontalLayoutGroup>();
        khHlg.spacing = 14;
        khHlg.childControlWidth = false;
        khHlg.childControlHeight = false;
        khHlg.childAlignment = TextAnchor.MiddleLeft;

        CreateIconImage("HdrDot", kasusHdr.transform, icDot, 18f, ColorAmber);
        var khTitle = CreateText("Title", kasusHdr.transform, font, 26f, TextAlignmentOptions.Left, ColorTextWhite,
            "<b>BERKAS KASUS FORENSIK (1 - 7)</b>");
        khTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(810f, 44f);
        var btnKasusClose = CreateIconButton("BtnCloseKasus", kasusHdr.transform, sprBtnDark, icClose, ColorTextMuted, 56f, 56f);

        CreateDivider("HeaderDiv", kasusCard.transform, ColorDividerSlate, 0f, 2f);

        // Scrollable List 7 Kasus
        var kasusScroll = CreateScrollableContainer("KasusScroll", kasusCard.transform, 924f, 1260f);
        var caseDefinitions = new (string code, string name, string desc, Sprite thumb)[]
        {
            ("[CS-01]", "BATHROOM AC // 20°C", "Kamar mandi ber-AC tertutup. Pakaian tipis kering.", cardKasus1),
            ("[CS-02]", "WAREHOUSE HEAT // 33°C", "Gudang pabrik tertutup tanpa sirkulasi. Jaket tebal.", cardKasus2),
            ("[CS-03]", "OPEN ORCHARD // 24°C", "Area kebun buah terbuka, fase dekomposisi lanjut.", cardKasus3),
            ("[CS-04]", "FRESHWATER SUBMERSION // 22°C", "Tenggelam di danau air tawar tenang, pakaian basah.", cardKasus4),
            ("[CS-05]", "SALTWATER SUBMERSION // 26°C", "Tenggelam di perairan dermaga air laut asin.", cardKasus5),
            ("[CS-06]", "MECHANICAL ASPHYXIA // 18°C", "Korban tergantung vertikal di kamar dingin ber-AC.", cardKasus6),
            ("[CS-07]", "METHANOL TOXICITY // 24°C", "Intoksikasi minuman oplosan di ruangan tertutup.", cardKasus7)
        };

        var caseButtons = new List<Button>();
        var caseCardImgs = new List<Image>();
        var caseActionBgs = new List<Image>();
        var caseActionIcons = new List<Image>();

        for (int i = 0; i < caseDefinitions.Length; i++)
        {
            var cDef = caseDefinitions[i];
            var itemGo = CreateSpriteBox($"CaseItem_{i + 1}", kasusScroll, 192f, Color.white, sprCard);
            var itemImg = itemGo.GetComponent<Image>();
            itemImg.raycastTarget = true;
            var itemBtn = itemGo.AddComponent<Button>();
            itemBtn.targetGraphic = itemImg;

            var itemHlg = itemGo.AddComponent<HorizontalLayoutGroup>();
            itemHlg.padding = new RectOffset(20, 22, 16, 16);
            itemHlg.spacing = 18;
            itemHlg.childControlWidth = false;
            itemHlg.childControlHeight = false;
            itemHlg.childAlignment = TextAnchor.MiddleLeft;

            CreateImageItem("CaseThumb", itemGo.transform, cDef.thumb, 118f, 158f);

            var textCol = CreateUIObject("TextCol", itemGo.transform);
            textCol.GetComponent<RectTransform>().sizeDelta = new Vector2(634f, 146f);
            var tcVlg = textCol.AddComponent<VerticalLayoutGroup>();
            tcVlg.spacing = 8;
            tcVlg.childControlWidth = true;
            tcVlg.childControlHeight = false;
            tcVlg.childAlignment = TextAnchor.MiddleLeft;

            var titleLine = CreateText("CaseTitle", textCol.transform, font, 23f, TextAlignmentOptions.Left, ColorTextWhite,
                $"<color=#38BDF8><b>{cDef.code}</b></color>  <b>{cDef.name}</b>");
            titleLine.GetComponent<RectTransform>().sizeDelta = new Vector2(634f, 36f);

            var descLine = CreateText("CaseDesc", textCol.transform, font, 20f, TextAlignmentOptions.TopLeft, ColorTextMuted,
                cDef.desc);
            descLine.textWrappingMode = TextWrappingModes.Normal;
            descLine.GetComponent<RectTransform>().sizeDelta = new Vector2(634f, 64f);

            var actBgGo = CreateSpriteBox("ActionCircle", itemGo.transform, 56f, ColorDividerSlate, sprPill);
            actBgGo.GetComponent<RectTransform>().sizeDelta = new Vector2(56f, 56f);
            var actIconImg = CreateIconImage("ActionIcon", actBgGo.transform, icArrowRight, 28f, ColorTextMuted);
            CenterRect(actIconImg.GetComponent<RectTransform>());

            caseButtons.Add(itemBtn);
            caseCardImgs.Add(itemImg);
            caseActionBgs.Add(actBgGo.GetComponent<Image>());
            caseActionIcons.Add(actIconImg);
        }

        CreateDivider("FooterDiv", kasusCard.transform, ColorDividerSlate, 0f, 2f);
        var kasusFooter = CreateText("KasusFooter", kasusCard.transform, font, 19f, TextAlignmentOptions.Center, ColorTextDim,
            "Pilih kasus atau scan kartu fisik di AR untuk sinkronisasi dengan Dashboard Laptop.");
        kasusFooter.enableWordWrapping = true;
        kasusFooter.GetComponent<RectTransform>().sizeDelta = new Vector2(924f, 62f);

        // =====================================================================
        // MODAL 2: PANDUAN PROBE / PROTOKOL PEMERIKSAAN TKP (SESUAI FIGMA 158:2)
        // =====================================================================
        var panelManualGo = CreateModalOverlay("PanelManual", canvasGo.transform);
        var manualCard = CreateModalCard("ManualCard", panelManualGo.transform, 980f, 1580f, sprModal);
        var manualBook = panelManualGo.AddComponent<ManualBook>();

        var mcVlg = manualCard.AddComponent<VerticalLayoutGroup>();
        mcVlg.padding = new RectOffset(28, 28, 26, 26);
        mcVlg.spacing = 18;
        mcVlg.childControlWidth = true;
        mcVlg.childControlHeight = false;

        // Header Modal Panduan
        var manHdr = CreateUIObject("Header", manualCard.transform);
        manHdr.GetComponent<RectTransform>().sizeDelta = new Vector2(924f, 64f);
        var mhHlg = manHdr.AddComponent<HorizontalLayoutGroup>();
        mhHlg.spacing = 14;
        mhHlg.childControlWidth = false;
        mhHlg.childControlHeight = false;
        mhHlg.childAlignment = TextAnchor.MiddleLeft;

        CreateIconImage("HdrDot", manHdr.transform, icDot, 18f, ColorEmerald);
        var mhTitle = CreateText("Title", manHdr.transform, font, 26f, TextAlignmentOptions.Left, ColorTextWhite,
            "<b>PROTOKOL PEMERIKSAAN TKP</b>");
        mhTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(810f, 44f);
        var btnManualClose = CreateIconButton("BtnCloseManual", manHdr.transform, sprBtnDark, icClose, ColorTextMuted, 56f, 56f);

        CreateDivider("ManualDiv", manualCard.transform, ColorDividerSlate, 0f, 2f);

        var pagesContainer = CreateUIObject("PagesContainer", manualCard.transform);
        pagesContainer.GetComponent<RectTransform>().sizeDelta = new Vector2(924f, 1210f);

        // Halaman 1: Protokol 4 Tahap (dengan thumbnail kartu visual)
        var page1 = CreateProtocolStagePage("Page1_ProtokolTKP", pagesContainer.transform, font, sprInnerBox, sprPill,
            new (string badge, Color badgeColor, string desc, Sprite thumb, bool isWide)[]
            {
                ("[TAHAP 1] SCAN KARTU KASUS", ColorBlueAccent,
                 "Scan Kartu Kasus (1–7) untuk memuat skenario TKP, suhu ruangan, & pakaian korban.",
                 cardKasus1, false),
                ("[TAHAP 2] SCAN BLUEPRINT TUBUH", ColorAmber,
                 "Arahkan kamera ke Blueprint Tubuh.\n• Geser 1 jari: Putar 360°.\n• Cubit 2 jari: Zoom detail.",
                 cardBlueprint, true),
                ("[TAHAP 3] SCAN & TEKAN PROBE", ColorPurple,
                 "Dekatkan kartu tindakan ke tubuh atau tekan langsung lebam 3D selama 3 detik (uji blanching).",
                 cardLebam, false),
                ("[TAHAP 4] DEDUKSI & DASHBOARD", ColorEmerald,
                 "Catat suhu rektal & tanda klinis dari AR, lalu hitung PMI di Dashboard Web Laptop.",
                 cardThermometer, false)
            });

        // Halaman 2: Penjelasan 6 Kartu Boardgame (dengan gambar asli tiap kartu)
        var page2 = CreateManualPageWithCards("Page2_PenjelasanKartu", pagesContainer.transform, font, sprInnerBox,
            new (string number, string title, string tag, string desc, Sprite thumb, bool isWide)[]
            {
                ("01", "KARTU KASUS (1 - 7)", "SKENARIO TKP",
                 "Memuat skenario penemuan korban, suhu lingkungan (°C), & insulasi pakaian.",
                 cardKasus1, false),
                ("02", "BLUEPRINT TUBUH", "TARGET UTAMA",
                 "Papan utama AR yang memunculkan model 3D jenazah untuk diperiksa.",
                 cardBlueprint, true),
                ("03", "TERMOMETER REKTAL", "ALGOR MORTIS",
                 "Mengukur suhu inti rektal digital untuk kalkulasi Nomogram Henssge.",
                 cardThermometer, false),
                ("04", "UJI TEKAN LEBAM", "LIVOR MORTIS",
                 "Tekan 3 detik untuk melihat lebam memudar (< 8 jam) atau menetap (> 8 jam).",
                 cardLebam, false),
                ("05", "KACA PEMBESAR", "CRANIUM & LEHER",
                 "Mendeteksi busa hidung/mulut, sianosis bibir, petechiae, & jejas jerat leher.",
                 cardMagnifier, false),
                ("06", "INSPEKSI ABDOMEN", "DEKOMPOSISI",
                 "Mengamati marbling pembuluh vena & bercak hijau sekum (pembusukan awal).",
                 cardAbdomen, false)
            });
        page2.SetActive(false);

        // Bar Navigasi Halaman
        var navBar = CreateUIObject("NavBar", manualCard.transform);
        navBar.GetComponent<RectTransform>().sizeDelta = new Vector2(924f, 60f);
        var nbHlg = navBar.AddComponent<HorizontalLayoutGroup>();
        nbHlg.spacing = 16;
        nbHlg.childControlWidth = false;
        nbHlg.childControlHeight = true;
        nbHlg.childForceExpandWidth = false;
        nbHlg.childForceExpandHeight = false;
        nbHlg.childAlignment = TextAnchor.MiddleCenter;

        var btnPrev = CreateStyledSpriteButton("BtnPrev", navBar.transform, font, "< TAHAP TKP", Color.white, ColorTextBody, 250f, 56f, sprBtnDark, 19f);
        var pageIndTxt = CreateText("PageIndicator", navBar.transform, font, 20f, TextAlignmentOptions.Center, ColorCyanAccent, "Halaman 1 / 2");
        pageIndTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(360f, 50f);
        var btnNext = CreateStyledSpriteButton("BtnNext", navBar.transform, font, "6 KARTU >", Color.white, ColorTextBody, 250f, 56f, sprBtnDark, 19f);

        // Tombol Bawah: MENGERTI // KEMBALI
        var btnManualBack = CreateStyledSpriteButton("BtnManualBack", manualCard.transform, font, "<b>MENGERTI // KEMBALI</b>",
            Color.white, Color.white, 924f, 84f, sprBtnBlue, 23f);

        manualBook.pages = new List<GameObject> { page1, page2 };
        manualBook.btnPrev = btnPrev;
        manualBook.btnNext = btnNext;
        manualBook.pageIndicator = pageIndTxt;

        // =====================================================================
        // MODAL 3: PAIRING LAPTOP (HARDWARE LINK CONFIG) (SESUAI FIGMA 159:2)
        // =====================================================================
        var panelPairingGo = CreateModalOverlay("PanelPairing", canvasGo.transform);
        var pairingCard = CreateModalCard("PairingCard", panelPairingGo.transform, 920f, 770f, sprModal);
        var pcVlg = pairingCard.AddComponent<VerticalLayoutGroup>();
        pcVlg.padding = new RectOffset(44, 44, 40, 36);
        pcVlg.spacing = 28;
        pcVlg.childControlWidth = true;
        pcVlg.childControlHeight = false;

        // Header: HARDWARE LINK CONFIG  |  DIN-ISO
        var pairHdr = CreateUIObject("Header", pairingCard.transform);
        pairHdr.GetComponent<RectTransform>().sizeDelta = new Vector2(832f, 48f);
        var phHlg = pairHdr.AddComponent<HorizontalLayoutGroup>();
        phHlg.childControlWidth = false;
        phHlg.childControlHeight = true;
        phHlg.childForceExpandWidth = false;
        phHlg.childForceExpandHeight = false;
        phHlg.childAlignment = TextAnchor.MiddleLeft;

        var phTitle = CreateText("Title", pairHdr.transform, font, 30f, TextAlignmentOptions.Left, ColorTextWhite,
            "<b>HARDWARE LINK CONFIG</b>");
        phTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(682f, 46f);
        var phTag = CreateText("Tag", pairHdr.transform, font, 22f, TextAlignmentOptions.Right, ColorTextDim,
            "DIN-ISO");
        phTag.GetComponent<RectTransform>().sizeDelta = new Vector2(150f, 46f);

        CreateDivider("PairDiv", pairingCard.transform, ColorDividerSlate, 0f, 2f);

        var pairDesc = CreateText("Desc", pairingCard.transform, font, 24f, TextAlignmentOptions.TopLeft, ColorTextMuted,
            "Masukkan kode ruangan yang ditampilkan pada workstation laptop (contoh: PMI-W4K2):");
        pairDesc.textWrappingMode = TextWrappingModes.Normal;
        pairDesc.GetComponent<RectTransform>().sizeDelta = new Vector2(832f, 80f);

        // Input Field Room Key
        var inputBoxGo = CreateSpriteBox("RoomCodeInput", pairingCard.transform, 136f, Color.white, sprInnerBox);
        var inputField = inputBoxGo.AddComponent<TMP_InputField>();
        inputBoxGo.GetComponent<Image>().raycastTarget = true;

        var textArea = CreateUIObject("Text Area", inputBoxGo.transform);
        var taRect = textArea.GetComponent<RectTransform>();
        SetStretch(taRect);
        taRect.offsetMin = new Vector2(20f, 10f);
        taRect.offsetMax = new Vector2(-20f, -10f);
        textArea.AddComponent<RectMask2D>();

        var placeholderTxt = CreateText("Placeholder", textArea.transform, font, 40f, TextAlignmentOptions.Center,
            new Color(148f / 255f, 163f / 255f, 184f / 255f, 0.45f), "PMI-55NV");
        SetStretch(placeholderTxt.GetComponent<RectTransform>());

        var inputTxt = CreateText("Text", textArea.transform, font, 42f, TextAlignmentOptions.Center, ColorTextWhite, "");
        SetStretch(inputTxt.GetComponent<RectTransform>());

        inputField.textViewport = taRect;
        inputField.textComponent = (TextMeshProUGUI)inputTxt;
        inputField.placeholder = placeholderTxt;
        inputField.characterLimit = 14;
        inputField.caretColor = ColorCyanAccent;
        inputField.customCaretColor = true;

        // Tombol CANCEL & CONNECT
        var pairBtnRow = CreateUIObject("ButtonRow", pairingCard.transform);
        pairBtnRow.GetComponent<RectTransform>().sizeDelta = new Vector2(832f, 90f);
        var pbrHlg = pairBtnRow.AddComponent<HorizontalLayoutGroup>();
        pbrHlg.spacing = 24;
        pbrHlg.childControlWidth = false;
        pbrHlg.childControlHeight = true;
        pbrHlg.childForceExpandWidth = false;
        pbrHlg.childForceExpandHeight = false;
        pbrHlg.childAlignment = TextAnchor.MiddleCenter;

        var btnPairCancel = CreateStyledSpriteButton("BtnPairCancel", pairBtnRow.transform, font, "<b>CANCEL</b>",
            Color.white, ColorTextBody, 404f, 86f, sprBtnDark, 24f);
        var btnPairConnect = CreateStyledSpriteButton("BtnPairConnect", pairBtnRow.transform, font, "<b>CONNECT</b>",
            Color.white, Color.white, 404f, 86f, sprBtnBlue, 24f);

        // Link Bawah: USE LOCAL TAB BROADCAST BUS
        var btnLocalBus = CreateTextButton("BtnLocalBus", pairingCard.transform, font,
            "<u>USE LOCAL TAB BROADCAST BUS</u>", Color.clear, ColorTextDim, 832f, 46f, 21f);

        // =====================================================================
        // MODAL 4: TENTANG TIM (SESUAI FIGMA 160:2, TANPA NAMA ANGGOTA)
        // =====================================================================
        var panelAboutGo = CreateModalOverlay("PanelAbout", canvasGo.transform);
        var aboutCard = CreateModalCard("AboutCard", panelAboutGo.transform, 960f, 940f, sprModal);
        var acVlg = aboutCard.AddComponent<VerticalLayoutGroup>();
        acVlg.padding = new RectOffset(40, 40, 38, 36);
        acVlg.spacing = 24;
        acVlg.childControlWidth = true;
        acVlg.childControlHeight = false;

        // Plat Putih 3 Logo
        var aboutPlate = CreateSpriteBox("AboutLogoPlate", aboutCard.transform, 128f, Color.white, sprWhitePlate);
        var apHlg = aboutPlate.AddComponent<HorizontalLayoutGroup>();
        apHlg.padding = new RectOffset(24, 24, 14, 14);
        apHlg.spacing = 24;
        apHlg.childControlWidth = false;
        apHlg.childControlHeight = false;
        apHlg.childForceExpandWidth = false;
        apHlg.childForceExpandHeight = false;
        apHlg.childAlignment = TextAnchor.MiddleCenter;

        CreateImageItem("LogoTelkom", aboutPlate.transform, logoTelkom, 180f, 72f);
        CreateDivider("Div1", aboutPlate.transform, new Color(203f / 255f, 213f / 255f, 225f / 255f), 2f, 52f);
        CreateImageItem("LogoFK", aboutPlate.transform, logoFK, 250f, 70f);
        CreateDivider("Div2", aboutPlate.transform, new Color(203f / 255f, 213f / 255f, 225f / 255f), 2f, 52f);
        CreateImageItem("LogoAutopsy", aboutPlate.transform, logoAutopsy, 88f, 76f);

        var abTitleBox = CreateUIObject("AboutTitleBox", aboutCard.transform);
        abTitleBox.GetComponent<RectTransform>().sizeDelta = new Vector2(880f, 94f);
        var atbVlg = abTitleBox.AddComponent<VerticalLayoutGroup>();
        atbVlg.spacing = 8;
        atbVlg.childControlWidth = true;
        atbVlg.childControlHeight = false;
        atbVlg.childAlignment = TextAnchor.MiddleCenter;

        var abTitle = CreateText("AboutTitle", abTitleBox.transform, font, 40f, TextAlignmentOptions.Center, ColorTextWhite,
            "<b>PMI FORENSIC CLOCK AR</b>");
        abTitle.GetComponent<RectTransform>().sizeDelta = new Vector2(880f, 50f);

        var abSub = CreateText("AboutSub", abTitleBox.transform, font, 22f, TextAlignmentOptions.Center, ColorCyanAccent,
            "<b>TACTICAL MOBILE PROBE OS • V4.8.2</b>");
        abSub.GetComponent<RectTransform>().sizeDelta = new Vector2(880f, 34f);

        var abDesc = CreateText("AboutDesc", aboutCard.transform, font, 24f, TextAlignmentOptions.TopLeft, ColorTextBody,
            "Aplikasi mobile pendamping boardgame forensik untuk simulasi penentuan Waktu Kematian (<i>Post-Mortem Interval</i>) menggunakan Nomogram Henssge dan pembuktian patologi medikolegal.");
        abDesc.textWrappingMode = TextWrappingModes.Normal;
        abDesc.GetComponent<RectTransform>().sizeDelta = new Vector2(880f, 130f);

        // Kotak Info Institusi, Mitra, Tim Pengembang & Mode (tanpa nama anggota)
        var infoBox = CreateSpriteBox("AboutInfoBox", aboutCard.transform, 276f, Color.white, sprInnerBox);
        var ibVlg = infoBox.AddComponent<VerticalLayoutGroup>();
        ibVlg.padding = new RectOffset(30, 30, 26, 26);
        ibVlg.spacing = 14;
        ibVlg.childControlWidth = true;
        ibVlg.childControlHeight = false;

        CreateInfoLine(infoBox.transform, font, "Institusi:", "Telkom University");
        CreateInfoLine(infoBox.transform, font, "Fakultas Mitra:", "Fakultas Kedokteran");
        CreateInfoLine(infoBox.transform, font, "Tim Pengembang:", "Tim A.U.T.O.P.S.Y.");
        CreateInfoLine(infoBox.transform, font, "Mode:", "Hardcore Deduction (Tanpa Bocoran Teks)");

        // Tombol TUTUP
        var btnAboutBack = CreateStyledSpriteButton("BtnAboutBack", aboutCard.transform, font, "<b>TUTUP</b>",
            Color.white, ColorTextWhite, 880f, 88f, sprBtnDark, 24f);

        // =====================================================================
        // WIRE-UP REFERENCES & PERSISTENT LISTENERS
        // =====================================================================
        mainMenu.splashScreenPanel = splashGo;
        mainMenu.panelMenu = panelMenuGo;
        mainMenu.panelManual = panelManualGo;
        mainMenu.panelAbout = panelAboutGo;
        mainMenu.panelKasus = panelKasusGo;
        mainMenu.panelPairing = panelPairingGo;
        mainMenu.roomCodeInput = inputField;
        mainMenu.workstationStatusText = wsStatus;
        mainMenu.workstationStatusDot = wsDot;
        mainMenu.cardDefaultSprite = sprCard;
        mainMenu.cardSelectedSprite = sprCardSelected;
        mainMenu.iconCheckSprite = icCheck;
        mainMenu.iconArrowSprite = icArrowRight;
        mainMenu.caseCardImages = caseCardImgs;
        mainMenu.caseActionBgImages = caseActionBgs;
        mainMenu.caseActionIcons = caseActionIcons;
        mainMenu.gameScene = "ASS 2";

        var soMenu = new SerializedObject(mainMenu);
        soMenu.Update();
        soMenu.FindProperty("splashScreenPanel").objectReferenceValue = splashGo;
        soMenu.FindProperty("panelMenu").objectReferenceValue = panelMenuGo;
        soMenu.FindProperty("panelManual").objectReferenceValue = panelManualGo;
        soMenu.FindProperty("panelAbout").objectReferenceValue = panelAboutGo;
        soMenu.FindProperty("panelKasus").objectReferenceValue = panelKasusGo;
        soMenu.FindProperty("panelPairing").objectReferenceValue = panelPairingGo;
        soMenu.FindProperty("roomCodeInput").objectReferenceValue = inputField;
        soMenu.FindProperty("workstationStatusText").objectReferenceValue = wsStatus;
        soMenu.FindProperty("workstationStatusDot").objectReferenceValue = wsDot;
        soMenu.FindProperty("cardDefaultSprite").objectReferenceValue = sprCard;
        soMenu.FindProperty("cardSelectedSprite").objectReferenceValue = sprCardSelected;
        soMenu.FindProperty("iconCheckSprite").objectReferenceValue = icCheck;
        soMenu.FindProperty("iconArrowSprite").objectReferenceValue = icArrowRight;
        soMenu.FindProperty("gameScene").stringValue = "ASS 2";
        ApplyListProperty(soMenu.FindProperty("caseCardImages"), caseCardImgs);
        ApplyListProperty(soMenu.FindProperty("caseActionBgImages"), caseActionBgs);
        ApplyListProperty(soMenu.FindProperty("caseActionIcons"), caseActionIcons);
        soMenu.ApplyModifiedProperties();

        var soManual = new SerializedObject(manualBook);
        soManual.Update();
        var propPages = soManual.FindProperty("pages");
        if (propPages != null)
        {
            propPages.ClearArray();
            propPages.InsertArrayElementAtIndex(0);
            propPages.GetArrayElementAtIndex(0).objectReferenceValue = page1;
            propPages.InsertArrayElementAtIndex(1);
            propPages.GetArrayElementAtIndex(1).objectReferenceValue = page2;
        }
        soManual.FindProperty("btnPrev").objectReferenceValue = btnPrev;
        soManual.FindProperty("btnNext").objectReferenceValue = btnNext;
        soManual.FindProperty("pageIndicator").objectReferenceValue = pageIndTxt;
        soManual.ApplyModifiedProperties();

        // Persistent Listeners (OnClick)
        UnityEventTools.AddPersistentListener(splashBtn.onClick, new UnityAction(splashSeq.Skip));
        UnityEventTools.AddPersistentListener(btnSkip.onClick, new UnityAction(splashSeq.Skip));

        UnityEventTools.AddPersistentListener(btnMulai.onClick, new UnityAction(mainMenu.Play));
        UnityEventTools.AddPersistentListener(btnBerkasKasus.onClick, new UnityAction(mainMenu.ShowKasus));
        UnityEventTools.AddPersistentListener(btnPanduanProbe.onClick, new UnityAction(mainMenu.ShowManual));
        UnityEventTools.AddPersistentListener(btnPairingLaptop.onClick, new UnityAction(mainMenu.ShowPairing));
        UnityEventTools.AddPersistentListener(btnPairRoom.onClick, new UnityAction(mainMenu.ShowPairing));
        UnityEventTools.AddPersistentListener(btnTentangTim.onClick, new UnityAction(mainMenu.ShowAbout));
        UnityEventTools.AddPersistentListener(btnQuit.onClick, new UnityAction(mainMenu.Quit));

        UnityEventTools.AddPersistentListener(btnKasusClose.onClick, new UnityAction(mainMenu.ShowMenu));
        for (int i = 0; i < caseButtons.Count; i++)
        {
            UnityEventTools.AddIntPersistentListener(caseButtons[i].onClick, new UnityAction<int>(mainMenu.SelectCase), i + 1);
        }

        UnityEventTools.AddPersistentListener(btnManualClose.onClick, new UnityAction(mainMenu.ShowMenu));
        UnityEventTools.AddPersistentListener(btnManualBack.onClick, new UnityAction(mainMenu.ShowMenu));
        UnityEventTools.AddPersistentListener(btnPrev.onClick, new UnityAction(manualBook.PrevPage));
        UnityEventTools.AddPersistentListener(btnNext.onClick, new UnityAction(manualBook.NextPage));

        UnityEventTools.AddPersistentListener(btnPairCancel.onClick, new UnityAction(mainMenu.ShowMenu));
        UnityEventTools.AddPersistentListener(btnPairConnect.onClick, new UnityAction(mainMenu.ConnectPairing));
        UnityEventTools.AddPersistentListener(btnLocalBus.onClick, new UnityAction(mainMenu.UseLocalBroadcastBus));

        UnityEventTools.AddPersistentListener(btnAboutBack.onClick, new UnityAction(mainMenu.ShowMenu));

        // State awal saat edit mode
        panelKasusGo.SetActive(false);
        panelManualGo.SetActive(false);
        panelPairingGo.SetActive(false);
        panelAboutGo.SetActive(false);
        splashGo.SetActive(true);
        panelMenuGo.SetActive(false);

        EditorUtility.SetDirty(mainMenu);
        EditorUtility.SetDirty(manualBook);
        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);

        Debug.Log("[MainMenuBuilder] SUKSES! UI MainMenu.unity telah dibangun ulang sesuai desain Figma.");
    }

    private static void ApplyListProperty<T>(SerializedProperty prop, List<T> items) where T : Object
    {
        if (prop == null) return;
        prop.ClearArray();
        for (int i = 0; i < items.Count; i++)
        {
            prop.InsertArrayElementAtIndex(i);
            prop.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }

    private static Button CreateFigmaGridCard(
        string name,
        Transform parent,
        TMP_FontAsset font,
        Sprite cardSprite,
        Sprite iconBgSprite,
        Sprite iconSprite,
        Color accentColor,
        string topRightTag,
        string title,
        string subtitle)
    {
        var cardGo = CreateSpriteBox(name, parent, 314f, Color.white, cardSprite);
        cardGo.GetComponent<RectTransform>().sizeDelta = new Vector2(476f, 314f);
        var img = cardGo.GetComponent<Image>();
        img.raycastTarget = true;

        var btn = cardGo.AddComponent<Button>();
        btn.targetGraphic = img;

        var vlg = cardGo.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 28, 28);
        vlg.spacing = 12;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;
        vlg.childAlignment = TextAnchor.UpperLeft;

        // Top Row: Icon Box + Tag kanan
        var topRow = CreateUIObject("TopRow", cardGo.transform);
        topRow.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 84f);
        var trHlg = topRow.AddComponent<HorizontalLayoutGroup>();
        trHlg.childControlWidth = false;
        trHlg.childControlHeight = false;
        trHlg.childAlignment = TextAnchor.MiddleLeft;

        Color tintedBox = new Color(accentColor.r, accentColor.g, accentColor.b, 0.16f);
        var iconBox = CreateSpriteBox("IconBox", topRow.transform, 82f, tintedBox, iconBgSprite);
        iconBox.GetComponent<RectTransform>().sizeDelta = new Vector2(82f, 82f);
        var icImg = CreateIconImage("Icon", iconBox.transform, iconSprite, 42f, accentColor);
        CenterRect(icImg.GetComponent<RectTransform>());

        var spacer = CreateUIObject("Spacer", topRow.transform);
        spacer.GetComponent<RectTransform>().sizeDelta = new Vector2(168f, 82f);

        var tagTxt = CreateText("Tag", topRow.transform, font, 20f, TextAlignmentOptions.MidlineRight, ColorTextDim,
            $"<b>{topRightTag}</b>");
        tagTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(170f, 40f);

        // Spacer tengah agar judul turun ke bawah sesuai proporsi Figma
        var midSpacer = CreateUIObject("MidSpacer", cardGo.transform);
        midSpacer.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 56f);

        var titleTxt = CreateText("Title", cardGo.transform, font, 31f, TextAlignmentOptions.Left, ColorTextWhite,
            $"<b>{title}</b>");
        titleTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 42f);

        var subTxt = CreateText("Subtitle", cardGo.transform, font, 22f, TextAlignmentOptions.Left, ColorTextMuted,
            subtitle);
        subTxt.GetComponent<RectTransform>().sizeDelta = new Vector2(420f, 34f);

        return btn;
    }

    private static GameObject CreateProtocolStagePage(
        string name,
        Transform parent,
        TMP_FontAsset font,
        Sprite boxSprite,
        Sprite pillSprite,
        (string badge, Color badgeColor, string desc, Sprite thumb, bool isWide)[] stages)
    {
        var page = CreateUIObject(name, parent);
        SetStretch(page.GetComponent<RectTransform>());

        var sr = page.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 35f;

        var vp = CreateUIObject("Viewport", page.transform);
        SetStretch(vp.GetComponent<RectTransform>());
        vp.AddComponent<RectMask2D>();
        sr.viewport = vp.GetComponent<RectTransform>();

        var cnt = CreateUIObject("Content", vp.transform);
        var cRect = cnt.GetComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0f, 1f);
        cRect.anchorMax = new Vector2(1f, 1f);
        cRect.pivot = new Vector2(0.5f, 1f);
        cRect.sizeDelta = new Vector2(0f, 1180f);
        sr.content = cRect;

        var csf = cnt.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var vlg = cnt.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(4, 4, 8, 8);
        vlg.spacing = 22;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;

        foreach (var st in stages)
        {
            var card = CreateSpriteBox("StageCard", cnt.transform, 250f, Color.white, boxSprite);
            var cVlg = card.AddComponent<VerticalLayoutGroup>();
            cVlg.padding = new RectOffset(26, 26, 22, 24);
            cVlg.spacing = 16;
            cVlg.childControlWidth = true;
            cVlg.childControlHeight = true;
            cVlg.childForceExpandWidth = true;
            cVlg.childForceExpandHeight = false;

            var cCsf = card.AddComponent<ContentSizeFitter>();
            cCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Wrapper row agar pill badge pas sesuai panjang teksnya di kiri, tidak tergencet
            var badgeRow = CreateUIObject("BadgeRow", card.transform);
            var brLe = badgeRow.AddComponent<LayoutElement>();
            brLe.minHeight = 46f;
            brLe.preferredHeight = 46f;
            var brHlg = badgeRow.AddComponent<HorizontalLayoutGroup>();
            brHlg.childControlWidth = true;
            brHlg.childControlHeight = true;
            brHlg.childForceExpandWidth = false;
            brHlg.childForceExpandHeight = false;
            brHlg.childAlignment = TextAnchor.MiddleLeft;

            var badgeBox = CreateSpriteBox("StageBadge", badgeRow.transform, 46f,
                new Color(st.badgeColor.r, st.badgeColor.g, st.badgeColor.b, 0.2f), pillSprite);
            var bbHlg = badgeBox.AddComponent<HorizontalLayoutGroup>();
            bbHlg.padding = new RectOffset(18, 18, 8, 8);
            bbHlg.childControlWidth = true;
            bbHlg.childControlHeight = true;
            bbHlg.childForceExpandWidth = false;
            bbHlg.childForceExpandHeight = false;
            bbHlg.childAlignment = TextAnchor.MiddleCenter;

            var bCsf = badgeBox.AddComponent<ContentSizeFitter>();
            bCsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            bCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var bTxt = CreateText("BadgeText", badgeBox.transform, font, 21f, TextAlignmentOptions.Left, st.badgeColor,
                $"<b>{st.badge}</b>");
            bTxt.textWrappingMode = TextWrappingModes.NoWrap;

            var bodyRow = CreateUIObject("BodyRow", card.transform);
            var bodyHlg = bodyRow.AddComponent<HorizontalLayoutGroup>();
            bodyHlg.spacing = 22;
            bodyHlg.childControlWidth = true;
            bodyHlg.childControlHeight = true;
            bodyHlg.childForceExpandWidth = false;
            bodyHlg.childForceExpandHeight = false;
            bodyHlg.childAlignment = TextAnchor.MiddleLeft;

            float tw = st.isWide ? 210f : 140f;
            float th = st.isWide ? 140f : 182f;
            var thumbGo = CreateImageItem("StageThumb", bodyRow.transform, st.thumb, tw, th);
            var tLe = thumbGo.AddComponent<LayoutElement>();
            tLe.minWidth = tw; tLe.preferredWidth = tw;
            tLe.minHeight = th; tLe.preferredHeight = th;

            var dTxt = CreateText("StageDesc", bodyRow.transform, font, 23f, TextAlignmentOptions.MidlineLeft, ColorTextBody, st.desc);
            dTxt.textWrappingMode = TextWrappingModes.Normal;
            dTxt.lineSpacing = 7f;
            var dLe = dTxt.gameObject.AddComponent<LayoutElement>();
            dLe.flexibleWidth = 1f;
        }

        return page;
    }

    private static GameObject CreateManualPageWithCards(string name, Transform parent, TMP_FontAsset font, Sprite sprite, (string number, string title, string tag, string desc, Sprite thumb, bool isWide)[] items)
    {
        var page = CreateUIObject(name, parent);
        SetStretch(page.GetComponent<RectTransform>());

        var sr = page.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 35f;

        var vp = CreateUIObject("Viewport", page.transform);
        SetStretch(vp.GetComponent<RectTransform>());
        vp.AddComponent<RectMask2D>();
        sr.viewport = vp.GetComponent<RectTransform>();

        var cnt = CreateUIObject("Content", vp.transform);
        var cRect = cnt.GetComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0f, 1f);
        cRect.anchorMax = new Vector2(1f, 1f);
        cRect.pivot = new Vector2(0.5f, 1f);
        cRect.sizeDelta = new Vector2(0f, 1200f);
        sr.content = cRect;

        var csf = cnt.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var vlg = cnt.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(4, 4, 8, 8);
        vlg.spacing = 18;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;

        foreach (var item in items)
        {
            var cardBox = CreateSpriteBox("CardItem", cnt.transform, 210f, Color.white, sprite);
            var cbVlg = cardBox.AddComponent<VerticalLayoutGroup>();
            cbVlg.padding = new RectOffset(24, 24, 18, 20);
            cbVlg.spacing = 12;
            cbVlg.childControlWidth = true;
            cbVlg.childControlHeight = true;
            cbVlg.childForceExpandWidth = true;
            cbVlg.childForceExpandHeight = false;

            var csfItem = cardBox.AddComponent<ContentSizeFitter>();
            csfItem.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            var topRow = CreateUIObject("HeaderRow", cardBox.transform);
            var trLe = topRow.AddComponent<LayoutElement>();
            trLe.minHeight = 40f;
            trLe.preferredHeight = 40f;
            var trHlg = topRow.AddComponent<HorizontalLayoutGroup>();
            trHlg.childControlWidth = true;
            trHlg.childControlHeight = true;
            trHlg.childForceExpandWidth = false;
            trHlg.childForceExpandHeight = false;
            trHlg.spacing = 12;

            var numTxt = CreateText("NumTxt", topRow.transform, font, 22f, TextAlignmentOptions.MidlineLeft, ColorCyanAccent, $"<b>[{item.number}]</b>");
            var numLe = numTxt.gameObject.AddComponent<LayoutElement>();
            numLe.minWidth = 60f; numLe.preferredWidth = 60f;

            var titleTxt = CreateText("Title", topRow.transform, font, 24f, TextAlignmentOptions.MidlineLeft, Color.white, $"<b>{item.title}</b>");
            titleTxt.textWrappingMode = TextWrappingModes.NoWrap;
            titleTxt.gameObject.AddComponent<LayoutElement>().flexibleWidth = 1f;

            var tagTxt = CreateText("Tag", topRow.transform, font, 17f, TextAlignmentOptions.MidlineRight, ColorCyanAccent, $"<b>[{item.tag}]</b>");
            tagTxt.textWrappingMode = TextWrappingModes.NoWrap;
            var tagLe = tagTxt.gameObject.AddComponent<LayoutElement>();
            tagLe.minWidth = 210f; tagLe.preferredWidth = 210f;

            var cardDiv = CreateDivider("CardDiv", cardBox.transform, ColorDividerSlate, 0f, 2f);
            cardDiv.AddComponent<LayoutElement>().preferredHeight = 2f;

            var bodyRow = CreateUIObject("BodyRow", cardBox.transform);
            var bodyHlg = bodyRow.AddComponent<HorizontalLayoutGroup>();
            bodyHlg.spacing = 20;
            bodyHlg.childControlWidth = true;
            bodyHlg.childControlHeight = true;
            bodyHlg.childForceExpandWidth = false;
            bodyHlg.childForceExpandHeight = false;
            bodyHlg.childAlignment = TextAnchor.MiddleLeft;

            float tw = item.isWide ? 204f : 132f;
            float th = item.isWide ? 134f : 172f;
            var thumbGo = CreateImageItem("CardThumb", bodyRow.transform, item.thumb, tw, th);
            var tLe = thumbGo.AddComponent<LayoutElement>();
            tLe.minWidth = tw; tLe.preferredWidth = tw;
            tLe.minHeight = th; tLe.preferredHeight = th;

            var dTxt = CreateText("Desc", bodyRow.transform, font, 22f, TextAlignmentOptions.MidlineLeft, ColorTextBody, item.desc);
            dTxt.textWrappingMode = TextWrappingModes.Normal;
            dTxt.lineSpacing = 6f;
            var dLe = dTxt.gameObject.AddComponent<LayoutElement>();
            dLe.flexibleWidth = 1f;
        }

        return page;
    }

    private static void AddVerticalSpacer(Transform parent, float height)
    {
        var sp = CreateUIObject("Spacer", parent);
        sp.GetComponent<RectTransform>().sizeDelta = new Vector2(0f, height);
    }

    private static void CreateInfoLine(Transform parent, TMP_FontAsset font, string key, string val, float height = 42f)
    {
        var row = CreateUIObject("InfoRow", parent);
        row.GetComponent<RectTransform>().sizeDelta = new Vector2(820f, height);
        var txt = CreateText("Line", row.transform, font, 23f, TextAlignmentOptions.MidlineLeft, ColorTextBody,
            $"<b><color=#F8FAFC>{key}</color></b>  <color=#94A3B8>{val}</color>");
        txt.textWrappingMode = TextWrappingModes.Normal;
        SetStretch(txt.GetComponent<RectTransform>());
    }

    private static void CleanupOldObjects()
    {
        string[] targetNames = new string[] { "Canvas", "MainMenuCanvas", "IntroductionCanvas", "MenuController" };
        var rootObjects = EditorSceneManager.GetActiveScene().GetRootGameObjects();
        foreach (var root in rootObjects)
        {
            if (root == null) continue;
            foreach (var target in targetNames)
            {
                if (root.name == target)
                {
                    Object.DestroyImmediate(root);
                    break;
                }
            }
        }
    }

    private static void SetupEventSystem()
    {
        var existingEs = Object.FindAnyObjectByType<EventSystem>();
        GameObject esGo;
        if (existingEs == null)
        {
            esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
        }
        else
        {
            esGo = existingEs.gameObject;
        }

        var legacyModule = esGo.GetComponent<StandaloneInputModule>();
        if (legacyModule != null) Object.DestroyImmediate(legacyModule);

#if ENABLE_INPUT_SYSTEM
        var inputModule = esGo.GetComponent<InputSystemUIInputModule>();
        if (inputModule == null)
        {
            inputModule = esGo.AddComponent<InputSystemUIInputModule>();
        }

        if (inputModule.actionsAsset == null)
        {
            var defaultAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>("Assets/InputSystem_Actions.inputactions");
            if (defaultAsset != null)
            {
                inputModule.actionsAsset = defaultAsset;
            }
            else
            {
                try
                {
                    inputModule.enabled = false;
                    inputModule.AssignDefaultActions();
                }
                catch {}
                finally
                {
                    inputModule.enabled = true;
                }
            }
        }
        inputModule.enabled = true;
#else
        var sm = esGo.GetComponent<StandaloneInputModule>();
        if (sm == null) esGo.AddComponent<StandaloneInputModule>();
#endif
    }

    private static GameObject CreateModalOverlay(string name, Transform parent)
    {
        var root = CreateUIObject(name, parent);
        SetStretch(root.GetComponent<RectTransform>());

        var img = root.AddComponent<Image>();
        img.color = new Color(4f / 255f, 7f / 255f, 13f / 255f, 0.88f);
        img.raycastTarget = true;
        return root;
    }

    private static GameObject CreateModalCard(string name, Transform parent, float width, float height, Sprite sprite)
    {
        var card = CreateUIObject(name, parent);
        var rect = card.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(width, height);
        rect.anchoredPosition = Vector2.zero;

        var img = card.AddComponent<Image>();
        img.color = Color.white;
        img.sprite = sprite;
        if (sprite != null) img.type = Image.Type.Sliced;
        img.raycastTarget = true;
        return card;
    }

    private static Transform CreateScrollableContainer(string name, Transform parent, float width, float height)
    {
        var root = CreateUIObject(name, parent);
        var rRect = root.GetComponent<RectTransform>();
        rRect.sizeDelta = new Vector2(width, height);

        var sr = root.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.scrollSensitivity = 35f;

        var vp = CreateUIObject("Viewport", root.transform);
        SetStretch(vp.GetComponent<RectTransform>());
        vp.AddComponent<RectMask2D>();
        sr.viewport = vp.GetComponent<RectTransform>();

        var cnt = CreateUIObject("Content", vp.transform);
        var cRect = cnt.GetComponent<RectTransform>();
        cRect.anchorMin = new Vector2(0f, 1f);
        cRect.anchorMax = new Vector2(1f, 1f);
        cRect.pivot = new Vector2(0.5f, 1f);
        cRect.sizeDelta = new Vector2(0f, height);
        sr.content = cRect;

        var csf = cnt.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var vlg = cnt.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(4, 4, 6, 6);
        vlg.spacing = 16;
        vlg.childControlWidth = true;
        vlg.childControlHeight = false;

        return cnt.transform;
    }

    private static Button CreateStyledSpriteButton(string name, Transform parent, TMP_FontAsset font, string label, Color bgCol, Color textCol, float width, float height, Sprite sprite, float fontSize = 22f)
    {
        var go = CreateUIObject(name, parent);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(width, height);

        var img = go.AddComponent<Image>();
        img.color = bgCol;
        img.sprite = sprite;
        if (sprite != null) img.type = Image.Type.Sliced;
        img.raycastTarget = true;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        if (!string.IsNullOrEmpty(label))
        {
            var txt = CreateText("Label", go.transform, font, fontSize, TextAlignmentOptions.Center, textCol, label);
            SetStretch(txt.GetComponent<RectTransform>());
        }

        return btn;
    }

    private static Button CreateTextButton(string name, Transform parent, TMP_FontAsset font, string label, Color bgCol, Color textCol, float width, float height, float fontSize = 20f)
    {
        var go = CreateUIObject(name, parent);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(width, height);

        var img = go.AddComponent<Image>();
        img.color = bgCol;
        img.raycastTarget = true;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var txt = CreateText("Label", go.transform, font, fontSize, TextAlignmentOptions.Center, textCol, label);
        SetStretch(txt.GetComponent<RectTransform>());
        return btn;
    }

    private static Button CreateIconButton(string name, Transform parent, Sprite bgSprite, Sprite iconSprite, Color iconCol, float w, float h)
    {
        var go = CreateSpriteBox(name, parent, h, Color.white, bgSprite);
        go.GetComponent<RectTransform>().sizeDelta = new Vector2(w, h);
        var img = go.GetComponent<Image>();
        img.raycastTarget = true;

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;

        var ic = CreateIconImage("Icon", go.transform, iconSprite, w * 0.45f, iconCol);
        CenterRect(ic.GetComponent<RectTransform>());
        return btn;
    }

    private static GameObject CreateSpriteBox(string name, Transform parent, float height, Color col, Sprite sprite)
    {
        var go = CreateUIObject(name, parent);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(0f, height);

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
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(size, size);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = col;
        img.preserveAspect = true;
        img.raycastTarget = false;
        return img;
    }

    private static TMP_Text CreateText(string name, Transform parent, TMP_FontAsset font, float size, TextAlignmentOptions align, Color col, string content)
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

    private static GameObject CreateImageItem(string name, Transform parent, Sprite sprite, float w, float h)
    {
        var go = CreateUIObject(name, parent);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(w, h);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        img.raycastTarget = false;
        if (sprite == null) img.color = new Color(0.8f, 0.8f, 0.8f, 0.5f);
        return go;
    }

    private static GameObject CreateDivider(string name, Transform parent, Color col, float w, float h)
    {
        var go = CreateUIObject(name, parent);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = new Vector2(w, h);
        var img = go.AddComponent<Image>();
        img.color = col;
        img.raycastTarget = false;
        return go;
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
        rt.sizeDelta = Vector2.zero;
        rt.anchoredPosition = Vector2.zero;
    }

    private static void CenterRect(RectTransform rt)
    {
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
    }

    private static Sprite LoadSprite(string path)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    private static Sprite FindSpriteByName(string spriteName)
    {
        string[] searchPaths = new string[]
        {
            $"Assets/UI/{spriteName}.png",
            $"Assets/UI/Logos/{spriteName}.png",
            $"Assets/UI/Sprites/{spriteName}.png"
        };

        foreach (var p in searchPaths)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(p);
            if (sp != null) return sp;
        }

        var guids = AssetDatabase.FindAssets($"{spriteName} t:Sprite");
        if (guids != null && guids.Length > 0)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        return null;
    }

    private static TMP_FontAsset GetPreferredFont()
    {
        var libSans = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (libSans != null) return libSans;
        return TMP_Settings.defaultFontAsset;
    }

    private static void EnsureAssetDirectories()
    {
        if (!Directory.Exists("Assets/UI")) Directory.CreateDirectory("Assets/UI");
        if (!Directory.Exists("Assets/UI/Logos")) Directory.CreateDirectory("Assets/UI/Logos");
        if (!Directory.Exists("Assets/UI/Sprites")) Directory.CreateDirectory("Assets/UI/Sprites");
        if (!Directory.Exists("Assets/UI/Icons")) Directory.CreateDirectory("Assets/UI/Icons");
        if (!Directory.Exists("Assets/UI/Cards")) Directory.CreateDirectory("Assets/UI/Cards");
    }

    private static void EnsureCardSpritesImported()
    {
        if (!Directory.Exists("Assets/UI/Cards")) return;
        string[] files = Directory.GetFiles("Assets/UI/Cards", "*.jpg");
        foreach (var path in files)
        {
            string assetPath = path.Replace("\\", "/");
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
            var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti != null)
            {
                bool dirty = false;
                if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; dirty = true; }
                if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; dirty = true; }
                if (ti.mipmapEnabled) { ti.mipmapEnabled = false; dirty = true; }
                if (ti.filterMode != FilterMode.Bilinear) { ti.filterMode = FilterMode.Bilinear; dirty = true; }
                if (ti.maxTextureSize > 1024) { ti.maxTextureSize = 1024; dirty = true; }
                if (dirty) ti.SaveAndReimport();
            }
        }
    }

    private static void EnsureFigmaSpritesAndIconsImported()
    {
        string[] sprites9 = new string[]
        {
            "Assets/UI/Sprites/FigmaCard_9Slice.png",
            "Assets/UI/Sprites/FigmaCardSelected_9Slice.png",
            "Assets/UI/Sprites/FigmaModal_9Slice.png",
            "Assets/UI/Sprites/FigmaInnerBox_9Slice.png",
            "Assets/UI/Sprites/FigmaHeroGrad_9Slice.png",
            "Assets/UI/Sprites/FigmaQuit_9Slice.png",
            "Assets/UI/Sprites/FigmaPill_9Slice.png",
            "Assets/UI/Sprites/FigmaBtnDark_9Slice.png",
            "Assets/UI/Sprites/FigmaBtnBlue_9Slice.png",
            "Assets/UI/Sprites/FigmaWhitePlate_9Slice.png"
        };

        foreach (var path in sprites9)
        {
            if (!File.Exists(path)) continue;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                bool isPill = path.Contains("Pill");
                Vector4 border = isPill ? new Vector4(48, 24, 48, 24) : new Vector4(32, 32, 32, 32);
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.spriteBorder = border;
                ti.SaveAndReimport();
            }
        }

        string[] icons = new string[]
        {
            "Assets/UI/Icons/icon_target.png",
            "Assets/UI/Icons/icon_folder.png",
            "Assets/UI/Icons/icon_doc.png",
            "Assets/UI/Icons/icon_bolt.png",
            "Assets/UI/Icons/icon_info.png",
            "Assets/UI/Icons/icon_chevron_right.png",
            "Assets/UI/Icons/icon_arrow_right.png",
            "Assets/UI/Icons/icon_check.png",
            "Assets/UI/Icons/icon_close.png",
            "Assets/UI/Icons/icon_dot.png"
        };

        foreach (var path in icons)
        {
            if (!File.Exists(path)) continue;
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
        }
    }

    private static void EnsureLogosImported()
    {
        string[] logos = new string[]
        {
            "Assets/UI/Logos/logo-telkom-university.png",
            "Assets/UI/Logos/logo-fakultas-kedokteran.png",
            "Assets/UI/Logos/logo-team-autopsy.png"
        };

        foreach (var path in logos)
        {
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti != null)
            {
                bool dirty = false;
                if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; dirty = true; }
                if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; dirty = true; }
                if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; dirty = true; }
                if (ti.mipmapEnabled) { ti.mipmapEnabled = false; dirty = true; }
                if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; dirty = true; }
                if (ti.filterMode != FilterMode.Bilinear) { ti.filterMode = FilterMode.Bilinear; dirty = true; }
                if (ti.maxTextureSize < 2048) { ti.maxTextureSize = 2048; dirty = true; }

                var androidSettings = ti.GetPlatformTextureSettings("Android");
                if (!androidSettings.overridden || androidSettings.format != TextureImporterFormat.RGBA32 || androidSettings.textureCompression != TextureImporterCompression.Uncompressed)
                {
                    androidSettings.overridden = true;
                    androidSettings.format = TextureImporterFormat.RGBA32;
                    androidSettings.textureCompression = TextureImporterCompression.Uncompressed;
                    ti.SetPlatformTextureSettings(androidSettings);
                    dirty = true;
                }

                if (dirty) ti.SaveAndReimport();
            }
        }
    }

    private static void EnsureBackgroundSprite()
    {
        string bgPath = "Assets/UI/background.png";
        if (!File.Exists(bgPath))
        {
            int w = 540;
            int h = 960;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            Color darkBase = ColorBgBase;
            Color gridLine = new Color(20f / 255f, 28f / 255f, 44f / 255f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isGrid = (x % 40 == 0) || (y % 40 == 0);
                    tex.SetPixel(x, y, isGrid ? gridLine : darkBase);
                }
            }
            tex.Apply();

            File.WriteAllBytes(bgPath, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(bgPath);

            var ti = AssetImporter.GetAtPath(bgPath) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.SaveAndReimport();
            }
        }
    }
}
