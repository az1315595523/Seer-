using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet001 : Bullet
{
    public override void Start()
    {
        type = BulletType.Bullet001;
        base.Start();
    }
    public override void Update()
    {
        transform.Rotate(new Vector3(0, 0, -5f));
        transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        base.Update();
    }
}
