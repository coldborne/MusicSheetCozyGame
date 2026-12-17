using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class DeskSceneBuilder
{
    private const string Title = "Music Folders";
    private const string ShaderName = "Universal Render Pipeline/Lit";
    private const string ScenePath = "Assets/Scenes/Desk.unity";
    private const string WindPath = "Assets/Settings/Wind.asset";
    private const float PlaneMeshSize = 10f;
    private const float PaperThickness = 0.04f;
    private const float WallHeight = 6f;

    private static readonly string[] _folders = { "Scenes", "Prefabs", "Materials", "Textures", "Settings", "MusicPieces" };
    private static readonly Vector2 _sheetSize = new Vector2(1.2f, 1.7f);
    private static readonly Vector2 _sleeveSize = new Vector2(1.4f, 1.9f);
    private static readonly Vector2 _folderSize = new Vector2(2f, 2.7f);
    private static readonly Vector2 _deskSize = new Vector2(14f, 8f);
    private static readonly Vector3 _trashBinPosition = new Vector3(5.2f, 0f, 2.4f);
    private static readonly Vector3 _sheetHoles = new Vector3(-0.53f, 0f, 0f);
    private static readonly Vector3 _sleeveHoles = new Vector3(-0.63f, 0f, 0f);
    private static readonly float[] _holeRows = { -0.4f, 0.4f };
    private static readonly float[] _sides = { -1f, 1f };
    private static readonly Dictionary<string, Material> _createdMaterials = new Dictionary<string, Material>();
    private static readonly Color _inkColor = new Color(0.2f, 0.17f, 0.17f);

    private static TMP_FontAsset _font;

    [MenuItem("Music Folders/Собрать тестовую сцену")]
    private static void Build()
    {
        if (Shader.Find(ShaderName) == null)
        {
            EditorUtility.DisplayDialog(Title, "Нужен проект на URP: шейдер URP Lit не найден.", "Понятно");
            return;
        }

        if (TextFontRepair.TryGetFont(out _font) == false)
            return;

        if (File.Exists(ScenePath) && EditorUtility.DisplayDialog(Title,
                "Сцена Desk, префабы и материалы будут созданы заново. Ваши изменения в них пропадут.",
                "Пересобрать", "Отмена") == false)
            return;

        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() == false)
            return;

        CreateFolders();
        _createdMaterials.Clear();

        Wind wind = CreateWind();
        GameObject sheetPrefab = CreateSheetPrefab(wind);
        GameObject sleevePrefab = CreateSleevePrefab(wind);
        GameObject folderPrefab = CreateFolderPrefab();
        GameObject holePunchPrefab = CreateHolePunchPrefab();
        GameObject trashBinPrefab = CreateTrashBinPrefab();

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        Camera camera = Camera.main;
        camera.transform.position = new Vector3(0f, 10f, -5.5f);
        camera.transform.LookAt(Vector3.zero);
        camera.fieldOfView = 45f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.25f, 0.18f, 0.16f);

        CreateDesk();
        InputReader inputReader = new GameObject("InputReader").AddComponent<InputReader>();
        HandAim aim = CreateHand(camera, inputReader);
        CreateInterface(inputReader, aim);

        Transform sheets = new GameObject("MusicSheets").transform;
        Transform sleeves = new GameObject("Sleeves").transform;
        Transform folders = new GameObject("Folders").transform;
        Transform tools = new GameObject("Tools").transform;

        PlacePrefab(holePunchPrefab, tools, new Vector3(1.8f, 0f, 2.1f));
        PlacePrefab(trashBinPrefab, tools, _trashBinPosition);
        PlacePrefab(folderPrefab, folders, new Vector3(5f, 0.02f, -0.5f));

        MusicSheetStand sheetStand = CreateStand<MusicSheetStand>("MusicSheetStand", "Ноты", tools,
            new Vector3(-5.9f, 0f, 2.2f), _sheetSize, "Paper", sheetPrefab.GetComponent<MusicSheet>(), sheets);
        SetReferences(sheetStand, "_pieces", CreatePieces());

        CreateStand<SleeveStand>("SleeveStand", "Файлики", tools,
            new Vector3(-4f, 0f, 2.2f), _sleeveSize, "SleeveStack", sleevePrefab.GetComponent<Sleeve>(), sleeves);
        CreateStand<FolderStand>("FolderStand", "Папки", tools,
            new Vector3(-1.7f, 0f, 2.2f), _folderSize, "Folder", folderPrefab.GetComponent<Folder>(), folders);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
    }

    [MenuItem("Music Folders/Добавить мусорку в открытую сцену")]
    private static void AddTrashBin()
    {
        if (Shader.Find(ShaderName) == null)
        {
            EditorUtility.DisplayDialog(Title, "Нужен проект на URP: шейдер URP Lit не найден.", "Понятно");
            return;
        }

        CreateFolders();
        _createdMaterials.Clear();
        AddPlacementToFolderPrefabs();

        GameObject tools = GameObject.Find("Tools");
        Transform parent = tools != null ? tools.transform : null;
        PlacePrefab(CreateTrashBinPrefab(), parent, _trashBinPosition);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
    }

    private static void AddPlacementToFolderPrefabs()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            Folder prefab = AssetDatabase.LoadAssetAtPath<Folder>(path);

            if (prefab == null || prefab.GetComponent<Placement>() != null)
                continue;

            GameObject contents = PrefabUtility.LoadPrefabContents(path);
            contents.AddComponent<Placement>();
            PrefabUtility.SaveAsPrefabAsset(contents, path);
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }

    private static void CreateFolders()
    {
        foreach (string folder in _folders)
        {
            if (AssetDatabase.IsValidFolder("Assets/" + folder) == false)
                AssetDatabase.CreateFolder("Assets", folder);
        }
    }

    private static Wind CreateWind()
    {
        Wind wind = AssetDatabase.LoadAssetAtPath<Wind>(WindPath);

        if (wind != null)
            return wind;

        wind = ScriptableObject.CreateInstance<Wind>();
        AssetDatabase.CreateAsset(wind, WindPath);

        return wind;
    }

    private static GameObject CreateSheetPrefab(Wind wind)
    {
        Material material = CreateMaterial("Paper", new Color(1f, 0.98f, 0.93f));

        GameObject sheet = new GameObject("MusicSheet");
        AddPaperPhysics(sheet, _sheetSize, wind);
        sheet.AddComponent<MusicSheet>();

        GameObject visual = CreatePaperVisual(sheet.transform, _sheetSize, material);
        PaperFlutter flutter = visual.AddComponent<PaperFlutter>();

        TextMeshPro title = CreateText("Title", sheet.transform, new Vector3(0f, 0.015f, 0.7f),
            Quaternion.Euler(90f, 0f, 0f), new Vector2(1f, 0.2f), 1.3f);
        SetReference(title.gameObject.AddComponent<PaperText>(), "_flutter", flutter);

        MusicSheetView view = sheet.AddComponent<MusicSheetView>();
        SetReference(view, "_paper", visual.GetComponent<MeshRenderer>());
        SetReference(view, "_title", title);

        Transform holes = AddHoles(sheet, _sheetHoles, 0.012f);

        foreach (Transform hole in holes)
            SetReference(hole.gameObject.AddComponent<PaperSurfacePoint>(), "_flutter", flutter);

        return SavePrefab(sheet);
    }

    private static GameObject CreateSleevePrefab(Wind wind)
    {
        Material material = CreateMaterial("Sleeve", new Color(0.55f, 0.8f, 1f, 0.35f));
        MakeTransparent(material);

        GameObject sleeve = new GameObject("Sleeve");
        AddPaperPhysics(sleeve, _sleeveSize, wind);
        sleeve.AddComponent<Sleeve>();

        GameObject visual = CreatePaperVisual(sleeve.transform, _sleeveSize, material);
        visual.transform.localPosition = Vector3.up * 0.022f;

        Transform slot = CreatePoint("Slot", sleeve.transform, new Vector3(0.06f, 0f, 0f));
        SetReference(sleeve.GetComponent<SleevePocket>(), "_slot", slot);
        AddHoles(sleeve, _sleeveHoles, 0.024f);

        return SavePrefab(sleeve);
    }

    private static Transform AddHoles(GameObject paper, Vector3 center, float height)
    {
        Material material = CreateMaterial("Hole", new Color(0.12f, 0.1f, 0.1f));
        Transform holes = CreatePoint("Holes", paper.transform, Vector3.zero);

        foreach (float row in _holeRows)
        {
            CreateShape(PrimitiveType.Cylinder, "Hole", holes, center + new Vector3(0f, height, row),
                new Vector3(0.09f, 0.002f, 0.09f), material);
        }

        SetVector(paper.GetComponent<Perforation>(), "_holesCenter", center);
        SetReference(paper.AddComponent<PerforationView>(), "_holes", holes.gameObject);

        return holes;
    }

    private static GameObject CreateFolderPrefab()
    {
        Material coverMaterial = CreateMaterial("Folder", new Color(0.72f, 0.32f, 0.3f));
        Material metalMaterial = CreateMaterial("Metal", new Color(0.75f, 0.75f, 0.78f));
        Material stickerMaterial = CreateMaterial("Sticker", new Color(0.98f, 0.94f, 0.82f));

        GameObject folder = new GameObject("Folder");
        BoxCollider collider = folder.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, 0.04f, 0f);
        collider.size = new Vector3(_folderSize.x, 0.08f, _folderSize.y);
        AddRigidbody(folder, 1f);

        folder.AddComponent<Folder>();
        SetFloat(folder.GetComponent<Draggable>(), "_tiltPerSpeed", 0.015f);
        SetFloat(folder.GetComponent<Draggable>(), "_maxThrowSpeed", 1.5f);

        CreateShape(PrimitiveType.Cube, "Cover", folder.transform, collider.center, collider.size, coverMaterial);
        CreateShape(PrimitiveType.Cube, "Sticker", folder.transform, new Vector3(0f, 0.085f, -1.08f),
            new Vector3(1.75f, 0.01f, 0.4f), stickerMaterial);

        TextMeshPro labelText = CreateText("LabelText", folder.transform, new Vector3(0f, 0.1f, -1.08f),
            Quaternion.Euler(90f, 0f, 0f), new Vector2(1.65f, 0.36f), 2.2f);
        SetReference(folder.AddComponent<FolderLabelView>(), "_textView", labelText);

        Transform rings = CreatePoint("Rings", folder.transform, new Vector3(-0.55f, 0.1f, 0.25f));

        foreach (float row in _holeRows)
        {
            CreateShape(PrimitiveType.Cylinder, "Ring", rings, new Vector3(0f, 0.2f, row),
                new Vector3(0.07f, 0.22f, 0.07f), metalMaterial);
        }

        BoxCollider stackCollider = rings.gameObject.AddComponent<BoxCollider>();
        stackCollider.center = new Vector3(0.63f, 0f, 0f);
        stackCollider.size = new Vector3(_sleeveSize.x, 0f, _sleeveSize.y);

        FolderPages pages = folder.GetComponent<FolderPages>();
        SetReference(pages, "_rings", rings);
        SetReference(pages, "_stackCollider", stackCollider);

        return SavePrefab(folder);
    }

    private static GameObject CreateHolePunchPrefab()
    {
        Material bodyMaterial = CreateMaterial("PunchBody", new Color(0.16f, 0.17f, 0.2f));
        Material leverMaterial = CreateMaterial("PunchLever", new Color(0.2f, 0.55f, 0.5f));
        Material metalMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Metal.mat");

        GameObject holePunch = new GameObject("HolePunch");
        Transform root = holePunch.transform;

        BoxCollider body = holePunch.AddComponent<BoxCollider>();
        body.center = new Vector3(-0.4f, 0.22f, 0f);
        body.size = new Vector3(1.3f, 0.44f, 1.5f);

        BoxCollider dropZone = holePunch.AddComponent<BoxCollider>();
        dropZone.isTrigger = true;
        dropZone.center = new Vector3(0.15f, 0.22f, 0f);
        dropZone.size = new Vector3(2.4f, 0.44f, 2f);

        CreateShape(PrimitiveType.Cube, "Base", root, new Vector3(-0.4f, 0.04f, 0f), new Vector3(1.3f, 0.08f, 1.5f), bodyMaterial);
        CreateShape(PrimitiveType.Cube, "Back", root, new Vector3(-0.28f, 0.2f, 0f), new Vector3(0.26f, 0.26f, 1.3f), bodyMaterial);
        CreateShape(PrimitiveType.Cube, "PaperGuide", root, new Vector3(-0.11f, 0.1f, 0.3f), new Vector3(0.07f, 0.03f, 1.9f), metalMaterial);
        CreateShape(PrimitiveType.Cube, "Jaw", root, new Vector3(-0.04f, 0.25f, 0f), new Vector3(0.28f, 0.12f, 1.3f), bodyMaterial);

        foreach (float row in _holeRows)
        {
            AddPost(root, "PinHousing", new Vector3(0f, 0.36f, row), 0.2f, 0.12f, metalMaterial);
            AddPost(root, "Pin", new Vector3(0f, 0.46f, row), 0.11f, 0.12f, metalMaterial);
        }

        SetReference(holePunch.AddComponent<HolePunch>(), "_lever", CreatePunchLever(root, leverMaterial, metalMaterial));
        SetReference(holePunch.GetComponent<HolePunch>(), "_slot", CreatePoint("Slot", root, new Vector3(0f, 0.12f, 0f)));
        SetReference(holePunch.GetComponent<HolePunch>(), "_exit", CreatePoint("Exit", root, new Vector3(-0.1f, 0.7f, -2.8f)));

        return SavePrefab(holePunch);
    }

    private static GameObject CreateTrashBinPrefab()
    {
        const int SlatCount = 14;
        const float FullCircle = 360f;
        const float Height = 0.8f;
        const float MiddleRadius = 0.62f;
        const float RimRadius = 0.69f;
        const float SlatTilt = 8f;

        Material wallMaterial = CreateMaterial("TrashBin", new Color(0.36f, 0.5f, 0.62f));
        Material rimMaterial = CreateMaterial("TrashBinRim", new Color(0.24f, 0.35f, 0.45f));
        Material insideMaterial = CreateMaterial("TrashBinInside", new Color(0.1f, 0.12f, 0.15f));

        GameObject trashBin = new GameObject("TrashBin");
        Transform root = trashBin.transform;

        BoxCollider collider = trashBin.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, Height / 2f, 0f);
        collider.size = new Vector3(RimRadius * 2f, Height, RimRadius * 2f);

        AddPost(root, "Inside", new Vector3(0f, 0.03f, 0f), 1.16f, 0.06f, insideMaterial);

        for (int i = 0; i < SlatCount; i++)
        {
            Transform side = CreatePoint("Side", root, Vector3.zero);
            side.localRotation = Quaternion.Euler(0f, FullCircle / SlatCount * i, 0f);

            GameObject slat = CreateShape(PrimitiveType.Cube, "Slat", side, new Vector3(0f, Height / 2f, MiddleRadius),
                new Vector3(0.26f, Height, 0.04f), wallMaterial);
            slat.transform.localRotation = Quaternion.Euler(SlatTilt, 0f, 0f);

            CreateShape(PrimitiveType.Cube, "Rim", side, new Vector3(0f, Height, RimRadius),
                new Vector3(0.34f, 0.07f, 0.08f), rimMaterial);
        }

        TrashBin component = trashBin.AddComponent<TrashBin>();
        SetReference(component, "_opening", CreatePoint("Opening", root, new Vector3(0f, Height + 0.2f, 0f)));
        SetReference(component, "_bottom", CreatePoint("Bottom", root, new Vector3(0f, 0.15f, 0f)));

        return SavePrefab(trashBin);
    }

    private static PunchLever CreatePunchLever(Transform root, Material leverMaterial, Material metalMaterial)
    {
        Transform lever = CreatePoint("Lever", root, new Vector3(-0.2f, 0.42f, 0f));
        lever.localRotation = Quaternion.Euler(0f, 0f, -20f);

        CreateShape(PrimitiveType.Cube, "Plate", lever, new Vector3(-0.3f, 0.05f, 0f), new Vector3(0.6f, 0.08f, 1.3f), leverMaterial);
        CreateShape(PrimitiveType.Cube, "Grip", lever, new Vector3(-0.75f, 0.05f, 0f), new Vector3(0.35f, 0.08f, 1.1f), leverMaterial);
        AddRod(lever, "GripEdge", new Vector3(-0.93f, 0.05f, 0f), 0.14f, 1.1f, leverMaterial);
        AddRod(lever, "Hinge", new Vector3(0f, 0.05f, 0f), 0.13f, 1.4f, metalMaterial);

        foreach (float row in _holeRows)
        {
            CreateShape(PrimitiveType.Cube, "PinBracket", root, new Vector3(-0.06f, 0.48f, row),
                new Vector3(0.3f, 0.05f, 0.2f), leverMaterial);
        }

        return lever.gameObject.AddComponent<PunchLever>();
    }

    private static void AddPost(Transform parent, string name, Vector3 position, float diameter, float height, Material material)
    {
        CreateShape(PrimitiveType.Cylinder, name, parent, position,
            new Vector3(diameter, height / 2f, diameter), material);
    }

    private static void AddRod(Transform parent, string name, Vector3 position, float diameter, float length, Material material)
    {
        GameObject rod = CreateShape(PrimitiveType.Cylinder, name, parent, position,
            new Vector3(diameter, length / 2f, diameter), material);
        rod.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
    }

    private static TStand CreateStand<TStand>(string name, string label, Transform parent, Vector3 position,
        Vector2 itemSize, string stackMaterialName, DeskItem prefab, Transform container)
        where TStand : Component
    {
        const int LayerCount = 5;
        const float LayerHeight = 0.04f;
        const float LayerShift = 0.03f;
        const float TrayHeight = 0.06f;
        const float TrayBorder = 0.1f;

        Material trayMaterial = CreateMaterial("Tray", new Color(0.36f, 0.24f, 0.17f));
        Material signMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Sticker.mat");
        Material stackMaterial = AssetDatabase.LoadAssetAtPath<Material>($"Assets/Materials/{stackMaterialName}.mat");

        if (stackMaterial == null)
            stackMaterial = CreateMaterial(stackMaterialName, new Color(0.7f, 0.86f, 0.95f));

        GameObject stand = new GameObject(name);
        stand.transform.SetParent(parent, false);
        stand.transform.localPosition = position;

        Vector2 traySize = itemSize + Vector2.one * (TrayBorder * 2f);
        float height = TrayHeight + LayerCount * LayerHeight;
        BoxCollider collider = stand.AddComponent<BoxCollider>();
        collider.center = new Vector3(0f, height / 2f, 0f);
        collider.size = new Vector3(traySize.x, height, traySize.y);

        CreateShape(PrimitiveType.Cube, "Tray", stand.transform, new Vector3(0f, TrayHeight / 2f, 0f),
            new Vector3(traySize.x, TrayHeight, traySize.y), trayMaterial);

        for (int i = 0; i < LayerCount; i++)
        {
            float shift = _sides[i % _sides.Length] * LayerShift;
            CreateShape(PrimitiveType.Cube, "Layer", stand.transform,
                new Vector3(shift, TrayHeight + (i + 0.5f) * LayerHeight, -shift),
                new Vector3(itemSize.x, LayerHeight * 0.8f, itemSize.y), stackMaterial);
        }

        Transform sign = CreatePoint("Sign", stand.transform, new Vector3(0f, 0.35f, traySize.y / 2f + 0.1f));
        sign.localRotation = Quaternion.Euler(45f, 0f, 0f);
        CreateShape(PrimitiveType.Cube, "Plate", sign, Vector3.zero, new Vector3(traySize.x, 0.45f, 0.05f), signMaterial);
        TextMeshPro signText = CreateText("Text", sign, new Vector3(0f, 0f, -0.04f), Quaternion.identity,
            new Vector2(traySize.x - 0.15f, 0.4f), 3f);
        signText.text = label;

        TStand component = stand.AddComponent<TStand>();
        SetReference(component, "_prefab", prefab);
        SetReference(component, "_spawnPoint", CreatePoint("SpawnPoint", stand.transform, new Vector3(0f, height + 0.05f, 0f)));
        SetReference(component, "_container", container);

        return component;
    }

    private static Object[] CreatePieces()
    {
        return new Object[]
        {
            CreatePiece("Lullaby", "Колыбельная", new Color(0.86f, 0.92f, 1f), 3),
            CreatePiece("Waltz", "Вальс", new Color(1f, 0.88f, 0.86f), 5),
            CreatePiece("Nocturne", "Ноктюрн", new Color(0.9f, 0.86f, 0.98f), 11)
        };
    }

    private static MusicPiece CreatePiece(string name, string title, Color paperColor, int melodyStep)
    {
        string path = $"Assets/MusicPieces/{name}.asset";
        MusicPiece piece = AssetDatabase.LoadAssetAtPath<MusicPiece>(path);

        if (piece != null)
            return piece;

        piece = ScriptableObject.CreateInstance<MusicPiece>();
        AssetDatabase.CreateAsset(piece, path);

        SerializedObject serializedObject = new SerializedObject(piece);
        serializedObject.FindProperty("_title").stringValue = title;
        serializedObject.FindProperty("_page").objectReferenceValue = CreateNotesTexture(name, paperColor, melodyStep);
        serializedObject.ApplyModifiedPropertiesWithoutUndo();

        return piece;
    }

    private static void CreateDesk()
    {
        Material material = CreateMaterial("Desk", new Color(0.55f, 0.38f, 0.26f));
        Transform desk = new GameObject("Desk").transform;
        GameObject top = GameObject.CreatePrimitive(PrimitiveType.Cube);
        top.name = "Top";
        top.transform.SetParent(desk, false);
        top.transform.localPosition = new Vector3(0f, -0.25f, 0f);
        top.transform.localScale = new Vector3(_deskSize.x, 0.5f, _deskSize.y);
        top.GetComponent<MeshRenderer>().sharedMaterial = material;

        GameObject borders = new GameObject("Borders");
        borders.transform.SetParent(desk, false);

        foreach (float side in _sides)
        {
            AddWall(borders, new Vector3(side * (_deskSize.x + 1f) / 2f, 0f, 0f), new Vector3(1f, WallHeight, _deskSize.y));
            AddWall(borders, new Vector3(0f, 0f, side * (_deskSize.y + 1f) / 2f), new Vector3(_deskSize.x, WallHeight, 1f));
        }
    }

    private static void AddWall(GameObject borders, Vector3 center, Vector3 size)
    {
        BoxCollider wall = borders.AddComponent<BoxCollider>();
        wall.center = center;
        wall.size = size;
    }

    private static HandAim CreateHand(Camera camera, InputReader inputReader)
    {
        GameObject hand = new GameObject("Hand");
        HandAim aim = hand.AddComponent<HandAim>();
        CarryArea carryArea = hand.AddComponent<CarryArea>();
        SetReference(aim, "_camera", camera);

        Hand component = hand.AddComponent<Hand>();
        SetReference(component, "_inputReader", inputReader);
        SetReference(component, "_aim", aim);
        SetReference(component, "_carryArea", carryArea);

        return aim;
    }

    private static void CreateInterface(InputReader inputReader, HandAim aim)
    {
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<InputSystemUIInputModule>();

        GameObject interfaceObject = new GameObject("Interface");
        Canvas canvas = interfaceObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = interfaceObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        interfaceObject.AddComponent<GraphicRaycaster>();

        GameObject inputObject = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources());
        inputObject.name = "LabelInput";
        RectTransform inputRectangle = inputObject.GetComponent<RectTransform>();
        inputRectangle.SetParent(interfaceObject.transform, false);
        inputRectangle.anchorMin = new Vector2(0.5f, 0f);
        inputRectangle.anchorMax = new Vector2(0.5f, 0f);
        inputRectangle.anchoredPosition = new Vector2(0f, 90f);
        inputRectangle.sizeDelta = new Vector2(640f, 80f);

        TMP_InputField inputField = inputObject.GetComponent<TMP_InputField>();
        inputField.fontAsset = _font;
        inputField.pointSize = 40f;
        inputField.characterLimit = 30;
        inputField.textComponent.color = _inkColor;

        inputField.textComponent.font = _font;

        TMP_Text placeholder = (TMP_Text)inputField.placeholder;
        placeholder.font = _font;
        placeholder.text = "Что в этой папке?";

        LabelWindow window = interfaceObject.AddComponent<LabelWindow>();
        SetReference(window, "_inputField", inputField);

        FolderSigner signer = interfaceObject.AddComponent<FolderSigner>();
        SetReference(signer, "_inputReader", inputReader);
        SetReference(signer, "_aim", aim);
        SetReference(signer, "_window", window);
    }

    private static TextMeshPro CreateText(string name, Transform parent, Vector3 position, Quaternion rotation,
        Vector2 size, float maxFontSize)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);

        TextMeshPro text = textObject.AddComponent<TextMeshPro>();
        text.font = _font;
        text.rectTransform.sizeDelta = size;
        text.transform.localPosition = position;
        text.transform.localRotation = rotation;
        text.color = _inkColor;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = true;
        text.fontSizeMin = 0.6f;
        text.fontSizeMax = maxFontSize;

        return text;
    }

    private static void AddPaperPhysics(GameObject paper, Vector2 size, Wind wind)
    {
        BoxCollider collider = paper.AddComponent<BoxCollider>();
        collider.size = new Vector3(size.x, PaperThickness, size.y);

        AddRigidbody(paper, 0.1f);
        paper.AddComponent<Draggable>();
        SetReference(paper.AddComponent<PaperAirflow>(), "_wind", wind);
        paper.AddComponent<PaperAerodynamics>();
    }

    private static void AddRigidbody(GameObject item, float mass)
    {
        Rigidbody rigidbody = item.AddComponent<Rigidbody>();
        rigidbody.mass = mass;
        rigidbody.angularDamping = 1.5f;
        rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
    }

    private static GameObject CreatePaperVisual(Transform parent, Vector2 size, Material material)
    {
        Vector3 scale = new Vector3(size.x / PlaneMeshSize, 1f, size.y / PlaneMeshSize);
        GameObject visual = CreateShape(PrimitiveType.Plane, "Visual", parent, Vector3.zero, scale, material);
        visual.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);

        return visual;
    }

    private static GameObject CreateShape(PrimitiveType type, string name, Transform parent, Vector3 position,
        Vector3 scale, Material material)
    {
        GameObject shape = GameObject.CreatePrimitive(type);
        Object.DestroyImmediate(shape.GetComponent<Collider>());
        shape.name = name;
        shape.transform.SetParent(parent, false);
        shape.transform.localPosition = position;
        shape.transform.localScale = scale;
        shape.GetComponent<MeshRenderer>().sharedMaterial = material;

        return shape;
    }

    private static Transform CreatePoint(string name, Transform parent, Vector3 position)
    {
        Transform point = new GameObject(name).transform;
        point.SetParent(parent, false);
        point.localPosition = position;

        return point;
    }

    private static Material CreateMaterial(string name, Color color)
    {
        string path = $"Assets/Materials/{name}.mat";

        if (_createdMaterials.TryGetValue(path, out Material created) && created != null)
            return created;

        Material material = new Material(Shader.Find(ShaderName));
        material.SetColor("_BaseColor", color);
        material.SetFloat("_Smoothness", 0.15f);
        material.SetFloat("_Cull", (float)CullMode.Off);
        material.doubleSidedGI = true;
        AssetDatabase.CreateAsset(material, path);
        _createdMaterials[path] = material;

        return material;
    }

    private static void MakeTransparent(Material material)
    {
        material.SetFloat("_Surface", 1f);
        material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite", 0f);
        material.SetOverrideTag("RenderType", "Transparent");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetShaderPassEnabled("DepthOnly", false);
        material.SetShaderPassEnabled("ShadowCaster", false);
        material.renderQueue = (int)RenderQueue.Transparent;
        EditorUtility.SetDirty(material);
    }

    private static Texture2D CreateNotesTexture(string name, Color paperColor, int melodyStep)
    {
        const int Width = 240;
        const int Height = 340;
        const int Margin = 24;
        const int TitleHeight = 60;
        const int StaffSpacing = 48;
        const int LineSpacing = 6;
        const int LineCount = 5;
        const int NoteSpacing = 22;
        const int NoteRadius = 3;
        const int StemHeight = 16;

        Texture2D texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false);
        FillRectangle(texture, 0, 0, Width, Height, paperColor);

        for (int staff = Margin; staff + LineSpacing * LineCount < Height - TitleHeight; staff += StaffSpacing)
        {
            for (int line = 0; line < LineCount; line++)
                FillRectangle(texture, Margin, staff + line * LineSpacing, Width - Margin * 2, 1, _inkColor);

            for (int x = Margin + NoteSpacing; x < Width - Margin; x += NoteSpacing)
            {
                int y = staff + (x * melodyStep + staff * 3) % (LineSpacing * LineCount);
                FillRectangle(texture, x - NoteRadius, y - NoteRadius, NoteRadius * 2, NoteRadius * 2, _inkColor);
                FillRectangle(texture, x + NoteRadius - 1, y, 1, StemHeight, _inkColor);
            }
        }

        string path = $"Assets/Textures/{name}.png";
        File.WriteAllBytes(path, texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path);

        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static void FillRectangle(Texture2D texture, int left, int bottom, int width, int height, Color color)
    {
        for (int x = left; x < left + width; x++)
        {
            for (int y = bottom; y < bottom + height; y++)
                texture.SetPixel(x, y, color);
        }
    }

    private static GameObject SavePrefab(GameObject source)
    {
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(source, $"Assets/Prefabs/{source.name}.prefab");
        Object.DestroyImmediate(source);

        return prefab;
    }

    private static void PlacePrefab(GameObject prefab, Transform parent, Vector3 position)
    {
        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        instance.transform.localPosition = position;
    }

    private static void SetReference(Component component, string fieldName, Object value)
    {
        SerializedObject serializedObject = new SerializedObject(component);
        serializedObject.FindProperty(fieldName).objectReferenceValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetReferences(Component component, string fieldName, Object[] values)
    {
        SerializedObject serializedObject = new SerializedObject(component);
        SerializedProperty property = serializedObject.FindProperty(fieldName);
        property.arraySize = values.Length;

        for (int i = 0; i < values.Length; i++)
            property.GetArrayElementAtIndex(i).objectReferenceValue = values[i];

        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetVector(Component component, string fieldName, Vector3 value)
    {
        SerializedObject serializedObject = new SerializedObject(component);
        serializedObject.FindProperty(fieldName).vector3Value = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void SetFloat(Component component, string fieldName, float value)
    {
        SerializedObject serializedObject = new SerializedObject(component);
        serializedObject.FindProperty(fieldName).floatValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }
}
