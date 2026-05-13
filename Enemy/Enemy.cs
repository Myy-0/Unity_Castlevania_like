using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CapsuleCollider2D))]
[RequireComponent(typeof(EnemyStats))]
[RequireComponent(typeof(EntityFX))]
[RequireComponent(typeof(ItemDrop))]
public class Enemy : Entity
{
    [SerializeField]protected LayerMask whatIsPlayer;

    [Header("Stunned info")]
    public float stunDuration = 1f;
    public Vector2 stunDirection;
    protected bool canBeStunned;
    [SerializeField] protected GameObject CounterImage;

    [Header("Move info")]
    public float moveSpeed = 4f;
    public float idleTime = 2f;
    public float moveTime = 3f;
    public float battleTime = 0f;
    private float defaultMoveSpeed;

    [Header("Attack info")]
    public float attackDistance = 5f;
    public float attackCooldown = 1f;
    public float minAttackCooldown = 1f;
    public float maxAttackCooldown = 1f;
    public float detectDistance = 10f;
    [HideInInspector] public float lastTimeAttacked = 0;


    public EnemyStateMachine stateMachine { get; private set; }
    public EntityFX fx { get; private set; }

    public string lastAnimBoolName {  get; private set; }

    protected override void Start()
    {
        base.Start();
        fx = GetComponent<EntityFX>();

    }

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new EnemyStateMachine();

        defaultMoveSpeed = moveSpeed;
    }


    protected override void Update()
    {
        base.Update();
        stateMachine.currentState.Update();

        
    }

    public virtual void AssignLastAnimName(string _animBoolName) => lastAnimBoolName = _animBoolName;

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * ( 1 -  _slowPercentage );
        anim.speed = anim.speed * ( 1 - _slowPercentage );

        Invoke("ReturnEntitySpeed", _slowDuration);
    }

    protected override void ReturnEntitySpeed()
    {
        base.ReturnEntitySpeed();

        moveSpeed = defaultMoveSpeed;
    }

    public virtual void FreezeTime(bool _TimeFrozen)
    {
        if (_TimeFrozen)
        {
            moveSpeed = 0;
            anim.speed = 0;
        }
        else
        {
            moveSpeed = defaultMoveSpeed;
            anim.speed = 1;
        }
    }

    public virtual void FreezeTimeFor(float _duration) => StartCoroutine(FreezeTimeCoroutine(_duration));


    protected virtual IEnumerator FreezeTimeCoroutine(float _seconds)
    {
        FreezeTime(true);
        
        yield return new WaitForSeconds(_seconds);

        FreezeTime(false);
    }


    #region Counter Attack Window
    public virtual void OpenCounterAttackWindow()
    {
        canBeStunned = true;
        CounterImage.SetActive(true);
    }

    public virtual void CloseCounterAttackWindow()
    {
        canBeStunned = false;
        CounterImage.SetActive(false);
    }
    #endregion

    public virtual bool CanBeStunned()
    {
        if (canBeStunned)
        {
            CloseCounterAttackWindow();
            return true;
        }
        return false;
    }

    public virtual void AnimationFinishTrigger() => stateMachine.currentState.AnimationFinishTrigger();

    public virtual RaycastHit2D IsPlayerDetected() => Physics2D.Raycast(wallCheck.position, Vector2.right * facingDir, 50, whatIsPlayer);

    protected override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, new Vector3(transform.position.x + attackDistance * facingDir, transform.position.y));
    }

    
}
