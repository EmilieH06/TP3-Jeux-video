using UnityEngine;

public class MonsterStateRun : MonsterState
{
    private float updateDestinationTimer;
    private const float UpdateDestinationInterval = 0.2f;

    public override void ManageStateChange()
    {
        if (!CanSeePlayer())
        {
            StopNavigation();
            blackboard.HasDestination = false;
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Walk);
            return;
        }

        Vector3 playerPosition = blackboard.LastSeenPlayer.transform.position;

        if (monster.IsCloseTo(playerPosition))
        {
            StopNavigation();
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Bite);
            return;
        }

        updateDestinationTimer -= Time.deltaTime;

        if (updateDestinationTimer <= 0f)
        {
            monster.NavigateTo(playerPosition);
            updateDestinationTimer = UpdateDestinationInterval;
        }
    }

    public override void Act()
    {
    }
}