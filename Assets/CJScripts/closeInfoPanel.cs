using UnityEngine;

public class closeInfoPanel : MonoBehaviour
{
    public GameObject panel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void ExitPanel()
    {
        Debug.Log("Close the damn Panel");
        panel.SetActive(false);

    }
}
