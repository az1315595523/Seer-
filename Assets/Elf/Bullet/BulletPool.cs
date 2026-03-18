using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum BulletType
{
    Bullet001,
    Bullet002,
    Bullet003,
    Bullet004,
    Bullet005,
    Bullet006,
    Bullet007,
    Bullet008
}
public class BulletPool : MonoBehaviour
{

    public int poolSizePerBullet = 20;

    private static BulletPool instance;

    public Dictionary<BulletType, Queue<Bullet>> bulletPools;
    public Transform bulltesParent;
    public static BulletPool Instance

    {
        get
        {
            return instance;
        }
    }
    void Start()
    {
        instance = this;
        bulletPools = new Dictionary<BulletType, Queue<Bullet>>();
    }

    public Bullet bullet001;
    public Bullet bullet002;
    public Bullet bullet003;
    public Bullet bullet004;
    public Bullet bullet005;
    public Bullet bullet006;
    public Bullet bullet007;
    public Bullet bullet008;

    public void InitPool()
    {
        foreach(Card card in LevelManager.Instance.cards)
        {
            if(card.partner is IShoot shooter)
            {
                Queue<Bullet> bullets = new Queue<Bullet>();
                for(int i = 0; i <poolSizePerBullet;i++)
                {
                    Bullet bullet = InstantiateBullet(shooter.GetBulletType());
                    bullet.gameObject.SetActive(false);
                    bullets.Enqueue(bullet);
                }
                bulletPools.Add(shooter.GetBulletType(), bullets);
            }
        }
        foreach(Enemy enemy in Level.Instance.enemies)
        {
            if (enemy is IShoot shooter)
            {
                Queue<Bullet> bullets = new Queue<Bullet>();
                for (int i = 0; i < poolSizePerBullet; i++)
                {
                    Bullet bullet = InstantiateBullet(shooter.GetBulletType());
                    bullet.gameObject.SetActive(false);
                    bullets.Enqueue(bullet);
                }
                bulletPools.Add(shooter.GetBulletType(), bullets);
            }
        }
    }
    public Bullet InstantiateBullet(BulletType bulletType)
    {
        switch(bulletType)
        {
            case BulletType.Bullet001:
                return Instantiate<Bullet>(bullet001, bulltesParent);
            case BulletType.Bullet002:
                return Instantiate<Bullet>(bullet002, bulltesParent);
            case BulletType.Bullet003:
                return Instantiate<Bullet>(bullet003, bulltesParent);
            case BulletType.Bullet004:
                return Instantiate<Bullet>(bullet004,bulltesParent);
            case BulletType.Bullet005:
                return Instantiate<Bullet>(bullet005, bulltesParent);
            case BulletType.Bullet006:
                return Instantiate<Bullet>(bullet006, bulltesParent);
            case BulletType.Bullet007:
                return Instantiate<Bullet>(bullet007, bulltesParent);
            case BulletType.Bullet008:
                return Instantiate<Bullet>(bullet008, bulltesParent);

        }
        return null;
    }
    public Bullet GetBullet(BulletType bulletType)
    {
        if (bulletPools.ContainsKey(bulletType))
        {
            Queue<Bullet> bullets = bulletPools[bulletType];
            if(bullets.Count>0)
            {
                Bullet bullet = bullets.Dequeue();
                bullet.gameObject.SetActive(true);
                return bullet;
            }
            else
            {
                Bullet bullet = InstantiateBullet(bulletType);
                bullet.gameObject.SetActive(true);
                return bullet;
            }
        }
        return null;
    }
    public void ReturnBullet(Bullet bullet)
    {
        bullet.gameObject.SetActive(false);
        BulletType bulletType = bullet.type;
        if (bulletPools.ContainsKey(bulletType))
            bulletPools[bulletType].Enqueue(bullet);
    }
}
