using UnityEngine;

public class MonsterStateMachine : MonoBehaviour
{
    public enum MonsterNextState { Idle, Walk, Run, Bite }
    private MonsterState monsterState = null;
    public MonsterState CurrentState => monsterState;

    private void Awake()
    {
        monsterState = gameObject.AddComponent<MonsterStateWalk>();
    }

    private void Update()
    {
    }

    public void ChangeMonsterState(MonsterNextState nextState)
    {
        Destroy(monsterState);

        switch (nextState)
        {
            case MonsterNextState.Idle:
                {
                    monsterState = gameObject.AddComponent<MonsterStateIdle>();
                    break;
                }
            case MonsterNextState.Walk:
                {
                    monsterState = gameObject.AddComponent<MonsterStateWalk>();
                    break;
                }
            case MonsterNextState.Run:
                {
                    monsterState = gameObject.AddComponent<MonsterStateRun>();
                    break;
                }
            case MonsterNextState.Bite:
                {
                    monsterState = gameObject.AddComponent<MonsterStateBite>();
                    break;
                }
        }
    }
}
