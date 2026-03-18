using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet008 : Bullet
{
    public override void Start()
    {
        type = BulletType.Bullet008;
        base.Start();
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
                shooter.Attack();
            }
        }
    }
}
