using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public enum Attribute
{
    ORDINARY,
    FIRE,
    WATER,
    GRASS,
    NATURE
}
public class AtkParameter
{
    public Elf attacker;
    public Elf target;
    public Attribute attributeAttacker;
    public Attribute attributeTarget;
    public float atkPoint;

    public AtkParameter(Elf attacker, Elf target, Attribute attributeAttacker, Attribute attributeTarget, float atkPoint)
    {
        this.attacker = attacker;
        this.target = target;
        this.attributeAttacker = attributeAttacker;
        this.attributeTarget = attributeTarget;
        this.atkPoint = atkPoint;
    }
}
public class HealParameter
{
    public Elf healer;
    public Elf target;
    public float healPoint;
    public HealParameter(Elf healer, Elf target, float healPoint)
    {
        this.healer = healer;
        this.target = target;
        this.healPoint = healPoint;
    }
}
public class Elf : MonoBehaviour
{
    public Attribute attribute;

    public float atkTimer;

    public float oriHp;
    public float oriAtk;
    public float oriAtkTime;
    public float oriAnimeTime;

    public float hp;
    public float atk
    {
        get
        {
            float a = oriAtk;
            foreach (float c in addsAtkBoost)
                a += c;
            foreach (float c in coeAtkBoost)
                a *= (1+c);
            return a;
        }
    }
    public float atkTime
    {
        get
        {
            float time = oriAtkTime;
            foreach(float c in coeAtkSpeed)
            {
                time /= (1 + c);
            }
            return time;
        }
    }
    public float animeTime
    {
        get
        {
            float time = oriAnimeTime;
            foreach(float c in coeAtkSpeed)
            {
                time /= (1 + c);
            }
            return time;
        }
    }
    public float wholeTime
    {
        get
        {
            return animeTime + atkTime;
        }
    }
    public float atkSpeed
    {
        get
        {
            return 1 / wholeTime;
        }
    }

    public float maxHp;

    public List<float> coeAtkBoost;
    public List<float> coeAtkSpeed;
    public List<float> coeHp;

    public List<float> addsAtkBoost;
    public List<float> addsHp;


    public List<float> damageCorrection;
    public List<float> beDamagedCorrection; 
    public List<float> healCorrection;
    public List<float> beHealedCorrection;


    public Grid grid;

    public Animator animator;
    public SpriteRenderer spriteRenderer;
    public Rigidbody2D rigidBody;
    public BoxCollider2D boxCollider2D;

    public Skill skill = null;

    public enum State
    {
        UnReady,
        Idle,
        Walk,
        AtkPrepare,
        Atk,
        Skill
    }
    public State state;
    
    public Sprite head;
    public string elfName;

    public List<Buff> buffs;

    public virtual void Start()
    {
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rigidBody = GetComponent<Rigidbody2D>();
        boxCollider2D = GetComponent<BoxCollider2D>();
        boxCollider2D.size = new Vector2(boxCollider2D.size.x, boxCollider2D.size.y / 2);
        AnimationClip[] clips = animator.runtimeAnimatorController.animationClips;

        foreach (AnimationClip clip in clips)
        {
            if (clip.name == "atk")
            {
                oriAnimeTime = clip.length;
                break;
            }
        }

        hp = oriHp;

        maxHp = hp;

        coeAtkBoost = new List<float>() { 0};
        coeAtkSpeed = new List<float>() { 0};
        coeHp = new List<float>() { 0 };

        addsAtkBoost = new List<float>() { 0 }; ;
        addsHp = new List<float>() { 0 };

        healCorrection = new List<float>() { 0 };
        damageCorrection = new List<float>() { 0 };

        beHealedCorrection = new List<float>() { 0 };
        beDamagedCorrection = new List<float>() { 0 };

        buffs = new List<Buff>();

        OnAttacked += getAttackedReflect;

    }

    public virtual void Update()
    {
        if (state != State.UnReady)
        {
            if (Level.Instance.state == 1)
            {
                for (int i = 0; i < buffs.Count; i++)
                {
                    buffs[i].Affect();
                }
                if (state == State.Atk)
                    animator.Play("atk");
                if (hp <= 0)
                    Destroy(gameObject);
            }
        }
    }
    // 定义事件
    public delegate void AttackHandler(AtkParameter atkParameter,float damage);
    public event AttackHandler OnAttack;
    public event AttackHandler OnAttacked;
    public event AttackHandler BeforeAttack;
    public event AttackHandler BeforeAttacked;
    public delegate void HealingHandler(HealParameter healParameter, float healing);
    public event HealingHandler OnHealing;
    public event HealingHandler OnHealed;
    public event HealingHandler BeforeHealing;
    public event HealingHandler BeforeHealed;

    //受击变色
    public void getAttackedReflect(AtkParameter atkParameter,float damage)
    {
        StartCoroutine(getAttackedReflection());
    }
    IEnumerator getAttackedReflection()
    {
        Material material = spriteRenderer.material;
        material.SetInt("_BeAttack", 1);
        yield return new WaitForSeconds(0.15f);
        material.SetInt("_BeAttack", 0);
    }

