# Bằng chứng chấm ASM 2 – Unity

Project: `D:\Unity\BE_ASM_2`. Unity `6000.3.24f1`. Output dán nguyên văn.

## 1. Cài đặt project: HTTP, TMP, font tiếng Việt, Input System (1,0)

`ProjectSettings/ProjectSettings.asset`:

```
688: activeInputHandler: 1        # chỉ dùng Input System (New)
700: insecureHttpOption: 2        # Allow downloads over HTTP = Always allowed
```

`Packages/manifest.json`:

```
"com.unity.inputsystem": "1.20.0",
"com.unity.ugui": "2.0.0",
```

TMP + font tiếng Việt:

```
Assets\Fonts\BeVietnamPro SDF.asset
Assets\Fonts\BeVietnamPro-Regular.ttf
Assets\Fonts\BeVietnamPro-Bold.ttf
Assets\TextMesh Pro\Resources\TMP Settings.asset
```

`ProjectSettings/ProjectVersion.txt`:

```
m_EditorVersion: 6000.3.24f1
m_EditorVersionWithRevision: 6000.3.24f1 (4e7b9b5b6244)
```

## 2. Một scene, hai panel, Canvas Scaler đúng (1,5)

```
Assets\Scenes\Main.unity          (scene duy nhất)
ProjectSettings/EditorBuildSettings.asset:
- enabled: 1
path: Assets/Scenes/Main.unity
```

Tên đối tượng trong scene:

```
1299: m_Name: PanelGame
2787: m_Name: PanelLogin
3002: m_Name: Canvas
3390: m_Name: EventSystem
```

Canvas Scaler:

```
3065: m_UiScaleMode: 1
3068: m_ReferenceResolution: {x: 1920, y: 1080}
3069: m_ScreenMatchMode: 0
3070: m_MatchWidthOrHeight: 0.5
```

EventSystem dùng module của Input System, không dùng module cũ:

```
3407: m_EditorClassIdentifier: Unity.InputSystem::UnityEngine.InputSystem.UI.InputSystemUIInputModule
```

## 3. Models + ApiClient (2,0)

`Assets/Scripts/Models.cs` — mọi field JSON là field public đúng tên:

```
4:  public class LoginRequest      { public string username; public string password; }
11: public class LoginResponse     { public string token; public string username; public string role; }
19: public class AccountDto        { id, username, role, accountCode, balance }
29: public class ClassDto          { id, name, baseHp, baseAttack, baseDefense, hpPerLevel, attackPerLevel, defensePerLevel }
42: public class CharacterDto      { id, name, classId, className, level, hp, attack, defense, accountId }
56: public class CreateCharacterRequest { public string name; public int classId; }
63: public class ErrorDto          { public string message; }
69: public class ClassList         { public ClassDto[] items; }
75: public class CharacterList     { public CharacterDto[] items; }
```

`Assets/Scripts/ApiClient.cs`:

```
23: public void Send(string method, string path, string body, Action<int, string> callback)
31: using (UnityWebRequest request = CreateRequest(method, url, body))
36: request.SetRequestHeader("Authorization", "Bearer " + Token);
44: if (request.result == UnityWebRequest.Result.ConnectionError)
50: if (request.result == UnityWebRequest.Result.Success)
91: ErrorDto error = JsonUtility.FromJson<ErrorDto>(text);
111: public static string WrapItems(string json)
118: return JsonUtility.ToJson(value);
```

`UnityWebRequest` chỉ xuất hiện trong `ApiClient.cs`:

```
PS> Select-String -Path 'Assets\Scripts\*.cs' -Pattern 'UnityWebRequest' | % Filename | Sort-Object -Unique
ApiClient.cs
```

Ba loại kết quả: thành công (2xx), lỗi máy chủ có JSON `message`, lỗi kết nối/mạng.

## 4. Đăng nhập, lời chào, số dư, lớp, nhân vật (1,5)

`Assets/Scripts/GameUI.cs`:

```
51: buttonLogin.interactable = false;     // khóa nút khi đang gửi
56: buttonLogin.interactable = true;
60: api.SetToken(result.token);
69: if (status == 401)
88: textWelcome.text = "Xin chào " + me.username + " - Số dư: " + me.balance + " Xu";
97: if (status == 401) { HandleExpired(); return; }    // tải lớp
114: if (status == 401) { HandleExpired(); return; }   // tải nhân vật
124: buttonLevelUp.interactable = characters[0].level < 100;
```

## 5. Tạo nhân vật (1,5)

```
174: string body = ApiClient.ToJson(new CreateCharacterRequest { name = name, classId = classId });
175: buttonCreate.interactable = false;
178: buttonCreate.interactable = true;
179: if (status == 401) { HandleExpired(); return; }
187: buttonLevelUp.interactable = created.level < 100;
```

Kiểm tra tên rỗng và cập nhật lại Dropdown lớp sau khi tải `/api/classes`.

## 6. Thăng cấp: 409 / 404 / 401, khóa nút (1,5)

```
193: private void OnLevelUp()
199: buttonLevelUp.interactable = false;
202: if (status == 401) { HandleExpired(); return; }
211: buttonLevelUp.interactable = updated.level < 100;
214: if (status == 409)          // đã đạt cấp tối đa
221: if (status == 404) LoadCharacters();     // nhân vật không còn
```

Chỉ số sau thăng cấp lấy từ response API, không tự cộng ở client.

## 7. Biên dịch project

```
PS> Unity.exe -batchmode -quit -projectPath D:\Unity\BE_ASM_2 -logFile <log>
exit=0
Select-String -Path <log> -Pattern 'error CS|Compilation failed|Scripts have compiler errors'
(không có dòng nào)

log tail:
Batchmode quit successfully invoked - shutting down!
Exiting batchmode successfully now!
Exiting without the bug reporter. Application will terminate with return code 0
```

## 8. Ảnh TC-C01 … TC-C11

```
TC-C01.png … TC-C11.png   (11 ảnh, nằm ở thư mục gốc bản nộp)
```

Video demo: không làm, theo xác nhận của người nộp. Dòng điểm
"Video demo + đủ ảnh TC-C01 … TC-C11" chỉ còn phần ảnh.

## Lệnh tái lập

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.3.24f1\Editor\Unity.exe" `
  -projectPath "D:\Unity\BE_ASM_2"
# Bấm Play trong scene Main, backend chạy ở http://localhost:5080
```
