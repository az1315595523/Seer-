using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P13 : Partner, IAttack, IEvolution
{
    Enemy target;
    public override void Start()
    {
        base.Start();
    }
    public override void Update()
    {
        base.Update();
        if (Level.Instance.state==1)
        {
            if(state!=State.UnReady)
            {
                if (state != State.AtkPrepare)
                    state = State.AtkPrepare;
                oriAttackMethod();
            }
        }
    }
    public void Attack()
    {
        AtkParameter atkParameter = new AtkParameter(this, target, Attribute.ORDINARY, Attribute.ORDINARY, target.maxHp);
        MakeDamage(atkParameter);
    }

    public bool Attackable()
    {
        return target != null;
    }

    public void AttackReset()
    {
        atkTimer = 0;
        state = State.Idle;
        animator.Play("idle");
    }

    public void Evolve()
    {
        throw new System.NotImplementedException();
    }

    public void setTarget(Elf target)
    {
        this.target = (Enemy)target;
    }
    public override void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            Enemy target = collision.GetComponent<Enemy>();
            setTarget(target);
        }
    }
}
