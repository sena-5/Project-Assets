using UnityEngine;
using UnityEngine.AI; // NavMesh icin gerekli

public class EnemyMovement : MonoBehaviour
{
    public enum EnemyType { Normal, Fast, Boss }
    
    [Header("Enemy Settings")]
    public EnemyType enemyType = EnemyType.Normal;
    public float speed = 2f;

    private Transform player;
    private Animator animator;
    private NavMeshAgent agent;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            player = playerObj.transform;
        }

        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        if (agent != null)
        {
            agent.speed = speed;
        }
    }

    // EnemySpawner tarafindan cagrilacak
    public void InitializeEnemy(EnemyType type)
    {
        enemyType = type;
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        
        // Hizlari orantili olarak ayarla ve ilgili animasyonu baslat
        if (enemyType == EnemyType.Normal)
        {
            speed = 2f;
            if (animator != null) animator.Play("normalrun");
        }
        else if (enemyType == EnemyType.Fast)
        {
            speed = 4.5f; // Hizli kosan dusman
            if (animator != null) animator.Play("fastrun");
        }
        else if (enemyType == EnemyType.Boss)
        {
            speed = 1.5f; // Boss biraz daha yavas
            if (animator != null) animator.Play("normalrun");
        }

        if (agent != null)
        {
            agent.speed = speed;
        }
    }

    void Update()
    {
        if (player == null)
            return;

        // NavMesh aktif ve calisiyorsa kullan
        if (agent != null && agent.isActiveAndEnabled && agent.isOnNavMesh)
        {
            agent.destination = player.position;
        }
        else
        {
            // Fallback: Eger NavMesh yoksa eski hareket mantigini ve rotasyonu kullan (Y eksenini sabit tutarak ucma hatasini onle)
            Vector3 targetPosition = new Vector3(player.position.x, transform.position.y, player.position.z);
            Vector3 direction = (targetPosition - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 5f);
            }

            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                speed * Time.deltaTime
            );
        }
    }
}