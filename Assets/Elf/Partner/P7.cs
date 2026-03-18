using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P7 : Partner,IAttack,IEvolution
{
    // Start is called before the first frame update
    Partner target;
    public override void Start()
    {
        base.Start();
        this.skill = new Shuizhibodong(this);
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        if (Level.Instance.state == 1)
        {
            if (target == null)
            {
                state = State.AtkPrepare;
            }
            else
            {
                if (state == State.Idle)
                    state = State.AtkPrepare;
                oriAttackMethod();
            }
        }
    }

    public void Attack()
    {
        SpeedCorrection speedCorrection = new SpeedCorrection(this, target, 20, atk);
        speedCorrection.Setup();
    }

    public bool Attackable()
    {
        if(state!=State.UnReady)
        {
            int r = (int)grid.Point.x;
            int c = (int)grid.Point.y;
            Grid nextGrid = GridManager.Instance.getGridByPoint(new Vector2(r,c+1));
            if(nextGrid!=null)
            {
                if(nextGrid.partner!=null)
                {
                    setTarget(nextGrid.partner);
                    return true;
                }    
            }
        }
        return false;
    }

    public void AttackReset()
    {
        state = State.Idle;
        atkTimer = 0;
        animator.Play("idle");
    }

    public void Evolve()
    {
        throw new System.NotImplementedException();
    }

    public void setTarget(Elf target)
    {
        this.target = (Partner)target;
    }
}
