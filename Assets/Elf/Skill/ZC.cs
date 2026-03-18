using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZC : Skill
{
    public ZC(Elf elf) : base(elf)
    {
        skillName = "’Î¥Ã";
        skillPrice = 50;
        this.elf = elf;
    }
    public override void affect()
    {
        elf.StartCoroutine(Lauch());
    }
    IEnumerator Lauch()
    {
        if (elf is IShoot shoot)
        {
            int times = Random.Range(2, 6);
            for (int i = 0; i < times; i++)
            {
                yield return new WaitForSeconds(0.15f);
                shoot.Shoot();
            }
        }
    }
}
