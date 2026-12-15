using UnityEngine;

public class MonsterStateRun : MonsterState
{
    private float updateDestinationTimer;
    private const float UpdateDestinationInterval = 0.2f;
    private float loseSightTime = 3f;
    private float loseSightTimer;
    private Vector3 lastKnownPlayerPosition;
    private bool hasLastKnownPosition;
    private float speed = 1.4f;

    public override void ManageStateChange()
    {
        if (CanSeePlayer())
        {
            lastKnownPlayerPosition = blackboard.LastSeenPlayer.transform.position;
            hasLastKnownPosition = true;

            loseSightTimer = loseSightTime;

            if (monster.IsCloseToPlayer(lastKnownPlayerPosition))
            {
                StopNavigation();
                monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Bite);
                return;
            }
        }
        else
        {
            loseSightTimer -= Time.deltaTime;

            if (!hasLastKnownPosition || loseSightTimer <= 0f)
            {
                StopNavigation();
                blackboard.HasDestination = false;
                monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Walk);
                return;
            }
        }

        updateDestinationTimer -= Time.deltaTime;

        if (updateDestinationTimer <= 0f)
        {
            monster.NavigateTo(lastKnownPlayerPosition);
            updateDestinationTimer = UpdateDestinationInterval;
        }
    }

    public override void Act()
    {
        SetSpeed(speed);
    }
}