using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiClient : MonoBehaviour
{
    [SerializeField] private string baseUrl = "http://localhost:5080";

    public string Token { get; private set; } = "";

    public void SetToken(string token)
    {
        Token = token ?? "";
    }

    public void ClearToken()
    {
        Token = "";
    }

    public void Send(string method, string path, string body, Action<int, string> callback)
    {
        StartCoroutine(SendCoroutine(method, path, body, callback));
    }

    private IEnumerator SendCoroutine(string method, string path, string body, Action<int, string> callback)
    {
        string url = baseUrl.TrimEnd('/') + path;
        using (UnityWebRequest request = CreateRequest(method, url, body))
        {
            request.timeout = 10;
            if (!string.IsNullOrEmpty(Token))
            {
                request.SetRequestHeader("Authorization", "Bearer " + Token);
            }

            yield return request.SendWebRequest();

            int status = (int)request.responseCode;
            string text = request.downloadHandler != null ? request.downloadHandler.text : "";

            if (request.result == UnityWebRequest.Result.ConnectionError)
            {
                callback(0, "Không kết nối được máy chủ API. Hãy kiểm tra BE đã chạy chưa.");
                yield break;
            }

            if (request.result == UnityWebRequest.Result.Success)
            {
                callback(status, text);
                yield break;
            }

            string message = ExtractMessage(text, status);
            callback(status, message);
        }
    }

    private static UnityWebRequest CreateRequest(string method, string url, string body)
    {
        if (method == "GET")
        {
            return UnityWebRequest.Get(url);
        }

        if (method == "POST")
        {
            return UnityWebRequest.Post(url, body ?? "{}", "application/json");
        }

        UnityWebRequest request = new UnityWebRequest(url, method)
        {
            uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body ?? "{}")),
            downloadHandler = new DownloadHandlerBuffer()
        };
        request.SetRequestHeader("Content-Type", "application/json");
        return request;
    }

    private static string ExtractMessage(string text, int status)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return "Lỗi " + status;
        }

        try
        {
            ErrorDto error = JsonUtility.FromJson<ErrorDto>(text);
            if (error != null && !string.IsNullOrEmpty(error.message))
            {
                return error.message;
            }

            if (text.TrimStart().StartsWith("{"))
            {
                return "Lỗi " + status;
            }
        }
        catch (Exception)
        {
            // auth errors are text/plain; use the raw text below
        }

        string clean = text.Trim().Trim('"');
        return clean.Length > 0 ? clean : "Lỗi " + status;
    }

    public static string WrapItems(string json)
    {
        return "{\"items\":" + (string.IsNullOrWhiteSpace(json) ? "[]" : json) + "}";
    }

    public static string ToJson<T>(T value)
    {
        return JsonUtility.ToJson(value);
    }
}
