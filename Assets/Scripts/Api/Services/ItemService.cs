using Newtonsoft.Json;
using System.Threading.Tasks;

public class ItemService
{
    private readonly ApiClient _api;

    public ItemService(ApiClient api)
    {
        _api = api;
    }

    public async Task<GenerateItemResponse> GenerateRandomItem(int characterId)
    {
        var request = new GenerateItemRequest
        {
            CharacterId = characterId
        };

        string json = JsonConvert.SerializeObject(request);

        string result = await _api.Post("items/generateRandomItem", json);

        return JsonConvert.DeserializeObject<GenerateItemResponse>(result);
    }
}