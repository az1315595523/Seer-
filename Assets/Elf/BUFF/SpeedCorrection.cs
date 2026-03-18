using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpeedCorrection : Buff
{
    public SpeedCorrection(Elf applier, Elf recipient, float durationTime, float value)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        this.value = value;
        isSetUp = false;
    }
    public override void Setup()
    {
        recipient.coeAtkSpeed.Add(value);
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
        recipient.coeAtkSpeed.Remove(value);
    }
}
