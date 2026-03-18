using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Burnout : Buff
{
    public float effectTime;
    public float effectTimer;
    public float coeAtkReduction;

    public Burnout(Elf applier, Elf recipient, float durationTime, float effectTime, float value = -1, float coeAtkReduction = -1f)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        if (value == -1)
            this.value = recipient.maxHp * 0.2f;
        else
            this.value = value;
        this.coeAtkReduction = coeAtkReduction;
        this.effectTime = effectTime;
        isSetUp = false;
    }
    public override void Setup()
    {
        effectTimer = 0;
        recipient.coeAtkBoost.Add(coeAtkReduction);
        AtkParameter atkParameter = new AtkParameter(applier, recipient, Attribute.ORDINARY, Attribute.ORDINARY, value);
        Elf.MakeDamage(atkParameter, false, false);
        base.Setup();

    }
    public override void Affect()
    {
        if (isSetUp)
        {
            TimeUpdate();
        }
        else
        {
            Debug.Log("µ±«∞buffŒ¥‘ÿ»Î£°");
        }
    }
    public override void OnExpire()
    {
        base.OnExpire();
        recipient.coeAtkBoost.Remove(coeAtkReduction);
    }
}
