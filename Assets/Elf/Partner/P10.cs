using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P10 : Partner,IAttack
{
    List<Enemy> enemies1;
    List<Enemy> enemies2;
    public override void Start()
    {
        base.Start();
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
        if (enemies1 != null)
        {
            for (int i = 0; i < enemies1.Count; i++)
            {
                Enemy enemy = enemies1[i];
                AtkParameter atkParameter = new AtkParameter(this, enemy, attribute, enemy.attribute, atk);
                MakeDamage(atkParameter);
            }
        }
        if (enemies2 != null)
        {
            for (int i = 0; i < enemies2.Count; i++)
            {
                Enemy enemy = enemies2[i];
                AtkParameter atkParameter = new AtkParameter(this, enemy, attribute, enemy.attribute, atk);
                MakeDamage(atkParameter);
            }
        }
    }

    public bool Attackable()
    {
        bool found = false;
        if (state!=State.UnReady)
        {
            int r = (int)grid.Point.x;
            int c = (int)grid.Point.y;
            Grid grid1 = GridManager.Instance.getGridByPoint(new Vector2(r,c+1));
            Grid grid2 = GridManager.Instance.getGridByPoint(new Vector2(r, c + 2));
            if(grid1!=null)
            {
                if(grid1.enemies!=null)
                {
                    enemies1 = grid1.enemies;
                    found = true;
                }
            }
            if(grid2!=null)
            {
                if(grid2.enemies!=null)
                {
                    enemies2 = grid2.enemies;
                    found = true;
                }
            }
        }
        return found;
    }

    public void AttackReset()
    {
        animator.Play("idle");
        state = State.Idle;
        atkTimer = 0;
    }

    public void setTarget(Elf target)
    {
    }

}
