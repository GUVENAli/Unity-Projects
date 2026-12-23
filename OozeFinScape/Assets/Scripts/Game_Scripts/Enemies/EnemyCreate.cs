using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCreate : MonoBehaviour
{
    [System.Serializable]
    public class Enemy
    {
        public string name = "Akýn";
        public int pawnEnemyCount;
        public int bossEnemyCount;
    }

    [SerializeField] private EnemyAI pawnEnemyPrefab;
    [SerializeField] private EnemyAI bossEnemyPrefab;
    [SerializeField] Transform playerTransform;
    [SerializeField] Transform startPoint;

    [SerializeField] EnemySO pawnEnemy;
    [SerializeField] EnemySO bossEnemy;

    [SerializeField] private List<Enemy> enemies = new List<Enemy>();
    [SerializeField] private float waitInterval = 30f;

    private int currentIndex = 0;
    private bool isStarted = false;
    private float enemyTimer = 0f;

    private void Awake()
    {
        if(enemies.Count == 0)
        {
            enemies.Add(new Enemy { name="Akýn 1", pawnEnemyCount=2, bossEnemyCount=0});
            enemies.Add(new Enemy { name="Akýn 2", pawnEnemyCount=4, bossEnemyCount=0});
            enemies.Add(new Enemy { name="Akýn 3", pawnEnemyCount=5, bossEnemyCount=1});
        }
    }

    private void OnEnable()
    {
        GameEvent.OnEnemyStart += HandleEnemyStart;
    }

    private void OnDisable()
    {
        GameEvent.OnEnemyStart -= HandleEnemyStart;
    }

    private void HandleEnemyStart()
    {
        if (isStarted) return;
        isStarted = true;

        EnemyStart();
        enemyTimer = 0f;
        
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!isStarted || playerTransform == null || !playerTransform.gameObject.activeInHierarchy)
            return;

        enemyTimer += Time.deltaTime;

        if (enemyTimer >= waitInterval)
        {
            EnemyStart();
            enemyTimer = 0f;
        }
    }

    private void EnemyStart()
    {
        Enemy currentEnemy = enemies[currentIndex];

        EnemyGroup(pawnEnemy, currentEnemy.pawnEnemyCount, pawnEnemyPrefab);
        EnemyGroup(bossEnemy, currentEnemy.bossEnemyCount, bossEnemyPrefab);

        if(currentIndex < enemies.Count - 1)
        {
            currentIndex++;
        }
    }

    private void EnemyGroup(EnemySO enemyData, int count, EnemyAI enemyPrefab)
    {
        if(count <= 0 || enemyData == null) return;

        for (int i = 0; i < count; i++)
        { 
            Vector3 offset = new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-1f, 1f));
            Vector3 pos = startPoint.position + offset;

            EnemyAI newEnemy = Instantiate(enemyPrefab, pos, startPoint.rotation);
            newEnemy.SetupEnemy(enemyData, playerTransform);
        }
    }



}
