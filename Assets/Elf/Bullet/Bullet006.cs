using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet006 : Bullet
{
    public Attribute attribute;
    public override void Start()
    {
        type = BulletType.Bullet006;
        base.Start();
    }
    public override void InstallBullet(IShoot elf, float moveSpeed, string targetType)
    {
        base.InstallBullet(elf, moveSpeed, targetType);
        if(elf is P14 p14)
        {
            attribute = p14.currentAttribute;
        }
    }
    public override void Update()
    {
        transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        base.Update();
    }
    public override void OnTriggerEnter2D(Collider2D collision)
    {
        if (Level.Instance.state == 1)
        {
            if (collision.CompareTag(targetType))
            {
                shooter.setTarget(collision.GetComponent<Elf>());

                if(shooter is P14 p14)
                {
                    p14.currentBullet = this;
                }
                shooter.Attack();
                BulletPool.Instance.ReturnBullet(this);
            }
        }
    }
}
