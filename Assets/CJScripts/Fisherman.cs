public class Fisherman : ITowerData
{
    public int Level { get; private set; } = 1;
    public int Damage { get; private set; } = 1;
    public int Range { get; private set; } = 1;

    public bool Upgrade()
    {
        if (Level >= 3) return false;
        Level++;
        switch (Level)
        {
            case 2: Range = 2; break;
            case 3: Range = 3; break;
        }
        return true;
    }

    public string ReturnInfoText() => $"Damage: {Damage}\nRange: {Range}";
    public string ReturnStageText() => $"Fisherman: Lvl {Level}";
    public string ReturnUpgradeText() => $"Upgrade: {GetUpgradePrice()} Scales";
    public string ReturnSellText() => $"Sell: {GetSellPrice()} Scales";

    private int GetUpgradePrice() => Level == 1 ? 50 : 100;
    private int GetSellPrice() => Level == 1 ? 30 : Level == 2 ? 60 : 120;
}
