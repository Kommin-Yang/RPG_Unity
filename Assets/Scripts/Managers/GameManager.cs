using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private async void Start()
    {
        Debug.Log("Démarrage du jeu !");

        var response = await ApiManager.Instance.AuthManager.Login(
            "string",
            "string");

        if (response == false)
        {
            Debug.LogError("Connexion échouée");
            return;
        }

        StartGame();
    }

    private void StartGame()
    {
        Debug.Log("Chargement du jeu...");

        // plus tard :
        // SceneManager.LoadScene("Game");
    }
}
