/*using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class ApiLogin : MonoBehaviour
{
    private const string ApiUrl = "https://localhost:7179/api/characters/account/login";
    private const string ApiUrl2 = "https://localhost:7179/api/characters/profile";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Login("LeK@gmail.com", "0000"));
    }

    void Awake()
    {
        AuthManager.Token = PlayerPrefs.GetString("Jwt", "");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IEnumerator Login(string email, string password)
    {
        LoginRequest loginData = new LoginRequest
        {
            email = email,
            password = password
        };

        string json = JsonUtility.ToJson(loginData);

        UnityWebRequest request = new UnityWebRequest(ApiUrl, "POST");

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);

        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);
            yield break;
        }

        LoginResponse response = JsonUtility.FromJson<LoginResponse>(request.downloadHandler.text);

        AuthManager.Token = response.token;

        PlayerPrefs.SetString(
            "Jwt",
            response.token);

        PlayerPrefs.Save();

        Debug.Log("Connected!");

        StartCoroutine(GetProfile());
    }

    IEnumerator GetProfile()
    {
        UnityWebRequest request = UnityWebRequest.Get(ApiUrl2);

        request.SetRequestHeader(
            "Authorization",
            $"Bearer {AuthManager.Token}");

        yield return request.SendWebRequest();

        Debug.Log(request.downloadHandler.text);
    }
}*/