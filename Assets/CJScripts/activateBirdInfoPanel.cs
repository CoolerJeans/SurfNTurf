using UnityEngine;

public class BirdTowerBehaviour : TowerBehaviour
{
    public UpgradeButton upgradeButton;

    protected override ITowerData CreateTowerData()
    {
        return new Bird();
    }
}
