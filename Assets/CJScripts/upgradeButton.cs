using UnityEngine;

public class UpgradeButton : MonoBehaviour
{
    private ITowerData tower;
    private TowerBehaviour behaviour;

    public void SetCurrent(ITowerData tower, TowerBehaviour behaviour)
    {
        this.tower = tower;
        this.behaviour = behaviour;
    }

    public void ButtonPressed()
    {
        if (tower != null)
        {
            tower.Upgrade();
            behaviour.UpdateInfo();
        }
        else
        {
            Debug.LogWarning("No tower assigned to upgrade button!");
        }
    }
}
