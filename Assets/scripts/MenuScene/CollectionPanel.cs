using System.Collections.Generic;
using UnityEngine;

public class CollectionPanel : BasePanel
{
    public static CollectionPanel Instance;
    public List<GameObject> panels;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
    }
    public GameObject GetPanel(string name)
    {
        foreach (GameObject panel in panels)
        {
            if (name == panel.name)
            {
                return panel;
            }
        }
        return null;
    }
    public override void ClosePanel()
    {
        base.ClosePanel();
        ClosePanels();
    }
    public void ClosePanels()
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(false);
        }
    }
}
