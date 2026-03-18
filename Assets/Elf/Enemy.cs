using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Elf
{

    public float oriWalkSpeed;//  µ¥Î»/s

    public List<float> coeMovSpeed;
    public float walkSpeed
    {
        get
        {
            float ws = oriWalkSpeed;
            foreach(float coe in coeMovSpeed)
            {
                ws *= (1 + coe);
            }
            return ws;
        }
    }

    public Partner attackPartner;

    public float gapTime = 0.1f;
    float gapTimer = 0;

    public override void Start()
    {
        base.Start();
        coeMovSpeed = new List<float>() { 1 };
        state = State.Idle;
        transform.tag = "Enemy";
    }
    public override void Update()
    {
        base.Update();
        if (Level.Instance.state == 1)
        {
            EnemyAttackMethod();
            CalculateGrid();
        }
    }
    public void EnemyAttackMethod()
    {
        if (this is IAttack attack)
        {
            if (attack.Attackable())
                state = State.AtkPrepare;
            else
                state = State.Walk;
            if (state == State.Walk)
                transform.position += new Vector3(-walkSpeed * Time.deltaTime, 0, 0);
            else if (state == State.AtkPrepare)
                oriAttackMethod();
        }
    }
    public void CalculateGrid()
    {
        if (gapTimer < gapTime)
            gapTimer += Time.deltaTime;
        else
        {
            gapTimer = 0;
            grid = GridManager.Instance.GetGridByDist(this);
        }
    }
    public override void OnTriggerEnter2D(Collider2D collision)
    {
        if(Level.Instance.state ==1)
        {
            if (collision.CompareTag("Partner"))
            {
                if (this is IAttack attack)
                    attack.setTarget(collision.GetComponent<Partner>());
            }
        }
    }

}
