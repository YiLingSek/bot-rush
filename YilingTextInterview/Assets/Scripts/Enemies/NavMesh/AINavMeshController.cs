using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Entity))]
public class AINavMeshController : MonoBehaviour
{
    NavMeshAgent m_Agent;
    Entity owner;
    [SerializeField] Animator m_Animator;

    // Store a unique offset so enemies don't overlap at the same destination
    Vector3 targetOffset;

    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();
        owner = GetComponent<Entity>();

        if (owner == null)
        {
            Debug.LogError("AI controller doesnt have an owner");
            Destroy(this);
            return;
        }

        if (m_Agent == null)
        {
            Debug.LogError("AI controller cannot find nav mesh");
            Destroy(this);
            return;
        }

        m_Agent.speed = owner.speed;

        // Randomize stopping distance per enemy (adds natural spacing)
        m_Agent.stoppingDistance += Random.Range(-0.3f, 0.5f);

        // Assign a small random offset around the player
        Vector2 circle = Random.insideUnitCircle * 1.5f; 
        targetOffset = new Vector3(circle.x, 0, circle.y);

        // Randomize avoidance priority (helps crowd flow)
        m_Agent.avoidancePriority = Random.Range(30, 70);
    }

    void Update()
    {
        m_Agent.speed = owner.speed;

        if (owner is Enemy enemy && enemy.HasPlayer())
        {
            Vector3 playerPos = enemy.GetPlayerPosition();

            // Offset the target so enemies don't stack
            Vector3 destination = playerPos + targetOffset;
            m_Agent.destination = destination;

            if (m_Animator)
            {
                HandleAnimations(playerPos);
            }
        }
    }

    void HandleAnimations(Vector3 playerPos)
    {
        float distanceToPlayer = Vector3.Distance(transform.position, playerPos);
        bool withinStoppingDistance = distanceToPlayer <= m_Agent.stoppingDistance && !m_Agent.pathPending;

        // Running if moving, not within stopping distance
        bool isRunning = !withinStoppingDistance && m_Agent.velocity.magnitude > 0.1f;
        m_Animator.SetBool("Running", isRunning);

        // Channelling if close enough
        m_Animator.SetBool("Channelling", withinStoppingDistance);
    }

    void OnAnimatorMove()
    {
        if (m_Animator.GetBool("Running"))
        {
            m_Agent.speed = (m_Animator.deltaPosition / Time.deltaTime).magnitude;
        }
    }
}
