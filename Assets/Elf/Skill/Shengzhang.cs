using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shengzhang : Skill
{
    public Shengzhang(Elf elf) : base(elf)
    {
        skillName = "Éú³¤";
        skillPrice = 50;
        this.elf = elf;
    }
    public override void affect()
    {
        SpeedCorrection speedCorrection = new SpeedCorrection(elf, elf, 30, 0.25f);
        speedCorrection.Setup();
        elf.StartCoroutine(HealthRateUp());
    }
    IEnumerator HealthRateUp()
    {
        float rate = 0.67f;
        elf.beHealedCorrection.Add(rate);
        yield return new WaitForSeconds(30);
        elf.beHealedCorrection.Remove(rate);

    }
}
