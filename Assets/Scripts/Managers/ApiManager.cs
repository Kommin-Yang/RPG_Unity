using UnityEngine;

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance;

    public ApiClient Api { get; private set; }

    private AuthService AuthService { get; set; }
    public AuthManager AuthManager { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        Api = new ApiClient("https://localhost:7179/api/");

        AuthService = new AuthService(Api);
        AuthManager = new AuthManager(AuthService);
    }
}