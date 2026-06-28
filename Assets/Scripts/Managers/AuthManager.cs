using System.Threading.Tasks;
using UnityEngine;

public class AuthManager
{
    private readonly AuthService _authService;

    public bool IsLogged { get; private set; }

    //public Account CurrentAccount { get; private set; }

    public AuthManager(AuthService authService)
    {
        _authService = authService;
    }

    public async Task<bool> Login(string email, string password)
    {
        var response = await _authService.Login(email, password);

        if (response == null)
            return false;

        ApiManager.Instance.Api.Token = response.Token;

        IsLogged = true;

        PlayerPrefs.SetString("Jwt", response.Token);

        Debug.Log(response.Token); // TEST et a enlever apres !
        Debug.Log("Connected!");

        return true;
    }

    public void Logout()
    {
        ApiManager.Instance.Api.Token = null;
        IsLogged = false;

        PlayerPrefs.DeleteKey("Jwt");
    }

    public async Task<bool> RegisterAccount(string username, string email, string password)
    {
        var response = await _authService.Register(
            username,
            email,
            password);

        if (response == null)
            return false;

        Debug.Log($"Account created: {response.Username}");
        return true;
    }
}