[System.Serializable]
public class PlayerData
{
    public float maxHealth, strength, defense, speed, maxXP, gainXPMulti;

    public int upStatsPoints;

    public int level;
    public int xp;
    public float health;
    public int statsPoints;

    public string pseudo;
}

[System.Serializable]
public class LevelData
{
    public int stageLevel;
}

[System.Serializable]
public class SoundData
{
    public bool isMuted;
}

[System.Serializable]
public class BackgroundColorData
{
    public float s;
    public float v;
    public float hueSliderValue;
}