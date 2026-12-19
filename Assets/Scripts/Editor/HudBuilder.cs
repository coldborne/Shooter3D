using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static class HudBuilder
{
    private const string BuildMenuPath = "Tools/Emoji Shooter/Build HUD";
    private const string AddMenuPath = "Tools/Emoji Shooter/Add HUD To Open Scene";

    private const string ResourcesPath = "Assets/Resources";
    private const string SpritesPath = ResourcesPath + "/Sprites";
    private const string UiSpritesPath = SpritesPath + "/UI";
    private const string IconsPath = SpritesPath + "/Icons";
    private const string FontsPath = ResourcesPath + "/Fonts";
    private const string UiMaterialsPath = ResourcesPath + "/Materials/UI";
    private const string UiPrefabsPath = ResourcesPath + "/Prefabs/UI";
    private const string HudPrefabPath = UiPrefabsPath + "/HUD.prefab";
    private const string PngFilter = "t:Texture2D";
    private const string DistanceFieldShaderName = "TextMeshPro/Distance Field";

    public const string PortraitTexturePath = UiMaterialsPath + "/Portrait.renderTexture";
    public const string AngerIconPath = IconsPath + "/Emoji/Anger.png";
    public const string WeaponIconsPath = IconsPath + "/Weapons";

    private const int PortraitWidth = 240;
    private const int PortraitHeight = 280;
    private const int PortraitDepth = 16;
    private const int SectorCount = 8;
    private const int SegmentCount = 10;
    private const int PipColumnCount = 20;
    private const float SectorAngle = 45f;

    private static readonly Vector2 ReferenceResolution = new Vector2(1920f, 1080f);
    private static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    private static readonly Vector2 TopRight = new Vector2(1f, 1f);
    private static readonly Vector2 BottomRight = new Vector2(1f, 0f);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    private static readonly Vector2 LeftMiddle = new Vector2(0f, 0.5f);
    private static readonly Vector2 BottomCenter = new Vector2(0.5f, 0f);
    private static readonly Vector2 SlotSize = new Vector2(104f, 124f);

    private static readonly Color Plum = Hex("#3B3449");
    private static readonly Color Muted = Hex("#625A75");
    private static readonly Color Label = Hex("#6B5A8E");
    private static readonly Color PanelColor = new Color(1f, 1f, 1f, 0.9f);
    private static readonly Color ShadowColor = new Color(0.294f, 0.251f, 0.376f, 0.12f);
    private static readonly Color DimColor = new Color(0.294f, 0.251f, 0.376f, 0.55f);

    private static readonly string[] DirectionTitles =
        { "Спереди", "Спереди справа", "Справа", "Сзади справа", "Сзади", "Сзади слева", "Слева", "Спереди слева" };

    private static readonly Color[] StageColors =
        { Hex("#8FD3B2"), Hex("#F3CF68"), Hex("#FFB98E"), Hex("#F28F8B"), Hex("#B9B3C9") };

    private static Sprite _panel;
    private static Sprite _pill;
    private static Sprite _segment;
    private static Sprite _pip;
    private static Sprite _sector;
    private static Sprite _crosshair;
    private static Sprite _restart;
    private static Sprite _anger;
    private static TMP_FontAsset _black;
    private static TMP_FontAsset _extraBold;
    private static RenderTexture _portrait;

    [MenuItem(BuildMenuPath, priority = 3)]
    private static void BuildFromMenu()
    {
        if (PrepareAssets())
        {
            BuildPrefab();
        }
    }

    public static bool PrepareAssets()
    {
        ConfigureSprites(UiSpritesPath);
        ConfigureSprites(IconsPath);
        CreatePortraitTexture();

        if (Shader.Find(DistanceFieldShaderName) == null)
        {
            Debug.LogError("TextMesh Pro Essentials are missing: Window > TextMeshPro > Import TMP Essential Resources, then build the HUD again");
            return false;
        }

        _black = CreateFontAsset("Nunito-Black");
        _extraBold = CreateFontAsset("Nunito-ExtraBold");
        AssetDatabase.SaveAssets();

        return _black != null && _extraBold != null;
    }

    public static void BuildPrefab()
    {
        LoadAssets();
        CreateFolders(UiPrefabsPath);

        GameObject root = new GameObject("HUD", typeof(RectTransform));
        Canvas canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = ReferenceResolution;
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();
        Hud hud = root.AddComponent<Hud>();

        RectTransform gameplay = CreateStretched("Gameplay", root.transform);
        CanvasGroup gameplayGroup = gameplay.gameObject.AddComponent<CanvasGroup>();
        gameplayGroup.blocksRaycasts = false;

        HitIndicator hitIndicator = BuildHitIndicator(gameplay);
        CreateImage("Crosshair", gameplay, _crosshair, Color.white, Center, Center, Vector2.zero, new Vector2(64f, 64f), false);
        HealthView healthView = BuildHealth(gameplay);
        ScoreView scoreView = BuildScore(gameplay);
        AmmoView ammoView = BuildAmmo(gameplay);
        EmotionBar emotionBar = BuildEmotionBar(gameplay);
        DefeatView defeatView = BuildDefeat(root.transform);

        SerializedObject settings = new SerializedObject(hud);
        settings.FindProperty("_gameplayGroup").objectReferenceValue = gameplayGroup;
        settings.FindProperty("_healthView").objectReferenceValue = healthView;
        settings.FindProperty("_ammoView").objectReferenceValue = ammoView;
        settings.FindProperty("_scoreView").objectReferenceValue = scoreView;
        settings.FindProperty("_hitIndicator").objectReferenceValue = hitIndicator;
        settings.FindProperty("_emotionBar").objectReferenceValue = emotionBar;
        settings.FindProperty("_defeatView").objectReferenceValue = defeatView;
        settings.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, HudPrefabPath);
        Object.DestroyImmediate(root);
        AssetDatabase.SaveAssets();
        Debug.Log($"HUD prefab is built: {HudPrefabPath}");
    }

    [MenuItem(AddMenuPath, priority = 4)]
    private static void AddToOpenScene()
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(HudPrefabPath);

        if (prefab == null)
        {
            Debug.LogError($"Build the HUD first: {BuildMenuPath}");
            return;
        }

        Player player = Object.FindFirstObjectByType<Player>();

        if (player == null)
        {
            Debug.LogError("Put the Player prefab on the scene first");
            return;
        }

        Game game = Object.FindFirstObjectByType<Game>();

        if (game == null)
        {
            game = new GameObject("Game").AddComponent<Game>();
            SetReference(game, "_player", player);
        }

        ScoreCounter scoreCounter = Object.FindFirstObjectByType<ScoreCounter>();

        if (scoreCounter == null)
        {
            scoreCounter = game.gameObject.AddComponent<ScoreCounter>();
        }

        if (Object.FindFirstObjectByType<MusicPlayer>() == null)
        {
            AddMusic(game);
        }

        if (Object.FindFirstObjectByType<EventSystem>() == null)
        {
            new GameObject("Event System", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        Hud hud = Object.FindFirstObjectByType<Hud>();

        if (hud == null)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            hud = instance.GetComponent<Hud>();
        }

        SerializedObject settings = new SerializedObject(hud);
        settings.FindProperty("_player").objectReferenceValue = player;
        settings.FindProperty("_game").objectReferenceValue = game;
        settings.FindProperty("_scoreCounter").objectReferenceValue = scoreCounter;
        settings.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(hud.gameObject.scene);
        Selection.activeObject = hud.gameObject;
        Debug.Log("HUD is added to the scene and linked to Player, Game and ScoreCounter");
    }

    private static void AddMusic(Game game)
    {
        GameObject musicObject = new GameObject("Music");
        musicObject.transform.SetParent(game.transform, false);
        MusicPlayer musicPlayer = musicObject.AddComponent<MusicPlayer>();

        SerializedObject settings = new SerializedObject(musicPlayer);
        settings.FindProperty("_game").objectReferenceValue = game;
        settings.FindProperty("_musicSource").objectReferenceValue = AudioBuilder.AddSource(musicObject, AudioBuilder.MusicGroup, false);
        settings.FindProperty("_stingSource").objectReferenceValue = AudioBuilder.AddSource(musicObject, AudioBuilder.MusicGroup, false);
        settings.FindProperty("_music").objectReferenceValue = AudioBuilder.LoadClip(AudioBuilder.MusicPath);
        settings.FindProperty("_defeatSound").objectReferenceValue = AudioBuilder.LoadClip(AudioBuilder.DefeatPath);
        settings.ApplyModifiedProperties();
    }

    private static HealthView BuildHealth(Transform parent)
    {
        Image panel = CreatePanel("Health Panel", parent, TopLeft, TopLeft, new Vector2(40f, -40f), new Vector2(560f, 149f));
        HealthView view = panel.gameObject.AddComponent<HealthView>();

        Image frame = CreateImage("Portrait Frame", panel.transform, _panel, Hex("#F4F0FA"), TopLeft, TopLeft,
            new Vector2(18f, -18f), new Vector2(96f, 113f), true);
        RawImage portrait = CreateRect("Portrait", frame.transform, Center, Center, Vector2.zero, new Vector2(92f, 108f))
            .gameObject.AddComponent<RawImage>();
        portrait.texture = _portrait;
        portrait.raycastTarget = false;

        CreateText("Health Label", panel.transform, "ЭМОЦИОНАЛЬНОЕ ЗДОРОВЬЕ", _extraBold, 15f, Label,
            TextAlignmentOptions.MidlineLeft, TopLeft, new Vector2(132f, -20f), new Vector2(270f, 30f)).characterSpacing = 8f;
        TMP_Text value = CreateText("Health Value", panel.transform, "100", _black, 26f, Plum,
            TextAlignmentOptions.MidlineRight, TopRight, new Vector2(-24f, -16f), new Vector2(140f, 36f));

        RectTransform segments = CreateRect("Segments", panel.transform, TopLeft, TopLeft, new Vector2(132f, -58f), new Vector2(404f, 26f));
        HorizontalLayoutGroup layout = segments.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 6f;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;
        layout.childControlWidth = true;
        layout.childControlHeight = true;

        Image[] segmentImages = new Image[SegmentCount];

        for (int segmentIndex = 0; segmentIndex < SegmentCount; segmentIndex++)
        {
            segmentImages[segmentIndex] = CreateImage($"Segment {segmentIndex + 1}", segments, _segment, StageColors[0],
                TopLeft, TopLeft, Vector2.zero, Vector2.zero, false);
        }

        TMP_Text state = CreateText("State", panel.transform, "Состояние:", _extraBold, 17f, Muted,
            TextAlignmentOptions.MidlineLeft, TopLeft, new Vector2(132f, -94f), new Vector2(404f, 30f));

        SerializedObject settings = new SerializedObject(view);
        FillArray(settings.FindProperty("_segments"), segmentImages);
        settings.FindProperty("_valueText").objectReferenceValue = value;
        settings.FindProperty("_stateText").objectReferenceValue = state;
        SerializedProperty colors = settings.FindProperty("_stageColors");
        colors.arraySize = StageColors.Length;

        for (int colorIndex = 0; colorIndex < StageColors.Length; colorIndex++)
        {
            colors.GetArrayElementAtIndex(colorIndex).colorValue = StageColors[colorIndex];
        }

        settings.ApplyModifiedPropertiesWithoutUndo();
        return view;
    }

    private static ScoreView BuildScore(Transform parent)
    {
        Image panel = CreatePanel("Score Panel", parent, TopRight, TopRight, new Vector2(-40f, -40f), new Vector2(320f, 118f));
        ScoreView view = panel.gameObject.AddComponent<ScoreView>();

        CreateText("Score Label", panel.transform, "ОЧКИ", _extraBold, 15f, Label,
            TextAlignmentOptions.MidlineRight, TopRight, new Vector2(-26f, -16f), new Vector2(268f, 24f)).characterSpacing = 8f;
        TMP_Text score = CreateText("Score Value", panel.transform, "0", _black, 54f, Plum,
            TextAlignmentOptions.MidlineRight, TopRight, new Vector2(-26f, -42f), new Vector2(268f, 60f));

        Image reward = CreateImage("Reward", parent, _pill, Hex("#D9F1E4"), TopRight, TopRight,
            new Vector2(-40f, -170f), new Vector2(300f, 42f), true);
        CanvasGroup rewardGroup = reward.gameObject.AddComponent<CanvasGroup>();
        TMP_Text rewardText = CreateText("Reward Text", reward.transform, "+100 · враг повержен", _black, 19f, Hex("#2F6B4F"),
            TextAlignmentOptions.Center, Center, Vector2.zero, new Vector2(300f, 42f));

        SerializedObject settings = new SerializedObject(view);
        settings.FindProperty("_scoreText").objectReferenceValue = score;
        settings.FindProperty("_rewardGroup").objectReferenceValue = rewardGroup;
        settings.FindProperty("_rewardText").objectReferenceValue = rewardText;
        settings.ApplyModifiedPropertiesWithoutUndo();
        return view;
    }

    private static AmmoView BuildAmmo(Transform parent)
    {
        Image panel = CreatePanel("Ammo Panel", parent, BottomRight, BottomRight, new Vector2(-40f, 40f), new Vector2(400f, 168f));
        AmmoView view = panel.gameObject.AddComponent<AmmoView>();

        Image frame = CreateImage("Icon Frame", panel.transform, _panel, Hex("#FBE7EE"), LeftMiddle, LeftMiddle,
            new Vector2(18f, 0f), new Vector2(84f, 120f), true);
        Image weaponIcon = CreateImage("Weapon Icon", frame.transform, null, Color.white, Center, Center,
            Vector2.zero, new Vector2(70f, 104f), false);
        weaponIcon.preserveAspect = true;

        TMP_Text title = CreateText("Weapon Title", panel.transform, "Оружие", _extraBold, 17f, Muted,
            TextAlignmentOptions.MidlineLeft, TopLeft, new Vector2(120f, -16f), new Vector2(210f, 28f));
        Image emoji = CreateImage("Projectile Icon", panel.transform, _anger, Color.white, TopRight, TopRight,
            new Vector2(-22f, -14f), new Vector2(34f, 34f), false);
        emoji.preserveAspect = true;

        TMP_Text count = CreateText("Ammo Count", panel.transform, "30", _black, 54f, Plum,
            TextAlignmentOptions.MidlineLeft, TopLeft, new Vector2(120f, -46f), new Vector2(260f, 60f));
        TMP_Text reload = CreateText("Reload Label", panel.transform, "Перезарядка…", _black, 18f, Hex("#C2524E"),
            TextAlignmentOptions.MidlineRight, TopRight, new Vector2(-22f, -60f), new Vector2(150f, 30f));

        RectTransform pips = CreateRect("Pips", panel.transform, TopLeft, TopLeft, new Vector2(120f, -114f), new Vector2(258f, 40f));
        GridLayoutGroup grid = pips.gameObject.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(10f, 10f);
        grid.spacing = new Vector2(3f, 4f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = PipColumnCount;
        Image pipTemplate = CreateImage("Pip", pips, _pip, Color.white, TopLeft, TopLeft, Vector2.zero, Vector2.zero, true);

        SerializedObject settings = new SerializedObject(view);
        settings.FindProperty("_weaponIcon").objectReferenceValue = weaponIcon;
        settings.FindProperty("_emotionIcon").objectReferenceValue = emoji;
        settings.FindProperty("_titleText").objectReferenceValue = title;
        settings.FindProperty("_countText").objectReferenceValue = count;
        settings.FindProperty("_reloadLabel").objectReferenceValue = reload.gameObject;
        settings.FindProperty("_pipTemplate").objectReferenceValue = pipTemplate;
        settings.ApplyModifiedPropertiesWithoutUndo();
        return view;
    }

    private static EmotionBar BuildEmotionBar(Transform parent)
    {
        RectTransform bar = CreateRect("Emotion Bar", parent, BottomCenter, BottomCenter, new Vector2(0f, 40f), new Vector2(560f, 140f));
        HorizontalLayoutGroup layout = bar.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 18f;
        layout.childAlignment = TextAnchor.LowerCenter;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;
        layout.childControlWidth = false;
        layout.childControlHeight = false;
        EmotionBar emotionBar = bar.gameObject.AddComponent<EmotionBar>();

        RectTransform slot = CreateRect("Emotion Slot", bar, BottomCenter, BottomCenter, Vector2.zero, SlotSize);
        slot.pivot = new Vector2(0.5f, 0f);
        Image frame = CreateImage("Selection Frame", slot, _panel, Hex("#F7B8C9"), Center, Center, Vector2.zero, SlotSize + new Vector2(10f, 10f), true);
        Image background = CreateImage("Background", slot, _panel, Color.white, Center, Center, Vector2.zero, SlotSize, true);
        AddShadow(background.gameObject, 5f);
        Image icon = CreateImage("Icon", background.transform, _anger, Color.white, TopCenter, TopCenter, new Vector2(0f, -12f), new Vector2(62f, 62f), false);
        icon.preserveAspect = true;
        TMP_Text title = CreateText("Title", background.transform, "Злость", _black, 16f, Hex("#C2524E"),
            TextAlignmentOptions.Center, TopCenter, new Vector2(0f, -80f), new Vector2(100f, 26f));
        Image keyBadge = CreateImage("Key Badge", background.transform, _pill, Plum, TopLeft, TopLeft, new Vector2(-8f, 8f), new Vector2(32f, 32f), true);
        TMP_Text key = CreateText("Key", keyBadge.transform, "1", _black, 18f, Color.white, TextAlignmentOptions.Center, Center, Vector2.zero, new Vector2(32f, 32f));

        EmotionSlot slotView = slot.gameObject.AddComponent<EmotionSlot>();
        SerializedObject slotSettings = new SerializedObject(slotView);
        slotSettings.FindProperty("_background").objectReferenceValue = background;
        slotSettings.FindProperty("_selectionFrame").objectReferenceValue = frame;
        slotSettings.FindProperty("_icon").objectReferenceValue = icon;
        slotSettings.FindProperty("_keyText").objectReferenceValue = key;
        slotSettings.FindProperty("_titleText").objectReferenceValue = title;
        slotSettings.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject barSettings = new SerializedObject(emotionBar);
        barSettings.FindProperty("_slotTemplate").objectReferenceValue = slotView;
        barSettings.FindProperty("_audioSource").objectReferenceValue = AudioBuilder.AddSource(bar.gameObject, AudioBuilder.UiGroup, false);
        barSettings.FindProperty("_switchSound").objectReferenceValue = AudioBuilder.LoadClip(AudioBuilder.EmotionSwitchPath);
        barSettings.ApplyModifiedPropertiesWithoutUndo();
        return emotionBar;
    }

    private static HitIndicator BuildHitIndicator(Transform parent)
    {
        RectTransform ring = CreateRect("Hit Indicator", parent, Center, Center, Vector2.zero, new Vector2(440f, 440f));
        HitIndicator indicator = ring.gameObject.AddComponent<HitIndicator>();
        Image[] sectors = new Image[SectorCount];

        for (int sectorIndex = 0; sectorIndex < SectorCount; sectorIndex++)
        {
            Image sector = CreateImage($"Sector {sectorIndex + 1}", ring, _sector, Color.white, Center, Center,
                Vector2.zero, new Vector2(440f, 440f), false);
            sector.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -SectorAngle * sectorIndex);
            sectors[sectorIndex] = sector;
        }

        Image chip = CreateImage("Hit Chip", ring, _pill, Color.white, Center, Center, Vector2.zero, new Vector2(230f, 60f), true);
        AddShadow(chip.gameObject, 4f);
        CanvasGroup chipGroup = chip.gameObject.AddComponent<CanvasGroup>();
        Image chipIcon = CreateImage("Chip Icon", chip.transform, _anger, Color.white, LeftMiddle, LeftMiddle,
            new Vector2(8f, 0f), new Vector2(44f, 44f), false);
        chipIcon.preserveAspect = true;
        TMP_Text chipTitle = CreateText("Chip Title", chip.transform, "Злость -10", _black, 18f, Hex("#C2524E"),
            TextAlignmentOptions.BottomLeft, LeftMiddle, new Vector2(62f, 10f), new Vector2(160f, 24f));
        TMP_Text chipDirection = CreateText("Chip Direction", chip.transform, "Слева", _extraBold, 14f, Muted,
            TextAlignmentOptions.TopLeft, LeftMiddle, new Vector2(62f, -12f), new Vector2(160f, 22f));

        SerializedObject settings = new SerializedObject(indicator);
        FillArray(settings.FindProperty("_sectors"), sectors);
        SerializedProperty titles = settings.FindProperty("_directionTitles");
        titles.arraySize = DirectionTitles.Length;

        for (int titleIndex = 0; titleIndex < DirectionTitles.Length; titleIndex++)
        {
            titles.GetArrayElementAtIndex(titleIndex).stringValue = DirectionTitles[titleIndex];
        }

        settings.FindProperty("_chip").objectReferenceValue = chip.rectTransform;
        settings.FindProperty("_chipGroup").objectReferenceValue = chipGroup;
        settings.FindProperty("_chipIcon").objectReferenceValue = chipIcon;
        settings.FindProperty("_chipTitleText").objectReferenceValue = chipTitle;
        settings.FindProperty("_chipDirectionText").objectReferenceValue = chipDirection;
        settings.ApplyModifiedPropertiesWithoutUndo();
        return indicator;
    }

    private static DefeatView BuildDefeat(Transform parent)
    {
        RectTransform screen = CreateStretched("Defeat Screen", parent);
        Image dim = screen.gameObject.AddComponent<Image>();
        dim.color = DimColor;
        CanvasGroup group = screen.gameObject.AddComponent<CanvasGroup>();
        DefeatView view = screen.gameObject.AddComponent<DefeatView>();

        Image card = CreateImage("Card", screen, _panel, Hex("#FBF9FD"), Center, Center, Vector2.zero, new Vector2(700f, 683f), true);
        AddShadow(card.gameObject, 12f);

        Image frame = CreateImage("Portrait Frame", card.transform, _panel, Hex("#EDE8F5"), TopCenter, TopCenter,
            new Vector2(0f, -40f), new Vector2(220f, 240f), true);
        RawImage portrait = CreateRect("Portrait", frame.transform, Center, Center, Vector2.zero, new Vector2(196f, 229f))
            .gameObject.AddComponent<RawImage>();
        portrait.texture = _portrait;

        CreateText("Title", card.transform, "Вы проиграли", _black, 72f, Plum,
            TextAlignmentOptions.Center, TopCenter, new Vector2(0f, -300f), new Vector2(620f, 80f));
        CreateText("Subtitle", card.transform, "Эмоциональное здоровье закончилось", _extraBold, 22f, Muted,
            TextAlignmentOptions.Center, TopCenter, new Vector2(0f, -384f), new Vector2(620f, 32f));

        TMP_Text score = CreateStat(card.transform, "Score", "очков", Hex("#FDF1C8"), -211f);
        TMP_Text kills = CreateStat(card.transform, "Kills", "врагов повержено", Hex("#DDF3E8"), 0f);
        TMP_Text time = CreateStat(card.transform, "Time", "в игре", Hex("#DCE8F8"), 211f);

        Image buttonShadow = CreateImage("Restart Shadow", card.transform, _panel, Hex("#D98FA6"), TopCenter, TopCenter,
            new Vector2(0f, -552f), new Vector2(604f, 84f), true);
        Image buttonImage = CreateImage("Restart Button", card.transform, _panel, Hex("#F7B8C9"), TopCenter, TopCenter,
            new Vector2(0f, -545f), new Vector2(604f, 84f), true);
        buttonShadow.raycastTarget = false;
        Button button = buttonImage.gameObject.AddComponent<Button>();
        button.targetGraphic = buttonImage;

        CreateImage("Restart Icon", buttonImage.transform, _restart, Color.white, Center, Center,
            new Vector2(-122f, 0f), new Vector2(32f, 32f), false).raycastTarget = false;
        CreateText("Restart Text", buttonImage.transform, "Начать заново", _black, 30f, Plum,
            TextAlignmentOptions.MidlineLeft, Center, new Vector2(-92f, 0f), new Vector2(260f, 44f)).rectTransform.pivot = LeftMiddle;

        SerializedObject settings = new SerializedObject(view);
        settings.FindProperty("_group").objectReferenceValue = group;
        settings.FindProperty("_scoreText").objectReferenceValue = score;
        settings.FindProperty("_killCountText").objectReferenceValue = kills;
        settings.FindProperty("_timeText").objectReferenceValue = time;
        settings.FindProperty("_restartButton").objectReferenceValue = button;
        settings.ApplyModifiedPropertiesWithoutUndo();
        return view;
    }

    private static TMP_Text CreateStat(Transform card, string name, string caption, Color tint, float x)
    {
        Image tile = CreateImage($"{name} Tile", card, _panel, tint, TopCenter, TopCenter, new Vector2(x, -436f), new Vector2(197f, 92f), true);
        TMP_Text value = CreateText($"{name} Value", tile.transform, "0", _black, 34f, Plum,
            TextAlignmentOptions.Center, TopCenter, new Vector2(0f, -12f), new Vector2(190f, 42f));
        CreateText($"{name} Caption", tile.transform, caption, _extraBold, 16f, Muted,
            TextAlignmentOptions.Center, TopCenter, new Vector2(0f, -54f), new Vector2(190f, 24f));
        return value;
    }

    private static Image CreatePanel(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        Image panel = CreateImage(name, parent, _panel, PanelColor, anchor, pivot, position, size, true);
        AddShadow(panel.gameObject, 6f);
        return panel;
    }

    private static void AddShadow(GameObject target, float distance)
    {
        Shadow shadow = target.AddComponent<Shadow>();
        shadow.effectColor = ShadowColor;
        shadow.effectDistance = new Vector2(0f, -distance);
    }

    private static RectTransform CreateRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 size)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static RectTransform CreateStretched(string name, Transform parent)
    {
        RectTransform rect = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static Image CreateImage(string name, Transform parent, Sprite sprite, Color color, Vector2 anchor, Vector2 pivot,
        Vector2 position, Vector2 size, bool isSliced)
    {
        Image image = CreateRect(name, parent, anchor, pivot, position, size).gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.type = isSliced ? Image.Type.Sliced : Image.Type.Simple;
        return image;
    }

    private static TMP_Text CreateText(string name, Transform parent, string text, TMP_FontAsset font, float size, Color color,
        TextAlignmentOptions alignment, Vector2 anchor, Vector2 position, Vector2 rectSize)
    {
        TextMeshProUGUI label = CreateRect(name, parent, anchor, anchor, position, rectSize).gameObject.AddComponent<TextMeshProUGUI>();
        label.font = font;
        label.text = text;
        label.fontSize = size;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        return label;
    }

    private static void LoadAssets()
    {
        _panel = LoadSprite($"{UiSpritesPath}/Panel.png");
        _pill = LoadSprite($"{UiSpritesPath}/Pill.png");
        _segment = LoadSprite($"{UiSpritesPath}/Segment.png");
        _pip = LoadSprite($"{UiSpritesPath}/Pip.png");
        _sector = LoadSprite($"{UiSpritesPath}/Hit Sector.png");
        _crosshair = LoadSprite($"{UiSpritesPath}/Crosshair.png");
        _restart = LoadSprite($"{UiSpritesPath}/Restart.png");
        _anger = LoadSprite(AngerIconPath);
        _portrait = AssetDatabase.LoadAssetAtPath<RenderTexture>(PortraitTexturePath);
        _black = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontsPath}/Nunito-Black SDF.asset");
        _extraBold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FontsPath}/Nunito-ExtraBold SDF.asset");
    }

    private static void ConfigureSprites(string folder)
    {
        if (AssetDatabase.IsValidFolder(folder) == false)
        {
            return;
        }

        foreach (string guid in AssetDatabase.FindAssets(PngFilter, new[] { folder }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

            if (importer == null)
            {
                continue;
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.spriteBorder = GetBorder(path);
            importer.SaveAndReimport();
        }
    }

    private static Vector4 GetBorder(string path)
    {
        if (path.EndsWith("/Panel.png"))
        {
            return new Vector4(28f, 28f, 28f, 28f);
        }

        if (path.EndsWith("/Pill.png"))
        {
            return new Vector4(31f, 31f, 31f, 31f);
        }

        if (path.EndsWith("/Pip.png"))
        {
            return new Vector4(6f, 6f, 6f, 6f);
        }

        return Vector4.zero;
    }

    private static void CreatePortraitTexture()
    {
        if (AssetDatabase.LoadAssetAtPath<RenderTexture>(PortraitTexturePath) != null)
        {
            return;
        }

        CreateFolders(UiMaterialsPath);
        RenderTexture texture = new RenderTexture(PortraitWidth, PortraitHeight, PortraitDepth);
        texture.name = "Portrait";
        AssetDatabase.CreateAsset(texture, PortraitTexturePath);
    }

    private static TMP_FontAsset CreateFontAsset(string fontName)
    {
        string assetPath = $"{FontsPath}/{fontName} SDF.asset";
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);

        if (existing != null)
        {
            return existing;
        }

        Font font = AssetDatabase.LoadAssetAtPath<Font>($"{FontsPath}/{fontName}.ttf");

        if (font == null)
        {
            Debug.LogError($"Font not found: {FontsPath}/{fontName}.ttf");
            return null;
        }

        TMP_FontAsset fontAsset = TMP_FontAsset.CreateFontAsset(font);
        fontAsset.name = $"{fontName} SDF";
        AssetDatabase.CreateAsset(fontAsset, assetPath);

        fontAsset.atlasTextures[0].name = $"{fontName} SDF Atlas";
        AssetDatabase.AddObjectToAsset(fontAsset.atlasTextures[0], fontAsset);
        fontAsset.material.name = $"{fontName} SDF Material";
        AssetDatabase.AddObjectToAsset(fontAsset.material, fontAsset);

        return fontAsset;
    }

    private static Sprite LoadSprite(string path)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);

        if (sprite == null)
        {
            Debug.LogError($"Sprite not found: {path}");
        }

        return sprite;
    }

    private static void FillArray(SerializedProperty array, Object[] items)
    {
        array.arraySize = items.Length;

        for (int itemIndex = 0; itemIndex < items.Length; itemIndex++)
        {
            array.GetArrayElementAtIndex(itemIndex).objectReferenceValue = items[itemIndex];
        }
    }

    private static void SetReference(Object target, string propertyName, Object value)
    {
        SerializedObject settings = new SerializedObject(target);
        settings.FindProperty(propertyName).objectReferenceValue = value;
        settings.ApplyModifiedProperties();
    }

    private static void CreateFolders(string path)
    {
        string[] parts = path.Split('/');
        string current = parts[0];

        for (int partIndex = 1; partIndex < parts.Length; partIndex++)
        {
            string next = $"{current}/{parts[partIndex]}";

            if (AssetDatabase.IsValidFolder(next) == false)
            {
                AssetDatabase.CreateFolder(current, parts[partIndex]);
            }

            current = next;
        }
    }

    private static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString(value, out Color color);
        return color;
    }
}
