using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.TextCore.LowLevel;
using UnityEngine.UI;

public static class GameClientSetup
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    private const string FontPath = "Assets/Fonts/BeVietnamPro-Regular.ttf";
    private const string FontAssetPath = "Assets/Fonts/BeVietnamPro SDF.asset";

    [MenuItem("Tools/Game Client/Build Scene")]
    public static void Build()
    {
        EnsureTmpResources();
        TMP_FontAsset font = CreateFontAsset();

        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        Camera camera = cameraObject.GetComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.05f, 0.07f, 0.11f, 1f);
        camera.orthographic = true;
        camera.orthographicSize = 5f;

        GameObject canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject eventObject = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        eventObject.GetComponent<EventSystem>().firstSelectedGameObject = null;

        Color surface = new Color(0.11f, 0.15f, 0.23f, 1f);
        Color card = new Color(0.16f, 0.21f, 0.31f, 1f);
        Color accent = new Color(0.94f, 0.64f, 0.30f, 1f);

        GameObject panelLogin = CreatePanel(canvasObject.transform, "PanelLogin", font);
        GameObject panelGame = CreatePanel(canvasObject.transform, "PanelGame", font);
        panelGame.SetActive(false);

        GameObject loginCard = CreatePanel(panelLogin.transform, "LoginCard", font, card);
        Layout(panelLogin, loginCard, Vector2.zero, new Vector2(920f, 760f));
        TextMeshProUGUI loginTitle = CreateText(loginCard.transform, "LoginTitle", "PET ADVENTURE", font, 54);
        loginTitle.alignment = TextAlignmentOptions.Center;
        loginTitle.color = accent;
        Layout(loginCard, loginTitle.gameObject, new Vector2(0f, 300f), new Vector2(800f, 80f));
        TextMeshProUGUI loginSubtitle = CreateText(loginCard.transform, "LoginSubtitle", "Đăng nhập để bắt đầu hành trình", font, 28);
        loginSubtitle.alignment = TextAlignmentOptions.Center;
        loginSubtitle.color = new Color(0.80f, 0.84f, 0.90f, 1f);
        Layout(loginCard, loginSubtitle.gameObject, new Vector2(0f, 240f), new Vector2(800f, 50f));

        TMP_InputField inputUsername = CreateInput(loginCard.transform, "InputUsername", "Tên đăng nhập", font);
        TMP_InputField inputPassword = CreateInput(loginCard.transform, "InputPassword", "Mật khẩu", font);
        inputPassword.contentType = TMP_InputField.ContentType.Password;
        Button buttonLogin = CreateButton(loginCard.transform, "ButtonLogin", "Đăng nhập", font);
        TextMeshProUGUI loginStatus = CreateText(loginCard.transform, "TextLoginStatus", "", font, 28);
        loginStatus.alignment = TextAlignmentOptions.Center;
        Layout(loginCard, inputUsername.gameObject, new Vector2(0f, 130f), new Vector2(620f, 72f));
        Layout(loginCard, inputPassword.gameObject, new Vector2(0f, 35f), new Vector2(620f, 72f));
        Layout(loginCard, buttonLogin.gameObject, new Vector2(0f, -70f), new Vector2(360f, 82f));
        Layout(loginCard, loginStatus.gameObject, new Vector2(0f, -190f), new Vector2(840f, 110f));

        GameObject header = CreatePanel(panelGame.transform, "Header", font, surface);
        Layout(panelGame, header, new Vector2(0f, 440f), new Vector2(1760f, 100f));
        TextMeshProUGUI brand = CreateText(header.transform, "Brand", "PET ADVENTURE", font, 38);
        brand.color = accent;
        Layout(header, brand.gameObject, new Vector2(-620f, 0f), new Vector2(500f, 70f));
        TextMeshProUGUI welcome = CreateText(header.transform, "TextWelcome", "Xin chào", font, 30);
        Layout(header, welcome.gameObject, new Vector2(80f, 0f), new Vector2(900f, 70f));
        Button logoutButton = CreateButton(header.transform, "ButtonLogout", "Đăng xuất", font);
        Layout(header, logoutButton.gameObject, new Vector2(720f, 0f), new Vector2(260f, 70f));

        GameObject createCard = CreatePanel(panelGame.transform, "CreateCard", font, card);
        Layout(panelGame, createCard, new Vector2(-470f, -60f), new Vector2(760f, 820f));
        TextMeshProUGUI createTitle = CreateText(createCard.transform, "CreateTitle", "Tạo nhân vật", font, 38);
        createTitle.color = accent;
        Layout(createCard, createTitle.gameObject, new Vector2(0f, 340f), new Vector2(700f, 60f));
        TMP_InputField inputName = CreateInput(createCard.transform, "InputCharacterName", "Tên nhân vật", font);
        inputName.characterLimit = 50;
        TMP_Dropdown classDropdown = CreateDropdown(createCard.transform, "DropdownClass", font);
        Button createButton = CreateButton(createCard.transform, "ButtonCreate", "Tạo nhân vật", font);
        Layout(createCard, inputName.gameObject, new Vector2(0f, 220f), new Vector2(620f, 72f));
        Layout(createCard, classDropdown.gameObject, new Vector2(0f, 120f), new Vector2(620f, 72f));
        Layout(createCard, createButton.gameObject, new Vector2(0f, 10f), new Vector2(360f, 80f));

        GameObject rosterCard = CreatePanel(panelGame.transform, "RosterCard", font, card);
        Layout(panelGame, rosterCard, new Vector2(470f, -60f), new Vector2(820f, 820f));
        TextMeshProUGUI rosterTitle = CreateText(rosterCard.transform, "RosterTitle", "Linh thú của bạn", font, 38);
        rosterTitle.color = accent;
        Layout(rosterCard, rosterTitle.gameObject, new Vector2(0f, 340f), new Vector2(760f, 60f));
        TMP_Dropdown characterDropdown = CreateDropdown(rosterCard.transform, "DropdownCharacters", font);
        Layout(rosterCard, characterDropdown.gameObject, new Vector2(0f, 230f), new Vector2(740f, 72f));
        GameObject statsBox = CreatePanel(rosterCard.transform, "StatsBox", font, surface);
        Layout(rosterCard, statsBox, new Vector2(0f, 40f), new Vector2(740f, 260f));
        TextMeshProUGUI stats = CreateText(statsBox.transform, "TextStats", "", font, 32);
        Layout(statsBox, stats.gameObject, new Vector2(-160f, 0f), new Vector2(400f, 220f));
        Button levelUpButton = CreateButton(rosterCard.transform, "ButtonLevelUp", "THĂNG CẤP", font);
        Layout(rosterCard, levelUpButton.gameObject, new Vector2(-160f, -150f), new Vector2(380f, 82f));
        TextMeshProUGUI gameStatus = CreateText(rosterCard.transform, "TextGameStatus", "", font, 26);
        gameStatus.alignment = TextAlignmentOptions.Center;
        Layout(rosterCard, gameStatus.gameObject, new Vector2(0f, -270f), new Vector2(740f, 110f));

        GameObject apiObject = new GameObject("Api");
        ApiClient api = apiObject.AddComponent<ApiClient>();

        GameUI ui = canvasObject.AddComponent<GameUI>();
        SerializedObject so = new SerializedObject(ui);
        SetRef(so, "panelLogin", panelLogin);
        SetRef(so, "panelGame", panelGame);
        SetRef(so, "inputUsername", inputUsername);
        SetRef(so, "inputPassword", inputPassword);
        SetRef(so, "inputCharacterName", inputName);
        SetRef(so, "dropdownClass", classDropdown);
        SetRef(so, "dropdownCharacters", characterDropdown);
        SetRef(so, "buttonLogin", buttonLogin);
        SetRef(so, "buttonCreate", createButton);
        SetRef(so, "buttonLevelUp", levelUpButton);
        SetRef(so, "buttonLogout", logoutButton);
        SetRef(so, "textLoginStatus", loginStatus);
        SetRef(so, "textWelcome", welcome);
        SetRef(so, "textStats", stats);
        SetRef(so, "textGameStatus", gameStatus);
        SetRef(so, "api", api);
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();
        Debug.Log("GameClient setup done: " + ScenePath);
    }

    private static void EnsureTmpResources()
    {
        if (AssetDatabase.LoadAssetAtPath<TMP_Settings>("Assets/TextMesh Pro/Resources/TMP Settings.asset") != null)
        {
            return;
        }
        throw new System.InvalidOperationException("Import TMP Essential Resources first");
    }

    private static TMP_FontAsset CreateFontAsset()
    {
        TMP_FontAsset existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (existing != null)
        {
            return existing;
        }

        Font font = AssetDatabase.LoadAssetAtPath<Font>(FontPath);
        if (font == null)
        {
            throw new System.InvalidOperationException("Missing font: " + FontPath);
        }

        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(
            font, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
            TMPro.AtlasPopulationMode.Dynamic, true);
        asset.name = "BeVietnamPro SDF";
        asset.atlasPopulationMode = TMPro.AtlasPopulationMode.Dynamic;
        AssetDatabase.CreateAsset(asset, FontAssetPath);
        asset.TryAddCharacters("ÀÁÂÃÈÉÊÌÍÎÏĐÒÓÔÕÙÚÝàáâãèéêìíîïđòóôõùúýăĂâÂđĐêÊôÔơƠưƯ0123456789");
        if (asset.atlasTexture != null)
        {
            AssetDatabase.AddObjectToAsset(asset.atlasTexture, asset);
        }
        if (asset.material != null)
        {
            AssetDatabase.AddObjectToAsset(asset.material, asset);
        }
        TMP_Settings.defaultFontAsset = asset;
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(FontAssetPath, ImportAssetOptions.ForceUpdate);
        return AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
    }

    private static GameObject CreatePanel(Transform parent, string name, TMP_FontAsset font, Color? color = null)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go);
        go.GetComponent<Image>().color = color ?? new Color(0.08f, 0.11f, 0.18f, 0.98f);
        return go;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string value, TMP_FontAsset font, int size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        Stretch(go);
        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = size;
        text.color = Color.white;
        text.text = value;
        return text;
    }

    private static TMP_InputField CreateInput(Transform parent, string name, string placeholder, TMP_FontAsset font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(TMP_InputField));
        go.transform.SetParent(parent, false);
        Stretch(go);
        go.GetComponent<Image>().color = new Color(0.16f, 0.20f, 0.28f, 1f);

        GameObject area = new GameObject("Text Area", typeof(RectTransform));
        area.transform.SetParent(go.transform, false);
        Stretch(area);

        TextMeshProUGUI text = CreateText(area.transform, "Text", "", font, 28);
        TextMeshProUGUI hint = CreateText(area.transform, "Placeholder", placeholder, font, 28);
        hint.color = new Color(1f, 1f, 1f, 0.45f);

        TMP_InputField field = go.GetComponent<TMP_InputField>();
        field.textComponent = text;
        field.placeholder = hint;
        field.targetGraphic = go.GetComponent<Image>();
        return field;
    }

    private static Button CreateButton(Transform parent, string name, string label, TMP_FontAsset font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        Stretch(go);
        go.GetComponent<Image>().color = new Color(0.94f, 0.65f, 0.30f, 1f);
        TextMeshProUGUI text = CreateText(go.transform, "Text", label, font, 30);
        text.alignment = TextAlignmentOptions.Center;
        return go.GetComponent<Button>();
    }

    private static TMP_Dropdown CreateDropdown(Transform parent, string name, TMP_FontAsset font)
    {
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(TMP_Dropdown));
        go.transform.SetParent(parent, false);
        Stretch(go);
        go.GetComponent<Image>().color = new Color(0.16f, 0.20f, 0.28f, 1f);

        TextMeshProUGUI caption = CreateText(go.transform, "Caption", "", font, 28);
        caption.alignment = TextAlignmentOptions.MidlineLeft;
        Stretch(caption.gameObject);

        GameObject template = new GameObject("Template", typeof(RectTransform), typeof(Image), typeof(ScrollRect), typeof(UnityEngine.UI.Mask));
        template.transform.SetParent(go.transform, false);
        template.GetComponent<Image>().color = new Color(0.10f, 0.13f, 0.21f, 1f);
        RectTransform tr = template.GetComponent<RectTransform>();
        tr.anchorMin = new Vector2(0f, 0f);
        tr.anchorMax = new Vector2(1f, 0f);
        tr.pivot = new Vector2(0.5f, 0f);
        tr.anchoredPosition = Vector2.zero;
        tr.sizeDelta = new Vector2(0f, 300f);
        template.SetActive(false);

        GameObject viewport = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(RectMask2D));
        viewport.transform.SetParent(template.transform, false);
        Stretch(viewport);
        viewport.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);

        GameObject content = new GameObject("Content", typeof(RectTransform));
        content.transform.SetParent(viewport.transform, false);
        Stretch(content);

        GameObject item = new GameObject("Item", typeof(RectTransform), typeof(Toggle));
        item.transform.SetParent(content.transform, false);
        RectTransform ir = item.GetComponent<RectTransform>();
        ir.anchorMin = new Vector2(0f, 1f);
        ir.anchorMax = new Vector2(1f, 1f);
        ir.pivot = new Vector2(0.5f, 1f);
        ir.anchoredPosition = Vector2.zero;
        ir.sizeDelta = new Vector2(0f, 60f);
        TextMeshProUGUI itemText = CreateText(item.transform, "Item Label", "", font, 28);
        itemText.alignment = TextAlignmentOptions.MidlineLeft;
        Stretch(itemText.gameObject);

        TextMeshProUGUI arrow = CreateText(go.transform, "Arrow", "▼", font, 24);
        RectTransform ar = arrow.rectTransform;
        ar.anchorMin = new Vector2(1f, 0.5f);
        ar.anchorMax = new Vector2(1f, 0.5f);
        ar.pivot = new Vector2(1f, 0.5f);
        ar.anchoredPosition = new Vector2(-10f, 0f);
        ar.sizeDelta = new Vector2(40f, 40f);

        TMP_Dropdown dropdown = go.GetComponent<TMP_Dropdown>();
        dropdown.targetGraphic = go.GetComponent<Image>();
        dropdown.template = template.GetComponent<RectTransform>();
        dropdown.captionText = caption;
        dropdown.itemText = itemText;
        dropdown.ClearOptions();
        return dropdown;
    }

    private static void Stretch(GameObject go)
    {
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Layout(GameObject panel, GameObject child, Vector2 position, Vector2 size)
    {
        RectTransform rect = child.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void SetRef(SerializedObject so, string property, Object value)
    {
        SerializedProperty prop = so.FindProperty(property);
        if (prop == null)
        {
            throw new System.InvalidOperationException("Missing field: " + property);
        }
        prop.objectReferenceValue = value;
    }
}
