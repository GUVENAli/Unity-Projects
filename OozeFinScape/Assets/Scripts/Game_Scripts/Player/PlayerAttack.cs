using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] float attackDamage = 35f;
    [SerializeField] float attackRange = 3f;
    [SerializeField] float attackCooldown = 0.5f;
    [SerializeField] float nextAttackTime = 0f;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Mouse.current.leftButton.wasPressedThisFrame && Time.time > nextAttackTime)
        {
            
            Attack();
            nextAttackTime = Time.time + attackCooldown;
        }
        
    }

    private void Attack()
    {
        _animator.ResetTrigger("PunchAttack");
        _animator.SetTrigger("PunchAttack");
        Vector3 attackPoint = transform.position + transform.forward * (attackRange * 0.5f);
        Collider[] hitColliders = Physics.OverlapSphere(attackPoint, attackRange * 0.6f);

        foreach (Collider hitCollider in hitColliders)
        {
            if (hitCollider.transform == transform) continue;

            if(hitCollider.TryGetComponent(out IActions damageableTarget))
            {
                damageableTarget.TakeDamage(attackDamage);
            }
        }
    }

}
