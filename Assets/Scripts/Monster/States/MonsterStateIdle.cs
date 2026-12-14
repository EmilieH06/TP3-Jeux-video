using UnityEngine;

public class MonsterStateIdle : MonsterState
{
    [SerializeField, Min(0)] private float idleDuration = 3f;
    private float idleTimer;
    private int walkChance = 75;

    public override void ManageStateChange()
    {
        if (CanSeePlayer())
        {
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Run);
        }
    }
    public override void Act()
    {
        idleTimer += Time.deltaTime;

        if (idleTimer < idleDuration)
        {
            return;
        }

        //https://docs.unity3d.com/6000.6/Documentation/ScriptReference/Random.Range.html
        int random = Random.Range(0, 100);
        if (random < walkChance)
        {
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Walk);
        }
        else
        {
            idleTimer = 0f;
        }
    }
}
