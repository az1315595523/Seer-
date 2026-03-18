using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Huohua : Skill
{
    public Huohua(Elf elf) : base(elf)
    {
        skillName = "»ð»¨";
        skillPrice = 80;
        this.elf = elf;
    }
    public override void affect()
    {
        elf.StartCoroutine(enumerator());
    }

    IEnumerator enumerator()
    {
        elf.OnAttack += MakeBurning;
        yield return new WaitForSeconds(10);
        elf.OnAttack -= MakeBurning;
    }

    void MakeBurning(AtkParameter atkParameter,float damage)
    {
        Elf target = atkParameter.target;
        Burns burns = new Burns(elf, target, 2, 1);
        burns.Setup();
    }
}
