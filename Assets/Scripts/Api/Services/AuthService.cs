using Newtonsoft.Json;
using System.Threading.Tasks;

public class AuthService
{
    private readonly ApiClient _api;

    public AuthService(ApiClient api)
    {
        _api = api;
    }

    public async Task<RegisterResponse> Register(string username, string email, string password)
    {
        var request = new RegisterRequest
        {
            Username = username,
            Email = email,
            Password = password
        };

        string json = JsonConvert.SerializeObject(request);

        string result = await _api.Post("accounts/register", json);

        return JsonConvert.DeserializeObject<RegisterResponse>(result);
    }

    public async Task<LoginResponse> Login(string email, string password)
    {
        var request = new LoginRequest
        {
            Email = email,
            Password = password
        };

        string json = JsonConvert.SerializeObject(request);

        string result = await _api.Post("accounts/login", json);

        return JsonConvert.DeserializeObject<LoginResponse>(result);
    }
}