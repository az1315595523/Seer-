using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P3 : Partner,IAttack
{
    // Start is called before the first frame update
    List<Enemy> enemies;
    public override void Start()
    {
        base.Start();
        this.skill = new Shengzhang(this);
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();
        if (Level.Instance.state==1)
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
        float healRate = 1 / 3;
        float totalDamage = 0;
        for(int i=0;i<enemies.Count;i++)
        {
            int attackTimes = Random.Range(1, 20);
            AtkParameter atkParameter = new AtkParameter(this, enemies[i], attribute, enemies[i].attribute, atk*attackTimes);
            totalDamage += MakeDamage(atkParameter);
        }
        HealParameter healParameter = new HealParameter(this, this, totalDamage * healRate);
        MakeHealing(healParameter, false, false);
    }

    public bool Attackable()
    {
        if (grid != null)
        {
            float row = grid.Point.x;
            float col = grid.Point.y;
            Grid nextGrid = GridManager.Instance.getGridByPoint(new Vector2(row, col + 1));
            if (nextGrid.enemies.Count > 0)
            {
                enemies = nextGrid.enemies;
                return true;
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

    public void setTarget(Elf target)
    {
    }

}
