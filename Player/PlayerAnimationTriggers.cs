using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationTriggers : MonoBehaviour
{
    private Player player => GetComponentInParent<Player>();
    private void AnimationTrigger()
    {
        player.AnimationTrigger();
    }

    private void AttackTrigger()
    {
        

        Collider2D[] colliders = Physics2D.OverlapCircleAll(player.attackCheck.position, player.attackCheckRadius);
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            { 
                Enemy enemy = hit.GetComponent<Enemy>();
                enemy.knockBackSpeed += player.knockBackSpeed;
                if (player.transform.position.x < enemy.transform.position.x)
                    enemy.knockBackDirection = 1;
                else
                    enemy.knockBackDirection = -1;


                EnemyStats _target = hit.GetComponent<EnemyStats>();
                player.stats.DoDamage(_target);

                Inventory.Instance.GetEquipment(EquipmentType.Weapon)?.Effect(_target.transform);
            }
        }
    }

    private void ThrowSword()
    {
        SkillManager.Instance.sword.CreateSword();
    }
}
