using Newtonsoft.Json;
using System.Threading.Tasks;

public class CharacterService
{
    private readonly ApiClient _api;

    public CharacterService(ApiClient api)
    {
        _api = api;
    }

    public async Task<CreateCharacterResponse> CreateCharacter(string name)
    {
        var request = new CreateCharacterRequest
        {
            Name = name
        };

        string json = JsonConvert.SerializeObject(request);

        string result = await _api.Post("characters/createCharacter", json);

        return JsonConvert.DeserializeObject<CreateCharacterResponse>(result);
    }

    public async Task<SelectCharacterResponse> SelectCharacter(int id)
    {
        var request = new SelectCharacterRequest
        {
            CharacterId = id
        };

        string json = JsonConvert.SerializeObject(request);

        string result = await _api.Post("characters/selectCharacter", json);

        return JsonConvert.DeserializeObject<SelectCharacterResponse>(result);
    }

    public async Task<GetAllCharactersDto> GetAllCharacters()
    {
        string result = await _api.Get("characters/getAllCharacters");

        return JsonConvert.DeserializeObject<GetAllCharactersDto>(result);
    }

    public async Task<AddXPResponse> AddXP(int xpAmount)
    {
        var request = new AddXPRequest
        {
            XPAmount = xpAmount
        };

        string json = JsonConvert.SerializeObject(request);

        string result = await _api.Post("characters/addXP", json);

        return JsonConvert.DeserializeObject<AddXPResponse>(result);
    }

    public async Task<string> Attack(int id)
    {
        var request = new AttackRequest
        {
            IdAttacked = id
        };

        string json = JsonConvert.SerializeObject(request);

        string result = await _api.Post("characters/attack", json);

        return result;
    }
}