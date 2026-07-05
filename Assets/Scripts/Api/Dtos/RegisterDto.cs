[System.Serializable]
public class RegisterRequest
{
    public string Username;
    public string Email;
    public string Password;
}

[System.Serializable]
public class RegisterResponse
{
    public int Id;
    public string Username;
    public string Email;
}