using Card;
using Character;
using Enemy;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class CombatManager : MonoBehaviour
{
    public Button endTurnButton;

    public List<GameObject> combatOrder;
    public int currentCombatIndex = 0;
    public int cardsDrawn = 2;

    public Transform enemyParent;
    public List<Transform> enemyPositions;

    BasePanel gameWonPanel;

    public static bool inCombat = false;

    private void Start()
    {
        gameWonPanel = AssetManager.Instance.GetAsset("UIManager").GetComponent<UIManager>().GetPanel("GameWonPanel");

        foreach (Transform child in enemyParent)
            enemyPositions.Add(child);
    }
    public void AddToCombat(GameObject character)
    {
        combatOrder.Add(character);
        if (character.GetComponent<SetEnemyUI>() != null)
        {
            BaseEnemy enemy = character.GetComponent<SetEnemyUI>().enemy;
            if (enemy.enemyType == EnemyType.Basic)
            {
                character.transform.SetParent(enemyPositions.Find(pos => pos.childCount == 0), true);
                character.transform.localPosition = Vector3.zero;
            }
            else
            {
                character.transform.SetParent(enemyPositions[1], true);
                character.transform.localPosition = Vector3.zero;
            }
        }
    }

    public IEnumerator StartCombat()
    {
        inCombat = true;
        yield return new WaitForSeconds(1f);

        if (combatOrder[currentCombatIndex] != null)
        {
            GameObject Target = combatOrder[currentCombatIndex];
            if (Target.GetComponent<SetEnemyUI>() != null)
            {
                EnemyTurn(Target);
            }
            else
            {
                PlayerTurn(Target);
            }
            currentCombatIndex = (currentCombatIndex + 1) % combatOrder.Count; // moves to the next in the list and wraps around

        }
        else
        {
            Debug.Log("current combat index is null");
        }
    }
    public void PlayerTurn(GameObject player)
    {
        SetCharacterUI characterUI = player.GetComponent<SetCharacterUI>();
        BaseCharacter character = characterUI.character;
        character.defence = 0;
        characterUI.UpdateDefenceUI();
        character.UpdateEffect();
        characterUI.UpdateStatusEffectUI();
        character.energy = character.maxEnergy;
        characterUI.UpdateEnergyUI();

        endTurnButton.GetComponentInChildren<TextMeshProUGUI>().text = "End Turn";
        endTurnButton.enabled = true;
        AssetManager.Instance.GetAsset("CardHand").GetComponent<CardHand>().StartCoroutine(AssetManager.Instance.GetAsset("CardHand").GetComponent<CardHand>().UpdateCardPositions(0));
        AssetManager.Instance.GetAsset("CardManager").GetComponent<CardManager>().DrawCard(cardsDrawn);
    }
    public void EnemyTurn(GameObject enemy)
    {
        BaseEnemy character = enemy.GetComponent<SetEnemyUI>().enemy;
        if (character.isAlive != false)
        {
            endTurnButton.GetComponentInChildren<TextMeshProUGUI>().text = "Enemy Turn";
            endTurnButton.enabled = false;
            enemy.GetComponent<EnemyCombat>().StartTurn();
        }
    }
    public void RemoveFromCombat(BaseEnemy enemy)
    {
        foreach (Transform child in enemyParent)
        {
            if (child != null && child.GetComponentInChildren<Transform>().childCount != 0)
            {
                if (child.GetComponentInChildren<SetEnemyUI>().enemy.enemyID == enemy.enemyID && enemy.isAlive == false)
                {
                    GameObject gameObject = child.GetComponentInChildren<SetEnemyUI>().gameObject;
                    if (gameObject.GetComponent<SetEnemyUI>().enemy.isSummon) //if the enemy is a summon, destroy it
                    {
                        combatOrder.Remove(gameObject);
                        Destroy(gameObject);
                    }
                    else
                    {
                        combatOrder.Remove(gameObject);
                    }

                    bool isenemyAlive = EnemiesAlive();
                    if (isenemyAlive == false)
                    {
                        gameWonPanel.OpenPanel();
                        inCombat = false;
                    }
                    return;
                }
            }
        }
    }
    public GameObject GetEnemy(BaseEnemy enemy)
    {
        foreach (GameObject gameObject in combatOrder)
        {
            SetEnemyUI baseEnemy = gameObject.GetComponent<SetEnemyUI>();
            if(baseEnemy != null && baseEnemy.enemy.enemyName == enemy.enemyName)
            {
                return gameObject;
            }
        }
        return null;
    }
    public bool EnemiesAlive()
    {
        foreach (GameObject gameObject in combatOrder)
        {
            if (gameObject == null)
            {
                combatOrder.Remove(gameObject);
                continue;
            }
            if (gameObject.GetComponent<SetEnemyUI>() != null)
            {
                if (gameObject.GetComponent<SetEnemyUI>().enemy.isAlive == false)
                {
                    combatOrder.Remove(gameObject);
                    return EnemiesAlive();
                }
                else
                    return true;
            }
        }
        return false;
    }
    public void ClearCombat()
    {
        foreach (GameObject gameObject in combatOrder)
        {
            if (gameObject == null)
            {
                combatOrder.Remove(gameObject);
                continue;
            }
            if (gameObject.GetComponent<SetEnemyUI>() != null)
            {
                Destroy(gameObject);
            }
        }
        combatOrder.Clear();
    }
}
