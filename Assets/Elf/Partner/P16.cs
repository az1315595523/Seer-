using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class P16 : Partner,IShoot,IEvolution
{
    Enemy target;

    public override void Start()
    {
        base.Start();
    }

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
        int row = (int)grid.Point.x;
        int col = (int)grid.Point.y;
        for (int r = row - 1; r <= row + 1; r++)
        {
            for (int c = col - 1; c <= col + 1; c++)
            {
                Grid grid = GridManager.Instance.getGridByPoint(new Vector2(r, c));
                if (grid != null)
                {
                    if (grid.enemies != null)
                    {
                        if (grid.enemies.Count > 0)
                        {
                            return true;
                        }
                    }
                }
            }
        }
        return false;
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

    public BulletType GetBulletType()
    {
        return BulletType.Bullet007;
    }

    public void setTarget(Elf target)
    {
        this.target = (Enemy)target;
    }

    public void Shoot()
    {
        Bullet bullet = BulletPool.Instance.GetBullet(GetBulletType());
        bullet.InstallBullet(this, 5f, "Enemy");
    }
}
