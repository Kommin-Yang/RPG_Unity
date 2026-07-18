using UnityEngine;

public class ApiManager : MonoBehaviour
{
    public static ApiManager Instance;

    public ApiClient Api { get; private set; }

    public NetworkManager NetworkManager { get; private set; }

    private AuthService AuthService { get; set; }
    public AuthManager AuthManager { get; private set; }

    private ItemService ItemService { get; set; }
    public ItemManager ItemManager { get; private set; }

    private CharacterService CharacterService { get; set; }
    public CharacterManager CharacterManager { get; private set; }

    public MonsterManager MonsterManager { get; private set; }
    [SerializeField] private GameObject MonsterPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitManager();
    }

    private void InitManager()
    {
        Api = new ApiClient("https://localhost:7179/api/");

        NetworkManager = new();

        AuthService = new AuthService(Api);
        AuthManager = new AuthManager(AuthService);

        ItemService = new ItemService(Api);
        ItemManager = new ItemManager(ItemService);

        CharacterService = new CharacterService(Api);
        CharacterManager = new CharacterManager(CharacterService);

        MonsterManager = new MonsterManager(MonsterPrefab);
    }
}