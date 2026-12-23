using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour, IActions
{
    [SerializeField] private Slider healthSlider;
    private NavMeshAgent agent;
    private Transform target; // Kimi takip edecek? (Oyuncu)
    private IActions targetDamageable;
    private EnemySO enemyData;
    private float currentHealth;

    private bool isChasing = false;
    private float waitTimer = 0f;
    private float attackTimer = 0f;

    
    private Animator _animator;
    [SerializeField] private bool enemyType = false; // false: pawn, true: boss
    

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        // Animator alt objedeki modeldeyse GetComponentInChildren kullanmak en güvenlisidir
        _animator = GetComponent<Animator>();

        if (_animator != null && enemyData != null && enemyData.animatorController != null)
        {
            _animator.runtimeAnimatorController = enemyData.animatorController;
        }
    }

    public void SetupEnemy(EnemySO data, Transform playerTarget)
    {
        enemyData = data;
        target = playerTarget;
        currentHealth = data.maxHealth;
        agent.speed = data.moveSpeed;

        if(target != null)
        {
            targetDamageable = target.GetComponent<IActions>();
        }

        if (TryGetComponent(out Renderer meshRenderer))
        {
            meshRenderer.material.color = data.color;
        }

        if (healthSlider != null)
        {
            healthSlider.maxValue = data.maxHealth;
            healthSlider.value = currentHealth;
        }

        SetNewPatrolPoint();
    }

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target == null || !target.gameObject.activeInHierarchy || enemyData == null || !agent.isOnNavMesh) return;

        if (CanSeePlayer())
        {
            isChasing = true;
        }

        if (isChasing)
        {
            ChaseAndAttackBehavior();
        }
        else
        {
            PatrolBehavior();
        }

        if (_animator != null && _animator.runtimeAnimatorController != null)
        {
            _animator.SetFloat("speed", agent.velocity.magnitude, 0.1f, Time.deltaTime);
        }


    }

    private void ChaseAndAttackBehavior()
    {
        float distanceToPlayer = Vector3.Distance(transform.position, target.position);
        agent.speed = enemyData.chaseSpeed;

        if (distanceToPlayer <= enemyData.attackRange)
        {
            agent.isStopped = true;

            Vector3 lookDirection = (target.position - transform.position).normalized;
            lookDirection.y = 0f;
            if (lookDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(lookDirection);
            }

            attackTimer += Time.deltaTime;
            if (attackTimer >= enemyData.attackCooldown)
            {
                if (targetDamageable != null)
                {
                    if (!enemyType)
                    {
                        if (_animator != null && _animator.runtimeAnimatorController != null)
                        {
                            _animator.ResetTrigger("PawnAttack");
                            _animator.SetTrigger("PawnAttack");
                        }
                            
                    }
                    else
                    {
                        if (_animator != null && _animator.runtimeAnimatorController != null)
                        {
                            _animator.ResetTrigger("BossAttack");
                            _animator.SetTrigger("BossAttack");
                        }
                    }
                   
                    targetDamageable.TakeDamage(enemyData.baseDamage);
                }
                attackTimer = 0f;
            }
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
        }
    }

    private bool CanSeePlayer()
    {
        Vector3 dirToPlayer = (target.position - transform.position).normalized;
        float distanceToPlayer = Vector3.Distance(transform.position, target.position);

        if (distanceToPlayer <= enemyData.viewRadius)
        {
            float angleToPlayer = Vector3.Angle(transform.forward, dirToPlayer);
            if (angleToPlayer <= enemyData.viewAngle / 2f)
            {
                if (Physics.Raycast(transform.position + Vector3.up * 0.5f, dirToPlayer, out RaycastHit hit, enemyData.viewRadius))
                {
                    if (hit.transform == target)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private void PatrolBehavior()
    {
        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= 1.5f)
            {
                agent.speed = enemyData.moveSpeed;
                SetNewPatrolPoint();
                waitTimer = 0f;
            }
        }
    }

    private void SetNewPatrolPoint()
    {
        // Sahnedeki tüm mavi NavMesh verisini al
        NavMeshTriangulation navMeshData = NavMesh.CalculateTriangulation();

        if (navMeshData.vertices.Length == 0) return;

        // Tüm haritadaki yürünebilir köþelerden rastgele birini seç
        int randomIndex = Random.Range(0, navMeshData.vertices.Length);
        Vector3 randomPoint = navMeshData.vertices[randomIndex];

        agent.SetDestination(randomPoint);
    }

    private void OnDrawGizmosSelected()
    {
        if (enemyData == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, enemyData.viewRadius);
    }


    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        isChasing = true;

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void ResizeObjects(float resizeAmount)
    {
        throw new System.NotImplementedException();
    }

    public void Phasing()
    {
        throw new System.NotImplementedException();
    }

    public void Attack()
    {
        throw new System.NotImplementedException();
    }

    public void Die()
    {
        Debug.Log($"{enemyData.enemyName} öldü!");
        Destroy(gameObject);
    }
}
