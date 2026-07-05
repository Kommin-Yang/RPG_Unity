using System.Collections.Generic;

[System.Serializable]
public class MonsterDto
{
    public string runtimeId { get; set; }
    public int templateId { get; set; }
    public string name { get; set; }
    public int level { get; set; }
    public int xpReward { get; set; }
    public int goldReward { get; set; }
    public int currentHealth { get; set; }
    public int maxHealth { get; set; }
    public List<MonsterStatsDto> baseStats { get; set; }
}

[System.Serializable]
public class MonsterStatsDto
{
    public int statType { get; set; }
    public int value { get; set; }
}