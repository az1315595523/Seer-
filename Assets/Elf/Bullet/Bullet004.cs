using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet004 : Bullet
{
    // Start is called before the first frame update
    public override void Start()
    {
        type = BulletType.Bullet004;
        base.Start();
    }
    public override void Update()
    {
        transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        base.Update();
    }
}
