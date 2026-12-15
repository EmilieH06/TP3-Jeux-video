using UnityEngine;

public class MonsterStateBite : MonsterState
{
    private float biteTime = 2f;
    private float biteTimer;
    private float biteAttack = 5f;

    public override void ManageStateChange()
    {
        if (!monster.IsCloseToPlayer(blackboard.LastSeenPlayer.transform.position))
        {
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Run);
        }
    }

    public override void Act()
    {
        biteTimer += Time.deltaTime;

        if (biteTimer >= biteTime)
        {
            blackboard.LastSeenPlayer.OnLightReduce(biteAttack);
            biteTimer = 0f;
        }
    }
}