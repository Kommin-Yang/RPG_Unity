using System.Collections.Generic;
using UnityEngine;

public class MonsterManager
{
    private readonly GameObject _monsterPrefab;

    public readonly Dictionary<string, Monster> _activeMonsters = new();

    public MonsterManager(GameObject monsterPrefab)
    {
        _monsterPrefab = monsterPrefab;
    }

    public void SpawnMonsterInWorld(MonsterDto dto)
    {
        Vector3 spawnPosition = Vector3.zero;

        GameObject monsterGo = Object.Instantiate(_monsterPrefab, spawnPosition, Quaternion.identity);

        Monster monsterScript = monsterGo.GetComponent<Monster>();

        monsterScript.Initialize(dto);

        _activeMonsters.Add(dto.runtimeId, monsterScript);
    }
}