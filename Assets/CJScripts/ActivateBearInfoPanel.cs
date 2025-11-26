using UnityEngine;

public class BearTowerBehaviour : TowerBehaviour
{
    public UpgradeButton upgradeButton;

    protected override ITowerData CreateTowerData()
    {
        return new Bear();
    }
}
