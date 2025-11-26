using UnityEngine;

public class FishermanTowerBehaviour : TowerBehaviour
{
    public UpgradeButton upgradeButton;

    protected override ITowerData CreateTowerData()
    {
        return new Fisherman();
    }
}
