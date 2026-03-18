using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Freezing : Buff
{
    public float effectTime;
    public float effectTimer;
    public float coeSpeedReduction;

    public Freezing(Elf applier, Elf recipient, float durationTime, float effectTime, float value = -1, float coeSpeedReduction = -1f)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        if (value == -1)
            this.value = recipient.maxHp * 0.2f;
        else
            this.value = value;
        this.coeSpeedReduction = coeSpeedReduction;
        this.effectTime = effectTime;
        isSetUp = false;
    }       
    public override void Setup()
    {
        effectTimer = 0;
        if (recipient is Partner)
            recipient.coeAtkSpeed.Add(coeSpeedReduction);
        else if (recipient is Enemy e)
            e.coeMovSpeed.Add(coeSpeedReduction);
        AtkParameter atkParameter = new AtkParameter(applier, recipient, Attribute.ORDINARY, Attribute.ORDINARY, value);
        Elf.MakeDamage(atkParameter,false,false);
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
        recipient.coeAtkSpeed.Remove(coeSpeedReduction);
    }
}
