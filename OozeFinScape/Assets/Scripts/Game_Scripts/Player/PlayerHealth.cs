using UnityEngine;

public class PlayerHealth : MonoBehaviour, IActions
{
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }
    public void Attack()
    {
        throw new System.NotImplementedException();
    }

    public void Die()
    {
        Debug.Log("Oyuncu öldü!");
        gameObject.SetActive(false);
        GameEvent.RaiseGameOver(false);
    }

    public void Phasing()
    {
        throw new System.NotImplementedException();
    }

    public void ResizeObjects(float resizeAmount)
    {
        throw new System.NotImplementedException();
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth = Mathf.Max(0, currentHealth - damageAmount);

        GameEvent.RaisePlayerHealthChanged(currentHealth, maxHealth);
        Debug.Log($"Oyuncu hasar aldý! Kalan Can: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameEvent.RaisePlayerHealthChanged(currentHealth, maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
