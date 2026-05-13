using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Clone_Skill_Controller : MonoBehaviour
{
    private Player player;
    private SpriteRenderer sr;
    private Animator anim; 
    [SerializeField] private float colorLoosingSpeed = 1f;


    private float cloneTimer;
    private float attackMultiplier;
    [SerializeField] private Transform attackCheck;
    [SerializeField] private float attackCheckRadius = .8f;
    private Transform closestEnemy = null;
    private int facingDir = 1;
    
    
    private bool canDuplicateClone;
    private float chanceToDuplicate;


    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        cloneTimer -= Time.deltaTime;

        if (cloneTimer < 0)
        {
            sr.color = new Color(1,1,1,sr.color.a - (Time.deltaTime * colorLoosingSpeed));
            
            if(sr.color.a <= 0)
            {
                // 使用对象池归还而非Destroy，避免频繁GC
                if (ObjectPool.Instance != null)
                {
                    ResetClone();
                    ObjectPool.Instance.Release("Clone", gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }
    }

    public void SetupClone(Transform _newTransform,float _cloneDuration,bool _canAttack,Vector3 _offset,Transform _closestEnemy, bool _canDuplicate, float _chanceToDuplicate, Player _player, float _attackMultiplier)
    {
        if (_canAttack)
            anim.SetInteger("AttackNumber", Random.Range(1, 4));

        attackMultiplier = _attackMultiplier;
        player = _player;
        transform.position = _newTransform.position + _offset;
        cloneTimer = _cloneDuration;

        closestEnemy = _closestEnemy;
        canDuplicateClone = _canDuplicate;
        chanceToDuplicate = _chanceToDuplicate;

        FaceClosestTarget();
    }



    private void AnimationTrigger()
    {
        cloneTimer = -.1f;
    }

    private void AttackTrigger()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(attackCheck.position, attackCheckRadius); 
        foreach (var hit in colliders)
        {
            if (hit.GetComponent<Enemy>() != null)
            {
                PlayerStats playerStats = player.GetComponent<PlayerStats>();
                Enemy enemy = hit.GetComponent<Enemy>();
                if (transform.position.x < enemy.transform.position.x)
                    enemy.knockBackDirection = 1;
                else
                    enemy.knockBackDirection = -1;

                playerStats.CloneDoDamage(hit.GetComponent<EnemyStats>(), attackMultiplier);

                if (player.skill.clone.canApplyOnHitEffect)
                {
                    Inventory.Instance.GetEquipment(EquipmentType.Weapon)?.Effect(hit.transform);
                }

                if (canDuplicateClone)
                {
                    if(Random.Range(0,100) < chanceToDuplicate)
                    {
                        SkillManager.Instance.clone.CreateClone(hit.transform, new Vector3(1f * facingDir, 0));
                    }
                }
            }
        }
    }


    /// <summary>
    /// 归还对象池前重置分身状态，确保下次取出时是干净的状态
    /// </summary>
    private void ResetClone()
    {
        sr.color = Color.white;
        cloneTimer = 0;
        attackMultiplier = 0;
        closestEnemy = null;
        canDuplicateClone = false;
        chanceToDuplicate = 0;
        facingDir = 1;
        anim.SetInteger("AttackNumber", 0);
    }

    private void FaceClosestTarget()
    {
        
        if (closestEnemy != null)
        {
            if (transform.position.x > closestEnemy.position.x)
            {
                facingDir = -1;
                transform.Rotate(0,180,0);
            }
        }
    }

}
