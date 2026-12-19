using UnityEditor;
using UnityEngine;
using System.Linq;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public static class CharacterPrefabBuilder
{
    private const string MenuPath = "Tools/Emoji Shooter/Build Prefabs";

    private const string ModelsPath = "Assets/Resources/Models";
    private const string CharactersPath = ModelsPath + "/Characters";
    private const string FacesPath = CharactersPath + "/Faces";
    private const string WeaponsModelsPath = ModelsPath + "/Weapons";
    private const string MaterialsPath = "Assets/Resources/Materials/Emoji Shooter";
    private const string PrefabsPath = "Assets/Resources/Prefabs";
    private const string CharacterPrefabsFolder = "Characters";
    private const string WeaponPrefabsFolder = "Weapons";
    private const string ProjectilePrefabsFolder = "Projectiles";
    private const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";
    private const string InputMapName = "Player";
    private const string MoveActionName = "Move";
    private const string LookActionName = "Look";
    private const string AttackActionName = "Attack";
    private const string ResourcesPath = "Assets/Resources";
    private const string ConfigsFolder = "Configs";
    private const string ConfigsPath = ResourcesPath + "/" + ConfigsFolder;
    private const string WeaponConfigsFolder = "Weapons";
    private const string LookConfigsFolder = "Looks";

    private const string PlayerProjectilePath = PrefabsPath + "/" + ProjectilePrefabsFolder + "/Player Projectile.prefab";
    private const string EnemyProjectilePath = PrefabsPath + "/" + ProjectilePrefabsFolder + "/Enemy Projectile.prefab";

    private const string PlayerLayerName = "Player";
    private const string EnemyLayerName = "Enemy";
    private const string ObstacleLayerName = "Default";
    private const string MainCameraTag = "MainCamera";

    private const float BodyHeight = 1.8f;
    private const float BodyRadius = 0.4f;
    private const float EyesHeight = 1.3f;
    private const float StoppingDistance = 0.5f;
    private const float PlayerMoveSpeed = 10f;
    private const float PlayerTurnSpeed = 10f;

    private static readonly Vector3 HeldWeaponRotation = new Vector3(0f, 180f, 0f);
    private static readonly Vector3 WeaponSocketPosition = new Vector3(0.3f, 0.72f, 0.38f);
    private static readonly Vector3 CameraPosition = new Vector3(0f, 2.4f, -3.4f);
    private static readonly Vector3 CameraRotation = new Vector3(15f, 0f, 0f);
    private static readonly Color BrokenSkinTint = new Color(0.725f, 0.70f, 0.79f);
    private static readonly Vector3 PortraitCameraPosition = new Vector3(0f, 1.36f, 0.95f);
    private static readonly Vector3 PortraitCameraRotation = new Vector3(0f, 180f, 0f);
    private static readonly Color PortraitBackground = new Color(0.957f, 0.941f, 0.980f);
    private const float PortraitFieldOfView = 45f;
    private const float PortraitNearClip = 0.05f;
    private const float PortraitFarClip = 3f;
    private const float PortraitDepth = -10f;
    private const string ProjectileTitle = "Злость";

    private static readonly WeaponData[] Weapons =
    {
        new WeaponData("Flip", "Раскладушка", "mdl_phone_flip", 0.37f, new Vector3(0f, 0.204f, 0.141f), 40f, 0.25f, 12, 1.2f),
        new WeaponData("Brick", "Кирпич", "mdl_phone_brick", 0.234f, new Vector3(0f, 0.24f, 0.06f), 30f, 0.9f, 6, 2f),
        new WeaponData("Cat Ears", "Смартфон с ушками", "mdl_phone_cat_ears", 0.274f, new Vector3(0f, 0.24f, 0.06f), 60f, 0.35f, 30, 1.5f),
        new WeaponData("Slider", "Слайдер", "mdl_phone_slider", 0.276f, new Vector3(0f, 0.24f, 0.055f), 45f, 0.12f, 40, 1.8f),
        new WeaponData("Tablet", "Планшет", "mdl_phone_tablet", 0.352f, new Vector3(0f, 0.143f, 0.069f), 90f, 1.2f, 5, 2.5f),
        new WeaponData("Gaming", "Геймерский телефон", "mdl_phone_gaming", 0.333f, new Vector3(0f, 0.12f, 0.06f), 50f, 0.08f, 60, 3f),
    };

    private static readonly LookData[] Looks =
    {
        new LookData("Office Worker", "Офисный работник", "mdl_char_office_worker_body", "mat_skin_light"),
        new LookData("Student", "Студентка в худи", "mdl_char_student_hoodie_body", "mat_skin_tan"),
        new LookData("Courier", "Курьер в кепке", "mdl_char_courier_cap_body", "mat_skin_brown"),
    };

    private static readonly StageData[] Stages =
    {
        new StageData("Спокоен", "mdl_face_0_calm", 0.8f, 0f),
        new StageData("Напряжён", "mdl_face_1_tense", 0.55f, 0.14f),
        new StageData("Расстроен", "mdl_face_2_upset", 0.3f, 0.28f),
        new StageData("На грани", "mdl_face_3_on_edge", 0.01f, 0.42f),
        new StageData("Сломлен", "mdl_face_4_broken", 0f, 0.56f),
    };

    private const int PlayerWeaponIndex = 2;
    private const int EnemyWeaponIndex = 0;
    private const int PlayerLookIndex = 0;
    private const int EnemyLookIndex = 2;

    [MenuItem(MenuPath, priority = 2)]
    public static void Build()
    {
        int playerLayer = LayerMask.NameToLayer(PlayerLayerName);
        int enemyLayer = LayerMask.NameToLayer(EnemyLayerName);

        if (playerLayer < 0 || enemyLayer < 0)
        {
            Debug.LogError($"Layers {PlayerLayerName} and {EnemyLayerName} are required in Tags and Layers");
            return;
        }

        Projectile playerProjectile = AssetDatabase.LoadAssetAtPath<Projectile>(PlayerProjectilePath);
        Projectile enemyProjectile = AssetDatabase.LoadAssetAtPath<Projectile>(EnemyProjectilePath);

        if (playerProjectile == null || enemyProjectile == null)
        {
            Debug.LogError($"Projectile prefabs not found: {PlayerProjectilePath}, {EnemyProjectilePath}");
            return;
        }

        CreateFolder(ResourcesPath, ConfigsFolder);
        CreateFolder(ConfigsPath, WeaponConfigsFolder);
        CreateFolder(ConfigsPath, LookConfigsFolder);
        CreateFolder(PrefabsPath, CharacterPrefabsFolder);
        CreateFolder(PrefabsPath, WeaponPrefabsFolder);

        WeaponConfig[] weaponConfigs = CreateWeaponConfigs();
        CharacterLook[] looks = CreateLooks();
        FaceSet faceSet = CreateFaceSet();
        CreateCatalog(weaponConfigs, looks);
        AssetDatabase.SaveAssets();

        SetupProjectile(playerProjectile);
        SetupProjectile(enemyProjectile);
        GameObject[] weaponPrefabs = BuildWeaponPrefabs(weaponConfigs, playerProjectile);

        BuildPlayer(looks[PlayerLookIndex], faceSet, weaponPrefabs[PlayerWeaponIndex], playerLayer);
        BuildEnemy(looks[EnemyLookIndex], faceSet, weaponPrefabs[EnemyWeaponIndex], enemyProjectile, enemyLayer);

        AssetDatabase.SaveAssets();
        Debug.Log("Character prefabs are built");
    }

    private static WeaponConfig[] CreateWeaponConfigs()
    {
        WeaponConfig[] configs = new WeaponConfig[Weapons.Length];

        for (int weaponIndex = 0; weaponIndex < Weapons.Length; weaponIndex++)
        {
            WeaponData data = Weapons[weaponIndex];
            WeaponConfig config = LoadOrCreate<WeaponConfig>($"{ConfigsPath}/{WeaponConfigsFolder}/{data.FileName}.asset");

            SerializedObject settings = new SerializedObject(config);
            settings.FindProperty("_title").stringValue = data.Title;
            settings.FindProperty("_model").objectReferenceValue = LoadModel($"{WeaponsModelsPath}/{data.ModelName}.fbx");
            settings.FindProperty("_modelScale").floatValue = data.Scale;
            settings.FindProperty("_modelRotation").vector3Value = HeldWeaponRotation;
            settings.FindProperty("_muzzlePosition").vector3Value = data.Muzzle;
            settings.FindProperty("_projectileSpeed").floatValue = data.ProjectileSpeed;
            settings.FindProperty("_cooldown").floatValue = data.Cooldown;
            settings.FindProperty("_magazineSize").intValue = data.MagazineSize;
            settings.FindProperty("_reloadTime").floatValue = data.ReloadTime;
            settings.FindProperty("_icon").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Sprite>($"{HudBuilder.WeaponIconsPath}/{data.FileName}.png");
            settings.ApplyModifiedPropertiesWithoutUndo();

            configs[weaponIndex] = config;
        }

        return configs;
    }

    private static CharacterLook[] CreateLooks()
    {
        CharacterLook[] looks = new CharacterLook[Looks.Length];

        for (int lookIndex = 0; lookIndex < Looks.Length; lookIndex++)
        {
            LookData data = Looks[lookIndex];
            CharacterLook look = LoadOrCreate<CharacterLook>($"{ConfigsPath}/{LookConfigsFolder}/{data.FileName}.asset");

            SerializedObject settings = new SerializedObject(look);
            settings.FindProperty("_title").stringValue = data.Title;
            settings.FindProperty("_body").objectReferenceValue = LoadModel($"{CharactersPath}/{data.BodyName}.fbx");
            settings.FindProperty("_skinMaterial").objectReferenceValue =
                AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsPath}/{data.SkinMaterialName}.mat");
            settings.ApplyModifiedPropertiesWithoutUndo();

            looks[lookIndex] = look;
        }

        return looks;
    }

    private static FaceSet CreateFaceSet()
    {
        FaceSet faceSet = LoadOrCreate<FaceSet>($"{ConfigsPath}/Face Set.asset");
        SerializedObject settings = new SerializedObject(faceSet);
        SerializedProperty stages = settings.FindProperty("_stages");
        stages.arraySize = Stages.Length;

        for (int stageIndex = 0; stageIndex < Stages.Length; stageIndex++)
        {
            StageData data = Stages[stageIndex];
            SerializedProperty stage = stages.GetArrayElementAtIndex(stageIndex);
            stage.FindPropertyRelative("_title").stringValue = data.Title;
            stage.FindPropertyRelative("_face").objectReferenceValue = LoadModel($"{FacesPath}/{data.FaceName}.fbx");
            stage.FindPropertyRelative("_minHealthRatio").floatValue = data.MinHealthRatio;
            stage.FindPropertyRelative("_skinTint").colorValue = BrokenSkinTint;
            stage.FindPropertyRelative("_skinTintStrength").floatValue = data.SkinTintStrength;
        }

        settings.ApplyModifiedPropertiesWithoutUndo();
        return faceSet;
    }

    private static void CreateCatalog(WeaponConfig[] weaponConfigs, CharacterLook[] looks)
    {
        Catalog catalog = LoadOrCreate<Catalog>($"{ConfigsPath}/Catalog.asset");
        SerializedObject settings = new SerializedObject(catalog);
        FillList(settings.FindProperty("_weapons"), weaponConfigs);
        FillList(settings.FindProperty("_looks"), looks);
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void BuildPlayer(CharacterLook look, FaceSet faceSet, GameObject weaponPrefab, int layer)
    {
        GameObject player = new GameObject("Player");
        AddCharacterController(player);

        SetFloat(player.AddComponent<Mover>(), "_speed", PlayerMoveSpeed);
        SetFloat(player.AddComponent<Rotator>(), "_speed", PlayerTurnSpeed);
        InputReader inputReader = player.AddComponent<InputReader>();
        Appearance appearance = player.AddComponent<Appearance>();
        Player playerComponent = player.AddComponent<Player>();

        Transform body = CreateBody(player.transform, look, faceSet);
        Weapon weapon = AttachWeapon(player.transform, weaponPrefab);

        GameObject cameraObject = new GameObject("Camera");
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = CameraPosition;
        cameraObject.transform.localRotation = Quaternion.Euler(CameraRotation);
        Camera mainCamera = cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();
        cameraObject.tag = MainCameraTag;

        CreatePortraitCamera(player.transform, layer);

        SetupAppearance(appearance, look, faceSet, body, weapon);
        SetReference(playerComponent, "_weapon", weapon);
        SetReference(playerComponent, "_inputReader", inputReader);
        SetReference(playerComponent, "_camera", mainCamera);
        SetupInput(inputReader);

        LayerChanger.SetLayer(player, layer);
        Save(player, $"{PrefabsPath}/{CharacterPrefabsFolder}/Player.prefab");
    }

    private static void BuildEnemy(CharacterLook look, FaceSet faceSet, GameObject weaponPrefab,
        Projectile projectile, int layer)
    {
        GameObject enemy = new GameObject("Enemy");
        AddCharacterController(enemy);

        NavMeshAgent agent = enemy.AddComponent<NavMeshAgent>();
        agent.baseOffset = 0f;
        agent.height = BodyHeight;
        agent.radius = BodyRadius;
        agent.stoppingDistance = StoppingDistance;

        enemy.AddComponent<Mover>();
        enemy.AddComponent<Rotator>();
        enemy.AddComponent<PathFollower>();
        PlayerDetector playerDetector = enemy.AddComponent<PlayerDetector>();
        Appearance appearance = enemy.AddComponent<Appearance>();
        Enemy enemyComponent = enemy.AddComponent<Enemy>();

        Transform body = CreateBody(enemy.transform, look, faceSet);
        Weapon weapon = AttachWeapon(enemy.transform, weaponPrefab);
        SetReference(weapon.GetComponent<Ammunition>(), "_prefab", projectile);

        Transform eyes = CreateChild(enemy.transform, "Eyes", new Vector3(0f, EyesHeight, 0f));

        SerializedObject detectorSettings = new SerializedObject(playerDetector);
        detectorSettings.FindProperty("_eyes").objectReferenceValue = eyes;
        detectorSettings.FindProperty("_playerLayerMask").intValue = LayerMask.GetMask(PlayerLayerName);
        detectorSettings.FindProperty("_obstacleLayerMask").intValue = LayerMask.GetMask(ObstacleLayerName);
        detectorSettings.ApplyModifiedPropertiesWithoutUndo();

        SetupAppearance(appearance, look, faceSet, body, weapon);
        SetReference(enemyComponent, "_weapon", weapon);

        LayerChanger.SetLayer(enemy, layer);
        Save(enemy, $"{PrefabsPath}/{CharacterPrefabsFolder}/Enemy.prefab");
    }

    private static void SetupProjectile(Projectile projectile)
    {
        SerializedObject settings = new SerializedObject(projectile.GetComponent<Attacker>());
        settings.FindProperty("_title").stringValue = ProjectileTitle;
        settings.FindProperty("_icon").objectReferenceValue = AssetDatabase.LoadAssetAtPath<Sprite>(HudBuilder.AngerIconPath);
        settings.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(projectile.gameObject);
    }

    private static void CreatePortraitCamera(Transform player, int layer)
    {
        RenderTexture portrait = AssetDatabase.LoadAssetAtPath<RenderTexture>(HudBuilder.PortraitTexturePath);

        if (portrait == null)
        {
            return;
        }

        GameObject cameraObject = new GameObject("Portrait Camera");
        cameraObject.transform.SetParent(player, false);
        cameraObject.transform.localPosition = PortraitCameraPosition;
        cameraObject.transform.localRotation = Quaternion.Euler(PortraitCameraRotation);

        Camera portraitCamera = cameraObject.AddComponent<Camera>();
        portraitCamera.targetTexture = portrait;
        portraitCamera.cullingMask = 1 << layer;
        portraitCamera.clearFlags = CameraClearFlags.SolidColor;
        portraitCamera.backgroundColor = PortraitBackground;
        portraitCamera.fieldOfView = PortraitFieldOfView;
        portraitCamera.nearClipPlane = PortraitNearClip;
        portraitCamera.farClipPlane = PortraitFarClip;
        portraitCamera.depth = PortraitDepth;
    }

    private static void AddCharacterController(GameObject character)
    {
        CharacterController characterController = character.AddComponent<CharacterController>();
        characterController.center = new Vector3(0f, BodyHeight / 2f, 0f);
        characterController.height = BodyHeight;
        characterController.radius = BodyRadius;
    }

    private static Transform CreateBody(Transform character, CharacterLook look, FaceSet faceSet)
    {
        Transform body = CreateChild(character, "Body", Vector3.zero);
        PrefabUtility.InstantiatePrefab(look.Body, body);
        PrefabUtility.InstantiatePrefab(faceSet.Stages[0].Face, body);
        return body;
    }

    private static GameObject[] BuildWeaponPrefabs(WeaponConfig[] configs, Projectile projectile)
    {
        GameObject[] prefabs = new GameObject[configs.Length];

        for (int weaponIndex = 0; weaponIndex < configs.Length; weaponIndex++)
        {
            GameObject weapon = CreateWeapon(configs[weaponIndex], projectile);
            prefabs[weaponIndex] = Save(weapon, $"{PrefabsPath}/{WeaponPrefabsFolder}/{Weapons[weaponIndex].FileName}.prefab");
        }

        return prefabs;
    }

    private static GameObject CreateWeapon(WeaponConfig config, Projectile projectile)
    {
        GameObject weaponObject = new GameObject(config.Title);
        Transform modelSocket = CreateChild(weaponObject.transform, "Model Socket", Vector3.zero);
        Transform spawnPoint = CreateChild(weaponObject.transform, "Projectile Spawn Point", config.MuzzlePosition);

        GameObject preview = (GameObject)PrefabUtility.InstantiatePrefab(config.Model, modelSocket);
        preview.transform.localRotation = Quaternion.Euler(config.ModelRotation);
        preview.transform.localScale = Vector3.one * config.ModelScale;

        Ammunition ammunition = weaponObject.AddComponent<Ammunition>();
        ProjectileSpawner spawner = weaponObject.AddComponent<ProjectileSpawner>();
        Weapon weapon = weaponObject.AddComponent<Weapon>();

        SetReference(ammunition, "_prefab", projectile);

        SerializedObject spawnerSettings = new SerializedObject(spawner);
        spawnerSettings.FindProperty("_ammunition").objectReferenceValue = ammunition;
        spawnerSettings.FindProperty("_spawnPoint").objectReferenceValue = spawnPoint;
        spawnerSettings.ApplyModifiedPropertiesWithoutUndo();

        SerializedObject weaponSettings = new SerializedObject(weapon);
        weaponSettings.FindProperty("_config").objectReferenceValue = config;
        weaponSettings.FindProperty("_modelSocket").objectReferenceValue = modelSocket;
        weaponSettings.FindProperty("_projectileSpawner").objectReferenceValue = spawner;
        weaponSettings.ApplyModifiedPropertiesWithoutUndo();

        return weaponObject;
    }

    private static Weapon AttachWeapon(Transform character, GameObject weaponPrefab)
    {
        GameObject weaponObject = (GameObject)PrefabUtility.InstantiatePrefab(weaponPrefab, character);
        weaponObject.name = "Weapon";
        weaponObject.transform.localPosition = WeaponSocketPosition;
        weaponObject.transform.localRotation = Quaternion.identity;
        return weaponObject.GetComponent<Weapon>();
    }

    private static void SetupAppearance(Appearance appearance, CharacterLook look, FaceSet faceSet, Transform body, Weapon weapon)
    {
        SerializedObject settings = new SerializedObject(appearance);
        settings.FindProperty("_look").objectReferenceValue = look;
        settings.FindProperty("_faceSet").objectReferenceValue = faceSet;
        settings.FindProperty("_bodySocket").objectReferenceValue = body;
        settings.FindProperty("_weapon").objectReferenceValue = weapon;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    private static Transform CreateChild(Transform parent, string name, Vector3 localPosition)
    {
        Transform child = new GameObject(name).transform;
        child.SetParent(parent, false);
        child.localPosition = localPosition;
        return child;
    }

    private static GameObject Save(GameObject root, string path)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
        return prefab;
    }

    private static void SetupInput(InputReader inputReader)
    {
        InputActionReference[] references = AssetDatabase.LoadAllAssetsAtPath(InputActionsPath)
            .OfType<InputActionReference>()
            .ToArray();

        SerializedObject settings = new SerializedObject(inputReader);
        settings.FindProperty("_moveAction").objectReferenceValue = FindAction(references, MoveActionName);
        settings.FindProperty("_lookAction").objectReferenceValue = FindAction(references, LookActionName);
        settings.FindProperty("_attackAction").objectReferenceValue = FindAction(references, AttackActionName);
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    private static InputActionReference FindAction(InputActionReference[] references, string actionName)
    {
        string fullName = $"{InputMapName}/{actionName}";
        InputActionReference reference = references.FirstOrDefault(candidate => candidate.name == fullName);

        if (reference == null)
        {
            Debug.LogError($"Input action {fullName} not found in {InputActionsPath}");
        }

        return reference;
    }

    private static GameObject LoadModel(string path)
    {
        GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(path);

        if (model == null)
        {
            Debug.LogError($"Model not found: {path}");
        }

        return model;
    }

    private static T LoadOrCreate<T>(string path) where T : ScriptableObject
    {
        T asset = AssetDatabase.LoadAssetAtPath<T>(path);

        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
        }

        return asset;
    }

    private static void FillList(SerializedProperty list, Object[] items)
    {
        list.arraySize = items.Length;

        for (int itemIndex = 0; itemIndex < items.Length; itemIndex++)
        {
            list.GetArrayElementAtIndex(itemIndex).objectReferenceValue = items[itemIndex];
        }
    }

    private static void SetFloat(Object target, string propertyName, float value)
    {
        SerializedObject settings = new SerializedObject(target);
        settings.FindProperty(propertyName).floatValue = value;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetReference(Object target, string propertyName, Object value)
    {
        SerializedObject settings = new SerializedObject(target);
        settings.FindProperty(propertyName).objectReferenceValue = value;
        settings.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void CreateFolder(string parentPath, string folderName)
    {
        if (AssetDatabase.IsValidFolder($"{parentPath}/{folderName}") == false)
        {
            AssetDatabase.CreateFolder(parentPath, folderName);
        }
    }

    private readonly struct WeaponData
    {
        public readonly string FileName;
        public readonly string Title;
        public readonly string ModelName;
        public readonly float Scale;
        public readonly Vector3 Muzzle;
        public readonly float ProjectileSpeed;
        public readonly float Cooldown;
        public readonly int MagazineSize;
        public readonly float ReloadTime;

        public WeaponData(string fileName, string title, string modelName, float scale, Vector3 muzzle,
            float projectileSpeed, float cooldown, int magazineSize, float reloadTime)
        {
            MagazineSize = magazineSize;
            ReloadTime = reloadTime;
            FileName = fileName;
            Title = title;
            ModelName = modelName;
            Scale = scale;
            Muzzle = muzzle;
            ProjectileSpeed = projectileSpeed;
            Cooldown = cooldown;
        }
    }

    private readonly struct LookData
    {
        public readonly string FileName;
        public readonly string Title;
        public readonly string BodyName;
        public readonly string SkinMaterialName;

        public LookData(string fileName, string title, string bodyName, string skinMaterialName)
        {
            FileName = fileName;
            Title = title;
            BodyName = bodyName;
            SkinMaterialName = skinMaterialName;
        }
    }

    private readonly struct StageData
    {
        public readonly string Title;
        public readonly string FaceName;
        public readonly float MinHealthRatio;
        public readonly float SkinTintStrength;

        public StageData(string title, string faceName, float minHealthRatio, float skinTintStrength)
        {
            Title = title;
            FaceName = faceName;
            MinHealthRatio = minHealthRatio;
            SkinTintStrength = skinTintStrength;
        }
    }
}