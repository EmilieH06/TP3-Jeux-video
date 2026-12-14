using UnityEngine;

public class MonsterStateWalk : MonsterState
{
    [SerializeField, Range(0f, 1f)]
    private int walkChance = 75;

    public override void ManageStateChange()
    {
        if (CanSeePlayer())
        {
            StopNavigation();
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Run);
            return;
        }
        if (!blackboard.HasDestination)
        {
            blackboard.GoToRandomDestination();

            if (blackboard.HasDestination)
            {
                StartNavigation(blackboard.Destination);
            }
        }

        if (isMoving && monster.HasReachedDestination)
        {
            StopNavigation();
            blackboard.HasDestination = false;

            //https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Random.Range.html
            int random = Random.Range(0, 100);
            if (random < walkChance)
            {
                monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Walk);
            }
            else
            {
                monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Idle);
            }
        }
    }
    public override void Act()
    {
    }
}
