using Microsoft.AspNetCore.SignalR.Client;
using System.Threading.Tasks;
using UnityEditor.MemoryProfiler;
using UnityEngine;

public class NetworkManager
{
    private HubConnection _hubConnection;

    public async Task ConnectToGameHub(int characterId)
    {
        //Setup connection with Api
        _hubConnection = new HubConnectionBuilder()
            .WithUrl("https://localhost:7179/api/gamehub")
            .Build();

        // Listen to the messages recieved by the server ans events
        _hubConnection.On<string>("ConnectedToWorld", (message) =>
        {
            Debug.Log("Message recieved: " + message);
        });

        _hubConnection.On<MonsterDto>("MonsterSpawned", (monsterInfo) =>
        {
            Debug.Log($"Un nouveau monstre vient d'apparaître : {monsterInfo.name} (ID: {monsterInfo.runtimeId})");
            ApiManager.Instance.MonsterManager.SpawnMonsterInWorld(monsterInfo);
        });

        // Start the connection
        try
        {
            await _hubConnection.StartAsync();
            Debug.Log("SignalR connected perfectly!");

            // Call JoinGame
            await _hubConnection.InvokeAsync("JoinGame", characterId);
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error connecting to SignalR: " + ex.Message);
        }
    }

    public async Task DisconnectAsync()
    {
        if (_hubConnection != null)
        {
            Debug.Log("SignalR disconnection asked...");
            await _hubConnection.StopAsync();
            await _hubConnection.DisposeAsync();
            _hubConnection = null;
            Debug.Log("SignalR disconnected properly...");
        }
    }
}