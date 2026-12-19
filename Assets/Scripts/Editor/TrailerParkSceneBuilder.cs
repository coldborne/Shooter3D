using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public static class TrailerParkSceneBuilder
{
    private const string MenuPath = "Tools/Build Trailer Park Test Scene";
    private const string ScenesFolderPath = "Assets/Scenes";
    private const string SceneName = "Trailer Park Test";
    private const string ScenePath = ScenesFolderPath + "/" + SceneName + ".unity";
    private const string NavMeshFolderPath = ScenesFolderPath + "/" + SceneName;
    private const string NavMeshAssetPath = NavMeshFolderPath + "/NavMesh-Navigation.asset";
    private const string ResourcesFolderPath = "Assets/Resources";
    private const string MaterialsFolderName = "Materials";
    private const string MaterialsRootPath = ResourcesFolderPath + "/" + MaterialsFolderName;
    private const string TrailerParkMaterialsFolderName = "Trailer Park";
    private const string MaterialsFolderPath = MaterialsRootPath + "/" + TrailerParkMaterialsFolderName;

    private const string LitShaderName = "Universal Render Pipeline/Lit";
    private const string BaseColorProperty = "_BaseColor";
    private const string SmoothnessProperty = "_Smoothness";
    private const float MaterialSmoothness = 0.15f;

    private const string PlayerSpawnIconName = "sv_label_3";
    private const string EnemySpawnIconName = "sv_label_6";

    private const float LightIntensity = 1.2f;
    private const float LightPitch = 50f;
    private const float LightYaw = -30f;
    private const float CameraHeight = 40f;
    private const float CameraDistance = 40f;

    private const float GroundSize = 60f;
    private const float GroundThickness = 1f;
    private const float ParkEdge = 29.5f;
    private const float RoadWidth = 6f;
    private const float RoadThickness = 0.02f;

    private const float FenceHeight = 1.5f;
    private const float FenceThickness = 0.1f;
    private const float FencePostSize = 0.15f;
    private const float FencePostSpacing = 2.5f;
    private const float FencePostExtraHeight = 0.1f;

    private const float TrailerLength = 10f;
    private const float TrailerWidth = 3f;
    private const float TrailerBodyHeight = 2.6f;
    private const float TrailerFloorHeight = 0.5f;
    private const float RoofThickness = 0.15f;
    private const float RoofOverhang = 0.2f;
    private const float StripeHeight = 0.25f;
    private const float StripeOffsetFromFloor = 0.7f;
    private const float DecorationDepth = 0.06f;
    private const float DoorOffset = 2f;
    private const float DoorWidth = 0.9f;
    private const float DoorHeight = 2f;
    private const float WindowWidth = 1.2f;
    private const float WindowHeight = 0.8f;
    private const float WindowOffsetFromFloor = 1.5f;
    private const float HitchLength = 1.2f;
    private const float HitchSize = 0.15f;
    private const float HitchHeight = 0.4f;
    private const int DoorStairsStepCount = 3;
    private const float DoorStairsStepDepth = 0.3f;
    private const float DoorStairsWidth = 1.2f;
    private const float PorchLength = 3f;
    private const float PorchWidth = 4f;
    private const float PorchRampAngle = 15f;
    private const float PorchRampWidth = 1.5f;

    private const float CarClearance = 0.3f;
    private const float CarBodyHeight = 0.8f;
    private const float CarLength = 4f;
    private const float CarWidth = 1.8f;
    private const float CabinLength = 2.2f;
    private const float CabinHeight = 0.7f;
    private const float CabinWidth = 1.6f;
    private const float CabinOffset = -0.3f;
    private const float WheelDiameter = 0.6f;
    private const float WheelHalfThickness = 0.15f;
    private const float WheelOffsetAlongLength = 1.3f;
    private const float WheelOffsetAcrossWidth = 0.85f;

    private const float TableLength = 2f;
    private const float TableTopThickness = 0.08f;
    private const float TableTopWidth = 0.8f;
    private const float TableHeight = 0.74f;
    private const float TableLegThickness = 0.08f;
    private const float TableLegOffset = 0.8f;
    private const float BenchHeight = 0.45f;
    private const float BenchWidth = 0.3f;
    private const float BenchOffset = 0.65f;

    private const float TrashBinDiameter = 0.6f;
    private const float TrashBinHeight = 1f;
    private const float PropaneTankDiameter = 0.5f;
    private const float PropaneTankHeight = 1.2f;
    private const float ClotheslinePoleDiameter = 0.1f;
    private const float ClotheslinePoleHeight = 2.2f;
    private const float ClotheslineThickness = 0.02f;
    private const float ClotheslineHeight = 2.1f;
    private const int SheetCount = 3;
    private const float SheetWidth = 0.8f;
    private const float SheetHeight = 0.9f;

    private const float PlatformSize = 5f;
    private const float PlatformHeight = 1.5f;
    private const float RampThickness = 0.2f;
    private const float RampWidth = 2f;
    private const float GentleRampAngle = 20f;
    private const float SteepRampAngle = 50f;
    private const float StepHeight = 0.25f;
    private const float StepDepth = 0.4f;
    private const float CurbSize = 3f;
    private const float HighCurbHeight = 0.5f;
    private const float LowCurbHeight = 0.2f;
    private const float NarrowGapWidth = 0.8f;
    private const float WideGapWidth = 1.6f;
    private const float WallHeight = 2f;
    private const float WallThickness = 0.3f;
    private const float LowBeamClearance = 1.6f;
    private const float LowBeamThickness = 0.3f;
    private const float LowBeamSpan = 3f;

    private static readonly Vector3 TestZoneCenter = new Vector3(-16f, 0f, -16f);
    private static readonly Vector3 DumpsterSize = new Vector3(2f, 1.4f, 1.2f);
    private static readonly float[] FrontWindowOffsets = { -3f, 0f, 4f };
    private static readonly float[] BackWindowOffsets = { -2f, 2f };

    private static Material _grass;
    private static Material _gravel;
    private static Material _trailerCream;
    private static Material _trailerMint;
    private static Material _trailerBlue;
    private static Material _trailerPink;
    private static Material _roof;
    private static Material _skirt;
    private static Material _window;
    private static Material _door;
    private static Material _wood;
    private static Material _fence;
    private static Material _metal;
    private static Material _carRed;
    private static Material _carBlue;
    private static Material _carGreen;
    private static Material _tire;
    private static Material _propane;
    private static Material _dumpster;
    private static Material _concrete;
    private static Material _warning;
    private static Material _sheet;

    [MenuItem(MenuPath)]
    private static void Build()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() == false)
        {
            return;
        }

        CreateMaterials();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        CreateLighting();
        CreateOverviewCamera();

        Transform environment = CreateGroup("Environment", null, Vector3.zero);
        CreateGround(environment);
        CreateRoads(environment);
        CreatePerimeterFence(environment);
        CreateTrailers(environment);
        CreateProps(environment);

        CreateNavigationTestZone();
        CreateDynamicObstacles();
        CreateSpawnPoints();

        NavMeshSurface surface = CreateNavigation();

        EditorSceneManager.SaveScene(scene, ScenePath);
        BakeNavMesh(surface);
        EditorSceneManager.SaveScene(scene, ScenePath);
    }

    private static void CreateMaterials()
    {
        CreateFolderIfMissing(ResourcesFolderPath, MaterialsFolderName);
        CreateFolderIfMissing(MaterialsRootPath, TrailerParkMaterialsFolderName);

        _grass = CreateMaterial("Grass", new Color(0.36f, 0.55f, 0.25f));
        _gravel = CreateMaterial("Gravel", new Color(0.55f, 0.52f, 0.48f));
        _trailerCream = CreateMaterial("Trailer Cream", new Color(0.93f, 0.89f, 0.76f));
        _trailerMint = CreateMaterial("Trailer Mint", new Color(0.66f, 0.85f, 0.75f));
        _trailerBlue = CreateMaterial("Trailer Blue", new Color(0.62f, 0.75f, 0.88f));
        _trailerPink = CreateMaterial("Trailer Pink", new Color(0.92f, 0.7f, 0.72f));
        _roof = CreateMaterial("Roof", new Color(0.75f, 0.76f, 0.78f));
        _skirt = CreateMaterial("Skirt", new Color(0.35f, 0.3f, 0.27f));
        _window = CreateMaterial("Window", new Color(0.2f, 0.3f, 0.4f));
        _door = CreateMaterial("Door", new Color(0.45f, 0.3f, 0.2f));
        _wood = CreateMaterial("Wood", new Color(0.55f, 0.4f, 0.25f));
        _fence = CreateMaterial("Fence", new Color(0.5f, 0.38f, 0.25f));
        _metal = CreateMaterial("Metal", new Color(0.4f, 0.42f, 0.45f));
        _carRed = CreateMaterial("Car Red", new Color(0.7f, 0.15f, 0.12f));
        _carBlue = CreateMaterial("Car Blue", new Color(0.15f, 0.25f, 0.6f));
        _carGreen = CreateMaterial("Car Green", new Color(0.25f, 0.45f, 0.3f));
        _tire = CreateMaterial("Tire", new Color(0.1f, 0.1f, 0.1f));
        _propane = CreateMaterial("Propane", new Color(0.92f, 0.92f, 0.9f));
        _dumpster = CreateMaterial("Dumpster", new Color(0.15f, 0.4f, 0.25f));
        _concrete = CreateMaterial("Concrete", new Color(0.65f, 0.65f, 0.65f));
        _warning = CreateMaterial("Warning", new Color(0.9f, 0.7f, 0.1f));
        _sheet = CreateMaterial("Sheet", new Color(0.95f, 0.95f, 0.98f));

        AssetDatabase.SaveAssets();
    }

    private static void CreateFolderIfMissing(string parentPath, string folderName)
    {
        if (AssetDatabase.IsValidFolder(parentPath + "/" + folderName) == false)
        {
            AssetDatabase.CreateFolder(parentPath, folderName);
        }
    }

    private static Material CreateMaterial(string name, Color color)
    {
        string path = $"{MaterialsFolderPath}/{name}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);

        if (material == null)
        {
            material = new Material(Shader.Find(LitShaderName));
            AssetDatabase.CreateAsset(material, path);
        }

        material.SetColor(BaseColorProperty, color);
        material.SetFloat(SmoothnessProperty, MaterialSmoothness);
        EditorUtility.SetDirty(material);

        return material;
    }

    private static void CreateLighting()
    {
        Transform lighting = CreateGroup("Lighting", null, Vector3.zero);

        GameObject lightObject = new GameObject("Directional Light");
        lightObject.transform.SetParent(lighting, false);
        lightObject.transform.localRotation = Quaternion.Euler(LightPitch, LightYaw, 0f);

        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.color = new Color(1f, 0.95f, 0.85f);
        light.intensity = LightIntensity;
        light.shadows = LightShadows.Soft;
    }

    private static void CreateOverviewCamera()
    {
        GameObject cameraObject = new GameObject("Overview Camera");
        cameraObject.AddComponent<Camera>();
        cameraObject.transform.position = new Vector3(0f, CameraHeight, -CameraDistance);
        cameraObject.transform.LookAt(Vector3.zero);
    }

    private static void CreateGround(Transform environment)
    {
        CreateBlock("Ground", environment,
            new Vector3(0f, -GroundThickness / 2f, 0f),
            new Vector3(GroundSize, GroundThickness, GroundSize),
            _grass);
    }

    private static void CreateRoads(Transform environment)
    {
        Transform roads = CreateGroup("Roads", environment, Vector3.zero);
        float roadHeight = RoadThickness / 2f;
        float sideRoadLength = (GroundSize - RoadWidth) / 2f;
        float sideRoadCenter = RoadWidth / 2f + sideRoadLength / 2f;

        GameObject mainRoad = CreateBlock("Main Road", roads,
            new Vector3(0f, roadHeight, 0f),
            new Vector3(RoadWidth, RoadThickness, GroundSize),
            _gravel);
        RemoveCollider(mainRoad);

        GameObject westRoad = CreateBlock("West Road", roads,
            new Vector3(-sideRoadCenter, roadHeight, 0f),
            new Vector3(sideRoadLength, RoadThickness, RoadWidth),
            _gravel);
        RemoveCollider(westRoad);

        GameObject eastRoad = CreateBlock("East Road", roads,
            new Vector3(sideRoadCenter, roadHeight, 0f),
            new Vector3(sideRoadLength, RoadThickness, RoadWidth),
            _gravel);
        RemoveCollider(eastRoad);
    }

    private static void CreatePerimeterFence(Transform environment)
    {
        Transform perimeter = CreateGroup("Perimeter Fence", environment, Vector3.zero);

        CreateFence(perimeter, "North Fence", new Vector3(-ParkEdge, 0f, ParkEdge), new Vector3(ParkEdge, 0f, ParkEdge));
        CreateFence(perimeter, "South Fence", new Vector3(-ParkEdge, 0f, -ParkEdge), new Vector3(ParkEdge, 0f, -ParkEdge));
        CreateFence(perimeter, "West Fence", new Vector3(-ParkEdge, 0f, -ParkEdge), new Vector3(-ParkEdge, 0f, ParkEdge));
        CreateFence(perimeter, "East Fence", new Vector3(ParkEdge, 0f, -ParkEdge), new Vector3(ParkEdge, 0f, ParkEdge));
    }

    private static void CreateFence(Transform parent, string name, Vector3 start, Vector3 end)
    {
        Vector3 offset = end - start;
        float length = offset.magnitude;
        float yRotation = -Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg;

        Transform fence = CreateGroup(name, parent, (start + end) / 2f, yRotation);

        CreateBlock("Boards", fence,
            new Vector3(0f, FenceHeight / 2f, 0f),
            new Vector3(length, FenceHeight, FenceThickness),
            _fence);

        int postCount = Mathf.CeilToInt(length / FencePostSpacing) + 1;
        float postStep = length / (postCount - 1);
        float postHeight = FenceHeight + FencePostExtraHeight;

        for (int postIndex = 0; postIndex < postCount; postIndex++)
        {
            float postPosition = -length / 2f + postStep * postIndex;

            CreateBlock($"Post {postIndex + 1}", fence,
                new Vector3(postPosition, postHeight / 2f, 0f),
                new Vector3(FencePostSize, postHeight, FencePostSize),
                _wood);
        }
    }

    private static void CreateTrailers(Transform environment)
    {
        Transform trailers = CreateGroup("Trailers", environment, Vector3.zero);

        CreateTrailer(trailers, "Trailer 1", new Vector3(-16f, 0f, 10f), 180f, _trailerCream, false);
        CreateTrailer(trailers, "Trailer 2", new Vector3(-16f, 0f, 22f), 180f, _trailerMint, false);
        CreateTrailer(trailers, "Trailer 3", new Vector3(16f, 0f, 10f), 180f, _trailerBlue, true);
        CreateTrailer(trailers, "Trailer 4", new Vector3(16f, 0f, 22f), 180f, _trailerPink, false);
        CreateTrailer(trailers, "Trailer 5", new Vector3(16f, 0f, -10f), 0f, _trailerMint, false);
        CreateTrailer(trailers, "Trailer 6", new Vector3(16f, 0f, -22f), 0f, _trailerCream, true);
    }

    private static void CreateTrailer(Transform parent, string name, Vector3 position, float yRotation, Material bodyMaterial, bool hasPorch)
    {
        Transform trailer = CreateGroup(name, parent, position, yRotation);

        float halfLength = TrailerLength / 2f;
        float halfWidth = TrailerWidth / 2f;
        float roofBottom = TrailerFloorHeight + TrailerBodyHeight;
        float decorationLength = TrailerLength + DecorationDepth;
        float decorationWidth = TrailerWidth + DecorationDepth;
        float frontSurface = halfWidth + DecorationDepth / 2f;
        float windowHeight = TrailerFloorHeight + WindowOffsetFromFloor;

        CreateBlock("Skirt", trailer,
            new Vector3(0f, TrailerFloorHeight / 2f, 0f),
            new Vector3(TrailerLength, TrailerFloorHeight, TrailerWidth),
            _skirt);

        CreateBlock("Body", trailer,
            new Vector3(0f, TrailerFloorHeight + TrailerBodyHeight / 2f, 0f),
            new Vector3(TrailerLength, TrailerBodyHeight, TrailerWidth),
            bodyMaterial);

        CreateBlock("Roof", trailer,
            new Vector3(0f, roofBottom + RoofThickness / 2f, 0f),
            new Vector3(TrailerLength + RoofOverhang * 2f, RoofThickness, TrailerWidth + RoofOverhang * 2f),
            _roof);

        GameObject stripe = CreateBlock("Stripe", trailer,
            new Vector3(0f, TrailerFloorHeight + StripeOffsetFromFloor, 0f),
            new Vector3(decorationLength, StripeHeight, decorationWidth),
            _roof);
        RemoveCollider(stripe);

        GameObject door = CreateBlock("Door", trailer,
            new Vector3(DoorOffset, TrailerFloorHeight + DoorHeight / 2f, frontSurface),
            new Vector3(DoorWidth, DoorHeight, DecorationDepth),
            _door);
        RemoveCollider(door);

        for (int windowIndex = 0; windowIndex < FrontWindowOffsets.Length; windowIndex++)
        {
            GameObject window = CreateBlock($"Front Window {windowIndex + 1}", trailer,
                new Vector3(FrontWindowOffsets[windowIndex], windowHeight, frontSurface),
                new Vector3(WindowWidth, WindowHeight, DecorationDepth),
                _window);
            RemoveCollider(window);
        }

        for (int windowIndex = 0; windowIndex < BackWindowOffsets.Length; windowIndex++)
        {
            GameObject window = CreateBlock($"Back Window {windowIndex + 1}", trailer,
                new Vector3(BackWindowOffsets[windowIndex], windowHeight, -frontSurface),
                new Vector3(WindowWidth, WindowHeight, DecorationDepth),
                _window);
            RemoveCollider(window);
        }

        CreateBlock("Hitch", trailer,
            new Vector3(-halfLength - HitchLength / 2f, HitchHeight, 0f),
            new Vector3(HitchLength, HitchSize, HitchSize),
            _metal);

        CreateStairs(trailer, "Door Stairs",
            new Vector3(DoorOffset, 0f, halfWidth), -90f,
            TrailerFloorHeight, DoorStairsStepCount, DoorStairsStepDepth, DoorStairsWidth, _wood);

        if (hasPorch)
        {
            CreatePorch(trailer, halfLength);
        }
    }

    private static void CreatePorch(Transform trailer, float halfLength)
    {
        float porchCenter = halfLength + PorchLength / 2f;

        CreateBlock("Porch Deck", trailer,
            new Vector3(porchCenter, TrailerFloorHeight / 2f, 0f),
            new Vector3(PorchLength, TrailerFloorHeight, PorchWidth),
            _wood);

        CreateRamp(trailer, "Porch Ramp",
            new Vector3(halfLength + PorchLength, 0f, 0f), 0f,
            PorchRampAngle, TrailerFloorHeight, PorchRampWidth, _wood);

        CreateStairs(trailer, "Porch Stairs",
            new Vector3(porchCenter, 0f, PorchWidth / 2f), -90f,
            TrailerFloorHeight, DoorStairsStepCount, DoorStairsStepDepth, DoorStairsWidth, _wood);
    }

    private static void CreateProps(Transform environment)
    {
        Transform props = CreateGroup("Props", environment, Vector3.zero);

        Transform cars = CreateGroup("Cars", props, Vector3.zero);
        CreateCar(cars, "Red Car", new Vector3(-8f, 0f, 14f), 90f, _carRed);
        CreateCar(cars, "Blue Car", new Vector3(25f, 0f, 15f), 90f, _carBlue);
        CreateCar(cars, "Green Car", new Vector3(8f, 0f, -16f), 90f, _carGreen);

        Transform tables = CreateGroup("Picnic Tables", props, Vector3.zero);
        CreatePicnicTable(tables, "Picnic Table 1", new Vector3(-24f, 0f, 16f), 0f);
        CreatePicnicTable(tables, "Picnic Table 2", new Vector3(24f, 0f, 5f), 90f);
        CreatePicnicTable(tables, "Picnic Table 3", new Vector3(8f, 0f, -27f), 0f);

        Transform trashBins = CreateGroup("Trash Bins", props, Vector3.zero);
        CreateTrashBin(trashBins, "Trash Bin 1", new Vector3(-4.6f, 0f, 18f));
        CreateTrashBin(trashBins, "Trash Bin 2", new Vector3(-4.6f, 0f, 18.8f));
        CreateTrashBin(trashBins, "Trash Bin 3", new Vector3(5f, 0f, -5f));
        CreateTrashBin(trashBins, "Trash Bin 4", new Vector3(5.8f, 0f, -5f));

        Transform propaneTanks = CreateGroup("Propane Tanks", props, Vector3.zero);
        CreatePropaneTank(propaneTanks, "Propane Tank 1", new Vector3(-12f, 0f, 12.1f));
        CreatePropaneTank(propaneTanks, "Propane Tank 2", new Vector3(-12f, 0f, 24.1f));
        CreatePropaneTank(propaneTanks, "Propane Tank 3", new Vector3(20f, 0f, -12.1f));
        CreatePropaneTank(propaneTanks, "Propane Tank 4", new Vector3(20f, 0f, -24.1f));

        Transform clotheslines = CreateGroup("Clotheslines", props, Vector3.zero);
        CreateClothesline(clotheslines, "Clothesline 1", new Vector3(-21f, 0f, 16f), new Vector3(-13f, 0f, 16f));
        CreateClothesline(clotheslines, "Clothesline 2", new Vector3(12f, 0f, -16f), new Vector3(20f, 0f, -16f));
    }

    private static void CreateCar(Transform parent, string name, Vector3 position, float yRotation, Material bodyMaterial)
    {
        Transform car = CreateGroup(name, parent, position, yRotation);
        float bodyTop = CarClearance + CarBodyHeight;

        CreateBlock("Body", car,
            new Vector3(0f, CarClearance + CarBodyHeight / 2f, 0f),
            new Vector3(CarLength, CarBodyHeight, CarWidth),
            bodyMaterial);

        CreateBlock("Cabin", car,
            new Vector3(CabinOffset, bodyTop + CabinHeight / 2f, 0f),
            new Vector3(CabinLength, CabinHeight, CabinWidth),
            _window);

        Vector3 wheelScale = new Vector3(WheelDiameter, WheelHalfThickness, WheelDiameter);
        Vector3 wheelRotation = new Vector3(90f, 0f, 0f);
        float wheelHeight = WheelDiameter / 2f;
        int wheelNumber = 1;

        foreach (float alongLength in new[] { -WheelOffsetAlongLength, WheelOffsetAlongLength })
        {
            foreach (float acrossWidth in new[] { -WheelOffsetAcrossWidth, WheelOffsetAcrossWidth })
            {
                GameObject wheel = CreateCylinder($"Wheel {wheelNumber}", car,
                    new Vector3(alongLength, wheelHeight, acrossWidth),
                    wheelScale, _tire, wheelRotation);
                RemoveCollider(wheel);
                wheelNumber++;
            }
        }
    }

    private static void CreatePicnicTable(Transform parent, string name, Vector3 position, float yRotation)
    {
        Transform table = CreateGroup(name, parent, position, yRotation);
        float legHeight = TableHeight - TableTopThickness;

        CreateBlock("Table Top", table,
            new Vector3(0f, TableHeight - TableTopThickness / 2f, 0f),
            new Vector3(TableLength, TableTopThickness, TableTopWidth),
            _wood);

        CreateBlock("Left Leg", table,
            new Vector3(-TableLegOffset, legHeight / 2f, 0f),
            new Vector3(TableLegThickness, legHeight, TableTopWidth),
            _wood);

        CreateBlock("Right Leg", table,
            new Vector3(TableLegOffset, legHeight / 2f, 0f),
            new Vector3(TableLegThickness, legHeight, TableTopWidth),
            _wood);

        CreateBlock("Front Bench", table,
            new Vector3(0f, BenchHeight / 2f, BenchOffset),
            new Vector3(TableLength, BenchHeight, BenchWidth),
            _wood);

        CreateBlock("Back Bench", table,
            new Vector3(0f, BenchHeight / 2f, -BenchOffset),
            new Vector3(TableLength, BenchHeight, BenchWidth),
            _wood);
    }

    private static void CreateTrashBin(Transform parent, string name, Vector3 position)
    {
        CreateCylinder(name, parent,
            position + Vector3.up * (TrashBinHeight / 2f),
            new Vector3(TrashBinDiameter, TrashBinHeight / 2f, TrashBinDiameter),
            _metal);
    }

    private static void CreatePropaneTank(Transform parent, string name, Vector3 position)
    {
        CreateCylinder(name, parent,
            position + Vector3.up * (PropaneTankHeight / 2f),
            new Vector3(PropaneTankDiameter, PropaneTankHeight / 2f, PropaneTankDiameter),
            _propane);
    }

    private static void CreateClothesline(Transform parent, string name, Vector3 start, Vector3 end)
    {
        Transform clothesline = CreateGroup(name, parent, Vector3.zero);
        Vector3 poleScale = new Vector3(ClotheslinePoleDiameter, ClotheslinePoleHeight / 2f, ClotheslinePoleDiameter);
        Vector3 poleLift = Vector3.up * (ClotheslinePoleHeight / 2f);

        CreateCylinder("Start Pole", clothesline, start + poleLift, poleScale, _wood);
        CreateCylinder("End Pole", clothesline, end + poleLift, poleScale, _wood);

        Vector3 offset = end - start;
        float yRotation = -Mathf.Atan2(offset.z, offset.x) * Mathf.Rad2Deg;
        Vector3 lineCenter = (start + end) / 2f + Vector3.up * ClotheslineHeight;

        GameObject line = CreateBlock("Line", clothesline,
            lineCenter,
            new Vector3(offset.magnitude, ClotheslineThickness, ClotheslineThickness),
            _sheet, new Vector3(0f, yRotation, 0f));
        RemoveCollider(line);

        for (int sheetIndex = 0; sheetIndex < SheetCount; sheetIndex++)
        {
            float progress = (sheetIndex + 1f) / (SheetCount + 1f);
            Vector3 sheetPosition = Vector3.Lerp(start, end, progress) + Vector3.up * (ClotheslineHeight - SheetHeight / 2f);

            GameObject sheet = CreateBlock($"Sheet {sheetIndex + 1}", clothesline,
                sheetPosition,
                new Vector3(SheetWidth, SheetHeight, ClotheslineThickness),
                _sheet, new Vector3(0f, yRotation, 0f));
            RemoveCollider(sheet);
        }
    }

    private static void CreateNavigationTestZone()
    {
        Transform zone = CreateGroup("Navigation Test Zone", null, TestZoneCenter);
        float halfPlatform = PlatformSize / 2f;

        CreateBlock("Raised Platform", zone,
            new Vector3(0f, PlatformHeight / 2f, 0f),
            new Vector3(PlatformSize, PlatformHeight, PlatformSize),
            _concrete);

        CreateRamp(zone, "Gentle Ramp",
            new Vector3(-halfPlatform, 0f, 0f), 180f,
            GentleRampAngle, PlatformHeight, RampWidth, _warning);

        CreateRamp(zone, "Steep Ramp",
            new Vector3(0f, 0f, -halfPlatform), 90f,
            SteepRampAngle, PlatformHeight, RampWidth, _warning);

        CreateStairs(zone, "Platform Stairs",
            new Vector3(halfPlatform, 0f, 0f), 0f,
            PlatformHeight, Mathf.RoundToInt(PlatformHeight / StepHeight), StepDepth, RampWidth, _warning);

        CreateBlock("High Curb", zone,
            new Vector3(-8f, HighCurbHeight / 2f, 8f),
            new Vector3(CurbSize, HighCurbHeight, CurbSize),
            _warning);

        CreateBlock("Low Curb", zone,
            new Vector3(-3f, LowCurbHeight / 2f, 8f),
            new Vector3(CurbSize, LowCurbHeight, CurbSize),
            _warning);

        CreateLowBeam(zone, new Vector3(-8.5f, 0f, 4f));
        CreateDeadEnd(zone);
        CreateGapFence(zone);
    }

    private static void CreateLowBeam(Transform zone, Vector3 position)
    {
        Transform lowBeam = CreateGroup("Low Beam", zone, position);
        float halfSpan = LowBeamSpan / 2f;
        float postHeight = LowBeamClearance + LowBeamThickness;

        CreateBlock("Left Post", lowBeam,
            new Vector3(-halfSpan, postHeight / 2f, 0f),
            new Vector3(LowBeamThickness, postHeight, LowBeamThickness),
            _warning);

        CreateBlock("Right Post", lowBeam,
            new Vector3(halfSpan, postHeight / 2f, 0f),
            new Vector3(LowBeamThickness, postHeight, LowBeamThickness),
            _warning);

        CreateBlock("Beam", lowBeam,
            new Vector3(0f, LowBeamClearance + LowBeamThickness / 2f, 0f),
            new Vector3(LowBeamSpan + LowBeamThickness, LowBeamThickness, LowBeamThickness),
            _warning);
    }

    private static void CreateDeadEnd(Transform zone)
    {
        Transform deadEnd = CreateGroup("Dead End", zone, new Vector3(9f, 0f, 5.5f));
        float halfWidth = 2f;
        float halfDepth = 2.5f;

        CreateBlock("Left Wall", deadEnd,
            new Vector3(-halfWidth, WallHeight / 2f, 0f),
            new Vector3(WallThickness, WallHeight, halfDepth * 2f),
            _concrete);

        CreateBlock("Right Wall", deadEnd,
            new Vector3(halfWidth, WallHeight / 2f, 0f),
            new Vector3(WallThickness, WallHeight, halfDepth * 2f),
            _concrete);

        CreateBlock("Back Wall", deadEnd,
            new Vector3(0f, WallHeight / 2f, -halfDepth),
            new Vector3(halfWidth * 2f + WallThickness, WallHeight, WallThickness),
            _concrete);
    }

    private static void CreateGapFence(Transform zone)
    {
        Transform gapFence = CreateGroup("Gap Fence", zone, Vector3.zero);
        float fenceLine = -8f;
        float westEnd = -13.5f;
        float eastEnd = 12.5f;
        float narrowGapCenter = -6f;
        float wideGapCenter = 4f;
        float narrowGapHalf = (NarrowGapWidth + FencePostSize) / 2f;
        float wideGapHalf = (WideGapWidth + FencePostSize) / 2f;

        CreateFence(gapFence, "West Section",
            new Vector3(westEnd, 0f, fenceLine),
            new Vector3(narrowGapCenter - narrowGapHalf, 0f, fenceLine));

        CreateFence(gapFence, "Middle Section",
            new Vector3(narrowGapCenter + narrowGapHalf, 0f, fenceLine),
            new Vector3(wideGapCenter - wideGapHalf, 0f, fenceLine));

        CreateFence(gapFence, "East Section",
            new Vector3(wideGapCenter + wideGapHalf, 0f, fenceLine),
            new Vector3(eastEnd, 0f, fenceLine));

        CreateFence(gapFence, "Closing Section",
            new Vector3(eastEnd, 0f, fenceLine),
            new Vector3(eastEnd, 0f, -ParkEdge - TestZoneCenter.z));
    }

    private static void CreateDynamicObstacles()
    {
        Transform dynamicObstacles = CreateGroup("Dynamic Obstacles", null, Vector3.zero);

        GameObject dumpster = CreateBlock("Dumpster", dynamicObstacles,
            new Vector3(-7f, DumpsterSize.y / 2f, 5.5f),
            DumpsterSize,
            _dumpster);

        NavMeshObstacle obstacle = dumpster.AddComponent<NavMeshObstacle>();
        obstacle.shape = NavMeshObstacleShape.Box;
        obstacle.carving = true;

        NavMeshModifier modifier = dumpster.AddComponent<NavMeshModifier>();
        modifier.ignoreFromBuild = true;
    }

    private static void CreateSpawnPoints()
    {
        Transform spawnPoints = CreateGroup("Spawn Points", null, Vector3.zero);

        CreateSpawnPoint(spawnPoints, "Player Spawn Point", new Vector3(0f, 0f, -12f), PlayerSpawnIconName);

        Transform enemySpawnPoints = CreateGroup("Enemy Spawn Points", spawnPoints, Vector3.zero);
        CreateSpawnPoint(enemySpawnPoints, "Enemy Spawn Point 1", new Vector3(-24f, 0f, 26f), EnemySpawnIconName);
        CreateSpawnPoint(enemySpawnPoints, "Enemy Spawn Point 2", new Vector3(24f, 0f, 27f), EnemySpawnIconName);
        CreateSpawnPoint(enemySpawnPoints, "Enemy Spawn Point 3", new Vector3(25f, 0f, -27f), EnemySpawnIconName);
        CreateSpawnPoint(enemySpawnPoints, "Enemy Spawn Point 4", new Vector3(-16f, 0f, -27f), EnemySpawnIconName);
    }

    private static void CreateSpawnPoint(Transform parent, string name, Vector3 position, string iconName)
    {
        Transform spawnPoint = CreateGroup(name, parent, position);
        Texture2D icon = EditorGUIUtility.IconContent(iconName).image as Texture2D;

        if (icon != null)
        {
            EditorGUIUtility.SetIconForObject(spawnPoint.gameObject, icon);
        }
    }

    private static NavMeshSurface CreateNavigation()
    {
        GameObject navigation = new GameObject("Navigation");
        NavMeshSurface surface = navigation.AddComponent<NavMeshSurface>();
        surface.collectObjects = CollectObjects.All;
        surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;

        return surface;
    }

    private static void BakeNavMesh(NavMeshSurface surface)
    {
        CreateFolderIfMissing(ScenesFolderPath, SceneName);
        AssetDatabase.DeleteAsset(NavMeshAssetPath);

        surface.BuildNavMesh();

        AssetDatabase.CreateAsset(surface.navMeshData, NavMeshAssetPath);
        EditorUtility.SetDirty(surface);
        AssetDatabase.SaveAssets();
    }

    private static void CreateRamp(Transform parent, string name, Vector3 topEdgePosition, float yRotation,
        float angle, float height, float width, Material material)
    {
        float angleInRadians = angle * Mathf.Deg2Rad;
        float run = height / Mathf.Tan(angleInRadians);
        float slopeLength = height / Mathf.Sin(angleInRadians);

        Vector3 surfaceNormal = new Vector3(Mathf.Sin(angleInRadians), Mathf.Cos(angleInRadians), 0f);
        Vector3 surfaceCenter = new Vector3(run / 2f, height / 2f, 0f);
        Vector3 slabCenter = surfaceCenter - surfaceNormal * (RampThickness / 2f);

        Quaternion direction = Quaternion.Euler(0f, yRotation, 0f);
        Quaternion rotation = direction * Quaternion.Euler(0f, 0f, -angle);

        CreateBlock(name, parent,
            topEdgePosition + direction * slabCenter,
            new Vector3(slopeLength, RampThickness, width),
            material, rotation.eulerAngles);
    }

    private static void CreateStairs(Transform parent, string name, Vector3 topEdgePosition, float yRotation,
        float totalHeight, int stepCount, float stepDepth, float width, Material material)
    {
        Transform stairs = CreateGroup(name, parent, topEdgePosition, yRotation);
        float stepHeight = totalHeight / stepCount;

        for (int stepIndex = 0; stepIndex < stepCount; stepIndex++)
        {
            float height = totalHeight - stepHeight * stepIndex;
            float distanceFromTop = stepDepth * stepIndex + stepDepth / 2f;

            CreateBlock($"Step {stepIndex + 1}", stairs,
                new Vector3(distanceFromTop, height / 2f, 0f),
                new Vector3(stepDepth, height, width),
                material);
        }
    }

    private static Transform CreateGroup(string name, Transform parent, Vector3 localPosition, float yRotation = 0f)
    {
        GameObject group = new GameObject(name);
        group.transform.SetParent(parent, false);
        group.transform.localPosition = localPosition;
        group.transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);

        return group.transform;
    }

    private static GameObject CreateBlock(string name, Transform parent, Vector3 localPosition, Vector3 localScale,
        Material material, Vector3 localEulerAngles = default)
    {
        return CreatePrimitive(PrimitiveType.Cube, name, parent, localPosition, localScale, material, localEulerAngles);
    }

    private static GameObject CreateCylinder(string name, Transform parent, Vector3 localPosition, Vector3 localScale,
        Material material, Vector3 localEulerAngles = default)
    {
        return CreatePrimitive(PrimitiveType.Cylinder, name, parent, localPosition, localScale, material, localEulerAngles);
    }

    private static GameObject CreatePrimitive(PrimitiveType type, string name, Transform parent, Vector3 localPosition,
        Vector3 localScale, Material material, Vector3 localEulerAngles)
    {
        GameObject primitive = GameObject.CreatePrimitive(type);
        primitive.name = name;
        primitive.transform.SetParent(parent, false);
        primitive.transform.localPosition = localPosition;
        primitive.transform.localRotation = Quaternion.Euler(localEulerAngles);
        primitive.transform.localScale = localScale;
        primitive.GetComponent<Renderer>().sharedMaterial = material;

        return primitive;
    }

    private static void RemoveCollider(GameObject target)
    {
        Object.DestroyImmediate(target.GetComponent<Collider>());
    }
}
