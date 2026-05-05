using UnityEngine;

public class ZombieAI : MonoBehaviour
{
    public Transform player;

    public float speed = 95f;
    public float attackDistance = 2f;

    public Animator animator;

    private bool hasAttacked = false;

    void Update()
    {
        if (!GameManager.Instance.IsGameEnded())
        {
            gameObject.SetActive(false);
            return;
        }

        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > attackDistance)
        {
            animator.SetBool("isWalking", true);

            MoveOnGround();
            RotateTowardsPlayer();
        }
        else
        {
            animator.SetBool("isWalking", false);
            Attack();
        }
    }

    void MoveOnGround()
    {
        Vector3 target = player.position;

        // 🚨 LOCK Y AXIS
        target.y = transform.position.y;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );
    }

    void RotateTowardsPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            Quaternion rotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rotation,
                Time.deltaTime * 5f
            );
        }
    }

    void Attack()
    {
        if (hasAttacked) return;

        hasAttacked = true;

        animator.SetTrigger("attack");

        GameManager.Instance.LoseGame();
    }
}

// using UnityEngine;

// public class ZombieAI : MonoBehaviour
// {
//     public Transform player;

//     [Header("Movement")]
//     public float speed = 95f; // MUST be > camera speed (80)

//     [Header("Attack")]
//     public float attackDistance = 2f;

//     [Header("References")]
//     public Animator animator;

//     private bool hasAttacked = false;

//     void Update()
//     {
//         if (!GameManager.Instance.IsGameEnded())
//         {
//             gameObject.SetActive(false);
//             return;
//         }

//         if (player == null) return;

//         float distance = Vector3.Distance(transform.position, player.position);

//         // 🟢 CHASE STATE
//         if (distance > attackDistance)
//         {
//             animator.SetBool("isWalking", true);

//             transform.position = Vector3.MoveTowards(
//                 transform.position,
//                 player.position,
//                 speed * Time.deltaTime
//             );
//         }
//         // 🔴 ATTACK STATE
//         else
//         {
//             animator.SetBool("isWalking", false);
//             AttackPlayer();
//         }
//     }

//     void AttackPlayer()
//     {
//         if (hasAttacked) return;

//         hasAttacked = true;

//         animator.SetTrigger("attack");

//         // show wrong panel + lose game
//         GameManager.Instance.LoseGame();
//     }
// }


// // using UnityEngine;
// // using UnityEngine.AI;

// // public class ZombieAI : MonoBehaviour
// // {
// //     [Header("Settings")]
// //     public float attackRange = 2f;
// //     public float catchRange = 1.5f;

// //     [Header("References")]
// //     public GameObject wrongPanel;

// //     private Transform player;
// //     private NavMeshAgent agent;
// //     private Animator animator;
// //     private bool isActive = false;
// //     private bool hasCaught = false;

// //     void Start()
// //     {
// //         player = Camera.main.transform;
// //         agent = GetComponent<NavMeshAgent>();
// //         animator = GetComponent<Animator>();

// //         SetZombieVisible(false);
// //         agent.enabled = false;
// //     }

// //     void Update()
// //     {
// //         if (!isActive || hasCaught) return;

// //         float distance = Vector3.Distance(transform.position, player.position);

// //         if (distance > attackRange)
// //         {
// //             agent.SetDestination(player.position);
// //             animator.SetBool("isAttacking", false);
// //         }
// //         else if (distance <= catchRange)
// //         {
// //             CatchPlayer();
// //         }
// //         else
// //         {
// //             agent.ResetPath();
// //             animator.SetBool("isAttacking", true);
// //         }
// //     }

// //     public void ActivateZombie()
// //     {
// //         isActive = true;
// //         SetZombieVisible(true);
// //         agent.enabled = true;
// //         animator.SetBool("isAttacking", false);
// //     }

// //     void CatchPlayer()
// //     {
// //         hasCaught = true;
// //         agent.ResetPath();
// //         animator.SetBool("isAttacking", true);

// //         if (wrongPanel != null)
// //             wrongPanel.SetActive(true);
// //     }

// //     void SetZombieVisible(bool visible)
// //     {
// //         Renderer[] renderers = GetComponentsInChildren<Renderer>();
// //         foreach (Renderer r in renderers)
// //             r.enabled = visible;
// //     }

// //     void OnDrawGizmosSelected()
// //     {
// //         Gizmos.color = Color.red;
// //         Gizmos.DrawWireSphere(transform.position, attackRange);
// //         Gizmos.color = Color.yellow;
// //         Gizmos.DrawWireSphere(transform.position, catchRange);
// //     }
// // }

