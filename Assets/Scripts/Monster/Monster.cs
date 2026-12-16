using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Monster : MonoBehaviour, IDestination
{
    private float destinationReachedDistance = 1f;
    private float playerDistance = 1.5f;
    private MonsterStateMachine stateMachine;
    private MonsterBlackboard blackboard;
    private NavMeshAgent navMeshAgent;
    private CapsuleCollider collider;

    public MonsterStateMachine StateMachine => stateMachine;
    public MonsterBlackboard Blackboard => blackboard;

    public Vector3 Position => transform.position;
    public bool IsAvailable => isActiveAndEnabled && collider.enabled;
    public bool HasReachedDestination => !navMeshAgent.pathPending && navMeshAgent.remainingDistance <= destinationReachedDistance;
    
    private Animator animator;
    public Animator Animator => animator;

    private void Awake()
    {
        stateMachine = GetComponent<MonsterStateMachine>();
        blackboard = GetComponent<MonsterBlackboard>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        collider = GetComponent<CapsuleCollider>();
        animator = GetComponent<Animator>();
    }

    public void NavigateTo(IDestination destination)
    {
        IEnumerator Routine()
        {
            while (!navMeshAgent.isOnNavMesh) yield return null;

            navMeshAgent.SetDestination(destination.Position);
        }
        StartCoroutine(Routine());
    }
    public void NavigateTo(Vector3 position)
    {
        IEnumerator Routine()
        {
            while (!navMeshAgent.isOnNavMesh) yield return null;

            navMeshAgent.SetDestination(position);
        }
        StartCoroutine(Routine());
    }

    public void CancelNavigate()
    {
        navMeshAgent.ResetPath();
    }

    public bool IsCloseToDestination(Vector3 position)
    {
        return (transform.position - position).sqrMagnitude < destinationReachedDistance * destinationReachedDistance;
    }
    public bool IsCloseToPlayer(Vector3 position)
    {
        return (transform.position - position).sqrMagnitude < playerDistance * playerDistance;
    }
}