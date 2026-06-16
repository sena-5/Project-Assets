using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public GameObject normalEnemy;
    public GameObject fastEnemy;
    public GameObject bossEnemy;

    public Transform[] spawnPoints;
    public Transform player;
    public GameObject princess;
    public UIManager uiManager;

    public int normalEnemyCount = 5;
    public int fastEnemyCount = 8;

    public float normalSpawnDelay = 0.8f;
    public float fastSpawnDelay = 0.3f;

    public float enemySpacing = 2.5f;
    public float spawnHeight = 1f;

    // Düşman boyutları
    public Vector3 normalEnemyScale = new Vector3(1.5f, 1.5f, 1.5f);
    public Vector3 fastEnemyScale = new Vector3(1.5f, 1.5f, 1.5f);
    public Vector3 bossEnemyScale = new Vector3(4f, 4f, 4f);

    private int currentWave = 1;
    private int killedInWave = 0;
    private int enemiesInCurrentWave = 0;

    void Start()
    {
        if (princess != null)
            princess.SetActive(false);

        StartCoroutine(SpawnNormalWave());
    }

    Transform GetRandomSpawnPoint()
    {
        int randomIndex = Random.Range(0, spawnPoints.Length);
        return spawnPoints[randomIndex];
    }

    Vector3 GetSpawnPosition(Transform spawn, int index)
    {
        Vector3 position = spawn.position;

        float randomX = Random.Range(-2f, 2f);
        float randomZ = Random.Range(-2f, 2f);

        position.x += randomX;
        position.z += randomZ + (index * enemySpacing);
        position.y = spawnHeight;

        return position;
    }

    Quaternion GetRotationToPlayer(Vector3 enemyPosition)
    {
        if (player == null)
            return Quaternion.Euler(0, 180, 0);

        Vector3 direction = player.position - enemyPosition;
        direction.y = 0;

        if (direction == Vector3.zero)
            return Quaternion.identity;

        return Quaternion.LookRotation(direction);
    }

    IEnumerator SpawnNormalWave()
    {
        currentWave = 1;
        killedInWave = 0;
        enemiesInCurrentWave = normalEnemyCount;

        uiManager.UpdateUI(enemiesInCurrentWave);

        for (int i = 0; i < normalEnemyCount; i++)
        {
            Transform spawn = GetRandomSpawnPoint();

            Vector3 spawnPosition = GetSpawnPosition(spawn, i);
            Quaternion spawnRotation = GetRotationToPlayer(spawnPosition);

            GameObject enemy = Instantiate(normalEnemy, spawnPosition, spawnRotation);
            enemy.transform.localScale = normalEnemyScale;

            EnemyMovement em = enemy.GetComponent<EnemyMovement>();
            if (em != null) em.InitializeEnemy(EnemyMovement.EnemyType.Normal);

            yield return new WaitForSeconds(normalSpawnDelay);
        }
    }

    IEnumerator SpawnFastWave()
    {
        currentWave = 2;
        killedInWave = 0;
        enemiesInCurrentWave = fastEnemyCount;

        uiManager.UpdateUI(enemiesInCurrentWave);

        for (int i = 0; i < fastEnemyCount; i++)
        {
            Transform spawn = GetRandomSpawnPoint();

            Vector3 spawnPosition = GetSpawnPosition(spawn, i);
            Quaternion spawnRotation = GetRotationToPlayer(spawnPosition);

            GameObject enemy = Instantiate(fastEnemy, spawnPosition, spawnRotation);
            enemy.transform.localScale = fastEnemyScale;

            EnemyMovement em = enemy.GetComponent<EnemyMovement>();
            if (em != null) em.InitializeEnemy(EnemyMovement.EnemyType.Fast);

            yield return new WaitForSeconds(fastSpawnDelay);
        }
    }

    void SpawnBoss()
    {
        currentWave = 3;
        killedInWave = 0;
        enemiesInCurrentWave = 1;

        uiManager.UpdateUI(enemiesInCurrentWave);

        Transform spawn = GetRandomSpawnPoint();

        Vector3 spawnPosition = GetSpawnPosition(spawn, 0);
        Quaternion spawnRotation = GetRotationToPlayer(spawnPosition);

        GameObject enemy = Instantiate(bossEnemy, spawnPosition, spawnRotation);
        enemy.transform.localScale = bossEnemyScale;

        EnemyMovement em = enemy.GetComponent<EnemyMovement>();
        if (em != null) em.InitializeEnemy(EnemyMovement.EnemyType.Boss);
    }

    public void EnemyKilled()
    {
        uiManager.AddScore(10);
        killedInWave++;

        int remainingEnemy = enemiesInCurrentWave - killedInWave;
        uiManager.UpdateUI(Mathf.Max(remainingEnemy, 0));

        if (killedInWave < enemiesInCurrentWave)
            return;

        if (currentWave == 1)
        {
            StartCoroutine(SpawnFastWave());
        }
        else if (currentWave == 2)
        {
            Invoke(nameof(SpawnBoss), 1f);
        }
        else if (currentWave == 3)
        {
            uiManager.UpdateUI(0);

            if (princess != null)
                princess.SetActive(true);


            Debug.Log("Boss öldü, prenses ortaya çıktı!");
        }
    }
}
