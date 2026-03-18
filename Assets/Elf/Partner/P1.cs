using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class P1 : Partner, IAttack, IEvolution
{

    public Partner healedPartner;
    public Elf evolved { get;set; }

    public bool yes = false;

    public override void Start()
    {
        base.Start();
        this.skill = new GHZY(this);
    }
    public override void  Update()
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

                //if (!yes)
                //{
                //    Burns burns = new Burns(this, this, 10, 1);
                //    burns.Setup();

                //    Freezing freezing = new Freezing(this, this, 10, 1);
                //    freezing.Setup();

                //    Poision poision = new Poision(this, this, 10, 1);
                //    poision.Setup();

                //    Shield shield = new Shield(this, this, 300, 30);
                //    shield.Setup();

                //    //SpeedCorrection sc = new SpeedCorrection(this, this, 8, 2);
                //    //sc.Setup();
                //    yes = true;
                //}

            }
            //if (Input.GetMouseButtonDown(1))
            //{
            //    Freezing burns = new Freezing(this, this, 4, 2);
            //    burns.Setup();
            //}
        }
    }
    public void Attack()
    {
        HealParameter healParameter = new HealParameter(this,healedPartner, atk);
        MakeHealing(healParameter);
    }
    public bool Attackable()
    {
        if(grid!=null)
        {   
            Vector2 nextVector2 = new Vector2(grid.Point.x, grid.Point.y + 1);
            Grid nextGrid = GridManager.Instance.getGridByPoint(nextVector2);
            if(nextGrid!=null)
            {
                if (nextGrid.partner!=null)
                {
                    setTarget(nextGrid.partner);
                    return true;
                }
                return false;
            }
            return false;
        }
        return false;
    }
    public void Evolve()
    {

    }
    public void AttackReset()
    {
        animator.Play("idle");
        state = State.Idle;
        atkTimer = 0;
    }
    public void setTarget(Elf target)
    {
        healedPartner = (Partner)target;
    }
}
