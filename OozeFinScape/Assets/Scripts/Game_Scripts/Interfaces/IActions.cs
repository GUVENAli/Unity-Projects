using UnityEngine;

public interface IActions
{
    void TakeDamage(float damageAmount);

    void ResizeObjects(float resizeAmount);

    void Phasing();

    void Attack();

    void Die();
}
