[System.Serializable]
public class LoginRequest
{
    public string Email;
    public string Password;
}

[System.Serializable]
public class LoginResponse
{
    public string Token;
}