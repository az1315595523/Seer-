using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet002 : Bullet
{
    public Elf attacked;
    Vector3 dir;
    public override void Start()
    {
        type = BulletType.Bullet002;
        dir = Vector3.zero;
        base.Start();
    }
    public override void Update()
    {
        if(attacked!=null)
        {
            dir = (attacked.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
        transform.Translate(dir * moveSpeed * Time.deltaTime, Space.World);
        base.Update();
    }
    public void setAttacked(Elf attacked)
    {
        this.attacked = attacked;
    }
}
