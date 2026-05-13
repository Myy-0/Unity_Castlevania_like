using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkeletonGroundState : EnemyState
{
    protected Enemy_Skeleton enemy;

    public SkeletonGroundState(Enemy _enemyBase, EnemyStateMachine _stateMachine, string _animBoolName, Enemy_Skeleton _enemy) : base(_enemyBase, _stateMachine, _animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (enemy == null || stateMachine == null || PlayerManager.Instance == null || PlayerManager.Instance.player == null)
        {
            return;
        }

        Transform playerTrans = PlayerManager.Instance.player.transform;

        if (enemy.IsPlayerDetected() || Vector2.Distance(playerTrans.position, enemy.transform.position) < 2)
        {
            stateMachine.ChangeState(enemy.battleState);
        }
    }
}