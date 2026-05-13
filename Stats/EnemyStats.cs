using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : CharacterStats
{
    private Enemy enemy;
    private ItemDrop myDropSystem;
    public Stats soulDropAmount;

    [Header("Level datails")]
    [SerializeField] private int level = 1;

    [Range(0f, 1f)]
    [SerializeField] private float percentageModifier = .4f;


    protected override void Start()
    {
        if(soulDropAmount.GetValue() == 0)
            soulDropAmount.SetDefaultValue(100);
        ApplyLevelModifiers();

        base.Start();


        enemy = GetComponent<Enemy>();
        myDropSystem = GetComponent<ItemDrop>();
    }

    private void ApplyLevelModifiers()
    {
        Modify(strength);
        Modify(agility);
        Modify(intelligence);
        Modify(vitality);


        Modify(damage);
        Modify(critChance);
        Modify(critPower);


        Modify(maxHealth);
        Modify(armor);
        Modify(evasion);
        Modify(magicResistance);


        Modify(fireDamage);
        Modify(iceDamage);
        Modify(lightingDamage);

        Modify(soulDropAmount);
    }

    private void Modify(Stats _stats)
    {
        for(int i = 1; i < level; i++)
        {
            float modifier = _stats.GetValue() * percentageModifier;

            _stats.AddModifier(Mathf.RoundToInt(modifier));
        }
    }


    public override void TakeDamage(int _damage)
    {
        base.TakeDamage(_damage);
    }

    protected override void Die()
    {
        base.Die();
        enemy.Die();

        PlayerManager.Instance.currency += soulDropAmount.GetValue();
        myDropSystem.GenerateDrop();


        Destroy(gameObject, 5f);
    }
}
