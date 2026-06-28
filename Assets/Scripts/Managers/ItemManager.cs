using System.Threading.Tasks;
using UnityEngine;

public class ItemManager
{
    private readonly ItemService _itemService;

    public ItemManager(ItemService itemService)
    {
        _itemService = itemService;
    }

    public async Task<bool> GenerateRandomItem(int characterId)
    {
        var response = await _itemService.GenerateRandomItem(characterId);

        if (response == null)
            return false;

        Debug.Log($"{response.Id} has been generated!");

        return true;
    }
}