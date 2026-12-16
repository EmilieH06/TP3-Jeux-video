using UnityEngine;

public class MonsterStateIdle : MonsterState
{
    private float idleTime = 3f;
    private float idleTimer;
    private int walkChance = 75;
    private float speed = 0f;

    private float breathSoundTime = 0f;
    private const float TIME_BEFORE_BREATH_SOUND = 3f;
    private float volume = 0.5f;

    public override void ManageStateChange()
    {
        if (CanSeePlayer())
        {
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Run);
        }
        else
        {
            idleTimer += Time.deltaTime;

            if (idleTimer < idleTime)
            {
                return;
            }

            //https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Random.Range.html
            if (Random.Range(0, 100) < walkChance)
            {
                monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Walk);
            }
            else
            {
                idleTimer = 0f;
            }
        }
    }
    public override void Act()
    {
        SetSpeed(speed);
    }
    public override void MakeSound()
    {
        breathSoundTime += Time.deltaTime;
        if (breathSoundTime >= TIME_BEFORE_BREATH_SOUND)
        {
            SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.MonsterBreathe, transform.position, volume);
            breathSoundTime = 0f;
        }
    }
}
