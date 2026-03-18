using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet007 : Bullet
{
    public float maxScale;
    public override void Start()
    {
        type = BulletType.Bullet007;
        maxScale = 3.0f * GameManager.Instance.gameData.scale;
        base.Start();
    }

    // Update is called once per frame
    public override void Update()
    {
        if(transform.localScale.x < maxScale)
        {
            transform.localScale += new Vector3(Time.deltaTime, Time.deltaTime, 0) * moveSpeed;
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 0);
        }
    }
}
