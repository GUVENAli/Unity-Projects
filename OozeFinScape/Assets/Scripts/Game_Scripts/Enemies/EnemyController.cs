using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private EnemySO enemyData; // Inspector'dan ilgili EnemySO'yu sürükle
    private Animator _animator;

    private void Awake()
    {
        // Animator alt objedeki modeldeyse GetComponentInChildren kullanmak en güvenlisidir
        _animator = GetComponentInChildren<Animator>();

        if (_animator != null && enemyData != null && enemyData.animatorController != null)
        {
            _animator.runtimeAnimatorController = enemyData.animatorController;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
