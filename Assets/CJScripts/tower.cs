using UnityEngine;

public abstract class Tower
{
    // --------- BASIC DATA ---------
    public int Level { get; protected set; } = 1;
    public int MaxLevel { get; protected set; } = 3;

    // Arrays must be set by child classes
    protected int[] upgradePrices;
    protected int[] sellPrices;

    // Actual stats
    public int Range { get; protected set; }
    public int Damage { get; protected set; }
    public int Rate { get; protected set; }


    // --------- UPGRADE LOGIC ---------
    public bool Upgrade()
    {
        if (Level >= MaxLevel) return false;

        Level++;
        //SetStatsForLevel(Level);
        return true;
    }

    // --------- REQUIRED BY CHILD ---------
    //protected abstract void SetStatsForLevel(int level);


    // --------- INFO TEXT ---------
    public string ReturnInfoText()
    {
        return $"Damage: {Damage}\nRange: {Range}\nRate: {Rate}";
    }

    public string ReturnStageText()
    {
        return $"{GetType().Name}: lvl {Level}";
    }

    public string ReturnUpgradeText()
    {
        return Level >= MaxLevel ?
            "Upgrade:\nMAX" :
            $"Upgrade:\n{GetUpgradePrice()} Scales";
    }

    public string ReturnSellText()
    {
        return $"Sell:\n{GetSellPrice()} Scales";
    }


    public int GetUpgradePrice()
    {
        if (Level >= MaxLevel)
            return 0;

        return upgradePrices[Level - 1];
    }

    public int GetSellPrice()
    {
        return sellPrices[Level - 1];
    }
}

