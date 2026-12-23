using System;
using UnityEngine;

public static class GameEvent
{
    public static event Action<float, float> OnPlayerHealthChanged;
    public static event Action<string, int> OnEnemyKilled;
    public static event Action<WeaponSO> OnWeaponEquipped;
    public static event Action<float, float> OnPlayerManaChanged;

    //Enemy
    public static event Action OnEnemyStart;

    // Phasing
    public static event Action OnResizeObject;
    public static event Action OnPhasingObject;
    public static event Action<Collider[]> OnPassableObjectsTriggered;

    // Bot
    public static event Action<Vector3> OnStatusChanged;
    public static event Action OnWorkCompleted;
    public static event Action<string> OnTaskIgnored;

    // GameOver
    public static event Action<bool> OnGameOver;


    public static void RaisePlayerHealthChanged(float currentHealth, float maxHealth)
    {
        OnPlayerHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public static void RaiseEnemyKilled(string enemyName, int scoreReward)
    {
        OnEnemyKilled?.Invoke(enemyName, scoreReward);
    }

    public static void RaiseWeaponEquipped(WeaponSO weapon)
    {
        OnWeaponEquipped?.Invoke(weapon);
    }

    public static void RaisePlayerManaChanged(float currentMana, float maxMana)
    {
        OnPlayerManaChanged?.Invoke(currentMana, maxMana);
    }

    public static void RaiseResizeObject()
    {
        OnResizeObject?.Invoke();
    }

    public static void RaisePhasingObject()
    {
        OnPhasingObject?.Invoke();
    }

    public static void RaisePassableObjectsTriggered(Collider[] colliders) => OnPassableObjectsTriggered?.Invoke(colliders);

    public static void RaiseStatusChanged(Vector3 pos)
    {
        OnStatusChanged?.Invoke(pos);
    }

    public static void RaiseWorkCompleted()
    {
        OnWorkCompleted?.Invoke();
    }

    public static void RaiseTaskIgnored(string reason) => OnTaskIgnored?.Invoke(reason);

    public static void RaiseEnemyStart()
    {
        OnEnemyStart?.Invoke();
    }

    public static void RaiseGameOver(bool statue) => OnGameOver?.Invoke(statue);
}
