using System;
using System.Collections;
using System.IO;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class GameClientTests
{
    private const string ScenePath = "Assets/Scenes/Main.unity";
    private const string Output = @"D:\Unity\Pet Adventure\_NopBai\ASM2\Docs\ASM1";
    private const string PlayerA = "lab8b1796404130675";
    private const string PlayerB = "swB1796404669676";
    private const string Password = "Abc@12345";

    private static int step;
    private static float next;
    private static int remainingStep;
    private static float remainingNext;
    private static string adminToken = "";
    private static string playerToken = "";
    private static int selectedId;

    private static int c10Step;
    private static float c10Next;
    private static int c10Id;

    [MenuItem("Tools/Game Client/Run TC-C 10")]
    public static void RunC10()
    {
        EditorSceneManager.OpenScene(ScenePath);
        c10Step = 0;
        c10Next = Time.realtimeSinceStartup + 2f;
        EditorApplication.isPlaying = true;
        EditorApplication.update -= TickC10;
        EditorApplication.update += TickC10;
    }

    private static void TickC10()
    {
        if (!EditorApplication.isPlaying || Time.realtimeSinceStartup < c10Next) return;

        switch (c10Step)
        {
            case 0:
                Fill("InputUsername", PlayerA);
                Fill("InputPassword", Password);
                Click("ButtonLogin");
                c10Next = Time.realtimeSinceStartup + 3f;
                c10Step = 1;
                break;
            case 1:
                GameUI ui10 = GameObject.Find("Canvas").GetComponent<GameUI>();
                FieldInfo listField = typeof(GameUI).GetField("characters", BindingFlags.NonPublic | BindingFlags.Instance);
                IList list10 = (IList)listField.GetValue(ui10);
                GameObject.Find("DropdownCharacters").GetComponent<TMP_Dropdown>().value = 0;
                c10Id = ((CharacterDto)list10[0]).id;
                ApiClient api10 = GameObject.Find("Api").GetComponent<ApiClient>();
                string savedToken = GetToken(api10);
                string adminBody = ApiClient.ToJson(new LoginRequest { username = "admin", password = "Admin@123" });
                api10.Send("POST", "/api/auth/login", adminBody, (status, text) =>
                {
                    if (status == 200)
                    {
                        LoginResponse admin = JsonUtility.FromJson<LoginResponse>(text);
                        api10.SetToken(admin.token);
                        api10.Send("DELETE", "/api/admin/characters/" + c10Id, null, (deleteStatus, deleteText) =>
                        {
                            api10.SetToken(savedToken);
                        });
                    }
                });
                c10Next = Time.realtimeSinceStartup + 3f;
                c10Step = 2;
                break;
            case 2:
                Click("ButtonLevelUp");
                c10Next = Time.realtimeSinceStartup + 3f;
                c10Step = 3;
                break;
            case 3:
                Shot("TC-C10");
                EditorApplication.update -= TickC10;
                Debug.Log("TC-C10 finished");
                EditorApplication.Exit(0);
                break;
        }
    }

    [MenuItem("Tools/Game Client/Run TC-C 09-10")]
    public static void RunRemaining()
    {
        EditorSceneManager.OpenScene(ScenePath);
        remainingStep = 0;
        remainingNext = Time.realtimeSinceStartup + 2f;
        EditorApplication.isPlaying = true;
        EditorApplication.update -= TickRemaining;
        EditorApplication.update += TickRemaining;
    }

    private static void TickRemaining()
    {
        if (!EditorApplication.isPlaying || Time.realtimeSinceStartup < remainingNext) return;

        switch (remainingStep)
        {
            case 0:
                Fill("InputUsername", PlayerA);
                Fill("InputPassword", Password);
                Click("ButtonLogin");
                remainingNext = Time.realtimeSinceStartup + 3f;
                remainingStep = 1;
                break;
            case 1:
                SelectLastCharacter();
                Click("ButtonLevelUp");
                remainingNext = Time.realtimeSinceStartup + 2f;
                remainingStep = 2;
                break;
            case 2:
                Click("ButtonLevelUp");
                remainingNext = Time.realtimeSinceStartup + 2f;
                remainingStep = 3;
                break;
            case 3:
                Shot("TC-C09");
                ApiClient api = GameObject.Find("Api").GetComponent<ApiClient>();
                playerToken = GetToken(api);
                string adminBody = ApiClient.ToJson(new LoginRequest { username = "admin", password = "Admin@123" });
                api.Send("POST", "/api/auth/login", adminBody, (status, text) =>
                {
                    if (status == 200)
                    {
                        LoginResponse result = JsonUtility.FromJson<LoginResponse>(text);
                        adminToken = result.token;
                        api.SetToken(adminToken);
                        api.Send("DELETE", "/api/admin/characters/" + selectedId, null, (deleteStatus, deleteText) =>
                        {
                            api.SetToken(playerToken);
                        });
                    }
                });
                remainingNext = Time.realtimeSinceStartup + 3f;
                remainingStep = 4;
                break;
            case 4:
                Click("ButtonLevelUp");
                remainingNext = Time.realtimeSinceStartup + 2f;
                remainingStep = 5;
                break;
            case 5:
                Shot("TC-C10");
                EditorApplication.update -= TickRemaining;
                Debug.Log("TC-C 09-10 finished");
                EditorApplication.Exit(0);
                break;
        }
    }

    private static void SelectLastCharacter()
    {
        GameUI ui = GameObject.Find("Canvas").GetComponent<GameUI>();
        FieldInfo field = typeof(GameUI).GetField("characters", BindingFlags.NonPublic | BindingFlags.Instance);
        IList list = (IList)field.GetValue(ui);
        TMP_Dropdown dropdown = GameObject.Find("DropdownCharacters").GetComponent<TMP_Dropdown>();
        if (list.Count > 0)
        {
            dropdown.value = list.Count - 1;
            selectedId = ((CharacterDto)list[list.Count - 1]).id;
        }
    }

    private static string GetToken(ApiClient api)
    {
        MethodInfo getter = typeof(ApiClient).GetProperty("Token", BindingFlags.Public | BindingFlags.Instance)?.GetGetMethod();
        return getter != null ? (string)getter.Invoke(api, null) : "";
    }

    [MenuItem("Tools/Game Client/Run TC-C")]
    public static void Run()
    {
        EditorSceneManager.OpenScene(ScenePath);
        step = 0;
        next = Time.realtimeSinceStartup + 2f;
        EditorApplication.isPlaying = true;
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
    }

    private static void Tick()
    {
        if (!EditorApplication.isPlaying || Time.realtimeSinceStartup < next) return;

        switch (step)
        {
            case 0:
                Fill("InputUsername", PlayerA);
                Fill("InputPassword", "sai123456");
                Click("ButtonLogin");
                next = Time.realtimeSinceStartup + 2f;
                step = 1;
                break;
            case 1:
                Shot("TC-C01");
                SetBaseUrl("http://localhost:5999");
                Fill("InputPassword", Password);
                Click("ButtonLogin");
                next = Time.realtimeSinceStartup + 3f;
                step = 2;
                break;
            case 2:
                Shot("TC-C02");
                SetBaseUrl("http://localhost:5080");
                Fill("InputUsername", PlayerA);
                Fill("InputPassword", Password);
                Click("ButtonLogin");
                next = Time.realtimeSinceStartup + 3f;
                step = 3;
                break;
            case 3:
                Shot("TC-C03");
                var dropdown = GameObject.Find("DropdownClass").GetComponent<TMP_Dropdown>();
                dropdown.Show();
                next = Time.realtimeSinceStartup + 1f;
                step = 4;
                break;
            case 4:
                Shot("TC-C04");
                GameObject.Find("DropdownClass").GetComponent<TMP_Dropdown>().Hide();
                Fill("InputCharacterName", "A");
                Click("ButtonCreate");
                next = Time.realtimeSinceStartup + 1f;
                step = 5;
                break;
            case 5:
                Shot("TC-C05");
                Fill("InputCharacterName", "Arthur");
                GameObject.Find("DropdownClass").GetComponent<TMP_Dropdown>().value = 0;
                Click("ButtonCreate");
                next = Time.realtimeSinceStartup + 2f;
                step = 6;
                break;
            case 6:
                Shot("TC-C06");
                Click("ButtonLevelUp");
                next = Time.realtimeSinceStartup + 1.5f;
                step = 7;
                break;
            case 7:
                Click("ButtonLevelUp");
                next = Time.realtimeSinceStartup + 1.5f;
                step = 8;
                break;
            case 8:
                Click("ButtonLevelUp");
                next = Time.realtimeSinceStartup + 1.5f;
                step = 9;
                break;
            case 9:
                Click("ButtonLevelUp");
                next = Time.realtimeSinceStartup + 1.5f;
                step = 10;
                break;
            case 10:
                Shot("TC-C07");
                Click("ButtonLogout");
                next = Time.realtimeSinceStartup + 1f;
                step = 11;
                break;
            case 11:
                Fill("InputUsername", PlayerB);
                Fill("InputPassword", Password);
                Click("ButtonLogin");
                next = Time.realtimeSinceStartup + 3f;
                step = 12;
                break;
            case 12:
                Shot("TC-C11");
                EditorApplication.update -= Tick;
                Debug.Log("TC-C screenshot script finished");
                EditorApplication.Exit(0);
                break;
        }
    }

    private static void Fill(string objectName, string value)
    {
        GameObject.Find(objectName).GetComponent<TMP_InputField>().text = value;
    }

    private static void Click(string objectName)
    {
        GameObject.Find(objectName).GetComponent<Button>().onClick.Invoke();
    }

    private static void SetBaseUrl(string url)
    {
        ApiClient api = GameObject.Find("Api").GetComponent<ApiClient>();
        FieldInfo field = typeof(ApiClient).GetField("baseUrl", BindingFlags.NonPublic | BindingFlags.Instance);
        field?.SetValue(api, url);
    }

    private static void Shot(string name)
    {
        string path = Output + "\\" + name + ".png";
        Directory.CreateDirectory(Output);

        Canvas canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
        RenderMode previousMode = canvas.renderMode;
        Camera previousCamera = canvas.worldCamera;

        GameObject cameraObject = new GameObject("ScreenshotCamera");
        Camera camera = cameraObject.AddComponent<Camera>();
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.043f, 0.051f, 0.090f);
        camera.orthographic = true;
        camera.cullingMask = ~0;

        canvas.renderMode = RenderMode.ScreenSpaceCamera;
        canvas.worldCamera = camera;
        canvas.planeDistance = 10f;

        RenderTexture rt = RenderTexture.GetTemporary(1920, 1080, 24);
        camera.targetTexture = rt;
        camera.Render();

        RenderTexture previous = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D texture = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        texture.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
        texture.Apply();
        RenderTexture.active = previous;
        camera.targetTexture = null;
        RenderTexture.ReleaseTemporary(rt);
        UnityEngine.Object.DestroyImmediate(cameraObject);

        canvas.renderMode = previousMode;
        canvas.worldCamera = previousCamera;

        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        Debug.Log("Captured " + path);
    }
}
