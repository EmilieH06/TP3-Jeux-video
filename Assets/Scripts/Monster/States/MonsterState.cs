using UnityEngine;

public abstract class MonsterState : MonoBehaviour
{
    protected Monster monster;
    protected MonsterStateMachine monsterStateMachine;
    protected MonsterBlackboard blackboard;
    protected bool isMoving;
    protected IDestination destination;

    void Awake()
    {
        monster = GetComponent<Monster>();
        monsterStateMachine = GetComponent<MonsterStateMachine>();
        blackboard = GetComponent<MonsterBlackboard>();
    }

    void Update()
    {
        ManageStateChange();
        Act();
    }

    public abstract void ManageStateChange();
    public abstract void Act();

    protected bool CanSeePlayer()
    {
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
}
