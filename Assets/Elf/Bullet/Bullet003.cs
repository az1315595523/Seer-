using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet003 : Bullet
{
    public Vector2 xyRange;
    public float oscillationSpeed = 1f; // 控制x, y浮动的速度
    private float timeCounter = 0f;
    public override void Start()
    {
        type = BulletType.Bullet003;
        base.Start();
    }
    public override void Update()
    {
        timeCounter += Time.deltaTime * oscillationSpeed;

        float xRotation = 0;
        float yRotation = 0;
        // 如果 xyRange.x 不为 0，才进行 x 轴浮动
        if (xyRange.x != 0)
        {
            xRotation = Mathf.PingPong(timeCounter, xyRange.x * 2) - xyRange.x;
        }

        // 如果 xyRange.y 不为 0，才进行 y 轴浮动
        if (xyRange.y != 0)
        {
            yRotation = Mathf.PingPong(timeCounter, xyRange.y * 2) - xyRange.y;
        }


        // 更新物体的旋转
        transform.rotation = Quaternion.Euler(xRotation, yRotation, transform.rotation.eulerAngles.z);
        transform.position += new Vector3(moveSpeed * Time.deltaTime, 0, 0);
        base.Update();
    }
}
