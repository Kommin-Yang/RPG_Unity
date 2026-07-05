using System.Threading.Tasks;
using UnityEngine;

public class CharacterManager
{
    private readonly CharacterService _characterService;

    public CharacterManager(CharacterService characterService)
    {
        _characterService = characterService;
    }

    public async Task<bool> CreateCharacter(string name)
    {
        var response = await _characterService.CreateCharacter(name);

        if (response == null)
            return false;

        Debug.Log($"Character {response.Name} created!");

        return true;
    }

    public async Task<bool> SelectCharacter(int id)
    {
        var response = await _characterService.SelectCharacter(id);

        if (response == null)
            return false;

        ApiManager.Instance.Api.Token = response.Token;

        PlayerPrefs.SetString("Jwt", response.Token);

        await ApiManager.Instance.NetworkManager.ConnectToGameHub(id);

        return true;
    }

    public async Task<bool> GetAllCharacters()
    {
        var response = await _characterService.GetAllCharacters();

        if (response == null)
            return false;

        // Init the UI with the data recieved from the API

        return true;
    }

    public async Task<bool> AddXP(int xpAmount)
    {
        var response = await _characterService.AddXP(xpAmount);

        if (response == null)
            return false;

        Debug.Log($"Character gains {response.XPAmount} XP!");

        return true;
    }

    public async Task<string> Attack(int id)
    {
        var response = await _characterService.Attack(id);

        if (response == null)
            return null;

        return response;
    }
}