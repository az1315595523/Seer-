using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Frostbite : Buff
{
    public float effectTime;
    public float effectTimer;
    public float coeSpeedReduction;

    public Frostbite(Elf applier, Elf recipient, float durationTime, float effectTime, float value = -1, float coeSpeedReduction = -0.2f)
    {
        this.applier = applier;
        this.recipient = recipient;
        this.durationTime = durationTime;
        if (value == -1)
            this.value = recipient.maxHp * 0.1f;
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
        isSetUp = true;
        base.Setup();
    }
    public override void Affect()
    {
        if (isSetUp)
        {
            TimeUpdate();
            if (effectTimer < effectTime)
            {
                effectTimer += Time.deltaTime;
            }
            else
            {
                AtkParameter atkParameter = new AtkParameter(applier, recipient, Attribute.ORDINARY, Attribute.ORDINARY, value);
                Elf.MakeDamage(atkParameter, false, false);
                effectTimer = 0;
            }
        }
        else
        {
            Debug.Log("µ±Ç°buffÎ´ÔØÈë£¡");
        }
    }
    public override void OnExpire()
    {
        base.OnExpire();
        recipient.coeAtkSpeed.Remove(coeSpeedReduction);
    }
}
