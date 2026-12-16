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

    private float stepSoundTime = 0f;
    private const float TIME_BEFORE_STEP_SOUND = 0.5f;
    private float volume = 0.5f;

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
            isMoving = true;
            monster.NavigateTo(lastKnownPlayerPosition);
            updateDestinationTimer = UpdateDestinationInterval;
        }
    }

    public override void Act()
    {
        SetSpeed(speed);
    }

    public override void MakeSound()
    {
        if (isMoving)
        {
            stepSoundTime += Time.deltaTime;
            if (stepSoundTime >= TIME_BEFORE_STEP_SOUND)
            {
                SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.MonsterRun, transform.position, volume);
                stepSoundTime = 0f;
            }
        }
    }
}