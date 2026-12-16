using UnityEngine;
using UnityEngine.AI;

public abstract class MonsterState : MonoBehaviour
{
    protected Monster monster;
    protected MonsterStateMachine monsterStateMachine;
    protected MonsterBlackboard blackboard;
    protected bool isMoving;
    protected NavMeshAgent agent;
    protected IDestination destination;

    void Awake()
    {
        monster = GetComponent<Monster>();
        monsterStateMachine = GetComponent<MonsterStateMachine>();
        blackboard = GetComponent<MonsterBlackboard>();
        //https://discussions.unity.com/t/how-do-i-change-nav-mesh-agent-speed-with-c-script/177347
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        Act();
        MakeSound();
        ManageStateChange();
    }

    public abstract void ManageStateChange();
    public abstract void Act();
    public abstract void MakeSound();

    protected bool CanSeePlayer()
    {
        blackboard.DetectPlayer();
        return blackboard.LastSeenPlayer != null;
    }

    protected void StartNavigation(IDestination newDestination)
    {
        destination = newDestination;
        isMoving = true;
        monster.NavigateTo(destination);
    }

    protected void StopNavigation()
    {
        monster.CancelNavigate();
        isMoving = false;
    }
    protected void SetSpeed(float newSpeed)
    {
        agent.speed = newSpeed;
        monster.Animator.SetFloat("Speed", newSpeed);
    }
}
