using UnityEngine;
using Enemy;
using UnityEngine.UI;
using System.Collections.Generic;
public class EnemiesPanel : BasePanel, ISaveProfile
{
    public BaseEnemy[] enemies;
    List<GameObject> enemyImages = new List<GameObject>();
    public GameObject enemyPanelPrefab;
    public Transform content;
    public EnemyDescriptionPanel descriptionPanel;

    private void Awake()
    {
        enemies = Resources.LoadAll<BaseEnemy>("EnemySO");
        foreach (BaseEnemy enemy in enemies)
        {
            GameObject instance = Instantiate(enemyPanelPrefab, transform);
            instance.GetComponent<EnemyPanel>().SetEnemy(Instantiate(enemy));
            instance.transform.SetParent(content);
            enemyImages.Add(instance);
            instance.GetComponent<EnemyPanel>().descriptionPanel = descriptionPanel;
            if (SaveManager.Instance.selectedProfile.enemiesFound.Contains(enemy.enemyName))
            {
                UnlockEnemy(enemy.enemyName);
            }
        }
    }
    public override void OpenPanel()
    {
        CollectionPanel.Instance.ClosePanels();
        //ResetEnemies();
        gameObject.SetActive(true);
        foreach (BaseEnemy enemy in enemies)
        {
            if (SaveManager.Instance.selectedProfile.enemiesFound.Contains(enemy.enemyName))
            {
                UnlockEnemy(enemy.enemyName);
            }
        }
    }
    public void UnlockEnemy(string enemyName)
    {
        foreach (BaseEnemy enemy in enemies)
        {
            if (enemy.enemyName == enemyName)
            {
                enemy.isUnlocked = true;
                foreach (GameObject image in enemyImages)
                {
                    if (image.name == enemyName)
                    {
                        image.GetComponent<Image>().color = Color.white;
                    }
                }
            }
        }
    }
    public void ResetEnemies()
    {
        foreach (BaseEnemy enemy in enemies)
            enemy.isUnlocked = false;

        foreach (GameObject image in enemyImages)
        {
            if (image.GetComponent<Image>() != null)
                image.GetComponent<Image>().color = Color.black;
        }
    }
    public void CheckEnemies(List<string> names)
    {
        foreach(BaseEnemy enemy in enemies)
        {
            if (names.Contains(enemy.enemyName))
                UnlockEnemy(enemy.name);
            else
                enemy.isUnlocked = false;

        }
    }

    public void SaveProfile(ProfileData profileData)
    {
        
    }

    public void LoadProfile(ProfileData profileData)
    {
        ResetEnemies();
        CheckEnemies(profileData.enemiesFound);
    }
}
