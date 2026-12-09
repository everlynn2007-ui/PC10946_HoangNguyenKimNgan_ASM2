using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private GameObject panelLogin;
    [SerializeField] private GameObject panelGame;
    [SerializeField] private TMP_InputField inputUsername;
    [SerializeField] private TMP_InputField inputPassword;
    [SerializeField] private TMP_InputField inputCharacterName;
    [SerializeField] private TMP_Dropdown dropdownClass;
    [SerializeField] private TMP_Dropdown dropdownCharacters;
    [SerializeField] private Button buttonLogin;
    [SerializeField] private Button buttonCreate;
    [SerializeField] private Button buttonLevelUp;
    [SerializeField] private Button buttonLogout;
    [SerializeField] private TextMeshProUGUI textLoginStatus;
    [SerializeField] private TextMeshProUGUI textWelcome;
    [SerializeField] private TextMeshProUGUI textStats;
    [SerializeField] private TextMeshProUGUI textGameStatus;
    [SerializeField] private ApiClient api;

    private readonly List<ClassDto> classes = new List<ClassDto>();
    private readonly List<CharacterDto> characters = new List<CharacterDto>();

    private void Start()
    {
        panelLogin.SetActive(true);
        panelGame.SetActive(false);
        buttonLogin.onClick.AddListener(OnLogin);
        buttonCreate.onClick.AddListener(OnCreate);
        buttonLevelUp.onClick.AddListener(OnLevelUp);
        buttonLogout.onClick.AddListener(OnLogout);
        dropdownCharacters.onValueChanged.AddListener(OnCharacterSelected);
        textLoginStatus.text = "";
        textGameStatus.text = "";
    }

    private void OnLogin()
    {
        string username = inputUsername.text.Trim();
        string password = inputPassword.text;
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            textLoginStatus.text = "Nhập tên đăng nhập và mật khẩu";
            return;
        }

        buttonLogin.interactable = false;
        textLoginStatus.text = "Đang đăng nhập…";
        string body = ApiClient.ToJson(new LoginRequest { username = username, password = password });
        api.Send("POST", "/api/auth/login", body, (status, text) =>
        {
            buttonLogin.interactable = true;
            if (status == 200)
            {
                LoginResponse result = JsonUtility.FromJson<LoginResponse>(text);
                api.SetToken(result.token);
                inputPassword.text = "";
                panelLogin.SetActive(false);
                panelGame.SetActive(true);
                textWelcome.text = "Xin chào " + result.username;
                LoadData();
                return;
            }

            if (status == 401)
            {
                textLoginStatus.text = "Sai tên đăng nhập hoặc mật khẩu";
            }
            else
            {
                textLoginStatus.text = text;
            }
        });
    }

    private void LoadData()
    {
        textGameStatus.text = "";
        api.Send("GET", "/api/accounts/me", null, (status, text) =>
        {
            if (status == 401) { HandleExpired(); return; }
            if (status != 200) { textGameStatus.text = text; return; }
            AccountDto me = JsonUtility.FromJson<AccountDto>(text);
            textWelcome.text = "Xin chào " + me.username + " · Số dư: " + me.balance + " Xu";
            LoadClasses();
        });
    }

    private void LoadClasses()
    {
        api.Send("GET", "/api/classes", null, (status, text) =>
        {
            if (status == 401) { HandleExpired(); return; }
            if (status != 200) { textGameStatus.text = text; return; }
            ClassList list = JsonUtility.FromJson<ClassList>(ApiClient.WrapItems(text));
            classes.Clear();
            if (list.items != null) classes.AddRange(list.items);
            dropdownClass.ClearOptions();
            var options = new List<string>();
            foreach (ClassDto item in classes) options.Add(item.name);
            dropdownClass.AddOptions(options);
            LoadCharacters();
        });
    }

    private void LoadCharacters()
    {
        api.Send("GET", "/api/characters", null, (status, text) =>
        {
            if (status == 401) { HandleExpired(); return; }
            if (status != 200) { textGameStatus.text = text; return; }
            CharacterList list = JsonUtility.FromJson<CharacterList>(ApiClient.WrapItems(text));
            characters.Clear();
            if (list.items != null) characters.AddRange(list.items);
            RebuildCharacterDropdown();
            if (characters.Count > 0)
            {
                dropdownCharacters.SetValueWithoutNotify(0);
                ShowStats(characters[0]);
                buttonLevelUp.interactable = characters[0].level < 100;
            }
            else
            {
                textStats.text = "Chưa có nhân vật – hãy tạo ở khung bên trái";
                buttonLevelUp.interactable = false;
            }
        });
    }

    private void RebuildCharacterDropdown()
    {
        dropdownCharacters.ClearOptions();
        var options = new List<TMP_Dropdown.OptionData>();
        foreach (CharacterDto item in characters)
        {
            options.Add(new TMP_Dropdown.OptionData(
                item.name + " – " + item.className + " (Lv " + item.level + ")"));
        }
        dropdownCharacters.AddOptions(options);
    }

    private void OnCharacterSelected(int index)
    {
        if (index < 0 || index >= characters.Count) return;
        ShowStats(characters[index]);
        buttonLevelUp.interactable = characters[index].level < 100;
    }

    private void ShowStats(CharacterDto item)
    {
        textStats.text = "Cấp " + item.level + "\nHP " + item.hp +
            "\nCông " + item.attack + "\nThủ " + item.defense;
    }

    private void OnCreate()
    {
        string name = inputCharacterName.text.Trim();
        if (name.Length < 2 || name.Length > 50)
        {
            textGameStatus.text = "Tên nhân vật phải từ 2 đến 50 ký tự";
            return;
        }
        if (classes.Count == 0)
        {
            textGameStatus.text = "Chưa tải được lớp nhân vật";
            return;
        }

        int classId = classes[dropdownClass.value].id;
        string body = ApiClient.ToJson(new CreateCharacterRequest { name = name, classId = classId });
        buttonCreate.interactable = false;
        api.Send("POST", "/api/characters", body, (status, text) =>
        {
            buttonCreate.interactable = true;
            if (status == 401) { HandleExpired(); return; }
            if (status != 201) { textGameStatus.text = text; return; }

            CharacterDto created = JsonUtility.FromJson<CharacterDto>(text);
            characters.Add(created);
            RebuildCharacterDropdown();
            dropdownCharacters.SetValueWithoutNotify(characters.Count - 1);
            ShowStats(created);
            buttonLevelUp.interactable = created.level < 100;
            inputCharacterName.text = "";
            textGameStatus.text = "Đã tạo " + created.name + " (" + created.className + ")";
        });
    }

    private void OnLevelUp()
    {
        int index = dropdownCharacters.value;
        if (index < 0 || index >= characters.Count) return;
        CharacterDto selected = characters[index];

        buttonLevelUp.interactable = false;
        api.Send("POST", "/api/characters/" + selected.id + "/level-up", "{}", (status, text) =>
        {
            if (status == 401) { HandleExpired(); return; }
            if (status == 200)
            {
                CharacterDto updated = JsonUtility.FromJson<CharacterDto>(text);
                characters[index] = updated;
                RebuildCharacterDropdown();
                dropdownCharacters.SetValueWithoutNotify(index);
                ShowStats(updated);
                textGameStatus.text = "Lên cấp " + updated.level + " thành công";
                buttonLevelUp.interactable = updated.level < 100;
                return;
            }
            if (status == 409)
            {
                textGameStatus.text = "Nhân vật đã đạt cấp tối đa (100)";
                buttonLevelUp.interactable = false;
                return;
            }
            textGameStatus.text = text;
            if (status == 404) LoadCharacters();
            else buttonLevelUp.interactable = selected.level < 100;
        });
    }

    private void OnLogout()
    {
        api.ClearToken();
        classes.Clear();
        characters.Clear();
        dropdownClass.ClearOptions();
        dropdownCharacters.ClearOptions();
        inputPassword.text = "";
        inputCharacterName.text = "";
        textStats.text = "";
        textGameStatus.text = "";
        panelGame.SetActive(false);
        panelLogin.SetActive(true);
    }

    private void HandleExpired()
    {
        OnLogout();
        textLoginStatus.text = "Phiên đăng nhập hết hạn, hãy đăng nhập lại.";
    }
}