    public static float MakeDamage(AtkParameter atkParameter,bool isResponseForAttacker = true,bool isResponseForTarget = true)
    {
        Elf attacker = atkParameter.attacker;
        Elf target = atkParameter.target ;
        Attribute attributeAttacker = atkParameter.attributeAttacker;
        Attribute attributeTarget = atkParameter.attributeTarget;
        float atkPoint = atkParameter.atkPoint;

        float attributeRestrictions = CaculateAttribute(attributeAttacker, attributeTarget);
        float coeDamage = 1;
        foreach(float coe in attacker.damageCorrection)
        {
            coeDamage *= (1 + coe);
        }
        foreach(float coe in target.beDamagedCorrection)
        {
            coeDamage *= (1 + coe);
        }

        if(target is Enemy enemy)
        {
            if(target.grid.TryGetComponent<FireGrid>(out FireGrid fire))
            {
                coeDamage *= (1 + fire.damageBoost);
            }
        }

        coeDamage *= attributeRestrictions;

        attacker.BeforeAttack?.Invoke(atkParameter, coeDamage * atkPoint);
        target.BeforeAttacked?.Invoke(atkParameter, coeDamage * atkPoint);
        float damage = Damage(target, atkPoint, coeDamage);
        if (isResponseForAttacker)
            attacker.OnAttack?.Invoke(atkParameter, damage);
        if (isResponseForTarget)
            target.OnAttacked?.Invoke(atkParameter, damage);
        return damage;
    }
    public static float MakeHealing(HealParameter healParameter, bool isResponseForhealer = true, bool isResponseForTarget = true)
    {
        Elf healer = healParameter.healer;
        Elf target = healParameter.target;
        float healPoint = healParameter.healPoint;
        float coe = 1;
        foreach (float c in healer.healCorrection)
        {
            coe *= (1 + c);
        }
        foreach(float c in target.beDamagedCorrection)
        {
            coe *= (1 + c);
        }
        healer.BeforeHealing?.Invoke(healParameter, healPoint*coe);
        target.BeforeHealed?.Invoke(healParameter, healPoint * coe);
        float heal = Heal(target, healPoint, coe);
        if (isResponseForhealer)
            healer.OnHealing?.Invoke(healParameter, heal);
        if (isResponseForTarget)
            target.OnHealed?.Invoke(healParameter, heal);
        return heal;
    }
    static float Heal(Elf target,float healingPoint,float coeHeal)
    {
        float heal = healingPoint * coeHeal;
        if(target.hp+heal>=target.maxHp)
        {
            heal = target.maxHp - target.hp;
        }
        target.hp += heal;
        return heal;
    }
    static float Damage(Elf target, float atkPoint,float coeDamage)
    {
        float damage = atkPoint * coeDamage;

        for (int i = 0; i < target.buffs.Count; i++)
        {
            if (target.buffs[i] is Shield shield)
            {
                float temp = damage;
                damage -= shield.value;
                shield.value -= temp;
                break;
            }
        }

        if (target.hp<damage)
        {
            damage = target.hp;
        }
        target.hp -= damage;
        return damage;
    }
    static float CaculateAttribute(Attribute attacker,Attribute target)
    {
        switch(attacker)
        {
            case Attribute.FIRE:
                {
                    switch(target)
                    {
                        case Attribute.FIRE:
                            return 1f;
                        case Attribute.GRASS:
                            return 2f;
                        case Attribute.NATURE:
                            return 0.5f;
                        case Attribute.ORDINARY:
                            return 1f;
                        case Attribute.WATER:
                            return 0.5f;
                    }
                    break;
                }
            case Attribute.WATER:
                {
                    switch (target)
                    {
                        case Attribute.FIRE:
                            return 2f;
                        case Attribute.GRASS:
                            return 0.5f;
                        case Attribute.NATURE:
                            return 0.5f;
                        case Attribute.ORDINARY:
                            return 1f;
                        case Attribute.WATER:
                            return 1f;
                    }
                    break;
                }
            case Attribute.GRASS:
                {
                    switch (target)
                    {
                        case Attribute.FIRE:
                            return 0.5f;
                        case Attribute.GRASS:
                            return 1f;
                        case Attribute.NATURE:
                            return 0.5f;
                        case Attribute.ORDINARY:
                            return 1f;
                        case Attribute.WATER:
                            return 2f;
                    }
                    break;
                }
            case Attribute.ORDINARY:
                {
                    switch (target)
                    {
                        case Attribute.FIRE:
                            return 1f;
                        case Attribute.GRASS:
                            return 1f;
                        case Attribute.NATURE:
                            return 1f;
                        case Attribute.ORDINARY:
                            return 1f;
                        case Attribute.WATER:
                            return 1f;
                    }
                    break;
                }
            case Attribute.NATURE:
                {
                    switch (target)
                    {
                        case Attribute.FIRE:
                            return 2f;
                        case Attribute.GRASS:
                            return 2f;
                        case Attribute.NATURE:
                            return 2f;
                        case Attribute.ORDINARY:
                            return 1f;
                        case Attribute.WATER:
                            return 2f;
                    }
                    break;
                }
        }
        return 0;
    }

    public virtual void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("被碰撞！");
    }

    public void oriAttackMethod()
    {
        if (this is IAttack attack)
        {
            if (state == State.AtkPrepare)
            {
                if (atkTimer < atkTime)
                    atkTimer += Time.deltaTime;
                else
                {
                    atkTimer = 0;
                    if (attack.Attackable())
                        state = State.Atk;
                }
            }
        }
    }

    public virtual void OnDestroy()
    {
        Debug.Log("对象销毁");
    }

}
public interface IAttack
{
    void setTarget(Elf target);
    bool Attackable();
    void Attack();
    void AttackReset();
}
public interface IEvolution
{
    void Evolve();
}
public interface IShoot:IAttack
{
    void Shoot();
    BulletType GetBulletType();
}
