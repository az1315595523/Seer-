using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class P2 : Partner,IShoot,IEvolution
{

    Enemy target;//子弹响应目标
    Enemy attacked;//子弹追踪目标
    // Start is called before the first frame update
    public override void Start()
    {
        base.Start();
        this.skill = new ZC(this);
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
        int row = (int)grid.Point.x;
        int col = (int)grid.Point.y;
        for(int r=row-1;r<=row+1;r++)
        {
            for(int c=col-2;c<=col+2;c++)
            {
                Grid grid = GridManager.Instance.getGridByPoint(new Vector2(r, c));
                if(grid!=null)
                {
                    if(grid.enemies!=null)
                    {
                        if (grid.enemies.Count > 0)
                        {
                            attacked = grid.enemies[0];
                            Debug.Log("检测到Enemy，设置为目标！" + (attacked == null) + " " + grid.enemies.Count);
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
        return BulletType.Bullet002;
    }

    public void setTarget(Elf target)
    {
        this.target = (Enemy)target;
    }

    public void Shoot()
    {
        Bullet002 bullet002 = (Bullet002)BulletPool.Instance.GetBullet(GetBulletType());
        bullet002.setAttacked(attacked);
        float moveSpeed = 40f;
        bullet002.InstallBullet(this, moveSpeed, "Enemy");
    }
}
