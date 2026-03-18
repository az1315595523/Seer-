using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1 : Enemy, IAttack
{
    public void Attack()
    {
        AtkParameter atkParameter = new AtkParameter(this, attackPartner, attribute, attackPartner.attribute, atk);
        MakeDamage(atkParameter);
    }
    public void AttackReset()
    {
        animator.Play("idle");
        state = State.Idle;
        atkTimer = 0;
    }
    public override void Update()
    {
        base.Update();
    }
    public bool Attackable()
    {
        return attackPartner!=null;
    }

    public void setTarget(Elf target)
    {
        attackPartner = (Partner)target;
    }
}
