using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Character;
using Enemy;

public class EventQueue : MonoBehaviour
{
    private static Queue<GameEvent> eventQueue = new Queue<GameEvent>();
    private static bool isProcessing = false;
    public static EventQueue instance;

    private void Awake()
    {
        instance = this;
        isProcessing = false;
    }
    public void ResetProcessing()
    {
        isProcessing = false;
        eventQueue.Clear();
    }
    public static void EnqueueEvent(GameEvent gameEvent)
    {
        eventQueue.Enqueue(gameEvent);
        if (!isProcessing)
        {
            isProcessing = true;
            instance.StartCoroutine(ProcessEvents());
        }
    }
    private static IEnumerator ProcessEvents()
    {
        while (eventQueue.Count > 0)
        {
            GameEvent gameEvent = eventQueue.Dequeue();
            yield return HandleEvent(gameEvent);
        }
        isProcessing = false;
        eventQueue.Clear();
    }
    private static IEnumerator HandleEvent(GameEvent gameEvent)
    {
        switch (gameEvent)
        {
            // Player Events
            case PlayerAttackEvent playerAttack:
                ApplyDamage(playerAttack.Target, playerAttack.Damage);
                playerAttack.Character.ChangeAnimation("Attack");
                yield return new WaitForSeconds(1); //do animation here
                break;
            case PlayerDefenceEvent playerDefence:
                playerDefence.Target.defence += playerDefence.Defence;
                playerDefence.CharacterUI.UpdateDefenceUI();
                playerDefence.CharacterUI.EffectAnimation("ApplyDefence");
                yield return new WaitForSeconds(1); //do animation here
                break;
            case PlayerHealEvent playerHeal:
                ApplyHeal(playerHeal.Target, playerHeal.HealAmount);
                yield return new WaitForSeconds(1); //do animation here
                break;
            case PlayerAOEAttackEvent playerAOEAttack:
                foreach (BaseEnemy baseEnemy in playerAOEAttack.Targets)
                {
                    ApplyDamage(baseEnemy, playerAOEAttack.Damage);
                }
                playerAOEAttack.Character.ChangeAnimation("Attack");
                yield return new WaitForSeconds(1); //do animation here
                break;
            case PlayerRemoveAllStatusEffectsEvent playerRemoveAllStatusEffects:
                playerRemoveAllStatusEffects.Target.RemoveAllEffects();
                yield return new WaitForSeconds(1); //do animation here
                break;
            case PlayerAddStatusEffectEvent playerAddStatusEffect:
                SetCharacterUI characterUI = playerAddStatusEffect.Target.GetComponent<SetCharacterUI>();
                if (playerAddStatusEffect.Effect.doesDamage)
                {
                    ApplyDamage(playerAddStatusEffect.Target.GetComponent<SetCharacterUI>().character, Mathf.RoundToInt(playerAddStatusEffect.Effect.DOTAmount));
                }
                if (characterUI.character.GetEffect(playerAddStatusEffect.Effect.effectName) != null)
                {
                    characterUI.character.GetEffect(playerAddStatusEffect.Effect.effectName).duration = playerAddStatusEffect.Effect.duration;
                }
                else
                {
                    characterUI.character.ApplyEffect(playerAddStatusEffect.Effect);
                    playerAddStatusEffect.Effect.ApplyEffect(playerAddStatusEffect.Target);
                    characterUI.EnableStatusEffect(playerAddStatusEffect.Effect);
                }
                yield return new WaitForSeconds(1); //do animation here
                break;

            // Enemy Events
            case EnemyAttackEvent enemyAttack:
                ApplyDamage(enemyAttack.Target, enemyAttack.Damage);
                enemyAttack.Enemy.ChangeAnimation("Attack");
                yield return new WaitForSeconds(1); //do animation here
                break;
            case EnemyDefenceEvent enemyDefence:
                enemyDefence.Target.defence = enemyDefence.Target.defenceAmount;
                enemyDefence.EnemyUI.UpdateDefenceUI();
                enemyDefence.EnemyUI.EffectAnimation("ApplyDefence");
                yield return new WaitForSeconds(1);
                break;
            case EnemyHealEvent enemyHeal:
                enemyHeal.Target.Heal(enemyHeal.HealAmount);
                enemyHeal.Target.ChangeAnimation("Heal");
                yield return new WaitForSeconds(1); //do animation here
                break;
            case EnemyAddStatusEffectEvent enemyStatusEffect:
                SetEnemyUI enemyUI = enemyStatusEffect.Target.GetComponent<SetEnemyUI>();
                if (enemyStatusEffect.statusEffect.doesDamage)
                {
                    ApplyDamage(enemyStatusEffect.Target.GetComponent<SetEnemyUI>().enemy, Mathf.RoundToInt(enemyStatusEffect.statusEffect.DOTAmount));
                }
                if (enemyUI.enemy.GetEffect(enemyStatusEffect.statusEffect.effectName) != null)
                {
                    enemyUI.enemy.GetEffect(enemyStatusEffect.statusEffect.effectName).duration = enemyStatusEffect.statusEffect.duration;
                }
                else
                {
                    enemyUI.enemy.ApplyEffect(enemyStatusEffect.statusEffect);
                    enemyStatusEffect.statusEffect.ApplyEffect(enemyStatusEffect.Target);
                    enemyUI.EnableStatusEffect(enemyStatusEffect.statusEffect);
                }

                yield return new WaitForSeconds(1); //do animation here
                break;
            case EnemySummonEvent enemySummon:
                GameObject newEnemy = AssetManager.Instance.GetAsset("EnemyFactory").GetComponent<EnemyFactory>().CreateEnemy(enemySummon.EnemyToSummon);
                newEnemy.GetComponent<SetEnemyUI>().enemy.isSummon = true;
                enemySummon.Summoner.SummonEnemy(newEnemy.GetComponent<SetEnemyUI>().enemy);
                AssetManager.Instance.GetAsset("CombatManager").GetComponent<CombatManager>().AddToCombat(newEnemy);
                yield return new WaitForSeconds(1); //do animation here
                break;
            case EnemySplitEvent enemySplit:
                enemySplit.Enemy.ChangeAnimation("Die");
                
                yield return new WaitForSeconds(1);

                CombatManager combatManager = AssetManager.Instance.GetAsset("CombatManager").GetComponent<CombatManager>();
                GameObject gameObject = combatManager.GetEnemy(enemySplit.Enemy);
                //spawn enemies
                EnemyFactory enemyFactory = AssetManager.Instance.GetAsset("EnemyFactory").GetComponent<EnemyFactory>();
                for (int i = 0; enemySplit.Amount > i; i++)
                {
                    enemySplit.EnemyToSpawn.enemyID = enemySplit.EnemyToSpawn.enemyName + (i + 1);
                    GameObject obj = enemyFactory.CreateEnemy(enemySplit.EnemyToSpawn);
                    AssetManager.Instance.GetAsset("CombatManager").GetComponent<CombatManager>().AddToCombat(obj);
                }
                enemySplit.Enemy.health = 0;
                combatManager.RemoveFromCombat(enemySplit.Enemy);
                yield return new WaitForSeconds(1);
                break;
        }
    }
    public static void ApplyDamage(ITakeDamage target, int damage)
    {
        target.TakeDamage(damage);
    }
    public static void ApplyHeal(IHeal target, int healAmount)
    {
        target.Heal(healAmount);
    }
}
