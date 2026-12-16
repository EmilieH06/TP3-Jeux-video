using UnityEngine;

public class MonsterStateBite : MonsterState
{
    private float biteTime = 1f;
    private float biteTimer;
    private float biteAttack = 5f;
    private float volume = 0.5f;

    public override void ManageStateChange()
    {
        if (!monster.IsCloseToPlayer(blackboard.LastSeenPlayer.transform.position))
        {
            monster.Animator.SetBool("IsAttacking", false);
            monsterStateMachine.ChangeMonsterState(MonsterStateMachine.MonsterNextState.Run);
        }
    }

    public override void Act()
    {
        monster.Animator.SetBool("IsAttacking", true);

        biteTimer += Time.deltaTime;

        if (biteTimer >= biteTime)
        {
            SoundManager.Instance.PlaySoundAtPosition(SoundManager.Instance.MonsterBite, transform.position, volume);
            blackboard.LastSeenPlayer.OnLightReduce(biteAttack);
            biteTimer = 0f;
        }
    }
    public override void MakeSound()
    {
    }
}