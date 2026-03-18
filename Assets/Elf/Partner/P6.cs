using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class P6 : Partner,IEvolution
{
    float coe = 0.5f;
    public override void Start()
    {
        base.Start();
        this.skill = new Suotou(this);
    }

    // Update is called once per frame
    public override void Update()
    {
        base.Update();   
    }
    public void skill_()
    {
        OnAttacked += test;
        //经过n秒 协程 UniTask asy
        OnAttacked -= test;
    }
    public void test(AtkParameter atkParameter, float damage)
    {
        Elf attacker = atkParameter.attacker;

        AtkParameter parameter = new AtkParameter(this, attacker, Attribute.ORDINARY, Attribute.ORDINARY, damage*coe);
        MakeDamage(parameter, false, false);
    }
    public void Evolve()
    {
        throw new System.NotImplementedException();
    }

}
