using UnityEngine;

public class MonsterStateMachine : MonoBehaviour
{
    private Monster monster;

    public enum MonsterNextState { Idle, Walk, Run, Bite }
    private MonsterState monsterState = null;
    public MonsterState CurrentState => monsterState;

    private void Awake()
    {
        monster = GetComponent<Monster>();
        monsterState = gameObject.AddComponent<MonsterStateWalk>();
        Debug.Log("MonsterStateWalk créé");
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
                    Debug.Log("MonsterState Idle");
                    monsterState = gameObject.AddComponent<MonsterStateIdle>();
                    break;
                }
            case MonsterNextState.Walk:
                {
                    Debug.Log("MonsterState Walk");
                    monsterState = gameObject.AddComponent<MonsterStateWalk>();
                    break;
                }
            case MonsterNextState.Run:
                {
                    Debug.Log("MonsterState Run");
                    monsterState = gameObject.AddComponent<MonsterStateRun>();
                    break;
                }
            case MonsterNextState.Bite:
                {
                    Debug.Log("MonsterState Bite");
                    monsterState = gameObject.AddComponent<MonsterStateBite>();
                    break;
                }
        }
    }
}
