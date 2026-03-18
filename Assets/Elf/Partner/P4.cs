using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P4 : Partner,IShoot
{
    Enemy target;

    public override void Start()
    {
        base.Start();
        this.skill = new DuFen(this);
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
        if (grid != null)
        {
            float row = grid.Point.x;
            float col = grid.Point.y;
            int maxColumn = (int)GameManager.Instance.maxMapSize.y + 1;
            for (int c = (int)col; c < maxColumn; c++)
            {
                Grid grid = GridManager.Instance.getGridByPoint(new Vector2(row, c));
                if (grid.enemies.Count > 0)
                    return true;
            }
            return false;
        }
        return false;
    }

    public void AttackReset()
    {
        animator.Play("idle");
        state = State.Idle;
        atkTimer = 0;
    }

    public BulletType GetBulletType()
    {
        return BulletType.Bullet003;
    }

    public void setTarget(Elf target)
    {
        this.target = (Enemy)target;
    }

    public void Shoot()
    {
        Bullet bullet = BulletPool.Instance.GetBullet(GetBulletType());
        bullet.InstallBullet(this, 10, "Enemy");
    }
}
