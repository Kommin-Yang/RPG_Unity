using UnityEngine;
using UnityEngine.Networking;
using System.Text;
using System.Threading.Tasks;

public class ApiClient
{
    private readonly string _baseUrl;

    public string Token { get; set; }

    public ApiClient(string baseUrl)
    {
        _baseUrl = baseUrl;
    }

    public async Task<string> Post(string endpoint, string json)
    {
        var request = new UnityWebRequest(
            $"{_baseUrl}{endpoint}",
            "POST");

        request.uploadHandler =
            new UploadHandlerRaw(Encoding.UTF8.GetBytes(json));

        request.downloadHandler =
            new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json");

        if (!string.IsNullOrEmpty(Token))
        {
            request.SetRequestHeader(
                "Authorization",
                $"Bearer {Token}");
        }

        await request.SendWebRequest();

        return request.downloadHandler.text;
    }

    public async Task<string> Get(string endpoint)
    {
        var request = new UnityWebRequest(
            $"{_baseUrl}{endpoint}",
            "GET");

        request.downloadHandler = new DownloadHandlerBuffer();

        if (!string.IsNullOrEmpty(Token))
        {
            request.SetRequestHeader(
                "Authorization",
                $"Bearer {Token}");
        }

        await request.SendWebRequest();

        return request.downloadHandler.text;
    }
}
