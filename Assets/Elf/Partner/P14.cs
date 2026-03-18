using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P14 : Partner, IShoot, IEvolution
{
    Enemy target;
    public Attribute currentAttribute;
    public Bullet006 currentBullet;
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
        AtkParameter atkParameter = new AtkParameter(this, target, currentBullet.attribute, target.attribute, atk);
        MakeDamage(atkParameter);
    }

    public void AttackReset()
    {
        animator.Play("idle");
        state = State.Idle;
        atkTimer = 0;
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

    public BulletType GetBulletType()
    {
        return BulletType.Bullet006;
    }

    public void Shoot()
    {
        Bullet bullet = BulletPool.Instance.GetBullet(GetBulletType());
        bullet.InstallBullet(this, 5f, "Enemy");
    }

    public void setTarget(Elf target)
    {
        this.target = (Enemy)target;
    }

    public void Evolve()
    {
        throw new System.NotImplementedException();
    }
}
