

public class StatueInfo
{
    public int id;
    public string name;
    public int health;
    public int maxHealth;
    
    public StatueInfo Clone()
    {
        var statueInfo = new StatueInfo();
        statueInfo.id = id;
        statueInfo.name = name;
        statueInfo.health = health;
        statueInfo.maxHealth = maxHealth;
        return statueInfo;
    }
}
