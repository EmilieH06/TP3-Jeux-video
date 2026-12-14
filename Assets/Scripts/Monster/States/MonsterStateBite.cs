using UnityEngine;

public class MonsterStateBite : MonsterState
{
    [SerializeField, Min(0)] private float biteDuration = 1f;
    private float biteTimer;

    public override void ManageStateChange()
    {
        if (!CanSeePlayer())
        {
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Walk);
            return;
        }

        if (!monster.IsCloseTo(blackboard.LastSeenPlayer.transform.position))
        {
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Run);
        }
    }

    public override void Act()
    {
        biteTimer += Time.deltaTime;

        if (biteTimer >= biteDuration)
        {
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Run);
        }
    }
}