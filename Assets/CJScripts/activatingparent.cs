using UnityEngine;
using TMPro;

public abstract class TowerBehaviour : MonoBehaviour
{
    protected ITowerData towerData;

    [Header("UI Elements")]
    public GameObject infoPanel;
    public TextMeshProUGUI infoText;
    public TextMeshProUGUI stageText;
    public TextMeshProUGUI upgradeText;
    public TextMeshProUGUI sellText;

    [Header("Upgrade Button")]
    public UpgradeButton upgradeButton; // <-- Add it here

    protected virtual void Start()
    {
        towerData = CreateTowerData();
    }

    protected virtual void OnMouseDown()
    {
        UpdateInfo();
        infoPanel.SetActive(true);

        if (upgradeButton != null)
            upgradeButton.SetCurrent(towerData, this); // Now upgradeButton exists
    }

    public virtual void UpdateInfo()
    {
        infoText.text = towerData.ReturnInfoText();
        stageText.text = towerData.ReturnStageText();
        upgradeText.text = towerData.ReturnUpgradeText();
        sellText.text = towerData.ReturnSellText();
    }

    protected abstract ITowerData CreateTowerData();
}
