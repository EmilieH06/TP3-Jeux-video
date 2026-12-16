using UnityEngine;

public class MonsterStateWalk : MonsterState
{
    [SerializeField, Range(0f, 1f)]
    private int walkChance = 75;
    private float speed = 1.0f;

    private float stepSoundTime = 0f;
    private const float TIME_BEFORE_STEP_SOUND = 0.7f;
    private float volume = 0.5f;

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
            if (Random.Range(0, 100) < walkChance)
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
        SetSpeed(speed);
    }

    public override void MakeSound()
    {
        if (isMoving)
        {
            stepSoundTime += Time.deltaTime;
            if (stepSoundTime >= TIME_BEFORE_STEP_SOUND)
            {
                SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.MonsterWalk, transform.position, volume);
                stepSoundTime = 0f;
            }
        }
    }
}
