using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Suotou : Skill
{
    public Suotou(Elf elf) : base(elf)
    {
        skillName = "ËõÍ·";
        skillPrice = 50;
        this.elf = elf;
    }
    public override void affect()
    {
        elf.StartCoroutine(enumerator());
    }
    IEnumerator enumerator()
    {
        float rate = 0.3f;
        elf.beDamagedCorrection.Add(rate);
        yield return new WaitForSeconds(30f);
        elf.beDamagedCorrection.Remove(rate);
    }
}
