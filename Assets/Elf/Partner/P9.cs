using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P9 : Partner,IAttack,IEvolution
{

    Enemy target;

    public override void Start()
    {
        base.Start();
        skill = new YSQ(this);
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        if (Level.Instance.state == 1)
        {
            if (state != State.UnReady)
            {
                if (state != State.AtkPrepare)
                {
                    state = State.AtkPrepare;
                }
                oriAttackMethod();
            }
        }
    }
    public void Attack()
    {
        AtkParameter atkParameter = new AtkParameter(this, target, attribute, target.attribute, atk);
        MakeDamage(atkParameter);
    }

    public bool Attackable()
    {
        return target != null;
    }

    public void AttackReset()
    {
        animator.Play("idle");
        state = State.Idle;
        atkTimer = 0;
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
        if (target == null)
        {
            if (collision.CompareTag("Enemy"))
            {
                setTarget(target);
            }
        }
    }

}
