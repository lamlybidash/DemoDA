
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MonsterSpawnEntry
{
    [SerializeField] private MonsterController monsterPrefab;

    [Min(1)]
    [SerializeField] private int weight = 1;

    public MonsterController MonsterPrefab => monsterPrefab;
    public int Weight => Mathf.Max(1, weight);
}

[CreateAssetMenu(fileName = "NewMonsterWaveConfig", menuName = "Game/Monsters/Monster Wave Config")]
public class MonsterWaveConfig : ScriptableObject
{
    [Header("Normal Monsters")]
    [Min(0)]
    [SerializeField] private int normalMonsterCount = 10;

    [SerializeField]
    private List<MonsterSpawnEntry> normalMonsters = new List<MonsterSpawnEntry>();

    [Header("Boss")]
    [SerializeField] private MonsterController bossPrefab;

    public int NormalMonsterCount => normalMonsterCount;

    public MonsterController BossPrefab => bossPrefab;

    public MonsterController GetRandomNormalMonster()
    {
        int totalWeight = 0;

        foreach (MonsterSpawnEntry entry in normalMonsters)
        {
            if (entry != null && entry.MonsterPrefab != null)
                totalWeight += entry.Weight;
        }

        if (totalWeight <= 0)
            return null;

        int randomValue = UnityEngine.Random.Range(0, totalWeight);

        foreach (MonsterSpawnEntry entry in normalMonsters)
        {
            if (entry == null || entry.MonsterPrefab == null)
                continue;

            randomValue -= entry.Weight;

            if (randomValue < 0)
                return entry.MonsterPrefab;
        }

        return null;
    }

    private void OnValidate()
    {
        normalMonsterCount = Mathf.Max(0, normalMonsterCount);
    }
}
