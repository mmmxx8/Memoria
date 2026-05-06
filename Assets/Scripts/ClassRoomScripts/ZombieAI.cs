using UnityEngine;
using UnityEngine.AI;

public class ZombieAI : MonoBehaviour
{
    public Transform player;
    public float attackDistance = 2f;
    public Animator animator;

    private bool hasAttacked = false;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (!GameManager.Instance.IsGameEnded())
        {
            gameObject.SetActive(false);
            return;
        }

        if (hasAttacked) return;

        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance > attackDistance)
        {
            animator.SetBool("IsWalking", true);
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else
        {
            animator.SetBool("IsWalking", false);
            agent.isStopped = true;
            Attack();
        }
    }

    void Attack()
    {
        if (hasAttacked) return;
        hasAttacked = true;

        animator.SetTrigger("Attack");

        if (player != null)
        {
            //// stop sounds after 2 sec (in attack)
            Invoke(nameof(StopAllSounds), 2f);

            TempPlayerMove moveScript = player.GetComponent<TempPlayerMove>();
            if (moveScript != null)
            {
                moveScript.enabled = false;
            }

            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
            }
        }

        ClassRoomClue clue = FindObjectOfType<ClassRoomClue>();
        if (clue != null)
        {
            clue.ShowTimeEndedLose();
        }
    }
    void StopAllSounds()
    {
        AudioSource[] allSounds = FindObjectsOfType<AudioSource>();
        foreach (AudioSource s in allSounds)
        {
            s.Stop();
        }
    }
}