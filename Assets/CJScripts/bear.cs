public class Bear : ITowerData
{
    public int Level { get; private set; } = 1;
    public int Damage { get; private set; } = 5;
    public int Range { get; private set; } = 3;

    public bool Upgrade()
    {
        if (Level >= 3) return false;
        Level++;
        switch (Level)
        {
            case 2: Damage = 8; Range = 4; break;
            case 3: Damage = 12; Range = 6; break;
        }
        return true;
    }

    public string ReturnInfoText() => $"Damage: {Damage}\nRange: {Range}";
    public string ReturnStageText() => $"Bear: Lvl {Level}";
    public string ReturnUpgradeText() => $"Upgrade: {GetUpgradePrice()} Scales";
    public string ReturnSellText() => $"Sell: {GetSellPrice()} Scales";

    private int GetUpgradePrice() => Level == 1 ? 50 : 100;
    private int GetSellPrice() => Level == 1 ? 30 : Level == 2 ? 60 : 120;
}
