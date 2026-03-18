using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Bullet : MonoBehaviour
{
    public IShoot shooter;
    public float moveSpeed;
    public BoxCollider2D boxCollider;
    public Rigidbody2D rigidBody;
    public string targetType;

    public bool isShooting;
    public BulletType type;
    public virtual void Start()
    {
        boxCollider = gameObject.AddComponent<BoxCollider2D>();
        rigidBody = gameObject.AddComponent<Rigidbody2D>();

        boxCollider.isTrigger = true;
        rigidBody.bodyType = RigidbodyType2D.Kinematic;
        rigidBody.simulated = true;
        transform.tag = "Bullet";
    }
    public virtual void InstallBullet(IShoot elf,float moveSpeed, string targetType)
    {
        shooter = elf;
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        transform.position = ((Elf)shooter).transform.position + new Vector3(spriteRenderer.size.x,0);
        this.moveSpeed = moveSpeed;
        this.targetType = targetType;
        isShooting = false;
    }
    public virtual void Update()
    {
        // 获取摄像机的边界在世界坐标中的位置
        float cameraLeftEdge = Camera.main.ViewportToWorldPoint(new Vector3(0, 0.5f, Camera.main.nearClipPlane)).x;
        float cameraRightEdge = Camera.main.ViewportToWorldPoint(new Vector3(1, 0.5f, Camera.main.nearClipPlane)).x;
        float cameraTopEdge = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 1, Camera.main.nearClipPlane)).y;
        float cameraBottomEdge = Camera.main.ViewportToWorldPoint(new Vector3(0.5f, 0, Camera.main.nearClipPlane)).y;

        // 检查物体的X坐标是否超过摄像机的左侧或右侧，或者Y坐标是否超过摄像机的上边界或下边界
        if (transform.position.x > cameraRightEdge || transform.position.x < cameraLeftEdge ||
            transform.position.y > cameraTopEdge || transform.position.y < cameraBottomEdge)
        {
            // 将子弹对象返回对象池
            BulletPool.Instance.ReturnBullet(this);
        }
    }
    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if(Level.Instance.state==1)
        {
            if(collision.CompareTag(targetType))
            {
                shooter.setTarget(collision.GetComponent<Elf>());
                shooter.Attack();
                BulletPool.Instance.ReturnBullet(this);
            }
        }
    }
}
