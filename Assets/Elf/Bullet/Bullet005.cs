using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet005 : Bullet
{
    public override void Start()
    {
        type = BulletType.Bullet005;
        base.Start();
    }
    public override void Update()
    {
        transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        base.Update();
    }
}
