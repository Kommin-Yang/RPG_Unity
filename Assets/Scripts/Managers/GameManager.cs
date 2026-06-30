using UnityEngine;

public class GameManager : MonoBehaviour
{
    private void Awake()
    {
        Application.quitting += OnApplicationQuitting;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private async void Start()
    {
        Debug.Log("Game Start!");

        var response = await ApiManager.Instance.AuthManager.Login(
            "string",
            "string");

        if (response == false)
        {
            Debug.LogError("Connexion failed!");
            return;
        }

        StartGame();
    }

    private async void OnApplicationQuitting()
    {
        await ApiManager.Instance.NetworkManager.DisconnectAsync();
    }

/*    public async void OnClickReturnToMenu()
    {
        await ApiManager.Instance.NetworkManager.DisconnectAsync();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MenuSceneToLoad");
    }
*/
    private async void StartGame()
    {
        Debug.Log("Game loading...");
        /* Create a character!
        var responseCreateCharacter = await ApiManager.Instance.
            CharacterManager.CreateCharacter("RBD");
    
        if (responseCreateCharacter == false)
        {
            Debug.LogError("Character not created!");
            return;
        }*/

        var responseSelectCharacter = await ApiManager.Instance.
            CharacterManager.SelectCharacter(13);

        if (responseSelectCharacter == false)
        {
            Debug.LogError("Character not selected!");
            return;
        }
        /*
                var xpGain = await ApiManager.Instance.
                    CharacterManager.AddXP(1200);

                if (xpGain == false)
                {
                    Debug.LogError("WRONG!");
                    return;
                }
        */
        /*
                var responseItemGenerated = await ApiManager.Instance.
                    ItemManager.GenerateRandomItem(13);

                if (responseItemGenerated == false)
                {
                    Debug.LogError("Item not created!");
                    return;
                }
        */

/*        var responseAttack = await ApiManager.Instance.
            CharacterManager.Attack(12);

        Debug.Log(responseAttack);
*/
        Debug.Log("ALL DONE");

        // ...
    }
}
